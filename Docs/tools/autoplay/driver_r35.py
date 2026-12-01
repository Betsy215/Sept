"""Play test for release 2026.11.30 (30 November 2026; owner: "run the game to do a test ... we did a lot of changes so i
want you to review if everything looks right"). driver_now.py plus: the Day 0 tutorial photographed (Welcome board, end
card), the real Map scene visited after every shop (star gift cards pressed, bonus days and chapter 2's opening watched,
photographed), the kitchen decoration cards bought in the shop and the kitchen photographed the next morning, and the
same session carried on into chapter 2 (its tutorial, then days 1 to LAST2).
  python3 Docs/tools/autoplay/driver_r35.py [speed 1.5] [seconds per action 1.0] [last chapter 2 day 7] [carry on from day index]
Logs: /tmp/ap/run_r35.log, /tmp/ap/days_r35.tsv; pictures Assets/Screenshots/pt35_*.png"""
import sys, json, time, re, os
sys.path.insert(0, "/Users/betzthebest/Desktop/Sept/FoodTruckCafe/Docs/tools")
import unity_mcp as U
A = "/Users/betzthebest/Desktop/Sept/FoodTruckCafe/Docs/tools/autoplay/"; RC = "/Users/betzthebest/Desktop/Sept/FoodTruckCafe/Docs/tools/recipes/"
os.makedirs("/tmp/ap", exist_ok=True)
LOG = open("/tmp/ap/run_r35.log", "a"); DAYS = open("/tmp/ap/days_r35.tsv", "a")
def log(*a):
    s = " ".join(str(x) for x in a); print(s, flush=True); LOG.write(time.strftime("%H:%M:%S ") + s + "\n"); LOG.flush()
def res(text):
    m = re.search(r'"result":"(.*?)","compiler"', text)
    return m.group(1) if m else text[-200:]
def call(tool, args):
    for k in range(4):
        try:
            out = U.call(tool, args)
            if "no_unity_session" in out or out.strip() in ("", "(no response)"): raise RuntimeError(out[-80:])
            return out
        except Exception as e:
            if os.path.exists(U.SESS): os.remove(U.SESS)
            time.sleep(2 + 2 * k); err = e
    return "CALLFAILED " + str(err)
def ex(code): return res(call("execute_code", {"action": "execute", "code": code}))
def exf(path, **kw):
    c = open(path).read()
    for k, v in kw.items(): c = c.replace(k, str(v))
    return ex(c)
def shot(name): call("manage_camera", {"action": "screenshot", "screenshot_file_name": "pt35_" + name, "properties": {"include_image": False}}); time.sleep(1.2)
def console(tag):
    out = call("read_console", {"action": "get", "types": ["error", "warning"], "count": 200, "include_stacktrace": False, "format": "plain"})
    try: data = json.loads(out).get("data") or []
    except Exception: data = [out]
    seen = {}
    for e in data:
        first = (e if isinstance(e, str) else json.dumps(e)).split("\n")[0][:220]
        seen[first] = seen.get(first, 0) + 1
    log(f"CONSOLE[{tag}] {len(data)} entries, {len(seen)} distinct")
    for k, v in seen.items(): log(f"    x{v} {k}")
    call("read_console", {"action": "clear"})
def state(): return ex(open(A + "state.cs").read())
SPEED = float(sys.argv[1]) if len(sys.argv) > 1 else 1.5
STEP = float(sys.argv[2]) if len(sys.argv) > 2 else 1.0
LAST2 = int(sys.argv[3]) if len(sys.argv) > 3 else 7

def tutorial(tag, limit=200):
    """answers the tutorial's waits like a player (about 1.2 s after each hand shows); photographs the Welcome board,
    every step that waits for a tap, the flower gift card and the end card; presses Let's go"""
    t0 = time.time(); seen = {}; n = 0; board = False
    while time.time() - t0 < limit:
        r = exf(A + "tutstep_r35.cs", PRESSEND="false", TAPNOW="false"); seen[r] = seen.get(r, 0) + 1
        if seen[r] == 1: log("  tut:", r)
        if "|board" in r and not board: board = True; time.sleep(1.2); shot(tag + "_board")
        if r == "T|endcard":
            time.sleep(0.8); shot(tag + "_endcard"); log("  tut:", exf(A + "tutstep_r35.cs", PRESSEND="true", TAPNOW="true")); return True
        if r == "T|flowergift ready":
            shot(tag + "_flowergift"); log("  tut:", exf(A + "tutstep_r35.cs", PRESSEND="false", TAPNOW="true")); time.sleep(1.0); continue
        if r.startswith("T|pending|"):
            if seen[r] == 1 and n < 40: n += 1; time.sleep(0.9); shot(f"{tag}_step{n:02d}")
            log("  tut:", exf(A + "tutstep_r35.cs", PRESSEND="false", TAPNOW="true")); time.sleep(0.6); continue
        if r == "T|none" and time.time() - t0 > 20: return False
        time.sleep(0.8)
    log("  tut: TIMEOUT after", limit, "s"); return False

def map_visit(tag):
    """the real Map scene: lets the gift card, the bonus days and chapter 2's opening play; photographs them"""
    log(ex('SceneTransitionManager.Instance.TransitionToScene("Map"); return "to map";')); time.sleep(4.5)
    t0 = time.time(); quiet = 0; last = ""; gift_shot = banner_shot = False
    while time.time() - t0 < 60:
        r = exf(A + "mapvisit.cs", PRESS="false")
        if r != last: log("  map:", r); last = r
        if "|giftcard True" in r:
            if not gift_shot: gift_shot = True; time.sleep(1.6); shot(tag + "_gift")
            log("  map:", exf(A + "mapvisit.cs", PRESS="true")); time.sleep(1.0); continue
        if "|banner True" in r and not banner_shot: banner_shot = True; shot(tag + "_bonus_banner")
        if "|busy False" in r and "|giftcard False" in r: quiet += 1
        else: quiet = 0
        if quiet >= 3 and time.time() - t0 > 6: break
        time.sleep(0.8)
    else: log("  map: STILL BUSY after 60 s:", last)
    shot(tag + "_map"); log("  map end:", exf(A + "mapvisit.cs", PRESS="false"))
    log("  ", ex(open(RC + "r33/map_cancel.cs").read())); time.sleep(0.6); shot(tag + "_map_clear")
    console("map " + tag)

def run_day(day, tag, decor_new):
    log(f"===== DAY index {day} ({tag})")
    log(exf(A + "goday.cs", DAY=day)); time.sleep(7)
    log(state())
    # chapter 2's first day opens with its tutorial; a one-time hint may run over the arrangement: answer like a player
    r0 = exf(A + "tutstep_r35.cs", PRESSEND="false", TAPNOW="false")
    if r0 != "T|none":
        log("  a tutorial runs here:", r0)
        if tutorial(tag + "_tut", 240): time.sleep(8); log("  after its Let's go:", state())
    shot(tag + "_arrange")
    # the kitchen every morning, as a player must (the game wants a Ready there too): what is red on arrival is a finding;
    # red pieces are then dragged to a free place like a player would, or the day could not start
    if day >= 1:
        log("  ", ex('var mb = UnityEngine.Object.FindObjectOfType<MenuBook>(); if (mb != null && mb.IsOpen) mb.Close(); KitchenSceneManager.Instance.OpenKitchen(); return "kitchen opened";')); time.sleep(4)
        k = exf(A + "kitchen_morning.cs", FIX="false"); log("  kitchen:", k)
        if decor_new or "anyRed True" in k: shot(tag + ("_kitchen_red" if "anyRed True" in k else "_kitchen_new"))
        if "anyRed True" in k:
            log("  RED ON ARRIVAL", tag, k); log("  kitchen fix:", exf(A + "kitchen_morning.cs", FIX="true")); time.sleep(1); shot(tag + "_kitchen_fixed")
        log("  ", ex(open(RC + "closekitchen.cs").read())); time.sleep(2)
    # the table too: a food that overlaps another greys the table's Ready (a new food can land on the fixed station);
    # that is a finding, and the food is then moved to the nearest free place like a player's drag
    if day >= 1:
        tb = exf(A + "table_morning.cs", FIX="false"); log("  table:", tb)
        if "overlap -" not in tb and "no table" not in tb:
            shot(tag + "_table_overlap"); log("  TABLE OVERLAP ON ARRIVAL", tag, tb); log("  table fix:", exf(A + "table_morning.cs", FIX="true")); time.sleep(1); shot(tag + "_table_fixed")
    log(ex(open(A + "startday.cs").read())); time.sleep(1)
    for _ in range(12):
        g = ex(open(RC + "r34/candy_letsgo.cs").read())
        if g in ("no gift", "lets go pressed"):
            if g != "no gift": log("  candy:", g)
            break
        time.sleep(1.0)
    time.sleep(1.5); shot(tag + "_start")
    ex(f"UnityEngine.Time.timeScale = {SPEED}f; return \"speed\";")
    counts = {}; t0 = time.time(); last_state = 0; mid = False
    while time.time() - t0 < 260:
        r = ex(open(A + "step_r35.cs").read())
        kind = r.split("|")[1] if "|" in r else r
        counts[kind] = counts.get(kind, 0) + 1
        if kind == "done": break
        if kind in ("noLM", "noOS", "missing") or not r.startswith("S|"): log("  step:", r)
        if not mid and time.time() - t0 > 14: mid = True; shot(tag + "_mid")
        if time.time() - last_state > 15:
            log("  ", state(), counts); last_state = time.time()
        if "S|noLM" in r: break
        time.sleep(STEP)
    else: log("  DAY DID NOT END in 260 s")
    ex("UnityEngine.Time.timeScale = 1f; return \"speed 1\";")
    time.sleep(3.5)
    st = state(); log("END", st, counts, f"{time.time() - t0:.0f}s")
    extra = ex(f'var sm = SessionManager.Instance; var s = sm.GetCurrentSession(); return "daystars " + sm.GetLevelStars({day}) + " totalstars " + sm.GetTotalStars() + " available " + sm.StarsAvailable + " granted " + s.starsGranted + " spent " + s.starsSpent + " decor " + (s.kitchenDecor != null ? string.Join(",", s.kitchenDecor.ToArray()) : "-") + " journal " + (s.journal != null ? s.journal.Count : 0);')
    log("   ", extra)
    DAYS.write(f"{day}\t{st}\t{extra}\t{json.dumps(counts)}\n"); DAYS.flush()
    shot(tag + "_end")
    console(tag)
    if "panel True" in st:
        log(exf(A + "next.cs")); time.sleep(5); log(state())
    ex('SceneTransitionManager.Instance.TransitionToScene("Shop"); return "to shop";'); time.sleep(7)
    shot(tag + "_shop")
    bought_decor = False
    for _ in range(6):
        b = ex(open(A + "shopbuy_r35.cs").read()); log("  ", b)
        if not b.startswith("B|bought"): break
        if "KDecor" in b: bought_decor = True; time.sleep(2.2); shot(tag + "_shop_decor_bought")
        time.sleep(1)
    console("shop " + tag)
    map_visit(tag)
    return bought_decor

START = int(sys.argv[4]) if len(sys.argv) > 4 else -1     # day index to carry on from (after restore_session.cs); -1 = a fresh game
call("manage_editor", {"action": "stop"}); time.sleep(3)
log("GAME VIEW", ex(open(RC + "gv_Store1320.cs").read()))
if START >= 0: log("RESTORE", ex(open(A + "restore_session.cs").read()))
call("read_console", {"action": "clear"})
call("manage_editor", {"action": "play"}); time.sleep(12)
if START < 0:
    for _ in range(10):
        f = exf(A + "fresh.cs")
        if f.startswith("fresh"): break
        time.sleep(4)
    log("FRESH", f)
    console("menu")
    log("===== TUTORIAL")
    log(ex('var cp = UnityEngine.Object.FindObjectOfType<ClickPlay>(); if (cp == null) return "no ClickPlay"; var e = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current); cp.OnPointerDown(e); cp.OnPointerUp(e); return "play pressed";'))
    time.sleep(4)
    if "GameSceneOne" not in state():
        log(exf(A + "goday.cs", DAY=0))
    time.sleep(1.5)
    ok = tutorial("tut", 200)
    time.sleep(6); log("after tutorial (ended by its card:", ok, ")", state())
    shot("after_tutorial"); console("tutorial")
    map_visit("after_tut")
else:
    for _ in range(12):
        st0 = ex('var sm = SessionManager.Instance; if (sm == null) return "no SM"; var s = sm.GetCurrentSession(); return "session done " + sm.GetLevelsCompleted() + " money " + sm.GetTotalScore() + " ch1 " + sm.DaysDoneIn(1) + " ch2 " + sm.DaysDoneIn(2) + " decor " + (s != null && s.kitchenDecor != null ? s.kitchenDecor.Count : -1);')
        if st0.startswith("session"): break
        time.sleep(4)
    log("RESUMED at day index", START, "|", st0)
decor = False
for day in range(max(0, START), 12):
    decor = run_day(day, f"c1d{day + 1:02d}", decor)
for d2 in range(max(1, START - 12 + 1), LAST2 + 1):
    decor = run_day(12 + d2 - 1, f"c2d{d2:02d}", decor)
call("manage_editor", {"action": "stop"})
log("RUN COMPLETE")
