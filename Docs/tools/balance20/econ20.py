"""The whole game of 60 days, played by the model (27 December 2026): what a player of each pace earns, owns and can open, day by day.
  python3 econ20.py [prices.json]      prints, per pace and chapter: stars and money a day at the first try, the day the 25 stars
                                       for the next door are there, the day the door is paid, the day the shelf is empty, the wallet
Paces (seconds between taps / lost on a kitchen trip): quick 0.45 / 2.0, steady 0.60 / 2.8, real 0.80 / 3.5 (the store's players'
first tries: chapter 1 1.9 stars and $ 179 a day, chapter 2 1.4 and $ 140: this pace gives 1.9 and 1.5), slow 1.30 / 5.0.
A player buys the cheapest card they can pay, the day's pay is $ 100 / 150 / 200, a day without a star is played again.
door='first': from 25 stars on, the coins are kept for the door; door='last': the cards come first."""
import sys, os, json, random, statistics as st
from concurrent.futures import ProcessPoolExecutor
H = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, os.path.join(H, '..')); sys.path.insert(0, os.path.join(H, '..', 'chapters15'))
import table20 as T, days20 as D, c3sim, c3x, cabin_flakes as F
c3sim.DAY = c3x.DAY = 110.0
c3sim.DAY_GUESTS = [6, 6, 6, 7, 7, 7, 7, 7, 8, 8, 8, 8] + [9] * 8; c3sim.DAY_SHAPES = [2, 3, 3, 3] + [4] * 16
PACE = dict(quick=('careful', 'c3careful', 6), steady=('typical', 'c3typical', 12), real=('good', 'c3good', 16), slow=('average', 'c3average', 6))   # table pace, cabin pace, the robots' cabin offset at 150 s
LINE3, ONE3 = F.LINE3, F.ONE3           # raised on 28 December 2026, one star at 40 % in the cabin (55 % in chapters 1 and 2)
TWO3 = [.4] * 15 + [.5] * 3 + [.55] * 2
PAY = [0, 100, 150, 200]
# The shelves as the shop sells them (ShopManager.UsableChapters): a card is listed under the chapter that must be open to buy it.
# The kitchen's decorations, both ovens and both pots are sold from chapter 1 on; the third oven after the second.
PRICES = dict(
    cards={1: [('Yoga coach', 130), ('Rug', 140), ('Coffee plates', 160), ('Green plant', 200), ('Third oven', 240), ('Counter top', 280), ('Rail', 340), ('Second oven', 360),
               ('Flower pot', 420), ('Coffee machine', 450), ('Shelf', 460), ('Chef', 600)],
           2: [('Cup 4', 100), ('Cup 5', 160), ('Cup 6', 220), ('Faster waffles', 240), ('Bigger batch', 280)],
           3: [('Extra mug', 100), ('Winter dolls', 140), ('Big tray', 150), ('Baking sheet', 150), ('Snow globe', 160)]},
    door={2: (25, 500), 3: (25, 1000)}, stars=[('Night light', 5), ('Dining table', 20), ('Yoga lady', 25), ('Kitchen upgrade', 25)], lines={})
def tips(pace, ch, d, own, rnd, lines):
    tp, cp, off = PACE[pace]
    if ch == 3:
        k = dict(ovens=1 + ('Second oven' in own) + ('Third oven' in own), sheet='Baking sheet' in own, board='Big tray' in own, mug='Extra mug' in own and d > 4, tables=2 if 'Dining table' in own else 1)
        r = F.Flake(d, cp, two=TWO3[d - 1], rnd=rnd, **k).run(); return r['tips'] + r['table'] + off * 0.73
    Dn, g, pa, lo, hi, sz = (D.L1 if ch == 1 else D.L2)[d]
    pots = ('Green plant' in own) + ('Flower pot' in own)
    x = T.run_day(tp, ch, Dn, g, pa, lo, hi, T.foods_of(ch, d, D.P1 if ch == 1 else D.P2), pots=pots, cups=2 if 'Coffee machine' in own else 1, yoga='Yoga lady' in own,
                  sizes=sz, scoops=2 if (ch == 2 and d == 1) else 3, waffle=4.0 if 'Faster waffles' in own else 6.0, caps={'Cookies': 6 if 'Bigger batch' in own else 3},
                  cone=0.6 if ch == 2 else 0, rnd=rnd)['tips']
    return x * (1.04 if 'Chef' in own else 1)
def game(a):
    pace, seed, P, door = a; rnd = random.Random(seed); own = set(); wallet = 0; stars = 0; spent = 0; log = []; opened = {1}
    for ch in (1, 2, 3):
        line = P['lines'].get(str(ch)) or (D.LINE[ch] if ch < 3 else LINE3)
        if ch not in opened:                                   # the door was not open at the end of the chapter before: its days are played again for stars and coins
            n = 0
            while ch not in opened and n < 60:
                n += 1; wallet += 45; stars += 1 if rnd.random() < .5 else 0       # a replayed day: its tips, and now and then a star more
                s0, c0 = P['door'][ch]
                if stars - spent >= s0 and wallet >= c0: spent += s0; wallet -= c0; opened.add(ch)
            log.append((ch, 0, 0, 0, wallet, stars - spent, ['replays %d' % n], 0))
        for d in range(1, P.get('days', {}).get(ch, 20) + 1):
            tries = 0; first = None
            while True:
                x = tips(pace, ch, d, own, rnd, line); L = line[d - 1]
                s = 3 if x >= L else 2 if x >= round(L * .7) else 1 if x >= round(L * (ONE3 if ch == 3 else .55)) else 0; tries += 1
                if first is None: first = (x, s)
                wallet += x
                if s > 0 or tries >= 8: break
            wallet += PAY[s]; stars += s + (1 if (d, ch) in P.get('gifts', ((19, 1), (20, 1), (19, 2), (20, 2), (19, 3), (20, 3))) or [d, ch] in P.get('gifts', []) else 0); got = []
            nxt = ch + 1
            want_door = nxt <= 3 and nxt not in opened and stars - spent >= P['door'][nxt][0]
            if want_door and not any(b == 'READY %d' % nxt for x in log for b in x[6]): got.append('READY %d' % nxt)
            if want_door and wallet >= P['door'][nxt][1] and (door == 'first' or all(n in own for n, _ in P['cards'][ch])):
                spent += P['door'][nxt][0]; wallet -= P['door'][nxt][1]; opened.add(nxt); got.append('DOOR %d' % nxt)
            if not (want_door and door == 'first'):
                for c in sorted(opened):
                    if c > ch: continue
                    for n, pr in sorted(P['cards'][c], key=lambda z: z[1]):
                        if n in own or (n == 'Bigger batch' and not (ch > 2 or d >= 5)) or (n == 'Third oven' and 'Second oven' not in own): continue
                        if n in ('Coffee plates', 'Coffee machine') and ch != 1 or n in ('Yoga coach', 'Chef', 'Green plant', 'Flower pot') and ch == 3: continue   # no use in that chapter: locked
                        if wallet >= pr: wallet -= pr; own.add(n); got.append(n)
                        else: break
            for n, pr in P['stars']:
                if n in own or (n == 'Dining table' and ch < 3) or (nxt <= 3 and nxt not in opened): continue
                if stars - spent >= pr: spent += pr; own.add(n); got.append(n + ' *')
            log.append((ch, d, first[0], first[1], wallet, stars - spent, got, tries))
    return log
def run(P, door, n=40, paces=('quick', 'steady', 'real', 'slow')):
    out = {}
    with ProcessPoolExecutor(8) as ex:
        for p in paces: out[p] = list(ex.map(game, [(p, 1000 + i, P, door) for i in range(n)]))
    return out
def med(v): return st.median(v) if v else None
def summary(P, door='first', n=40):
    R = run(P, door, n); rows = []
    for p, gs in R.items():
        for ch in (1, 2, 3):
            days = [[x for x in g if x[0] == ch and x[1] > 0] for g in gs]
            s = (st.mean(x[3] for g in days for x in g if x[1] <= 12), st.mean([x[3] for g in days for x in g if x[1] > 12] or [0])); m = st.mean(x[2] + PAY[x[3]] for g in days for x in g); three = st.mean(x[3] == 3 for g in days for x in g); zero = st.mean(x[3] == 0 for g in days for x in g)
            def when(name, c=ch):
                v = []
                for g in gs:
                    hit = [x[1] for x in g if x[0] == c and any(name == b for b in x[6])]
                    v.append(hit[0] if hit else 99)
                return med(v)
            last = [z for c in P['cards'] if c <= ch for z in P['cards'][c]]; full = []
            for g in gs:
                have = set(); dd = 99
                for x in g:
                    have.update(x[6])
                    if all(nm in have for nm, _ in last): dd = (x[0] - 1) * 20 + x[1] if x[0] >= ch else 0; break
                full.append(dd)
            late = [x[1] for g in gs for x in g if x[0] == ch + 1 and x[1] == 0]
            rows.append((p, ch, s, three, zero, m, ('%s (stars there %s)' % (when('DOOR %d' % (ch + 1)), when('READY %d' % (ch + 1)))) if ch < 3 else None, med(full), med([g2[-1][4] for g2 in days]), med([g2[-1][5] for g2 in days]), len(late)))
    return rows, R
def profile(R):
    for p, gs in R.items():
        for ch in (1, 2, 3):
            row = '  %-6s %d stars ' % (p, ch) + ' '.join('%.1f' % st.mean(x[3] for g in gs for x in g if x[0] == ch and x[1] == d) for d in range(1, 21) if any(x[0] == ch and x[1] == d for x in gs[0]))
            print(row); print('          3-star%% ' + ' '.join('%3.0f' % (100 * st.mean(x[3] == 3 for g in gs for x in g if x[0] == ch and x[1] == d)) for d in range(1, 21) if any(x[0] == ch and x[1] == d for x in gs[0])))
            print('          no star%% ' + ' '.join('%3.0f' % (100 * st.mean(x[3] == 0 for g in gs for x in g if x[0] == ch and x[1] == d)) for d in range(1, 21) if any(x[0] == ch and x[1] == d for x in gs[0])))
if __name__ == '__main__':
    P = dict(PRICES)
    if len(sys.argv) > 1:
        J = json.load(open(sys.argv[1]))
        if 'cards' in J: P['cards'] = {int(k): [tuple(x) for x in v] for k, v in J['cards'].items()}
        if 'door' in J: P['door'] = {int(k): tuple(v) for k, v in J['door'].items()}
        if 'lines' in J: P['lines'] = J['lines']
        for k in ('gifts', 'stars'):
            if k in J: P[k] = J[k]
        if 'days' in J: P['days'] = {int(k): v for k, v in J['days'].items()}
    for door in ('first', 'last'):
        rows, R = summary(P, door)
        print('door', door, '| pace ch: stars a day on days 1-12 / 13-20, share of 3-star days, of no-star days, $ a day | next door opened on day | shelf empty on day | wallet and spare stars at the end | games that had to replay for the door')
        for r in rows: print('  %-6s %d: %.1f / %.1f  %2.0f%%  %2.0f%%  $%3.0f | door %s | shelf %s | $%5.0f  %3.0f stars | %d' % (r[0], r[1], r[2][0], r[2][1], 100 * r[3], 100 * r[4], r[5], r[6], r[7], r[8], r[9], r[10]))
        if door == 'first' and '-p' in sys.argv: profile(R)
