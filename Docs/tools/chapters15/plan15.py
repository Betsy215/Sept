"""The 15-day chapters: every day's plan, the shop shelves, and a whole-game simulation (five players).
python3 plan15.py lines   -> solves the star lines from the typical player's kit and the wanted curve
python3 plan15.py game    -> plays the whole game N times a player: stars, tries, money, what is bought when"""
import sys, json, random, statistics as st
from concurrent.futures import ProcessPoolExecutor
import tablesim as T, c3x
PL = ('fast', 'careful', 'typical', 'good', 'average'); C3 = dict(fast='c3fast', careful='c3careful', typical='c3typical', good='c3good', average='c3average')
# length, gap, patience, min, max items, food weights ('IceCream':3 = asked three times as often), name
D1 = [(48,4,7,1,3,None,''),(48,4,7,2,3,None,''),(58,4,7,2,3,None,''),(58,4,7,2,3,None,''),(58,3,7,1,2,None,'Breakfast rush'),(58,4,7,2,4,None,''),(58,4,7,2,3,{'Coffee':2},'Coffee morning'),
      (58,4,6,2,4,None,''),(65,4,7,3,4,None,'Big orders'),(65,4,6,2,4,None,''),(65,4,6,3,4,None,''),(65,4,6,3,4,None,'Star day'),
      (70,3,5,1,2,None,'Rush hour'),(75,4,7,4,4,None,'Family day'),(90,4,5,3,4,None,'The big day')]
D2 = [(58,6,5,1,2,None,''),(65,5,5,2,3,None,''),(70,5,5,2,3,None,''),(65,4,5,1,2,None,'Beach rush'),(75,5,5,2,3,{'IceCream':3},'Ice cream day'),(75,5,5,2,4,None,''),(75,5,5,2,4,None,''),
      (75,5,5,2,3,None,''),(75,5,5,2,4,None,'Star day'),(75,5,5,3,4,None,'Picnic day'),(75,5,5,2,4,{'IceCream':2},''),(80,5,5,3,4,None,''),
      (75,4,4.5,1,2,None,'Heat wave'),(85,5,5,4,4,None,'Beach party'),(100,5,4.5,3,4,None,'Sunset')]
N1 = [(2,'Juice'),(6,'Choux'),(10,'Cake')]; N2 = [(3,'Coconut'),(6,'Cookies')]; WELLS4 = 8
# chapter 3: two-cookie share, three-cookie share, seconds between walk-ins, cocoa share, name
D3 = [(.2,0,10,.5,''),(.3,0,10,.5,''),(.4,0,10,.5,''),(.4,0,10,.6,''),(.4,0,10,.5,''),(.2,0,8,.5,'Quick bites'),(.4,0,10,.5,''),(.5,0,10,.5,''),(.5,0,10,1.0,'Cocoa night'),(.6,0,10,.5,''),(.5,.1,10,.5,''),(.5,.2,10,.5,''),
      (.1,0,7,.5,'Full house'),(.4,.4,10,.5,'Gift boxes'),(.5,.3,9,.7,'Christmas Eve')]
# wanted chance of three stars for the typical player, by day
W1 = [.95,.92,.88,.84,.80,.72,.64,.56,.50,.44,.38,.34,.28,.22,.18]
W2 = [.95,.90,.86,.82,.76,.70,.64,.58,.50,.44,.38,.34,.28,.22,.18]
W3 = [.95,.90,.86,.80,.74,.68,.62,.55,.48,.42,.36,.32,.28,.22,.18]
ONE = {1: [.50,.50,.50,.52,.52,.54,.54,.56,.60,.62,.62,.62,.66,.62,.66], 2: [.45,.45,.48,.50,.50,.52,.54,.56,.58,.58,.60,.62,.66,.58,.62],
       3: [.45,.45,.45,.45,.48,.50,.50,.52,.50,.54,.54,.54,.58,.54,.56]}; HELP = 0.20    # two stars, one star, as shares of the line
def star(x, L, failed=0): return 3 if x >= L[0] else 2 if x >= L[1] else 1 if x >= round(L[2] * max(.4, 1 - HELP * failed)) else 0

# the shop: name, price, chapter it opens with, effect
SHELF = [('Yoga',130,1),('Rug',140,1),('Extra cup',160,1),('Small plant',200,1),('Bread basket',220,1),('Apple basket',250,1),('Second oven',300,1),('Kitchen top',330,1),('Coffee machine',360,1),('Juice jug',400,1),('Chef',450,1),
         ('Coconut tray',300,2),('Kitchen rail',360,2),('Choux tray',380,2),('Deep wells',400,2),('Third oven',450,2),('Kitchen shelf',500,2),('Waffle plate',600,2),('Flower pot',650,2),
         ('Decorating tray',180,3),('Extra mug',150,3),('Baking sheet',250,3)] + [('Deco %d' % (i+1), p, 3) for i, p in enumerate((200,250,300,350,400,450,500,550,600))]
STARS = [('Chapter 2',20),('Chapter 3',20),('Yoga lady',20),('Dining table',15),('Kitchen upgrade',20),('Night light',5)]
def kit(own, ch):
    k = dict(cups=2 if 'Coffee machine' in own else 1, pots=('Small plant' in own) + ('Flower pot' in own), yoga='Yoga lady' in own)
    c = {}
    if 'Bread basket' in own: c['Bread'] = 6
    if 'Apple basket' in own: c['Apple'] = 6
    if 'Juice jug' in own: c['Juice'] = 8
    if 'Choux tray' in own: c['Choux'] = 6
    if 'Coconut tray' in own: c['Coconut'] = 6
    k['caps'] = c
    if ch == 2: k.update(bowlbake=4 if 'Waffle plate' in own else 2, wellcap=6 if 'Deep wells' in own else 4)
    return k
# What the robots of 24 December measured against the model ($ a day): normal days, days of 3 to 4 things, rush days of 1 to 2; chapter 3 all days
OFF = {'fast': {1: (0, 0, -6), 2: (0, 0, -8), 3: 6}, 'careful': {1: (0, 0, -6), 2: (0, 0, -8), 3: 6}, 'typical': {1: (-2, 0, -6), 2: (0, -2, -8), 3: 12},
       'good': {1: (0, 5, -5), 2: (4, 8, -6), 3: 16}, 'average': {1: (2, 2, 0), 2: (5, 5, 0), 3: 6}}
def day_tips(p, ch, d, own, rnd):
    x = _day_tips(p, ch, d, own, rnd); o = OFF[p][ch]
    if ch == 3: return x + o
    lo, hi = (D1 if ch == 1 else D2)[d-1][3:5]; return x + (0 if d == 1 else o[1] if lo >= 3 else o[2] if hi == 2 else o[0])
def _day_tips(p, ch, d, own, rnd):
    if ch == 3:
        two, three, gap, coc, _ = D3[d-1]
        k = dict(ovens=1 + ('Second oven' in own) + ('Third oven' in own), sheet='Baking sheet' in own, board='Decorating tray' in own, mug='Extra mug' in own and d > 4, tables=2 if 'Dining table' in own else 1)
        r = c3x.Plan(d, C3[p], two=two, three=three, gap=gap, cocoa=coc, rnd=rnd, **k).run(); return r['tips'] + r['table']
    D, g, pa, lo, hi, w, _ = (D1 if ch == 1 else D2)[d-1]
    F = T.foods_of(ch, d, N1 if ch == 1 else N2)
    return T.run_day(p, ch, D, g, pa, lo, hi, F, weights=[(w or {}).get(f, 1) for f in F] if w else None, rnd=rnd,
                     scoops=(2 if d == 1 else 3 if d < WELLS4 else 4) if ch == 2 else 3, cone=0.6 if ch == 2 else 0, soft=ch == 1 and d == 1, **kit(own, ch))['tips']
PAY = [0, 100, 150, 200]
def game(a):
    """One player's whole game. A day without a star is played again; the typical player and better also play a day again now and then for more stars (one in three two-star days)."""
    p, seed, lines, shelf, again = a; rnd = random.Random(seed); own = set(); wallet = 0; stars = 0; best = {}; log = []; opened = {1}; spent = 0; money = 0
    for ch in (1, 2, 3):
        opened.add(ch)
        for d in range(1, 16):
            tries = 0; b = 0
            while True:
                x = day_tips(p, ch, d, own, rnd); s = star(x, lines[ch][d-1], tries if b == 0 else 0); tries += 1
                if tries == 1: first = (x, s)
                g = x + max(0, PAY[s] - PAY[b]); wallet += g; money += g; stars += max(0, s - b); b = max(b, s)
                bought = []
                for n, pr, c in sorted((z for z in shelf if z[0] not in own and z[2] in opened), key=lambda z: z[1]):
                    if ch == 3 and c < 3 and n not in ('Second oven', 'Third oven', 'Kitchen rail', 'Kitchen shelf', 'Kitchen top', 'Rug'): continue
                    if ch != 3 and c == 3: continue
                    if wallet >= pr: wallet -= pr; own.add(n); bought.append(n)
                    else: break
                for n, pr in STARS:
                    if n in own or (n == 'Dining table' and ch < 3) : continue
                    if (n == 'Chapter 2' and ch == 1 and d < 12) or (n == 'Chapter 3' and (ch == 1 or ch == 2 and d < 9)): continue
                    if n == 'Chapter 2' and ch >= 2 or n == 'Chapter 3' and ch >= 3: continue
                    if stars - spent >= pr:
                        spent += pr; own.add(n); bought.append(n + ' *')
                        if n[:7] == 'Chapter': opened.add(int(n[-1]))
                    break
                if b == 0 and tries < 12: continue
                if b < 3 and again and rnd.random() < again and tries < 6: continue
                break
            best[ch, d] = b
            log.append((ch, d, first[0], first[1], b, tries, wallet, money, stars, stars - spent, bought, len([1 for n, _, _ in shelf if n in own])))
    return log
AGAIN = dict(fast=.6, careful=.4, typical=.3, good=.15, average=0)
def solve(lines_kit, n=400):
    """The star line of every day: the tips the typical player reaches with the wanted chance, with the kit they have that day."""
    out = {}
    with ProcessPoolExecutor(6) as ex:
        jobs = [(ch, d, lines_kit[ch, d], n) for ch in (1, 2, 3) for d in range(1, 16)]
        for (ch, d, _, _), v in zip(jobs, ex.map(_solve, jobs)): out.setdefault(ch, []).append(v)
    return out
def _solve(a):
    ch, d, own, n = a; w = {1: W1, 2: W2, 3: W3}[ch][d-1]
    x = sorted((day_tips('typical', ch, d, own, random.Random(99 * d + i)) for i in range(n)), reverse=True)
    three = int(round(x[min(n - 1, int(w * n))])); one = int(round(three * ONE[ch][d-1]))
    return three, int(round((three + one) / 2 + .01)), one
def kits_of(lines, p='typical', n=60):
    """what the player owns at the start of each day in most games"""
    with ProcessPoolExecutor(6) as ex: gs = list(ex.map(game, [(p, 500 + i, lines, SHELF, AGAIN[p]) for i in range(n)]))
    k = {}; have = [set() for _ in gs]
    for i in range(45):
        ch, d = gs[0][i][0], gs[0][i][1]
        c = {}
        for h in have:
            for x in h: c[x] = c.get(x, 0) + 1
        k[ch, d] = {x for x, m in c.items() if m >= n / 2}
        for h, g in zip(have, gs): h.update(x.replace(' *', '') for x in g[i][10])
    return k
if __name__ == '__main__':
    lines = {1: [(45,34,24)]*15, 2: [(48,36,25)]*15, 3: [(80,60,38)]*15}
    kits = {(ch, d): set() for ch in (1, 2, 3) for d in range(1, 16)}
    for it in range(3):
        lines = solve(kits); kits = kits_of(lines)
    json.dump(lines, open('lines15.json', 'w')); print(lines)
