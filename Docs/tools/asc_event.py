"""The App Store event (In-App Event) of Food Truck Cafe, as a DRAFT, through the App Store Connect API.

python3 Docs/tools/asc_event.py status     what events exist, with their words, pictures and state (reads only)
python3 Docs/tools/asc_event.py draft      make the draft below: words and both pictures. It has no dates and is not sent

There is no submit here on purpose: dates and sending it to Apple need the owner's typed yes (Docs/MANUAL.md, rule 2).
Asked for by the owner on 24 December 2026 ("use day version", "this page looks good, build it").
Pictures: Store/event_2026-12-24 (not in git). The deep link opens the game from the next release on (iOSURLSchemes)."""
import os, sys, time, urllib.request
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import asc_release as asc

ART = os.path.expanduser("~/Desktop/Sept/Store/event_2026-12-24/")
REFERENCE = "Winter cabin 2026-12"
NAME = "Winter Cabin Cafe Opens"                              # 30 characters at most
SHORT = "Decorate cookies and pour cocoa in a warm cabin"     # 50
LONG = "A new chapter: decorate winter cookies, pour hot cocoa and seat your guests while the snow falls outside the window."   # 120
PICTURES = {"EVENT_CARD": "event_day_card_1920x1080.png", "EVENT_DETAILS_PAGE": "event_day_page_1080x1920.png"}


def events():
    return asc.api("GET", f"/apps/{asc.APP}/appEvents")["data"]


def words(event_id):
    return asc.api("GET", f"/appEvents/{event_id}/localizations")["data"]


def pictures(loc_id):
    return asc.api("GET", f"/appEventLocalizations/{loc_id}/appEventScreenshots")["data"]


def status():
    found = events()
    print("events:", len(found))
    for e in found:
        a = e["attributes"]
        print(e["id"], "|", a["referenceName"], "|", a["eventState"], "|", a["badge"], "|", a["deepLink"], "| dates:", a["territorySchedules"] or "none")
        for l in words(e["id"]):
            t = l["attributes"]
            print("  ", t["locale"], "|", t["name"], "|", t["shortDescription"], "|", t["longDescription"])
            for p in pictures(l["id"]):
                s = p["attributes"]
                print("     ", s["appEventAssetType"], s["fileName"], (s.get("assetDeliveryState") or {}).get("state"))


def upload(loc_id, kind, name):
    data = open(ART + name, "rb").read()
    shot = asc.api("POST", "/appEventScreenshots", {"data": {"type": "appEventScreenshots",
        "attributes": {"fileName": name, "fileSize": len(data), "appEventAssetType": kind},
        "relationships": {"appEventLocalization": {"data": {"type": "appEventLocalizations", "id": loc_id}}}}})["data"]
    for op in shot["attributes"]["uploadOperations"]:
        req = urllib.request.Request(op["url"], data=data[op["offset"]:op["offset"] + op["length"]], method=op["method"])
        for h in op["requestHeaders"]:
            req.add_header(h["name"], h["value"])
        urllib.request.urlopen(req).read()
    asc.api("PATCH", f"/appEventScreenshots/{shot['id']}", {"data": {"type": "appEventScreenshots", "id": shot["id"], "attributes": {"uploaded": True}}})


def draft():
    event = next((e for e in events() if e["attributes"]["referenceName"] == REFERENCE), None)
    if event is None:
        event = asc.api("POST", "/appEvents", {"data": {"type": "appEvents",
            "attributes": {"referenceName": REFERENCE, "badge": "MAJOR_UPDATE", "deepLink": "foodtruckcafe://cabin", "primaryLocale": "en-US",
                           "purchaseRequirement": "NO_COST_ASSOCIATED", "priority": "NORMAL", "purpose": "APPROPRIATE_FOR_ALL_USERS"},
            "relationships": {"app": {"data": {"type": "apps", "id": asc.APP}}}}})["data"]
    if event["attributes"]["eventState"] != "DRAFT":
        raise SystemExit("not a draft any more, nothing changed: " + event["attributes"]["eventState"])
    text = {"name": NAME, "shortDescription": SHORT, "longDescription": LONG}
    loc = next((l for l in words(event["id"]) if l["attributes"]["locale"] == "en-US"), None)
    if loc is None:
        loc = asc.api("POST", "/appEventLocalizations", {"data": {"type": "appEventLocalizations", "attributes": dict(text, locale="en-US"),
            "relationships": {"appEvent": {"data": {"type": "appEvents", "id": event["id"]}}}}})["data"]
    else:
        asc.api("PATCH", f"/appEventLocalizations/{loc['id']}", {"data": {"type": "appEventLocalizations", "id": loc["id"], "attributes": text}})
    there = {p["attributes"]["appEventAssetType"] for p in pictures(loc["id"])}
    for kind, name in PICTURES.items():
        if kind not in there:
            upload(loc["id"], kind, name)
    time.sleep(20)
    status()


if __name__ == "__main__":
    {"status": status, "draft": draft}[sys.argv[1] if len(sys.argv) > 1 else "status"]()
