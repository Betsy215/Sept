# Chapters of 20 days: the plan and the balance record

Started 27 December 2026 on the owner's word ("Let's start doing this. I want to ship this together with everything else in the
next release"). This file is the plan, the state of the build, and the standing record of every balance round ("we need to keep
track of the balance"). Newest round last. The owner's words are in `Docs/TODO.md` (asks of 27 December 2026, night).

## 1. What the owner settled

- **20 days in every chapter:** 18 days and 2 star days (19 and 20). A star day shows as a star on the level map; an ad plays
  before it, always; the first time it is opened it gives one star. The gift stars of chapter 1 day 10 and chapter 2 day 8 go.
- **Stars:** a chapter holds 62 (18 x 3 + 2 x 4). A chapter door 25, night light 5, dining table 20, yoga lady 25, kitchen upgrade 25.
  The $ 700 coin star stays.
- **New recipes in about the first half of a chapter**, none later. The shop carries on through the later days.
- **Chapter 2 gets three upgrades:** ice cream cups (3 at the start, one card, three buys), a faster waffle machine, a bigger cookie
  batch (6 a bake; the card's cookie heart shaped). No coconut plate. Chapter 1 and 3: none new.
- **Difficulty** grows through a chapter, in steps; level stretches are fine and the last days may be alike. It comes from the
  orders: sizes stay random, bigger ones come more often. Never a day of only four-item orders. **The day's length does not grow**
  ("this does not count as difficulty increase").
- **Upgrades are the player's to time.** Nothing is planned as "bought by day N" in the game itself; a bought upgrade works on every
  day, replayed ones too.
- **Prices are Claude's to find by play tests:** every coin card, old ones too, and the coin price of the two doors. "We have
  forever to adjust this"; after the release the player data says whether it holds.
- **The goal:** moderately challenging. Three stars "only if they are really good player, but it shouldn't be like too difficult";
  players replay for stars sometimes; today's balance is good and must not be lost.

- **A door is mainly stars** (report note, 27 December, 8:10 pm): "don't reply on the coin on chapter unlock to consume coin, the
  chapter unlock consume some coins but mainly is about stars. i want player to want to earn more stars to unlock new chapters,
  if they only able to unlock around day 20, then there is no point of unlocking. i want them to have hopes that thye can swith
  chapter even not finished one yet. but yes some sacrifise maybe". Chapter 3's door costs more coins than chapter 2's; later
  chapters much more, "but that;s for later".
- **Today's difficulty stays** (same note): "right now most player struggle to get 3 star, even early days, average player don't
  typicall get three stars, but if they are good, three star is total doable, the difficulty right now is not bad".
- **Test data decides** (chat, the same minutes): "i want you to have freedom to adjust things, the price/star etc, so test data
  should be the source of truth, not my rules"; "when you change things, test it out, if you want to tune it, go ahead, jsut tell
  me the result later"; "as long as you have goals correct, you are free to do it by your best judgement". So the goals above are
  fixed; every number, the star prices too, may move when a test says so, and the owner is told afterwards (report, now -> then).

Asked, not answered yet (report card `qa33`): a replayed day keeps its own menu (the recipes that had come by that day).

## 2. The aims the numbers are tuned toward

The first aims (report card `tune33`) were corrected by the owner's note; these stand.

| Player | Stars at the first try | Next chapter's door | Coins |
|---|---|---|---|
| Typical (real players' pace: 1.9 stars a day in chapter 1, 1.4 in chapter 2) | about two; three is not usual, on early days too | the 25 stars around day 12 to 14 | can pay the door then, by leaving one or two cards for later |
| Good (quick and careful) | three on most days | around day 9 or 10 | owns the chapter's cards soon after |
| Slow | one, sometimes none: a replay or an upgrade gets them on | late in the chapter, or by replaying | cards are what helps them |

- A door's coins are the small part of its price: a few days' income, never what holds a player who has the stars for long.
- Chapter 3's door: more coins than chapter 2's.
- A chapter's cards cost, all together, what a typical player earns over about 12 to 14 days less the door; nobody needs all of them.
- Days 1 to 12 of chapters 1 and 2 (15 of chapter 3) keep today's numbers unless a round shows a reason.

## 3. The build, in order (tick when done; newest state in section 5)

1. [x] `DayPlan` (`Assets/Scripts/LevelControl/DayPlan.cs`): the chances of an order of 1, 2, 3, 4 things by the day (days 13 to
   20; null = the level's own range), read where an order's size is drawn (`OrderSystem`); chapter 3: the share of two-cookie
   orders. A day's clock, pace and patience stay the level's (`Chapter.LevelSlotOf`: days 13 to 20 play the twelfth day's level,
   chapter 2's 17 to 20 its sixteenth); the star lines are `StarRule.DayMoney` and `Chapter3Proto.DayMoney`, 20 each.
2. [x] `Chapter.DaysPerChapter` 20, 20, 20; two star days a chapter (`Chapter.IsStarDay`); the save moved once
   (`SessionManager.MigrateToTwentyDays`, `daysVersion` 2; the older migrations count in the old chapters through
   `Chapter.CountInTwelveDays`); chapter 3's per-day lists to 20; its last new cookie on day 10 (was 11).
3. [x] Star days: star on the map (always shown), an ad before (`MapScreen.PlayDay`), one star at the first opening
   (`StarDayGiftDue`, `GiveStarDayStar`, the gift card); the two gift stars removed (`Day9StarDue`, `Chapter2StarDue` false).
4. [x] Level maps with 20 places in each chapter's shape (`Docs/tools/balance20/map20.py` lays them out and checks overlaps).
5. [x] Stars: doors 25, star shop 5 / 20 / 25 / 25.
6. [x] Ice cream cup card. [x] Faster waffle machine, [x] bigger cookie batch (`Chapter2Shop`; ChatGPT's cookies, the three
   painters' in `Store/shop_ch2_upgrades_2026-12-27/`).
7. [ ] If ticked: a replayed day keeps its own menu.
8. [ ] Lessons, recipe days, customer days, candy day, analytics day numbers checked against the new counts.
9. [ ] Docs (`MANUAL`, `systems/`, Mechanisms page), store pictures of what changed (not the game map).

## 4. The balance loop

One round =
1. **Model.** `Docs/tools/balance20/` (from `Docs/tools/chapters15/`: `tablesim.py` a table day, `c3x.py` a cabin day, `plan15.py`
   plan + shop + whole game). Three paces: quick 0.45 s a tap / 2.0 s a kitchen trip, typical 0.60 / 2.8, slow 1.30 / 5. For each
   day: tips by pace, with and without each upgrade. A day's three-star line = what the typical player with the upgrades they
   can own by then reaches with the wanted chance (section 2).
2. **Prices.** From the model's whole game (buying the cheapest useful card first, replaying a day without a star): a chapter's
   cards cost what the typical player earns by about day 14 less the door; the door what is left by day 20 with a few replays.
   Old cards keep their order by price.
3. **Robots in the real game** (window-less editor, `Docs/tools/autoplay/`): quick, typical, slow; all 60 days; the save backed up
   and restored. What they earn against the model goes back into the model (`OFF`).
4. **Real players.** After the release: the Player data page per day (stars at the first try, tries, coins held, cards owned).
   A day whose first-try stars leave the aim by more than half a star, or a card nobody buys, starts a new round.
5. **Write the round down** in section 5: date, what changed (now -> then), model, robots, decision.

Rules that hold in every round: no day of only fours; no longer days; days 1 to 3 of a chapter stay easy; a change to a star
line goes with the reason.

## 5. Record

### Round 0, 27 December 2026: where the game stands (live 2026.12.25)

- Chapter 1: 12 days. 48 s on days 1 and 2 (9 customers, orders of 1 to 3, then 2 to 3), 58 s after (2 to 3 on day 3, 2 to 4
  from day 4); patience 7 s, 6 s from day 6, 5 s on days 11 and 12. Lines $ 34, 36, 42, 46, 48 x6, 50, 50.
- Chapter 2: 12 days. Day 1 58 s, orders of 1 to 2; then 75 s, 2 to 4, patience 5 s, every day alike. Lines $ 36, 45, 46, 46, 47,
  50, 52, 54, 54, 54, 56, 56.
- Chapter 3: 15 days of 150 s live (110 s on the branch); one cookie in six orders of ten, else two; lines `Chapter3Proto.DayMoney`.
- Two stars at 70 % of a line, one at 55 %. Pay $ 100 / 150 / 200 for 1 / 2 / 3 stars, tips on top.
- Coin cards: chapter 1 $ 1,630 in all, chapter 2 $ 920, chapter 3 $ 940. Doors 15 stars (live); 15 stars + $ 500 / 1,000 (branch).
- Built on the branch on 27 December: ice cream cups 3 at the start, card $ 100 / 160 / 220 (a start, not tested).

### Round 1, 27 December 2026 (night): the 20 days built, starting numbers

Built and checked in the window-less editor: the three maps, the gift star (197 -> 198 stars, then the day card), the two cards
(waffle 6 s -> 4 s, cookies 3 -> 6 a bake, patience untouched), and five store saves through the real load (7 days; 12 + 4;
12 with chapter 2 never entered; all 39; 10 + 3 + 6): days, stars, paid pay, journal days and open chapters all kept.

Starting numbers, not tested yet:
- Order sizes: chapter 1 days 13 to 15 twos:threes:fours 2:4:4, days 16 to 20 1:4:4 (today 1:1:1); chapter 2 days 15 to 18
  2:4:4, days 19 and 20 1:4:4; chapter 3 two-cookie orders 0.4 -> 0.5 on days 16 to 18, 0.55 on 19 and 20.
- Star lines of the new days: the twelfth day's ($ 50, $ 56, chapter 3 $ 55).
- Cards: waffle $ 180, batch $ 200, cups $ 100 / 160 / 220. Doors: 25 stars + $ 500 / $ 1,000.
