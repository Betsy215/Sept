import sys, re, json
sys.path.insert(0, '.')
from plan15 import D3
R = sys.argv[1]; assert '/scratchpad/r15/ftc15' in R
L = json.load(open('lines15_final.json'))['3']; f = lambda x: ('%g' % x) + 'f'
p = R + '/Assets/Scripts/LevelControl/DayPlan15.cs'; t = open(p).read(); i = t.index('int s1)[] C3 = {') + len('int s1)[] C3 = {'); j = t.index('};', i)
t = t[:i] + '\n' + ',\n'.join('            (%s, %s, %s, %s, %d, %d, %d)' % (f(a), f(b), f(g), f(c), *L[k]) for k, (a, b, g, c, n) in enumerate(D3)) + ' ' + t[j:]; open(p, 'w').write(t)
p = R + '/Assets/Scripts/Chapter3/Chapter3Proto.cs'; t = open(p).read(); t, n = re.subn(r'DayMoney = \{ [\d, ]+ \}', 'DayMoney = { %s }' % ', '.join(str(x[0]) for x in L), t); assert n == 1; open(p, 'w').write(t); print('chapter 3 lines set')
