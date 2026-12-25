"""the robot's days as if the seven new upgrades had been paid for: its own earnings buy cheapest first; its tips are moved by the model's
difference between the two sets of cards. python3 paid15.py A typ typical"""
import sys, re, json, random, statistics as st, io, contextlib
from collections import Counter
from plan15 import *
def run(X, TAG, P, quiet=False):
    with contextlib.redirect_stdout(io.StringIO()):
        av = sys.argv; sys.argv = ['cmp15.py', X, TAG, P]; g = {}; exec(open('cmp15.py').read(), g); sys.argv = av
    L = g['L']; own = set(); W = 0; C = {1: Counter(), 2: Counter()}; R = {1: Counter(), 2: Counter()}; tr = {}; out = []; when = {}; tip = {1: [], 2: []}; mod = {1: [], 2: []}
    for (d, k), r in zip(g['kits'], g['rows']):
        ch, dd = d // 15 + 1, d % 15 + 1; G = lambda n: float(re.search(r'\|%s ([\d.]+)' % n, r[4]).group(1))
        def m(kk):
            D, gap, pa, lo, hi, w, nm = (D1 if ch == 1 else D2)[dd-1]; F = T.foods_of(ch, dd, N1 if ch == 1 else N2)
            return st.mean(T.run_day(P, ch, D, gap, pa, lo, hi, F, weights=[(w or {}).get(f, 1) for f in F] if w else None, rnd=random.Random(i), scoops=(2 if dd == 1 else 3 if dd < WELLS4 else 4) if ch == 2 else 3, cone=0.6 if ch == 2 else 0, soft=ch == 1 and dd == 1, **kit(kk, ch))['tips'] for i in range(200))
        yl = {'Yoga lady'} & k; mf = m(k); mp = m(own | yl); t = G('tips'); tp = t - mf + mp; a = tr.get(d, 0); tr[d] = a + 1
        s0 = star(t, L[ch][dd-1], a); s1 = star(tp, L[ch][dd-1], a); R[ch][s0] += 1; C[ch][s1] += 1; tip[ch].append(t); mod[ch].append(mf)
        W += tp + PAY[s1] * (a == 0); out.append((ch, dd, t, s0, round(tp), s1, round(W)))
        for n, p, c in sorted((z for z in SHELF if z[2] <= (1 if d < 14 else 2)), key=lambda z: z[1]):
            if n in own: continue
            if W < p: break
            W -= p; own.add(n); when[n] = '%d.%d' % (ch, dd)
    if not quiet:
        for o in out: print('  %d.%02d tips %3.0f stars %d | paid: tips %3d stars %d wallet %5d' % o)
    print(TAG, 'as played', {c: dict(R[c]) for c in R}, '| if paid', {c: dict(C[c]) for c in C}, 'wallet at the end', round(W)); print('  bought', when)
    return dict(R=R, C=C, wallet=round(W), when=when, tips=tip, model=mod)
if __name__ == '__main__': run(*sys.argv[1:4])
