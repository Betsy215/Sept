"""The 60 days as the game has them (27 December 2026) and what a player of each pace earns on them, from table20.py.
  python3 days20.py            every table day: tips by pace, the stars they give against the day's line
The numbers here mirror the game: LevelNData.asset (clock, pace, patience, sizes), DayPlan.cs (sizes of days 13 to 20),
StarRule.DayMoney (lines). Change them together."""
import statistics as st, sys
from table20 import many, foods_of
P1 = [(2, 'Juice'), (5, 'Choux'), (8, 'Cake')]; P2 = [(3, 'Coconut'), (6, 'Cookies')]
EVEN = None; BIGGER = [0, 2, 4, 4]; BIG = [0, 1, 4, 4]
# day: (clock, gap, patience, min, max, sizes)
FEW4 = [0, 5, 4, 1]; SOME4 = [0, 4, 4, 2]     # chapter 1's days 4 and 5, 6 and 7, since 30 December 2026 (EVEN before; Docs/balance-20-days.md, round 7)
L1 = {1: (48, 4, 7, 1, 3, EVEN), 2: (48, 4, 7, 2, 3, EVEN), 3: (58, 4, 7, 2, 3, EVEN), 4: (58, 4, 7, 2, 4, FEW4), 5: (58, 4, 7, 2, 4, FEW4),
      6: (58, 4, 6, 2, 4, SOME4), 7: (58, 4, 6, 2, 4, SOME4), **{d: (58, 4, 6, 2, 4, EVEN) for d in range(8, 11)}, 11: (58, 4, 5, 2, 4, EVEN), 12: (58, 4, 5, 2, 4, EVEN),
      **{d: (58, 4, 5, 2, 4, BIGGER) for d in (13, 14, 15)}, **{d: (58, 4, 5, 2, 4, BIG) for d in range(16, 21)}}
# chapter 2: 5.5 s since 30 December 2026 (5 before), with the higher shop prices (Docs/balance-20-days.md, round 6)
TWO3 = [0, 1, 1, 0]                           # chapter 2's days 2 and 3, then FEW4 and SOME4 as in chapter 1, since 1 January 2027 (EVEN before; round 8)
L2 = {1: (58, 6, 5.5, 1, 2, EVEN), **{d: (75, 5, 5.5, 2, 4, TWO3 if d < 4 else FEW4 if d < 6 else SOME4 if d < 8 else EVEN) for d in range(2, 15)},
      **{d: (75, 5, 5.5, 2, 4, BIGGER) for d in (15, 16, 17, 18)}, 19: (75, 5, 5.5, 2, 4, BIG), 20: (75, 5, 5.5, 2, 4, BIG)}
LINE = {1: [34, 36, 42, 46, 48, 48, 48, 48, 48, 48, 50, 50] + [47] * 8, 2: [36, 45, 46, 46, 47, 50, 52, 54, 54, 54, 56, 56] + [56] * 8}
def stars(tips, line): return 3 if tips >= line else 2 if tips >= round(line * 0.70) else 1 if tips >= round(line * 0.55) else 0
def day(p, ch, d, n=300, pots=0, cups=1, yoga=False, waffle=6.0, batch=3, L=None, **k):
    D, g, pa, lo, hi, sz = (L or (L1 if ch == 1 else L2))[d]
    return many(n, p, ch, D, g, pa, lo, hi, foods_of(ch, d, P1 if ch == 1 else P2), pots=pots, cups=cups, yoga=yoga, sizes=sz,
                scoops=2 if (ch == 2 and d == 1) else 3, waffle=waffle, caps={'Cookies': batch}, seed=d, **k)
def split(r, line):
    c = [0, 0, 0, 0]
    for x in r: c[stars(x['tips'], line)] += 1
    return [round(100 * v / len(r)) for v in c]
if __name__ == '__main__':
    for ch in (1, 2):
        print('chapter', ch, ' (tips; share of days with 3 / 2 / 1 / 0 stars)')
        for d in range(1, 21):
            row = '  day %2d line %2d' % (d, LINE[ch][d - 1])
            for p in ('careful', 'typical', 'good', 'average'):
                r = day(p, ch, d, pots=1 if d > 5 else 0, cups=2 if (ch == 2 or d > 3) else 1); s = split(r, LINE[ch][d - 1])
                row += ' | %s %4.1f  %2d/%2d/%2d/%2d' % (p[:4], st.mean(x['tips'] for x in r), s[3], s[2], s[1], s[0])
            print(row)
