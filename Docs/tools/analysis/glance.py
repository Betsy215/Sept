#!/usr/bin/env python3
"""The two weeks at a glance: four small charts at the top of the report's Analysis section.

The owner, 30 December 2026: "i will review this project's report once a day, around noon time. so i still want you to do
daily analysis so i can see the game performance." The charts stay when a daily card is ticked away, so there is always
something to see. They are drawn from the table "3.2 Day by day" of Docs/analysis-log.md: write the day's row there first.
A release day is known by its note: begin it with the version in bold, "**2026.12.28 live about 18:00 UTC. ...**".
A number nobody could read yet (App Store Connect signed out): write "not read" in its cell. The chart then shows a gap and says so, never a 0.

Usage: python3 -I glance.py            writes the block between <!--GLANCE--> and <!--/GLANCE--> of report_page/index.html
       python3 -I glance.py show       prints the numbers only (use the same week sums in the day's card)"""
import os, re, sys

HERE = os.path.dirname(os.path.abspath(__file__))
DOCS = os.path.normpath(os.path.join(HERE, '..', '..'))
LOG = os.path.join(DOCS, 'analysis-log.md')
PAGE = os.path.join(DOCS, 'tools', 'report_page', 'index.html')
TILES = [('Saw the game', 1, False), ('Downloaded it', 3, False), ('Finished day 1', 5, False), ('Ad income', 8, True)]


def rows():
    text = open(LOG).read()
    part = text[text.index('### 3.2 Day by day'):]
    out = []
    for line in part.split('\n')[1:]:
        if line.startswith('#'):
            break
        cells = [c.strip() for c in line.strip().strip('|').split('|')]
        if not re.fullmatch(r'\d{1,2} [A-Z][a-z]{2}', cells[0]):
            continue
        num = []
        for c in cells[:9]:
            if c == 'not read':
                num.append(None)
                continue
            m = re.search(r'[\d,]*\.?\d+', c.replace('**', ''))
            num.append(float(m.group().replace(',', '')) if m else 0.0)
        note = '|'.join(cells[9:])
        live = re.search(r'20\d\d\.\d\d\.\d\d', note.split('.  ')[0]) and re.match(r'\**20\d\d\.\d\d\.\d\d[^*]*?(live|release day)', note)
        out.append((cells[0], num, bool(live)))
    return out


def show(v, money, total=False):
    if v is None:
        return 'not read yet'
    if money:
        return '$0' if v < 0.005 else f'${v:.2f}'
    if total and v >= 1000:
        v = int(v / 10 + 0.5) * 10          # Apple corrects a day by one or two people later
    return f'{int(v):,}'


def tile(name, col, money, days):
    vals = [d[1][col] for d in days]
    top = max(v or 0 for v in vals) or 1
    week, before = sum(v or 0 for v in vals[7:]), sum(v or 0 for v in vals[:7])
    gap7 = [days[i][0] for i in range(7, 14) if vals[i] is None]
    last = max(i for i, v in enumerate(vals) if v is not None)      # the newest day that was read
    w, h, gap = 12, 56, 4
    bars = []
    for i, (d, v) in enumerate(zip(days, vals)):
        x = i * (w + gap)
        if v is None:
            bars.append(f'<g><title>{d[0]}: not read yet</title><rect x="{x}" y="0" width="{w + gap}" height="{h + 10}" fill="transparent"/>'
                        f'<text x="{x + w / 2:g}" y="{h - 2}" text-anchor="middle" style="font-size:13px;font-weight:800;fill:var(--soft)">?</text>'
                        + (f'<circle class="grel" cx="{x + w / 2:g}" cy="{h + 7}" r="2.6"/>' if d[2] else '') + '</g>')
            continue
        bh = max(2, round(v / top * h, 1)) if v else 1.5
        y, r = h - bh, min(3, bh / 2)
        cls = 'gnow' if i >= 7 else 'gold'
        tip = f'{d[0]}: {show(v, money)}' + (', an update went live' if d[2] else '')
        bars.append(f'<g><title>{tip}</title><rect x="{x}" y="0" width="{w + gap}" height="{h + 10}" fill="transparent"/>'
                    f'<path class="{cls}" d="M{x} {h}V{y + r:g}Q{x} {y:g} {x + r:g} {y:g}H{x + w - r:g}Q{x + w} {y:g} {x + w} {y + r:g}V{h}Z"/>'
                    + (f'<circle class="grel" cx="{x + w / 2:g}" cy="{h + 7}" r="2.6"/>' if d[2] else '') + '</g>')
    full = 14 * (w + gap) - gap
    alt = f'{name}, day by day from {days[0][0]} to {days[-1][0]}: ' + ', '.join(show(v, money) for v in vals)
    return (f'<div class="gt"><small>{name}</small><div class="gv">{show(vals[last], money)} <small>on {days[last][0]}</small></div>'
            f'<svg viewBox="0 0 {full} {h + 11}" role="img" aria-label="{alt}">{"".join(bars)}</svg>'
            f'<div class="gx"><span>{days[0][0]}</span><span>{days[-1][0]}</span></div>'
            f'<div class="gw"><b>{show(week, money, True)}</b> this week{", without " + " and ".join(gap7) if gap7 else ""}<br>{show(before, money, True)} the week before</div></div>')


STYLE = ('<style>.gg{display:grid;gap:16px 20px;grid-template-columns:repeat(auto-fit,minmax(150px,1fr))}.gt>small{font-weight:800}'
         '.gv{font-size:26px;font-weight:800;line-height:1.2}.gv small{font-size:13px;font-weight:600;color:var(--soft)}'
         '.gt svg{display:block;width:100%;height:auto;margin:6px 0 0}.gx{display:flex;justify-content:space-between;font-size:12px;color:var(--soft)}'
         '.gw{font-size:14px;margin-top:2px}.gnow{fill:#c9577d}.gold{fill:var(--soft);opacity:.42}.grel{fill:var(--ink)}'
         '.gt g:hover path{opacity:.75}</style>')

days = rows()[-14:]
if len(days) < 14:
    sys.exit('fewer than 14 days in the table')
if 'show' in sys.argv:
    print(days[0][0], 'to', days[-1][0], '| updates:', ', '.join(d[0] for d in days if d[2]))
    for name, col, money in TILES + [('Opened the page', 2, False), ('New players', 4, False), ('Ads shown', 7, False)]:
        v = [d[1][col] for d in days]
        print(f'{name:16} last {show(v[-1], money):>6} | week {show(sum(x or 0 for x in v[7:]), money):>6} | before {show(sum(x or 0 for x in v[:7]), money):>6}')
    sys.exit()
block = ('<!--GLANCE-->' + STYLE + '\n<div class="card" id="glance">\n<p style="margin-top:0"><b>The last two weeks.</b> <small>To '
         + days[-1][0] + '. Colour: this week. Grey: the week before. A dot: an update went live that day.</small></p>\n<div class="gg">'
         + '\n'.join(tile(*t, days) for t in TILES) + '</div>\n</div>\n<!--/GLANCE-->')
page = open(PAGE).read()
i, j = page.index('<!--GLANCE-->'), page.index('<!--/GLANCE-->') + len('<!--/GLANCE-->')
open(PAGE, 'w').write(page[:i] + block + page[j:])
print('written:', days[0][0], 'to', days[-1][0])
