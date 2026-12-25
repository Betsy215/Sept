"""Chapter 3's day with a plan per day: share of orders of two and of three cookies, seconds between walk-ins, share of cocoa.
Built on c3sim.py (the day as it is in the game)."""
import os, sys, random, statistics as st
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))   # Docs/tools/c3sim.py
import c3sim
from c3sim import Sim, DESIGNS, PROFILES, DAY, cookie_time, pair_time, tip_counter
PROFILES.update({
    'c3fast':    dict(tau=0.45, think=0.7, wait=False, err=0.0, low=1, premake=True),
    'c3careful': dict(tau=0.50, think=0.8, wait=False, err=0.02, low=1, premake=True),
    'c3typical': dict(tau=0.60, think=1.0, wait=True, err=0.03, low=1, premake=True),
    'c3good':    dict(tau=0.80, think=1.5, wait=True, err=0.05, low=0, premake=False),
    'c3average': dict(tau=1.20, think=2.5, wait=True, err=0.10, low=-1, premake=False)})
class Plan(Sim):
    def __init__(self, day, prof, two=0.4, three=0.0, gap=10.0, cocoa=0.5, **k):
        self.two, self.three, self.gap, self.cshare = two, three, gap, cocoa
        super().__init__(day, prof, **k)
    def new_order(self):
        r = self.rnd.random(); n = 3 if r < self.three else 2 if r < self.three + self.two else 1
        order = []
        for _ in range(n):
            it = self.pick(); tries = 0
            while tries < 8 and it in order: it = self.pick(); tries += 1
            order.append(it)
        return order
    def finish_order(self, t):
        c = self.cust
        if t < DAY: self.served += 1; self.tips += tip_counter(t - c['visible'], c['n'])
        self.advance(t)
        free = [i for i in range(self.tables) if self.seat[i] is None and not self.dirty[i]]
        if free and t < DAY:
            drink = 2 if self.cocoa_on and self.rnd.random() < self.cshare else 1
            self.seat[free[0]] = dict(ask=t + 2.9, eat_end=t + 10.4, served=None, drink=drink); self.sat += 1
        self.cust = None; self.next_spawn = max(self.last_spawn + self.gap, t)
    def counter_action(self, t):
        c = self.cust
        if c is not None and t >= c['visible'] and c['read'] and self.slots == 2 and len(c['order']) == 3:
            a, b = DESIGNS[c['order'][0]], DESIGNS[c['order'][1]]; need = {}
            for d in (a, b): need[d[0]] = need.get(d[0], 0) + 1
            if all(self.tray[s] >= n for s, n in need.items()):
                for s, n in need.items(): self.tray[s] -= n
                c['order'] = c['order'][2:]; return t + pair_time(a[1], b[1], self.p)
        return super().counter_action(t)
KIT = {  # what the player has by then
    'none': dict(ovens=2, tables=1), 'table': dict(ovens=2, tables=2),
    'some': dict(ovens=2, tables=2, board=True), 'all': dict(ovens=3, sheet=True, board=True, mug=True, tables=2)}
def tips(day, prof, n=300, kit='none', **plan):
    k = dict(KIT[kit])
    if day < 5: k.pop('mug', None)
    return [(lambda r: r['tips'] + r['table'])(Plan(day, prof, rnd=random.Random(7000 * day + i), **plan, **k).run()) for i in range(n)]
if __name__ == '__main__':
    print('today, tips a day; robot careful 105 (one table) 115-135 (all), robot average 36-56, US player 100-140, owner 75 on day 1')
    for prof in ('c3fast', 'c3careful', 'c3typical', 'c3good', 'c3average'):
        print('%-10s' % prof, ' | '.join('%s ' % kit + ' '.join('%3.0f' % st.mean(tips(d, prof, 150, kit)) for d in (1, 4, 7, 10, 13)) for kit in ('none', 'table', 'all')))
    print('levers, day 12, kit some')
    for name, pl in (('today', {}), ('two 60 %', dict(two=.6)), ('two 80 %', dict(two=.8)), ('two 50 three 20', dict(two=.5, three=.2)), ('two 40 three 40', dict(two=.4, three=.4)), ('gap 8', dict(gap=8)), ('gap 7', dict(gap=7)), ('gap 8, two 60', dict(gap=8, two=.6)), ('all cocoa', dict(cocoa=1.0)), ('all single', dict(two=0)), ('single gap 7', dict(two=0, gap=7))):
        print('%-18s' % name, ' | '.join('%s %4.0f' % (p[2:], st.mean(tips(12, p, 200, 'some', **pl))) for p in ('c3fast', 'c3careful', 'c3typical', 'c3good', 'c3average')))
