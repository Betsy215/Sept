"""chapter 3: robot's days against the model: python3 cmp15c3.py A typ typical"""
import sys, re, json, random, os, statistics as st
from collections import Counter
from plan15 import *
X, TAG, P = sys.argv[1:4]; L = json.load(open('lines15_final.json'))['3']; f = f'ftc15{X}/Captures/r15/pt_{TAG}_c3days.tsv'
C = Counter(); D = []; TI = []
if os.path.exists(f):
    for r in (l.split('\t') for l in open(f)):
        d = int(r[1]) - 29; a = int(r[2]); g = lambda n: re.search(r'\|%s ([\w.,]*)' % n, r[4]).group(1)
        two, three, gap, coc, nm = D3[d-1]; c3 = g('c3')
        k = dict(ovens=int(g('ovens')), tables=int(g('tables')), sheet='Sheet' in c3, board='Board' in c3, mug='Mug' in c3 and d > 4)
        m = [(lambda q: q['tips'] + q['table'])(c3x.Plan(d, C3[P], two=two, three=three, gap=gap, cocoa=coc, rnd=random.Random(i), **k).run()) for i in range(200)]
        t = float(g('tips')); s = int(g('daystars')); C[star(t, L[d-1], a)] += 1; D.append(t - st.mean(m)); TI.append(t)
        print(f"  3.{d:02d}{'r' if a else ' '} {nm:14s} | ${t:3.0f} guests {g('counter')} stars {star(t, L[d-1], a)} (game best {s}) | ${st.mean(m):3.0f} ({st.pstdev(m):.0f}) | {L[d-1]} wallet {g('wallet')} | {c3} tables {g('tables')} ovens {g('ovens')}")
    if D: print(f'chapter 3: robot minus model {st.mean(D):+.1f} a day over {len(D)} days, tips {st.mean(TI):.0f}; stars', {q: C[q] for q in (3, 2, 1, 0)})
