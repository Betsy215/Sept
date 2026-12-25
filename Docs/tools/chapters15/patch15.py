"""Patches a THROWAWAY copy of the game for the 15-day test: python3 patch15.py <copy> <product name>"""
import sys, re, json, os, shutil
R, NAME = sys.argv[1], sys.argv[2]; assert '/scratchpad/r15/ftc15' in R
from plan15 import D1, D2, D3
L = {int(k): v for k, v in json.load(open('lines15_final.json')).items()}; S = R + '/Assets/Scripts/'
def sub(path, pairs):
    t = open(S + path).read()
    for a, b in pairs:
        assert t.count(a) == 1, (path, t.count(a), a[:70]); t = t.replace(a, b)
    open(S + path, 'w').write(t)
p = R + '/ProjectSettings/ProjectSettings.asset'; t = open(p).read(); assert '  productName: FoodTruckCafe\n' in t; open(p, 'w').write(t.replace('  productName: FoodTruckCafe\n', '  productName: %s\n' % NAME))
f = lambda x: ('%g' % x) + 'f'
W = lambda w: 'null' if not w else 'new[]{ %s }' % ', '.join('("%s", %s)' % (k, f(v)) for k, v in w.items())
row = lambda ch: ',\n'.join('            new Day(%s, %s, %s, %d, %d, %d, %d, %d, %s)' % (f(D), f(g), f(pa), lo, hi, *L[ch][i], W(w)) for i, (D, g, pa, lo, hi, w, n) in enumerate((D1, D2)[ch - 1]))
row3 = ',\n'.join('            (%s, %s, %s, %s, %d, %d, %d)' % (f(a), f(b), f(g), f(c), *L[3][i]) for i, (a, b, g, c, n) in enumerate(D3))
open(S + 'LevelControl/DayPlan15.cs', 'w').write('''using System.Collections.Generic; using UnityEngine;
public static class DayPlan15
{
    public class Day { public float len, gap, patience; public int min, max, three, two, one; public (string, float)[] w;
        public Day(float l, float g, float p, int a, int b, int s3, int s2, int s1, (string, float)[] ww) { len = l; gap = g; patience = p; min = a; max = b; three = s3; two = s2; one = s1; w = ww; } }
    public static readonly Day[][] Days = { new[] {
''' + row(1) + ' }, new[] {\n' + row(2) + ''' } };
    public static readonly (float two, float three, float gap, float cocoa, int s3, int s2, int s1)[] C3 = {
''' + row3 + ''' };
    public static int Fails; public static int Bowls = 2;
    public static int Index => SessionManager.Instance != null ? SessionManager.Instance.GetCurrentLevelIndex() : 0;
    public static Day Of(int day) { var c = Chapter.Of(day); return c > 2 ? null : Days[c - 1][Mathf.Clamp(Chapter.DayInChapter(day) - 1, 0, 14)]; }
    public static Day Now { get { var lm = Object.FindObjectOfType<LevelManager>(); return Of(lm != null ? lm.CurrentIndex15 : Index); } }
    public static (float two, float three, float gap, float cocoa, int s3, int s2, int s1) Now3 => C3[Mathf.Clamp(Chapter.DayInChapter(Index) - 1, 0, 14)];
    public static int Line(int target, int stars)
    {
        int two = 0, one = 0;
        foreach (var c in Days) foreach (var d in c) if (d.three == target && two == 0) { two = d.two; one = d.one; }
        var n = Of(Index); if (n != null && n.three == target) { two = n.two; one = n.one; }
        if (Chapter.Of(Index) == 3) { two = Now3.s2; one = Now3.s1; }
        return stars >= 3 ? target : stars == 2 ? two : Mathf.RoundToInt(one * Mathf.Max(0.4f, 1f - 0.20f * Fails));
    }
    public static string Pick(List<string> foods, int day)
    {
        var d = Of(day); if (d == null || d.w == null) return foods[Random.Range(0, foods.Count)];
        float W(string f) { foreach (var x in d.w) if (x.Item1 == f) return x.Item2; return 1f; }
        var sum = 0f; foreach (var f in foods) sum += W(f); var r = Random.value * sum;
        foreach (var f in foods) { r -= W(f); if (r <= 0f) return f; } return foods[foods.Count - 1];
    }
}
''')
open(S + 'LevelControl/DayPlan15.cs.meta', 'w').write('fileFormatVersion: 2\nguid: 15da15da15da15da15da15da15da15da\n')
sub('Map/Chapter.cs', [('DaysPerChapter = { 12, 12, 15 }', 'DaysPerChapter = { 15, 15, 15 }'), ('public const int BonusDays = 2;', 'public const int BonusDays = 3;'),
    ('{ 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23 }', '{ 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 11, 11, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26 }')])
sub('Scoring/StarRule.cs', [('new[] { 34, 36, 42, 46, 48, 48, 48, 48, 48, 48, 50, 50 }', 'new[] { %s }' % ', '.join(str(x[0]) for x in L[1])), ('new[] { 36, 45, 46, 46, 47, 50, 52, 54, 54, 54, 56, 56 }', 'new[] { %s }' % ', '.join(str(x[0]) for x in L[2])),
    ('stars >= 3 ? target : Mathf.RoundToInt(target * (stars == 2 ? MoneyTwoStarPercent : MoneyOneStarPercent) / 100f)', 'DayPlan15.Line(target, stars)')])
sub('LevelControl/LevelManager.cs', [('public float DayDuration => currentLevelData != null ? currentLevelData.dayDurationSeconds : 0f;', 'public int CurrentIndex15 => currentLevelIndex;\n    public float DayDuration => DayPlan15.Of(currentLevelIndex) != null ? DayPlan15.Of(currentLevelIndex).len : currentLevelData != null ? currentLevelData.dayDurationSeconds : 0f;'),
    ('            orderSystem.maxOrderItems = currentLevelData.maxOrderItems;\n', '            orderSystem.maxOrderItems = currentLevelData.maxOrderItems;\n            var p15 = DayPlan15.Of(currentLevelIndex); if (p15 != null) { orderSystem.orderDisplayTime = p15.patience; orderSystem.timeBetweenOrders = p15.gap; orderSystem.minOrderItems = p15.min; orderSystem.maxOrderItems = p15.max; }\n')])
sub('ItemsAndOrders/OrderSystem.cs', [('var randomFood = activeFoodTypes[Random.Range(0, activeFoodTypes.Count)];   // duplicates allowed', 'var randomFood = DayPlan15.Pick(activeFoodTypes, DayPlan15.Index);')])
sub('Session/SessionManager.cs', [('(1, 5, "Choux"), (1, 8, "Cake")', '(1, 6, "Choux"), (1, 10, "Cake")'), ('{ (1, 4), (1, 7), (2, 2), (2, 4) }', '{ (1, 4), (1, 8), (2, 2), (2, 4) }'),
    ('Chapter2OpensAfterDays = 10;', 'Chapter2OpensAfterDays = 12;'), ('Chapter2StarDay = 8;', 'Chapter2StarDay = 9;'), ('Chapter2StarPrice = 15;', 'Chapter2StarPrice = 20;'), ('Chapter3StarPrice = 15;', 'Chapter3StarPrice = 20;')])
def even(P, n):
    import math
    seg = [math.dist(a, b) for a, b in zip(P, P[1:])]; T = sum(seg); out = []
    for i in range(n):
        x = T * i / (n - 1); k = 0
        while k < len(seg) - 1 and x > seg[k]: x -= seg[k]; k += 1
        q = min(1, x / seg[k]); out.append((P[k][0] + q * (P[k+1][0] - P[k][0]), P[k][1] + q * (P[k+1][1] - P[k][1])))
    return ', '.join('new Vector2(%d, %d)' % (round(a), round(b)) for a, b in out)
m = open(S + 'Map/MapScreen.cs').read()
for nm in ('Stars', 'StarsCh2'):
    i = m.index('private static readonly Vector2[] %s =' % nm); a = m.index('{', i); b = m.index('};', a)
    P = [(float(x), float(y)) for x, y in re.findall(r'new Vector2\((\d+), (\d+)\)', m[a:b])]; assert len(P) == 12
    m = m[:a] + '{ ' + even(P, 15) + ' ' + m[b:]
assert m.count('page == 1 ? SessionManager.Chapter2StarDay : bonusFrom - 1') == 1
open(S + 'Map/MapScreen.cs', 'w').write(m.replace('page == 1 ? SessionManager.Chapter2StarDay : bonusFrom - 1', 'bonusFrom - 1'))
sub('Chapter3/Chapter3Proto.cs', [('var cookies = Random.value < 0.6f ? 1 : 2;', 'var r15 = Random.value; var n15 = DayPlan15.Now3; var cookies = r15 < n15.three ? 3 : r15 < n15.three + n15.two ? 2 : 1;'),
    ('for (var tries = 0; tries < 8 && k > 0 && Same(it, g.order[0]); tries++) it = RandomCookie();', 'for (var tries = 0; tries < 8 && k > 0 && g.order.Exists(o => Same(it, o)); tries++) it = RandomCookie();'),
    ('CocoaOn ? Random.Range(1, 3) : 1;', 'CocoaOn ? (Random.value < DayPlan15.Now3.cocoa ? 2 : 1) : 1;'),
    ('DayMoney = { 50, 55, 55, 60, 70, 70, 65, 70, 75, 75, 75, 75, 80, 80, 80 }', 'DayMoney = { %s }' % ', '.join(str(x[0]) for x in L[3])),
    ('MoneyForStars = DayMoney[day - 1]; liveStars = -1;', 'MoneyForStars = DayMoney[day - 1]; SpawnGap = DayPlan15.Now3.gap; liveStars = -1;')])
sub('Food/IceCreamStation.cs', [('public const int WafflesPerSession = 2;', 'public static int WafflesPerSession => DayPlan15.Bowls;')])
print('patched', R)
