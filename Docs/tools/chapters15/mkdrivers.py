import sys
R='/Users/betzthebest/Desktop/Sept/Store/robot_2026-12-24/scripts/autoplay/'
HELP='''
# ---- 15-day test: prices of the plan, and the plan's own stock upgrades as "virtual" cards (paid from the wallet, applied each day)
VFILE = OUT + f"v15_{TAG}.json"; VOWN = set(json.load(open(VFILE))) if os.path.exists(VFILE) else set()
CARDS = [("Yoga",130,1),("KDecorRug",140,1),("Coffee",160,1),("PotGreen",200,1),("v:Bread",220,1),("v:Apple",250,1),("Oven",300,1),("KDecorTop",330,1),("CoffeeMachine",360,1),("v:Juice",400,1),("Chef",450,1),
         ("v:Coconut",300,2),("KDecorRail",360,2),("v:Choux",380,2),("v:Wells",400,2),("KDecorShelf",500,2),("v:Waffle",600,2),("PotFlowers",650,2),
         ("C3ShopBoard",180,3),("C3ShopMug",150,3),("C3ShopSheet",250,3),("C3ShopOven",450,3)]
RBOUGHT = set()
def big_stock():
    """the bigger baskets, trays and jug: set at the start of the day"""
    c = "var o = \\"stock\\";"
    for v, t, n in (("v:Bread","Bread",6),("v:Apple","Apple",6),("v:Juice","Juice",8),("v:Choux","Choux",6),("v:Coconut","Coconut",6)):
        if v in VOWN: c += f'{{ var f = UnityEngine.Object.FindObjectOfType<{t}>(); var r = f != null ? f.GetComponent<RefillableItem>() : null; if (r != null) {{ r.OverrideMaxCount({n}); r.RefillToFull(); o += " {t}:" + r.GetMaxCount(); }} }}'
    c += f"DayPlan15.Bowls = {4 if 'v:Waffle' in VOWN else 2}; DayPlan15.Fails = {getattr(big_stock, 'fails', 0)}; return o + \\" bowls \\" + DayPlan15.Bowls + \\" fails \\" + DayPlan15.Fails;"
    log("  ", ex(c))
def shopping(chapter):
    """cheapest card first, from the shelves that are open"""
    pr = ",".join('{"%s",%d}' % (n, p) for n, p, _ in CARDS if n[:2] != "v:")
    log("  ", ex('var P = new System.Collections.Generic.Dictionary<string,int>{' + pr + '}; var n = 0; foreach (var c in UnityEngine.Resources.FindObjectsOfTypeAll<ShopItemController>()) { if (!c.gameObject.scene.IsValid()) continue; var k = c.itemType == ItemType.Upgrade ? c.upgradeFoodType : c.itemName; if (P.ContainsKey(k)) { c.price = P[k]; n++; } } return "prices set " + n;'))
    for _ in range(8):
        w = ex('return "W " + SessionManager.Instance.GetTotalScore();'); m = re.match(r"W (\\d+)", w)
        if not m: log("  wallet?", w); return
        w = int(m.group(1)); todo = sorted((p, n) for n, p, c in CARDS if c <= chapter and n not in VOWN and n not in RBOUGHT)
        if not todo or todo[0][0] > w: log("  shop: wallet", w, "next", todo[:1]); return
        p, n = todo[0]
        if n[:2] == "v:":
            log("  ", ex(f'SessionManager.Instance.DeductScore({p}); return "V|bought {n} {p} wallet " + SessionManager.Instance.GetTotalScore();')); VOWN.add(n); json.dump(sorted(VOWN), open(VFILE, "w"))
        else:
            c = open(A + "shopbuy_c3.cs").read(); i = c.index('new[]{"C3ShopBoard"'); j = c.index("};", i)
            b = ex(c[:i] + 'new[]{"' + n + '"' + c[j:]); log("  ", b); RBOUGHT.add(n)   # bought, or not for sale here (locked, owned): never asked again this run
            if "locked:" in b: LOCKED.append(n)
        time.sleep(0.8)
LOCKED = []
'''
def make(src, dst, ch3):
    s=open(R+src).read()
    def rep(a,b,n=1):
        nonlocal s
        assert s.count(a)==n,(src,s.count(a),a[:80]); s=s.replace(a,b)
    rep('/Captures/pt1224/"','/Captures/r15/"')
    if ch3:
        rep('\ndef tutorial(', HELP+'\ndef tutorial(')
        i=s.index("    for _ in range(6):\n        b = ex(open(A + \"shopbuy_c3.cs\")"); j=s.index("    sb = exf(A + \"starbuy_c3.cs\"",i)
        s=s[:i]+"    for n in LOCKED: RBOUGHT.discard(n)\n    LOCKED.clear(); shopping(3)\n"+s[j:]
        rep("first = Chapter3First = 24","first = Chapter3First = 30")
        rep('    ex(f"UnityEngine.Time.timeScale = {SPEED}f; return \\"speed\\";")\n','    big_stock.fails = attempt; big_stock()\n    ex(f"UnityEngine.Time.timeScale = {SPEED}f; return \\"speed\\";")\n')
        rep("for attempt in range(3):","for attempt in range(6):")
    else:
        rep('\ndef tutorial(', HELP+'\ndef tutorial(')
        i=s.index("    for _ in range(6):\n        b = ex(open(A + \"shopbuy_pt1218.cs\")"); j=s.index("    sb = exf(A + \"starbuy_pt.cs\"",i)
        s=s[:i]+"    shopping(1 if day < 15 else 2)\n"+s[j:]
        rep("range(max(0, START), 12)","range(max(0, START), 15)"); rep("range(max(1, START - 12 + 1), LAST2 + 1)","range(max(1, START - 15 + 1), LAST2 + 1)"); rep("play(12 + d2 - 1","play(15 + d2 - 1")
        rep('    ex(f"UnityEngine.Time.timeScale = {SPEED}f; return \\"speed\\";")\n    counts','    big_stock.fails = run_day.attempt; big_stock()\n    ex(f"UnityEngine.Time.timeScale = {SPEED}f; return \\"speed\\";")\n    counts')
        rep("    for attempt in range(3):\n        decor","    for attempt in range(6):\n        run_day.attempt = attempt\n        decor")
    open(dst,'w').write(s)
for x in 'AB':
    d=f'/private/tmp/claude-501/s/505996376642/scratchpad/r15/ftc15{x}/Docs/tools/autoplay/'
    import shutil
    for f in ('c3pre.cs','c3stats.cs','c3step.cs','shopbuy_c3.cs','starbuy_c3.cs'): shutil.copy(R+f,d+f)
    make('driver_pt1224y.py',d+'driver_15.py',False); make('driver_c3x.py',d+'driver_15c3.py',True)
print('drivers ok')
