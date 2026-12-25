"""robot.json for the page and the paper: the robots' days of 24 December counted on the final star lines"""
import json, re, io, sys, contextlib, statistics as st
from collections import Counter
import paid15
from plan15 import star, D1, D2, D3
FL = json.load(open('lines15_final.json')); rows = []; notes = []; days = []; INFO = {}
for X, TAG, P, NM in (('A', 'typ', 'typical', 'Typical'), ('B', 'good', 'good', 'Steady')):
    with contextlib.redirect_stdout(io.StringIO()):
        av = sys.argv; sys.argv = ['cmp15.py', X, TAG, P]; g = {}; exec(open('cmp15.py').read(), g); paid15_out = io.StringIO()
        with contextlib.redirect_stdout(paid15_out): r = paid15.run(X, TAG, P)
        o3 = io.StringIO(); sys.argv = ['cmp15c3.py', X, TAG, P]
        with contextlib.redirect_stdout(o3): exec(open('cmp15c3.py').read(), {})
        sys.argv = av
    t12 = [(int(a), int(b), float(c), float(d), int(e)) for a, b, c, d, e in re.findall(r'^  (\d)\.(\d+) tips +(\d+) stars \d \| paid: tips +(\d+) stars \d wallet +(-?\d+)', paid15_out.getvalue(), re.M)]
    t3 = [(3, int(a), float(b), float(m), int(w)) for a, b, m, w in re.findall(r'^  3\.(\d+)r? .*?\| \$ *(\d+) guests.*?\| \$ *(\d+) \(\d+\).*?wallet (\d+)', o3.getvalue(), re.M)]
    for ch in (1, 2, 3):
        q = [x for x in t12 if x[0] == ch] if ch < 3 else t3
        c = Counter(star(x[2], FL[str(ch)][x[1]-1]) for x in q); mod = st.mean(r['model'][ch]) if ch < 3 else st.mean(x[3] for x in q)
        rows.append([f'{NM}, chapter {ch}', len(q), '$ %d' % round(st.mean(x[2] for x in q)), '$ %d' % round(mod), c[3], c[2], c[1], c[0], '$ %s' % format(q[-1][4], ',')])
        if ch == 2: cp = Counter(star(x[3], FL['2'][x[1]-1]) for x in q); INFO[NM] = {k: cp[k] for k in (3, 2, 1, 0)}
        for x in q: nm = (D1 if ch == 1 else D2 if ch == 2 else D3)[x[1]-1][-1]; days.append(f'{NM:8s} {ch}.{x[1]:02d} {nm:15s} tips ${x[2]:3.0f}  line {FL[str(ch)][x[1]-1]}  stars {star(x[2], FL[str(ch)][x[1]-1])}')
print('chapter 2 if the new upgrades had been paid', INFO)
for r in rows: print(r)
json.dump({'rows': rows, 'info': INFO, 'days': days, 'notes': [], 'card': ''}, open('robot_raw.json', 'w'))
