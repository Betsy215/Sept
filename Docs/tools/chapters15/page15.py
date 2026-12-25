"""Writes section 8 of mechanisms.html (the plan for chapters of 15 days) from final.json and robot.json."""
import json, sys, os
from plan15 import D1, D2, D3, SHELF, STARS
F = json.load(open('final.json')); L = F['lines']; P = F['players']; RB = json.load(open('robot.json')) if os.path.exists('robot.json') else None
NAMES = (('careful', 'Quick', 's1'), ('typical', 'Typical', 's2'), ('good', 'Steady', 's3'))
NEW = {1: {1: 'Apple, bread, coffee', 2: 'Juice', 3: 'Candies (gift)', 4: 'Grandma', 6: 'Choux', 8: 'Businessman', 10: 'Cake', 12: 'Gift star; chapter 2 for stars'},
       2: {1: 'Ice cream, 2 flavours', 3: 'Coconut', 6: 'Cookies', 8: 'Big ice cream station', 9: 'Gift star; chapter 3 for stars'},
       3: {1: 'Green tree, snowflake mitten', 2: 'Red dress gingerbread', 3: 'White tree', 4: 'Green overalls; cocoa', 5: 'Round-window cabin', 7: 'Striped mitten', 9: 'Chocolate gingerbread', 11: 'Snowy cabin'}}
WHAT = {'Breakfast rush': 'small orders, guests 1 s faster', 'Coffee morning': 'coffee twice as often', 'Big orders': 'first day of 3 to 4', 'Star day': '', 'Rush hour': 'small orders, very quick', 'Family day': 'every order has 4', 'The big day': 'the longest day',
        'Beach rush': 'small orders, quick', 'Ice cream day': 'ice cream three times as often', 'Picnic day': 'first day of 3 to 4', 'Heat wave': 'small orders, short patience', 'Beach party': 'every order has 4', 'Sunset': 'the longest day',
        'Quick bites': 'mostly one cookie, guests faster', 'Cocoa night': 'only cocoa at the tables', 'Full house': 'one cookie, a guest every 7 s', 'Gift boxes': '4 in 10 orders have 3 cookies', 'Christmas Eve': '3 in 10 orders have 3 cookies'}
def chart(ch):
    w, h, l, t, b = 420, 230, 40, 14, 30; pw, ph = w - l - 62, h - t - b; X = lambda d: l + pw * d / 14; Y = lambda v: t + ph * (1 - v / 100)
    s = '<svg viewBox="0 0 %d %d" role="img" aria-label="Chapter %d: chance of three stars by day for three kinds of player">' % (w, h, ch)
    for v in (0, 50, 100): s += '<line x1="%d" x2="%d" y1="%.1f" y2="%.1f" class="gr"/><text x="%d" y="%.1f" class="ax" text-anchor="end">%d %%</text>' % (l, l + pw, Y(v), Y(v), l - 6, Y(v) + 4, v)
    s += '<rect x="%.1f" y="%d" width="%.1f" height="%d" class="bon"/><text x="%.1f" y="%d" class="ax" text-anchor="middle">bonus</text>' % (X(11.5), t, X(14) - X(11.5) + 8, ph, X(13), t + 11)
    for d in (1, 5, 10, 15): s += '<text x="%.1f" y="%d" class="ax" text-anchor="middle">%d</text>' % (X(d - 1), h - 10, d)
    ends = []
    for p, nm, c in NAMES:
        v = P[p]['three'][(ch - 1) * 15:ch * 15]; s += '<polyline class="%s ln" points="%s"/>' % (c, ' '.join('%.1f,%.1f' % (X(i), Y(x)) for i, x in enumerate(v)))
        for i, x in enumerate(v): s += '<circle class="%s dt" cx="%.1f" cy="%.1f" r="4"><title>%s player, day %d: %d %%</title></circle>' % (c, X(i), Y(x), nm, i + 1, x)
        ends.append([Y(v[-1]), nm])
    ends.sort()
    for i in range(1, 3): ends[i][0] = max(ends[i][0], ends[i-1][0] + 14)
    over = max(0, ends[-1][0] - Y(0)); 
    for y, nm in ends: s += '<text x="%.1f" y="%.1f" class="nm">%s</text>' % (X(14) + 12, y + 4 - over, nm)
    return '<figure class="ch15"><figcaption><b>Chapter %d</b></figcaption>%s</svg></figure>' % (ch, s)
def items(ch, i):
    if ch < 3: D = (D1, D2)[ch-1][i]; return str(D[3]) if D[3] == D[4] else '%d to %d' % (D[3], D[4])
    a, b = D3[i][0], D3[i][1]; return ('%d %% two' % round(a * 100)) + (', %d %% three' % round(b * 100) if b else '')
def table(ch):
    s = '<div class="tw"><table class="mini"><tr><th>Day</th><th>New, or special</th><th>%s</th><th class="n">Length</th><th class="n">3 stars</th><th class="n">2</th><th class="n">1</th><th class="n">3 stars, typical player</th></tr>' % ('Things in an order' if ch < 3 else 'Cookies in an order')
    for i in range(15):
        nm = ((D1, D2)[ch-1] if ch < 3 else D3)[i][-1]; w = WHAT.get(nm, ''); ln = (D1, D2)[ch-1][i][0] if ch < 3 else 150
        s += '<tr%s><td>%d%s</td><td>%s</td><td>%s</td><td class="n">%d s</td><td class="n">$ %d</td><td class="n">$ %d</td><td class="n">$ %d</td><td class="n">%d %%</td></tr>' % (' class="bn"' if i > 11 else '', i + 1, '&nbsp;bonus' if i > 11 else '', '. '.join(x for x in (NEW[ch].get(i + 1, ''), ('<b>%s</b>' % nm + (': ' + w if w else '')) if nm else '') if x), items(ch, i), ln, *L[str(ch)][i], P['typical']['three'][(ch-1)*15+i])
    return s + '</table></div>'
OLD = {'Yoga': 130, 'Rug': 140, 'Extra cup': 160, 'Small plant': 180, 'Second oven': 240, 'Kitchen top': 230, 'Coffee machine': 260, 'Chef': 290, 'Kitchen rail': 260, 'Third oven': 240, 'Kitchen shelf': 300, 'Flower pot': 360, 'Decorating tray': 150, 'Extra mug': 100, 'Baking sheet': 150}
SAY = {'Bread basket': 'Bigger bread basket (6, not 4)', 'Apple basket': 'Bigger apple basket (6, not 4)', 'Juice jug': 'Bigger juice jug (8 glasses, not 4)', 'Coconut tray': 'Bigger coconut tray (6, not 4)', 'Choux tray': 'Bigger choux tray (6, not 4)', 'Deep wells': 'Deeper ice cream wells (6 scoops, not 4)', 'Waffle plate': 'Double waffle plate (4 bowls a bake, not 2)',
       'Rug': 'Kitchen rug', 'Yoga': 'Yoga coach', 'Kitchen top': 'Kitchen counter top', 'Extra cup': 'Coffee plates', 'Small plant': 'Green plant', 'Flower pot': 'Flower plant', 'Decorating tray': 'Big decorating tray', 'Baking sheet': 'Big baking sheet'}
day = lambda p, n: (lambda b: '%d.%d' % tuple(b) if b else 'not in one run')(P[p]['buy'][n])
def shop():
    s = '<div class="tw"><table class="mini"><tr><th>Shop, coins</th><th class="n">Now</th><th class="n">Plan</th><th class="n">Typical player buys it on</th></tr>'; last = 0
    for n, pr, ch in SHELF:
        if n.startswith('Deco '): continue
        if ch != last: s += '<tr class="bn"><td colspan="4"><b>%s</b></td></tr>' % ('Opens with chapter %d' % ch); last = ch
        s += '<tr><td>%s</td><td class="n">%s</td><td class="n">$ %d</td><td class="n">%s</td></tr>' % (SAY.get(n, n), '$ %d' % OLD[n] if n in OLD else '<b>new</b>', pr, day('typical', n))
    dec = [x for x in SHELF if x[0].startswith('Deco ')]
    return s + '<tr><td>Your nine cabin decorations</td><td class="n"><b>new</b></td><td class="n">$ %d to $ %d</td><td class="n">%s to %s</td></tr></table></div>' % (dec[0][1], dec[-1][1], day('typical', dec[0][0]), day('typical', dec[-1][0]))
def money():
    T = json.load(open('today.json')); s = '<div class="tw"><table class="mini"><tr><th>Coins left over at the end of</th><th class="n">Chapter 1</th><th class="n">Chapter 2</th><th class="n">Chapter 3</th></tr>'
    for nm, k in (('15 days at today&rsquo;s prices, typical player', 'typical'),): s += '<tr><td>%s</td>%s</tr>' % (nm, ''.join('<td class="n">$ %s</td>' % format(x, ',') for x in T[k]))
    for p, nm in (('careful', 'Quick'), ('typical', 'Typical'), ('good', 'Steady'), ('average', 'Slow')): s += '<tr><td>The plan, %s player</td>%s</tr>' % (nm.lower(), ''.join('<td class="n">$ %s</td>' % format(x['wallet'], ',') for x in P[p]['ch']))
    return s + '</table></div>'
def robot():
    if not RB: return ''
    s = '<div class="tw"><table class="mini"><tr><th>Robot, real game</th><th class="n">Days played</th><th class="n">Tips a day</th><th class="n">Calculated</th><th class="n">3 stars</th><th class="n">2</th><th class="n">1</th><th class="n">No star</th><th class="n">Coins left</th></tr>'
    for r in RB['rows']: s += '<tr>' + '<td style="white-space:nowrap">%s</td>' % r[0] + ''.join('<td class="n">%s</td>' % x for x in r[1:]) + '</tr>'
    return s + '</table></div>' + ''.join('<p>%s</p>' % x for x in RB['notes'])
CSS = '''<style>.ch15row{display:grid;gap:14px;grid-template-columns:repeat(auto-fit,minmax(320px,1fr))}.ch15{--s1:#257de0;--s2:#f47230;--s3:#00b894}@media (prefers-color-scheme:dark){:root:not([data-theme="light"]) .ch15{--s1:#338ced;--s2:#e76624;--s3:#00a888}}:root[data-theme="dark"] .ch15{--s1:#338ced;--s2:#e76624;--s3:#00a888}
.ch15 svg{width:100%;height:auto;display:block}.ch15 figcaption{color:var(--ink);margin:0 0 4px}.ch15 .ln{fill:none;stroke-width:2;stroke-linejoin:round;stroke-linecap:round}.ch15 .s1.ln{stroke:var(--s1)}.ch15 .s2.ln{stroke:var(--s2)}.ch15 .s3.ln{stroke:var(--s3)}.ch15 .dt{stroke:var(--card);stroke-width:2}.ch15 .s1.dt{fill:var(--s1)}.ch15 .s2.dt{fill:var(--s2)}.ch15 .s3.dt{fill:var(--s3)}
.ch15 .gr{stroke:var(--line);stroke-width:1}.ch15 .ax{font-size:11px;fill:var(--soft)}.ch15 .nm{font-size:12px;fill:var(--ink);font-weight:600}.ch15 .bon{fill:var(--line);opacity:.35}.key15{display:flex;gap:16px;flex-wrap:wrap;font-size:14px;margin:0 0 8px}.key15 i{display:inline-block;width:12px;height:12px;border-radius:50%;margin-right:6px;vertical-align:-1px}tr.bn td{background:var(--sunbg)}</style>'''
def section():
    earn = sum(x['earned'] for x in P['typical']['ch'])
    h = '<!--CH15-->\n' + CSS + '\n<h2 id="longer"><span class="n">8</span>Longer chapters: the plan</h2>\n'
    h += '<div class="card"><p style="margin-top:0"><b>15 days in every chapter: 12 main, 3 bonus.</b> <small>24 December 2026. A plan. Nothing of it is in the game.</small></p><ul>'
    h += '<li><b>Every chapter starts easy and ends hard.</b> Three stars: almost sure on day 1, about one try in four on the bonus days.</li><li><b>Orders do the work.</b> 1 to 3 things on day 1, 3 to 4 at the end, always 4 on one bonus day.</li>'
    h += '<li><b>Rush days in between:</b> small orders, quick guests, more tips. A rest and a reward.</li><li><b>Prices up:</b> about a quarter in chapter 1, half or more later. A chapter costs 20 stars, not 15. Seven new upgrades, so there is something to save for until the end.</li></ul></div>\n'
    h += '<div class="card"><p style="margin-top:0"><b>How hard each day is.</b> <small>Chance of three stars on the first try. Calculated, 200 games each.</small></p><div class="key15"><span><i style="background:#257de0"></i>Quick</span><span><i style="background:#f47230"></i>Typical (your own days look like this one)</span><span><i style="background:#00b894"></i>Steady</span></div><div class="ch15row">' + ''.join(chart(c) for c in (1, 2, 3)) + '</div><p>A steady player still gets two stars on a normal day.</p></div>\n'
    h += '''<div class="card"><p style="margin-top:0"><b>What makes a day harder.</b> <small>Tips a day, a normal day of chapter 1.</small></p><div class="tw"><table class="mini"><tr><th>Change</th><th>What it does</th></tr>
<tr><td>Orders of 3 to 4, not 2 to 4</td><td>$ 5 less. Always 4: $ 9 to 10 less. The best tool</td></tr><tr><td>Guests come faster</td><td>Nothing: the counter has two places and both are full</td></tr><tr><td>1 s less patience</td><td>Hardly any money, but more guests leave. Feels unfair, so only on two bonus days</td></tr><tr><td>10 s longer day</td><td>$ 3 to 6 more. Pays for the bigger orders</td></tr><tr><td>Orders of 1 to 2, guests faster</td><td>$ 17 to 25 more. The rush days</td></tr></table></div>
<p>The star line follows each day&rsquo;s own orders. If only the orders grew, a slow player would end about 6 days in 10 without a star.</p></div>\n'''
    T = {1: ('Chapter 1, the truck', 'From easy to hard. New things spread over ten days, big orders from day 9.'), 2: ('Chapter 2, the beach', 'Ice cream takes many taps, so it is hard already: smaller orders than chapter 1 until day 9, 3 to 4 only on the picnic day, day 12 and the bonus days.'), 3: ('Chapter 3, the cabin', 'Nobody leaves here, so more cookies in an order do it: two more often, three from day 11. The bubble already has room for three.')}
    for c in (1, 2, 3): h += '<div class="card"><p style="margin-top:0"><b>%s.</b> %s</p>%s</div>\n' % (*T[c], table(c))
    h += '<div class="card"><p style="margin-top:0"><b>Stuck now and then, never for good.</b></p><p>One star asks half of the three-star line on day 1. At the end it asks about 70&nbsp;% in chapters 1 and 2, 54&nbsp;% in chapter 3 (now 55&nbsp;% every day). After a day without a star, one star asks 20&nbsp;% less, and again after each more.</p><p>Typical and steady players rarely end a day without a star: at worst 1 first try in 10, on the last days. A slow player (1.3 seconds a tap) plays about 30 days again over the whole game, at most five tries for one day. No real player so far looks that slow.</p></div>\n'
    h += '<div class="card"><p style="margin-top:0"><b>Shop prices.</b> <small>2.4 = chapter 2, day 4.</small></p>%s<p><b>Stars:</b> chapter 2 and chapter 3 cost 20 each (now 15), Yoga lady 20 (15), Kitchen upgrade 20 (15), Dining table 15 (12), Night light 5 (3). A typical player gets about 120 of the 135 stars.</p></div>\n' % shop()
    h += '<div class="card"><p style="margin-top:0"><b>The money.</b></p>%s<p>At today&rsquo;s prices 45 days leave a pile of coins and nothing to buy after chapter 1. A day&rsquo;s pay and tips stay as they are; only prices and the shelf change. The nine cabin decorations carry chapter 3: without them the typical player ends with about $ 4,600.</p></div>\n' % money()
    if RB: h += '<div class="card"><p style="margin-top:0"><b>Tested in the real game.</b> <small>25 December, in a copy that is thrown away.</small></p>%s</div>\n' % robot()
    h += '''<div class="card"><p style="margin-top:0"><b>When you want it built.</b></p><ul><li><b>Old saves:</b> chapters 2 and 3 move by three and six days, so every save must be moved once. The riskiest part; it needs its own test.</li><li><b>Maps:</b> three more places on the maps of chapters 1 and 2.</li><li><b>One table</b> with a row for each day (length, orders, guests, stars, special), so a day can be changed alone.</li><li><b>Art:</b> seven upgrades (card and bigger dish), a small sign for the special days.</li><li><b>Who has finished a chapter</b> gets its three new days as bonus days; coins, stars and cards stay.</li><li><b>Ads:</b> one more between days in chapters 1 and 2, before day 13.</li></ul></div>\n<!--/CH15-->\n'''
    return h
if __name__ == '__main__':
    p = sys.argv[1]; s = open(p).read()
    if '<!--CH15-->' in s: s = s[:s.index('<!--CH15-->')] + s[s.index('<!--/CH15-->\n') + len('<!--/CH15-->\n'):]
    s = s.replace('\n</body></html>', '\n' + section() + '\n</body></html>')
    if '#longer' not in s: s = s.replace('<a href="#treats"><b>7</b>Daily Treats</a>', '<a href="#treats"><b>7</b>Daily Treats</a><a href="#longer"><b>8</b>Longer chapters</a>')
    s = s.replace('The dayThe day&rsquo;s tips needed. A robot run is checking these lines; they may move.rsquo;s tips needed.', 'The day&rsquo;s tips needed.')
    open(p, 'w').write(s); print('section written', len(s))
