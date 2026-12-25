import json, statistics as st
from plan15 import *
L = {int(k): v for k, v in json.load(open('lines15_final.json')).items()}
TODAY = [('Yoga',130,1),('Rug',140,1),('Extra cup',160,1),('Small plant',180,1),('Kitchen top',230,1),('Second oven',240,1),('Coffee machine',260,1),('Kitchen rail',260,1),('Chef',290,1),('Kitchen shelf',300,1),('Flower pot',360,1),('Extra mug',100,3),('Decorating tray',150,3),('Baking sheet',150,3),('Third oven',240,3)]
def run(shelf, p, n=80):
    with ProcessPoolExecutor(4) as ex: G = list(ex.map(game, [(p, 100 + i, L, shelf, AGAIN[p]) for i in range(n)]))
    out = []
    for ch in (1, 2, 3):
        e = ch * 15 - 1; out.append((round(st.mean(g[e][6] for g in G)), round(st.mean(g[e][11] for g in G), 1)))
    last = sorted(max((i for i in range(45) if any('*' not in b for b in g[i][10])), default=0) for g in G)[n // 2]
    return out, '%d.%02d' % (last // 15 + 1, last % 15 + 1)
if __name__ == '__main__':
    for nm, sh in (('today s shop', TODAY), ('plan', SHELF), ('plan without cabin decorations', [x for x in SHELF if 'Deco ' not in x[0]]), ('plan without new upgrades', [x for x in SHELF if x[0] not in ('Bread basket','Apple basket','Juice jug','Coconut tray','Choux tray','Deep wells','Waffle plate')])):
        for p in ('careful', 'typical', 'good', 'average'): print(nm, p, 'wallet and cards at the end of ch 1, 2, 3:', *run(sh, p))
