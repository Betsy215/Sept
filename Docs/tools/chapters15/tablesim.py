"""Chapters 1 and 2: a day at the table, written from CustomerManager.cs / OrderSystem.cs / Money.cs / step_pt.cs (24 December 2026).

World: two places at the counter; a customer sets off every `gap` s while the clock runs, if a place is free and nobody is
walking in; WALK s later the order opens, 2 s of thinking, then the patience runs (patience x pots x 4/3 in chapter 2).
Every served item fills the patience up to the next whole flower. Tip by the flowers left at the last item: three
flowers 5/3/1, four 5/4/2/1. A customer whose patience runs out pays nothing. The place is free LEAVE s after.
Player: one action every `tau` s (what the robot does): serve any wanted food that is in stock, the oldest order first;
an empty basket costs a kitchen trip of `trip` s and fills it; coffee brews 4 s a cup; waffle bowls bake 6 s for two.
A real player taps an ice cream together (scoops + 2 taps); the robot does it in one action: `cone` = extra taps counted.
"""
import random, math, statistics as st
WALK, THINK, LEAVE = 3.0, 2.0, 2.9
CAP = dict(Bread=4, Apple=4, Juice=4, Choux=4, Cake=6, Coconut=4, Cookies=6)
PLAYERS = {
    # tau = seconds between actions, trip = seconds lost for a refill, pre = restarts the idle coffee machine, bake = bakes bowls ahead
    'careful': dict(tau=0.45, trip=2.0, pre=True, bake=False),
    'fast':    dict(tau=0.35, trip=1.6, pre=True, bake=True),
    'typical': dict(tau=0.60, trip=2.8, pre=True, bake=False),
    'good':    dict(tau=0.80, trip=3.5, pre=True, bake=False),
    'average': dict(tau=1.30, trip=5.0, pre=False, bake=False),
}

def tip(left, full, flowers):
    f = min(flowers, max(1, math.ceil(left / full * flowers - 0.02)))
    return round(1 + 4 * (f - 1) / (flowers - 1) + 1e-9)

class Order:
    __slots__ = ('slot', 'items', 'full', 'left', 'think', 'n', 'done')

def foods_of(ch, day, plan):
    base = ['Bread', 'Coffee', 'Apple'] if ch == 1 else ['IceCream', 'Juice', 'Choux', 'Cake']
    for d, f in plan:
        if d <= day and f not in base: base.append(f)
    return base

def run_day(p, ch, D, gap, patience, lo, hi, foods, pots=0, cups=1, rnd=random, cone=0, weights=None, scoops=3, soft=False, yoga=False, trace=None, caps=None, bowlbake=2, spare=0, wellcap=4):
    P = PLAYERS[p] if isinstance(p, str) else p
    tau, trip = P['tau'], P['trip']
    flowers = 3 if ch == 1 else 4
    full0 = patience * (1 + 0.15 * pots) * (flowers / 3)
    cap = dict(CAP); cap.update(caps or {}); stock = {f: cap[f] for f in foods if f in cap}
    cupmax = 2 if cups == 1 else 3; coffee = cupmax; beans = 6; brew = None          # brew = time the cup is ready
    glass = 4; bowls = spare; oven = None; wells = {}; nflav = 2 if scoops < 4 else 4
    letters = 'abcd'[:nflav]; wells = {c: wellcap for c in letters}
    slots = [None, None]; free_at = [0.0, 0.0]; walking = None; next_spawn = 0.0
    orders = []; t = 0.0; served = lost = tips = 0; busy = 0.0; dt = 0.05; came = 0; act = rnd.random() * tau; perfect = 0
    nextyoga = rnd.uniform(6, 14) if yoga else None
    while True:
        # the world
        if walking is not None and walking[1] <= t:
            s = walking[0]; o = Order(); o.slot = s; o.think = THINK; o.n = 0; o.done = False
            n = rnd.randint(lo, hi); fl = foods; full = full0
            if soft:
                full = (14 if came <= 3 else 11) * (1 + 0.15 * pots) * (flowers / 3)
                if came <= 3: n = 1
            its = rnd.choices(fl, weights, k=n) if weights else [rnd.choice(fl) for _ in range(n)]
            o.items = []
            for f in its:
                if f == 'IceCream':
                    k = rnd.randint(1, min(3, scoops)); v = [rnd.choice(letters) for _ in range(k)]
                    o.items.append((f, v, rnd.random() < 0.5))
                else: o.items.append((f, None, False))
            o.full = o.left = full; orders.append(o); slots[s] = o; walking = None
            if trace is not None: trace.append((t, n))
        if t < D and t >= next_spawn and walking is None:
            fr = [i for i in (0, 1) if slots[i] is None and free_at[i] <= t]
            if fr:
                came += 1; walking = (fr[0], t + WALK); slots[fr[0]] = 'walk'; next_spawn = t + gap
        if brew is not None and brew <= t: coffee += 1 if cups == 1 else min(2, cupmax - coffee); brew = None
        if oven is not None and oven <= t: bowls += bowlbake; oven = None
        if nextyoga is not None and t >= nextyoga:
            nextyoga += 4 if rnd.random() < 0.55 else 14
            for o in orders:
                if o.think <= 0: o.left = min(o.full, (math.floor(o.left / (o.full / flowers) + 1e-4) + 1) * o.full / flowers)
        for o in list(orders):
            if o.think > 0: o.think -= dt; continue
            o.left -= dt
            if o.left <= 0:
                orders.remove(o); lost += 1; slots[o.slot] = None; free_at[o.slot] = t + LEAVE
        # the player
        if t >= act and t >= busy:
            did = False; want = None; needwaffle = False
            for o in orders:
                if o.think > 0: continue
                for it in o.items:
                    f, v, waf = it
                    if f == 'Coffee':
                        if coffee <= 0: want = want or 'Coffee'; continue
                        coffee -= 1
                    elif f == 'IceCream':
                        if any(wells[c] < v.count(c) for c in v):
                            for c in wells: wells[c] = wellcap
                            busy = t + trip; did = True; break
                        if waf:
                            if bowls <= 0:
                                needwaffle = True; continue
                            bowls -= 1
                        for c in v: wells[c] -= 1
                        if cone: busy = t + cone * (len(v) + 1) * tau
                    else:
                        if stock[f] <= 0: want = want or f; continue
                        stock[f] -= 1
                    o.items.remove(it); did = True
                    per = o.full / flowers; o.left = min(o.full, (math.floor(o.left / per + 1e-4) + 1) * per)
                    if not o.items:
                        x = tip(o.left, o.full, flowers); tips += x; served += 1; perfect += x == 5
                        orders.remove(o); slots[o.slot] = None; free_at[o.slot] = t + LEAVE
                    break
                if did: break
            if oven is None and (needwaffle or (P['bake'] and 'IceCream' in foods and bowls == 0)): oven = t + 6.0
            if not did:
                if want and want != 'Coffee': stock[want] = cap[want]; busy = t + trip
                elif (want == 'Coffee' or (P['pre'] and 'Coffee' in foods)) and brew is None and coffee < cupmax:
                    if beans <= 0: beans = 6; busy = t + trip
                    else: beans -= 1 if cups == 1 else 2; brew = t + (4.0 if cups == 1 else 5.9)
            act = max(t, busy) + tau
        t += dt
        if t >= D and walking is None and not orders and all(s is None for s in slots): break
        if t > D + 60: break
    return dict(tips=tips, served=served, lost=lost, came=came, perfect=perfect)

def many(n, *a, seed=1, **k):
    r = [run_day(*a, rnd=random.Random(seed * 100003 + i), **k) for i in range(n)]
    return r
if __name__ == '__main__':
    P1 = [(2, 'Juice'), (5, 'Choux'), (8, 'Cake')]; P2 = [(3, 'Coconut'), (6, 'Cookies')]
    L1 = {1: (48, 4, 7, 1, 3), 2: (48, 4, 7, 2, 3), 3: (58, 4, 7, 2, 3), 4: (58, 4, 7, 2, 4), 5: (58, 4, 7, 2, 4), **{d: (58, 4, 6, 2, 4) for d in range(6, 11)}, 11: (58, 4, 5, 2, 4), 12: (58, 4, 5, 2, 4)}
    L2 = {1: (58, 6, 5, 1, 2), **{d: (75, 5, 5, 2, 4) for d in range(2, 13)}}
    real = {('careful', 1): [45,41,55,51,51,53,49,51,43,49,51,51], ('careful', 2): [37,41,48,43,47,50,55,57,59,53,57,58],
            ('average', 1): [26,26,28,(26+9+35)/3,31,26,(12+20+26)/3,30,30,35,35,29.5], ('average', 2): [40,(28+26+11)/3,35,36.5,35,32.5,44,35,40,45,38.5,40]}
    pots = {('careful', 1): lambda d: 0 if d < 4 else 1 if d < 12 else 2, ('careful', 2): lambda d: 2, ('average', 1): lambda d: 0 if d < 6 else 1, ('average', 2): lambda d: 1 if d < 7 else 2}
    cup = {('careful', 1): lambda d: 1 if d < 3 else 2, ('average', 1): lambda d: 1 if d < 4 else 2, ('careful', 2): lambda d: 2, ('average', 2): lambda d: 2}
    yo = {('careful', 1): lambda d: d > 5, ('careful', 2): lambda d: True, ('average', 1): lambda d: False, ('average', 2): lambda d: d > 1}
    for p in ('careful', 'good', 'average'):
        for ch, L, PL in ((1, L1, P1), (2, L2, P2)):
            q = (p if p != 'good' else 'careful', ch); out = []; sv = []; ls = []
            for d in range(1, 13):
                D, g, pa, lo, hi = L[d]
                r = many(300, p, ch, D, g, pa, lo, hi, foods_of(ch, d, PL), pots=pots[q](d), cups=cup[q](d), yoga=yo[q](d), scoops=2 if (ch == 2 and d == 1) else 3, seed=d)
                out.append(st.mean(x['tips'] for x in r)); sv.append(st.mean(x['served'] for x in r)); ls.append(st.mean(x['lost'] for x in r))
            print(p, ch, 'tips', ' '.join('%2.0f' % x for x in out), 'mean %.1f' % st.mean(out), 'served %.1f lost %.1f' % (st.mean(sv), st.mean(ls)), '| robot', ('%.1f' % st.mean(real[p, ch])) if (p, ch) in real else '-')
