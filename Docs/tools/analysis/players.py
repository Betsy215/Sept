#!/usr/bin/env python3
"""The player record (Docs/analysis.md, "The player record"; owner, 26 December 2026).

Reads the raw query results of players.sql (X1_*.tsv = one row a player, X2_*.tsv = one row an event) from
Desktop/Sept/Store/analysis/player_data_raw (never in git: whole player ids), merges them into the store
Docs/player-data/players.json without counting anything twice (key: player + event time + event), and writes the
report page Docs/tools/report_page/players.html from the store. The important notes of every analysis stand at the top of
that page; write them in Docs/player-data/notes.json (owner, 27 December 2026).

Usage: python3 players.py [raw folder]
To update: build_checks.py players.sql <first day>, run both queries in the SQL Data Explorer, save each result as it
comes (tab separated, with its head line) as X1_<from>_<to>.tsv and X2_<from>_<to>.tsv, run this. Days that overlap
an earlier pull do no harm. In git only the first six characters of a player id, no device model.
What is recorded can change: add the field in build() (players in detail) or short() (everyone else), and the page
in page(). The store is written again from the events each time, so a new field fills in for the old players too."""
import datetime, glob, html, json, os, re, statistics, sys
from zoneinfo import ZoneInfo

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.normpath(os.path.join(HERE, '..', '..', '..'))
STORE = os.path.join(REPO, 'Docs', 'player-data', 'players.json')
NOTES = os.path.join(os.path.dirname(STORE), 'notes.json')
PAGES = os.path.join(REPO, 'Docs', 'tools', 'report_page')
RAW = sys.argv[1] if len(sys.argv) > 1 else os.path.expanduser('~/Desktop/Sept/Store/analysis/player_data_raw')

MEANINGFUL = 5                                  # different days finished on these versions (owner: "at least five days")
RULE = ('In detail: players who finished 5 or more different game days on app versions 2026.12.23 and later '
        '(tips and a day\'s pay). Everyone else: one short line. Owner, 26 December 2026.')
CHAPTERS = [(1, 12), (13, 24), (25, 39)]        # first and last game day of each chapter on these versions
DAY_PAY = [0, 100, 150, 200]                    # the day's pay for 0 to 3 stars; a better replay pays the gain
COIN_AD = 50                                    # a coin video pays 50
LONG = 600                                      # a try left open counts ten minutes at most in "minutes played"
# Today's star lines (StarRule.DayMoney, Chapter3Proto.DayMoney; since 2026.12.24): tips for three stars
LINES = [[34, 36, 42, 46, 48, 48, 48, 48, 48, 48, 50, 50],
         [36, 45, 46, 46, 47, 50, 52, 54, 54, 54, 56, 56],
         [50, 55, 55, 60, 70, 70, 65, 70, 75, 75, 75, 75, 80, 80, 80]]
TWO, ONE = 70, 55                               # two stars and one star, in percent of the line
STAR_RULES = [
    {'versions': '2026.12.23', 'chapters 1 and 2': 'stars by customers served, not by money',
     'chapter 3': {'three': [30, 35, 35, 40, 40, 40, 35, 40, 40, 40, 40, 40, 55, 55, 55], 'two': '80 %', 'one': 'more than half'}},
    {'versions': '2026.12.24 and later', 'three': LINES, 'two': '70 %', 'one': '55 %'}]
RANK = {'gameStarted': 0, 'newPlayer': 1, 'tutorialFinished': 2, 'adSlot': 3, 'adWatched': 4, 'dayStarted': 5,
        'dayLeft': 6, 'dayFinished': 6, 'shopPurchase': 7, 'transaction': 7, 'gameEnded': 9}
PT = ZoneInfo('America/Los_Angeles')
MONTHS = 'January February March April May June July August September October November December'.split()


def chapter(day):
    for c, (a, b) in enumerate(CHAPTERS, 1):
        if a <= day <= b: return c, day - a + 1
    return len(CHAPTERS), day - CHAPTERS[-1][0] + 1


def lines(day):
    """The tips for one, two and three stars on that day, by today's rule."""
    c, d = chapter(day); row = LINES[c - 1]; three = row[min(d, len(row)) - 1]
    return [round(three * ONE / 100), round(three * TWO / 100), three]


def stars_now(tips, day):
    l = lines(day)
    return 3 if tips >= l[2] else 2 if tips >= l[1] else 1 if tips >= l[0] else 0


def when(t):
    return datetime.datetime.strptime(t[:19], '%Y-%m-%d %H:%M:%S').replace(tzinfo=datetime.timezone.utc)


def secs(a, b):
    ms = lambda t: int(t[20:23] or 0) / 1000 if len(t) > 20 else 0
    return round((when(b) - when(a)).total_seconds() + ms(b) - ms(a))


def read(path):
    rows = [l.split('\t') for l in open(path).read().split('\n') if l.strip()]
    return [dict(zip(rows[0], r + [''] * (len(rows[0]) - len(r)))) for r in rows[1:]]


def num(s):
    try: return int(round(float(s)))
    except ValueError: return 0


# ---------------------------------------------------------------- reading: the raw folder and the store

def load():
    store = json.load(open(STORE)) if os.path.exists(STORE) else {'players': [], 'others': []}
    info, ev, long_ids = {}, {}, {}
    for old in store['players']:                                   # the store first: it stands when a raw file is gone
        info[old['id']] = {k: old.get(k) for k in ('country', 'device', 'first_seen', 'first_version', 'before', 'earlier')}
        ev[old['id']] = {(r[0], r[2], r[3], r[4], r[5]): r for r in old.get('log', [])}
    for f in sorted(glob.glob(os.path.join(RAW, 'X1_*.tsv'))):
        for r in read(f):
            o = info.setdefault(r['ID'][:6], {})
            if r['FIRST_EVER'] and (not o.get('first_seen') or r['FIRST_EVER'] <= o['first_seen']):
                o['first_seen'], o['first_version'] = r['FIRST_EVER'], r['FIRST_VERSION']
            o['country'], o['device'] = r['C'] or o.get('country', ''), r['DEV'] or o.get('device', '')
            was = o.get('before') or {}
            o['before'] = {'days': max(num(r['BEFORE_DAYS']), was.get('days', 0)),
                           'furthest': max(num(r['BEFORE_FURTHEST']), was.get('furthest', 0))}
    for f in sorted(glob.glob(os.path.join(RAW, 'X2_*.tsv'))):
        for r in read(f):
            p = r['ID'][:6]; long_ids.setdefault(p, set()).add(r['ID'])
            ev.setdefault(p, {})[(r['T'], r['N'], r['DAY'], r['A'], r['B'])] = [r['T'], r['V'], r['N'], r['DAY'], r['A'], r['B']]
    twice = [p for p, s in long_ids.items() if len(s) > 1]
    if twice: sys.exit('Two players share the first six characters (%s): keep seven in players.py and players.sql.' % ', '.join(twice))
    return store, info, {p: sorted(d.values(), key=lambda r: (r[0], RANK.get(r[2], 8))) for p, d in ev.items()}


# ---------------------------------------------------------------- one player

def tries_of(rows, before):
    """Every start of a day with how it ended, the day's pay taken off the earnings (tips), and today's stars for those tips."""
    tries, open_try, best, passed = [], None, {}, set()
    for t, v, n, day, a, b in rows:
        if n == 'dayStarted':
            open_try = {'day': int(day), 't': t, 'v': v, 'r': 'none', 'foods': a, 'again': int(day) in passed}
            tries.append(open_try)
        elif n in ('dayFinished', 'dayLeft'):
            d = int(day)
            if open_try and open_try['day'] == d: cur = open_try
            else: cur = {'day': d, 't': None, 'v': v, 'r': 'none', 'foods': '', 'again': d in passed}; tries.append(cur)
            open_try = None
            cur['end'] = t; cur['secs'] = secs(cur['t'], t) if cur['t'] else None
            if n == 'dayLeft': cur['r'], cur['why'] = 'left', a; continue
            s, earn = num(a), num(b); cur['r'], cur['earn'] = s, earn
            prior = best.get(d)
            if prior is None and d <= before.get('furthest', 0):          # a day they knew from an older version
                can = [(p, earn - max(0, DAY_PAY[s] - DAY_PAY[p])) for p in range(4)]
                can = [c for c in can if 0 <= c[1] <= 150] or [(s, earn)]
                fit = [c for c in can if v >= '2026.12.24' and stars_now(c[1], d) == s] or can
                prior = fit[-1][0]; cur['old'] = True
                if len(can) > 1: cur['unsure'] = True
            prior = prior or 0
            cur['pay'] = max(0, DAY_PAY[s] - DAY_PAY[prior]); cur['tips'] = earn - cur['pay']; cur['now'] = stars_now(cur['tips'], d)
            best[d] = max(prior, s)
            if s >= 1: passed.add(d)
    return tries


def short(pid, info, rows, old=None):
    """The one line kept for a player who is not kept in detail. `old` = the line of an earlier run whose events are gone."""
    days, n_tries, bought, spent = {}, 0, 0, 0
    for t, v, n, day, a, b in rows:
        if n == 'dayFinished': days[day] = max(days.get(day, 0), num(a))
        elif n == 'dayStarted': n_tries += 1
        elif n == 'shopPurchase':
            bought += 1; spent += 0 if a.startswith('Star') else num(b)
    o = {'id': pid, 'country': info.get('country', ''), 'device': info.get('device', ''),
         'first_seen': info.get('first_seen') or (rows[0][0][:19] if rows else ''),
         'first': rows[0][0] if rows else '', 'last': rows[-1][0] if rows else '',
         'versions': sorted({r[1] for r in rows}), 'days': days, 'tries': n_tries, 'bought': bought, 'spent': spent,
         'before': info.get('before') or {'days': 0, 'furthest': 0}}
    if old:
        o['first'] = old['first']; o['versions'] = sorted(set(o['versions']) | set(old['versions']))
        for d, s in old['days'].items(): o['days'][d] = max(o['days'].get(d, 0), s)
        for k in ('tries', 'bought', 'spent'): o[k] += old[k]
        if not rows: o['last'] = old['last']
    o['days_finished'] = len(o['days']); o['furthest'] = max([int(d) for d in o['days']] or [0]); o['stars'] = sum(o['days'].values())
    return o


def build(pid, info, rows):
    """The whole record of a player kept in detail."""
    before = info.get('before') or {'days': 0, 'furthest': 0}
    tries = tries_of(rows, before)
    days = []
    for d in sorted({t['day'] for t in tries}):
        mine = [t for t in tries if t['day'] == d]
        res = [t['r'] for t in mine]
        first_pass = next((i for i, r in enumerate(res) if isinstance(r, int) and r >= 1), None)
        days.append({'day': d, 'best': max([r for r in res if isinstance(r, int)] or [None], key=lambda x: -1 if x is None else x),
                     'to_pass': None if first_pass is None else first_pass + 1, 'again': sum(1 for t in mine if t['again']),
                     'tries': [{k: t[k] for k in ('t', 'v', 'r', 'why', 'earn', 'pay', 'tips', 'now', 'secs', 'foods', 'again', 'old', 'unsure') if k in t} for t in mine]})
    last_done = None; buys = []
    for t, v, n, day, a, b in rows:
        if n == 'dayFinished': last_done = int(day)
        elif n == 'shopPurchase': buys.append({'t': t, 'item': a, 'price': num(b), 'in': 'stars' if a.startswith('Star') else 'coins', 'after': last_done})
    # A chapter opened for 15 stars is not logged: it shows when its first day starts before the chapter before is done.
    if not before.get('days'):
        for c, (a, b) in list(enumerate(CHAPTERS, 1))[1:]:
            start = next((t['t'] or t.get('end') for t in tries if a <= t['day'] <= b), None)
            pa, pb = CHAPTERS[c - 2]
            done = {t['day'] for t in tries if pa <= t['day'] <= pb and isinstance(t['r'], int) and t['r'] >= 1 and t['end'] <= (start or '')}
            if start and len(done) < pb - pa + 1:
                buys.append({'t': start, 'item': 'Chapter %d, opened early' % c, 'price': 15, 'in': 'stars', 'after': None, 'worked_out': True})
        buys.sort(key=lambda x: x['t'])
    ad = lambda kind, name, to_end=None: sum(1 for r in rows if r[2] == name and r[4] == kind and (to_end is None or r[5] == to_end))
    places = {}
    for r in rows:
        if r[2] == 'adSlot' and r[4] == 'interstitial': places[r[5]] = places.get(r[5], 0) + 1
    ads = {'between_shown': ad('interstitial', 'adSlot'), 'between_to_end': ad('interstitial', 'adWatched', '1'), 'between_by_place': places,
           'coin_videos': ad('rewarded', 'adWatched', '1'), 'treat_ads': ad('dailyTreat', 'adWatched', '1')}

    def state(until):
        """Coins and stars as far as the events tell, up to that time."""
        fin = [t for t in tries if isinstance(t['r'], int) and t['end'] <= until]
        best = {}
        for t in fin: best[t['day']] = max(best.get(t['day'], 0), t['r'])
        earned = sum(t['earn'] for t in fin); spent = sum(x['price'] for x in buys if x['in'] == 'coins' and x['t'] <= until)
        videos = sum(1 for r in rows if r[2] == 'adWatched' and r[4] == 'rewarded' and r[5] == '1' and r[0] <= until)
        star_spent = sum(x['price'] for x in buys if x['in'] == 'stars' and x['t'] <= until)
        return {'earned': earned, 'spent': spent, 'coin_videos': videos, 'coins_left_estimate': earned - spent + COIN_AD * videos,
                'stars_from_days': sum(best.values()), 'stars_spent': star_spent, 'stars_owned_estimate': sum(best.values()) - star_spent}

    ends = []
    for c, (a, b) in enumerate(CHAPTERS, 1):
        end = next((t['end'] for t in tries if t['day'] == b and isinstance(t['r'], int) and t['r'] >= 1), None)
        if not end: continue
        mine = [t for t in tries if a <= t['day'] <= b and (t.get('end') or t['t']) <= end]
        s = state(end)
        s.update({'chapter': c, 't': end, 'earned_in_chapter': sum(t.get('earn', 0) for t in mine), 'tries_in_chapter': len(mine),
                  'again_in_chapter': sum(1 for t in mine if t['again']),
                  'spent_in_chapter': sum(x['price'] for x in buys if x['in'] == 'coins' and x['t'] <= end and (x['after'] or 0) >= a - 1)})
        ends.append(s)
    fin = [t for t in tries if isinstance(t['r'], int)]
    passed = [d for d in days if d['to_pass']]
    three_first = sum(1 for d in passed if d['tries'][d['to_pass'] - 1]['r'] == 3)
    total = state('9')
    total.update({'days_finished': len({t['day'] for t in fin}), 'days_passed': len(passed),
                  'furthest': max([t['day'] for t in fin] or [0]), 'tries': len(tries), 'finished': len(fin),
                  'no_star': sum(1 for t in fin if t['r'] == 0), 'left': sum(1 for t in tries if t['r'] == 'left'),
                  'no_end': sum(1 for t in tries if t['r'] == 'none'),
                  'no_star_share': round(sum(1 for t in fin if t['r'] == 0) / len(fin), 3) if fin else None,
                  'three_at_first_pass': three_first, 'three_at_first_pass_share': round(three_first / len(passed), 3) if passed else None,
                  'again': sum(1 for t in tries if t['again']), 'minutes': round(sum(min(t.get('secs') or 0, LONG) for t in tries) / 60),
                  'carried_in': bool(before.get('days'))})
    last = tries[-1] if tries else None
    rec = {'id': pid, 'country': info.get('country', ''), 'device': info.get('device', ''),
           'first_seen': info.get('first_seen') or rows[0][0][:19], 'first_version': info.get('first_version') or rows[0][1],
           'before': before, 'versions': sorted({r[1] for r in rows}), 'new_here': any(r[2] == 'newPlayer' for r in rows),
           'launches': sum(1 for r in rows if r[2] == 'gameStarted'), 'play_days': sorted({r[0][:10] for r in rows}),
           'tutorial_finished': next((r[0] for r in rows if r[2] == 'tutorialFinished'), None),
           'first': rows[0][0], 'last': rows[-1][0],
           'stopped': None if not last else {'day': last['day'], 'r': last['r'], 'why': last.get('why'), 't': last.get('end') or last['t']},
           'totals': total, 'chapter_ends': ends, 'ads': ads,
           'bought_with_money': [{'t': r[0], 'product': r[4]} for r in rows if r[2] == 'transaction'],
           'purchases': buys, 'days': days, 'log': rows}
    if info.get('earlier'): rec['earlier'] = info['earlier']
    return rec


def by_day(players):
    """Across the players kept in detail: each game day as it was played (the tuning reference)."""
    out = []
    for d in sorted({x['day'] for p in players for x in p['days']}):
        rows = [(p, x) for p in players for x in p['days'] if x['day'] == d]
        fresh = [x for p, x in rows if not (p['before'].get('days') and d <= p['before'].get('furthest', 0))]   # not a day they knew from an older version
        first, first_now, given_up, never = [0, 0, 0, 0], [0, 0, 0, 0], 0, 0
        for x in fresh:                                   # the first try that ran to its end, and the tries given up before it
            i = next((i for i, t in enumerate(x['tries']) if isinstance(t['r'], int)), None)
            if i is None: never += 1; given_up += len(x['tries']); continue
            first[x['tries'][i]['r']] += 1; first_now[x['tries'][i]['now']] += 1; given_up += i
        fin = [t for p, x in rows for t in x['tries'] if isinstance(t['r'], int)]
        to_pass = [x['to_pass'] for x in fresh if x['to_pass']]
        c, dc = chapter(d)
        out.append({'day': d, 'chapter': c, 'day_in_chapter': dc, 'players': len(rows), 'first_finish': first, 'first_finish_by_todays_lines': first_now,
                    'given_up_before': given_up, 'never_finished': never, 'tries_to_pass': round(sum(to_pass) / len(to_pass), 2) if to_pass else None,
                    'played_again_by': sum(1 for p, x in rows if x['again']), 'played_again': sum(x['again'] for p, x in rows),
                    'tips_median': statistics.median([t['tips'] for t in fin]) if fin else None,
                    'earnings_median': statistics.median([t['earn'] for t in fin]) if fin else None,
                    'seconds_median': statistics.median([t['secs'] for t in fin if t.get('secs')]) if any(t.get('secs') for t in fin) else None,
                    'lines': lines(d)})
    return out


def merge():
    store, info, ev = load()
    old_others = {o['id']: o for o in store.get('others', [])}
    players, others = [], []
    for pid in sorted(set(ev) | set(old_others)):
        rows, old, i = ev.get(pid, []), old_others.get(pid), info.get(pid, {})
        if old and not rows: others.append(old); continue                       # nothing new in the raw folder: the line stays
        gone = old if old and rows[0][0] > old['first'] else None             # the older rows are gone: count only what came after
        if gone: rows = [r for r in rows if r[0] > gone['last']]
        line = short(pid, i, rows, gone)
        if line['days_finished'] < MEANINGFUL: others.append(line); continue
        if gone: i = dict(i, earlier=gone)
        if rows: players.append(build(pid, i, rows))
        else: others.append(line)
    players.sort(key=lambda p: p['first'], reverse=True); others.sort(key=lambda o: o['last'], reverse=True)
    every = [r for rows in ev.values() for r in rows]
    was = store.get('meta', {})
    meta = {'updated': datetime.datetime.now(datetime.timezone.utc).strftime('%Y-%m-%d %H:%M:%S'),
            'from': min([r[0] for r in every] + [was.get('from') or '9']), 'to': max([r[0] for r in every] + [was.get('to') or '']),
            'times': 'UTC', 'versions': sorted({r[1] for r in every} | set(was.get('versions', []))), 'rule': RULE,
            'in_detail': len(players), 'others': len(others), 'source': 'Unity Analytics, production; without the owner\'s, the editor\'s and Apple\'s devices',
            'not_in_the_data': 'the wallet, daily treats, gift stars, stars bought with money unless Unity logged the purchase; '
                               'coins_left_estimate = earned - spent + 50 a coin video; builds after 2026.12.25 send dayPurse (day, coins, starsHeld) at each day\'s end',
            'log': 'time, version, event, day, a, b as in players.sql [X2]', 'star_rules': STAR_RULES}
    return {'meta': meta, 'days': by_day(players), 'players': players, 'others': others}


def dump(o, ind, flat_at):
    if ind >= flat_at or not isinstance(o, (dict, list)) or not o: return json.dumps(o, ensure_ascii=False, separators=(', ', ': '))
    pad = ' ' * (ind + 1)
    if isinstance(o, dict): return '{\n' + ',\n'.join(pad + json.dumps(k) + ': ' + dump(v, ind + 1, flat_at) for k, v in o.items()) + '\n' + ' ' * ind + '}'
    return '[\n' + ',\n'.join(pad + dump(v, ind + 1, flat_at) for v in o) + '\n' + ' ' * ind + ']'


# ---------------------------------------------------------------- the page

E = html.escape
money = lambda n: '$ {:,}'.format(n)


def pacific(t, time=True, short=False):
    d = when(t).astimezone(PT)
    day = '%d %s %d' % (d.day, MONTHS[d.month - 1][:3] if short else MONTHS[d.month - 1], d.year)
    if short: day = day[:-5]
    return day + (', %d:%02d %s' % ((d.hour - 1) % 12 + 1, d.minute, 'am' if d.hour < 12 else 'pm') if time else '')


def utc_day(t):
    return '%d %s %s' % (int(t[8:10]), MONTHS[int(t[5:7]) - 1][:3], t[:4])


def where(day):
    c, d = chapter(day)
    return 'chapter %d day %d' % (c, d)


def how(t):
    return {'left': {'restart': 'restart', 'menu': 'menu'}.get(t.get('why'), t.get('why') or 'left'), 'none': 'not ended'}.get(t['r'], '%s ★' % t['r'])


def table(head, rows, cls=''):
    cls_of = lambda h: ' class="n"' if h.startswith('>') else ' class="nw"' if h.startswith('=') else ''     # > = a number, = = its cells never wrap
    th = ''.join('<th%s>%s</th>' % (cls_of(h), h.lstrip('>=')) for h in head)
    body = ''
    for r in rows:
        if isinstance(r, str): body += '<tr class="bn"><td colspan="%d"><strong>%s</strong></td></tr>' % (len(head), r); continue
        body += '<tr>' + ''.join('<td%s>%s</td>' % (cls_of(h), '' if c is None else c) for h, c in zip(head, r)) + '</tr>'
    return '<div class="tw"><table%s><tr>%s</tr>%s</table></div>' % (' class="%s"' % cls if cls else '', th, body)


def stopped(p):
    s = p['stopped']
    if not s: return 'no day started'
    end = {'left': 'left it (%s)' % (s['why'] or 'menu'), 'none': 'not ended'}.get(s['r'], 'no star' if s['r'] == 0 else '%s ★' % s['r'])
    return '%s, %s' % (where(s['day']), end)


def card(p):
    t = p['totals']
    line = [('<strong>%s</strong>' % E(p['id'])), E(p['country']), E(p['device']), E(', '.join(p['versions'])),
            'first seen ' + pacific(p['first_seen'], False),
            '%d days finished, %d of %d stars' % (t['days_finished'], t['stars_from_days'], 3 * t['days_finished']),
            '%d tries, %d played again' % (t['tries'], t['again']),
            '%s earned, %s spent, about %s left' % (money(t['earned']), money(t['spent']), money(t['coins_left_estimate'])) + (' and what they had before' if t['carried_in'] else ''),
            'last: %s, %s' % (pacific(p['last']), stopped(p))]
    out = '<div class="card pl"><p>%s</p><details><summary>Days and purchases</summary>' % ' · '.join(x for x in line if x)
    pct = lambda x: '' if x is None else '%d %%' % round(100 * x)
    n = lambda k, one, many=None: '%d %s' % (k, one if k == 1 else many or one + 's')
    facts = [n(p['launches'], 'launch', 'launches') + ' on ' + n(len(p['play_days']), 'UTC day'),
             'tutorial done' if p['tutorial_finished'] else ('played older versions up to day %d' % p['before']['furthest'] if p['before']['days'] else 'tutorial not finished'),
             n(t['no_star'], 'try', 'tries') + ' without a star (%s)' % pct(t['no_star_share']), n(t['left'], 'restart'),
             n(t['no_end'], 'try', 'tries') + ' not ended' if t['no_end'] else '',
             'three stars at the first pass on %d of %d days' % (t['three_at_first_pass'], t['days_passed']),
             '%d of %d stars spent' % (t['stars_spent'], t['stars_from_days']),
             n(p['ads']['between_shown'], 'ad') + ' between days, %d to the end' % p['ads']['between_to_end'],
             n(t['coin_videos'], 'coin video'), n(p['ads']['treat_ads'], 'treat ad'), n(t['minutes'], 'minute') + ' in days']
    out += '<p class="facts">%s</p>' % ' · '.join(x for x in facts if x)
    if p['chapter_ends']:
        out += table(['=At the end of', '=Pacific', '>Earned in it', '>Spent in it', '>Coins left (estimate)', '>Stars from days', '>Stars spent', '>Stars left (estimate)', '>Tries in it'],
                     [['Chapter %d' % e['chapter'], pacific(e['t'], short=True), money(e['earned_in_chapter']), money(e['spent_in_chapter']),
                       money(e['coins_left_estimate']), e['stars_from_days'], e['stars_spent'], e['stars_owned_estimate'], e['tries_in_chapter']] for e in p['chapter_ends']])
    rows, ch = [], 0
    for d in p['days']:
        c, dc = chapter(d['day'])
        if c != ch: ch = c; rows.append('Chapter %d' % c)
        tr = d['tries']
        rows.append([dc, ', '.join(how(x) for x in tr), ', '.join(str(x['tips']) if 'tips' in x else '–' for x in tr),
                     ', '.join(str(x['secs']) if x.get('secs') is not None else '–' for x in tr), '' if d['best'] is None else d['best'],
                     pacific(tr[0]['t'] or tr[0]['end'], short=True)])
    out += table(['Day', 'Tries: stars, or how it ended', '>Tips', '>Seconds', '>Best', '=Started (Pacific)'], rows)
    if p['purchases']:
        rows, cur = [], None
        for x in p['purchases']:
            text = E(x['item']) + (' (%d stars)' % x['price'] if x['in'] == 'stars' else ' ' + money(x['price']))
            if cur and cur[0] == x['after']: cur[1].append(text); cur[2] += x['price'] if x['in'] == 'coins' else 0
            else: cur = [x['after'], [text], x['price'] if x['in'] == 'coins' else 0]; rows.append(cur)
        out += table(['=After', 'Bought, in order', '>Coins'], [['the start' if a is None else where(a), ', '.join(b), money(c)] for a, b, c in rows])
    return out + '</details></div>'


def page(store):
    m, ps, os_ = store['meta'], store['players'], store['others']
    head = open(os.path.join(PAGES, 'mechanisms.html')).read().split('</head>')[0]
    head = re.sub(r'<title>.*?</title>', '<title>Food Truck Cafe, Player data</title>', head)
    # no boxes on this page: the owner's notes on it go into the report's own page (index.html), which holds the saver
    css = ('nav.toc a[aria-current]{border-color:var(--pink);background:var(--pinkbg)}'
            '\n.pl p{margin:0}.pl details{margin-top:8px}.pl summary{cursor:pointer;color:var(--sky);font-weight:600}.pl .tw{margin-top:10px}.pl p.facts{margin:10px 0 0;font-size:15px}'
            '\nmain th{vertical-align:bottom}main th.n{white-space:normal}main td.nw{white-space:nowrap}table.days td,table.days th{padding:7px 6px}'
            '\ntr.bn td{background:var(--sunbg)}.sum3 p{margin:2px 0}.kept li{margin:3px 0}')
    o = [head + '<style>\n' + css + '\n</style>\n</head>\n<body><main>\n',
         '<h1>Food Truck Cafe</h1>\n<p class="sub">Player data: how real players get through the days. Kept for good, and added to at every analysis.</p>\n',
         '<nav class="toc" aria-label="Pages"><a href="index.html" class="page">Report</a><a href="visuals.html" class="page">Visuals</a>'
         '<a href="mechanisms.html" class="page">Mechanisms</a><a href="players.html" class="page" aria-current="page">Player data</a>'
         '<a href="#notes"><b>1</b>Notes</a><a href="#days"><b>2</b>Days as played</a><a href="#players"><b>3</b>Players</a><a href="#others"><b>4</b>Everyone else</a><a href="#kept"><b>5</b>What is kept</a></nav>\n']
    if m['from'] < '9':
        covered = 'Play from %s to %s (Pacific), on %s.' % (pacific(m['from']), pacific(m['to']), ' and '.join(m['versions']))
    else: covered = 'No play recorded yet.'
    o.append('<div class="card sum3"><p><strong>%d players in detail</strong> (5 or more days finished), %d others in one line each.</p><p>%s</p><p>Updated %s (Pacific).</p></div>\n'
             % (len(ps), len(os_), covered, pacific(m['updated'])))
    o.append('<h2 id="notes"><span class="n">1</span>Notes</h2>\n')
    for n in json.load(open(NOTES))['entries']:
        o.append('<div class="card"><p style="margin-top:0"><strong>%s</strong> <small>%s</small></p><ul class="kept">%s</ul></div>\n'
                 % (E(n['date']), E(n['covers']), ''.join('<li><strong>%s</strong> %s</li>' % (E(a), E(b)) for a, b in n['notes'])))
    o.append('<h2 id="days"><span class="n">2</span>Days as played</h2>\n')
    if store['days']:
        o.append('<p class="sub" style="margin:0 0 8px">The players in detail, day by day. First finish: the first try played to its end. Tips: the earnings without the day\'s pay. Lines are today\'s; version 2026.12.23 still gave stars in chapters 1 and 2 by customers served.</p>\n')
    else: o.append('<div class="card">Nobody has finished five days yet.</div>\n')
    for c in range(1, len(CHAPTERS) + 1):
        rows = [[d['day_in_chapter'], d['players'], ' / '.join(map(str, d['first_finish'])),
                 '' if d['first_finish_by_todays_lines'] == d['first_finish'] else ' / '.join(map(str, d['first_finish_by_todays_lines'])), d['given_up_before'] or '',
                 '' if d['tries_to_pass'] is None else ('%g' % round(d['tries_to_pass'], 1)), d['played_again_by'] or '',
                 '' if d['tips_median'] is None else '$ %g' % d['tips_median'], ' / '.join('%d' % x for x in d['lines']),
                 '' if d['seconds_median'] is None else '%g' % d['seconds_median']] for d in store['days'] if d['chapter'] == c]
        if rows:
            o.append('<div class="card"><p style="margin-top:0"><strong>Chapter %d</strong></p>' % c + table(
                ['Day', '>Players', '>First finish: 0 / 1 / 2 / 3 ★', '>By today\'s lines, where other', '>Restarts before it', '>Tries to pass', '>Played it again', '>Median tips', '>Lines in $: 1 / 2 / 3 ★', '>Median seconds'], rows, 'days') + '</div>\n')
    o.append('<h2 id="players"><span class="n">3</span>Players</h2>\n' + ('\n'.join(card(p) for p in ps) or '<div class="card">Nobody yet.</div>') + '\n')
    o.append('<h2 id="others"><span class="n">4</span>Everyone else</h2>\n<p class="sub" style="margin:0 0 8px">Fewer than five days finished. 1.4 = chapter 1, day 4.</p>\n<div class="card">' + (table(
        ['Player', 'From', '=First seen (UTC day)', '=Last seen (UTC day)', 'Version', '>Days finished', '>Furthest', '>Stars', '>Tries', '>Bought', '=Older versions'],
        [[E(x['id']), E(x['country']), utc_day(x['first_seen']), utc_day(x['last']), E(', '.join(x['versions'])), x['days_finished'],
          '%d.%d' % chapter(x['furthest']) if x['furthest'] else '', x['stars'], x['tries'], '%d, %s' % (x['bought'], money(x['spent'])) if x['bought'] else '',
          'to %d.%d' % chapter(x['before']['furthest']) if x['before']['days'] else ''] for x in os_], 'days') if os_ else 'Nobody yet.') + '</div>\n')
    o.append('<h2 id="kept"><span class="n">5</span>What is kept</h2>\n<div class="card"><ul class="kept">'
             '<li><strong>In detail:</strong> who finished 5 or more different days on versions 2026.12.23 and later (your rule, 26 December 2026). Everyone else: one line.</li>'
             '<li><strong>Each try:</strong> time, version, stars or how it ended, earnings, tips, seconds, foods on. <strong>Each player:</strong> purchases, ads, where they stopped.</li>'
             '<li><strong>Not in the data:</strong> the wallet, daily treats, gift stars. Coins left = earned, less spent, plus 50 a coin video: an estimate. From the next build the game records coins and stars held at each day\'s end.</li>'
             '<li><strong>Privacy:</strong> six characters of a player id, country, iPhone or iPad. Your devices, the editor\'s and Apple\'s are left out.</li>'
             '<li><strong>Source:</strong> Unity Analytics. The file is <code>Docs/player-data/players.json</code>; every analysis adds to it and may record more.</li>'
             '</ul></div>\n')
    o.append('</main>\n</body></html>\n')
    return ''.join(o)


if __name__ == '__main__':
    store = merge()
    os.makedirs(os.path.dirname(STORE), exist_ok=True)
    open(STORE, 'w').write('{\n "meta": ' + dump(store['meta'], 1, 3) + ',\n "days": ' + dump(store['days'], 1, 2) + ',\n "players": '
                           + dump(store['players'], 1, 4) + ',\n "others": ' + dump(store['others'], 1, 2) + '\n}\n')
    open(os.path.join(PAGES, 'players.html'), 'w').write(page(store))
    print('%d players in detail, %d others, %s to %s UTC' % (len(store['players']), len(store['others']), store['meta']['from'][:16], store['meta']['to'][:16]))
    off = [(p['id'], d['day']) for p in store['players'] for d in p['days'] for t in d['tries'] if t['v'] >= '2026.12.24' and 'now' in t and t['now'] != t['r']]
    if off: print('stars that do not follow today\'s lines (check LINES against StarRule.cs):', off)
