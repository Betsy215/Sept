"""The App Store event (In-App Event) of Food Truck Cafe, as a DRAFT, through the App Store Connect API.

python3 Docs/tools/asc_event.py status     what events exist, with their words, pictures and state (reads only)
python3 Docs/tools/asc_event.py draft      make the draft below: words and both pictures. It has no dates and is not sent
python3 Docs/tools/asc_event.py dates 2026-12-26T14:00 31          prints the schedule: start (UTC) and days, every country the game is sold in
python3 Docs/tools/asc_event.py dates 2026-12-26T14:00 31 --go     sets it on the draft
python3 Docs/tools/asc_event.py submit --go                        sends the event to Apple, alone, in a submission of its own

Dates and sending need the owner's typed yes for each event (Docs/MANUAL.md, rule 2). For this one it was given in chat
on 24 December 2026: "One yes I still need: the App Store event. Shall I send it to Apple with the release, for 31 days?"
- "yes". Send it only when 2026.12.24 is LIVE: Apple reviews an event sent without a version against the newest live
version, and the deep link works from 2026.12.24 on.
Asked for by the owner on 24 December 2026 ("use day version", "this page looks good, build it").
Pictures: Store/event_2026-12-24 (not in git). The deep link opens the game from the next release on (iOSURLSchemes)."""
import datetime, os, sys, time, urllib.request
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


def the_draft():
    event = next((e for e in events() if e["attributes"]["referenceName"] == REFERENCE), None)
    if event is None or event["attributes"]["eventState"] not in ("DRAFT", "READY_FOR_REVIEW"):
        raise SystemExit("no draft of this event: " + (event["attributes"]["eventState"] if event else "none"))
    return event


def sold_in():
    """The countries the game is on sale in (China mainland is not one of them)."""
    av = asc.api("GET", f"/apps/{asc.APP}/appAvailabilityV2")["data"]["id"]
    url, out = f"https://api.appstoreconnect.apple.com/v2/appAvailabilities/{av}/territoryAvailabilities?limit=50&include=territory", []
    while url:
        d = asc.api("GET", url)
        out += [x["relationships"]["territory"]["data"]["id"] for x in d["data"] if x["attributes"]["available"]]
        url = d["links"].get("next")
    return sorted(out)


def dates():
    start = datetime.datetime.strptime(sys.argv[2], "%Y-%m-%dT%H:%M"); days = int(sys.argv[3])
    assert 0 < days <= 31, "Apple allows 31 days at most"
    end = start + datetime.timedelta(days=days); f = lambda d: d.strftime("%Y-%m-%dT%H:%M:%S+00:00")
    where = sold_in()
    print("event", f(start), "to", f(end), "| shown from", f(start), "|", len(where), "countries, China mainland in it:", "CHN" in where)
    if "--go" not in sys.argv: return
    event = the_draft()
    asc.api("PATCH", f"/appEvents/{event['id']}", {"data": {"type": "appEvents", "id": event["id"], "attributes": {"territorySchedules": [
        {"territories": where, "publishStart": f(start), "eventStart": f(start), "eventEnd": f(end)}]}}})
    print("dates set; state", the_draft()["attributes"]["eventState"])


def submit():
    event = the_draft()
    if not event["attributes"]["territorySchedules"]: raise SystemExit("no dates yet: run dates first")
    if "--go" not in sys.argv: raise SystemExit("would send event " + event["id"] + " to Apple; add --go")
    sub = asc.api("POST", "/reviewSubmissions", {"data": {"type": "reviewSubmissions", "attributes": {"platform": "IOS"},
        "relationships": {"app": {"data": {"type": "apps", "id": asc.APP}}}}})["data"]["id"]
    asc.api("POST", "/reviewSubmissionItems", {"data": {"type": "reviewSubmissionItems", "relationships": {
        "reviewSubmission": {"data": {"type": "reviewSubmissions", "id": sub}}, "appEvent": {"data": {"type": "appEvents", "id": event["id"]}}}}})
    asc.api("PATCH", f"/reviewSubmissions/{sub}", {"data": {"type": "reviewSubmissions", "id": sub, "attributes": {"submitted": True}}})
    print("event sent, review submission", sub)


if __name__ == "__main__":
    {"status": status, "draft": draft, "dates": dates, "submit": submit}[sys.argv[1] if len(sys.argv) > 1 else "status"]()
