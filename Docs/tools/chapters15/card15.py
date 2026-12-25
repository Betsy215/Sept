"""puts the small charts and the robot line in the report's card: python3 card15.py index.html"""
import sys, json, os, re
import page15
p = sys.argv[1]; s = open(p).read()
c = '<!--CH15CHART-->' + page15.CSS.replace('tr.bn td{background:var(--sunbg)}', '') + '<div class="key15"><span><i style="background:#257de0"></i>Quick</span><span><i style="background:#f47230"></i>Typical</span><span><i style="background:#00b894"></i>Steady</span></div><div class="ch15row">' + ''.join(page15.chart(x) for x in (1, 2, 3)) + '</div><!--/CH15CHART-->'
s = re.sub(r'<!--CH15CHART-->(.*?<!--/CH15CHART-->)?', lambda m: c, s, count=1, flags=re.S)
if page15.RB: s = re.sub(r'<!--CH15ROBOT-->(.*?<!--/CH15ROBOT-->)?', lambda m: '<!--CH15ROBOT--><p>' + page15.RB['card'] + '</p><!--/CH15ROBOT-->', s, count=1, flags=re.S)
open(p, 'w').write(s); print('card', len(s))
