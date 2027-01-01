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
9. [x] Docs (`MANUAL`, `systems/`, Mechanisms page). [ ] Store pictures of what changed (not the game map).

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

### Round 2, 27 December 2026 (night): the model of all 60 days; the old card prices stay

Tools: `Docs/tools/balance20/table20.py` (a table day), `days20.py` (the 40 table days as the game has them), `econ20.py` (a whole
game: tips, stars, pay, the cheapest card first, the doors), `prices_*.json` (a price set each), `robots20.py` (the robots' days
beside the model's). Four paces, seconds between taps and seconds lost on a kitchen trip: quick 0.45 / 2.0, steady 0.60 / 2.8,
real 0.80 / 3.5, slow 1.30 / 5.0.

**The "real" pace is the store's players.** The model on the live game (12, 12 and 15 days, `prices_live.json`): chapter 1 1.8
stars and $ 178 a day, chapter 2 1.3 stars and $ 142. The store's players at their first tries: 1.9 and $ 179, 1.4 and $ 140
(Player data, 4 and 3 players: thin, but it fits).

**What the shop sells where** (`ShopManager.UsableChapters`; a first run of this round had it wrong and raised prices for
nothing): from chapter 1 on, twelve cards: Yoga coach 130, Rug 140, Coffee plates 160, Green plant 180, Counter top 230, Second
oven 240, Third oven 240 (after the second), Coffee machine 260, Rail 260, Chef 290, Shelf 300, Flower pot 360: $ 2,790. Chapter 2
adds its five (three cups, the waffle machine, the batch), chapter 3 its five (mug, dolls, tray, sheet, globe).

| Real pace | Live game (12, 12, 15 days) | 20 days, old prices, new cards 240 and 280 | 20 days, a raise of a third (tried, dropped) |
|---|---|---|---|
| The stars for chapter 2 are there | day 8 of 12 | day 14 of 20 | day 14 |
| Chapter 2 opened (stars and coins) | day 8 | day 15 | day 16 |
| The last of the twelve cards bought | chapter 2, day 4 (41 % of the game) | chapter 1, day 19; chapter 2's own by its day 5 (42 %) | chapter 2, day 16 (60 %) |
| Chapter 3 opened | chapter 2, day 5 | chapter 2, day 10 (held by stars) | day 13 (three days of saving) |
| Coins left after chapters 1, 2, 3 | $ 170, 1,390, 4,900 | $ 300, 1,700, 6,200 | $ 340, 680, 5,200 |
| Stars a day, days 1 to 12 / 13 to 20 | 1.8 and 1.3 | chapter 1 1.8 / 1.6, chapter 2 1.7 / 1.3 | 1.8 / 1.5, 1.5 / 1.3 |

**Decision: the old card prices stay.** The longer chapter pays more, but the shelf was never bought out inside chapter 1: with 20
days it is, about where the game is 41 % played today. A raise of a third (Green plant 200, Counter top 280, Second oven 360,
Coffee machine 450, Chef 600, Rail 340, Flower pot 420, Shelf 460) made the door wait for coins (two to three days) and the helpers
come later; the owner wants the door held by stars and today's feel kept. New cards: Faster waffles $ 240, Bigger batch $ 280
(started at 180 and 200; they are the only things chapter 2 adds beside the cups). Doors: 25 stars + $ 500, 25 stars + $ 1,000.
Coins pile up from chapter 2 on, as they do today (the one good store player had $ 6,203 left after 37 days); the owner sees them
going to later chapters' doors ("much more expensive to unlock chapters later in game. but that;s for later").

**The other paces** (model, final prices): quick opens chapter 2 on day 11 and chapter 3 on its day 8, three stars on 66 % of
chapter 1's days (live 71 %) and 82 % of chapter 2's (live 60 %: the waffle machine and the batch are worth most to a fast
player); steady day 12 and day 5, three stars on 24 % and 35 % (live 36 % and 28 %); slow has no star on about half of chapter 1's
days and 58 % of chapter 2's (live 50 % and 64 %) and needs replays for the door, as today.

**Days 13 to 20** (model, per day): chapter 1 quick 55 to 68 % three-star days (days 8 to 12: 68 to 85 %), real 1.4 to 1.8 stars
(1.7 to 1.9); chapter 2 quick 57 to 80 % (80 to 90 %), real 1.1 to 1.4 with no star on 10 to 18 % of the last four days
(1.5 to 1.6, 2 to 10 %). A gentle rise, steepest on chapter 2's last days. The lines of days 13 to 20 were day 12's in this round
(50, 56); chapter 1's went to 48 and chapter 3's last five days up in round 3.

### Round 3, 27 December 2026 (night): two robots through all 60 days, first run

`Docs/tools/autoplay/driver_20.py` and `driver_20c3.py` (made by `Docs/tools/balance20/mkrobots.py`), real pace and quick pace, one
window-less editor each. Logs: `Captures/b20/run1/`. **Played with the raise of a third that round 2 dropped**, so nothing here
tests the final prices.

**A fault in the test, found at its end:** both editors kept one saved game (the same product name on one Mac), so after each restart
one robot went on with the other's game: the real pace took the quick one's on chapter 1's day 3 (one star and one card apart) and
at chapter 3's start (82 stars and $ 983 instead of 64 and $ 451); the quick pace took the real one's at chapter 2's start (32 stars
instead of 48, no yoga lady). Tips a day by pace still stand; wallets, stars, door days and the shelf after such a restart do not, and
the quick pace's chapter 2 was played without what it had bought. The second editor has its own product name since (`FTC20B`, in the
scratch copy only).

| Tips a day | Robot | Model |
|---|---|---|
| Real pace, chapter 1, days 1 to 12 / 13 to 20 | 36.2 / 35.1 | 36.4 / 35.0 |
| Real pace, chapter 2, days 1 to 12 / 13 to 20 | 37.2 / 36.4 | 35.3 / 37.6 |
| Quick pace, chapter 1, days 1 to 12 / 13 to 20 | 46.8 / 47.1 | 47.5 / 48.7 |
| Quick pace, chapter 2 (the wrong game, see above) | 47.6 / 54.0 | 54.4 / 58.6 |

- The model holds for the real pace within about $ 2 a day. (Each chapter 2 mean of the first 12 days counts one broken try of day 1, $ 5.)
- Played for the first time: days 13 to 20 of every chapter, the star days (gift star by the map's own card, four of four in each
  game), the bigger orders, the new cards, chapter 3's days 16 to 20. No error in the console.
- The two days that never started (day 2, chapter 2's day 1) were the robot's: it did not close the new recipe's card, which comes
  after Ready since 26 December.
- **Chapter 3's days 16 to 20 were no harder than day 5**: the real pace made $ 58 to 74 there against a line of 55 and had three stars
  on 19 of 20 days. The lines of days 16 to 20 are now **58, 58, 60, 60, 62** (were 55). Model, real pace: three stars on 88 % of
  day 15, 68 to 75 % of days 16 to 18, 42 % and 28 % of 19 and 20; the slow pace's last days stay about as hard as its day 15.
  60, 60, 62, 65, 65 was tried and dropped: the slow pace had no star on 75 to 85 % of those days.

### Round 3, second run, 27 to 28 December 2026 (10:55 pm to 12:47 am): the final prices

Same robots, one saved game each (stars never jump in either log), final prices, chapter 3's raised lines. Logs:
`Captures/b20/run2/`. 60 days each, no day stuck, no day without a star, no error in the console, twelve star-day openings with
their gift.

| | Real pace | Quick pace |
|---|---|---|
| Chapter 2 opened (25 stars, $ 500) | chapter 1, day 14 | chapter 1, day 11 |
| Chapter 3 opened (25 stars, $ 1,000) | chapter 2, day 5 | chapter 2, day 2 |
| The twelve chapter-1 cards all bought | chapter 1, day 19 | chapter 1, day 17 |
| Stars a day, chapters 1 / 2 / 3 | 2.1 / 1.9 / 2.9 | 2.4 / 2.7 / 3.0 |
| Three-star days of 20, chapters 1 / 2 / 3 | 2 / 0 / 18 | 7 / 14 / 20 |
| Tips a day, chapters 1 / 2, robot (model) | 39.0 (36.6) / 42.6 (37.6) | 47.0 (49.2) / 54.4 (56.8) |
| Coins after chapters 1 / 2 / 3 | $ 249 / 1,742 / 6,769 | $ 660 / 3,188 / 8,748 |

- One playthrough a pace: a run differs from another by a day or two at the doors. The real-pace robot did better than the model in
  chapter 2 ($ 5 a day) and better than the store's players there (1.9 stars, theirs 1.4), so the model's day 10 for chapter 3's
  door is as likely as the robot's day 5.
- **Changed after the run: chapter 1's days 13 to 20 ask $ 48 for three stars, not 50.** The quick robot made $ 47.0 there in both
  runs and had three stars on 2 of those 16 days (54 % of days 1 to 12): a good player was shut out by $ 1 to 5. On the same played
  days 48 gives 6 of 16, 47 gives 10 of 16. The real pace stays at two stars or one (none of 16 at three). Chapter 2 stays at 56:
  quick 7 of 16, real none. **Worked out from the days already played; not played again.**
- The model gives a quick player $ 3 to 4 a day too much on chapter 1's late days; trust the robots there.
- **Open: chapter 3 is easy.** Three stars on 18 of 20 days at the real pace, 3.0 in the model of the live game too. Left alone:
  the cabin robot's pace was never checked against players (one store player has played it), and "the current game balance is
  good". The player data after the release decides; the owner can ask for it sooner (report card `tune35`).
- Checked at iPad size: the three maps with 20 places; nothing covered (chapter 2's truck at day 13 touches the title bar's edge).
- Not checked: the star day's ad on a device.

### Round 4, 28 December 2026: chapter 3 harder, the snowflakes, the model checked against the store's players

The owner: tick "Make chapter 3 harder before the release"; "the balance tune is a big change i want you to test it thoroughly and adjust
it if needed"; "utilize new player data we collected as well"; "i wonder if we want to add patience flower back in chapter 3 , we can give
it a certain speed, slower decrease", "we can use snow flake as the flower".

**The model against real players** (first tries, tips a day, live layout; players named by the first six characters of their id):

| | 516e10 | c174aa | 89e5b1 | d3b223 | model quick / steady / real / slow |
|---|---|---|---|---|---|
| Chapter 1 | 33.2 | 41.4 | 46.2 | 62.7 | 48.8 / 42.9 / 36.4 / 26.5 |
| Chapter 2 | 36.1 | 31.5 (2 days) | | 89.4 | 47.6 / 37.6 / 33.1 / 24.9 |
| Chapter 3, days 2 to 4 (150 s) | 77 | | | 125 | 107 / / 79 / |

So the pace called "real" is 516e10 in all three chapters, the other players who stayed are faster, and the best one is faster than "quick".

**What changed**
- Lines: 35, 40, 40, 42, 50, 50, 45, 50, 52 x 4, 55 x 3, 58, 58, 60, 60, 62 -> **45, 50, 55, 60, 66, 68, 66, 72, 74, 74, 76, 76, 78, 78, 80 x 6**
  (`Chapter3Proto.DayMoney`).
- One star at **40 %** of the line in chapter 3 (`StarRule.CabinOneStarPercent`; 55 % in chapters 1 and 2). The cabin serves one customer at
  a time, so a slow player makes half of an average one's tips there; at 55 % they had no star on 87 to 95 % of the late days, at 40 % on
  2 / 8 / 13 / 26 % of days 1-4 / 5-10 / 11-15 / 16-20, the same mean as before the change.
- Snowflakes: 45 s for one cookie, 70 s for two (the time after which the tip is at its lowest anyway), a quarter of it per flake; a
  customer whose flakes are gone leaves unpaid. In the model tips hardly change and no pace loses a customer.

**The model with all of it** (`Docs/tools/balance20/cabin_flakes.py`; stars a day in chapter 3): quick 3.00, steady 2.75, real 2.10 (three
stars on 62 % of days 1-4, 16 % of 5-10, none later), slow 0.90. Whole game (`econ20.py prices_3.json -p`): the doors open on the same days
as in round 3.

**Seen in the running game** (editor, 1320 x 2868 and 2064 x 2752): the tutorial with its two new lines; one and two cookies in the bubble; the
flakes melting right to left, each in 11.25 s; the walk-off after the fourth, and the next customer coming in.

**Two robots through all 60 days on the final numbers** (28 December, 1:42 to 3:34 pm; the game at commit 70ce13de; logs `Captures/b20/run3/`). No
error in the console, no day stuck, no day without a star, nobody lost to the snowflakes.

| | Real pace | Quick pace |
|---|---|---|
| Chapter 2 opened (25 stars, $ 500) | after chapter 1's day 15 | after day 11 |
| Chapter 3 opened (25 stars, $ 1,000) | after chapter 2's day 6 | after chapter 2's day 9 (the yoga lady, 25 stars, bought on chapter 1's day 20) |
| Stars a day, chapters 1 / 2 / 3 (model) | 1.85 / 1.85 / 2.10 (1.8 / 1.5 / 2.1) | 2.45 / 2.75 / 3.00 (2.6 / 2.8 / 3.0) |
| Three-star days of 20, chapters 1 / 2 / 3 | 1 / 1 / 4 | 9 / 15 / 20 (chapter 1 with the $ 47 line below: 15) |
| Coins after chapters 1 / 2 / 3 | $ 335 / 1,373 / 5,625 | $ 766 / 3,361 / 8,936 |

- **Changed after the run: chapter 1's days 13 to 20 ask $ 47 for three stars, not 48.** With 11 customers the quick player's tips come in steps
  of $ 2 (43, 45, 47, 49), so 48 asks for 49. Over the three rounds of robot days (24 days each): quick 8 of 24 at 48, 18 of 24 at 47, 2 of 24
  at 50; real 0 of 24 at all three. Worked out from the days already played: the robots do not look at the line.
- **Chapter 3 left as it is.** The quick robot has three stars every day, but the pace between the two ("steady") has them on 71 % of days 11-15
  and 39 % of days 16-20 in the model, and the real pace on none of them. $ 85 on days 16 to 20 would leave the
  steady one 8 % (not 39) and put the real one at one star on 35 % of them (not 19).
- Coins pile up after chapter 3's shop is bought out (from about chapter 3's day 5); what is left to buy then are candies and the $ 700 star.
- Not robot-tested: the three fixes of commit 962c7fd0 and the chef's price tag (each checked on its own in the editor, same day).

**The snowflakes' speed** (28 December 2026, evening; owner: "it depends on your test play to figure out the balance"). Tools
`Docs/tools/balance20/flake_time.py` (how long an order takes: average player 11 s for one cookie and 15 s for two, slow player 17 and 24 s) and
`flake_speed.py` (chapter 3 at five speeds, stars a day; "lost" = customers a slow player loses in 20 days):

| One / two cookies | Average player | Slow player | Slow: days without a star | Slow: lost |
|---|---|---|---|---|
| 24 / 36 s | 1.63 | 0.26 | 74 % | 12.2 |
| 30 / 45 s | 1.80 | 0.57 | 43 % | 1.4 |
| 36 / 55 s | 1.90 | 0.84 | 17 % | 0 |
| **45 / 70 s (kept)** | **2.10** | **0.91** | **12 %** | **0** |
| 70 / 105 s | 2.21 | 1.05 | 5 % | 0 |

At 45 / 70 the average player serves with 2.9 of 4 flakes left on one cookie and 2.3 on two. In chapters 1 and 2 all flowers together last 5 to
9 s, and every dish served fills one again.

**The slow robot in the game itself**, all 20 cabin days at 45 / 70 (28 December, 20:30 to 21:09; `driver_20c3.py slow`): nobody lost, tips $ 28 to
49 a day, one star on 18 days, two stars on days 2 and 5, no day without a star.

**One more robot through all 60 days, on the code of store build 2026.12.28 (3)** (28 December, 22:00 to 23:22; `driver_20.py reg 3 0.2 2.5 20 -1 0 1`,
then `driver_20c3.py`; logs `Captures/b20/pt_reg_*`). No exception, no day stuck, no day without a star. A pace between the two above.

| | Chapter 1 | Chapter 2 | Chapter 3 |
|---|---|---|---|
| Days with 1 / 2 / 3 stars | 1 / 15 / 4 | 0 / 15 / 5 | 1 / 13 / 6 |
| Stars a day | 2.15 | 2.25 | 2.25 |
| Customers lost in 20 days | 5 | 2 | 0 |
| Coins at the end | $ 341 | $ 2,299 | $ 6,728 |

Chapter 2 opened after chapter 1's day 12, chapter 3 after chapter 2's day 3. This run is the first with the replay rule and the fixes of the
evening in the code; it plays new days only (replays: `Docs/tools/autoplay/replay_menu_test.py`).

### Round 5, 29 December 2026: the slow robot in chapters 1 and 2, and real players by today's lines

Owner: "balance check". `driver_20.py slow12 2 0.6 5.0 20 -1 0 1`, then `driver_20c3.py slow12 1.5 0.43 3.5 1.5 0.05 1 1 20` (chapter 3 at the
average pace), 10:26 am to 12:30 pm, on the branch with the nine fixes of the day (`fc1df39d`); logs `Captures/b20/pt_slow12_*`. No exception,
no day stuck. **Nothing tuned.**

| Slow pace, first try | Chapter 1 | Chapter 2 | Chapter 3 (28 December) |
|---|---|---|---|
| Days with 0 / 1 / 2 / 3 stars | 5 / 4 / 10 / 1 | 9 / 7 / 4 / 0 | 0 / 18 / 2 / 0 |
| Stars a day | 1.35 | 0.75 | 1.1 |
| Tries for 20 days | 25 | 30 | 20 |
| Customers lost, all tries | 48 | 47 | 0 |

- A day without a star passed at the second try, one (chapter 2, day 7) at the third. 25 stars from days after chapter 1's day 15; the robot had spent
  its coins on cards, so chapter 2 opened after day 18; chapter 3 after chapter 2's day 11. Coins after chapters 1 / 2 / 3: $ 409 / 738 / 5,103.
- Chapter 3 at the average pace: three stars on 6 days (all in the first seven), two on 12, one on 2: 2.2 a day (2.1 on 28 December). Nobody lost.
- **The four real players of the record** (`Docs/player-data/players.json`, `first_finish_by_todays_lines`; older versions, chapters of 12 / 12 / 15 days,
  chapter 3's tips taken at 110 of 150 s): stars a day 2.33 / 1.89 / 2.38; first tries without a star 1 of 48, 5 of 36, 0 of 32; three stars 23, 14, 15.
  They are the keen ones: they sit between the average and the quick robot.
- Against the aims in section 2: typical about two stars, three not usual: yes. Good: three on most days: yes. Slow: one, sometimes none, a replay gets
  them on: yes. Chapter 2 is the hardest for everybody.
- **Watch:** nobody, robot or person, misses a star in chapter 3. Its first real days on 2026.12.28 decide whether its lines (or the 40 % for one star) go up.

### Round 6, 30 December 2026: the shop lasts longer

The owner, after a test play of the TestFlight copy (six days): "the price in shop is too low, so I was able to get one shop item every level ... The goal is we want player to be able to purchase, but
not too fast ... I want you to increase the shop item by quite a lot ... I don't want to break the game balance"; then, while it was being worked out: "raise the price in everything , first day too"; "not just
decoration, upgrades item also gets more expensive"; "if they lack moeny, they can watch ads to earn so it shouldn't block them anyway"; "if chapter 2 difficu;t, tune the patience is fine"; "we can tune each chapter seperately".
So round 2's "the old card prices stay" is over.

**The owner's own six days** (TestFlight 2026.12.29, 30 December, from the test environment's events): stars 3, 3, 3, 3, 2, 2, $ 1,393 earned, seven cards for $ 1,340 (Yoga, coffee plates, small plant, Kitchen top, second oven, rug, coffee machine). At the new prices
the same money buys four (Yoga, plates, small plant, rug: $ 1,250).

**The model says the same as the owner's play:** a good player (quick pace) owns 5.9 cards after 6 days, all twelve by day 12, chapter 2's by its day 5, chapter 3's by its day 5, and ends with about $ 9,600 unspent. Tool: `Docs/tools/balance20/shelf20.py`
(four kinds of shoppers; the store's players bought the helpful cards first, looks last).

| Coins | Was | Is |
|---|---|---|
| Yoga coach, Coffee plates, Small plant | 130, 160, 180 | 280, 300, 320 |
| Rug, Kitchen top, rail, shelf (looks) | 140, 230, 260, 300 | 350, 650, 750, 850 |
| Flower pot | 360 | 480 |
| Coffee machine, Second oven, Chef, Third oven | 260, 240, 290, 240 | 500, 500, 600, 600 |
| Cups 4, 5, 6; Bigger batch; Faster waffles | 100, 160, 220; 280; 240 | 180, 280, 380; 420; 500 |
| Extra mug, Big tray, Baking sheet; Winter dolls, Snow globe | 100, 150, 150; 140, 160 | 300, 350, 400; 650, 800 |
| Candies; one star | 90; 700 | 100 (130 until the owner's note the same morning: "make candy price to be 100 in stead of 130"); 1,000 |

Cards in all (without candies and the star): $ 4,490 -> 10,440. Doors ($ 500, $ 1,000), star shop, star lines, clocks: unchanged. **Chapter 2's patience 5 -> 5.5 s** (`Assets/Entity/Level17Data` to `Level32Data`, `orderDisplayTime`).

| Model, 150 games | Quick | Steady | Real | Slow |
|---|---|---|---|---|
| Cards after 6 / 20 / 40 days, was | 5.9 / 12 / 17 | 5.4 / 12 / 17 | 5.0 / 12 / 17 | |
| is | 3.0 / 9.0 / 17 | 3.0 / 8.1 / 16.7 | 2.3 / 6.9 / 14.9 | 6.5 after 20 |
| Every card bought on day (of 60), was -> is | 45 -> 48 | 45 -> 50 | 45 -> 59 | 45 -> never |
| Stars a day, chapter 1 | 2.81 -> 2.77 | 2.47 -> 2.36 | 1.97 -> 1.82 | 0.86 -> 0.76 |
| Chapter 2 | 2.81 -> 2.84 | 2.33 -> 2.35 | 1.54 -> 1.54 | 0.60 -> 0.53 |
| Chapter 3 | 3.00 -> 3.00 | 2.75 -> 2.75 | 2.11 -> 2.15 | 0.66 -> 0.78 |
| Days without a star, chapters 1 / 2, was | 0 / 0 % | 0 / 0 % | 0 / 9 % | 32 / 57 % |
| is | 0 / 0 % | 0 / 0 % | 2 / 8 % | 40 / 61 % |
| Doors, for one who saves from 25 stars on: chapter 2, 3 on day, was | 10, 28 | 11, 23 | 14, 29 | 23, 37 |
| is | 11, 30 | 12, 25 | 14, 34 | 20, 48 |

- **Which cards carry chapter 2** (`card_worth.py`, average pace, one card alone against none): each plant takes the days without a star from 45 to 30 %, the bigger batch to 31 %, waffles 37 %, Chef 39 %. So these went up least. Doubling everything alike gave
  the average player 15 to 17 % days without a star in chapter 2.
- **Patience tried for chapter 2:** 5.25 / 5.5 / 5.75 / 6 s: stars a day 1.52 / 1.55 / 1.60 / 1.95 at the real pace; 5.5 is today's difficulty, 6 a jump. For chapter 1's days 11 to 20, 5.5 s gives +0.01 and was left out.
- **A player who buys every card before the door** waits long for chapter 3 now (the door's $ 1,000 competes with the shelf): real pace day 56, was 30. It is their choice, the map shows the price; watch it in the player data. $ 800 for the door
  would save the savers about one day.
- **A player who buys only looks first** has a hard chapter 2 (real pace 1.1 stars a day, was 1.5). No store player has done that so far.
- **The owner's answer** (30 December, 10:23 am, `cur.shop43`): the coin video stays at 20; candies 100; "everything else looks good".
- **Checked in the editor:** all 31 coin cards say on tag, popup and button what they cost (`Docs/tools/recipes/pricetags.cs`; the oven's tag, an object of its own in the scene, was forgotten at first and found on the picture); $ 299 does not buy the $ 300 plates;
  $ 1,000 buys plates and oven and leaves $ 200; the $ 1000 tag fits.
- **A robot at the real pace** played chapters 1 and 2 with all of it (`driver_20.py p30real 1.5 0.43 3.5`, 30 December, 9:49 to 11:14 am), as the model says:
  chapter 1 37 stars in 20 days (1.85 a day; model 1.82), chapter 2 38 (1.90; model 1.54), one to three a day, no day without a star; three stars only on day 1 of each chapter, two on 31 of the 40 days.
  Chapter 2's door on the evening of day 16, chapter 3's after chapter 2's day 7. Six cards after 20 days (model 6.9), and after 40 still eight to buy: Chef, Third oven, Extra mug and all the looks but the rug: the shelf lasts.

### Round 7, 30 December 2026 (afternoon): orders of four come in slowly, chapter 1 days 4 to 7

**Why:** the store's players since 24 December, first tries, today's lines (13 to 4 players a day): average stars day 1 2.7, day 2 2.3, day 3 2.2, **day 4 2.0, day 5 1.8**, day 6 2.4, day 7 2.3, day 8 2.0. Of the eight who finished day 4 three stopped there
(7efe34 without a star, 32078a and f13eac with two) and ca851d after day 5. Two players left right after a day without a star (22087f on day 3, 7efe34 on day 4): the trigger of `Docs/plan.md` section 6 ("that day's line or patience"). Eight players are few; the model shows the same dip.
On day 4 orders go from "two or three things" to "two, three or four, every size alike", at the same clock and patience: tips fall from $ 38 to 30 (real pace), and days 4 to 7 were harder than days 8 to 12, against the owner's "the difficulty grows up gradually".

**Changed** (`DayPlan.cs` `Few4`, `Some4`; `days20.py` the same), chances of 2 : 3 : 4 things:

| Chapter 1 | Was | Is | Things an order |
|---|---|---|---|
| Days 4 and 5 | 1 : 1 : 1 | 5 : 4 : 1 | 3.0 -> 2.6 (day 3: 2.5) |
| Days 6 and 7 | 1 : 1 : 1 | 4 : 4 : 2 | 3.0 -> 2.8 |

Lines, money, patience, clock and every other day: unchanged. Sizes stay random.

| Model, 400 games a day, stars was -> is | Quick | Steady | Real | Slow |
|---|---|---|---|---|
| Day 4 | 2.2 -> 2.7 | 1.9 -> 2.4 | 1.2 -> 1.8 | 0.2 -> 0.4 |
| Day 5 | 2.5 -> 2.8 | 2.0 -> 2.5 | 1.4 -> 1.9 | 0.3 -> 0.7 |
| Day 6 | 2.5 -> 2.7 | 1.8 -> 2.0 | 1.4 -> 1.7 | 0.3 -> 0.5 |
| Day 7 | 2.5 -> 2.7 | 1.8 -> 2.0 | 1.4 -> 1.6 | 0.3 -> 0.5 |
| Chapter 1, whole game with cards (120 games) | 2.72 -> 2.77 | 2.33 -> 2.42 | 1.80 -> 1.86 | 0.64 -> 0.70 |
| Chapter 2's door on day | 10 -> 10 | 11 -> 11 | 16 -> 15 | late |

Day 4 without a star: real pace 13 -> 3 %, slow 78 -> 61 % (with cards).

- **Tried and left out:** one star at 45 % of the line instead of 55 % (fewer days without a star, but the drop from day 3 to day 4 stays); patience + 0.5 s (hardly anything), + 1 s (real pace 1.2 -> 1.7 on day 4, nothing for the slow); lower lines (the asked tips would stand still after day 3).
- **The owner's tick of 8 December** ("keep as it is", days 6 to 10 of that build) was about other lines and prices; since 27 December: "when you change things, test it out, if you want to tune it, go ahead, jsut tell me the result later". Told on card `bal40`; the owner ticked "Good, keep it" on 31 December.
- **In the game code** (20,000 draws a day in the editor): days 4 and 5 49 / 40 / 10 %, days 6 and 7 40 / 39 / 20 %, all others as before.
- **A robot at the real pace** (`driver_20.py p30soft 1.5 0.43 3.5`, 30 December, 3:11 to 3:28 pm, days 1 to 10, one run): days 4 to 7 two stars each, tips $ 38, 44, 39, 47, nobody waited in vain but one guest. The same robot this morning on the old sizes: 2, 1, 1, 1 stars, $ 33, 31, 33, 33. It was also about $ 1.50 a day luckier on the unchanged days (1 to 3, 8 to 10), so most of the difference, not all, is the change. No error in its log.
- **Not in 2026.12.30:** goes out with the release after it. **Watch:** the first ten first tries of days 4 to 7 on that version against 2.0 / 1.8 / 2.4 / 2.3, and how many of those who finish day 4 start day 6.

### Round 8, 1 January 2027 (afternoon): chapter 2's orders grow as chapter 1's do, days 2 to 7

**Why:** the two store players who reached chapter 2 since stars count by tips (US c174aa and 516e10, 26 to 29 December, 2026.12.24 and 12.25, patience 5 s), first tries, average stars day 1 to 12: 2.0, **0.0, 0.5, 0.5, 1.0**, 1.5, 1.5, 1.0, 2.5, 2.0, 1.5, 2.0. Tips on day 2: $ 22 and 22,
a line of 45. In chapter 1 they had had 2.2 and 1.6 a day. Six of the eleven days without a star since 24 December were in chapter 2, five of them on its days 2 to 4. Two players are few; the model, at today's patience of 5.5 s, shows the same step at every pace: from day 1 to day 2 an order goes from 1 or 2 things to 2, 3 or 4 alike
(1.5 -> 3.0), the line from 36 to 45, and day 2 is harder than days 3 to 7. That is against the owner's "the difficulty grows up gradually". The model knows no learning (the first cones are slow), so for real players the step is higher still.

**Changed** (`DayPlan.cs` `Two3` new, `Few4`, `Some4`; `days20.py` the same), chances of 2 : 3 : 4 things. It is chapter 1's own build-up, day for day:

| Chapter 2 | Was | Is | Things an order |
|---|---|---|---|
| Days 2 and 3 | 1 : 1 : 1 | 1 : 1 : 0 | 3.0 -> 2.5 (day 1: 1.5) |
| Days 4 and 5 | 1 : 1 : 1 | 5 : 4 : 1 | 3.0 -> 2.6 |
| Days 6 and 7 | 1 : 1 : 1 | 4 : 4 : 2 | 3.0 -> 2.8 |

Lines, money, patience, clock, day 1 and days 8 to 20: unchanged. Sizes stay random.

| Model, whole games with cards (300 games), stars was -> is | Quick | Steady | Real | Slow |
|---|---|---|---|---|
| Day 2 | 2.7 -> 2.9 | 2.2 -> 2.6 | **1.3 -> 2.0** | 0.3 -> 0.9 |
| Day 3 | 2.8 -> 3.0 | 2.4 -> 2.8 | 1.6 -> 2.1 | 0.6 -> 1.3 |
| Day 4 | 2.8 -> 2.9 | 2.4 -> 2.7 | 1.6 -> 2.0 | 0.5 -> 1.1 |
| Day 5 | 2.8 -> 2.9 | 2.3 -> 2.7 | 1.5 -> 1.9 | 0.4 -> 0.9 |
| Day 6 | 2.8 -> 2.8 | 2.3 -> 2.4 | 1.6 -> 1.8 | 0.4 -> 0.7 |
| Day 7 | 2.7 -> 2.9 | 2.2 -> 2.3 | 1.5 -> 1.7 | 0.5 -> 0.7 |
| Chapter 2 | 2.74 -> 2.79 | 2.22 -> 2.32 | 1.42 -> 1.54 | 0.54 -> 0.68 |
| Day 2 without a star | 0 -> 0 % | 2 -> 0 % | 21 -> 2 % | 72 -> 37 % |
| Chapter 3's door on day (of 60) | 31 -> 31 | 26 -> 25 | 32 -> 31 | late |

- **Real pace, days 2 to 10:** 1.3, 1.6, 1.6, 1.5, 1.6, 1.5, 1.3, 1.4, 1.4 -> 2.0, 2.1, 2.0, 1.9, 1.8, 1.7, 1.3, 1.4, 1.4: about two stars first, then slowly harder.
- **Tried and left out:** 5 : 4 : 1 from day 2 on (day 2 at the real pace 1.7, 9 % without a star, and day 3 easier than day 2); two days of it instead of four (day 5 falls back to 1.7).
- **Patience** went 5 -> 5.5 s with 2026.12.30 (Round 6); in the model that is worth 0.1 stars a day, so it does not remove the step.
- **In the game code** (20,000 draws a day in the editor): days 2 and 3 49 / 50 / 0 %, 4 and 5 50 / 39 / 10 %, 6 and 7 39 / 40 / 20 %, day 8 and later as before.
- **A robot at the real pace** (`driver_20.py j01soft2 1.5 0.43 3.5 8 9 0 1`, 1 January, 3:10 to 3:43 pm, from chapter 1 day 10 on the saved game of Round 7's robot to chapter 2 day 8, one run): days 2 to 7 tips $ 51, 41, 44, 42, 45, 53 = 3, 2, 2, 2, 2, 3 stars, nobody lost; the same robot on the old orders (`p30real`, 30 December): $ 43, 36, 43, 37, 38, 40, two stars each, five guests lost. Day 8, unchanged: $ 39, two stars (47 then). The robot makes a cone in one action, a player needs two to four taps, so it does not feel the step of day 2 as the two players did; the model counts the taps. No error, no day stuck.
- **Not in 2026.12.30:** goes out with the next release, together with Round 7. **Watch:** the first five players on chapter 2's days 2 to 7. Way back: `DayPlan.cs` Chapter2 days 2 to 7 to `Even234`, `days20.py` too.
