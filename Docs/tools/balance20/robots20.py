"""The robots' days of the 20-day chapters against the model (27 December 2026).
  python3 robots20.py TAG=RUNLOG [TAG=RUNLOG ...] [prices.json]     e.g. real=../../../Captures/b20/pt_real_run.log
Per day: the robot's tips, the line, the stars, the wallet after the shop, what was bought, the door; beside it the model's mean
tips of that pace on that day (econ20, door first). A day played again shows its first full try and the tries."""
import re, sys, json, statistics as st
import econ20 as E
def days_of(path):
    t = open(path, errors='replace').read(); out = {}
    for m in re.finditer(r'===== DAY index (\d+) \((\w+)\)(?: attempt \d+)?.*?\n(.*?)(?====== DAY index|\Z)', t, re.S):
        idx = int(m.group(1)); b = m.group(3)
        ds = re.search(r'D\|lvl[^\n]*', b) or re.search(r'C3S\|[^\n]*', b) or re.search(r'\|tips [^\n]*', b)
        if not ds: continue
        g = lambda k, s=ds.group(0): (re.search(r'\|' + k + r' (-?\d+)', s) or [0, None])[1]
        tips = g('tips'); 
        if tips is None: continue
        e = re.search(r'daystars (\d+) totalstars (\d+)', b); line = re.search(r'target (\d+)', b)
        door = re.search(r'D\|(opened \d|saving coins)[^\n]*', b); buys = re.findall(r'B\|bought (\w+) (\d+)', b) + [(n, p + '*') for n, p in re.findall(r'\|bought (Star\w+) (\d+)', b)]
        wal = re.findall(r'wallet (\d+)', b); row = dict(idx=idx, tips=int(tips), served=g('served'), lost=g('lost'), stars=int(e.group(1)) if e else None, total=int(e.group(2)) if e else None,
                   line=int(line.group(1)) if line else None, buys=buys, door=door.group(0)[2:40] if door else '', raw=ds.group(0)[:200])
        if int(g('served') or 0) == 0 and int(tips) == 0: continue          # a day that did not start (the robot's own trouble)
        out.setdefault(idx, []).append(row)
    return out
if __name__ == '__main__':
    runs = dict(a.split('=', 1) for a in sys.argv[1:] if '=' in a); P = dict(E.PRICES)
    pj = [a for a in sys.argv[1:] if a.endswith('.json')]
    if pj:
        J = json.load(open(pj[0])); P['cards'] = {int(k): [tuple(x) for x in v] for k, v in J['cards'].items()}; P['door'] = {int(k): tuple(v) for k, v in J['door'].items()}
    R = E.run(P, 'first', 40, tuple(k for k in runs if k in E.PACE))
    for tag, path in runs.items():
        D = days_of(path); print(tag, len(D), 'days'); tot = {1: [], 2: [], 3: []}
        for idx in sorted(D):
            ch, d = idx // 20 + 1, idx % 20 + 1; r = D[idx][0]
            mod = st.mean(x[2] for g in R[tag] for x in g if x[0] == ch and x[1] == d) if tag in R else float('nan')
            tot[ch].append((r['tips'], mod, r['stars'] if len(D[idx]) == 1 else D[idx][0]['stars']))
            print('  %d.%02d tips %3d  model %5.1f  line %s  stars %s%s | served %s lost %s | %s %s' % (ch, d, r['tips'], mod, r['line'], r['stars'], ' (%d tries)' % len(D[idx]) if len(D[idx]) > 1 else '', r['served'], r['lost'], ' '.join('%s %s' % b for b in r['buys']), ('| ' + r['door']) if r['door'] else ''))
        for ch, v in tot.items():
            if v: print('  chapter %d: robot tips %.1f a day, model %.1f; days 1-12 %.1f vs %.1f; days 13-20 %s' % (ch, st.mean(x[0] for x in v), st.mean(x[1] for x in v), st.mean(x[0] for x in v[:12]), st.mean(x[1] for x in v[:12]), ('%.1f vs %.1f' % (st.mean(x[0] for x in v[12:]), st.mean(x[1] for x in v[12:]))) if len(v) > 12 else '-'))
