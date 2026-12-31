"""Run a C# recipe in the worktree's editor: python3 wt.py file.cs [KEY=VALUE ...] ; or: python3 wt.py shot NAME ; python3 wt.py call TOOL JSON"""
import signal; signal.alarm(120)   # a lost answer must not hold a whole test (24 December 2026)
import sys, os, json, time
os.environ["UNITY_INSTANCE"] = "recipe-flow@029760515f11e7fe"
sys.path.insert(0, "/Users/betzthebest/Desktop/Sept/FoodTruckCafe/.claude/worktrees/recipe-flow/Docs/tools")
import unity_mcp as U
def call(tool, args):
    for k in range(8):
        out = U.call(tool, args)
        if "not found" in out or "no_unity_session" in out or out.strip() in ("", "(no response)") or "Missing session ID" in out or "ERROR" in out[:6]:
            if os.path.exists(U.SESS): os.remove(U.SESS)
            time.sleep(3); continue
        return out
    return out
if sys.argv[1] == "shot":
    print(call("manage_camera", {"action": "screenshot", "screenshot_file_name": sys.argv[2], "properties": {"include_image": False}})[:300])
elif sys.argv[1] == "call":
    print(call(sys.argv[2], json.loads(sys.argv[3]) if len(sys.argv) > 3 else {})[:1500])
else:
    c = open(sys.argv[1]).read()
    for kv in sys.argv[2:]:
        k, _, v = kv.partition("="); c = c.replace(k, v)
    out = call("execute_code", {"action": "execute", "code": c})
    try: print(json.loads(out)["data"]["result"])
    except Exception: print(out[:2500])
