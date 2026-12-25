"""chapter 3's lines solved again with the robots' measured corrections (chapters 1 and 2 keep the lines the robots tested, the rush days corrected)"""
import json
from plan15 import *
if __name__ == '__main__':
    L = {int(k): [tuple(x) for x in v] for k, v in json.load(open('lines15_final.json')).items()}; keep = json.loads(json.dumps(L))
    for it in range(2):
        k = kits_of(L); s = solve(k); L[3] = s[3]
    print('solved', [x[0] for x in L[3]]); print('typical means now and lines for ch1-2 the solver would take', [x[0] for x in s[1]], [x[0] for x in s[2]])
    json.dump(L, open('lines_solved3.json', 'w'))
