"""28 Dec 2026: saved games of every older layout (12 + 16, 10 + 10, 12 + 12 + 15 days) opened by today's game. Nothing the
player had may be lost: stars, coins, foods, decorations, open chapters, days done; opening twice changes nothing more; and
the next day starts and serves.   python3 Docs/tools/autoplay/save_moves_test.py [play]     (editor open)
Reads Captures/session_*.json here and in the main checkout, plus saves of the live layout made below. Log: Captures/replay/."""
import sys, os, glob, json, time, re
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); import replay_menu_test as T
SUMMARY = '''var sm = SessionManager.Instance; var s = sm.GetCurrentSession(); if (s == null) return "NOSESSION"; System.Func<System.Collections.Generic.List<string>, string> J = l => { if (l == null) return ""; var x = new System.Collections.Generic.List<string>(l); x.Sort(string.CompareOrdinal); return string.Join(",", x.ToArray()); };
return "stars " + sm.GetTotalStars() + "|granted " + s.starsGranted + "|spent " + s.starsSpent + "|coins " + s.totalScore + "|done " + sm.DaysDoneIn(1) + "," + sm.DaysDoneIn(2) + "," + sm.DaysDoneIn(3) + "|open " + SessionManager.IsChapterOpen(2) + "," + SessionManager.IsChapterOpen(3) + "|foods " + J(s.purchasedFoodItems) + "|people " + J(s.purchasedCharacters) + "|decor " + J(s.purchasedDecor) + "|kitchen " + J(s.kitchenDecor) + "|at " + s.currentLevel + "|next " + sm.NextDayIn(Chapter.Of(s.currentLevel)) + "|cups " + sm.GetFoodUpgradeLevel(IceCreamStation.CupUpgrade) + "|ice " + sm.GetFoodUpgradeLevel("IceCream") + "|ovens " + sm.OvensOwned + "|v " + s.daysVersion + s.openVersion + s.cupsVersion;'''
def load(j):
    esc = j.replace("\\", "\\\\").replace('"', '\\"')
    return T.ex('PlayerPrefs.SetString("FoodTruckSession", "%s"); PlayerPrefs.Save(); typeof(SessionManager).GetMethod("LoadSession", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance).Invoke(SessionManager.Instance, null); %s' % (esc, SUMMARY))
def again(): return T.ex('typeof(SessionManager).GetMethod("LoadSession", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance).Invoke(SessionManager.Instance, null); ' + SUMMARY)
def D(r): return dict((p.partition(" ")[0], p.partition(" ")[2]) for p in r.split("|"))
def live(c1, c2, c3, **kw):
    """a save as 2026.12.25 writes it: chapters of 12, 12 and 15 days"""
    base = json.load(open(T.BASE + "/Captures/session_pt_m24f.json")); n = 39 if c3 else 24 if c2 else 12; st = [0] * n
    for i in range(c1): st[i] = 1 + i % 3
    for i in range(c2): st[12 + i] = 1 + i % 3
    for i in range(c3): st[24 + i] = 1 + i % 3
    base.update(daysVersion=1, flowVersion=1, payVersion=1, levelStars=st, chapterDone=[c1, c2, c3], levelsCompleted=(c1 if c1 < 12 else 12 + (c2 if c2 < 12 else 12 + c3)), chapter2Claimed=c2 > 0, chapter3Claimed=c3 > 0, starsSpent=0, starsGranted=0, totalScore=321.0)
    base["currentLevel"] = 24 + c3 if c3 else 12 + c2 if c2 else c1; base.update(kw)
    for k in ("openVersion", "cupsVersion"): base.pop(k, None)
    return json.dumps(base)
def cases():
    seen = set()
    for p in sorted(glob.glob(T.BASE + "/Captures/session_*.json") + glob.glob(T.BASE.split("/.claude")[0] + "/Captures/session_*.json")):
        j = open(p).read()
        try: s = json.loads(j)
        except Exception: continue
        key = (s.get("daysVersion"), s.get("levelsCompleted"), str(s.get("chapterDone")), sum(s.get("levelStars") or []), s.get("totalScore"))
        if key in seen: continue
        seen.add(key); yield os.path.basename(p)[8:-5], j
    for c in [(0, 0, 0), (3, 0, 0), (8, 0, 0), (11, 0, 0), (12, 0, 0), (10, 4, 0), (12, 7, 0), (12, 12, 0), (12, 12, 1), (12, 12, 9), (12, 12, 15), (12, 8, 6)]: yield "live %d+%d+%d" % c, live(*c)
def main():
    T.right_editor(); T.call("manage_editor", {"action": "stop"}); time.sleep(4); T.ex('UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity"); return "opened";'); T.call("manage_editor", {"action": "play"}); time.sleep(12)
    for _ in range(15):
        if T.ex('return SessionManager.Instance == null ? "no" : "yes";') == "yes": break
        time.sleep(4)
    playable = []
    for name, j in cases():
        s = json.loads(j); r = load(j); d = D(r); T.log(f"--- {name}: {r[:330]}")
        if "stars" not in d: T.check(f"{name}: opens", False, r[:200]); continue
        had = sum(s.get("levelStars") or []) + s.get("starsGranted", 0); have = int(d["stars"]) + int(d["granted"]); T.check(f"{name}: stars kept", have >= had, f"{had} -> {have}")
        T.check(f"{name}: stars not multiplied", have <= had + 4, f"{had} -> {have}")
        c0, c1 = s.get("totalScore", 0), float(d["coins"]); T.check(f"{name}: coins kept", c1 >= int(c0) and c1 <= c0 + 1000, f"{c0} -> {c1}")
        for k, f in (("purchasedFoodItems", "foods"), ("purchasedCharacters", "people"), ("purchasedDecor", "decor"), ("kitchenDecor", "kitchen")): T.check(f"{name}: {f} kept", set(s.get(k) or []) <= set(d[f].split(",")), sorted(set(s.get(k) or []) - set(d[f].split(","))))
        at = int(d["at"]); ch = at // 20 + 1; op = [True] + [x == "True" for x in d["open"].split(",")]; T.check(f"{name}: next day is in an open chapter", ch <= 3 and op[ch - 1], d["at"]); T.check(f"{name}: next day is that chapter's next", at == int(d["next"]), (d["at"], d["next"]))
        if s.get("daysVersion") == 1:
            done = s.get("chapterDone"); T.check(f"{name}: days done kept", d["done"] == ",".join(str(x) for x in (done + [0, 0, 0])[:3]), (done, d["done"]))
            T.check(f"{name}: chapters stay open", op[1] == (s.get("chapter2Claimed") or done[0] >= 12 or done[1] > 0) and op[2] == (s.get("chapter3Claimed") or (len(done) > 1 and done[1] >= 12) or (len(done) > 2 and done[2] > 0)), d["open"])
            T.check(f"{name}: cups", d["cups"] == ("4" if op[1] else "1"), d["cups"])
        T.check(f"{name}: opened again, nothing changes", again() == r, again()[:300]); playable.append((name, j, at))
    T.errors("after opening every save")
    if "play" in sys.argv:
        for name, j, at in [x for x in playable if x[0] in ("live 8+0+0", "live 12+0+0", "live 10+4+0", "live 12+12+9", "pt_fast1207", "pt_rel1216", "backup_before_pt1202", "pt_normal")]:
            load(j); T.go(at); p = T.probe(); T.log(f"--- plays on: {name} idx {at} {p['raw'][:260]}")
            if at < 40:
                T.kitchen(True); T.exf(T.A + "kitchen_morning.cs", FIX="true"); T.kitchen(False); T.exf(T.A + "table_morning.cs", FIX="true"); T.ex(open(T.A + "startday.cs").read()); time.sleep(1.5); kinds = {}; t0 = time.time(); T.ex("UnityEngine.Time.timeScale = 3f; return 1;")
                while time.time() - t0 < 12: k = T.exf(T.A + "step_pt.cs", PREBREW="false").split("|")[1]; kinds[k] = kinds.get(k, 0) + 1; time.sleep(0.25)
                T.ex("UnityEngine.Time.timeScale = 1f; return 1;"); T.check(f"{name}: plays on", kinds.get("served", 0) > 0, kinds); T.log("  ", kinds)
            T.shot("save_" + re.sub(r"\W+", "_", name)); T.errors(name)
    T.call("manage_editor", {"action": "stop"}); T.log(f"=== {T.good} checks right, {len(T.bad)} wrong"); [T.log("  -", b) for b in T.bad]
if __name__ == "__main__": main()
