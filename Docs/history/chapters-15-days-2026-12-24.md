# Chapters of 15 days: the design (24 December 2026)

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

### Chapter 1, the truck

| Day | New, or special | Items | Length, gap, patience | 3 / 2 / 1 stars | First try 3 stars: quick, typical, steady | No star: slow |
|---|---|---|---|---|---|---|
| 1 | Apple, bread, coffee | 1 to 3 | 48 s, 4 s, 7 s | $39 / $30 / $20 | 99, 96, 96 % | 0 % |
| 2 | Juice | 2 to 3 | 48 s, 4 s, 7 s | $33 / $25 / $16 | 96, 87, 57 % | 4 % |
| 3 | Candies (gift) | 2 to 3 | 58 s, 4 s, 7 s | $41 / $31 / $20 | 96, 83, 39 % | 8 % |
| 4 | Grandma | 2 to 3 | 58 s, 4 s, 7 s | $44 / $34 / $23 | 86, 60, 40 % | 22 % |
| 5 | **Breakfast rush** (small orders, guests 1 s faster) | 1 to 2 | 58 s, 3 s, 7 s | $57 / $44 / $34 | 88, 56, 38 % | 12 % |
| 6 | Choux | 2 to 4 | 58 s, 4 s, 7 s | $44 / $34 / $26 | 92, 66, 47 % | 54 % |
| 7 | **Coffee morning** (coffee twice as often) | 2 to 3 | 58 s, 4 s, 7 s | $47 / $36 / $28 | 76, 58, 59 % | 46 % |
| 8 | Businessman | 2 to 4 | 58 s, 4 s, 6 s | $47 / $37 / $28 | 82, 38, 6 % | 61 % |
| 9 | **Big orders** (first day of 3 to 4) | 3 to 4 | 65 s, 4 s, 7 s | $45 / $36 / $30 | 86, 56, 56 % | 94 % |
| 10 | Cake | 2 to 4 | 65 s, 4 s, 6 s | $57 / $46 / $38 | 90, 32, 5 % | 78 % |
| 11 |  | 3 to 4 | 65 s, 4 s, 6 s | $52 / $42 / $35 | 97, 50, 14 % | 89 % |
| 12 | Gift star; chapter 2 for stars; **Star day** | 3 to 4 | 65 s, 4 s, 6 s | $54 / $44 / $36 | 93, 48, 20 % | 91 % |
| 13 b | **Rush hour** (small orders, very quick) | 1 to 2 | 70 s, 3 s, 5 s | $79 / $66 / $58 | 38, 29, 14 % | 30 % |
| 14 b | **Family day** (every order has 4) | 4 | 75 s, 4 s, 7 s | $59 / $48 / $43 | 84, 23, 6 % | 100 % |
| 15 b | **The big day** (the longest day) | 3 to 4 | 90 s, 4 s, 5 s | $66 / $55 / $48 | 97, 22, 6 % | 100 % |

### Chapter 2, the beach: a softer slope, it is hard already (ice cream is many taps)

| Day | New, or special | Items | Length, gap, patience | 3 / 2 / 1 stars | First try 3 stars: quick, typical, steady | No star: slow |
|---|---|---|---|---|---|---|
| 1 | Ice cream, 2 flavours | 1 to 2 | 58 s, 6 s, 5 s | $34 / $25 / $15 | 96, 97, 94 % | 0 % |
| 2 |  | 2 to 3 | 65 s, 5 s, 5 s | $31 / $23 / $14 | 99, 92, 92 % | 0 % |
| 3 | Coconut | 2 to 3 | 70 s, 5 s, 5 s | $41 / $31 / $20 | 96, 88, 73 % | 2 % |
| 4 | **Beach rush** (small orders, quick) | 1 to 2 | 65 s, 4 s, 5 s | $51 / $39 / $26 | 86, 70, 56 % | 0 % |
| 5 | **Ice cream day** (ice cream three times as often) | 2 to 3 | 75 s, 5 s, 5 s | $35 / $27 / $20 | 93, 80, 60 % | 9 % |
| 6 | Cookies | 2 to 4 | 75 s, 5 s, 5 s | $46 / $35 / $27 | 94, 72, 66 % | 7 % |
| 7 |  | 2 to 4 | 75 s, 5 s, 5 s | $48 / $37 / $28 | 86, 65, 59 % | 6 % |
| 8 | Big ice cream station | 2 to 3 | 75 s, 5 s, 5 s | $55 / $43 / $33 | 87, 67, 72 % | 2 % |
| 9 | Gift star; chapter 3 for stars; **Star day** | 2 to 4 | 75 s, 5 s, 5 s | $52 / $41 / $35 | 86, 47, 49 % | 18 % |
| 10 | **Picnic day** (first day of 3 to 4) | 3 to 4 | 75 s, 5 s, 5 s | $47 / $37 / $31 | 97, 38, 63 % | 22 % |
| 11 |  | 2 to 4 | 75 s, 5 s, 5 s | $52 / $42 / $31 | 82, 36, 20 % | 24 % |
| 12 |  | 3 to 4 | 80 s, 5 s, 5 s | $54 / $44 / $36 | 90, 22, 34 % | 36 % |
| 13 b | **Heat wave** (small orders, short patience) | 1 to 2 | 75 s, 4 s, 4.5 s | $72 / $60 / $53 | 81, 45, 31 % | 6 % |
| 14 b | **Beach party** (every order has 4) | 4 | 85 s, 5 s, 5 s | $60 / $48 / $41 | 68, 6, 0 % | 98 % |
| 15 b | **Sunset** (the longest day) | 3 to 4 | 100 s, 5 s, 4.5 s | $68 / $55 / $49 | 88, 12, 4 % | 96 % |

### Chapter 3, the cabin: nobody leaves, so the cookies in an order do it

| Day | New, or special | Cookies | Length, gap, patience | 3 / 2 / 1 stars | First try 3 stars: quick, typical, steady | No star: slow |
|---|---|---|---|---|---|---|
| 1 | Green tree, snowflake mitten | 20 % two | 150 s, 10 s, none | $66 / $48 / $30 | 100, 100, 95 % | 0 % |
| 2 | Red dress gingerbread | 30 % two | 150 s, 10 s, none | $78 / $57 / $35 | 100, 100, 62 % | 4 % |
| 3 | White tree | 40 % two | 150 s, 10 s, none | $86 / $63 / $39 | 100, 100, 26 % | 6 % |
| 4 | Green overalls; cocoa | 40 % two | 150 s, 10 s, none; cocoa 60 % | $94 / $68 / $42 | 100, 98, 4 % | 44 % |
| 5 | Round-window cabin | 40 % two | 150 s, 10 s, none | $100 / $73 / $46 | 100, 94, 20 % | 43 % |
| 6 | **Quick bites** (mostly one cookie, guests faster) | 20 % two | 150 s, 8 s, none | $116 / $85 / $53 | 100, 88, 0 % | 74 % |
| 7 | Striped mitten | 40 % two | 150 s, 10 s, none | $101 / $74 / $47 | 100, 78, 0 % | 80 % |
| 8 |  | 50 % two | 150 s, 10 s, none | $108 / $80 / $51 | 100, 73, 0 % | 84 % |
| 9 | Chocolate gingerbread; **Cocoa night** (only cocoa at the tables) | 50 % two | 150 s, 10 s, none; cocoa 100 % | $112 / $83 / $54 | 100, 71, 0 % | 90 % |
| 10 |  | 60 % two | 150 s, 10 s, none | $109 / $81 / $53 | 100, 52, 0 % | 82 % |
| 11 | Snowy cabin | 50 % two, 10 % three | 150 s, 10 s, none | $105 / $79 / $52 | 100, 55, 0 % | 82 % |
| 12 |  | 50 % two, 20 % three | 150 s, 10 s, none | $103 / $78 / $52 | 100, 26, 0 % | 89 % |
| 13 b | **Full house** (one cookie, a guest every 7 s) | 10 % two | 150 s, 7 s, none | $123 / $94 / $64 | 100, 45, 0 % | 70 % |
| 14 b | **Gift boxes** (4 in 10 orders have 3 cookies) | 40 % two, 40 % three | 150 s, 10 s, none | $95 / $73 / $50 | 100, 21, 0 % | 95 % |
| 15 b | **Christmas Eve** (3 in 10 orders have 3 cookies) | 50 % two, 30 % three | 150 s, 9 s, none; cocoa 70 % | $102 / $79 / $55 | 100, 11, 0 % | 94 % |

b = bonus day. Chapter 2's patience is with four flowers (a third more on top). Star day of chapter 1: day 12 (now 10), of chapter 2: day 9
(now 8); bonus days show once the last main day is reached. Two stars lie half way between one and three. One star asks 50 % of the
three-star line on day 1 (45 % in chapters 2 and 3), rising to about 72 % (chapters 1 and 2) and 54 % (chapter 3) at the end; now 55 % on every day.

**Never stuck for good:** after a day without a star the one-star line drops by 20 % of itself, again after each more, down to 40 % at the
lowest; back to normal once the day is done. The slow player then needs at most five tries, but still plays about 30 days
again over the whole game; no real player so far is that slow. If one shows up in the analysis, lower the one-star shares (`one15.py`) first.

## 4. Shop

| Card | Opens with chapter | Now | Plan | Quick, typical, steady, slow buy it on (chapter.day) |
|---|---|---|---|---|
| Yoga coach | 1 | $130 | $130 | 1.1, 1.1, 1.1, 1.1 |
| Kitchen rug | 1 | $140 | $140 | 1.2, 1.2, 1.2, 1.2 |
| Coffee plates | 1 | $160 | $160 | 1.2, 1.2, 1.2, 1.3 |
| Green plant | 1 | $180 | $200 | 1.3, 1.3, 1.3, 1.5 |
| Bigger bread basket (6, not 4) | 1 | new | $220 | 1.4, 1.4, 1.4, 1.6 |
| Bigger apple basket (6, not 4) | 1 | new | $250 | 1.5, 1.5, 1.5, 1.8 |
| Second oven | 1 | $240 | $300 | 1.6, 1.6, 1.7, 1.10 |
| Kitchen counter top | 1 | $230 | $330 | 1.7, 1.8, 1.8, 1.12 |
| Coffee machine | 1 | $260 | $360 | 1.9, 1.9, 1.10, 1.14 |
| Bigger juice jug (8 glasses, not 4) | 1 | new | $400 | 1.10, 1.11, 1.12, 2.6 |
| Chef | 1 | $290 | $450 | 1.12, 1.13, 1.14, 2.11 |
| Bigger coconut tray (6, not 4) | 2 | new | $300 | 1.15, 2.1, 2.1, 2.1 |
| Kitchen rail | 2 | $260 | $360 | 1.15, 2.1, 2.2, 2.3 |
| Bigger choux tray (6, not 4) | 2 | new | $380 | 2.1, 2.2, 2.3, 2.4 |
| Deeper ice cream wells (6 scoops, not 4) | 2 | new | $400 | 2.3, 2.4, 2.5, 2.8 |
| Third oven | 2 | $240 | $450 | 2.5, 2.6, 2.7, 2.13 |
| Kitchen shelf | 2 | $300 | $500 | 2.6, 2.8, 2.9, 3.15 |
| Double waffle plate (4 bowls a bake, not 2) | 2 | new | $600 | 2.9, 2.10, 2.12, not in one run |
| Flower plant | 2 | $360 | $650 | 2.11, 2.13, 2.15, not in one run |
| Big decorating tray | 3 | $150 | $180 | 3.1, 3.1, 3.1, 3.1 |
| Extra mug | 3 | $100 | $150 | 3.1, 3.1, 3.1, 3.1 |
| Big baking sheet | 3 | $150 | $250 | 3.1, 3.1, 3.2, 3.4 |
| Cabin decoration 1 | 3 | new | $200 | 3.1, 3.1, 3.1, 3.2 |
| Cabin decoration 2 | 3 | new | $250 | 3.1, 3.2, 3.3, 3.5 |
| Cabin decoration 3 | 3 | new | $300 | 3.1, 3.3, 3.5, 3.7 |
| Cabin decoration 4 | 3 | new | $350 | 3.2, 3.4, 3.6, 3.9 |
| Cabin decoration 5 | 3 | new | $400 | 3.4, 3.5, 3.7, 3.11 |
| Cabin decoration 6 | 3 | new | $450 | 3.5, 3.7, 3.10, 3.14 |
| Cabin decoration 7 | 3 | new | $500 | 3.7, 3.8, 3.12, not in one run |
| Cabin decoration 8 | 3 | new | $550 | 3.8, 3.10, 3.14, not in one run |
| Cabin decoration 9 | 3 | new | $600 | 3.10, 3.12, not in one run, not in one run |

Star prices: chapter 2 and chapter 3 20 each (15), Yoga lady 20 (15), Kitchen upgrade 20 (15), Dining table 15 (12), Night light 5 (3).
Unchanged: tips, a day's pay ($100 / 150 / 200), candies, the coin star, the coin ad.

What the new upgrades are worth on a late day (steady player): both baskets +$1 to 2, juice jug +$1 to 2, double waffle plate +$4, choux
tray, coconut tray and deeper wells about +$1.5 each; all of chapter 2's together +$12. The biggest is still a second plant.

## 5. Money

| Coins left at the end of | Chapter 1 | Chapter 2 | Chapter 3 |
|---|---|---|---|
| 15 days at today's prices, quick | $1,278 | $4,996 | $9,285 |
| The plan, quick | $301 | $1,114 | $1,827 |
| 15 days at today's prices, typical | $891 | $4,273 | $8,193 |
| The plan, typical | $591 | $602 | $980 |
| 15 days at today's prices, steady | $462 | $3,549 | $6,510 |
| The plan, steady | $333 | $318 | $296 |
| 15 days at today's prices, slow | $194 | $2,504 | $4,915 |
| The plan, slow | $214 | $264 | $230 |

At today's prices everything is bought by the end of chapter 1. With the plan but without the nine cabin decorations the typical player ends
with about $4,600; with the plan but without the seven new upgrades with about $2,700 left at the end of chapter 2 (the decorations then
take it). So the prices, the upgrades and the decorations belong together.

| Whole game | Stars (of 45 a chapter) | Days played again, by chapter | Most tries for one day | Earned |
|---|---|---|---|---|
| fast | 45 / 45 / 45 | 0.8 / 0 / 0 | 5 | $13,007 |
| quick | 44 / 44 / 45 | 0.9 / 0.7 / 0 | 4 | $12,587 |
| typical | 39 / 39 / 41 | 2.7 / 2.6 / 1.7 | 6 | $11,737 |
| steady | 34 / 37 / 28 | 2.0 / 1.4 / 2.3 | 6 | $10,254 |
| slow | 18 / 27 / 15 | 12.0 / 4.6 / 13.1 | 5 | $8,062 |

Played time of the days alone: chapter 1 16 minutes (now 11), chapter 2 19 (now 15), chapter 3 38 (the same).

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

## 7. The robots in the real game

| Robot | Days played | Tips a day | Model | 3 stars | 2 | 1 | Tries without a star | Coins at the end |
|---|---|---|---|---|---|---|---|---|
| Typical, chapter 1 | 15 | $ 50 | $ 52 | 6 | 9 | 0 | 0 | $ 354 |
| Typical, chapter 2 | 15 | $ 55 | $ 52 | 12 | 3 | 0 | 0 | $ 839 |
| Typical, chapter 3 | 15 | $ 105 | $ 95 | 10 | 5 | 0 | 0 | $ 4,127 |
| Slow, chapter 1 | 29 | $ 28 | $ 27 | 0 | 1 | 14 | 14 | $ 278 |
| Slow, chapter 2 | 17 | $ 43 | $ 37 | 4 | 6 | 5 | 2 | $ 426 |
| Slow, chapter 3 | 32 | $ 46 | $ 43 | 0 | 0 | 15 | 17 | $ 1,755 |

- Played on the final star lines, with every upgrade paid for. Both robots finished all 45 days without an error. Typical: 118 of 135 stars (the calculation said 119), no day played again. Slow: 60.
- The slow robot had 33 tries without a star and never needed more than 4 for one day, so nobody gets stuck. 17 of them are in chapter 3, mostly from day 8 on.
- My pick if you build it: from day 8 on, chapter 3's one-star line $ 6 lower. The same days would then give the slow robot about 8 tries without a star there, not 17.
- An earlier run on 24 December, before the lines were final, had a typical and a steady player: 120 and 103 of 135 stars.

Day by day:

```
Typical  1.01                tips $ 30  line [39, 30, 20]  stars 2
Typical  1.02                tips $ 39  line [33, 25, 16]  stars 3
Typical  1.03                tips $ 47  line [41, 31, 20]  stars 3
Typical  1.04                tips $ 44  line [44, 34, 23]  stars 3
Typical  1.05 Breakfast rush tips $ 53  line [57, 44, 34]  stars 2
Typical  1.06                tips $ 49  line [44, 34, 26]  stars 3
Typical  1.07 Coffee morning tips $ 51  line [47, 36, 28]  stars 3
Typical  1.08                tips $ 46  line [47, 37, 28]  stars 2
Typical  1.09 Big orders     tips $ 49  line [45, 36, 30]  stars 3
Typical  1.10                tips $ 54  line [57, 46, 38]  stars 2
Typical  1.11                tips $ 43  line [52, 42, 35]  stars 2
Typical  1.12 Star day       tips $ 47  line [54, 44, 36]  stars 2
Typical  1.13 Rush hour      tips $ 75  line [79, 66, 58]  stars 2
Typical  1.14 Family day     tips $ 54  line [59, 48, 43]  stars 2
Typical  1.15 The big day    tips $ 63  line [66, 55, 48]  stars 2
Typical  2.01                tips $ 46  line [34, 25, 15]  stars 3
Typical  2.02                tips $ 50  line [31, 23, 14]  stars 3
Typical  2.03                tips $ 42  line [41, 31, 20]  stars 3
Typical  2.04 Beach rush     tips $ 61  line [51, 39, 26]  stars 3
Typical  2.05 Ice cream day  tips $ 48  line [35, 27, 20]  stars 3
Typical  2.06                tips $ 52  line [46, 35, 27]  stars 3
Typical  2.07                tips $ 50  line [48, 37, 28]  stars 3
Typical  2.08                tips $ 58  line [55, 43, 33]  stars 3
Typical  2.09 Star day       tips $ 63  line [52, 41, 35]  stars 3
Typical  2.10 Picnic day     tips $ 52  line [47, 37, 31]  stars 3
Typical  2.11                tips $ 57  line [52, 42, 31]  stars 3
Typical  2.12                tips $ 50  line [54, 44, 36]  stars 2
Typical  2.13 Heat wave      tips $ 70  line [72, 60, 53]  stars 2
Typical  2.14 Beach party    tips $ 55  line [60, 48, 41]  stars 2
Typical  2.15 Sunset         tips $ 71  line [68, 55, 49]  stars 3
Typical  3.01                tips $ 95  line [66, 48, 30]  stars 3
Typical  3.02                tips $108  line [78, 57, 35]  stars 3
Typical  3.03                tips $109  line [86, 63, 39]  stars 3
Typical  3.04                tips $102  line [94, 68, 42]  stars 3
Typical  3.05                tips $121  line [100, 73, 46]  stars 3
Typical  3.06 Quick bites    tips $131  line [116, 85, 53]  stars 3
Typical  3.07                tips $113  line [101, 74, 47]  stars 3
Typical  3.08                tips $ 99  line [108, 80, 51]  stars 2
Typical  3.09 Cocoa night    tips $ 84  line [112, 83, 54]  stars 2
Typical  3.10                tips $ 92  line [109, 81, 53]  stars 2
Typical  3.11                tips $106  line [105, 79, 52]  stars 3
Typical  3.12                tips $104  line [103, 78, 52]  stars 3
Typical  3.13 Full house     tips $137  line [123, 94, 64]  stars 3
Typical  3.14 Gift boxes     tips $ 77  line [95, 73, 50]  stars 2
Typical  3.15 Christmas Eve  tips $ 90  line [102, 79, 55]  stars 2
Slow     1.01                tips $ 25  line [39, 30, 20]  stars 1
Slow     1.02                tips $ 15  line [33, 25, 16]  stars 0
Slow     1.02                tips $ 23  line [33, 25, 16]  stars 1
Slow     1.03                tips $ 16  line [41, 31, 20]  stars 0
Slow     1.03                tips $ 22  line [41, 31, 20]  stars 1
Slow     1.04                tips $ 20  line [44, 34, 23]  stars 0
Slow     1.04                tips $ 22  line [44, 34, 23]  stars 1
Slow     1.05 Breakfast rush tips $ 41  line [57, 44, 34]  stars 1
Slow     1.06                tips $ 25  line [44, 34, 26]  stars 0
Slow     1.06                tips $ 28  line [44, 34, 26]  stars 1
Slow     1.07 Coffee morning tips $ 28  line [47, 36, 28]  stars 1
Slow     1.08                tips $ 26  line [47, 37, 28]  stars 0
Slow     1.08                tips $ 30  line [47, 37, 28]  stars 1
Slow     1.09 Big orders     tips $ 22  line [45, 36, 30]  stars 0
Slow     1.09 Big orders     tips $ 25  line [45, 36, 30]  stars 1
Slow     1.10                tips $ 28  line [57, 46, 38]  stars 0
Slow     1.10                tips $ 35  line [57, 46, 38]  stars 1
Slow     1.11                tips $ 30  line [52, 42, 35]  stars 0
Slow     1.11                tips $ 15  line [52, 42, 35]  stars 0
Slow     1.11                tips $ 21  line [52, 42, 35]  stars 1
Slow     1.12 Star day       tips $ 30  line [54, 44, 36]  stars 0
Slow     1.12 Star day       tips $ 40  line [54, 44, 36]  stars 1
Slow     1.13 Rush hour      tips $ 60  line [79, 66, 58]  stars 1
Slow     1.14 Family day     tips $ 25  line [59, 48, 43]  stars 0
Slow     1.14 Family day     tips $ 17  line [59, 48, 43]  stars 0
Slow     1.14 Family day     tips $ 22  line [59, 48, 43]  stars 0
Slow     1.14 Family day     tips $ 28  line [59, 48, 43]  stars 1
Slow     1.15 The big day    tips $ 44  line [66, 55, 48]  stars 0
Slow     1.15 The big day    tips $ 55  line [66, 55, 48]  stars 2
Slow     2.01                tips $ 41  line [34, 25, 15]  stars 3
Slow     2.02                tips $ 39  line [31, 23, 14]  stars 3
Slow     2.03                tips $ 40  line [41, 31, 20]  stars 2
Slow     2.04 Beach rush     tips $ 53  line [51, 39, 26]  stars 3
Slow     2.05 Ice cream day  tips $ 30  line [35, 27, 20]  stars 2
Slow     2.06                tips $ 44  line [46, 35, 27]  stars 2
Slow     2.07                tips $ 46  line [48, 37, 28]  stars 2
Slow     2.08                tips $ 56  line [55, 43, 33]  stars 3
Slow     2.09 Star day       tips $ 35  line [52, 41, 35]  stars 1
Slow     2.10 Picnic day     tips $ 44  line [47, 37, 31]  stars 2
Slow     2.11                tips $ 40  line [52, 42, 31]  stars 1
Slow     2.12                tips $ 46  line [54, 44, 36]  stars 2
Slow     2.13 Heat wave      tips $ 43  line [72, 60, 53]  stars 0
Slow     2.13 Heat wave      tips $ 49  line [72, 60, 53]  stars 1
Slow     2.14 Beach party    tips $ 46  line [60, 48, 41]  stars 1
Slow     2.15 Sunset         tips $ 42  line [68, 55, 49]  stars 0
Slow     2.15 Sunset         tips $ 44  line [68, 55, 49]  stars 1
Slow     3.01                tips $ 43  line [66, 48, 30]  stars 1
Slow     3.02                tips $ 47  line [78, 57, 35]  stars 1
Slow     3.03                tips $ 36  line [86, 63, 39]  stars 0
Slow     3.03                tips $ 45  line [86, 63, 39]  stars 1
Slow     3.04                tips $ 65  line [94, 68, 42]  stars 1
Slow     3.05                tips $ 55  line [100, 73, 46]  stars 1
Slow     3.06 Quick bites    tips $ 47  line [116, 85, 53]  stars 0
Slow     3.06 Quick bites    tips $ 60  line [116, 85, 53]  stars 1
Slow     3.07                tips $ 61  line [101, 74, 47]  stars 1
Slow     3.08                tips $ 47  line [108, 80, 51]  stars 0
Slow     3.08                tips $ 47  line [108, 80, 51]  stars 1
Slow     3.09 Cocoa night    tips $ 44  line [112, 83, 54]  stars 0
Slow     3.09 Cocoa night    tips $ 59  line [112, 83, 54]  stars 1
Slow     3.10                tips $ 50  line [109, 81, 53]  stars 0
Slow     3.10                tips $ 40  line [109, 81, 53]  stars 0
Slow     3.10                tips $ 45  line [109, 81, 53]  stars 1
Slow     3.11                tips $ 48  line [105, 79, 52]  stars 0
Slow     3.11                tips $ 35  line [105, 79, 52]  stars 0
Slow     3.11                tips $ 48  line [105, 79, 52]  stars 1
Slow     3.12                tips $ 47  line [103, 78, 52]  stars 0
Slow     3.12                tips $ 37  line [103, 78, 52]  stars 0
Slow     3.12                tips $ 40  line [103, 78, 52]  stars 1
Slow     3.13 Full house     tips $ 48  line [123, 94, 64]  stars 0
Slow     3.13 Full house     tips $ 42  line [123, 94, 64]  stars 0
Slow     3.13 Full house     tips $ 60  line [123, 94, 64]  stars 1
Slow     3.14 Gift boxes     tips $ 39  line [95, 73, 50]  stars 0
Slow     3.14 Gift boxes     tips $ 36  line [95, 73, 50]  stars 0
Slow     3.14 Gift boxes     tips $ 42  line [95, 73, 50]  stars 1
Slow     3.15 Christmas Eve  tips $ 39  line [102, 79, 55]  stars 0
Slow     3.15 Christmas Eve  tips $ 28  line [102, 79, 55]  stars 0
Slow     3.15 Christmas Eve  tips $ 32  line [102, 79, 55]  stars 0
Slow     3.15 Christmas Eve  tips $ 47  line [102, 79, 55]  stars 1
```

## 8. Tools

`Docs/tools/chapters15/`: `plan15.py` (plan, shop, solver, whole game), `tablesim.py`, `c3x.py`, `cards.py` (what an upgrade is worth), `today_shop.py`,
`collect.py` (final.json), `correct15.py`, `solve3.py`, `final_lines.py`, `one15.py` (the corrections after the robots, in that order), `paid15.py`, `robot15.py` / `robot15b.py` + `robot_notes2.py` (the robots' table, first and second run), `page15.py` (the page's section), `paper15.py` (this file), `patch15.py` + `mkdrivers.py` + `chain15.sh` (a throwaway copy
of the game with the plan, and its robots), `cmp15.py`, `cmp15c3.py` (robot against model). Change a day in `plan15.py`, run `plan15.py`, `collect.py`,
`page15.py`, `paper15.py`.
