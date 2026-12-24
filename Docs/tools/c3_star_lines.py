"""Chapter 3's star lines against the day model (24 December 2026). Prints, for each day, the chance of 3/2/1/0 stars
for the players and kits of the model, and the stars over the chapter. Needs c3sim.py (the day written from
Chapter3Proto.cs) beside it.   python3 -I c3_star_lines.py [plays per cell]"""
import os, random, statistics, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from c3sim import Sim
N = int(sys.argv[1]) if len(sys.argv) > 1 else 400
SETS = {
    'live 2026.12.23 (80 % / half)': ([30, 35, 35, 40, 40, 40, 35, 40, 40, 40, 40, 40, 55, 55, 55], None),
    'next release (70 % / 55 %)': ([50, 55, 55, 60, 70, 70, 65, 70, 75, 75, 75, 75, 80, 80, 80], (70, 55)),
}
KITS = {'one table': lambda d: dict(ovens=2, tables=1), 'two tables': lambda d: dict(ovens=2, tables=2),
        'all cards': lambda d: dict(ovens=3, sheet=True, board=d >= 3, mug=d >= 5, tables=2)}

def stars(x, t, p):
    if p is None: return 3 if x >= t else 2 if x >= round(t * .8) else 1 if x * 2 > t else 0
    return 3 if x >= t else 2 if x >= round(t * p[0] / 100) else 1 if x >= round(t * p[1] / 100) else 0

money = {}
for prof in ('careful', 'average', 'slow', 'veryslow'):
    for k, f in KITS.items():
        for d in range(1, 16):
            r = [Sim(d, prof, rnd=random.Random(1000 * d + i), **f(d)).run() for i in range(N)]
            money[prof, k, d] = [x['tips'] + x['table'] for x in r]
for name, (line, p) in SETS.items():
    print('\n==', name, line)
    for k in KITS:
        print(' --', k)
        for prof in ('careful', 'average', 'slow', 'veryslow'):
            tot, cells = 0, []
            for d in range(1, 16):
                s = [stars(x, line[d - 1], p) for x in money[prof, k, d]]; tot += statistics.mean(s)
                cells.append('/'.join('%2.0f' % (100 * s.count(q) / N) for q in (3, 0)))
            print('   %-8s %4.1f of 45 | 3 stars / no star %%: %s' % (prof, tot, '  '.join(cells)))
