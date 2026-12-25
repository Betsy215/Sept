import json, sys, statistics as st
from plan15 import *
def table(lines, n=120, again=AGAIN, shelf=SHELF, quiet=False):
    out = {}
    with ProcessPoolExecutor(6) as ex:
        for p in PL: out[p] = list(ex.map(game, [(p, 9000 + i, lines, shelf, again[p]) for i in range(n)]))
    if quiet: return out
    print('first try: chance of 3 stars / no star, %; typical tips')
    for ch in (1, 2, 3):
        print('chapter', ch, ' ' * 26, ' '.join('%-9s' % p for p in PL))
        for d in range(1, 16):
            i = (ch - 1) * 15 + d - 1; D = {1: D1, 2: D2, 3: D3}[ch][d-1]; nm = D[-1]
            print('  %2d $%3d/%2d/%2d %-15s' % (d, *lines[ch][d-1], nm), ' '.join('%3d/%-5d' % (100 * sum(g[i][3] == 3 for g in out[p]) / n, 100 * sum(g[i][3] == 0 for g in out[p]) / n) for p in PL), ' $%.0f' % st.mean(g[i][2] for g in out['typical']))
    print()
    for p in PL:
        G = out[p]; print('%-8s' % p, end='')
        for ch in (1, 2, 3):
            e = ch * 15 - 1; s = (ch - 1) * 15
            print(' | ch%d tries/day %.2f, worst %d, stars %.0f, earned %.0f, wallet %.0f, cards %.0f' % (ch, st.mean(sum(x[5] for x in g[s:e+1]) / 15 for g in G), max(max(x[5] for x in g[s:e+1]) for g in G), st.mean(sum(x[4] for x in g[s:e+1]) for g in G), st.mean(g[e][7] - (g[s-1][7] if s else 0) for g in G), st.mean(g[e][6] for g in G), st.mean(g[e][11] for g in G)), end='')
        print()
    n1 = sum(c == 1 for _, _, c in shelf); n2 = sum(c == 2 for _, _, c in shelf); print('shelves', [(sum(c == k for _, _, c in shelf), sum(x for _, x, c in shelf if c == k)) for k in (1, 2, 3)])
    print('bought on day (median):')
    for nme in [x[0] for x in shelf] + [x[0] + ' *' for x in STARS]:
        r = []
        for p in PL:
            days = sorted(next(((x[0], x[1]) for x in g if nme in x[10]), (9, 9)) for g in out[p]); m = days[len(days) // 2]; r.append('%d.%02d' % m if m[0] < 9 else ' -  ')
        print('  %-16s' % nme, '  '.join(r))
    return out
if __name__ == '__main__': table(json.load(open(sys.argv[1] if len(sys.argv) > 1 else 'lines15.json'), object_hook=lambda o: {int(k): v for k, v in o.items()}))
