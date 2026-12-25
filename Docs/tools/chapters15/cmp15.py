"""robot's days against the model with the same cards: python3 cmp15.py A typ typical"""
import sys, re, json, random, statistics as st
from plan15 import *
X, TAG, P = sys.argv[1:4]; L = {int(k): v for k, v in json.load(open('lines15_final.json')).items()}
NM = {'Yoga':'Yoga','KDecorRug':'Rug','Coffee':'Extra cup','PotGreen':'Small plant','v:Bread':'Bread basket','v:Apple':'Apple basket','Oven':'Second oven','KDecorTop':'Kitchen top','CoffeeMachine':'Coffee machine','v:Juice':'Juice jug','Chef':'Chef','v:Coconut':'Coconut tray','KDecorRail':'Kitchen rail','v:Choux':'Choux tray','v:Wells':'Deep wells','C3ShopOven':'Third oven','KDecorShelf':'Kitchen shelf','v:Waffle':'Waffle plate','PotFlowers':'Flower pot','C3ShopBoard':'Decorating tray','C3ShopMug':'Extra mug','C3ShopSheet':'Baking sheet'}
own = set(); kits = []; cur = None
for l in open(f'ftc15{X}/Captures/r15/pt_{TAG}_run.log'):
    m = re.search(r'===== DAY index (\d+)', l)
    if m: kits.append((int(m.group(1)), set(own)))
    m = re.search(r'\|bought (\S+) ', l)
    if m and not 'SB|' in l: own.add(NM.get(m.group(1), m.group(1)))
    m = re.search(r'stock (.*)bowls (\d)', l)
    if m and kits:
        for a, b in (('Bread', 'Bread basket'), ('Apple', 'Apple basket'), ('Juice', 'Juice jug'), ('Choux', 'Choux tray'), ('Coconut', 'Coconut tray')):
            if a + ':' in m.group(1): kits[-1][1].add(b); own.add(b)
        if m.group(2) == '4': kits[-1][1].add('Waffle plate'); own.add('Waffle plate')
    if 'bought StarYoga' in l: own.add('Yoga lady')
    if 'bought StarTable' in l: own.add('Dining table')
rows = [r.split('\t') for r in open(f'ftc15{X}/Captures/r15/pt_{TAG}_days.tsv')]; diffs = {1: [], 2: []}; big = {1: [], 2: []}; tr = {}
from collections import Counter
print(f'{TAG}: day | robot tips, lost, stars | model tips (sd), lost | line'); stars = Counter()
for (d, k), r in zip(kits, rows):
    ch, dd = d // 15 + 1, d % 15 + 1; g = lambda n: float(re.search(r'\|%s ([\d.]+)' % n, r[4]).group(1))
    D, gap, pa, lo, hi, w, nm = (D1 if ch == 1 else D2)[dd-1]; F = T.foods_of(ch, dd, N1 if ch == 1 else N2)
    s = [T.run_day(P, ch, D, gap, pa, lo, hi, F, weights=[(w or {}).get(f, 1) for f in F] if w else None, rnd=random.Random(i), scoops=(2 if dd == 1 else 3 if dd < WELLS4 else 4) if ch == 2 else 3, cone=0.6 if ch == 2 else 0, soft=ch == 1 and dd == 1, **kit(k, ch)) for i in range(200)]
    x = [y['tips'] for y in s]; tips = g('tips'); a = tr.get(d, 0); tr[d] = a + 1; sr = star(tips, L[ch][dd-1], a); diffs[ch].append(tips - st.mean(x)); big[ch].append(lo >= 3); stars[ch, sr] += 1
    print(f"  {ch}.{dd:02d}{'r' if a else ' '} {nm:15s} | ${tips:3.0f} lost {g('lost'):.0f} stars {sr} (game {int(g('prevstars'))}) items {r[3]} | ${st.mean(x):3.0f} ({st.pstdev(x):.0f}) lost {st.mean(y['lost'] for y in s):.1f} | {L[ch][dd-1]} wallet {g('wallet'):.0f}")
for ch in (1, 2):
    if diffs[ch]: print(f'chapter {ch}: robot minus model {st.mean(diffs[ch]):+.1f} a day (big orders {st.mean([x for x, b in zip(diffs[ch], big[ch]) if b] or [0]):+.1f}, others {st.mean([x for x, b in zip(diffs[ch], big[ch]) if not b] or [0]):+.1f}) over {len(diffs[ch])} days; stars', {q: stars[ch, q] for q in (3, 2, 1, 0)})
