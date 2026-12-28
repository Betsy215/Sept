"""Makes the robots of the 20-day chapters (27 December 2026) from the robot run of 24 December (Store/robot_2026-12-24):
Docs/tools/autoplay/driver_20.py (chapters 1 and 2) and driver_20c3.py (chapter 3). What changes: 20 days a chapter (chapter 2
starts at day index 20, chapter 3 at 40), the star day's gift star, and the shop: the next door first (door20.cs), then the
cheapest card (shopbuy_20.cs), the star shop once the next chapter is open. Logs in Captures/b20/.
  python3 Docs/tools/autoplay/driver_20.py TAG SPEED STEP KTRIP LAST2 [START] [SHOTS] [PREBREW]
  python3 Docs/tools/autoplay/driver_20c3.py TAG SPEED STEP KTRIP THINK SPOIL BAKEMODE [FIRST3] [LAST3]
Paces used: real 1.5 0.43 3.5 (prebrew 1; cabin think 1.5 spoil 0.05 bake 1), quick 1.5 0.2 2.0 (1; 0.8 0.02 0), slow 1.5 0.8 5.0 (0; 2.5 0.1 2)."""
import os
R = '/Users/betzthebest/Desktop/Sept/Store/robot_2026-12-24/scripts/autoplay/'
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'autoplay') + '/'
HELP = '''
def shopping(day, tag):
    """the next door first (from 25 own stars on the coins are kept for it), then the cheapest card the wallet pays; the star shop once the next chapter is open"""
    ch = 1 if day < 20 else 2 if day < 40 else 3; decor = False
    d = ex(open(A + "door20.cs").read()); log("  ", d); SHOP.write(f"{TAG}\\t{day}\\tdoor\\t{d}\\n")
    if "saving coins" not in d:
        for _ in range(8):
            b = ex(open(A + "shopbuy_20.cs").read()); log("  ", b)
            if not b.startswith("B|bought"): break
            if "KDecor" in b: decor = True
            time.sleep(1)
    m = re.search(r"for chapter (\\d)", d)
    if m is None or int(m.group(1)) > ch + 1 or ch == 3:
        sb = exf(A + ("starbuy_c3.cs" if ch == 3 else "starbuy_pt.cs"), MODE="buy"); log("  ", sb); SHOP.write(f"{TAG}\\t{day}\\tstarbuy\\t{sb}\\n")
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
'''
def make(src, dst, ch3):
    s = open(R + src).read()
    def rep(a, b, n=1):
        nonlocal s
        assert s.count(a) == n, (src, s.count(a), a[:80]); s = s.replace(a, b)
    rep('/Captures/pt1224/"', '/Captures/b20/"'); rep('\ndef tutorial(', HELP + '\ndef tutorial(')
    # a chapter's first-day tutorial shows the new recipe's card between its lines (chapter 2: after the flower gift): closed like a tap
    rep('        r = exf(A + "tutstep_r35.cs", PRESSEND="false", TAPNOW="false"); seen[r] = seen.get(r, 0) + 1\n',
        '        r = exf(A + "tutstep_r35.cs", PRESSEND="false", TAPNOW="false"); seen[r] = seen.get(r, 0) + 1\n'
        '        if r.startswith("T|wait") or r == "T|none":\n'
        '            rc = ex(\'if (!RecipeCard.Running) return "no"; var b = UnityEngine.GameObject.Find("RecipeCard"); if (b == null) return "no"; foreach (var x in b.GetComponentsInChildren<UnityEngine.UI.Button>()) x.onClick.Invoke(); return "recipe card closed";\')\n'
        '            if rc == "recipe card closed": log("  tut:", rc); time.sleep(1.2)\n')
    if ch3:
        i = s.index('    for _ in range(6):\n        b = ex(open(A + "shopbuy_c3.cs")'); j = s.index('    sl = ex(open(A + "shoplist_pt.cs").read()); SHOP.write(f"{TAG}\\t{day}\\tafter', i)
        s = s[:i] + '    shopping(day, tag)\n' + s[j:]
        rep('first = Chapter3First = 24', 'first = Chapter3First = 40'); rep('LAST3 = int(sys.argv[9]) if len(sys.argv) > 9 else 15', 'LAST3 = int(sys.argv[9]) if len(sys.argv) > 9 else 20')
        rep('    for attempt in range(3):\n        stars, done = run_day3(', '    star_gift(first + d3 - 1)\n    for attempt in range(4):\n        stars, done = run_day3(')
    else:
        i = s.index('    bought_decor = False\n    for _ in range(6):\n        b = ex(open(A + "shopbuy_pt1218.cs")'); j = s.index('    sl = ex(open(A + "shoplist_pt.cs").read()); SHOP.write(f"{TAG}\\t{day}\\tafter', i)
        s = s[:i] + '    bought_decor = shopping(day, tag)\n' + s[j:]
        rep('    log(ex(open(A + "startday.cs").read())); time.sleep(1)\n', '    log(ex(open(A + "startday.cs").read())); time.sleep(1)\n    after_ready(tag)\n')
        rep('range(max(0, START), 12)', 'range(max(0, START), 20)'); rep('range(max(1, START - 12 + 1), LAST2 + 1)', 'range(max(1, START - 20 + 1), LAST2 + 1)'); rep('play(12 + d2 - 1', 'play(20 + d2 - 1')
        rep('    for attempt in range(3):\n        decor = run_day(', '    star_gift(day)\n    for attempt in range(4):\n        decor = run_day(')
    open(D + dst, 'w').write(s)
make('driver_pt1224y.py', 'driver_20.py', False); make('driver_c3x.py', 'driver_20c3.py', True); print('robots written')
