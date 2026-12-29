"""28 Dec 2026: a day played again keeps its own menu (SessionManager.ComesLater). Plays it in the editor and checks every
place that shows the menu: the rule, the table, the paper, the kitchen's things, the ovens' picker and the orders; that the
kept table and kitchen are not written over; and that the next new day has every recipe back at its place.
  python3 Docs/tools/autoplay/replay_menu_test.py [ch1] [ch2] [later] [label] [old] [full]     (editor open, stopped or playing)
    ch1, ch2  the chapter with 10 days done: each early day opened, looked at, started and served for a while; then the new day
    later     chapter 1 played again with chapter 2's cookies held: no cookies on a done day, all of them on a new one
    label     a food's NEW label stays when an early day is played before its first own day
    old       a save that bought its recipes early: nothing is lost on a new day
    full      one replayed day played to its end: stars, days done and the next day stay right
Logs and pictures: Captures/replay/. The saved game is overwritten: keep a copy first (recipes/r39_store/savebk.cs)."""
import sys, os, re, time, json, threading
BASE = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", ".."))
sys.path.insert(0, BASE + "/Docs/tools"); import unity_mcp as U
A = BASE + "/Docs/tools/autoplay/"; RC = BASE + "/Docs/tools/recipes/"; OUT = BASE + "/Captures/replay/"; os.makedirs(OUT, exist_ok=True)
LOG = open(OUT + "test.log", "a"); bad = []; good = 0
def log(*a):
    s = " ".join(str(x) for x in a); print(s, flush=True); LOG.write(time.strftime("%H:%M:%S ") + s + "\n"); LOG.flush()
def call(tool, args, limit=90):
    for k in range(20):
        box = {}
        def run():
            try: box["o"] = U.call(tool, args)
            except Exception as e: box["e"] = e
        t = threading.Thread(target=run, daemon=True); t.start(); t.join(limit); o = box.get("o", "")
        if o and "no_unity_session" not in o and '"success":false,"message":null' not in o: return o
        if os.path.exists(U.SESS): os.remove(U.SESS)
        time.sleep(3)
    return "CALLFAILED " + str(box)
def ex(c):
    t = call("execute_code", {"action": "execute", "code": c}); m = re.search(r'"result":"(.*?)","compiler"', t); return m.group(1) if m else t[-300:]
def exf(p, **kw):
    c = open(p).read()
    for k, v in kw.items(): c = c.replace(k, str(v))
    return ex(c)
def check(what, ok, more=""):
    global good
    if ok: good += 1
    else: bad.append(what + " " + str(more)); log("  WRONG:", what, more)
def probe():
    r = exf(A + "menu_probe.cs"); d = {}
    for part in r.split("|")[2:]:
        k, _, v = part.partition(" "); d[k] = v
    d["raw"] = r; return d
def shot(n): ex('UnityEngine.ScreenCapture.CaptureScreenshot("%s"); return 1;' % (OUT + n + ".png")); time.sleep(1.2)
def errors(tag):
    t = call("read_console", {"action": "get", "types": ["error"], "count": 30, "include_stacktrace": False}); n = [x for x in re.findall(r'"message":"(.*?)"', t) if x and "Retrieved" not in x and "MCP" not in x]
    check("no errors " + tag, not n, n[:3]); call("read_console", {"action": "clear"})
def right_editor():
    """two editors can be open (the owner's and this checkout's): never touch the other one"""
    if not os.environ.get("UNITY_INSTANCE"): sys.exit("set UNITY_INSTANCE to this checkout's editor first")
    d = ex("return Application.dataPath;")
    if d != BASE + "/Assets": sys.exit("wrong editor: " + d)
RCP = {1: [("Juice", 2), ("Choux", 5), ("Cake", 8)], 2: [("Coconut", 3), ("Cookies", 6)]}
KEEP = {1: ["Bread", "Coffee", "Apple"], 2: ["IceCream", "Juice", "Choux", "Cake"]}; OV = ["Bread", "Choux", "Cake", "Cookies"]
def menu(ch, day): return ",".join(sorted(KEEP[ch] + [f for f, d in RCP[ch] if d <= day]))
def setup(ch, done, early=""):
    return ex('''var sm = SessionManager.Instance; sm.StartNewSession(); var s = sm.GetCurrentSession(); sm.MarkTutorialSeen(); s.arrangeTutorialSeen = true; s.menuTutorialSeen = true; s.tutorial2Seen = true;
s.chapterDone = new System.Collections.Generic.List<int> { %d, %d, 0 }; s.levelsCompleted = %d; s.levelStars = new System.Collections.Generic.List<int>(); for (var i = 0; i < 60; i++) s.levelStars.Add(i < %d || (i >= 20 && i < 20 + %d) ? 2 : 0);
foreach (var r in SessionManager.RecipeDays) if (r.chapter < %d || (r.chapter == %d && r.day <= %d)) sm.GrantRecipe(r.food, false);
foreach (var f in "%s".Split(',')) if (f != "") sm.GrantRecipe(f, false);
if (%d == 2) { var t = typeof(SessionManager); foreach (var n in new[] { "chapter2Unlocked", "chapter2Claimed" }) { var f = s.GetType().GetField(n); if (f != null && f.FieldType == typeof(bool)) f.SetValue(s, true); } }
sm.AddScoreImmediately(500f); sm.SetCurrentLevel(0); return "save made: ch1 " + sm.DaysDoneIn(1) + " ch2 " + sm.DaysDoneIn(2) + " foods " + string.Join(",", s.purchasedFoodItems.ToArray());''' % ((done if ch == 1 else 20), (done if ch == 2 else 0), (done if ch == 1 else 20 + done), (done if ch == 1 else 20), (done if ch == 2 else 0), ch, ch, done, early, ch))
def go(i):
    exf(A + "goday.cs", DAY=i); time.sleep(6)
    for _ in range(40):
        r = ex('return "card " + RecipeCard.Running + " demo " + RecipeDemo.Running + " tut " + TutorialDirector.Guiding;')
        if "True" not in r: break
        ex('var b = UnityEngine.GameObject.Find("RecipeCard"); if (b == null) return "no"; foreach (var x in b.GetComponentsInChildren<UnityEngine.UI.Button>()) x.onClick.Invoke(); return "ok";'); time.sleep(1.5)
    ex('return "" + ArrangeLesson.Cancel();')
def kitchen(on):
    ex('KitchenSceneManager.Instance.%s(); return 1;' % ("OpenKitchen" if on else "CloseKitchen")); time.sleep(3)
# the player moves things: every named food to the free place farthest from where it stands, one a real drag may leave it at and off the coffee machine and its tray
MOVE = '''var g = UnityEngine.Object.FindObjectOfType<GamePhaseManager>(); var table = UnityEngine.Object.FindObjectOfType<TableLayer>(); var b = table.InteractiveBounds; var o = "";
var m = typeof(DraggableFood).GetMethod("CheckOverlapAtPosition", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
var clamp = typeof(DraggableFood).GetMethod("ClampRectToTable", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var st = new System.Collections.Generic.List<Bounds>(); foreach (var n in new[] { "FixedStation" }) { var t = GameObject.Find(n); var r = t != null ? t.GetComponent<SpriteRenderer>() : null; if (r != null) st.Add(r.bounds); } var cm = UnityEngine.Object.FindObjectOfType<CoffeeMachine>(); if (cm != null && cm.GetComponent<SpriteRenderer>() != null) st.Add(cm.GetComponent<SpriteRenderer>().bounds);
foreach (var name in "FOODS".Split(',')) foreach (var d in UnityEngine.Object.FindObjectsOfType<DraggableFood>()) { var it = d.GetComponent<ServeableItem>(); if (it == null || it.GetFoodType() != name) continue; var start = d.transform.position; Vector3? best = null; var far = 0.3f;
 for (var y = b.min.y; y <= b.max.y; y += 0.2f) for (var x = b.min.x; x <= b.max.x; x += 0.2f) { var p = (Vector3)clamp.Invoke(d, new object[] { table.ClampToTableBounds(new Vector3(x, y, start.z)) }); var dd = ((Vector2)(p - start)).magnitude; var on = false; foreach (var q in st) if (Mathf.Abs(p.x + d.CentreOffset.x - q.center.x) < d.HalfSize.x + q.extents.x && Mathf.Abs(p.y + d.CentreOffset.y - q.center.y) < d.HalfSize.y + q.extents.y) on = true; if (on) continue; if (dd > far && !(bool)m.Invoke(d, new object[] { p })) { far = dd; best = p; } }
 if (best != null) { d.SetRestPosition(best.Value); o += name + "->" + ((Vector2)best.Value).ToString("F2") + " "; } else o += name + ":no other place "; }
g.OnItemOverlapChanged(); return "moved " + o;'''
def serve(ch, day, secs, tag):
    """starts the day and serves; every order may hold only the day's foods"""
    ex(open(A + "startday.cs").read()); time.sleep(1.5); ex("UnityEngine.Time.timeScale = 3f; return 1;")
    want = set(menu(ch, day).split(",")); seen = {}; kinds = {}; t0 = time.time(); ended = False
    while time.time() - t0 < secs:
        r = exf(A + "step_pt.cs", PREBREW="false"); k = r.split("|")[1] if "|" in r else r; kinds[k] = kinds.get(k, 0) + 1
        for o in r.partition("|#O")[2].split(";")[1:]:
            f = o.split(",");
            if len(f) >= 5: seen[f[0]] = f[4]
        if k == "done": ended = True; break
        time.sleep(0.25)
    ex("UnityEngine.Time.timeScale = 1f; return 1;")
    foods = {x.split(":")[0] for v in seen.values() for x in v.split("+")}
    check(f"{tag}: orders only of the day's menu", foods <= want, sorted(foods - want)); check(f"{tag}: orders came", len(seen) > 0, kinds); check(f"{tag}: nothing missing", "missing" not in kinds, kinds)
    log(f"  {tag}: {len(seen)} orders of {sorted(foods)}; {kinds}"); return ended, foods
def look(ch, day, tag, done=True):
    p = probe(); w = menu(ch, day)
    for k in ("rule", "table", "paper"): check(f"{tag}: {k}", p.get(k) == w, f"{p.get(k)} instead of {w}")
    check(f"{tag}: ovens", p.get("ovens") == ",".join(sorted(f for f in w.split(",") if f in OV)), p.get("ovens"))
    check(f"{tag}: is done", p.get("done") == str(done), p.get("done")); return p
place = lambda t: dict((x.split(":")[0], tuple(float(v) for v in x.split(":")[1:])) for x in t.split(" ") if x)
def stand(p, kept, tag):
    """every food on the table stands at its kept place"""
    a, b = place(kept["savedTable"]), place(p["tableAt"]); off = {f: (a[f], b[f]) for f in b if f in a and max(abs(a[f][0] - b[f][0]), abs(a[f][1] - b[f][1])) > 0.03}; check(f"{tag}: foods at their kept places", not off, off)
def look_kitchen(ch, day, tag):
    kitchen(True); p = probe(); w = set(menu(ch, day).split(",")); g = set(x for x in p.get("gates", "").split(",") if x)
    check(f"{tag}: kitchen's things", not (g & {"Juice", "Choux", "Cake", "Coconut", "Cookies", "IceCream"}) - w, sorted(g - w)); pc = p.get("pieces", "").split(",")
    check(f"{tag}: choux tray", ("chouxplate" in pc) == ("Choux" in w), pc); check(f"{tag}: mixer", ("mixer" in pc) == bool({"Choux", "Cake"} & w), pc); check(f"{tag}: kitchen not red", p.get("red") == "False", p.get("red"))
    return p
def chapter(ch, done=10):
    log(f"=== chapter {ch}, {done} days done"); log(setup(ch, done)); first = 0 if ch == 1 else 20; new = first + done
    go(new); p = look(ch, done + 1, f"c{ch} new day", False); shot(f"c{ch}_new_before")
    log("  ", ex(MOVE.replace("FOODS", "Cake,Juice,Choux" if ch == 1 else "Cake,Cookies"))); kitchen(True)
    log("  kitchen fix:", exf(A + "kitchen_morning.cs", FIX="true")); kitchen(False); log("  table fix:", exf(A + "table_morning.cs", FIX="true"))
    ex(open(A + "startday.cs").read()); time.sleep(1.5); kept = probe(); check(f"c{ch}: arrangement kept", kept["savedTable"] != "" and kept["savedKitchen"] != "", kept["savedTable"])
    log("  kept table  ", kept["savedTable"]); log("  kept kitchen", kept["savedKitchen"][:200])
    for day in ([1, 2, 3, 4, 5, 7, 8, 10] if ch == 1 else [1, 2, 3, 5, 6, 10]):
        tag = f"c{ch}d{day:02d} again"; log("---", tag); go(first + day - 1); p = look(ch, day, tag); stand(p, kept, tag)
        tb = exf(A + "table_morning.cs", FIX="false"); check(f"{tag}: table not red", "overlap -" in tb, tb[:200]); shot(f"c{ch}d{day:02d}_table")
        k = look_kitchen(ch, day, tag); shot(f"c{ch}d{day:02d}_kitchen"); kitchen(False)
        short = p["shorter"] == "True"
        if short and day > 1: log("  ", ex(MOVE.replace("FOODS", "Apple" if ch == 1 else "Juice")))   # into the gap of a food that is away
        serve(ch, day, 14, tag); q = probe()
        if short:
            check(f"{tag}: kept table untouched", q["savedTable"] == kept["savedTable"], q["savedTable"]); check(f"{tag}: kept kitchen untouched", q["savedKitchen"] == kept["savedKitchen"], q["savedKitchen"][:160])
        else: kept = q
        errors(tag)
    log("--- the new day again"); go(new); p = look(ch, done + 1, f"c{ch} new day after", False)
    stand(p, kept, f"c{ch} new day after"); a, b = place(kept["savedTable"]), place(p["tableAt"]); off = {f: (a[f], b.get(f)) for f in a if f not in b or max(abs(a[f][0] - b[f][0]), abs(a[f][1] - b[f][1])) > 0.06}
    check(f"c{ch}: every food back at its place", not off, off); tb = exf(A + "table_morning.cs", FIX="false"); check(f"c{ch}: new day's table not red", "overlap -" in tb, tb[:200])
    k = look_kitchen(ch, done + 1, f"c{ch} new day after"); a, b = place(kept["savedKitchen"]), place(k["kitchenAt"]); off = {f: (a[f], b[f]) for f in b if f in a and max(abs(a[f][0] - b[f][0]), abs(a[f][1] - b[f][1])) > 0.004}
    check(f"c{ch}: every kitchen thing back at its place", not off, off); kitchen(False); shot(f"c{ch}_new_after"); serve(ch, done + 1, 14, f"c{ch} new day after"); errors(f"c{ch} new day after")
def old():
    log("=== a save that bought its recipes early"); log(setup(1, 3, "Choux,Cake")); go(3); p = probe(); w = "Apple,Bread,Cake,Choux,Coffee,Juice"
    check("old: a new day has every recipe held", p["rule"] == w and p["table"] == w and p["paper"] == w, p["raw"][:400]); check("old: arrangement is kept on a new day", p["shorter"] == "False")
    ex(open(A + "startday.cs").read()); time.sleep(1.5); q = probe(); check("old: table saved", "Cake" in q["savedTable"], q["savedTable"]); go(1); look(1, 2, "old day 2 again"); errors("old")
def full():
    log("=== one replayed day to its end"); log(setup(1, 9)); go(2)
    b = ex('var sm = SessionManager.Instance; return "done " + sm.DaysDoneIn(1) + " stars " + sm.GetTotalStars() + " d3 " + sm.GetLevelStars(2) + " money " + sm.GetTotalScore();'); log("  before", b)
    look(1, 3, "full d3"); ended, foods = serve(1, 3, 260, "full d3"); check("full: the day ended", ended); time.sleep(4); shot("full_end")
    a = ex('var sm = SessionManager.Instance; return "done " + sm.DaysDoneIn(1) + " stars " + sm.GetTotalStars() + " d3 " + sm.GetLevelStars(2) + " money " + sm.GetTotalScore() + " next " + sm.GetCurrentLevelIndex();'); log("  after ", a)
    check("full: days done unchanged", "done 9 " in a, a); check("full: stars never fall", int(re.search(r"stars (\d+)", a).group(1)) >= int(re.search(r"stars (\d+)", b).group(1)), a)
    # Try again from the end card, then the next day
    ex('var lm = UnityEngine.Object.FindObjectOfType<LevelManager>(); lm.RestartLevel(); return 1;'); time.sleep(8); ex('return "" + ArrangeLesson.Cancel();'); look(1, 3, "full d3 restarted")
    go(3); look(1, 4, "full d4 after"); errors("full")
def later():
    log("=== chapter 1 again with chapter 2's cookies held"); setup(2, 8); ex('var sm = SessionManager.Instance; var s = sm.GetCurrentSession(); s.chapterDone[0] = 18; s.levelsCompleted = 18; s.levelStars[18] = 0; s.levelStars[19] = 0; sm.SetCurrentLevel(0); return "";')
    log(ex('var sm = SessionManager.Instance; return "ch1 " + sm.DaysDoneIn(1) + " ch2 " + sm.DaysDoneIn(2) + " foods " + string.Join(",", sm.GetCurrentSession().purchasedFoodItems.ToArray());'))
    for day in (1, 6, 12):
        tag = f"later d{day:02d}"; log("---", tag); go(day - 1); p = look(1, day, tag); check(f"{tag}: kept or not", p["shorter"] == str(day < 8), p["shorter"]); shot("later_%02d" % day); look_kitchen(1, day, tag); kitchen(False)
        if day == 12:
            log("  ", ex(MOVE.replace("FOODS", "Cake"))); log("  table fix:", exf(A + "table_morning.cs", FIX="true"))
        serve(1, day, 12, tag); q = probe()
        if day == 12: check("later: a full chapter 1 day keeps the moved table", "Cake" in q["savedTable"] and "Cookies" not in q["savedTable"], q["savedTable"]); kept = q
        errors(tag)
    go(12); stand(probe(), kept, "later d13"); look(1, 13, "later d13")
    log("--- chapter 1's new day 19: every recipe held"); go(18); p = probe(); check("later: day 19 has all", p["rule"] == "Apple,Bread,Cake,Choux,Coffee,Cookies,Juice", p["rule"]); check("later: day 19 table", p["table"] == p["rule"], p["table"])
    tb = exf(A + "table_morning.cs", FIX="false"); check("later: day 19 table not red", "overlap -" in tb, tb[:200]); shot("later_19"); go(28); check("later: chapter 2's new day 9", probe()["rule"] == menu(2, 9), probe()["rule"]); errors("later end")
def label():
    log("=== the NEW label waits while its food is away"); isnew = 'return "" + SessionManager.Instance.IsNewToArrange("Food:Choux");'; log(setup(1, 4)); go(4); check("label: choux is new on day 5", ex(isnew) == "True", ex(isnew)); shot("label_1")
    go(1); look(1, 2, "label d2"); ex(open(A + "startday.cs").read()); time.sleep(1.5); check("label: still new after day 2 again", ex(isnew) == "True", ex(isnew)); go(4); p = probe(); check("label: day 5 whole", p["rule"] == menu(1, 5), p["rule"]); shot("label_2")
    ex(open(A + "startday.cs").read()); time.sleep(1.5); check("label: gone once day 5 starts", ex(isnew) == "False", ex(isnew)); errors("label")
if __name__ == "__main__":
    want = sys.argv[1:] or ["ch1", "ch2", "later", "label", "old", "full"]
    right_editor(); call("manage_editor", {"action": "stop"}); time.sleep(4); call("read_console", {"action": "clear"})
    log("MENU", ex('UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity"); return "opened";')); call("manage_editor", {"action": "play"}); time.sleep(12)
    ex('try { UnityEditor.PlayModeWindow.SetCustomRenderingResolution(1320, 2868, "Phone 1320x2868"); } catch (System.Exception e) { return e.Message; } return "size set";')
    for _ in range(15):
        if ex('return SessionManager.Instance == null ? "no" : "yes";') == "yes": break
        time.sleep(4)
    for w in want: {"ch1": lambda: chapter(1), "ch2": lambda: chapter(2), "old": old, "full": full, "later": later, "label": label}[w]()
    call("manage_editor", {"action": "stop"}); log(f"=== {good} checks right, {len(bad)} wrong"); [log("  -", b) for b in bad]
