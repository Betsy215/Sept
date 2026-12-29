"""Apple's product page test (product page optimization) for Food Truck Cafe through the App Store Connect API.
Owner's decision 16 December 2026 (one test, three versions) and yes in chat 21 December 2026:
  A = the page as it is (gingham icon, current pictures and video)
  B = sky icon only (alternate icon AppIconSky in the live binary, 2026.12.17)
  C = red strip pictures + video only (Store/screenshots/final_r33, Store/video/FoodTruckCafe_preview_r31.mp4)
Never run create, media, submit or start without the owner's explicit yes in the same conversation.

python3 -I asc_ppo.py status      experiments, treatments, their pictures and state
python3 -I asc_ppo.py create      the experiment with treatments B and C (nothing is sent to review)
python3 -I asc_ppo.py media       upload C's screenshots (iPhone, iPad) and preview
python3 -I asc_ppo.py submit      send the experiment to App Review
python3 -I asc_ppo.py start       start a reviewed experiment
python3 -I asc_ppo.py stop        end the running experiment

The icon-only test (owner's "yes icons", chat, 26 December 2026): the first test was stopped that day because A had got
the cabin pictures on 24 December while B and C kept the pictures they started with. Add --icons to any command:
  A = the page as it is, B = the sky icon; B has NO localization of its own, so it shows the live page's pictures and
  video, whatever they are; half the visitors each (Apple's maximum with one treatment).
python3 -I asc_ppo.py create --icons ; submit --icons (only if status shows reviewRequired true) ; start --icons"""
import hashlib, json, os, subprocess, sys, urllib.error, urllib.request

HERE = os.path.dirname(os.path.abspath(__file__))
TOKEN = subprocess.run(["python3", "-I", os.path.join(HERE, "asc_token.py")], capture_output=True, text=True).stdout.strip().splitlines()[-1]
H = "https://api.appstoreconnect.apple.com"
APP = "6755611355"
NAME = "Icon and pictures, Dec 2026"
TRAFFIC = 66                      # per cent of visitors who see B or C (split evenly); the rest see A. Apple refuses more than 66 with two treatments
ICON = "AppIconSky"
ICONS = "--icons" in sys.argv
if ICONS: sys.argv.remove("--icons"); NAME = "Icon only, Dec 2026"; TRAFFIC = 50
SHOTS = "/Users/betzthebest/Desktop/Sept/Store/screenshots/final_r33"
VIDEO = "/Users/betzthebest/Desktop/Sept/Store/video/FoodTruckCafe_preview_r31.mp4"


def api(method, path, body=None, soft=False):
    req = urllib.request.Request(H + path if path.startswith("/") else path, method=method)
    req.add_header("Authorization", "Bearer " + TOKEN); data = None
    if body is not None: req.add_header("Content-Type", "application/json"); data = json.dumps(body).encode()
    try:
        with urllib.request.urlopen(req, data) as r:
            txt = r.read().decode(); return json.loads(txt) if txt else {}
    except urllib.error.HTTPError as e:
        msg = f"{method} {path} -> {e.code}: {e.read().decode()[:900]}"
        if soft: print(msg); return None
        raise SystemExit(msg)


def experiments():
    return api("GET", f"/v1/apps/{APP}/appStoreVersionExperimentsV2?limit=20")["data"]


def treatments(eid):
    return api("GET", f"/v2/appStoreVersionExperiments/{eid}/appStoreVersionExperimentTreatments")["data"]


def locs(tid):
    return api("GET", f"/v1/appStoreVersionExperimentTreatments/{tid}/appStoreVersionExperimentTreatmentLocalizations")["data"]


def status():
    ex = experiments()
    if not ex: print("no experiment")
    for e in ex:
        print("experiment", e["id"], json.dumps(e["attributes"]))
        for t in treatments(e["id"]):
            print("  treatment", t["id"], json.dumps(t["attributes"])[:300])
            for l in locs(t["id"]):
                print("    loc", l["id"], l["attributes"])
                for s in api("GET", f"/v1/appStoreVersionExperimentTreatmentLocalizations/{l['id']}/appScreenshotSets")["data"]:
                    shots = api("GET", f"/v1/appScreenshotSets/{s['id']}/appScreenshots")["data"]
                    print("      screenshots", s["attributes"]["screenshotDisplayType"], len(shots), [x["attributes"].get("assetDeliveryState", {}).get("state") for x in shots])
                for s in api("GET", f"/v1/appStoreVersionExperimentTreatmentLocalizations/{l['id']}/appPreviewSets")["data"]:
                    pv = api("GET", f"/v1/appPreviewSets/{s['id']}/appPreviews")["data"]
                    print("      preview", s["attributes"]["previewType"], len(pv), [x["attributes"].get("assetDeliveryState", {}).get("state") for x in pv])
    return ex


def upload_asset(kind, set_type, set_id, path):
    size = os.path.getsize(path); name = os.path.basename(path)
    attrs = {"fileName": name, "fileSize": size}
    if kind == "appPreviews": attrs["mimeType"] = "video/mp4"
    res = api("POST", f"/v1/{kind}", {"data": {"type": kind, "attributes": attrs, "relationships": {set_type: {"data": {"type": set_type + "s", "id": set_id}}}}})
    rid = res["data"]["id"]; blob = open(path, "rb").read()
    for op in res["data"]["attributes"]["uploadOperations"]:
        req = urllib.request.Request(op["url"], data=blob[op["offset"]:op["offset"] + op["length"]], method=op["method"])
        for h in op["requestHeaders"]: req.add_header(h["name"], h["value"])
        with urllib.request.urlopen(req) as r: r.read()
    api("PATCH", f"/v1/{kind}/{rid}", {"data": {"type": kind, "id": rid, "attributes": {"uploaded": True, "sourceFileChecksum": hashlib.md5(blob).hexdigest()}}})
    print(f"  uploaded {name} ({size} bytes) -> {rid}")


def same(items, files, kind):
    """True when the set holds exactly these local files. Otherwise empties it: a new treatment localization starts as
    a copy of the live page's pictures (seen 21 December 2026), and those copies are the treatment's own records."""
    want = [hashlib.md5(open(f, "rb").read()).hexdigest() for f in files]
    if [x["attributes"].get("sourceFileChecksum") for x in items] == want: return True
    for x in items: api("DELETE", f"/v1/{kind}/{x['id']}"); print("  removed the copy of", x["attributes"].get("fileName"))
    return False


def mine():
    ex = [e for e in experiments() if e["attributes"]["name"] == NAME]
    if not ex: raise SystemExit("the experiment does not exist: run create first")
    return ex[0]


what = sys.argv[1] if len(sys.argv) > 1 else "status"
if what == "status":
    status()
    live = api("GET", f"/v1/apps/{APP}/appStoreVersions?filter[appStoreState]=READY_FOR_SALE&limit=1")["data"]
    for v in live:
        print("live", v["attributes"]["versionString"], v["id"])
        for l in api("GET", f"/v1/appStoreVersions/{v['id']}/appStoreVersionLocalizations")["data"]:
            sets = api("GET", f"/v1/appStoreVersionLocalizations/{l['id']}/appScreenshotSets")["data"]
            pvs = api("GET", f"/v1/appStoreVersionLocalizations/{l['id']}/appPreviewSets")["data"]
            print("  ", l["attributes"]["locale"], [s["attributes"]["screenshotDisplayType"] for s in sets], [s["attributes"]["previewType"] for s in pvs])
elif what == "create":
    if [e for e in experiments() if e["attributes"]["name"] == NAME]: raise SystemExit("it exists already")
    e = api("POST", "/v2/appStoreVersionExperiments", {"data": {"type": "appStoreVersionExperiments",
            "attributes": {"name": NAME, "platform": "IOS", "trafficProportion": TRAFFIC},
            "relationships": {"app": {"data": {"type": "apps", "id": APP}}}}})["data"]
    print("experiment", e["id"], e["attributes"])
    for name, icon in ((("B sky icon", ICON),) if ICONS else (("B sky icon", ICON), ("C red strip pictures", None))):
        attrs = {"name": name}
        if icon: attrs["appIconName"] = icon
        t = api("POST", "/v1/appStoreVersionExperimentTreatments", {"data": {"type": "appStoreVersionExperimentTreatments", "attributes": attrs,
                "relationships": {"appStoreVersionExperimentV2": {"data": {"type": "appStoreVersionExperiments", "id": e["id"]}}}}})["data"]
        print("treatment", t["id"], t["attributes"])
    status()
elif what == "media":
    e = mine(); c = [t for t in treatments(e["id"]) if t["attributes"]["name"].startswith("C ")][0]
    ls = [l for l in locs(c["id"]) if l["attributes"]["locale"] == "en-US"]
    lid = ls[0]["id"] if ls else api("POST", "/v1/appStoreVersionExperimentTreatmentLocalizations", {"data": {"type": "appStoreVersionExperimentTreatmentLocalizations",
            "attributes": {"locale": "en-US"}, "relationships": {"appStoreVersionExperimentTreatment": {"data": {"type": "appStoreVersionExperimentTreatments", "id": c["id"]}}}}})["data"]["id"]
    rel = {"appStoreVersionExperimentTreatmentLocalization": {"data": {"type": "appStoreVersionExperimentTreatmentLocalizations", "id": lid}}}
    have = {s["attributes"]["screenshotDisplayType"]: s["id"] for s in api("GET", f"/v1/appStoreVersionExperimentTreatmentLocalizations/{lid}/appScreenshotSets")["data"]}
    for dtype, prefix in (("APP_IPHONE_67", "iphone"), ("APP_IPAD_PRO_3GEN_129", "ipad")):
        files = [f"{SHOTS}/{prefix}-0{i}.png" for i in range(1, 8)]
        if dtype in have and same(api("GET", f"/v1/appScreenshotSets/{have[dtype]}/appScreenshots")["data"], files, "appScreenshots"): print(dtype, "is the red strip set already"); continue
        sid = have.get(dtype) or api("POST", "/v1/appScreenshotSets", {"data": {"type": "appScreenshotSets", "attributes": {"screenshotDisplayType": dtype}, "relationships": rel}})["data"]["id"]
        for i in range(1, 8): upload_asset("appScreenshots", "appScreenshotSet", sid, f"{SHOTS}/{prefix}-0{i}.png")
    havep = {s["attributes"]["previewType"]: s["id"] for s in api("GET", f"/v1/appStoreVersionExperimentTreatmentLocalizations/{lid}/appPreviewSets")["data"]}
    for ptype in sys.argv[2:] or ["IPHONE_67"]:
        if ptype in havep and same(api("GET", f"/v1/appPreviewSets/{havep[ptype]}/appPreviews")["data"], [VIDEO], "appPreviews"): print(ptype, "is the red strip video already"); continue
        sid = havep.get(ptype) or api("POST", "/v1/appPreviewSets", {"data": {"type": "appPreviewSets", "attributes": {"previewType": ptype}, "relationships": rel}})["data"]["id"]
        upload_asset("appPreviews", "appPreviewSet", sid, VIDEO)
    status()
elif what == "submit":
    e = mine()
    for t in ([] if ICONS else treatments(e["id"])):          # every treatment needs the same locales ("Treatments have different locales!"); a new one copies the live pictures
        if not [l for l in locs(t["id"]) if l["attributes"]["locale"] == "en-US"]:
            api("POST", "/v1/appStoreVersionExperimentTreatmentLocalizations", {"data": {"type": "appStoreVersionExperimentTreatmentLocalizations",
                "attributes": {"locale": "en-US"}, "relationships": {"appStoreVersionExperimentTreatment": {"data": {"type": "appStoreVersionExperimentTreatments", "id": t["id"]}}}}})
            print("added en-US to", t["attributes"]["name"])
    if e["attributes"]["trafficProportion"] != TRAFFIC:
        api("PATCH", f"/v2/appStoreVersionExperiments/{e['id']}", {"data": {"type": "appStoreVersionExperiments", "id": e["id"], "attributes": {"trafficProportion": TRAFFIC}}})
    subs = [s for s in api("GET", f"/v1/reviewSubmissions?filter[app]={APP}&filter[state]=READY_FOR_REVIEW&filter[platform]=IOS")["data"]]
    sub = subs[0]["id"] if subs else api("POST", "/v1/reviewSubmissions", {"data": {"type": "reviewSubmissions", "attributes": {"platform": "IOS"},
            "relationships": {"app": {"data": {"type": "apps", "id": APP}}}}})["data"]["id"]
    # soft: on a second try the experiment is in the open submission already (26 December 2026: Apple takes two
    # submissions into review at a time, "MAX_IN_REVIEW_SUBMISSIONS_PER_PLATFORM_LIMIT_REACHED"; the release and the
    # event filled both, so the test's submission stayed open, READY_FOR_REVIEW, until one was through)
    items = api("GET", f"/v1/reviewSubmissions/{sub}/items?limit=10&include=appStoreVersionExperimentV2")["data"]
    ours = [i for i in items if (((i.get("relationships") or {}).get("appStoreVersionExperimentV2") or {}).get("data") or {}).get("id") == e["id"]]
    if len(items) > len(ours): raise SystemExit(f"the open review submission {sub} holds something else too: look at it first")   # 28 December 2026
    if not ours:
        api("POST", "/v1/reviewSubmissionItems", {"data": {"type": "reviewSubmissionItems", "relationships": {
            "reviewSubmission": {"data": {"type": "reviewSubmissions", "id": sub}},
            "appStoreVersionExperimentV2": {"data": {"type": "appStoreVersionExperiments", "id": e["id"]}}}}})
    r = api("PATCH", f"/v1/reviewSubmissions/{sub}", {"data": {"type": "reviewSubmissions", "id": sub, "attributes": {"submitted": True}}})
    print("submitted", sub, r["data"]["attributes"]); status()
elif what in ("start", "stop"):
    e = mine()
    r = api("PATCH", f"/v2/appStoreVersionExperiments/{e['id']}", {"data": {"type": "appStoreVersionExperiments", "id": e["id"], "attributes": {"started": what == "start"}}})
    print(r["data"]["attributes"])
