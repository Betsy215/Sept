"""Chapter 3 with the snowflakes (28 December 2026): the cabin's day plan (chapters15/c3x.Plan) plus the counter customers' patience.
Four flakes hold the time after which the tip is at its lowest: 45 s, and 25 s more for a second cookie (Chapter3Proto.WaitTime). A served
cookie of two fills the flake that is melting. All four gone: the customer walks off and pays nothing.
  python3 cabin_flakes.py      tips a day by pace, before and with the flakes; stars on the lines, with one star at 55, 45 and 40 % of them"""
import os, sys, random, math, statistics as st
H = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H, os.path.join(H, '..'), os.path.join(H, '..', 'chapters15')]
import c3x
LINE3 = [45, 50, 55, 60, 66, 68, 66, 72, 74, 74, 76, 76, 78, 78, 80, 80, 80, 80, 80, 80]      # Chapter3Proto.DayMoney
ONE3 = .40                                                                                   # StarRule.CabinOneStarPercent
class Flake(c3x.Plan):
    lost = 0
    def full(self, n): return 45.0 + 25.0 * (n - 1)
    def counter_action(self, t):
        c = self.cust
        if c is not None and t >= c['visible']:
            c.setdefault('back', 0.0); before = len(c['order'])
            if t - c['visible'] - c['back'] >= self.full(c['n']):
                self.lost += 1; self.cust = None; self.next_spawn = max(self.last_spawn + self.gap, t); return t + 0.01
            end = super().counter_action(t)
            if end is not None and self.cust is c and len(c['order']) < before:                  # one of two served: the melting flake is full again
                per = self.full(c['n']) / 4; left = max(0, self.full(c['n']) - (end - c['visible'] - c['back']))
                c['back'] += min(self.full(c['n']), (math.floor(left / per) + 1) * per) - left
            return end
        return super().counter_action(t)
    def finish_order(self, t):
        c = self.cust; c['visible'] += c.get('back', 0.0); super().finish_order(t)
def stars(x, line, one=ONE3): return 3 if x >= line else 2 if x >= round(line * .7) else 1 if x >= round(line * one) else 0
def kit(d): return dict(ovens=3, tables=1 if d < 5 else 2, sheet=d >= 3, board=d >= 2, mug=d >= 5)
def job(a):
    import econ20 as E
    p, d, old = a; _, cp, off = E.PACE[p]; o = []; lost = 0
    for i in range(400):
        s = (c3x.Plan if old else Flake)(d, cp, two=E.TWO3[d - 1], rnd=random.Random(i * 31 + d * 7), **kit(d)); r = s.run()
        o.append(r['tips'] + r['table'] + off * .73); lost += getattr(s, 'lost', 0)
    return (p, d, old), o, lost / 400
if __name__ == '__main__':
    import econ20 as E
    from concurrent.futures import ProcessPoolExecutor
    with ProcessPoolExecutor(6) as ex: Z = list(ex.map(job, [(p, d, o) for p in E.PACE for d in range(1, 21) for o in (True, False)]))
    R = {k: o for k, o, _ in Z}; Q = {k: l for k, _, l in Z}
    for p in E.PACE:
        for old in (True, False): print('%-6s %s' % (p, 'before' if old else 'flakes'), ' '.join('%3.0f' % st.mean(R[p, d, old]) for d in range(1, 21)), 'lost a day %.2f' % st.mean(Q[p, d, old] for d in range(1, 21)))
    for one in (.55, .45, .40):
        print('== one star at', one, '| share of days with 3 2 1 0 stars, days 1-4 | 5-10 | 11-15 | 16-20')
        for p in E.PACE:
            rows = []; tot = []
            for a, b in ((1, 4), (5, 10), (11, 15), (16, 20)):
                s = [stars(t, LINE3[d - 1], one) for d in range(a, b + 1) for t in R[p, d, False]]; tot += s
                rows.append(' '.join('%3.0f' % (100 * s.count(k) / len(s)) for k in (3, 2, 1, 0)))
            print('   %-6s' % p, ' | '.join(rows), '  mean %.2f' % st.mean(tot))
