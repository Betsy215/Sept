"""Chapter 3 day model (23 December 2026): how many counter customers a player serves in the 150 s day.

What it is: a small Monte Carlo model of a chapter 3 day, the source of Chapter3Proto.DayGuests
(6,6,6,7,7,7,7,7,8,8,8,8,9,9,9: the customers to serve at the counter for three stars, by day).
It plays the day 3000 times for a slow, an average and a quick player (SK below: seconds per tap
and per look at the order), with one eating table or two.

Run it:  python3 Docs/tools/c3_day_model.py     (plain python3, no packages, about 15 s)
Columns: day, tables, skill, mean customers served, 20th / 50th / 80th percentile, drinks served.

Result: a slow player serves about 5 customers, an average one about 7, a quick one about 9, on
every day. One table against two differs by about half a customer (0.2 to 0.6), and ignoring the
tables gains 0.2 at most, so the stars count the counter only (table drinks and wiping pay the table tip).

Where the model differs from the game (checked 23 December 2026): it bakes 8 s (the old test
screen's BakeSeconds; the game's kitchen oven bakes cookies in 3 s) and makes a cocoa in 0.8 s (the
cocoa station takes about 3 s). With the game's two values the counts rise by about 0.3, two tables
cost up to 0.7 and ignoring the tables gains about 0.6: the same picture.
When a rule in Chapter3Proto changes, change it here, run it, then update DayGuests' comment and
the report's Mechanisms page.
"""
# Chapter 3 day model: how many counter customers a player serves in a 150 s day.
# Rules copied from Chapter3Proto.cs (23 Dec 2026): SpawnGap 10 s from the last walk-in (first at 2 s), 1 cookie 60 % / 2 cookies 40 %,
# trays empty at the start, batch 4, bake 8 s, a served customer sits if a table is free and clean, asks a drink 2.5 s later,
# eats 10 s, stays 3 s, table dirty until tapped (1.6 s); stars count counter customers only.
import random, statistics, sys
DAY = 150.0
ANIM = {'flood': 0.75, 'pipe': 0.6, 'jar': 0.75}


def steps_time(steps, tau):
    t = 0.0
    for i, ch in enumerate(steps):
        a = ANIM['jar'] if ch == 'j' else ANIM['flood'] if i == 0 else ANIM['pipe']
        t += 2 * tau + 0.2 + a
    return t


DESIGNS = [  # shape, steps, first day (new schedule)
    (0, '32j', 1), (1, '6450', 1), (2, '02j', 2), (0, '03j', 3), (2, '03j', 4), (3, '16', 5), (1, '50j', 7), (2, '102', 9), (3, '106', 11)]
COCOA_DAY = 4


def run(day, tables, tau, think, serve_tables=True, ovens=1, seed=None):
    rnd = random.Random(seed)
    open_d = [d for d in DESIGNS if d[2] <= day]
    fresh = [d for d in open_d if d[2] == day]
    shapes = sorted(set(d[0] for d in open_d))
    stock = {s: 0 for s in shapes}
    baking = []  # (ready time, shape)
    t = 0.0
    served = 0
    drinks = 0
    seat = [None] * tables
    next_spawn = 2.0
    cust = None
    last_spawn = -8.0
    kitchen_trip = 3 * tau + 1.5

    def pick():
        if fresh and len(open_d) > len(fresh) and rnd.random() < 0.4:
            return rnd.choice(fresh)
        return rnd.choice(open_d)

    while t < DAY:
        for b in list(baking):
            if b[0] <= t:
                stock[b[1]] += 4
                baking.remove(b)
        for i, s in enumerate(seat):
            if s and not s['dirty'] and s['served'] is not None and t >= max(s['eat_end'], s['served']) + 3.0:
                s['dirty'] = True
            if s and s.get('clean_at') is not None and t >= s['clean_at']:
                seat[i] = None
        if cust is None and t >= next_spawn:
            n = 1 if rnd.random() < 0.6 else 2
            order = [pick()]
            tries = 0
            while len(order) < n:
                c = pick()
                tries += 1
                if c != order[0] or tries > 8:
                    order.append(c)
            cust = {'order': order, 'at': t + 0.8}
            last_spawn = t
        did = False
        if serve_tables:
            for i, s in enumerate(seat):
                if s and s['served'] is None and t >= s['ask']:
                    cocoa = day >= COCOA_DAY and rnd.random() < 0.5
                    t += (3 * tau + 0.8) if cocoa else (2 * tau)
                    s['served'] = t
                    drinks += 1
                    did = True
                    if drinks % 4 == 0:
                        t += kitchen_trip   # refill the carton or the jar
                    break
            if not did:
                for i, s in enumerate(seat):
                    if s and s['dirty'] and s.get('clean_at') is None:
                        t += tau
                        s['clean_at'] = t + 1.6
                        did = True
                        break
        if did:
            continue

        def bake(shape):
            busy = sorted(b[0] for b in baking)
            start = t if len(busy) < ovens else busy[len(busy) - ovens]
            baking.append((max(start, t + kitchen_trip) + 8.0, shape))
            return t + kitchen_trip

        low = [s for s in shapes if stock[s] + 4 * sum(1 for b in baking if b[1] == s) <= 1]
        if cust and t >= cust['at']:
            c = cust['order'][0]
            if stock[c[0]] <= 0:
                if not any(b[1] == c[0] for b in baking):
                    t = bake(c[0])
                else:
                    t = max(t + 0.2, min(b[0] for b in baking if b[1] == c[0]))
                continue
            stock[c[0]] -= 1
            t += tau + think + steps_time(c[1], tau) + tau
            cust['order'].pop(0)
            if not cust['order']:
                if t <= DAY:
                    served += 1
                next_spawn = max(last_spawn + 10.0, t)
                free = [i for i, s in enumerate(seat) if s is None]
                if free:
                    seat[free[0]] = {'ask': t + 2.9, 'eat_end': t + 10.4, 'served': None, 'dirty': False}
                cust = None
            continue
        if low:
            t = bake(low[0])
            continue
        ev = [next_spawn if cust is None else cust['at']] + [b[0] for b in baking]
        for s in seat:
            if s:
                if s['served'] is None:
                    ev.append(s['ask'])
                elif not s['dirty']:
                    ev.append(max(s['eat_end'], s['served']) + 3.0)
                elif s.get('clean_at') is not None:
                    ev.append(s['clean_at'])
        ev = [e for e in ev if e > t]
        t = min(ev) if ev else DAY
    return served, drinks


SK = {'slow': (1.0, 2.5), 'average': (0.7, 1.5), 'quick': (0.5, 0.8)}


def stat(day, tables, skill, n=3000, **kw):
    tau, th = SK[skill]
    r = [run(day, tables, tau, th, seed=i, **kw) for i in range(n)]
    s = sorted(x[0] for x in r)
    return statistics.mean(s), s[n // 5], s[n // 2], s[4 * n // 5], statistics.mean(x[1] for x in r)


if __name__ == '__main__':
    print('day tables skill   mean  p20 p50 p80  drinks')
    for day in (1, 2, 4, 5, 7, 9, 11, 13, 15):
        for tables in (1, 2):
            for skill in ('slow', 'average', 'quick'):
                ov = 1 if day < 5 else 2
                m = stat(day, tables, skill, ovens=ov)
                print('%3d %5d  %-8s %5.2f  %3d %3d %3d  %5.2f' % ((day, tables, skill) + m))
    print('ignoring the tables (average player, 1 table):')
    for day in (1, 7, 13):
        print(day, '%.2f' % stat(day, 1, 'average', serve_tables=False)[0])
