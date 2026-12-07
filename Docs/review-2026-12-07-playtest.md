# Play test and balance, 7 December 2026

Build **2026.12.07 (0)** code (main at 7bd40bfd, submitted to Apple the same day), Unity editor, game view 1320 x 2868, fresh
game from the main menu (Day 0 tutorial included), chapter 1 (12 days, bonus days 10-12 included) and chapter 2 (beach
days 1-16). Two players driven by `Docs/tools/autoplay/driver_pt1207.py` (the 2 December driver with its logs moved to the
gitignored `Captures/pt1207/`), same settings as the 2, 3 and 5 December runs so the numbers compare:
- **fast** (time scale 1.5, 0.2 s between actions, 2 s per kitchen trip, coffee pre-brewed): a practised player.
- **normal** (time scale 1.5, 0.8 s between actions, 5 s per kitchen trip): a slower player.

Both buy coin cards in the 2 December "player" order as soon as they can pay (Juice, Rug, Grandma, Choux, Top, Chef, Cake,
Yoga, Rail, Businessman, Coffee machine, Extra cup, Shelf, Cookies, Coconut, flower pots, ovens, Two more flavours) and star
cards from their own earned stars only (Yoga lady, Kitchen upgrade, Night light). Tables: `analyze_pt1207.py`; raw data and
pictures in `Store/review_2026-12-07/` (not in git). The ad rules were checked separately on the real Map
(`Docs/tools/recipes/pt1207/ads_run.sh`).

Card names below: KDecor* = kitchen decorations, Coffee = Extra cup, CoffeeMachine = second coffee machine, IceCream = Two
more flavours, Star* = star-shop cards. Coins left = wallet after that day's shop.

## Errors and bugs

No game exception, error or warning in either run (Editor.log scanned for the whole session; only the editor's Curl
certificate warnings and MCP bridge websocket messages, both editor-side). No stuck day, every day ended by itself, the
day 3 handle lesson ran and let the day go (it held the day about 15-20 s, under its 45 s limit), the day 9 star gift, chapter 2's opening,
the bonus-day banners, the chapter 2 tutorial and flower gift, and the chapter 2 star gift all played. **Stars and coins
add up on all 56 days**: every day's stars match the star rule (3 = all, 2 = 80 % rounded, 1 = more than half) and every
wallet = coins left the day before + sale + tips + star bonus.

| Id | Severity | What |
|---|---|---|
| P1 | Low | **"Two more flavours" makes a food red the next morning.** Steps: chapter 2, a food (here the Cake) placed right of the ice cream station; buy Two more flavours (900); start the next day. The wider station now overlaps the Cake, the Cake is red and the table's Ready stays grey until the player drags it away. Seen in both runs (fast C2 D4, normal C2 D9; Cake both times). Cause: `FixedStation.PushOthersOff` (`Assets/Scripts/Utils/FixedStation.cs:164`) moves a food off the station only when its *circle* touches it; the *box* test that greys Ready (`DraggableFood.HasOverlap`) is used only when no circle-free spot exists. A food whose circle is clear but whose box overlaps stays. The player can fix it with one drag, so low; it does land on the morning after a 900-coin buy. |
| P2 | Low (known, R9 / A1) | Shop header "EARNED: $ 0" shows the wallet, not today's earnings (seen again after a 0-coin start). |

Checked and **not** bugs:
- Day 2 "Coffee overlaps Apple on arrival" (in 3 of the 4 runs since 2 December, again in today's fast run) is the driver
  ending the arranging lesson mid-carry. Re-tested by hand (`recipes/pt1207/day2_run.sh`): fresh day 2 with Juice bought,
  menu book open, closed, lesson runs and returns the station: no overlap at any point, Ready on.
- Fast run, C2 D5-D16: the Cake "overlaps Choux on arrival" every morning. The driver had moved the Cake with the centre
  test only (not the box clamp a real drag uses, `DraggableFood.cs:505`), so the start-of-day box clamp pulled it down
  onto the Choux. Not reachable with a finger.
- Star shop: the Yoga lady (15 stars) is refused until the Yoga customer card (320 coins) is owned. Works as made; the
  shop shows it locked.
- The editor holds 15 bought stars from earlier tests (stars shown = earned + 15); the drivers spend only earned stars.
- The ad rules on the real Map, 2026.12.07 code: day 4 first visit, app just opened: no ad ("first day since the app
  opened"); day 4 first visit, a day already played this launch: ad shown; day 3 first visit: no ad; replay of day 1: ad
  shown. All as intended.
- NEW GAME with a saved game shows "Start a new game? / Your saved truck will be lost." with X and tick; while the Daily
  Treats board is up the tap is ignored (as made). No overlap in the popup, shop, day 2 menu book or arranging captures.

## Per day
### Fast player

| Day | Served / customers | Stars | Sale | Tips | Star bonus | Coins earned | Bought after the day | Coins left |
|---|---|---|---|---|---|---|---|---|
| C1 D1 | 10/10 | 3 | 165 | 101 | 60 | 326 | Juice 210 | 116 |
| C1 D2 | 10/10 | 3 | 320 | 98 | 60 | 478 | KDecorRug 350 | 244 |
| C1 D3 | 12/12 | 3 | 405 | 144 | 60 | 609 | Grandma 580 | 273 |
| C1 D4 | 10/11 | 2 | 520 | 193 | 30 | 743 | Choux 800 | 216 |
| C1 D5 | 11/11 | 3 | 700 | 244 | 60 | 1004 | KDecorTop 550 | 670 |
| C1 D6 | 10/10 | 3 | 615 | 164 | 60 | 839 | Chef 700 | 809 |
| C1 D7 | 11/11 | 3 | 770 | 217 | 60 | 1047 | Cake 1000, Yoga 320, StarYoga (15 stars) | 536 |
| C1 D8 | 11/11 | 3 | 975 | 353 | 60 | 1388 | KDecorRail 650 | 1274 |
| C1 D9 | 11/11 | 3 | 740 | 305 | 60 | 1105 | Businessman 1400, CoffeeMachine 650 | 329 |
| C1 D10 | 11/11 | 3 | 780 | 301 | 60 | 1141 | Coffee 380, KDecorShelf 750, StarKitchen (15 stars) | 340 |
| C1 D11 | 11/11 | 3 | 835 | 212 | 60 | 1107 | Cookies 600, StarLight (3 stars) | 847 |
| C1 D12 | 11/11 | 3 | 765 | 251 | 60 | 1076 | Coconut 700, PotFlowers 900 | 323 |
| C2 D1 | 9/9 | 3 | 355 | 192 | 60 | 607 | PotGreen 450 | 480 |
| C2 D2 | 13/13 | 3 | 985 | 502 | 60 | 1547 | Oven 600, Oven 600 | 827 |
| C2 D3 | 12/13 | 2 | 985 | 554 | 30 | 1569 | IceCream 900 | 1496 |
| C2 D4 | 12/12 | 3 | 1010 | 475 | 60 | 1545 | - | 3041 |
| C2 D5 | 13/13 | 3 | 1070 | 569 | 60 | 1699 | - | 4740 |
| C2 D6 | 12/12 | 3 | 815 | 490 | 60 | 1365 | - | 6105 |
| C2 D7 | 13/13 | 3 | 1255 | 568 | 60 | 1883 | - | 7988 |
| C2 D8 | 13/13 | 3 | 1090 | 624 | 60 | 1774 | - | 9762 |
| C2 D9 | 12/12 | 3 | 1095 | 495 | 60 | 1650 | - | 11412 |
| C2 D10 | 13/13 | 3 | 1140 | 579 | 60 | 1779 | - | 13191 |
| C2 D11 | 13/13 | 3 | 965 | 552 | 60 | 1577 | - | 14768 |
| C2 D12 | 12/12 | 3 | 1105 | 568 | 60 | 1733 | - | 16501 |
| C2 D13 | 11/11 | 3 | 995 | 487 | 60 | 1542 | - | 18043 |
| C2 D14 | 13/13 | 3 | 1100 | 566 | 60 | 1726 | - | 19769 |
| C2 D15 | 12/12 | 3 | 1050 | 540 | 60 | 1650 | - | 21419 |
| C2 D16 | 12/12 | 3 | 970 | 567 | 60 | 1597 | - | 23016 |

### Normal player

| Day | Served / customers | Stars | Sale | Tips | Star bonus | Coins earned | Bought after the day | Coins left |
|---|---|---|---|---|---|---|---|---|
| C1 D1 | 7/8 | 2 | 155 | 69 | 30 | 254 | Juice 210 | 44 |
| C1 D2 | 8/8 | 3 | 250 | 77 | 60 | 387 | KDecorRug 350 | 81 |
| C1 D3 | 9/9 | 3 | 420 | 99 | 60 | 579 | Grandma 580 | 80 |
| C1 D4 | 6/8 | 2 | 355 | 124 | 30 | 509 | - | 589 |
| C1 D5 | 5/8 | 1 | 280 | 70 | 10 | 360 | Choux 800 | 149 |
| C1 D6 | 4/8 | 0 | 395 | 122 | 0 | 517 | KDecorTop 550 | 116 |
| C1 D7 | 3/8 | 0 | 400 | 41 | 0 | 441 | - | 557 |
| C1 D8 | 4/9 | 0 | 430 | 71 | 0 | 501 | Chef 700 | 358 |
| C1 D9 | 4/8 | 0 | 405 | 94 | 0 | 499 | - | 857 |
| C1 D10 | 4/8 | 0 | 440 | 103 | 0 | 543 | Cake 1000, Yoga 320 | 80 |
| C1 D11 | 6/9 | 1 | 480 | 100 | 10 | 590 | KDecorRail 650 | 20 |
| C1 D12 | 5/9 | 1 | 400 | 79 | 10 | 489 | - | 509 |
| C2 D1 | 7/9 | 2 | 285 | 70 | 30 | 385 | StarYoga (15 stars) | 894 |
| C2 D2 | 8/9 | 2 | 670 | 247 | 30 | 947 | Businessman 1400 | 441 |
| C2 D3 | 8/10 | 2 | 730 | 260 | 30 | 1020 | CoffeeMachine 650, KDecorShelf 750 | 61 |
| C2 D4 | 6/10 | 1 | 645 | 170 | 10 | 825 | Cookies 600 | 286 |
| C2 D5 | 6/8 | 2 | 665 | 172 | 30 | 867 | Coconut 700 | 453 |
| C2 D6 | 7/10 | 1 | 840 | 221 | 10 | 1071 | PotFlowers 900, PotGreen 450 | 174 |
| C2 D7 | 9/10 | 2 | 835 | 518 | 30 | 1383 | Oven 600, Oven 600 | 357 |
| C2 D8 | 8/9 | 2 | 710 | 383 | 30 | 1123 | IceCream 900 | 580 |
| C2 D9 | 8/10 | 2 | 1005 | 662 | 30 | 1697 | StarKitchen (15 stars) | 2277 |
| C2 D10 | 9/10 | 2 | 890 | 474 | 30 | 1394 | StarLight (3 stars) | 3671 |
| C2 D11 | 10/11 | 2 | 785 | 445 | 30 | 1260 | - | 4931 |
| C2 D12 | 9/9 | 3 | 850 | 341 | 60 | 1251 | - | 6182 |
| C2 D13 | 10/10 | 3 | 835 | 395 | 60 | 1290 | - | 7472 |
| C2 D14 | 10/11 | 2 | 865 | 408 | 30 | 1303 | - | 8775 |
| C2 D15 | 8/10 | 2 | 795 | 494 | 30 | 1319 | - | 10094 |
| C2 D16 | 8/9 | 2 | 735 | 402 | 30 | 1167 | - | 11261 |

## Totals compared with the earlier runs

| | fast 3 Dec | fast 5 Dec | **fast 7 Dec** | normal 3 Dec | normal 5 Dec | **normal 7 Dec** |
|---|---|---|---|---|---|---|
| Chapter 1 coins earned | 9,781 | 11,181 | **10,863** | 5,870 | 5,569 | **5,669** |
| Chapter 1 stars (3/2/1/0 days) | 12/0/0/0 | 11/1/0/0 | **11/1/0/0** | 1/3/7/1 | 0/3/6/3 | **2/2/3/5** |
| Chapter 2 coins earned | 33,619 | 26,048 | **25,243** | 24,558 | 17,689 | **18,302** |
| Chapter 2 stars (3/2/1/0 days) | 12/4/0/0 | 15/1/0/0 | **15/1/0/0** | 5/11/0/0 | 4/10/2/0 | **2/12/2/0** |
| Tips share, ch 1 / ch 2 | 24 / 33 % | 24 / 34 % | **24 / 33 %** | 20 / 30 % | 19 / 29 % | **19 / 31 %** |
| Every coin card owned after | C2 D2 | C2 D2 | **C2 D3** | C2 D6 | C2 D8 | **C2 D8** |
| Coins at the end of chapter 2 | 30,310 | 24,139 | **23,016** | 17,718 | 10,548 | **11,261** |
| Earned stars at the end | 80 | 82 | **82** | 53 | 46 | **45** |

The economy is the same as on 5 December (no balance change since); the spread between runs is chance in orders.

## When each card is bought (as soon as the player can pay, in the order above)

| Card (price) | fast 7 Dec | normal 7 Dec | normal 5 Dec |
|---|---|---|---|
| Juice (210) | C1 D1 | C1 D1 | C1 D1 |
| Rug (350) | C1 D2 | C1 D2 | C1 D3 |
| Grandma (580) | C1 D3 | C1 D3 | C1 D4 |
| Choux (800) | C1 D4 | C1 D5 | C1 D6 |
| Top decoration (550) | C1 D5 | C1 D6 | C1 D7 |
| Chef (700) | C1 D6 | C1 D8 | C1 D8 |
| Cake (1000) | C1 D7 | C1 D10 | C1 D10 |
| Yoga (320) | C1 D7 | C1 D10 | C1 D11 |
| Yoga lady (15 stars) | C1 D7 | C2 D1 | C2 D1 |
| Rail (650) | C1 D8 | C1 D11 | C1 D12 |
| Businessman (1400) | C1 D9 | C2 D2 | C2 D2 |
| Coffee machine (650) | C1 D9 | C2 D3 | C2 D2 |
| Extra cup (380) | C1 D10 | never (a chapter 1 card, hidden in chapter 2) | never |
| Shelf (750) | C1 D10 | C2 D3 | C2 D3 |
| Kitchen upgrade (15 stars) | C1 D10 | C2 D9 | C2 D9 |
| Night light (3 stars) | C1 D11 | C2 D10 | C2 D10 |
| Cookies (600) | C1 D11 | C2 D4 | C2 D4 |
| Coconut (700) | C1 D12 | C2 D5 | C2 D5 |
| Flower pots (900, 450) | C1 D12, C2 D1 | C2 D6 | C2 D6 |
| Ovens (600 x 2) | C2 D2 | C2 D7 | C2 D6-7 |
| Two more flavours (900) | C2 D3 | C2 D8 | C2 D8 |

Nothing-to-buy stretches: fast **13 days** (C2 D4-D16), normal **8 days** (C2 D9-D16), star shop empty for the fast player
from C1 D12 (17 days). The normal player waits at most 2 days between coin buys in chapter 1 (no buy after D4, D7, D9,
D12): no wall in chapter 1. Businessman (1400) is the biggest step and lands in chapter 2 for the normal player.

## Ads (between-days ad from day 4 since this build)

Rules (code checked on the real Map above): an ad when a day from day 4 on is started, and on every replay or Restart of any
day; none on the first day played after opening the app; at least 45 s between ads (a day is 48-75 s plus arranging, so it
never blocks between days); only when one is loaded; never with Remove Ads.

| Player by the end of day 10 | Ads seen (was, day 6 start) |
|---|---|
| Plays days 1-10 in one sitting, no replays | **7** (5) |
| Opens the app every 3 days (1-3, 4-6, 7-9, 10) | **4** (3) |
| Normal player, one sitting, replays each 0-star day once (days 6-10 here) | **12** (10) |

## Balance findings (the owner decides; nothing was changed)

- **B1 Chapter 1 days 6-10 are a wall for the slower player.** Normal player: 0 stars on five days in a row (D6-D10;
  38-50 % of customers served whole), after 3 stars on D2-D3. On 5 December the same days gave 0, 2, 0, 0, 1. Days 2-5 at
  7 s patience and 1.8-2.9 items gave 1-3 stars; days 6-10 drop to 6 s with 2.8-3.6 items. The fast player stays at 3 stars
  (B4 of 2 December). Small fixes, one of: (a) `orderDisplayTime` 6 -> 7 on Level6Data-Level8Data (days 6-8), keep 6 on
  days 9-10; (b) `maxOrderItems` 4 -> 3 on days 4-7, so the 4-item orders start on day 8. Either should lift the normal
  player to about 1 star (more than half served) on those days without touching the fast player's 3.
- **B2 Ads now start where the difficulty starts.** Day 4 is the slower player's first 2-star day and day 6 its first
  0-star day; with ads from day 4 a player who replays the hard days sees 12 ads by day 10 (was 10). Watch the day 4-7
  drop-off in Analytics over the next week before deciding. If it rises, a small change: no replay ad after a 0-star day
  (the replay is the player trying again), or ads from day 4 but only on first visits.
- **B3 Coins still idle in chapter 2** (unchanged since 3 December, card coins1203): fast player owns every coin card after
  C2 D3 and ends with $23,016 (11 stars at 2000 each would be the only use); normal after C2 D8 with $11,261. Chapter 3's
  own shop is the plan; until then one cheap step is two or three chapter 2 kitchen/beach decorations at 1500-3000.
- **B4 Star shop runs dry.** Fast player: all three star cards by C1 D11, then 51 of its own stars unspent at the end; normal: 14
  unspent. Chef (20) and Dining table (25) are still "Coming soon". Opening one of them (or a chapter 3 star card) gives
  the stars a use.
- **B5 Chapter 2 has no ramp.** Days 2-16 share the same day data (75 s, a customer every 5 s, 2-4 items, same patience);
  the normal player gets 2 stars on 12 of 16 days, the fast 3 stars on 15 of 16. Beach day 1 (58 s, 6 s gap, 1-2 items) is
  easy as meant (fast 9/9, normal 7/9 = 2 stars). If the owner wants a curve: patience 5 -> 4.5 on days 12-16 only.
- **B6 Extra cup is a chapter 1-only card.** The normal player could not pay Coffee machine + Extra cup in chapter 1 and
  then never saw Extra cup again (hidden in chapter 2, both runs). Harmless (coffee is a chapter 1 food), but a slower
  player finishes chapter 1 without it.
