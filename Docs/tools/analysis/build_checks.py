#!/usr/bin/env python3
"""Turns checks.sql into one JavaScript line for the SQL Data Explorer helper (explorer_helper.js).
Usage: python3 build_checks.py 2026-12-01 [C1 C4 ...] > run.js ; paste run.js into the page, then read __f('C1') ...
The period queries: python3 build_checks.py period.sql 2026-12-01 [P1 P3 ...] > run_period.js"""
import json, re, sys
EX = "('ec14c6','85d598','4cc8b6','a443a7','a481a5','780d66','9610b1','01811e','bd097a','aec58c','1ba4a8','22aefd','fe6f72','e8ab9e','2d36a3','fa1887','992c11','3f7b38')"
here = __file__.rsplit('/', 1)[0]
args = sys.argv[1:]
name = args.pop(0) if args[0].endswith('.sql') else 'checks.sql'
src = open(here + '/' + name).read()
parts = re.split(r'\n-- \[([A-Z]\d+)\]', src)
frm = args[0]
want = args[1:] or [parts[i] for i in range(1, len(parts), 2)]
q = {}
for i in range(1, len(parts), 2):
    lines = parts[i + 1].split('\n')[1:]                       # the first line is the check's title
    sql = '\n'.join(l for l in lines if not l.strip().startswith('--')).strip().rstrip(';')
    q[parts[i]] = sql.replace('EXCLUDED', EX).replace(':FROM', frm)
print("const Q=" + json.dumps({k: q[k] for k in want}) + "; for(const k in Q) window.__go(k,Q[k]); Object.keys(Q).join(',')+' started'")
