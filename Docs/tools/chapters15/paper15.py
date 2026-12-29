"""Docs/history/chapters-15-days-2026-12-24.md from the same numbers as the page"""
import json, os, sys
from plan15 import *; from page15 import NEW, WHAT, items, OLD, SAY, day
F = json.load(open('final.json')); L = F['lines']; P = F['players']; RB = json.load(open('robot.json')) if os.path.exists('robot.json') else None; T = json.load(open('today.json'))
import re, html
def plain(s): return html.unescape(re.sub(r'<[^>]+>', '', s))
o = []
o += ['''# Chapters of 15 days: the design (24 December 2026)

**A plan. Nothing of it is in the game.** The owner, 24 December 2026: "i want you to review if i want to add a few more levels for each
chapter, how do we need to balance the game, i am not going to change yet ... i want the mechanism to be designed first ... each chapter to
be 15 days total (12 regular and 3 bonus)"; "i want the later days in each chapter to get more and more challanging, so maybe we can do
like bigger orders etc"; "chapter 2 is challenging already so we need to specilize the design for each chapter"; "we can also special
design each day". On the report: Mechanisms page, section 8 (written by `Docs/tools/chapters15/page15.py`, from the same numbers as this).

## 1. How it was worked out

- A model of a table day (`Docs/tools/chapters15/tablesim.py`, chapters 1 and 2) and of a cabin day (`c3x.py` on `Docs/tools/c3sim.py`),
  checked against the robot's days of 24 December and the real players' (F31, the owner's phone).
- Five players by pace (seconds a tap, seconds a kitchen trip): fast 0.35 / 1.6, quick ("careful") 0.45 / 2.0, typical 0.60 / 2.8,
  steady ("good") 0.80 / 3.5, slow ("average") 1.30 / 5. The owner's own days ($33 to $53 in chapter 1, $75 on chapter 3 day 1) lie at
  typical; the US player of F31 at fast. No real player so far looks like slow.
- `plan15.py` holds every day's plan, the shop, and a whole-game simulation (buying, replays, stars). The three-star line of a day is the
  tips that the typical player, with the cards they own by then, reaches with the wanted chance (95 % on day 1 falling to 18 % on day 15).
- Then two robots played the plan in the real game, in throwaway copies (section 7). What they made more or less than the model is put
  into the numbers here (`OFF` in `plan15.py`), and the lines of the four rush days and of chapter 3 were set again from it.

## 2. What moves the difficulty (tips a day, quick / steady / slow)

| Change | Chapter 1 (base 52 / 39 / 30) | Chapter 2 (base 55 / 43 / 34) |
|---|---|---|
| Orders of 3 to 4, not 2 to 4 | 47 / 33 / 25 | 50 / 37 / 28 |
| Always 4 | 42 / 29 / 20 | 47 / 32 / 23 |
| Customers 1 s faster | no change: two places at the counter, both full | no change |
| Patience 1 s less | almost none in tips; more customers leave | the same |
| Day 10 s longer | +6 / +4 / +3 | |
| Orders of 1 to 2 and 1 s faster | 68 / 62 / 55 | 77 / 69 / 62 |

So bigger orders are the tool for "harder", small quick orders for a rest day that pays. The line has to follow each day's own orders: with
today's lines and only bigger orders the slow player ends about 60 % of the days without a star. An order holds four things at most (the
bubble is two by two); five or six would need a new bubble.

## 3. The days
''']
for ch, h in ((1, 'Chapter 1, the truck'), (2, 'Chapter 2, the beach: a softer slope, it is hard already (ice cream is many taps)'), (3, 'Chapter 3, the cabin: nobody leaves, so the cookies in an order do it')):
    o.append(f'### {h}\n\n| Day | New, or special | {"Items" if ch < 3 else "Cookies"} | Length, gap, patience | 3 / 2 / 1 stars | First try 3 stars: quick, typical, steady | No star: slow |\n|---|---|---|---|---|---|---|')
    for i in range(15):
        k = (ch - 1) * 15 + i; D = ((D1, D2)[ch - 1] if ch < 3 else D3)[i]; nm = D[-1]
        w = '; '.join(x for x in (plain(NEW[ch].get(i + 1, '')), (f'**{nm}**' + (f' ({WHAT[nm]})' if WHAT.get(nm) else '')) if nm else '') if x)
        lg = f'{D[0]} s, {D[1]} s, {D[2]:g} s' if ch < 3 else f'150 s, {D[2]:g} s, none' + (f'; cocoa {round(D[3] * 100)} %' if D[3] != .5 else '')
        o.append(f'| {i + 1}{" b" if i > 11 else ""} | {w} | {items(ch, i)} | {lg} | {" / ".join("$%d" % x for x in L[str(ch)][i])} | {P["careful"]["three"][k]}, {P["typical"]["three"][k]}, {P["good"]["three"][k]} % | {P["average"]["zero"][k]} % |')
    o.append('')
o.append('''b = bonus day. Chapter 2's patience is with four flowers (a third more on top). Star day of chapter 1: day 12 (now 10), of chapter 2: day 9
(now 8); bonus days show once the last main day is reached. Two stars lie half way between one and three. One star asks 50 % of the
three-star line on day 1 (45 % in chapters 2 and 3), rising to about 72 % (chapters 1 and 2) and 54 % (chapter 3) at the end; now 55 % on every day.

**Never stuck for good:** after a day without a star the one-star line drops by 20 % of itself, again after each more, down to 40 % at the
lowest; back to normal once the day is done. The slow player then needs at most five tries, but still plays about 30 days
again over the whole game; no real player so far is that slow. If one shows up in the analysis, lower the one-star shares (`one15.py`) first.

## 4. Shop

| Card | Opens with chapter | Now | Plan | Quick, typical, steady, slow buy it on (chapter.day) |
|---|---|---|---|---|''')
for n, pr, ch in SHELF: o.append(f'| {SAY.get(n, n.replace("Deco", "Cabin decoration"))} | {ch} | {"$%d" % OLD[n] if n in OLD else "new"} | ${pr} | {", ".join(day(p, n) for p in ("careful", "typical", "good", "average"))} |')
o.append('''
Star prices: chapter 2 and chapter 3 20 each (15), Yoga lady 20 (15), Kitchen upgrade 20 (15), Dining table 15 (12), Night light 5 (3).
Unchanged: tips, a day's pay ($100 / 150 / 200), candies, the coin star, the coin ad.

What the new upgrades are worth on a late day (steady player): both baskets +$1 to 2, juice jug +$1 to 2, double waffle plate +$4, choux
tray, coconut tray and deeper wells about +$1.5 each; all of chapter 2's together +$12. The biggest is still a second plant.

## 5. Money

| Coins left at the end of | Chapter 1 | Chapter 2 | Chapter 3 |
|---|---|---|---|''')
for p, nm in (('careful', 'quick'), ('typical', 'typical'), ('good', 'steady'), ('average', 'slow')):
    o.append(f'| 15 days at today\'s prices, {nm} | ' + ' | '.join('$%s' % format(x, ',') for x in T[p]) + ' |'); o.append(f'| The plan, {nm} | ' + ' | '.join('$%s' % format(x['wallet'], ',') for x in P[p]['ch']) + ' |')
o.append('''
At today's prices everything is bought by the end of chapter 1. With the plan but without the nine cabin decorations the typical player ends
with about $4,600; with the plan but without the seven new upgrades with about $2,700 left at the end of chapter 2 (the decorations then
take it). So the prices, the upgrades and the decorations belong together.

| Whole game | Stars (of 45 a chapter) | Days played again, by chapter | Most tries for one day | Earned |
|---|---|---|---|---|''')
for p, nm in (('fast', 'fast'), ('careful', 'quick'), ('typical', 'typical'), ('good', 'steady'), ('average', 'slow')): c = P[p]['ch']; o.append(f'| {nm} | {" / ".join(str(x["stars"]) for x in c)} | {" / ".join(str(x["again"]) for x in c)} | {max(x["worst"] for x in c)} | ${format(sum(x["earned"] for x in c), ",")} |')
o.append(f'''
Played time of the days alone: chapter 1 {sum(d[0] for d in D1) / 60:.0f} minutes (now 11), chapter 2 {sum(d[0] for d in D2) / 60:.0f} (now 15), chapter 3 38 (the same).

## 6. What building it takes

1. **One table with a row a day** (`DayPlan`: length, gap, patience, items, food weights, star lines, special name), read in
   `LevelManager.ApplyLevelSettings`, `LevelManager.DayDuration`, `OrderSystem` (food choice), `StarRule`, `Chapter3Proto` (cookies an order,
   guest gap, cocoa share). It takes the place of the per-day assets for these numbers. The test copies had it; it worked.
2. **`Chapter.cs`:** `DaysPerChapter` 15, 15, 15; three bonus days everywhere; `LevelSlot` for 30 days (the scene list has 28).
3. **Saves (the risk):** chapter 2's first day index moves from 12 to 15, chapter 3's from 24 to 30. A new `daysVersion` 2 step like
   `MigrateToTwelveDays`: level stars, days paid, levelsCompleted, currentLevel, bonusShown, journal. A finished chapter stays finished for
   what it opened (chapters, stars); its three new days show as days to play. Days 11 and 12 become main days and keep their stars.
   Needs saves of every version played through it.
4. **Maps:** three more places on the maps of chapters 1 and 2 (the test spread 15 evenly along the same road; the pictures need a look).
5. **Unlock days:** Choux 1.6, Cake 1.10, Businessman 1.8, star days 1.12 and 2.9; bonus days shown after the last main day in chapter 2 too.
6. **Shop:** prices; seven upgrade cards with art, and their bigger dishes on the table (the pictures stop at today's count); third oven in chapter 2.
7. **Small things:** a sign for the special day on the day card; the between-days ad before day 13 comes by itself (one more a chapter);
   the analysis must count days by chapter and day, since the running day number moves for chapters 2 and 3.
''')
if RB:
    o.append('## 7. The robots in the real game\n\n| Robot | Days played | Tips a day | Model | 3 stars | 2 | 1 | Tries without a star | Coins at the end |\n|---|---|---|---|---|---|---|---|---|')
    o += ['| ' + ' | '.join(str(x) for x in r) + ' |' for r in RB['rows']]; o += [''] + ['- ' + plain(x) for x in RB['notes']] + ['']
    if RB.get('days'): o += ['Day by day:', '', '```'] + RB['days'] + ['```', '']
o.append('''## 8. Tools

`Docs/tools/chapters15/`: `plan15.py` (plan, shop, solver, whole game), `tablesim.py`, `c3x.py`, `cards.py` (what an upgrade is worth), `today_shop.py`,
`collect.py` (final.json), `correct15.py`, `solve3.py`, `final_lines.py`, `one15.py` (the corrections after the robots, in that order), `paid15.py`, `robot15.py` / `robot15b.py` + `robot_notes2.py` (the robots' table, first and second run), `page15.py` (the page's section), `paper15.py` (this file), `patch15.py` + `mkdrivers.py` + `chain15.sh` (a throwaway copy
of the game with the plan, and its robots), `cmp15.py`, `cmp15c3.py` (robot against model). Change a day in `plan15.py`, run `plan15.py`, `collect.py`,
`page15.py`, `paper15.py`.
''')
open(sys.argv[1], 'w').write('\n'.join(o)); print('paper', sum(len(x) for x in o))
