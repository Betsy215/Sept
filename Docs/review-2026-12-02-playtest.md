# Play test and balance, 2 December 2026

Release 2026.11.30 (build 4) code, Unity editor, game view 1320 x 2868, fresh game from the main menu (tutorial included).
Two players driven by `Docs/tools/autoplay` (run by an agent on 2 Dec; the agent stopped before writing this file, so
it was written from its saved data: `Store/review_2026-12-02/fast_table.md`, `normal_table.md`, `pt_*_days.tsv`,
`pt_*_shop.tsv`, captures in `Store/review_2026-12-02/captures/`):
- **fast** (step 0.2 s, kitchen trip 2 s, coffee pre-brewed): near-perfect play, chapter 1 all 12 days + chapter 2 all 16.
- **normal** (step 0.8 s, kitchen trip 5 s): a slower player, chapter 1 only (12 days).

**Owner, 3 Dec 2026:** reviewed all findings: "all those are fine", nothing to fix, except **too much coin** (B2), which stays on the report (card coins1203) to be worked on.

## Errors
No game exception or error in either run. The console only had the editor's network certificate warnings (Curl error
60) and one MCP bridge websocket message, both editor-side. Fast run, chapter 2 day 4: 5 customers, 1 served, 0 stars
(every other chapter 2 day 14-16 customers, 3 stars): the agent was diagnosing the driver's ice cream step when it
stopped; most likely a driver fault, not verified.

## Per day
| Day | normal: served / customers, stars, day $ | fast: served / customers, stars, day $ | items per order (fast) | patience s |
|---|---|---|---|---|
| C1 D1 | 7/8, 2, 311 | 10/10, 3, 535 | 1.5 (1-2) | 11-14 |
| C1 D2 | 7/8, 2, 386 | 10/10, 3, 597 | 2.0 (1-3) | 7 |
| C1 D3 | 7/9, 2, 513 | 11/11, 3, 853 | 2.5 (2-3) | 7 |
| C1 D4 | 6/9, 1, 611 | 11/11, 3, 1294 | 3.0 (2-4) | 7 |
| C1 D5 | 6/9, 1, 594 | 11/11, 3, 1182 | 2.9 (2-4) | 7 |
| C1 D6 | 5/9, 1, 618 | 10/10, 3, 1086 | 3.0 (2-4) | 6-9 |
| C1 D7 | 4/8, 0, 620 | 11/11, 3, 1512 | 3.1 (2-4) | 6-9 |
| C1 D8 | 4/8, 0, 582 | 11/11, 3, 1448 | 3.0 (2-4) | 4.5-6 |
| C1 D9 | 6/9, 1, 950 | 11/11, 3, 1630 | 3.2 (2-4) | 5-10 |
| C1 D10 | 5/9, 1, 838 | 11/11, 3, 1615 | 3.3 (2-4) | 6-12 |
| C1 D11 | 5/8, 1, 789 | 11/11, 3, 1476 | 3.0 (2-4) | 4-10 |
| C1 D12 | 6/9, 1, 927 | 11/11, 3, 1674 | 3.5 (2-4) | 5-10 |
| C2 D1-16 | not run | 14-16 a day, 3 stars on 12 of 16 days, $2,270-3,200 a day (D4 outlier above) | 2.6-3.5 (2-4) | 6.5-13 |

## Balance findings (numbers above; the owner decides, nothing was tuned)
- **B1 Difficulty jump, days 1 → 2 → 4.** Patience falls from 11-14 s on day 1 to 7 s on day 2 while orders grow from
  1.5 to 2 items, and to 3 items (up to 4) on day 4 at the same 7 s. The slower player goes 2 stars (days 1-3) → 1 star
  (4-6) → 0 stars (7-8). Real players (Analysis) mostly stop on day 1-2 or after a 1-2 star day 1. Ideas: day 2 at
  9-10 s and day 3 at 8 s; or orders of at most 3 items until day 6.
- **B2 Coins run out of use in chapter 2.** The fast player owned every coin card by chapter 2 day 2 (game day 14) and
  then only gathered money: $6,981 → $45,162 by chapter 2 day 16 with only the 999 star pack and candies to buy. The
  slower player had bought nearly everything by the end of chapter 1 too (Cookies last). Ideas: chapter 2 cards
  (beach decorations, upgrades) or a higher chapter 2 price tier.
  **Re-test 3 Dec 2026** (tips halved, `timeBonusMultiplier` 10 → 5; shop prices +100/+200, total $12,790; same
  driver settings, data in `Store/review_2026-12-03/`): fast player chapter 1 $14,902 → $9,781, chapter 2 $42,350 →
  $33,619, spare coins at the end of chapter 1 $5,412 → $1,441, end of chapter 2 $45,162 → $30,310; normal player
  chapter 1 $7,739 → $5,870, owns every card by chapter 2 day 6, $17,718 spare at the end of chapter 2. Tips are now
  20-33 % of the money (were 32-50 %). The fast player still owns everything by chapter 2 day 2, so chapter 2's idle
  savings remain; recommendation on the report (card bal1203): keep tips, give chapter 3 things to buy.
  **Re-test 5 Dec 2026** (beach day 1 58 s / 6 s / 1-2 items, beach days 2-16 75 s; data `Store/review_2026-12-05/`):
  beach day 1 fast 8 customers 3 stars (was 13, 2 stars), normal 9, 3 stars (was 12, 2 stars); chapter 2 earned fast
  $33,619 → $26,048, normal $24,558 → $17,689; spare at the end $30,310 → $24,139 / $17,718 → $10,548; every coin card
  owned fast beach day 2 (same), normal day 6 → day 8.
- **B3 Stars pile up.** 3 stars a day for a good player; after Yoga (15), Kitchen helper (15) and Night Light (3) by
  day 11 nothing else could be bought in this run (Table and Chef helpers stayed locked); 47 stars unspent at the end.
- **B4 Perfect play stays 3 stars almost everywhere**, so the stars measure the slower player only: the ramp in B1 is
  where the game separates players.

## Art notes (from the captures; iPad from 30 November)
- **A1** The shop header "Earned: $ 535" and the day-end card's "Earned" show the wallet, not today's earnings (open R9).
- **A2** Kitchen arranging (chapter 1 day 2): the Ready button sits over the egg basket and the basket stack.
- **A3** The chapter 1-2 shop gets almost empty once everything is bought (5 cards left at the end of chapter 1, then
  only the star pack and candies): it looks unfinished; ties to B2.
- No broken sprite, cut text or overlap found in the tutorial notes, maps, gift cards, menu book, chapter 2 tutorial.
