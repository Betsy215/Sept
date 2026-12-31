#!/usr/bin/env python3
"""Player by player, on the day's card in the report's Analysis (the owner, 31 December 2026: "for the daily analysis, show me player by
player so i know how each play plays, like which day etc, what version etc.").

  python3 -I Docs/tools/analysis/dayplayers.py 2026-12-30          writes the part between <!--PLAYERS--> and <!--/PLAYERS--> in index.html
  python3 -I Docs/tools/analysis/dayplayers.py 2026-12-30 show     only the words, for the record (Docs/analysis-log.md)

It shows for each player: country, device, version, new or back, when and how long, each day played with its stars and money, what they bought and
after which day, ads, where they stopped. Who played most stands first.
Reads the raw results of players.sql in Desktop/Sept/Store/analysis/player_data_raw: X3 (who was there that UTC day, every version) and X1, X2
(their events, versions 2026.12.23 and later). Never in git: whole player ids. On the page: six characters of the id, no device model."""
import datetime, glob, html, os, re, sys
HERE = os.path.dirname(os.path.abspath(__file__)); DAY = sys.argv[1]; SHOW = sys.argv[2:] == ['show']
sys.argv = sys.argv[:1]; sys.path.insert(0, HERE); sys.dont_write_bytecode = True
import players as P
PAGE = os.path.join(P.PAGES, 'index.html')
LAND = dict(US='United States', GB='United Kingdom', PH='Philippines', VN='Vietnam', ID='Indonesia', TH='Thailand', MY='Malaysia', IN='India', CN='China', HK='Hong Kong', TW='Taiwan', JP='Japan', KR='South Korea',
            SG='Singapore', AU='Australia', NZ='New Zealand', CA='Canada', DE='Germany', FR='France', ES='Spain', IT='Italy', NL='Netherlands', IE='Ireland', PL='Poland', UA='Ukraine', RU='Russia', TR='Turkey',
            SA='Saudi Arabia', AE='Emirates', IQ='Iraq', NP='Nepal', PK='Pakistan', BD='Bangladesh', KH='Cambodia', MM='Myanmar', LA='Laos', GE='Georgia', BR='Brazil', MX='Mexico', CO='Colombia', NG='Nigeria',
            ZA='South Africa', EG='Egypt', SE='Sweden', NO='Norway', DK='Denmark', FI='Finland', CH='Switzerland', AT='Austria', BE='Belgium', PT='Portugal', RO='Romania', HU='Hungary', CZ='Czechia', GR='Greece')
ITEM = dict(KDecorRug='rug', KDecorRail='kitchen rail', KDecorTop='kitchen top', KDecorShelf='shelf', Yoga='yoga coach', PotGreen='small plant', PotFlowers='flower pot', OvenUpgrade='second oven', C3ShopOven='third oven',
            C3ShopMug='extra mug', C3ShopBoard='big tray', C3ShopSheet='baking sheet', Candies='candies', CoinStar='a star', StarLight='night light', StarKitchen='kitchen upgrade', StarYoga='yoga lady', StarTable='dining table')


def item(name, price): return ('coffee machine' if price in (260, 500) else 'coffee plates') if name == 'Upgrade' else ITEM.get(name, name)
def day_name(d): c, n = P.chapter(d); return 'Day %d' % n if c == 1 else 'Ch. %d day %d' % (c, n)
def n_of(n, one, many=None): return '%d %s' % (n, one if n == 1 else many or one + 's')
def and_(x): return x[0] if len(x) == 1 else ', '.join(x[:-1]) + ' and ' + x[-1]


def people():
    _, info, ev = P.load(); rows = {}
    for f in sorted(glob.glob(os.path.join(P.RAW, 'X3_*.txt'))):
        for l in open(f).read().split('\n'):
            r = l.split('|')
            if len(r) == 15 and r[0] == DAY: rows[r[1][:6]] = r
    if not rows: sys.exit('No X3 rows for %s: run X3 of players.sql and save its lines as X3_<from>_<to>.txt.' % DAY)
    out = []
    for pid, r in rows.items():
        _, _, c, dev, ver, new, first, launches, a, b, mins, step, line, tut, days = r
        all_ev = ev.get(pid, []); mine = [e for e in all_ev if e[0].startswith(DAY)]
        tries = [t for t in P.tries_of(all_ev, info.get(pid, {}).get('before') or {}) if (t['t'] or t.get('end', '')).startswith(DAY)]
        if not tries and days:                                                                     # a version before 2026.12.23: days and stars only
            tries = [{'day': P.norm(int(x.split(':')[0]), ver), 'r': int(x.split(':')[1]), 'again': False, 't': None} for x in days.split(',')]
        buys, done, seen = [], None, {}
        for t, v, n, d, x, y in mine:
            if n == 'dayFinished': done = P.norm(d, v)
            elif n == 'shopPurchase':
                k = (item(x, P.num(y)), done); seen[k] = seen.get(k, 0) + 1
                buys.append((k, P.num(y), 'stars' if x.startswith('Star') else 'coins'))
        spent = sum(p for _, p, w in buys if w == 'coins'); texts = []
        for d in dict.fromkeys(k[1] for k, _, _ in buys):
            names = list(dict.fromkeys(k for k, _, _ in buys if k[1] == d))
            texts.append(and_([k[0] + (' (%d times)' % seen[k] if seen[k] > 1 else '') for k in names]) + (' after %s' % day_name(d).lower() if d else ' before the first day'))
        count = lambda kind, end=None: sum(1 for e in mine if e[2] == 'adWatched' and e[4] == kind and (end is None or e[5] == end))
        ads = [n_of(k, w, m) for k, w, m in ((count('interstitial'), 'ad between days', 'ads between days'), (count('rewarded', '1'), 'coin video', None), (count('dailyTreat', '1'), 'treat video', None)) if k]
        last = tries[-1] if tries else None
        if not tries: stop = 'in the tutorial, at “%s”' % line if int(step) and not int(tut) else 'after the tutorial' if int(tut) else ''
        elif not isinstance(last['r'], int): stop = 'during %s' % day_name(last['day']).lower()
        else:
            after = [e for e in mine if e[0] > last.get('end', '9') and e[2] == 'shopPurchase']
            stop = ('in the shop after %s' if after else 'after %s') % day_name(last['day']).lower() + (', the one without a star' if last['r'] == 0 else '')
        t0 = datetime.datetime.strptime(r[0] + a, '%Y-%m-%d%H:%M').replace(tzinfo=datetime.timezone.utc).astimezone(P.PT)
        had = max([(info.get(pid, {}).get('before') or {}).get('furthest', 0)] + [P.norm(e[3], e[1]) for e in all_ev if e[2] == 'dayFinished' and e[0] < DAY])   # how far they were before this day
        out.append(dict(had=had, id=pid, land=LAND.get(c, c), dev=dev, new=new == '1', first=first, ver=ver, at='%d %s, %s' % (t0.day, P.MONTHS[t0.month - 1][:3], t0.strftime('%-I:%M %p').lower()), mins=max(1, round(float(mins or 0))), tries=tries,
                        bought='; '.join(texts), spent=spent, ads=and_(ads) if ads else '', stop=stop, played=bool(tries or int(step))))
    fin = lambda p: len({t['day'] for t in p['tries'] if isinstance(t['r'], int)})
    return sorted(out, key=lambda p: (-fin(p), -len(p['tries']), not p['played'], p['at']))


def since(d): y, m, x = map(int, d.split('-')); return '%d %s' % (x, P.MONTHS[m - 1])


def block(p):
    chips = ''
    for t in p['tries']:
        ok = isinstance(t['r'], int); again = t.get('again') or any(o is not t and o['day'] == t['day'] for o in p['tries'][:p['tries'].index(t)])
        st = '<span class="st">%s<i>%s</i></span>' % ('★' * t['r'], '★' * (3 - t['r'])) if ok else '<span class="st no">not finished</span>'
        chips += '<div class="dc%s"><b>%s</b>%s%s%s</div>' % (' zero' if ok and t['r'] == 0 else '', day_name(t['day']), ' again' if again else '', st, '<small>$%d</small>' % t['earn'] if 'earn' in t else '')
    facts = [('Bought', p['bought'] + (', $%d in all' % p['spent'] if p['spent'] else '')) if p['bought'] else None, ('Ads', p['ads']) if p['ads'] else None, ('Stopped', p['stop']) if p['stop'] else None]
    return ('<div class="pp"><p><b>%s</b> &middot; %s &middot; <b>%s</b> &middot; %s<br><small>%s, %s, id %s</small></p>%s<p class="pf">%s</p></div>' % (
        html.escape(p['land']), p['dev'] or 'device unknown', p['ver'], 'new' if p['new'] else 'came back, first here ' + since(p['first']) + (', ' + day_name(p['had']).lower() + ' done before' if p['had'] else ''), p['at'], n_of(p['mins'], 'minute'), p['id'],
        '<div class="ds">%s</div>' % chips if chips else '', '<br>'.join('<b>%s:</b> %s' % (k, html.escape(v)) for k, v in filter(None, facts)) or 'Opened the game, did not play.'))


CSS = ('<style>.pp{border-top:1px solid var(--line);padding:10px 0 4px}.pp p{margin:0 0 6px;font-size:15px}.pp small{color:var(--soft)}.ds{display:flex;flex-wrap:wrap;gap:6px;margin:0 0 8px}'
       '.dc{border:1px solid var(--line);border-radius:10px;padding:5px 9px;font-size:13px;line-height:1.35;background:var(--bg);min-width:62px}.dc.zero{background:var(--pinkbg)}.dc small{display:block}'
       '.st{display:block;color:#c98a12;letter-spacing:1px;font-size:14px}.st i{color:var(--line);font-style:normal}.st.no{color:var(--soft);letter-spacing:0;font-size:12px}</style>')

if __name__ == '__main__':
    L = people(); new = sum(p['new'] for p in L)
    if SHOW:
        for p in L: print('- %s %s, %s, %s, %s: %s%s%s stopped %s' % (p['land'], p['id'], p['dev'], 'new' if p['new'] else 'back', p['ver'], ', '.join('%s %s' % (day_name(t['day']).lower(), t['r'] if isinstance(t['r'], int) else 'not finished') for t in p['tries']) + '; ' if p['tries'] else '', 'bought ' + p['bought'] + '; ' if p['bought'] else '', p['ads'] + '; ' if p['ads'] else '', p['stop'] or 'nowhere: only opened the game'))
        sys.exit()
    t = open(PAGE).read(); a, b = '<!--PLAYERS-->', '<!--/PLAYERS-->'
    if t.count(a) != 1 or t.count(b) != 1: sys.exit('index.html needs one %s and one %s inside the day\'s card.' % (a, b))
    body = '%s%s<p style="margin:14px 0 8px"><b>Player by player:</b> %s, %d new.</p>%s%s' % (a, CSS, n_of(len(L), 'player'), new, ''.join(block(p) + '\n' for p in L), b)
    open(PAGE, 'w').write(t[:t.index(a)] + body + t[t.index(b) + len(b):]); print('written: %d players, %d new' % (len(L), new))
