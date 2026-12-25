"""Chapter 3 day simulation, written from Chapter3Proto.cs as of 23 Dec 2026 (branch worktree-recipe-flow, 77d5924e).
Throwaway: economy check 2026-12-23. Plain python3, no packages. Used by econ.py.

Rules copied from the code:
 - day 150 s; first walk-in at 2 s, then 10 s after the last walk-in once the counter is free; the order shows 0.8 s after the walk-in
 - order: 1 cookie 60 %, 2 different designs 40 %; a design that is new today is asked in 40 % of the draws
 - the day starts with one batch on the trays (BeginDay -> Deliver); a batch = 4 cookies (6 with the sheet) shared over the open shapes; tray cap 6
 - oven bake 3 s (x0.75 with the Kitchen upgrade), one batch per oven, ovens = SessionManager.OvensOwned (1..3)
 - decorating: a tap on the tool, a tap on the cookie; the cream counts at the tap (the code never waits for the animation)
 - serve: a tap on the finished cookie; counter tip by speed (Pay.Tip, four flowers, 45 s + 25 s for a second cookie)
 - tables: sit if a table is free and clean; drink asked 2.9 s after sitting (0.4 fade + 2.5), eats until 10.4 s, leaves 3 s after both; wipe 1.6 s, $5 ($6 for a cocoa with the Extra mug)
 - milk 4 serves, cocoa bag 4 serves (kitchen refill); cocoa from day 4: a tap = 3 s to make (bag busy 1.1 s), a tap on the full mug = serve
"""
import math, random, statistics

DAY = 150.0
DESIGNS = [  # shape, steps, first day, name   (Chapter3Proto.cs:63-78)
    (0, '03j', 3, 'White tree'), (1, '50j', 1, 'Pink snowflake mitten'), (2, '02j', 2, 'Gingerbread, red dress'), (0, '36j', 1, 'Green tree'),
    (2, '03j', 4, 'Gingerbread, overalls'), (3, '16', 5, 'Cabin, round windows'), (1, '6450', 7, 'Striped mitten'),
    (2, '102', 9, 'Chocolate gingerbread'), (3, '106', 11, 'Snowy cabin')]
SHAPE_NAMES = ['tree', 'mitten', 'gingerbread', 'cabin']
DAY_GUESTS = [6, 6, 6, 7, 7, 7, 7, 7, 8, 8, 8, 8, 9, 9, 9]
DAY_SHAPES = [2, 3, 3, 3, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4]
COCOA_DAY = 4
DAY_PAY = [0, 100, 150, 200]
FLOOD, PIPE, JAR, FLY = 0.75, 0.6, 0.75, 0.2
HANDLE = 0.66   # the pull handle acts after 0.26 s (PullHandle.ActAfter) + the kitchen slide (estimate 0.4 s)

PROFILES = {
    # tau = seconds per tap, think = seconds to read a new counter order, wait = waits for each decorating animation,
    # err = share of cookies spoiled (trash + redo), low = bakes ahead when a tray holds this many or fewer (-1: only when out),
    # premake = keeps a cocoa ready
    'ahead':    dict(tau=0.5, think=0.8, wait=False, err=0.0, low=1, premake=True),
    'careful':  dict(tau=0.5, think=0.8, wait=True, err=0.0, low=1, premake=True),
    'average':  dict(tau=0.7, think=1.5, wait=True, err=0.05, low=0, premake=False),
    'slow':     dict(tau=1.0, think=2.5, wait=True, err=0.10, low=-1, premake=False),
    'veryslow': dict(tau=1.3, think=3.5, wait=True, err=0.10, low=-1, premake=False),
}


def tip_counter(took, cookies):
    full = 45.0 + 25.0 * (cookies - 1)
    left = min(4, max(1, math.ceil(max(0.0, full - took) / full * 4 - 0.02)))
    return round(1 + 4 * (left - 1) / 3)


def stars_for(served, g):
    if served >= g: return 3
    if served >= round(g * 0.8): return 2
    if served * 2 > g: return 1
    return 0


def step_wait(i, ch):
    return FLY + (JAR if ch == 'j' else FLOOD if i == 0 else PIPE)


def cookie_time(steps, p):
    t = p['tau']                      # the tray
    for i, ch in enumerate(steps):
        t += 2 * p['tau'] + (step_wait(i, ch) if p['wait'] else 0.0)
    return t + p['tau']               # the serve tap


def pair_time(a, b, p):
    """Two cookies on the big tray, worked side by side: a shared cream is picked up once; a waiting player's animations overlap."""
    shared = len(set(a) & set(b))
    taps = 2 + (len(a) + len(b)) + (len(a) + len(b) - shared) + 2
    t = taps * p['tau']
    if p['wait']:
        t += step_wait(1, 'j') + abs(len(a) - len(b)) * step_wait(1, '1')
    return t


class Sim:
    def __init__(self, day, prof, ovens=1, sheet=False, board=False, mug=False, tables=1, kitchen=False, first_play=False,
                 tables_first=True, serve_tables=True, pair=True, rnd=None):
        self.day, self.p, self.rnd = day, PROFILES[prof], rnd or random.Random()
        self.ovens_n, self.batch, self.slots, self.mugs_n, self.tables = ovens, 6 if sheet else 4, 2 if board else 1, 2 if mug else 1, tables
        self.bake = 3.0 * (0.75 if kitchen else 1.0)
        self.tables_first, self.serve_tables, self.pair = tables_first, serve_tables, pair
        self.shapes = DAY_SHAPES[day - 1]
        self.open = [i for i, d in enumerate(DESIGNS) if d[2] <= day]
        self.fresh = [i for i in self.open if DESIGNS[i][2] == day]
        self.cocoa_on = day >= COCOA_DAY
        self.tray = [0] * 4; self.bakes = 0
        self.oven = [None] * ovens
        self.milk = 4; self.cocoa = 4
        self.mug = ['E'] * self.mugs_n; self.mug_ready = [0.0] * self.mugs_n; self.pour_free = 0.0
        self.seat = [None] * tables; self.dirty = [False] * tables; self.clean_at = [None] * tables; self.had_cocoa = [False] * tables
        self.cust = None; self.last_spawn = None
        self.served = 0; self.tips = 0; self.table_tips = 0; self.trips = 0; self.sat = 0; self.drinks = 0; self.baked = 0
        self.deliver()
        if first_play and day == 1:      # the tutorial customer: served with the clock held, $5, then walk-ins from 10 s
            self.served = 1; self.tips = 5; self.next_spawn = 10.0; self.tray[0] -= 1
        else:
            self.next_spawn = 2.0

    # ---- world ----
    def deliver(self):
        n = self.shapes; each, rest = divmod(self.batch, n)
        for k in range(n):
            self.tray[k] = min(6, self.tray[k] + each + (1 if (k + n - self.bakes % n) % n < rest else 0))
        self.bakes += 1

    def pick(self):
        if self.fresh and len(self.open) > len(self.fresh) and self.rnd.random() < 0.4:
            return self.rnd.choice(self.fresh)
        return self.rnd.choice(self.open)

    def new_order(self):
        n = 1 if self.rnd.random() < 0.6 else 2
        order = [self.pick()]
        if n == 2:
            it = self.pick(); tries = 0
            while tries < 8 and it == order[0]:
                it = self.pick(); tries += 1
            order.append(it)
        return order

    def advance(self, t):
        for o in range(self.ovens_n):
            if self.oven[o] is not None and self.oven[o] <= t:
                self.oven[o] = None; self.deliver(); self.baked += 1
        for m in range(self.mugs_n):
            if self.mug[m] == 'S' and self.mug_ready[m] <= t: self.mug[m] = 'F'
        if self.cust is None and self.next_spawn is not None and self.next_spawn <= t and self.next_spawn < DAY:
            order = self.new_order()
            self.cust = dict(order=order, visible=self.next_spawn + 0.8, read=False, n=len(order))
            self.last_spawn = self.next_spawn; self.next_spawn = None
        for i in range(self.tables):
            s = self.seat[i]
            if s is not None and s['served'] is not None and t >= max(s['eat_end'], s['served']) + 3.0:
                self.seat[i] = None; self.dirty[i] = True; self.had_cocoa[i] = s['drink'] == 2
            if self.clean_at[i] is not None and self.clean_at[i] <= t:
                if self.clean_at[i] < DAY: self.table_tips += 6 if self.had_cocoa[i] and self.mugs_n > 1 else 5   # $ 1 more for a cocoa with the Extra mug (24 December 2026)
                self.clean_at[i] = None; self.dirty[i] = False

    def next_event(self, t):
        ev = []
        if self.cust is not None and self.cust['visible'] > t: ev.append(self.cust['visible'])
        if self.cust is None and self.next_spawn is not None and self.next_spawn < DAY: ev.append(max(self.next_spawn, t + 1e-4))
        ev += [x for x in self.oven if x is not None and x > t]
        ev += [self.mug_ready[m] for m in range(self.mugs_n) if self.mug[m] == 'S' and self.mug_ready[m] > t]
        if self.pour_free > t: ev.append(self.pour_free)
        for i in range(self.tables):
            s = self.seat[i]
            if s is not None:
                if s['served'] is None and s['ask'] > t: ev.append(s['ask'])
                if s['served'] is not None: ev.append(max(s['eat_end'], s['served']) + 3.0)
            if self.clean_at[i] is not None: ev.append(self.clean_at[i])
        ev = [e for e in ev if e > t]
        return min(ev) if ev else DAY

    # ---- the player ----
    def trip(self, t, refill_milk=False, refill_cocoa=False):
        tau = self.p['tau']; x = t + tau + HANDLE
        for o in range(self.ovens_n):
            if self.oven[o] is None or self.oven[o] <= x:
                if self.oven[o] is not None: self.oven[o] = None; self.deliver(); self.baked += 1
                x += tau; self.oven[o] = x + self.bake
        if refill_milk or self.milk <= 1: x += tau; self.milk = 4
        if self.cocoa_on and (refill_cocoa or self.cocoa <= 1): x += tau; self.cocoa = 4
        self.trips += 1
        return x + tau + HANDLE

    def start_cocoa(self, t):
        for m in range(self.mugs_n):
            if self.mug[m] == 'E':
                end = t + self.p['tau']; self.cocoa -= 1; self.mug[m] = 'S'; self.mug_ready[m] = end + 3.0; self.pour_free = end + 1.1
                return end
        return None

    def table_action(self, t):
        """Returns the time after the action, or None when no table needs the player now."""
        tau = self.p['tau']
        want_cocoa = sum(1 for s in self.seat if s is not None and s['served'] is None and t >= s['ask'] and s['drink'] == 2)
        for i in range(self.tables):
            s = self.seat[i]
            if s is None or s['served'] is not None or t < s['ask']: continue
            if s['drink'] == 1:
                if self.milk <= 0: return self.trip(t, refill_milk=True)
                end = t + 2 * tau; self.milk -= 1; s['served'] = end; self.drinks += 1; return end
            full = [m for m in range(self.mugs_n) if self.mug[m] == 'F']
            if full:
                end = t + tau; self.mug[full[0]] = 'E'; s['served'] = end; self.drinks += 1; return end
            stirring = sum(1 for x in self.mug if x == 'S')
            if stirring >= want_cocoa or 'E' not in self.mug or t < self.pour_free: continue      # one is on its way
            if self.cocoa <= 0:
                if stirring == 0: return self.trip(t, refill_cocoa=True)
                continue
            return self.start_cocoa(t)
        for i in range(self.tables):
            if self.dirty[i] and self.clean_at[i] is None:
                end = t + tau; self.clean_at[i] = end + 1.6; return end
        return None

    def finish_order(self, t):
        c = self.cust
        if t < DAY:
            self.served += 1; self.tips += tip_counter(t - c['visible'], c['n'])
        self.advance(t)
        free = [i for i in range(self.tables) if self.seat[i] is None and not self.dirty[i]]
        if free and t < DAY:
            drink = self.rnd.randint(1, 2) if self.cocoa_on else 1
            self.seat[free[0]] = dict(ask=t + 2.9, eat_end=t + 10.4, served=None, drink=drink); self.sat += 1
        self.cust = None; self.next_spawn = max(self.last_spawn + 10.0, t)

    def counter_action(self, t):
        c = self.cust
        if c is None or t < c['visible']: return None
        p = self.p
        if not c['read']:
            c['read'] = True; return t + p['think']
        order = c['order']
        if self.slots == 2 and self.pair and len(order) == 2:
            a, b = DESIGNS[order[0]], DESIGNS[order[1]]
            need = {}
            for d in (a, b): need[d[0]] = need.get(d[0], 0) + 1
            if all(self.tray[s] >= n for s, n in need.items()):
                for s, n in need.items(): self.tray[s] -= n
                end = t + pair_time(a[1], b[1], p)
                c['order'] = []; self.finish_order(end); return end
        for k, di in enumerate(order):
            d = DESIGNS[di]
            if self.tray[d[0]] > 0:
                self.tray[d[0]] -= 1; end = t + cookie_time(d[1], p)
                if self.rnd.random() < p['err']:               # spoiled: trash (two taps), another cookie, again
                    end += 0.5 * cookie_time(d[1], p) + 2 * p['tau']
                    if self.tray[d[0]] > 0: self.tray[d[0]] -= 1
                order.pop(k)
                if not order: self.finish_order(end)
                return end
        if any(x is not None and x > t for x in self.oven): return None      # a batch is coming
        return self.trip(t)

    def idle_action(self, t):
        p = self.p
        if p['premake'] and self.cocoa_on and 'E' in self.mug and self.cocoa > 0 and t >= self.pour_free:
            return self.start_cocoa(t)
        waiting = self.cust is not None and t >= self.cust['visible']
        if p['low'] >= 0 and not waiting and min(self.tray[:self.shapes]) <= p['low'] and not any(x is not None and x > t for x in self.oven):
            return self.trip(t)
        return None

    def run(self):
        t = 0.0
        while t < DAY:
            self.advance(t)
            acts = (self.table_action, self.counter_action) if self.tables_first else (self.counter_action, self.table_action)
            if not self.serve_tables: acts = (self.counter_action,)
            end = None
            for a in acts:
                end = a(t)
                if end is not None: break
            if end is None: end = self.idle_action(t)
            if end is None: end = self.next_event(t)
            t = max(end, t + 1e-4)
        self.advance(DAY - 1e-6)
        g = DAY_GUESTS[self.day - 1]; st = stars_for(self.served, g)
        return dict(served=self.served, stars=st, tips=self.tips, table=self.table_tips, money=self.tips + self.table_tips + DAY_PAY[st],
                    trips=self.trips, sat=self.sat, baked=self.baked)


_cache = {}


def stat(day, prof, n=1500, **kw):
    key = (day, prof, n, tuple(sorted(kw.items())))
    if key in _cache: return _cache[key]
    r = [Sim(day, prof, rnd=random.Random(1000 * day + i), **kw).run() for i in range(n)]
    s = sorted(x['served'] for x in r); mo = sorted(x['money'] for x in r)
    out = dict(mean=statistics.mean(s), p10=s[n // 10], p50=s[n // 2], p90=s[9 * n // 10], lo=s[0], hi=s[-1],
               s3=sum(x['stars'] == 3 for x in r) / n, s2=sum(x['stars'] >= 2 for x in r) / n, s1=sum(x['stars'] >= 1 for x in r) / n,
               stars=statistics.mean(x['stars'] for x in r), money=statistics.mean(mo), mlo=mo[n // 10], mhi=mo[9 * n // 10],
               tips=statistics.mean(x['tips'] for x in r), table=statistics.mean(x['table'] for x in r),
               trips=statistics.mean(x['trips'] for x in r), sat=statistics.mean(x['sat'] for x in r),
               ge={k: sum(v >= k for v in s) / n for k in range(4, 16)})
    _cache[key] = out
    return out


def design_shares(day):
    """Probability that one drawn cookie is each open design (RandomCookie)."""
    op = [d for d in DESIGNS if d[2] <= day]; fr = [d for d in op if d[2] == day]
    w = {}
    for d in op:
        if fr and len(op) > len(fr): w[d] = 0.6 / len(op) + (0.4 / len(fr) if d in fr else 0.0)
        else: w[d] = 1.0 / len(op)
    return w
