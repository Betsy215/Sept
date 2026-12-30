"""Release a new App Store version of Food Truck Cafe through the App Store Connect API (first written for 26.10.18, 25 October 2026).
Never run `create` or `submit` without the owner's explicit yes in the same conversation.

python3 -I asc_release.py <version> status            what exists for that version (and the newest builds)
python3 -I asc_release.py <version> create            create the version (MANUAL release), copy every text of the live version, set WHATS_NEW
python3 -I asc_release.py <version> build <n>         attach TestFlight build <n> of that version (must be VALID)
python3 -I asc_release.py <version> whatsnew <file>  set the version's What's New to the text in <file> (the owner's words)
python3 -I asc_release.py <version> subtitle          set NAME and SUBTITLE of the US page on the app info being edited (after create)
python3 -I asc_release.py <version> page <locale>     make or update one more language page from PAGES (after create): name, subtitle, keywords of its own, the rest as the US page
python3 -I asc_release.py <version> promo-live        set PROMO_TEXT on the live version now (no review)
python3 -I asc_release.py <version> auto              release by itself once approved (AFTER_APPROVAL; owner's yes, 24 November 2026)
python3 -I asc_release.py <version> submit            create the review submission with the version and submit it
python3 -I asc_release.py <version> release           release an approved version (PENDING_DEVELOPER_RELEASE) to the store
python3 -I asc_release.py <version> cancel            pull the version's waiting review submission (it becomes DEVELOPER_REJECTED; owner's yes)
python3 -I asc_release.py <version> reviewnotes <file>   the notes for Apple's reviewer (store_texts/review_notes_next.txt)
python3 -I asc_release.py <version> rename <new>      give a not-yet-live version record a new version string (texts, header, screenshots stay)

Screenshots and previews are copied by App Store Connect from the previous version when a version is created;
use asc_fill.py to replace them. The privacy label has no API. The token helper is asc_token.py beside this file."""
import json, os, subprocess, sys, urllib.error, urllib.request

A = "https://api.appstoreconnect.apple.com/v1"
APP = "6755611355"
TOKEN = subprocess.run(["python3", "-I", os.path.join(os.path.dirname(os.path.abspath(__file__)), "asc_token.py")],
                       capture_output=True, text=True).stdout.strip().splitlines()[-1]

WHATS_NEW = "Guests at the beach wait a little longer, new prices in the shop, smoother taps. Bug fixes."   # 2026.12.30: the text the owner ticked on the report (box mk.mk45.newshort, 30 December 2026; their note: "for item 4 : i ticked")
WHATS_NEW_2026_12_29 = "The cafe has grown: more game days to play, more shop items, snowflakes mechanism in chapter 3. Styles updates. Bug fixes."   # 2026.12.29: the text of 2026.12.28 with "Bug fixes." added (the owner in chat, 29 December 2026: "can we keep the same waht's new text", "just add - bug fixes")
WHATS_NEW_2026_12_28 = "The cafe has grown: more game days to play, more shop items, snowflakes mechanism in chapter 3. Styles updates."   # 2026.12.28: the owner's words of 28 December 2026 (chat); only the space before the colon taken out
WHATS_NEW_2026_12_25 = "Come in from the snow! The cabin cafe is open: decorate Christmas cookies and pour hot cocoa. New recipes now show you how they are made, new customers join as the days go by, and quick service earns your stars."   # 2026.12.24 and 2026.12.25 (owner, 25 December: "for what's new, keep the same as last time"): the owner's ticks of 24 December 2026 (What's New B; "The new texts are good" on the old-and-new picture)
WHATS_NEW_2026_12_23 = "Chapter 3 is here: a cozy winter cafe! Decorate Christmas cookies in nine new designs, serve milk and hot cocoa, and watch the snow fall from the window seat. Open new chapters with stars, follow the truck on the new game map, and learn a new recipe as the days go by."   # 2026.12.23: the text the owner ticked "Text is good" on the report (23 December 2026; chat that night: "don't change other texts, just change what's new"); "nine" was "ten" in the ticked text, my miscount (Chapter3Proto.Designs has nine), corrected and told on the report
WHATS_NEW_2026_12_17 = "Winter outfits for customers.\nBug fixing."   # 2026.12.17: built from the owner's own words (30 Nov "New outfits for customers.", 17 Dec "bug fixing"; chat 17 Dec: "wrap up the winter customer sprites, apply ... ship it")
WHATS_NEW_2026_12_16 = "Bug fixing."   # 2026.12.16: the owner's words of 17 December 2026 (chat: what's new "bug fixing"; capital and full stop mine)
WHATS_NEW_2026_12_09 = "Update visual and light effect."   # 2026.12.09: the owner's words of 9 December 2026 (report box qa.ship1209.words: ship with this text : "update visual and light effect"; capital and full stop mine)
WHATS_NEW_2026_12_07 = "Change game balance, update promotional texts."   # 2026.12.07: the owner's words of 7 December 2026
WHATS_NEW_2026_11_30 = "New outfits for customers.\nNew deco item for kitchen.\nUI changes and bug fixes."   # 2026.11.30: the owner's words of 30 November 2026
WHATS_NEW_2026_11_24 = "Bonus days;\nNew stamps on receipt;\nAdd table drops;\nCandy jar from day 3;\nCandy and the yoga lady fill flowers to full;\nUnlock chapter2 on day9;\nTune day lengths;\nResize menu stickers;\nBug fixes."   # 2026.11.24: the owner's words of 24 November 2026
WHATS_NEW_2026_11_23 = "New kitchen flow for baking.\nAdd more kitchen equipments.\nGift for chapter2.\nChapter1 day9 rewards.\nSpeed indicator on receipts."   # 2026.11.23: the owner's words of 23 November 2026 ("What's new: ...")
WHATS_NEW_2026_11_20 = "New look for shop;\nAdd a journal;\nAdd a new kitchen upgrade;\nNew looks for UI;"   # 2026.11.20: the owner's words of 20 November 2026 (set with `whatsnew`)
WHATS_NEW_2611_18 = "Add cookies collection.\nNew feature for kitchen, allow customization in kitchen.\nNew design for choux and blender.\nAdd labels for new item."   # 2026.11.18: the owner's words of 18 November 2026 (set with `whatsnew`)
WHATS_NEW_2611_22 = "Hire new staff.\nNew sound effects.\nRemove ads feature.\nNew swipe gesture and pulling handle for kitchen."   # 26.11.22: the owner's words of 15 November 2026 ("What's new for today's release"). 26.11.21 was "Bug fixes"; 26.11.13: "- Tune balance\n- Night decorations\n- Added star as a currency in shop\n- Sprites tune"
PROMO_TEXT = "Now open: a warm cozy cabin! Decorate winter cookies, pour hot cocoa and watch the snow fall. Bake, brew and grow your cute food truck cafe, one sweet day at a time."   # owner's tick and "yes change it" in chat, 24 December 2026; on the live page since then
PROMO_TEXT_2026_12_07 = "Now open at the beach: crack coconuts, scoop ice cream and serve a sunny crowd! Bake, brew, hire staff, decorate your kitchen and grow your cozy food truck."   # owner ticked mk.store1205b.promo, 7 December 2026 ("hire staff" added on their word); "" keeps the live one
PROMO_TEXT_2026_11_24 = "Run a tiny bakery truck: brew coffee, bake bread and cake, gather fresh ingredients, hire staff, upgrade your kitchen, grow your bakery along the way!"   # owner, 24 November 2026
# Whole-text replacements (owner's ticks mk.store1205b.desc/keys/sub, 7 December 2026). DESCRIPTION_FILE wins over DESCRIPTION_EDITS.
DESCRIPTION_FILE = os.path.join(os.path.dirname(os.path.abspath(__file__)), "store_texts", "description_next.txt")   # "" keeps the live one
KEYWORDS = "coffee,shop,kitchen,chef,tycoon,barista,waffle,ice,cream,cookie,maker,baking,dessert,sweet,bread"   # "" keeps the live one. 2026.12.30, with the new name (owner's note of 30 December 2026: "for item 1, go with your pick in this release")
KEYWORDS_2026_12_07 = "restaurant,kitchen,chef,coffee,dessert,cake,pastry,diner,cute,sweet,waffle,ice,cream,time,management"   # live from 2026.12.07 to 2026.12.29
NAME = "Cozy Cooking: Food Truck Cafe"   # the US page's name, app info (not the version); set with `subtitle` after `create`; "" = no change. "Food Truck Cafe" until 2026.12.29
SUBTITLE = "Cute Relaxing Bakery Simulator"   # app info (not the version); set with `subtitle` after `create`; "" = no change. "Cozy Cooking & Bakery Tycoon" from 2026.12.07 to 2026.12.29
# More language pages (owner, 30 December 2026: "for 2, yes build it"). English (UK) is what every country but the US and Canada sees first.
# Each page: name, subtitle and keywords of its own; description, promotional text, What's New and links as the US page; no pictures of its own (the US ones show).
PAGES = {"en-GB": {"name": "Food Truck Cafe Simulator", "subtitle": "Cute Bakery & Cookie Maker",
                   "keywords": "cozy,cosy,cooking,relaxing,waffle,barista,coffee,shop,dessert,cake,picnic,offline,ice,cream,baking"}}
DESCRIPTION_EDITS = {}   # 2026.11.30: none (the edits of 24 November 2026 are in the live text already)
# DESCRIPTION_EDITS = {"serve two customers at a time from morning to night": "serve customers from morning to night",
#                      "and invite new regulars to your truck.": "and invite new regulars to your truck. Hire staff with your stars to help keep every customer happy."}  # owner, 24 November 2026  # {"old words": "new words"}; filled only on the owner's tick, e.g. the "two customers" line


def api(method, path, body=None):
    req = urllib.request.Request(A + path if path.startswith("/") else path, method=method)
    req.add_header("Authorization", "Bearer " + TOKEN)
    data = None
    if body is not None:
        req.add_header("Content-Type", "application/json"); data = json.dumps(body).encode()
    try:
        with urllib.request.urlopen(req, data) as r:
            txt = r.read().decode()
            return json.loads(txt) if txt else {}
    except urllib.error.HTTPError as e:
        raise SystemExit(f"{method} {path} -> {e.code}: {e.read().decode()[:800]}")


def q(path):
    return path.replace("[", "%5B").replace("]", "%5D")


def versions():
    d = api("GET", q(f"/apps/{APP}/appStoreVersions?limit=10&fields[appStoreVersions]=versionString,appVersionState,createdDate,releaseType&include=build&fields[builds]=version"))
    return d["data"]


def find_version(v):
    for x in versions():
        if x["attributes"]["versionString"] == v:
            return x
    return None


def live_version():
    for x in versions():
        if x["attributes"]["appVersionState"] == "READY_FOR_DISTRIBUTION":
            return x
    raise SystemExit("no live version found")


def localizations(ver_id):
    return api("GET", f"/appStoreVersions/{ver_id}/appStoreVersionLocalizations")["data"]


def localization(ver_id, locale="en-US"):
    for l in localizations(ver_id):
        if l["attributes"]["locale"] == locale:
            return l
    if locale != "en-US": return None
    raise SystemExit("no en-US localization")


def edit_info():
    """The app info that is being edited (state PREPARE_FOR_SUBMISSION once a new version exists); name and subtitle live there."""
    infos = api("GET", f"/apps/{APP}/appInfos")["data"]
    live_states = ("READY_FOR_DISTRIBUTION", "READY_FOR_SALE")
    edit = [i for i in infos if (i["attributes"].get("appStoreState") or i["attributes"].get("state")) not in live_states]
    if not edit: raise SystemExit("no editable app info: create the version first")
    return edit[0]["id"], api("GET", f"/appInfos/{edit[0]['id']}/appInfoLocalizations")["data"]


def builds_of(v):
    d = api("GET", q(f"/builds?filter[app]={APP}&sort=-uploadedDate&limit=10&fields[builds]=version,uploadedDate,processingState,preReleaseVersion&include=preReleaseVersion&fields[preReleaseVersions]=version"))
    pre = {i["id"]: i["attributes"]["version"] for i in d.get("included", [])}
    out = []
    for b in d["data"]:
        pv = pre.get((b["relationships"]["preReleaseVersion"]["data"] or {}).get("id"))
        if pv == v:
            out.append((b["attributes"]["version"], b["attributes"]["processingState"], b["attributes"]["uploadedDate"], b["id"]))
    return out


if __name__ == "__main__":
    v, what = sys.argv[1], (sys.argv[2] if len(sys.argv) > 2 else "status")
    ver = find_version(v)

    if what == "status":
        # The list call's fields[] filter drops the build link, so ask the version for its build (10 Dec 2026: it printed "build none" for an attached build)
        att = (api("GET", q(f"/appStoreVersions/{ver['id']}/build?fields[builds]=version")).get("data") or {}) if ver else {}
        print("version", v, ":", "none" if not ver else f"{ver['id']} {ver['attributes']['appVersionState']} attached build {(att.get('attributes') or {}).get('version', 'none')} {att.get('id', '')}")
        for b in builds_of(v):
            print("  build", *b)
        if ver:
            for loc in localizations(ver["id"]):
                print(f"  {loc['attributes']['locale']} whatsNew:", (loc["attributes"].get("whatsNew") or "").replace("\n", " / "), "| keywords:", loc["attributes"].get("keywords"))
        for i in api("GET", f"/apps/{APP}/appInfos")["data"]:
            for l in api("GET", f"/appInfos/{i['id']}/appInfoLocalizations")["data"]:
                print("  page", i["attributes"].get("appStoreState") or i["attributes"].get("state"), l["attributes"]["locale"], "|", l["attributes"].get("name"), "|", l["attributes"].get("subtitle"))

    elif what == "create":
        if ver: raise SystemExit(f"{v} already exists: {ver['id']}")
        live = live_version(); src = localization(live["id"])["attributes"]
        res = api("POST", "/appStoreVersions", {"data": {"type": "appStoreVersions", "attributes": {"platform": "IOS", "versionString": v, "releaseType": "MANUAL", "copyright": "© 2026 BetzzzGame"},
                 "relationships": {"app": {"data": {"type": "apps", "id": APP}}}}})
        vid = res["data"]["id"]; print("created", v, vid)
        loc = localization(vid)
        desc = open(DESCRIPTION_FILE).read().strip() if DESCRIPTION_FILE else src["description"]
        for old, new in DESCRIPTION_EDITS.items():
            assert old in desc, old
            desc = desc.replace(old, new)
        attrs = {"description": desc, "keywords": KEYWORDS or src["keywords"], "promotionalText": PROMO_TEXT or src["promotionalText"], "whatsNew": WHATS_NEW,
                 "supportUrl": src.get("supportUrl"), "marketingUrl": src.get("marketingUrl")}
        attrs = {k: val for k, val in attrs.items() if val}
        api("PATCH", f"/appStoreVersionLocalizations/{loc['id']}", {"data": {"type": "appStoreVersionLocalizations", "id": loc["id"], "attributes": attrs}})
        print("texts copied from", live["attributes"]["versionString"], "; whatsNew:", repr(WHATS_NEW) or "left empty", "; description edits:", len(DESCRIPTION_EDITS))
        sets = api("GET", f"/appStoreVersionLocalizations/{loc['id']}/appScreenshotSets")["data"]
        print("screenshot sets on the new version:", [s["attributes"]["screenshotDisplayType"] for s in sets])
        print("NOW: set the store header on this version in the web UI (Header > Browse Assets > header_E3_upload.png); it does not carry over")

    elif what == "subtitle":
        # the subtitle lives on the app info that is being edited (state PREPARE_FOR_SUBMISSION once a new version exists)
        _, locs = edit_info()
        loc = [l for l in locs if l["attributes"]["locale"] == "en-US"][0]
        print("was:", loc["attributes"].get("name"), "|", loc["attributes"].get("subtitle"))
        attrs = {k: val for k, val in (("name", NAME), ("subtitle", SUBTITLE)) if val}
        assert all(len(val) <= 30 for val in attrs.values()), "30 letters at most"
        api("PATCH", f"/appInfoLocalizations/{loc['id']}", {"data": {"type": "appInfoLocalizations", "id": loc["id"], "attributes": attrs}})
        print("set:", attrs)

    elif what == "page":
        # One more language page (30 December 2026). The version's part first: Apple then adds the language to the app info by itself.
        if not ver: raise SystemExit(f"{v} does not exist; run create first")
        locale = sys.argv[3]; page = PAGES[locale]
        assert len(page["name"]) <= 30 and len(page["subtitle"]) <= 30 and len(page["keywords"]) <= 100, "name and subtitle 30, keywords 100"
        us = localization(ver["id"])["attributes"]
        attrs = {"description": us["description"], "keywords": page["keywords"], "promotionalText": us.get("promotionalText"), "whatsNew": us.get("whatsNew"),
                 "supportUrl": us.get("supportUrl"), "marketingUrl": us.get("marketingUrl")}
        attrs = {k: val for k, val in attrs.items() if val}
        loc = localization(ver["id"], locale)
        if loc:
            api("PATCH", f"/appStoreVersionLocalizations/{loc['id']}", {"data": {"type": "appStoreVersionLocalizations", "id": loc["id"], "attributes": attrs}})
        else:
            loc = api("POST", "/appStoreVersionLocalizations", {"data": {"type": "appStoreVersionLocalizations", "attributes": dict(attrs, locale=locale),
                      "relationships": {"appStoreVersion": {"data": {"type": "appStoreVersions", "id": ver["id"]}}}}})["data"]
        print("version page", locale, loc["id"], "| keywords:", page["keywords"])
        info_id, locs = edit_info()
        us_info = [l for l in locs if l["attributes"]["locale"] == "en-US"][0]["attributes"]
        iattrs = {"name": page["name"], "subtitle": page["subtitle"], "privacyPolicyUrl": us_info.get("privacyPolicyUrl")}
        iattrs = {k: val for k, val in iattrs.items() if val}
        mine = [l for l in locs if l["attributes"]["locale"] == locale]
        if mine:
            api("PATCH", f"/appInfoLocalizations/{mine[0]['id']}", {"data": {"type": "appInfoLocalizations", "id": mine[0]["id"], "attributes": iattrs}})
        else:
            api("POST", "/appInfoLocalizations", {"data": {"type": "appInfoLocalizations", "attributes": dict(iattrs, locale=locale),
                "relationships": {"appInfo": {"data": {"type": "appInfos", "id": info_id}}}}})
        print("app info", locale, "|", page["name"], "|", page["subtitle"])
        sets = api("GET", f"/appStoreVersionLocalizations/{loc['id']}/appScreenshotSets")["data"]
        print("picture sets of its own:", [s["attributes"]["screenshotDisplayType"] for s in sets], "(none = the US pictures show)")

    elif what == "promo-live":
        # promotional text changes on the live version at once, without review
        loc = localization(live_version()["id"])
        api("PATCH", f"/appStoreVersionLocalizations/{loc['id']}", {"data": {"type": "appStoreVersionLocalizations", "id": loc["id"], "attributes": {"promotionalText": PROMO_TEXT}}})
        print("live promotional text set:", PROMO_TEXT)

    elif what == "build":
        if not ver: raise SystemExit(f"{v} does not exist; run create first")
        n = sys.argv[3]
        chosen = [b for b in builds_of(v) if b[0] == n and b[1] == "VALID"]
        if not chosen: raise SystemExit(f"build {n} of {v} not VALID: {builds_of(v)}")
        api("PATCH", f"/appStoreVersions/{ver['id']}/relationships/build", {"data": {"type": "builds", "id": chosen[0][3]}})
        print("attached build", n, chosen[0][3])

    elif what == "whatsnew":
        if not ver: raise SystemExit(f"{v} does not exist")
        text = open(sys.argv[3]).read().strip()
        for loc in localizations(ver["id"]):   # every language page carries the same words
            api("PATCH", f"/appStoreVersionLocalizations/{loc['id']}", {"data": {"type": "appStoreVersionLocalizations", "id": loc["id"], "attributes": {"whatsNew": text}}})
            print("whatsNew set:", loc["attributes"]["locale"], text.replace("\n", " / "))

    elif what == "reviewnotes":
        # Notes for the reviewer: Apple wants new features named one by one (guideline 2.3.1(a), 24 December 2026)
        if not ver: raise SystemExit(f"{v} does not exist")
        text = open(sys.argv[3]).read().strip(); assert len(text) <= 4000, "Apple takes 4,000 characters"
        det = api("GET", f"/appStoreVersions/{ver['id']}/appStoreReviewDetail").get("data")
        if not det: raise SystemExit("no review detail on this version yet: open its page in App Store Connect once")
        api("PATCH", f"/appStoreReviewDetails/{det['id']}", {"data": {"type": "appStoreReviewDetails", "id": det["id"], "attributes": {"notes": text}}})
        print("review notes set:", len(text), "characters")

    elif what == "auto":
        if not ver: raise SystemExit(f"{v} does not exist")
        api("PATCH", f"/appStoreVersions/{ver['id']}", {"data": {"type": "appStoreVersions", "id": ver["id"], "attributes": {"releaseType": "AFTER_APPROVAL"}}})
        print("release type AFTER_APPROVAL for", v)

    elif what == "submit":
        if not ver: raise SystemExit(f"{v} does not exist")
        # reuse an open, not yet submitted submission (a failed try leaves one; 26 October 2026)
        open_ = api("GET", q(f"/apps/{APP}/reviewSubmissions?filter[platform]=IOS&filter[state]=READY_FOR_REVIEW"))["data"]
        if open_: sid = open_[0]["id"]; print("reusing review submission", sid)
        else:
            res = api("POST", "/reviewSubmissions", {"data": {"type": "reviewSubmissions", "attributes": {"platform": "IOS"},
                     "relationships": {"app": {"data": {"type": "apps", "id": APP}}}}})
            sid = res["data"]["id"]; print("review submission", sid)
        # an open submission may hold something else (the icon test waited in one on 26 December 2026): only this version goes
        items = api("GET", f"/reviewSubmissions/{sid}/items?include=appStoreVersion")["data"]
        ours = [i for i in items if ((i.get("relationships") or {}).get("appStoreVersion") or {}).get("data", None) and i["relationships"]["appStoreVersion"]["data"]["id"] == ver["id"]]
        if len(items) > len(ours): raise SystemExit(f"the open review submission {sid} holds something else too: look at it first")
        if not ours: api("POST", "/reviewSubmissionItems", {"data": {"type": "reviewSubmissionItems",
            "relationships": {"reviewSubmission": {"data": {"type": "reviewSubmissions", "id": sid}},
                              "appStoreVersion": {"data": {"type": "appStoreVersions", "id": ver["id"]}}}}})
        api("PATCH", f"/reviewSubmissions/{sid}", {"data": {"type": "reviewSubmissions", "id": sid, "attributes": {"submitted": True}}})
        print("submitted", v)
        print("When it goes live: check the live version page shows 1 of 1 Header Asset, else pick header_E3 again and Publish")

    elif what == "cancel":
        # 17 Dec 2026: 2026.12.16 was pulled from review so one build with the winter outfits could replace it
        subs = api("GET", q(f"/apps/{APP}/reviewSubmissions?filter[platform]=IOS&filter[state]=WAITING_FOR_REVIEW,IN_REVIEW,UNRESOLVED_ISSUES"))["data"]
        if not subs: raise SystemExit("no waiting review submission")
        for sub in subs:
            api("PATCH", f"/reviewSubmissions/{sub['id']}", {"data": {"type": "reviewSubmissions", "id": sub["id"], "attributes": {"canceled": True}}})
            print("review submission canceled", sub["id"], sub["attributes"].get("state"))

    elif what == "rename":
        if not ver: raise SystemExit(f"{v} does not exist")
        new = sys.argv[3]
        api("PATCH", f"/appStoreVersions/{ver['id']}", {"data": {"type": "appStoreVersions", "id": ver["id"], "attributes": {"versionString": new}}})
        print("renamed", v, "->", new, ver["id"])

    elif what == "release":
        if not ver: raise SystemExit(f"{v} does not exist")
        res = api("POST", "/appStoreVersionReleaseRequests", {"data": {"type": "appStoreVersionReleaseRequests",
                 "relationships": {"appStoreVersion": {"data": {"type": "appStoreVersions", "id": ver["id"]}}}}})
        print("release requested", res["data"]["id"])
