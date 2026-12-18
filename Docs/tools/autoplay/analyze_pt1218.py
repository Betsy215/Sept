"""Tables from driver_pt1202.py logs: python3 analyze_pt1202.py TAG [TAG...] -> markdown on stdout."""
import sys, re, collections
import os
OUT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", "..")) + "/Captures/pt1218/"   # 18 Dec 2026 copy: reads driver_pt1218.py logs; chapters of 10 days
def kv(s):
    d = {}
    for part in s.split("|")[1:]:
        k, _, v = part.partition(" ")
        d[k] = v
    return d
for TAG in sys.argv[1:]:
    rows = [l.rstrip("\n").split("\t") for l in open(OUT + f"pt_{TAG}_days.tsv")]
    last = {}
    for r in rows: last[int(r[1])] = r          # a day played again (resumed run): its last row counts
    rows = [last[k] for k in sorted(last)]
    orders = collections.defaultdict(list)
    for l in open(OUT + f"pt_{TAG}_orders.tsv"):
        t, day, st, n, pat, cust, foods = l.rstrip("\n").split("\t")
        orders[int(day)].append((float(st), int(n), float(pat), cust, foods))
    for k, v in orders.items():   # a day played twice (a resumed run): keep the last attempt (start times jump by > 150 s)
        v.sort(); cut = 0
        for i in range(1, len(v)):
            if v[i][0] - v[i - 1][0] > 150: cut = i
        orders[k] = [x[1:] for x in v[cut:]]
    print(f"\n### {TAG}\n")
    print("| Day | Customers | Items/order (min-max) | Patience s | Served | Lost (part) | % whole | Stars | Sale | Tips | 3★ bonus | Day $ | Wallet after day | Customers seen |")
    print("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|")
    last = {}
    for r in rows:
        day = int(r[1]); d = kv(r[4]); o = orders.get(day, [])
        ch = 1 if day < 10 else 2; dn = day + 1 if ch == 1 else day - 9
        sv, lo = int(d["served"]), int(d["lost"]); cu = sv + lo
        items = [x[0] for x in o]; pats = [x[1] for x in o]
        cust = collections.Counter(x[2] for x in o)
        sale, tips, bonus = float(d["sale"]), float(d["tips"]), d["bonus"]
        dayd = sale + tips + (float(bonus) if bonus not in ("-", "") else 0)
        print(f"| C{ch} D{dn} | {cu} | {sum(items)/len(items) if items else 0:.2f} ({min(items) if items else '-'}-{max(items) if items else '-'}) | {min(pats) if pats else 0:.1f}-{max(pats) if pats else 0:.1f} | {sv} | {lo} ({d['lostPart']}) | {100*sv/cu if cu else 0:.0f} % | {d['prevstars']} | {sale:.0f} | {tips:.0f} | {bonus} | {dayd:.0f} | {d['wallet']} | {', '.join(f'{k} {v}' for k, v in cust.most_common())} |")
    print("\nShop buys:")
    for l in open(OUT + f"pt_{TAG}_run.log"):
        if "RESUMED" in l: print("  (run resumed)")
        m = re.search(r"B\|bought (\S+) (\d+) ([\d.]+) -> ([\d.]+)", l)
        if m: print(f"- {m.group(1)} {m.group(2)}")
        m = re.search(r"SB\|.*bought (\S+) (\d+)", l)
        if m: print(f"- STAR {m.group(1)} {m.group(2)}")
        m = re.search(r"===== DAY index (\d+)", l)
        if m:
            i = int(m.group(1)); print(f"  -- then day {'C1 D' + str(i + 1) if i < 10 else 'C2 D' + str(i - 9)} --")
