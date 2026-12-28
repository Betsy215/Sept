"""24 Dec 2026 copy (chapters of 12 days, stars by the day's tips): as below with days 0-11 chapter 1, 12-23 chapter 2;
logs in Captures/pt1224/.
18 Dec 2026 copy (recipes by day, chapters of 10 days): BASE is the checkout this file is in (a worktree with its own
editor works: set UNITY_INSTANCE); days 0-9 chapter 1, 10-19 chapter 2; the "New recipe!" card is photographed and
closed; the shop list is shopbuy_pt1218.cs (no recipe cards); logs in Captures/pt1218/.
7 Dec 2026 copy (build 2026.12.07 (0) play test): logs go to Captures/pt1207/ instead of /tmp/ap; otherwise as below.
Play test of 2 December 2026 (release 2026.11.30 build 4, live): driver_r35.py with numbers for a balance review.
Adds per order (items, patience, customer), per day (customers served/lost, sale, tips, 3-star bonus, wallet, stars),
every shop card's price per visit, star-shop buys from the player's own stars, a kitchen-trip cost after each refill
(KTRIP game seconds without serving), and a run tag so a fast and a normal player can run one after the other.
  python3 Docs/tools/autoplay/driver_pt1202.py TAG SPEED STEP KTRIP LAST2 [START] [SHOTS 0/1] [PREBREW 0/1]
    TAG   name of the run (fast, normal): logs /tmp/ap/pt_TAG_{run.log,days.tsv,orders.tsv,shop.tsv}
    SPEED time scale; STEP real seconds between actions; KTRIP game seconds lost per refill (kitchen trip)
    LAST2 last chapter 2 day to play; START day index to carry on from (-1 = fresh game); SHOTS 1 = screenshots
Pictures Assets/Screenshots/pt_TAG_*.png"""
import sys, json, time, re, os
BASE = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", ".."))
sys.path.insert(0, BASE + "/Docs/tools")
import unity_mcp as U
A = BASE + "/Docs/tools/autoplay/"; RC = BASE + "/Docs/tools/recipes/"
OUT = BASE + "/Captures/b20/"; os.makedirs(OUT, exist_ok=True)   # 7 Dec 2026: logs in the gitignored Captures, never /tmp
TAG = sys.argv[1]
LOG = open(OUT + f"pt_{TAG}_run.log", "a"); DAYS = open(OUT + f"pt_{TAG}_days.tsv", "a")
ORD = open(OUT + f"pt_{TAG}_orders.tsv", "a"); SHOP = open(OUT + f"pt_{TAG}_shop.tsv", "a")
def log(*a):
    s = " ".join(str(x) for x in a); print(s, flush=True); LOG.write(time.strftime("%H:%M:%S ") + s + "\n"); LOG.flush()
def res(text):
    m = re.search(r'"result":"(.*?)","compiler"', text)
    return m.group(1) if m else text[-200:]
import threading
def ucall(tool, args, limit=90):
    """U.call with a wall-clock limit: the bridge can hold a reply open forever (2 Dec 2026: the Play call after a
    71 s domain reload never answered and the urlopen timeout never fired)"""
    box = {}
    def run():
        try: box["out"] = U.call(tool, args)
        except Exception as e: box["err"] = e
    th = threading.Thread(target=run, daemon=True); th.start(); th.join(limit)
    if th.is_alive(): raise RuntimeError(f"{tool} hung over {limit} s")
    if "err" in box: raise box["err"]
    return box["out"]
def call(tool, args):
    err = None
    for k in range(30):
        if k >= 4 and "not ready" not in str(err) and "hung" not in str(err): break
        try:
            out = ucall(tool, args)
            if '"success":false,"message":null' in out: raise RuntimeError("bridge not ready")
            if "no_unity_session" in out or out.strip() in ("", "(no response)"): raise RuntimeError(out[-80:])
            return out
        except Exception as e:
            if os.path.exists(U.SESS): os.remove(U.SESS)
            time.sleep(min(2 + 2 * k, 8)); err = e
    return "CALLFAILED " + str(err)
def ex(code): return res(call("execute_code", {"action": "execute", "code": code}))
def exf(path, **kw):
    c = open(path).read()
    for k, v in kw.items(): c = c.replace(k, str(v))
    return ex(c)
def shot(name):
    if not SHOTS: return
    call("manage_camera", {"action": "screenshot", "screenshot_file_name": f"pt_{TAG}_" + name, "properties": {"include_image": False}}); time.sleep(1.2)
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
SPEED = float(sys.argv[2]); STEP = float(sys.argv[3]); KTRIP = float(sys.argv[4]); LAST2 = int(sys.argv[5])
START = int(sys.argv[6]) if len(sys.argv) > 6 else -1
SHOTS = (sys.argv[7] == "1") if len(sys.argv) > 7 else True
PREBREW = "true" if (len(sys.argv) > 8 and sys.argv[8] == "1") else "false"   # 1 = restart the idle coffee machine (practised player)
log(f"ARGS tag {TAG} speed {SPEED} step {STEP} ktrip {KTRIP} last2 {LAST2} start {START} shots {SHOTS} prebrew {PREBREW}")

def shopping(day, tag):
    """the next door first (from 25 own stars on the coins are kept for it), then the cheapest card the wallet pays; the star shop once the next chapter is open"""
    ch = 1 if day < 20 else 2 if day < 40 else 3; decor = False
    d = ex(open(A + "door20.cs").read()); log("  ", d); SHOP.write(f"{TAG}\t{day}\tdoor\t{d}\n")
    if "saving coins" not in d:
        for _ in range(8):
            b = ex(open(A + "shopbuy_20.cs").read()); log("  ", b)
            if not b.startswith("B|bought"): break
            if "KDecor" in b: decor = True
            time.sleep(1)
    m = re.search(r"for chapter (\d)", d)
    if m is None or int(m.group(1)) > ch + 1 or ch == 3:
        sb = exf(A + ("starbuy_c3.cs" if ch == 3 else "starbuy_pt.cs"), MODE="buy"); log("  ", sb); SHOP.write(f"{TAG}\t{day}\tstarbuy\t{sb}\n")
    return decor
def after_ready(tag):
    """a new recipe's card and demo come after the Ready (since 26 December 2026): the card is closed like a player's tap, the demo waited for"""
    t0 = time.time(); seen = False
    while time.time() - t0 < 150:
        rc = ex('return "card " + RecipeCard.Running + " demo " + RecipeDemo.Running + " due " + RecipeCard.Due;')
        if "True" not in rc: break
        if not seen: log("  after Ready:", rc); seen = True
        time.sleep(1.4)
        ex('var b = UnityEngine.GameObject.Find("RecipeCard"); if (b == null) return "no card"; foreach (var x in b.GetComponentsInChildren<UnityEngine.UI.Button>()) x.onClick.Invoke(); return "recipe card: lets go";')
        time.sleep(1.2)
    if seen: log(f"  after Ready: the recipe was shown, {time.time() - t0:.0f} s")
def star_gift(day):
    log("  ", ex('var sm = SessionManager.Instance; if (!sm.StarDayGiftDue(%d)) return "star day gift: none due"; sm.GiveStarDayStar(%d); return "star day gift: one star";' % (day, day)))

def tutorial(tag, limit=200):
    """answers the tutorial's waits like a player (about 1.2 s after each hand shows); photographs the Welcome board,
    every step that waits for a tap, the flower gift card and the end card; presses Let's go"""
    t0 = time.time(); seen = {}; n = 0; board = False
    while time.time() - t0 < limit:
        r = exf(A + "tutstep_r35.cs", PRESSEND="false", TAPNOW="false"); seen[r] = seen.get(r, 0) + 1
        if r.startswith("T|wait") or r == "T|none":
            rc = ex('if (!RecipeCard.Running) return "no"; var b = UnityEngine.GameObject.Find("RecipeCard"); if (b == null) return "no"; foreach (var x in b.GetComponentsInChildren<UnityEngine.UI.Button>()) x.onClick.Invoke(); return "recipe card closed";')
            if rc == "recipe card closed": log("  tut:", rc); time.sleep(1.2)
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
    log(ex('MapScreen.EnterChapter = true; SceneTransitionManager.Instance.TransitionToScene("Map"); return "to map";')); time.sleep(4.5)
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
    # the "New recipe!" card (18 Dec 2026): photographed, then closed like a player's tap, one card after another
    for _ in range(8):
        rc = ex('return "recipe running " + RecipeCard.Running + " shown " + RecipeCard.Shown + " timescale " + UnityEngine.Time.timeScale;')
        if "running True" not in rc: break
        log("  ", rc); time.sleep(1.6); shot(tag + "_recipe")
        log("  ", ex('var b = UnityEngine.GameObject.Find("RecipeCard"); if (b == null) return "no card"; foreach (var x in b.GetComponentsInChildren<UnityEngine.UI.Button>()) x.onClick.Invoke(); return "recipe card: lets go";')); time.sleep(1.5)
    td = time.time(); dm = ""
    while time.time() - td < 120:
        dm = ex('return "demo running " + RecipeDemo.Running + " card " + RecipeCard.Running + " played " + RecipeDemo.Played + " last [" + RecipeDemo.Last + "] ts " + UnityEngine.Time.timeScale;')
        if "demo running True" not in dm and "card True" not in dm: break
        time.sleep(1.0)
    else: log("  DEMO OR CARD STILL RUNNING after 120 s:", dm)
    log(f"  demo: {dm} (waited {time.time() - td:.0f} s)")
    log("  foods:", ex('var sm = SessionManager.Instance; var s = sm.GetCurrentSession(); var on = new System.Collections.Generic.List<string>(); foreach (var f in new[]{"Bread","Coffee","Apple","Juice","Choux","Cake","IceCream","Coconut","Cookies"}) if (sm.IsFoodItemActive(f)) on.Add(f); return "active " + string.Join(",", on) + " | owned " + string.Join(",", s.purchasedFoodItems) + " | pay " + UnityEngine.Object.FindObjectOfType<ScoreManager>().payFactor;'))
    # chapter 2's first day opens with its tutorial; a one-time hint may run over the arrangement: answer like a player
    r0 = exf(A + "tutstep_r35.cs", PRESSEND="false", TAPNOW="false")
    if r0 != "T|none":
        log("  a tutorial runs here:", r0)
        if tutorial(tag + "_tut", 240): time.sleep(8); log("  after its Let's go:", state())
    shot(tag + "_arrange")
    # day 2's arranging lesson carries the coffee station with a hand; a player's first touch ends it (ArrangeLesson.Update).
    # The fast run of 2 Dec checked the table mid-carry and "fixed" an overlap the lesson made: end it first, like a tap.
    time.sleep(1.0); log("  lesson:", ex('return "lesson running " + ArrangeLesson.Running + ", cancelled " + ArrangeLesson.Cancel();'))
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
        # day 2: closing the menu book (above) starts the arranging lesson's hand, which carries the coffee station; a
        # player's touch ends it. End it again here, or the table check reads the station mid-carry (2 Dec 2026).
        log("  lesson:", ex('return "lesson running " + ArrangeLesson.Running + ", cancelled " + ArrangeLesson.Cancel();'))
        tb = exf(A + "table_morning.cs", FIX="false"); log("  table:", tb)
        if "overlap -" not in tb and "no table" not in tb:
            shot(tag + "_table_overlap"); log("  TABLE OVERLAP ON ARRIVAL", tag, tb); log("  table fix:", exf(A + "table_morning.cs", FIX="true")); time.sleep(1); shot(tag + "_table_fixed")
    log(ex(open(A + "startday.cs").read())); time.sleep(1)
    after_ready(tag)
    for _ in range(12):
        g = ex(open(RC + "r34/candy_letsgo.cs").read())
        if g in ("no gift", "lets go pressed"):
            if g != "no gift": log("  candy:", g)
            break
        time.sleep(1.0)
    time.sleep(1.5); shot(tag + "_start")
    ex(f"UnityEngine.Time.timeScale = {SPEED}f; return \"speed\";")
    counts = {}; t0 = time.time(); last_state = 0; mid = False; seen_orders = {}; last_order_t = time.time()
    while time.time() - t0 < 300:
        r = exf(A + "step_pt.cs", PREBREW=PREBREW)
        body, _, otail = r.partition("|#O")
        kind = body.split("|")[1] if "|" in body else body
        counts[kind] = counts.get(kind, 0) + 1
        for o in otail.split(";")[1:]:
            f = o.split(",")
            if len(f) >= 5 and f[0] not in seen_orders:
                seen_orders[f[0]] = f; last_order_t = time.time()
                ORD.write(f"{TAG}\t{day}\t{f[0]}\t{f[1]}\t{f[2]}\t{f[3]}\t{f[4]}\n"); ORD.flush()
        if kind == "done": break
        if kind in ("noLM", "noOS", "missing") or not r.startswith("S|"): log("  step:", r[:200])
        if not mid and time.time() - t0 > 14: mid = True; shot(tag + "_mid")
        if time.time() - last_state > 15:
            log("  ", state(), counts, "orders", len(seen_orders)); last_state = time.time()
        if time.time() - last_order_t > 45 and len(seen_orders) == 0:
            log("  STUCK: no order in 45 s", r[:200]); shot(tag + "_stuck"); log("  stuck look:", ex(open(A + "stuck_pt.cs").read())); last_order_t = time.time() + 600
        if "S|noLM" in r: break
        if kind == "refill" and KTRIP > 0: time.sleep(KTRIP / SPEED)
        time.sleep(STEP)
    else: log("  DAY DID NOT END in 300 s")
    if seen_orders:
        items = [int(f[1]) for f in seen_orders.values()]; pat = [float(f[2]) for f in seen_orders.values()]
        log(f"  ORDERS {len(items)} items/order {sum(items)/len(items):.2f} (min {min(items)} max {max(items)}) patience {min(pat):.1f}-{max(pat):.1f}s")
    ex("UnityEngine.Time.timeScale = 1f; return \"speed 1\";")
    time.sleep(3.5)
    st = state(); log("END", st, counts, f"{time.time() - t0:.0f}s")
    extra = ex(f'var sm = SessionManager.Instance; var s = sm.GetCurrentSession(); return "daystars " + sm.GetLevelStars({day}) + " totalstars " + sm.GetTotalStars() + " available " + sm.StarsAvailable + " granted " + s.starsGranted + " spent " + s.starsSpent + " decor " + (s.kitchenDecor != null ? string.Join(",", s.kitchenDecor.ToArray()) : "-") + " journal " + (s.journal != null ? s.journal.Count : 0);')
    log("   ", extra)
    ds = ex(open(A + "daystats_pt.cs").read()); log("   ", ds)
    ln = ex(f'var ch = Chapter.Of({day}); var d = Chapter.DayInChapter({day}); return "LINE|ch " + ch + "|day " + d + "|byMoney " + StarRule.ByMoney + "|target " + StarRule.MoneyTarget({day}) + "|demo " + RecipeDemo.Running + "|kdemo " + KitchenFlow.Demo;'); log("   ", ln)
    oi = [int(f[1]) for f in seen_orders.values()]
    DAYS.write(f"{TAG}\t{day}\t{len(oi)}\t{(sum(oi)/len(oi) if oi else 0):.2f}\t{ds}\t{ln}\t{st}\t{json.dumps(counts)}\t{time.time()-t0:.0f}\n"); DAYS.flush()
    shot(tag + "_end")
    console(tag)
    if "panel True" in st:
        log(exf(A + "next.cs")); time.sleep(5); log(state())
    ex('SceneTransitionManager.Instance.TransitionToScene("Shop"); return "to shop";'); time.sleep(7)
    shot(tag + "_shop")
    sl = ex(open(A + "shoplist_pt.cs").read()); SHOP.write(f"{TAG}\t{day}\tbefore\t{sl}\n"); SHOP.flush()
    bought_decor = shopping(day, tag)
    sl = ex(open(A + "shoplist_pt.cs").read()); SHOP.write(f"{TAG}\t{day}\tafter\t{sl}\n"); SHOP.flush()
    console("shop " + tag)
    map_visit(tag)
    log("  ", exf(A + "save_pt.cs", FILE="pt_" + TAG))
    m = re.search(r"daystars (\d+)", extra); run_day.stars = int(m.group(1)) if m else -1
    return bought_decor

already = ex('return UnityEditor.EditorApplication.isPlaying + " " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;')
if START < 0 and already == "True MainMenu" and os.environ.get("KEEP_PLAY"):
    log("already playing on MainMenu: no restart (KEEP_PLAY)")   # a Play costs a 70 s domain reload in this editor
else:
    call("manage_editor", {"action": "stop"}); time.sleep(3)
    log("GAME VIEW", ex(open(RC + "gv_Store1320.cs").read()))
    if START >= 0: log("RESTORE", exf(A + "restore_pt.cs", FILE="pt_" + TAG))
    call("read_console", {"action": "clear"})
    log("MENU", ex('UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity"); return "opened " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name + " compiling " + UnityEditor.EditorApplication.isCompiling + " data " + UnityEngine.Application.persistentDataPath;'))
    call("manage_editor", {"action": "play"}); time.sleep(12)
    log("RES", ex('try { UnityEditor.PlayModeWindow.SetCustomRenderingResolution(1320, 2868, "Phone 1320x2868"); } catch (System.Exception e) { return "set failed: " + e.Message; } uint w, h; UnityEditor.PlayModeWindow.GetRenderingResolution(out w, out h); return "play-mode resolution " + w + "x" + h + " | Screen " + UnityEngine.Screen.width + "x" + UnityEngine.Screen.height + " | product " + UnityEngine.Application.productName;'))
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
def play(day, tag, decor):
    star_gift(day)
    for attempt in range(4):
        decor = run_day(day, tag, decor)
        if run_day.stars != 0: break
        log(f"NO STAR on day index {day} ({tag}), attempt {attempt}: the day is played again, as a player must")
    return decor
for day in range(max(0, START), 20):
    decor = play(day, f"c1d{day + 1:02d}", decor)
for d2 in range(max(1, START - 20 + 1), LAST2 + 1):
    decor = play(20 + d2 - 1, f"c2d{d2:02d}", decor)
call("manage_editor", {"action": "stop"})
log("RUN COMPLETE")
