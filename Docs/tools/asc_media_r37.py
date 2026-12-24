"""Store pictures and preview video for the chapter 3 (Christmas) release, from Docs/tools/asc_media_r35.py.
The owner's yes, chat, 23 December 2026 night: "release and submit it after you are done" (pictures approved the same
night: "use 3 for journal picture", "for everything else, looks good").

DRY RUN by default: prints what it would delete and upload and checks every file. It only acts with --go.
Never submits.
Used for version 2026.12.23 (build 11), all three sets with --go on 23 December 2026; submitted that night 23:48 PST.
For the next set: copy this file, change SHOTS and VIDEO.

python3 -I Docs/tools/asc_media_r37.py <version> status                 what the version has now (GET only)
python3 -I Docs/tools/asc_media_r37.py <version> screenshots [--go]     iPhone 6.9-inch set (APP_IPHONE_67), final_r37/iphone/*.png, 1320 x 2868
python3 -I Docs/tools/asc_media_r37.py <version> ipad [--go]            iPad 13-inch set (APP_IPAD_PRO_3GEN_129), final_r37/ipad/*.png, 2064 x 2752
python3 -I Docs/tools/asc_media_r37.py <version> preview [--go]         both iPhone preview slots (IPHONE_67, IPHONE_DUO), 886 x 1920, 15 to 30 s
"""
import glob, hashlib, json, os, struct, subprocess, sys, urllib.error, urllib.request

TOOLS = os.path.dirname(os.path.abspath(__file__))   # asc_token.py lives beside this file
TOKEN = subprocess.run(["python3", "-I", os.path.join(TOOLS, "asc_token.py")], capture_output=True, text=True).stdout.strip().splitlines()[-1]
A = "https://api.appstoreconnect.apple.com/v1"
APP = "6755611355"
SHOTS = "/Users/betzthebest/Desktop/Sept/Store/screenshots/final_r37"       # iphone/N_key.png, ipad/N_key.png (final_r37.py)
VIDEO = "/Users/betzthebest/Desktop/Sept/Store/video/FoodTruckCafe_preview_r37.mp4"   # cut_r37.py
SETS = {"screenshots": ("APP_IPHONE_67", "iphone", (1320, 2868)), "ipad": ("APP_IPAD_PRO_3GEN_129", "ipad", (2064, 2752))}

if len(sys.argv) < 2: raise SystemExit(__doc__)
VERSION = sys.argv[1]; what = sys.argv[2] if len(sys.argv) > 2 else "status"; GO = "--go" in sys.argv


def api(method, path, body=None):
    if method != "GET" and not GO: raise SystemExit(f"dry run: refused {method} {path}")
    req = urllib.request.Request(A + path if path.startswith("/") else path, method=method)
    req.add_header("Authorization", "Bearer " + TOKEN); data = None
    if body is not None: req.add_header("Content-Type", "application/json"); data = json.dumps(body).encode()
    try:
        with urllib.request.urlopen(req, data) as r:
            txt = r.read().decode(); return json.loads(txt) if txt else {}
    except urllib.error.HTTPError as e:
        raise SystemExit(f"{method} {path} -> {e.code}: {e.read().decode()[:800]}")


def png_info(path):
    """(width, height, has alpha) from the PNG header: Apple refuses screenshots with an alpha channel."""
    with open(path, "rb") as f: head = f.read(26)
    if head[:8] != b"\x89PNG\r\n\x1a\n": raise SystemExit(f"not a PNG: {path}")
    w, h = struct.unpack(">II", head[16:24]); return w, h, head[25] in (4, 6)


def check_shots(folder, size):
    files = sorted(glob.glob(f"{SHOTS}/{folder}/*.png"))
    if not files: raise SystemExit(f"no pictures in {SHOTS}/{folder}")
    if len(files) > 10: raise SystemExit(f"{len(files)} pictures: Apple takes ten at most")
    for p in files:
        w, h, alpha = png_info(p)
        if (w, h) != size or alpha: raise SystemExit(f"{p}: {w} x {h}, alpha {alpha}; wanted {size[0]} x {size[1]}, no alpha")
    return files


def check_video():
    if not os.path.exists(VIDEO): raise SystemExit(f"no video {VIDEO}")
    out = subprocess.run(["ffprobe", "-v", "error", "-select_streams", "v:0", "-show_entries", "stream=width,height,r_frame_rate,has_b_frames:format=duration",
                          "-of", "json", VIDEO], capture_output=True, text=True).stdout
    d = json.loads(out); s = d["streams"][0]; dur = float(d["format"]["duration"])
    print(f"  video {os.path.basename(VIDEO)}: {s['width']} x {s['height']}, {s['r_frame_rate']} fps, {dur:.2f} s, B-frames {s['has_b_frames']}, {os.path.getsize(VIDEO)} bytes")
    if (s["width"], s["height"]) != (886, 1920) or s["r_frame_rate"] != "30/1": raise SystemExit("video must be 886 x 1920 at 30 fps")
    if not 15.0 <= dur <= 30.0: raise SystemExit("video must last 15 to 30 s (14.5 s failed processing in November)")
    if s["has_b_frames"]: raise SystemExit("video has B-frames: Apple failed to process such a file on 1 December 2026")


def upload_asset(kind, set_type, set_id, path):
    size = os.path.getsize(path); name = os.path.basename(path)
    attrs = {"fileName": name, "fileSize": size}
    if kind == "appPreviews": attrs["mimeType"] = "video/mp4"
    res = api("POST", f"/{kind}", {"data": {"type": kind, "attributes": attrs, "relationships": {set_type: {"data": {"type": set_type + "s", "id": set_id}}}}})
    rid = res["data"]["id"]; blob = open(path, "rb").read()
    for op in res["data"]["attributes"]["uploadOperations"]:
        req = urllib.request.Request(op["url"], data=blob[op["offset"]:op["offset"] + op["length"]], method=op["method"])
        for h in op["requestHeaders"]: req.add_header(h["name"], h["value"])
        with urllib.request.urlopen(req) as r: r.read()
    api("PATCH", f"/{kind}/{rid}", {"data": {"type": kind, "id": rid, "attributes": {"uploaded": True, "sourceFileChecksum": hashlib.md5(blob).hexdigest()}}})
    print(f"  uploaded {name} ({size} bytes) -> {rid}")


vers = api("GET", f"/apps/{APP}/appStoreVersions?filter%5BversionString%5D={VERSION}")["data"]
if not vers: raise SystemExit(f"{VERSION} does not exist (asc_release.py {VERSION} create first)")
VER = vers[0]["id"]; STATE = vers[0]["attributes"].get("appVersionState") or vers[0]["attributes"].get("appStoreState")
LOC = [l for l in api("GET", f"/appStoreVersions/{VER}/appStoreVersionLocalizations")["data"] if l["attributes"]["locale"] == "en-US"][0]["id"]
print(f"version {VERSION} {VER} {STATE}; {'ACTING (--go)' if GO else 'DRY RUN (add --go to act)'}")
if what != "status" and STATE in ("READY_FOR_DISTRIBUTION", "READY_FOR_SALE"): raise SystemExit("that version is LIVE: this script only fills a new version")

if what in SETS:
    dtype, folder, size = SETS[what]; files = check_shots(folder, size)
    old = [s for s in api("GET", f"/appStoreVersionLocalizations/{LOC}/appScreenshotSets")["data"] if s["attributes"]["screenshotDisplayType"] == dtype]
    print(f"  would delete {len(old)} old {dtype} set(s) and upload {len(files)} pictures in this order:" if not GO else f"  replacing {dtype}:")
    for p in files: print("   ", os.path.basename(p), os.path.getsize(p), "bytes")
    if GO:
        for s in old: api("DELETE", f"/appScreenshotSets/{s['id']}"); print("  deleted the old", dtype, "set")
        sid = api("POST", "/appScreenshotSets", {"data": {"type": "appScreenshotSets", "attributes": {"screenshotDisplayType": dtype},
                  "relationships": {"appStoreVersionLocalization": {"data": {"type": "appStoreVersionLocalizations", "id": LOC}}}}})["data"]["id"]
        for p in files: upload_asset("appScreenshots", "appScreenshotSet", sid, p)
elif what == "preview":
    check_video()
    sets = api("GET", f"/appStoreVersionLocalizations/{LOC}/appPreviewSets")["data"]
    for ptype in ("IPHONE_67", "IPHONE_DUO"):                                       # both iPhone preview slots carry the old video
        old = [s for s in sets if s["attributes"]["previewType"] == ptype]
        if not GO: print(f"  would delete {len(old)} old {ptype} preview set(s) and upload the video there"); continue
        for s in old: api("DELETE", f"/appPreviewSets/{s['id']}"); print("  deleted the old preview", ptype)
        sid = api("POST", "/appPreviewSets", {"data": {"type": "appPreviewSets", "attributes": {"previewType": ptype},
                  "relationships": {"appStoreVersionLocalization": {"data": {"type": "appStoreVersionLocalizations", "id": LOC}}}}})["data"]["id"]
        upload_asset("appPreviews", "appPreviewSet", sid, VIDEO)
elif what != "status": raise SystemExit(__doc__)

for s in api("GET", f"/appStoreVersionLocalizations/{LOC}/appScreenshotSets")["data"]:
    shots = api("GET", f"/appScreenshotSets/{s['id']}/appScreenshots")["data"]
    print("screenshots", s["attributes"]["screenshotDisplayType"], len(shots), [(x["attributes"].get("fileName"), (x["attributes"].get("assetDeliveryState") or {}).get("state")) for x in shots])
for s in api("GET", f"/appStoreVersionLocalizations/{LOC}/appPreviewSets")["data"]:
    pv = api("GET", f"/appPreviewSets/{s['id']}/appPreviews")["data"]
    print("preview", s["attributes"]["previewType"], len(pv), [(x["attributes"].get("fileName"), (x["attributes"].get("assetDeliveryState") or {}).get("state"), x["attributes"].get("previewFrameTimeCode")) for x in pv])
