"""Plays chapter 1's tutorial in the worktree's window-less editor and takes a picture of every line.
  python3 run_tut.py ipad|iphone OUTDIR      (editor in play mode at that size; new game: launch.cs, 6 s, day1.cs)
Prints game time and line; gap.png is the wait after "Swipe back to serve"."""
import sys, time, json, os
HERE = os.path.dirname(os.path.abspath(__file__)); os.environ["UNITY_INSTANCE"] = "recipe-flow@029760515f11e7fe"
sys.path.insert(0, os.path.join(HERE, "..", "..")); import unity_mcp as U
dev, out = sys.argv[1], os.path.abspath(sys.argv[2]); os.makedirs(out, exist_ok=True)
w, h = {"ipad": (2064, 2752), "iphone": (1320, 2868)}[dev]
ts = open(HERE + "/tutstep_time.cs").read()
shot = open(HERE + "/shot_notes.cs").read().replace("OUTDIR", out).replace("WIDE", str(w)).replace("HIGH", str(h))
def ex(code):
    for _ in range(6):
        o = U.call("execute_code", {"action": "execute", "code": code})
        try: return json.loads(o)["data"]["result"]
        except Exception: time.sleep(1)
    return "ERR " + o[:200]
last = words0 = None; n = 0; t0 = time.time(); since = t0
while time.time() - t0 < 240:
    r = ex(ts.replace("TAPNOW", "false").replace("PRESSEND", "false")); key = r.split("|", 1)[-1]; words = key.split("|")[-1]
    if key != last:
        print(r)
        if words and words != words0: time.sleep(0.5); n += 1; ex(shot.replace("NAME", "t%02d" % n)); words0 = words
        elif key == "T|wait|" and words0 == "Swipe back to serve": time.sleep(2.2); ex(shot.replace("NAME", "gap"))
        last = key; since = time.time()
    if "endcard" in key or ("T|none" in key and time.time() - t0 > 40): break
    if "pending" in key and time.time() - since > 0.8: ex(ts.replace("TAPNOW", "true").replace("PRESSEND", "false")); time.sleep(0.2)
    time.sleep(0.12)
