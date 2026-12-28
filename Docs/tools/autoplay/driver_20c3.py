"""CHAPTER 3 robot (24 Dec 2026, the robot run's clone only): driver_pt1224x.py's frame, the days of chapter 3 played
by c3pre.cs (cards, demos, the kitchen's Ready, the first-day tutorial) and c3step.cs (one tap per action).
  python3 driver_c3x.py TAG SPEED STEP KTRIP THINK SPOIL BAKEMODE [FIRST3] [LAST3]
    carries on from Captures/session_pt_TAG.json (the chapters 1-2 run of the same TAG); THINK game seconds to read a
    new counter order; SPOIL share of cookies given a wrong first cream (then the trash can); BAKEMODE 0/1/2 (c3step.cs)
----- the frame's own notes:
24 Dec 2026 copy (chapters of 12 days, stars by the day's tips): as below with days 0-11 chapter 1, 12-23 chapter 2;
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
SPEED = float(sys.argv[2]); STEP = float(sys.argv[3]); KTRIP = float(sys.argv[4]); THINK = float(sys.argv[5]); SPOIL = float(sys.argv[6]); BAKEMODE = int(sys.argv[7])
FIRST3 = int(sys.argv[8]) if len(sys.argv) > 8 else 1      # chapter 3 day to start from (1-15)
LAST3 = int(sys.argv[9]) if len(sys.argv) > 9 else 20
SHOTS = False
import random
random.seed(TAG)
DAYS3 = open(OUT + f"pt_{TAG}_c3days.tsv", "a"); ORD3 = open(OUT + f"pt_{TAG}_c3orders.tsv", "a")
log(f"ARGS3 tag {TAG} speed {SPEED} step {STEP} ktrip {KTRIP} think {THINK} spoil {SPOIL} bakemode {BAKEMODE} first3 {FIRST3} last3 {LAST3}")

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

def run_day3(day, tag, attempt=0):
    log(f"===== DAY index {day} ({tag}) attempt {attempt}")
    log(exf(A + "goday.cs", DAY=day)); time.sleep(7)
    log(state())
    t0 = time.time(); last = ""; pre = {}
    while time.time() - t0 < 480:
        r = ex(open(A + "c3pre.cs").read())
        k = "|".join(r.split("|")[:3]); pre[k] = pre.get(k, 0) + 1
        if r != last: log("  pre:", r[:230]); last = r
        if r.startswith("P|go"): break
        time.sleep(1.5 if r.startswith("P|card|") else 0.9)
    else: log("  PRE DID NOT END in 480 s:", last[:230])
    log(f"  pre took {time.time() - t0:.0f} s", json.dumps(pre)[:600])
    log("  day:", ex('var s = SessionManager.Instance.GetCurrentSession(); var c3 = new System.Collections.Generic.List<string>(); if (s.kitchenDecor != null) foreach (var d in s.kitchenDecor) if (d.StartsWith("C3Shop")) c3.Add(d); return "target " + Chapter3Proto.MoneyForStars + " guests " + Chapter3Proto.GuestsPerDay + " daySeconds " + Chapter3Proto.DaySeconds + " tables " + (SessionManager.Instance.OwnsStarItem(SessionManager.StarTableName) ? 2 : 1) + " ovens " + SessionManager.Instance.OvensOwned + " c3 " + string.Join(",", c3) + " cocoa " + Chapter3Proto.CocoaOpen + " tutorialSeen " + SessionManager.Instance.LessonSeen(Chapter3Proto.TutorialId) + " wallet " + SessionManager.Instance.GetTotalScore();'))
    ex(f"UnityEngine.Time.timeScale = {SPEED}f; return \"speed\";")
    counts = {}; t0 = time.time(); last_state = 0; orders = {}; spoil_next = False; lastr = ""
    while time.time() - t0 < 420:
        r = exf(A + "c3step.cs", BAKEMODE=BAKEMODE, SPOILNOW="true" if spoil_next else "false"); lastr = r
        body, _, otail = r.partition("|#O ")
        f = body.split("|"); kind = f[1] if len(f) > 1 else body[:20]
        counts[kind] = counts.get(kind, 0) + 1
        if kind == "done": break
        if not r.startswith("C|"): log("  step:", r[:300])
        if kind in ("noLM", "noC3"): log("  step:", r[:200]); time.sleep(1.0); continue
        if otail and otail != "-":
            since = otail.split(",")[0]
            if since not in orders:
                orders[since] = otail; ORD3.write(f"{TAG}\t{day}\t{attempt}\t{otail}\n"); ORD3.flush()
                time.sleep(THINK / SPEED)                      # reading the new order
        if time.time() - last_state > 20:
            log("  ", body[:120], counts, "orders", len(orders)); last_state = time.time()
        if kind == "tray": spoil_next = random.random() < SPOIL
        if kind == "cream":
            spoil_next = False
            time.sleep(max(STEP, float(f[2]) / SPEED)); continue   # the bag or the jar works on the cookie
        if kind == "kopen": time.sleep(KTRIP / SPEED)              # the handle and the two slides of a kitchen trip
        time.sleep(STEP)
    else: log("  DAY DID NOT END in 420 s:", lastr[:300])
    ex("UnityEngine.Time.timeScale = 1f; return \"speed 1\";")
    time.sleep(3.5)
    st = state(); log("END", st, counts, f"{time.time() - t0:.0f}s")
    ds = exf(A + "c3stats.cs", DAYINDEX=day); log("   ", ds)
    DAYS3.write(f"{TAG}\t{day}\t{attempt}\t{len(orders)}\t{ds}\t{st}\t{json.dumps(counts)}\t{time.time()-t0:.0f}\n"); DAYS3.flush()
    console(tag)
    if "panel True" in st:
        log(exf(A + "next.cs")); time.sleep(5); log(state())
    ex('SceneTransitionManager.Instance.TransitionToScene("Shop"); return "to shop";'); time.sleep(7)
    sl = ex(open(A + "shoplist_pt.cs").read()); SHOP.write(f"{TAG}\t{day}\tbefore\t{sl}\n"); SHOP.flush()
    shopping(day, tag)
    sl = ex(open(A + "shoplist_pt.cs").read()); SHOP.write(f"{TAG}\t{day}\tafter\t{sl}\n"); SHOP.flush()
    console("shop " + tag)
    map_visit(tag)
    log("  ", exf(A + "save_pt.cs", FILE="pt_" + TAG))
    m = re.search(r"\|daystars (\d+)\|done (\w+)", ds)
    return (int(m.group(1)) if m else -1), (m.group(2) if m else "?")

call("manage_editor", {"action": "stop"}); time.sleep(3)
log("GAME VIEW", ex(open(RC + "gv_Store1320.cs").read()))
log("RESTORE", exf(A + "restore_pt.cs", FILE="pt_" + TAG))
call("read_console", {"action": "clear"})
log("MENU", ex('UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity"); return "opened " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name + " compiling " + UnityEditor.EditorApplication.isCompiling + " data " + UnityEngine.Application.persistentDataPath;'))
call("manage_editor", {"action": "play"}); time.sleep(12)
log("RES", ex('try { UnityEditor.PlayModeWindow.SetCustomRenderingResolution(1320, 2868, "Phone 1320x2868"); } catch (System.Exception e) { return "set failed: " + e.Message; } uint w, h; UnityEditor.PlayModeWindow.GetRenderingResolution(out w, out h); return "play-mode resolution " + w + "x" + h + " | Screen " + UnityEngine.Screen.width + "x" + UnityEngine.Screen.height + " | product " + UnityEngine.Application.productName;'))
for _ in range(12):
    st0 = ex('var sm = SessionManager.Instance; if (sm == null) return "no SM"; var s = sm.GetCurrentSession(); return "session done " + sm.GetLevelsCompleted() + " money " + sm.GetTotalScore() + " ch1 " + sm.DaysDoneIn(1) + " ch2 " + sm.DaysDoneIn(2) + " ch3 " + sm.DaysDoneIn(3) + " stars " + sm.GetTotalStars() + " avail " + sm.StarsAvailable + " ch3open " + SessionManager.IsChapterOpen(3) + " chars " + string.Join(",", s.purchasedCharacters);')
    if st0.startswith("session"): break
    time.sleep(4)
log("RESUMED for chapter 3 day", FIRST3, "|", st0)
first = Chapter3First = 40
for d3 in range(FIRST3, LAST3 + 1):
    star_gift(first + d3 - 1)
    for attempt in range(4):
        stars, done = run_day3(first + d3 - 1, f"c3d{d3:02d}", attempt)
        if stars != 0: break
        log(f"NO STAR on chapter 3 day {d3} (attempt {attempt}): the day is played again, as a player must")
call("manage_editor", {"action": "stop"})
log("RUN COMPLETE")
