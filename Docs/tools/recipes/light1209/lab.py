import sys, os, re, time
sys.path.insert(0, "/Users/betzthebest/Desktop/Sept/FoodTruckCafe/Docs/tools")
import unity_mcp as U
P = "/Users/betzthebest/Desktop/Sept/FoodTruckCafe"; RC = P + "/Docs/tools/recipes"; OUT = "/Users/betzthebest/Desktop/Sept/Store/light_2026-12-09"
def clear():
    if os.path.exists(P + "/Docs/tools/.mcp_session"): os.remove(P + "/Docs/tools/.mcp_session")
def call(*a):
    for i in range(6):
        try:
            r = U.call(*a)
            if "no_unity_session" in r: raise Exception("nosess")
            return r
        except Exception as e:
            clear(); time.sleep(4)
    return "FAILED"
def res(t):
    m = re.search(r'"result":"(.*?)","compiler"', t); return m.group(1) if m else t[-700:]
def ex(code): return res(call("execute_code", {"action": "execute", "code": code}))
def exf(path): return ex(open(path).read())
def log(*a): print(time.strftime("%H:%M:%S"), *a, flush=True)
def shot(name):
    call("manage_camera", {"action": "screenshot", "screenshot_file_name": name, "properties": {"include_image": False}}); time.sleep(1.2)
    src = P + "/Assets/Screenshots/" + name + ".png"
    if os.path.exists(src): os.replace(src, OUT + "/" + name + ".png")
    if os.path.exists(src + ".meta"): os.remove(src + ".meta")
    return os.path.exists(OUT + "/" + name + ".png")
def start_night():
    clear(); log(exf(RC + "/ap/stop.cs")); time.sleep(3)
    log(exf(RC + "/gv_Store1320.cs")); log(exf(RC + "/ap/play.cs")); time.sleep(12); clear()
    log(exf(RC + "/r36/c1_session_night.cs")); time.sleep(7)
    log(ex('DayNightTint.ForceStage = 2f; var gpm = UnityEngine.Object.FindObjectOfType<GamePhaseManager>(); var FL = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance; typeof(GamePhaseManager).GetField("kitchenReady", FL).SetValue(gpm, true); gpm.OnDoneButtonClicked(); return "day started";'))
    time.sleep(14)
    log(ex('var nl = UnityEngine.Object.FindObjectOfType<NightLight>(); return "stage " + DayNightTint.CurrentStage.ToString("F2") + " light on " + (nl != null && nl.LightOn) + " timescale " + Time.timeScale;'))
if __name__ == "__main__":
    cmd = sys.argv[1]
    if cmd == "start": start_night()
    elif cmd == "shot": log(shot(sys.argv[2]))
    elif cmd == "ex": log(exf(sys.argv[2]))
    elif cmd == "stop": log(exf(RC + "/ap/stop.cs"))
