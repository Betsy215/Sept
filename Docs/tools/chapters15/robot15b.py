"""robot.json from the second runs (25 December), played on the final star lines with every upgrade paid for."""
import re, json, statistics as st
from collections import Counter
L = json.load(open('lines15_final.json')); txt = open('cmp_run2.txt').read(); rows = []; days = []; tot = {}; again = {}; worst = {}
part = re.split(r'^slow: day.*$', txt, flags=re.M)
for NM, t in (('Typical', part[0]), ('Slow', part[1])):
    q = []
    for m in re.finditer(r'^  (\d)\.(\d\d)(r?) +(.*?) *\| \$ *(\d+) (.*?)stars (\d).*?\| \$ *(\d+) \(\d+\).*?\| (\[[^]]*\]) wallet (\d+)', t, re.M):
        q.append(dict(ch=int(m[1]), d=int(m[2]), nm=m[4], tips=int(m[5]), s=int(m[7]), model=int(m[8]), line=m[9], w=int(m[10])))
    for ch in (1, 2, 3):
        c = [x for x in q if x['ch'] == ch]; best = {}
        for x in c: best[x['d']] = max(best.get(x['d'], 0), x['s'])
        assert len(best) == 15, (NM, ch, len(best)); n = Counter(best.values()); no = sum(x['s'] == 0 for x in c); tr = Counter(x['d'] for x in c)
        rows.append([f'{NM}, chapter {ch}', len(c), '$ %d' % round(st.mean(x['tips'] for x in c)), '$ %d' % round(st.mean(x['model'] for x in c)), n[3], n[2], n[1], no, '$ %s' % format(c[-1]['w'], ',')])
        tot[NM] = tot.get(NM, 0) + sum(best.values()); again[NM] = again.get(NM, 0) + no; worst[NM] = max(worst.get(NM, 0), max(tr.values()))
    days += ['%-8s %d.%02d %-14s tips $%3d  line %s  stars %d' % (NM, x['ch'], x['d'], x['nm'], x['tips'], x['line'], x['s']) for x in q]
# chapter 3's one-star line lower from day 8: how many of the slow robot's no-star plays would have passed
z = [x for x in (lambda q: q)([]) ]
cut = {}
for k in (4, 6, 8):
    seen = set(); no = 0
    for m in re.finditer(r'^  3\.(\d\d)(r?) .*?\| \$ *(\d+) guests.*?\| \[\d+, \d+, (\d+)\]', part[1], re.M):
        d, tips, one = int(m[1]), int(m[3]), int(m[4]); a = seen_n = sum(1 for y in seen if y[0] == d); 
        if ('ok', d) in seen: continue
        ln = (one - (k if d >= 8 else 0)) * (1 - .2 * a) if a else one - (k if d >= 8 else 0)
        if tips >= ln: seen.add(('ok', d))
        else: no += 1; seen.add((d, a))
    cut[k] = no
print(tot, again, worst, cut); [print(r) for r in rows]
json.dump(dict(rows=rows, days=days, tot=tot, again=again, worst=worst, cut=cut), open('robot_raw2.json', 'w'))
