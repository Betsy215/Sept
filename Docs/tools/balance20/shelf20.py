"""How long the shop lasts (30 December 2026; owner: "I was able to get one shop item every level ... we ran out of shop item very soon").
  python3 shelf20.py prices_a.json [prices_b.json ...] [-n 40]
The whole game of econ20.py with four kinds of shoppers, who save for the next card on their list:
  helpers  the cards that help first, as the store's players did (Player data: coffee plates, coffee machine, green plant, ovens); looks last
  looks    the decorations first: the worst case for the days
  cheap    the cheapest card first (econ20's shopper)
  door     like helpers, but from 25 stars on every coin is kept for the next chapter's door
helpers, looks and cheap pay for the door only when they can pay it and still have a day's money (150) left.
Prints per pace and shopper: cards bought in chapter 1 / 2 / 3, the longest wait between two cards (days), days waited for the door's coins
once its stars are there, the day (1 to 60) the shelf is empty, stars a day by chapter, days without a star, coins at the end of each chapter."""
import sys, os, json, random, statistics as st
from concurrent.futures import ProcessPoolExecutor
import econ20 as E, days20 as D
HELP = ['Coffee plates', 'Coffee machine', 'Green plant', 'Second oven', 'Yoga coach', 'Flower pot', 'Chef', 'Third oven', 'Cup 4', 'Faster waffles', 'Cup 5', 'Bigger batch', 'Cup 6', 'Big tray', 'Extra mug', 'Baking sheet']
LOOK = ['Rug', 'Counter top', 'Rail', 'Shelf', 'Winter dolls', 'Snow globe']
if os.environ.get('PA2'): D.L2 = {k: v[:2] + (float(os.environ['PA2']),) + tuple(v[3:]) for k, v in (D.L2.items() if isinstance(D.L2, dict) else enumerate(D.L2)) if v} 
if os.environ.get('PA1'):
    _p = [float(x) for x in os.environ['PA1'].split('/')]; D.L1 = {k: v[:2] + ((_p[-1] if k > 10 else _p[0] if len(_p) > 1 and k > 5 else v[2]),) + tuple(v[3:]) for k, v in D.L1.items()}
def game(a):
    pace, seed, P, shop = a; rnd = random.Random(seed); own = set(); wallet = 0.0; stars = spent = 0; opened = {1}; out = []; ready = {}; paid = {}
    for ch in (1, 2, 3):
        line = D.LINE[ch] if ch < 3 else E.LINE3
        while ch not in opened:                                 # the door is still shut after day 20: days played again, their tips and now and then a star
            wallet += 45; stars += rnd.random() < .5; s0, c0 = P['door'][ch]; ready.setdefault(ch, 20 * (ch - 1))
            paid[ch] = paid.get(ch, 20 * (ch - 1)) + 1
            if stars - spent >= s0 and wallet >= c0: spent += s0; wallet -= c0; opened.add(ch)
        for d in range(1, 21):
            first = None; tries = 0; day = 20 * (ch - 1) + d; got = []
            while True:
                x = E.tips(pace, ch, d, own, rnd, line); L = line[d - 1]; tries += 1
                s = 3 if x >= L else 2 if x >= round(L * .7) else 1 if x >= round(L * (E.ONE3 if ch == 3 else .55)) else 0
                if first is None: first = s
                wallet += x
                if s or tries >= 8: break
            wallet += E.PAY[s]; stars += s + (d > 18); nxt = ch + 1
            wait = nxt <= 3 and nxt not in opened and stars - spent >= P['door'][nxt][0]
            if wait:
                ready.setdefault(nxt, day)
                if wallet >= P['door'][nxt][1] + (0 if shop == 'door' else 150): spent += P['door'][nxt][0]; wallet -= P['door'][nxt][1]; opened.add(nxt); paid[nxt] = day; wait = False
            if not (wait and shop == 'door'):
                price = {n: p for c in opened if c <= ch for n, p in P['cards'][c]}
                order = sorted(price, key=lambda n: price[n]) if shop == 'cheap' else (LOOK + HELP if shop == 'looks' else HELP + LOOK)
                for n in order:
                    if n not in price or n in own or (n == 'Bigger batch' and not (ch > 2 or d >= 5)) or (n == 'Third oven' and 'Second oven' not in own) or (n == 'Extra mug' and d < 5): continue
                    if ch > 1 and n in ('Coffee plates', 'Coffee machine') and shop != 'looks' and len(own) < len(price) - 2: continue      # no use in this chapter: last
                    if wallet >= price[n]: wallet -= price[n]; own.add(n); got.append(n)
                    else: break
            for n, pr in P['stars']:
                if n in own or (n == 'Dining table' and ch < 3) or (nxt <= 3 and nxt not in opened): continue
                if stars - spent >= pr: spent += pr; own.add(n)
            out.append((ch, d, first, len(got), wallet, len([n for c in P['cards'] for n, _ in P['cards'][c] if n not in own])))
    return out, ready, paid
def show(name, P, n):
    tot = [sum(p for _, p in P['cards'][c]) for c in (1, 2, 3)]
    print('\n%s: cards $ %s = %d, doors %s' % (name, tot, sum(tot), [P['door'][c][1] for c in (2, 3)]))
    print('  pace   shopper | cards ch1/2/3 | longest wait | door waits (days for coins) | door paid on day | shelf empty | stars a day ch1/2/3 | no star % | coins after ch1/2/3')
    with ProcessPoolExecutor(8) as ex:
        for pace in ('quick', 'steady', 'real', 'slow'):
            for shop in ('helpers', 'looks', 'cheap', 'door'):
                G = list(ex.map(game, [(pace, 1000 + i, P, shop) for i in range(n)], chunksize=4)); m = lambda f: st.mean(f(g) for g in G)
                def gap(o):
                    z = k = 0
                    for r in o:
                        if r[3] or r[5] == 0: z = max(z, k); k = 0
                        else: k += 1
                    return max(z, k)
                empty = [next((20 * (r[0] - 1) + r[1] for r in g[0] if r[5] == 0), 99) for g in G]
                print('  %-6s %-7s | %4.1f %4.1f %4.1f | %4.0f | %4.1f %4.1f | %3.0f %3.0f | %3.0f | %.2f %.2f %.2f | %2.0f %2.0f %2.0f | %5.0f %5.0f %5.0f' % ((pace, shop) + tuple(m(lambda g: sum(r[3] for r in g[0] if r[0] == c)) for c in (1, 2, 3)) + (st.median(gap(g[0]) for g in G),)
                    + tuple(m(lambda g: g[2].get(c, 60) - g[1].get(c, 60)) for c in (2, 3)) + tuple(st.median(g[2].get(c, 99) for g in G) for c in (2, 3)) + (st.median(empty),)
                    + tuple(m(lambda g: st.mean(r[2] for r in g[0] if r[0] == c)) for c in (1, 2, 3)) + tuple(100 * m(lambda g: st.mean(r[2] == 0 for r in g[0] if r[0] == c)) for c in (1, 2, 3))
                    + tuple(m(lambda g: [r[4] for r in g[0] if r[0] == c][-1]) for c in (1, 2, 3))))
def load(f):
    P = dict(E.PRICES); J = json.load(open(f))
    if 'cards' in J: P['cards'] = {int(k): [tuple(x) for x in v] for k, v in J['cards'].items()}
    if 'door' in J: P['door'] = {int(k): tuple(v) for k, v in J['door'].items()}
    return P
if __name__ == '__main__':
    a = sys.argv[1:]; n = 40
    if '-pa1' in a:                                             # chapter 1's patience on days 11 to 20 (or, as 6.5/5.5, on days 6 to 10 / 11 to 20)
        i = a.index('-pa1'); os.environ['PA1'] = a[i + 1]; del a[i:i + 2]
    if '-pa2' in a:                                             # chapter 2's patience, seconds a flower, instead of the game's (days20.L2)
        i = a.index('-pa2'); v = float(a[i + 1]); os.environ['PA2'] = str(v); del a[i:i + 2]
    if '-n' in a: i = a.index('-n'); n = int(a[i + 1]); del a[i:i + 2]
    for f in a: show(os.path.basename(f), load(f), n)
