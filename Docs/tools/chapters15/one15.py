"""the one-star line: raised on the later days until the steady player ends a day without a star now and then (the owner: "occasionally ... but not too difficult")"""
import json
from plan15 import *
NO = {1: [0,0,0,0,.01,.02,.02,.03,.04,.05,.06,.08,.10,.12,.14], 2: [0,0,0,0,.01,.01,.02,.02,.03,.04,.05,.06,.08,.10,.12], 3: [0,0,0,0,.01,.02,.02,.03,.04,.05,.06,.08,.10,.12,.14]}
CAP = {1: (.60, .68, .74), 2: (.60, .68, .74), 3: (.50, .56, .60)}   # so that a slow player is not sent back every day
BASE = {1: [20,16,20,23,30,24,25,26,27,35,32,33,52,37,44], 2: [15,14,20,26,18,24,26,31,30,27,31,33,48,35,42], 3: [30,35,39,42,48,50,50,54,54,56,55,55,66,51,56]}   # the shares before
def one(a):
    ch, d, own, n = a; return sorted(day_tips('good', ch, d, own, random.Random(31 * d + i)) for i in range(n))[int(NO[ch][d-1] * n)]
if __name__ == '__main__':
    L = {int(k): [list(x) for x in v] for k, v in json.load(open('lines15_final.json')).items()}; k = kits_of(L, 'good')
    jobs = [(ch, d, k[ch, d], 600) for ch in (1, 2, 3) for d in range(1, 16)]
    with ProcessPoolExecutor(6) as ex: q = list(ex.map(one, jobs))
    for (ch, d, _, _), y in zip(jobs, q):
        t, w, o = L[ch][d-1]
        if d >= 5: L[ch][d-1][2] = max(BASE[ch][d-1], min(int(y), w - max(3, round(.05 * t)), int(CAP[ch][(d >= 9) + (d >= 13)] * t)))
    json.dump(L, open('lines15_final.json', 'w'))
    for ch in (1, 2, 3): print(ch, L[ch], ['%.2f' % (x[2] / x[0]) for x in L[ch]])
