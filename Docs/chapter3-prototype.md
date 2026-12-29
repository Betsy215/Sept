# Chapter 3: the cookie cafe (winter cabin)

Last verified against the code: 21 December 2026, branch `worktree-recipe-flow` (test build 2026.12.21 (4), the
Christmas release). **Changed since then, and kept up to date only in `systems/08`:** twenty days (18 + 2 star days, 2026.12.28), stars by the
day's money (`DayMoney`, 24 December 2026), the demos of new cookies, the fresh day after the tutorial, the shelf clock,
two places on the holding plate. The file keeps its prototype name so links stay good; chapter 3 is a real chapter now. The
prototype's notes of 18 to 21 December are at the end (History).

## What it is

- The third chapter: twelve days, 10 main + 2 bonus (`Chapter.DaysPerChapter` = {12, 12, 12}), running day indexes
  24 to 35. `Chapter.Count` = 3 in every build, the store's too.
- Opened on the game map for 15 stars (`SessionManager.Chapter3StarPrice`), in either order with chapter 2
  (`systems/08`). Test builds have 100 extra stars (`SessionManager.TestStars`); no test button opens it.
- A chapter 3 day is played inside `GameSceneOne` by `Chapter3Proto` (class name kept from the prototype), not by the
  truck's table, `OrderSystem` or `CustomerManager`. Settings, pause card (Home, Restart), pull handle, kitchen swipe,
  hen, day-end card and shop are the game's.
- None of: waiting bars (`NoPatience` = true), candy jar, flower pots, night light, hired yoga lady, arrangement phase.
  Customers are all seven whoever is hired, in winter outfits; tips have no customer multiplier.

## A day, start to end

1. Map: the chapter 3 place, then page 2 (`StarsCh3`, `Map/bg_ch3`, `Map/title_ch3`), the day card, Play (between-days
   ad as on any day), `GameSceneOne`.
2. `LevelManager.Start`: `IsChapter3Day` (the session's current day lies in chapter 3) → `Chapter3Start`: the truck's
   foods, coffee machine, `TableLayer`, `TableDecor`, `ArrangementUI`, customers, orders and the scene canvas's `bg`
   off; `GamePhaseManager.PlayWithoutTable`; hen, pause and day-end card set up; `AnalyticsLog.DayStarted`;
   `Chapter3Proto.OpenInGame` (own canvas, camera space, sorting order -5, under the scene's canvas).
3. `BeginInGame` (second frame, when the canvas has its size): the day's guests and designs, `FixedStation` and
   `ClothFront` hidden, the hen moved onto the room's wall shelf (`ShelfX`, `ShelfTop`, `HenFoot`), creams that open
   today shine, then the cards of today's new designs ("NEW COOKIE!") and on day 4 hot cocoa ("NEW RECIPE!") through
   `RecipeCard` (keys `C3:<picture>`, `C3:cocoa`; shown while the day is not done yet), then "We're open!"
   (`DayBoard`). The trays start with one batch. **Day 1 since 26 December 2026** (owner: "Let's do the recipe tutorial
   after the other tutorials"): the first-day tutorial opens the day and uses the tree, the cookie the player knows; when
   it ends the day starts fresh (`FreshDay`) and only then come the "NEW COOKIE!" cards, the mitten's demo and "We're
   open!" (`cardsAfterTutorial` → `ShapeCard`).
4. The day lasts `DaySeconds` 110 s (27 December 2026, the owner: "ok let's do 110 seconds for chapter 3"; 150 s in the live game up to 2026.12.25; the lines of this file that say 150 describe that version). A customer walks in `SpawnGap` 10 s after the last one whenever the counter is
   free. At `DaySeconds` the day ends at once (a customer still waiting is not counted).
5. Stars: the day's tips against `DayMoney` (`StarRule.MoneyStars`: 3 at the line, 2 at 70 %, 1 at 55 %, else 0; until
   23 December 2026 the customers served against `DayGuests`).
   `LevelManager.Chapter3DayDone(stars)`: `StarProgressBar.Force`, `OnLevelCompleted` (only with a star: the
   zero-star rule), `RecordLevelStars` (the day's pay 100 / 150 / 200, up to the day's best), `DayFinished`,
   `KitchenDay.End`, the game's day-end card (Day's pay, Tips).
6. Next: the Shop (background `Chapter3/shop_bg`, chapter 3's cards usable), then the map's chapter 3 page
   (`MapScreen.EnterChapter`). Restart replays the day with the wallet put back; pause Home goes to the chapter's page.

## The play

- **Counter.** One standing customer in the middle orders 1 cookie (60 %) or 2 different ones; designs drawn from the
  open ones, today's new designs `NewDesignShare` 40 % of the time. No bar, nobody leaves unserved.
- **Baking.** The game's kitchen: a tap on an idle owned oven bakes Cookies at once (the only recipe on a chapter 3
  day), 3 s × `KitchenSpeed.Factor` (Kitchen upgrade 0.75, warm oven 0.67). The bake's end calls
  `Chapter3Proto.OvenBatch`: `CookieShop.Batch` cookies (4, or 6 with the big baking sheet) shared over the open shapes
  (2 shapes 2 + 2; 3 shapes 2 + 1 + 1, the double turning; 4 shapes one each), onto one tray per shape (up to
  `TrayCap` 6).
- **Decorating.** A tap on a tray puts a cookie on the wooden board (two places). Tools stay picked until tapped again:
  seven icing bags on the cream rack under the table (white, chocolate, red, green, blue, pink, yellow; a cream no open
  design uses is an empty stand and ignores taps) and the decorating jar (sprinkles) on the table. A tap on a board
  cookie adds the tool's step when it is the next step of an open design (`CanAdd`), else the cookie shakes with the
  wrong-item sound. The step counts at once; the bag or jar then works over the cookie (`Decorate`: flood 0.75 s,
  pipe 0.6 s, sprinkles 0.75 s; a new tap finishes it at once).
- **Serving.** A finished design, tapped with no further step in hand, flies to the oldest customer who ordered exactly
  that design; nobody did: it shakes and stays. Trash bin (cabinet, right of the rack): pick it, tap a board cookie.
- **Seats.** Served in full and a seat free: the customer walks to one of the two window-seat ends (small table in
  front, legs masked), sits in the seated picture (`Winter/Sit/<who>_rest`, scale 0.533), eats `EatSeconds` 10 s
  with the bite picture at each crunch, orders one drink, then leaves. No free seat: leaves after the counter.
  **Happy jump** (owner, 26 December 2026: "after serve is an order is fully served, there should be an reaction ... we
  can use the same the jump"): a counter order served in full shows the happy picture and two jumps (`HappyHop`,
  `HopHeight` 80, `HopSeconds` 0.6: the size of chapters 1 and 2's `Perfect_Order_Toad` clip) before the walk to the
  seat or out; the tip's receipt shows over the head, above the jump. The counter is free at once, as before, so the
  next customer may step up during the jump. At the seat there is no happy seated picture: when the seat order is
  served, three hearts float up from the head and fade (`SeatHearts`, `HeartUp`: 1.2 s each, 0.2 s apart, 170 up;
  picture `proto/seat_heart`, painted by `Store/cchapter_2026-12-26_table/heart.py`; the owner's pick of four ideas,
  26 December 2026). They are drawn in the bubble layer, so they lie over the hen and under the game's own canvas.
  **The guest's plate** on the small table (`table_plate_clean` with the ordered cookies, `table_plate` with crumbs) is
  white with two thin yellow lines on its rim since 26 December 2026 (it was all yellow for a few hours: "the yellow one looks
  weird, change it back to white, but add yellow decorations on plate ... make sure angel stays the same"; then a yellow band;
  the owner picked "Use 3, two lines" the same afternoon). The lines are painted on the white plate of 23 December in its own
  perspective and multiplied in, so shape, angle and shading stay (`Store/cchapter_2026-12-26_table/plate_white.py`; the band
  and the line with hearts lie in `white/` beside it).
- **Milk.** Glass bottle on the table, `CookieShop.Serves` (4, or 8 with the big cocoa jar); a tap serves the oldest
  milk order. The kitchen carton refills it. The paper carton behind the bottle is decoration.
- **Hot cocoa** (from day 4, `CocoaDay`; before it the seat drink is always milk). Cocoa powder jar (4 or 8 serves)
  and one red mug (two with the Extra mug). Jar tap: a spoonful into an empty mug, the spoon stirs 0.8 s, the mug is
  full. Full mug tap: serves the oldest cocoa order; an empty mug stands there again. The kitchen cocoa bag refills
  the jar (shown from day 4).
- **Money.** Counter order: `Pay.Tip` by speed against `TipSeconds` 45 s + `TipSecondsPerExtra` 25 s per further
  cookie ($ 5 / 4 / 2 / 1: `PatienceMeter.Flowers` counts four from chapter 2 on). Seat drink: $ 2 within
  `SeatTipFast` 10 s, else $ 1. Through `ScoreManager.AwardOrderCompletionBonus` into the wallet as earned; the day's
  pay at the end. **The cashier** (owner, 26 December 2026: "whenever we make money in the game, it should use the
  cashier sound that we already have"): `Chapter3Proto.Cashier` plays `AudioManager.defaultOrderDoneSound`
  (`Audio/cash.mp3`, the sound chapters 1 and 2 play in `CustomerController.OnOrderServed`) when a counter order is paid
  and when a cleaned table tips. Until then chapter 3 had only `ScoreManager`'s soft bonus sound (`chaching2` at 0.7,
  about 8 dB under the cashier) below the cookie's bite. The cookie that completes an order plays no bite; earlier
  cookies of the order keep it. The seat drink keeps its drink sound: it pays when the table is cleaned.
- **Evening.** `Chapter3Night`: dusk at 65 % of `DaySeconds`, night at 85 %, 3 s fades; `proto/room_night` over the
  room (half at dusk), the kitchen window's snow night view by `Chapter3Night.Stage`.

## Day table

Design steps: digits are creams in order (0 white, 1 chocolate, 2 red, 3 green, 4 blue, 5 pink, 6 yellow), `j` the
jar. `Designs`, `DayShapes`, `DayGuests` in `Chapter3Proto`.

| Day | New design (card) | Steps | Trays | Creams filled | Guests for 3 stars | Seat drink |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | White Christmas tree; Pink snowflake mitten | tree 06j; mitten 50 | tree, mitten | white, pink, yellow | 6 | milk |
| 2 | Gingerbread in a red dress | man 02j | + gingerbread | + red | 6 | milk |
| 3 | Green tree with lights | tree 36j | 3 | + green | 7 | milk |
| 4 | Gingerbread in overalls; hot cocoa (recipe card) | man 03j | 3 | 5 | 7 | milk or cocoa |
| 5 | Cabin with pink hearts | cabin 156 | + cabin | + chocolate | 7 | milk or cocoa |
| 6 | Striped mitten | mitten 645 | 4 | + blue (all 7) | 7 | milk or cocoa |
| 7 | Chocolate gingerbread | man 102j | 4 | 7 | 8 | milk or cocoa |
| 8 | Snowy cabin | cabin 106j | 4 | 7 | 8 | milk or cocoa |
| 9 | Cabin with heart windows | cabin 16j | 4 | 7 | 8 | milk or cocoa |
| 10 | none (all ten open) | | 4 | 7 | 8 | milk or cocoa |
| 11, 12 (bonus) | none | | 4 | 7 | 9 | milk or cocoa |

Every day is 110 s (150 s up to 2026.12.25); three stars at `DayMoney` $ 35, 40, 40, 42, 50, 50, 45, 50, 52, 52, 52, 52, 55, 55, 55 (live: $ 50, 55, 55, 60, 70, 70, 65, 70, 75, 75, 75, 75, 80, 80, 80), fitted by `Docs/tools/c3_110s.py` so that each day keeps its share of three-star plays; `MoneyForStars` 35. The bonus days show on the map once day 10 is reached. No star day in chapter 3.
`DayCreams` is not read: the rack fills by the open designs.

## Shop (`CookieShop`, in `Chapter3Proto.cs`)

Four coin cards, built by `ShopManager.EnsureCookieShopCards` (clones of the Candies card), listed only where
`Chapter.Count` >= 3, usable in chapter 3 only (locked "Chapter 3" elsewhere), bought once, kept in
`SessionData.kitchenDecor` (looks-only list, so no patience):

| Card (itemName) | Price | Effect |
| --- | --- | --- |
| Big cocoa jar (`C3ShopPot`) | $ 180 | Milk and cocoa serve 8 |
| Extra mug (`C3ShopMug`) | $ 200 | A second red mug |
| Warm oven (`C3ShopOven`) | $ 240 | Bakes × 0.67 on chapter 3 days (`KitchenSpeed.Factor`) |
| Big baking sheet (`C3ShopSheet`) | $ 300 | 6 cookies a batch |

Also usable in chapter 3: second and third oven, Kitchen upgrade (stars), kitchen decorations, the coin star. Full
table: `Docs/shop-chapters-2026-12-21.md`.

## Kitchen on a chapter 3 day

The game's `KitchenScene`. `SessionManager.IsFoodItemActive` is true for "Cookies" only while `Chapter3Proto.DayOn`,
so the truck's kitchen pieces stay hidden (coffee bags, juice, blender, choux and cake flow; the waffle machine is
chapter 2's only). `Chapter3Kitchen.Apply` (from `OvenKitchenBase.Awake`) adds the big milk carton (`bigmilk`) and,
from day 4, the cocoa bag; a tap refills the table's bottle or jar. `KitchenWindow.Winter` shows
`Chapter3/kitchen_snow_day` with `kitchen_snow_night` fading in, and hides the apple tree. `KitchenDecor` shows the
bought decorations. No kitchen arranging (no arrangement phase).

## Screen

Room `proto/room` (room 7, plum evening, window seat; the cabinet's middle post painted out), floor at 58.5 % of the
height; the table front (`proto/table`, from row 911 of 1564) is drawn again over the customers. Things stand on the
tabletop's flat top only (`TableSurface`). Back row: the trays, two left and two right. Front: the board in the middle,
decorating jar, milk bottle and paper carton at the left, cocoa jar and mug(s) at the right. Cabinet: the cream rack
(seven slots) and the trash bin. Hen on the wall shelf.

## Art and sound

- `Resources/Chapter3/proto`: room, room_night, table, rack, `bag_<cream>` (`_use` in hand; `bag_white_stand` = empty
  slot), board, tray, jar, milk_0-4, bigmilk, cocoajar_0-4, cocoabag, mug_empty / mug_mix / mug_full, spoon, cup_milk,
  bubble1-3, smalltable. Made by `Docs/tools/c3art_parts.py` and the `Store/cchapter_2026-12-21_*` scripts
  (`cream/cream_art.py`, `night/`). The project imports new PNGs as sliced sprites, so the code loads Texture2D and
  makes one whole sprite (`P`, `PC`, `Sit`).
- `Resources/Chapter3/cookies/<shape>_<steps>` (`_bare` before any step), one picture per stage, cut by
  `Store/cchapter_2026-12-21_tree/cut_stages.py`. Shapes: tree, mitten, man (gingerbread), cabin.
- Customers: `Resources/Customers/Winter/<who>_neutral|_happy` at the counter; `Winter/Sit/<who>_rest|_bite` seated
  (`Store/characters/seated_2026-12-21`; `SitRow` = the row where the thighs meet the seat).
- `Chapter3/kitchen_snow_day`, `kitchen_snow_night` (`window_view` is the fallback), `Chapter3/shop_bg`, `Map/bg_ch3`,
  `Map/title_ch3`.
- The two decorating boards (`board`, `board_big`, shop cookie `Resources/Cookies/C3ShopBoard`) were redrawn on 25 December 2026 with a
  thick hand-drawn line and no white edge (`Store/kitchen_redraw_2026-12-25/boards.py`, `shopcard.py`; old ones in its `old/`).
- Sounds `Chapter3/sfx`: squeeze, sprinkle, cookie_down, oven_done, pour, drink (`Docs/tools/c3_sounds.sh`), clean (25 December 2026). `trash` and
  `stir` have no file (stand-ins `Audio/paper_flip`, `Chapter3/sfx/sprinkle`).
- Not drawn yet (TODO): `proto/trashbin` (falls back to `IceCream/trash`), `Map/place_ch1..3`.

## Code map

| Where | What |
| --- | --- |
| `Chapter3/Chapter3Proto.cs`, class `Chapter3Proto` | The screen and the play. Numbers are public statics at the top (`DaySeconds`, `SpawnGap`, `DayShapes`, `DayGuests`, `Designs`, `CocoaDay`, `TipSeconds`, `TipSecondsPerExtra`, `SeatTipFast`, `EatSeconds`, `BatchSize`, `TrayCap`, `DrinkServes`, `NewDesignShare`). `OpenInGame`, `BeginInGame`, `BeginDay`, `Deliver`, `OvenBatch`, taps (`TapTray`, `TapTool`, `TapBoard`, `TapDrink`, `TapCocoaJar`, `TapMug`, `TapBig`, `TapOven`), `Serve`, `SitAndEat`, `EndDay`, `State()` (one line for test scripts). Statics `DayOn`, `Instance`, `CocoaOpen` |
| same file, `CookieShop` | The four shop cards and their effects (`Batch`, `Serves`, `OvenFactor`, `Owned`) |
| same file, `Chapter3TestButton` | The old main-menu test button, off (`Allowed` false) |
| `Chapter3/Chapter3Kitchen.cs` | Milk carton and cocoa bag in the kitchen |
| `Chapter3/Chapter3Night.cs` | Evening and night; `Stage` for the kitchen window |
| `LevelControl/LevelManager.cs` | `IsChapter3Day`, `Chapter3Start`, `Chapter3DayDone` |
| `Session/SessionManager.cs` | `IsChapterOpen(3)`, `Chapter3StarPrice`, `UnlockChapterWithStars`, `chapter3Claimed`, `IsFoodItemActive` (Cookies only on a chapter 3 day), `PurchaseDecor` / `IsDecorPurchased` (C3Shop cards) |
| `Food/FoodInKitchen/OvenKitchenBase.cs` | Runs `Chapter3Kitchen.Apply`; a Cookies bake on a chapter 3 day ends in `OvenBatch` |
| `Kitchen/KitchenWindow.cs` | `Winter`, `KitchenWindowNight.chapter3` |
| `Kitchen/KitchenSpeed.cs` | `Factor` × `CookieShop.OvenFactor` |
| `Utils/RecipeCard.cs` | `C3:` keys: title, name (`Chapter3Proto.DesignName`), picture (`CardPicture`) |
| `Map/MapScreen.cs` | Place 3, unlock card, `StarsCh3` |
| `Shop/ShopManager.cs` | `EnsureCookieShopCards`, `UsableChapters` |
| `Scoring/StarProgressBar.cs`, `Utils/GamePhaseManager.cs`, `Utils/CandyJar.cs` | `Force(stars)`; `PlayWithoutTable`; no jar from chapter 3 on |

## Testing without hands

The job recipes of 21 December (`c3set.cs`: chapter 3 on, days done, Play on the day card; `c3go.cs`; `c3btn.cs`;
`c3.cs`) were in the job's tmp and are not in `Docs/tools/recipes`. What they used: `Chapter3Proto.Instance.State()`,
the public taps, and `TapOven(i)`, which in the game scene bakes a batch 3 s later without the kitchen.

## Known gaps (see `Docs/TODO.md`)

- The day ends at `DaySeconds` (110 s) even with a customer at the counter or a seat.
- The "NEW COOKIE!" cards come again on every play of a day that is not done yet (no seen flag), e.g. after a
  zero-star day.
- The old test screen (`Open`, `StartCard`, its own kitchen panel on `proto/kitchen.png`) is unreachable and still in
  the code; `proto` also holds unused prototype pieces (heart, star, round and man layer sets, tableset, bigcocoa,
  cocoa_0-4, cup_cocoa, oven_done).

## History: the prototype, 18 to 21 December 2026

Kept as written; where it differs from the sections above, the sections above are the current state.

Owner, 18 December 2026: "let's prototype and build out chapter 3 in a test build so we can first test out the game play
flow ... we don't have to worry about the design for this test build. I just want to test the play."

### What it is

One self-contained test screen, `Assets/Scripts/Chapter3/Chapter3Proto.cs`, opened by the **Chapter 3 test** button on the
main menu (editor, development and TestFlight builds only: `Chapter3TestButton`, same gate as the chapter 2 test button).
It is a UI overlay on the main menu scene. It uses nothing of the real game's day: no save, no wallet, no level data, no
OrderSystem, no CustomerManager. `Chapter.Count` stays 2. Store builds never show the button.

### Look (rebuilt 20 December 2026)

Owner, 20 December: "chapter 3 serve table should use some of our previous plan - it has under the table cabin" and "the
chapter 3 design should use elements we were working on in the chapter 3 section instead of out of nowhere". So no
invented shapes: every picture is cut from the chapter 3 drafts or taken from the game by `Docs/tools/c3art_parts.py`
(`python3 Docs/tools/c3art_parts.py Assets/Resources/Chapter3/proto`, PIL only):

- Layout lines from the owner's sketch of 14 December (`Store/cchapter_2026-12-14_cookie/owner_layout_sketch.png`):
  wall to 34.5 % of the screen height, floor to 58.5 % (`FloorLine`), pink tabletop to 81 % (`ShelfLine`), the open
  cabinet below. On the tabletop: four baking trays, the serve plate, the decorating tray, kitchen button, trash can.
  In the cabinet: three icing bags, sprinkles jar, milk bottle, cocoa pot (the drinks show their serves left).
- Room, cloth and cabinet: Gemini's room of 14 December (`gem/room_empty.png`), restretched as `compose.py` does.
  Cookies in four layers (base, first cream, piped line, sprinkles; flat and tilted) from `parts/` of the same folder;
  the shapes are therefore man, heart, star, round (tree and the new ginger person wait on the owner's pick
  `cur.c3cookie4.*`). Table sets from `Docs/tools/report_page/ch3lay/set_front.png`. Milk bottle and carton from the
  artist's kitchen pieces (`Store/kitchen_decor_inventory_2026-11-29/items`). Serve plate: the owner's cookie plate.
  Order bubbles, ovens, kitchen background, paper cards and cookie buttons: the game's own.
- Not drawn: sitting customers (they stand behind their table set, which hides the legs). The decorating tray and the
  milk carton are small drafts enlarged.
- The canvas height is asked for after `Canvas.ForceUpdateCanvases()`: in the canvas's first frame the scaler has not
  run and `root.rect.height` is wrong (everything landed 20 % too high).
- The project imports new PNGs as sliced Multiple sprites, so `P()` loads the Texture2D and makes one sprite of the
  whole rect.

### The play (the owner's words and report answers `qa.c3p.*`)

- **Customers.** One standing customer in the middle of the serve table. Served in full and a table free: they sit,
  enjoy it (`EatSeconds`), order once more from the table (one thing), then leave. Two table sets. Customers walk in at a
  fixed interval (`SpawnGap`) whenever the standing spot is free. A customer whose patience ends leaves and is not
  "served in full".
- **Cookies.** Any oven (kitchen, two of them) bakes the same batch of 4 (`BatchSize`), shared over the shapes open that
  day: 2 shapes 2+2, 3 shapes 2+1+1 (the double turns), 4 shapes one each. Baked cookies appear by themselves on small
  stacked trays on the serve table, one tray per shape (up to `TrayCap`).
- **Decorating.** A tap on a tray puts a cookie on the decorating tray (seen flat, two places). Tools are picked by a tap
  and stay picked: three piping bags (white, pink, chocolate) and the sprinkles jar. A tap on a cookie with the picked
  tool does the cookie's next step: first cream, second cream (must be another colour), sprinkles. A tap on a finished
  cookie sends it to the serve plate (three places, tilted view). A tap on the plate sends it to the oldest order that
  asks for exactly that cookie (shape + both creams); a cookie nobody ordered shakes and waits. The trash can is a tool
  too: pick it, tap a cookie on the tray or the plate.
- **Drinks.** Milk bottle and cocoa jug on the table, four serves each (`DrinkServes`); a tap serves the oldest order
  that wants one; empty: tap the big one in the kitchen.
- **Day.** `GuestsPerDay` customers; stars by the game's rule (3 = all served in full, 2 = 80 %, 1 = more than half).
  The start card asks how many shapes (2, 3 or 4), since shapes will unlock along the days.

Every number is a public static at the top of the class.

### Testing it without hands

`execute_code` recipe (kept in this doc's history: job tmp `c3.cs`): `Chapter3Proto.Open(); Chapter3Proto.Instance.BeginDay(2)`,
then the public taps `TapTray(i)`, `TapTool(t)` (0-2 bags, 3 jar, 4 trash), `TapBoard(slot)`, `TapPlate(slot)`,
`TapDrink(1|2)`, `TapOven(i)`, `TapBig(1|2)`, `ShowKitchen(bool)`; `State()` returns everything on one line.

### Not in it yet (on purpose)

Real customers/orders code, the shop, money into the wallet, tutorial, sounds of its own, real art, the kitchen swipe,
more than one decoration, days and unlocks. When the play is right, the real build goes through OrderSystem and
CustomerManager (hook points are listed in memory note cchapter-indoor-cafe and `Docs/chapter3-and-secret-plan.md`).

### Changes of 20 December 2026, second batch (owner's notes before the test build)

- **Decorating board:** the wooden turning board of the 14 December layout (`parts/board.png`, enlarged by `c3art_parts.py`) replaces the metal tray; cookies lie on it in the tilted view (`CookieView(..., false, 196, BoardSlot)`).
- **Trash can:** in the cabinet under the table, right of the three icing bags (bags moved closer together); no longer on the tabletop.
- **Kitchen ovens:** on the game's own oven spots, read from `KitchenScene.unity` (`Canvas/bg/ovens/spot1`, `spot2`: the right-hand column). `oven0` is the blue oven (IMG_4464) on top, `oven1` the white one (IMG_4461) under it. Nothing stands on the left cabinet.
- **Entry from the game map (test builds):** `MapScreen.TapPlace(3)` drives the truck to chapter 3's place and calls `Chapter3Proto.Open()`; the red X returns to the map. `MapScreen.TestOpen` is true in TestFlight and development builds only (`MapScreen.OpenAllInEditor` switches it on in the editor for tests).
- **Sitting and eating customers:** first ChatGPT lineups of 20 December in `Store/characters/seated_2026-12-20` (REST = seated, BITE = one empty hand lifted; the game would draw the food into the hand). Drafts on the report (card `c3seat1220`, ticks `cur.seat1220.good` / `.words`); nothing in the game.

### Changes of 20 December 2026, third batch (in test build 2026.12.20 (1))

The owner's notes of the afternoon, each built and played by the robot recipe (`c3.cs`, updated):

- **Live decorating** ("the cream tube or the deco jar actually shows up above the cookie and doing things on the cookie"):
  `Decorate` brings the bag (`<bag>_use`) or the jar over the cookie; flood = the bag circles while the cream spreads,
  pipe = the bag follows the line, jar = it tilts and sprinkles fall (`Fall`); `FinishAnim` ends it early when the
  cookie is tapped again. Effects sit on `fxLayer`.
- **Sounds** ("find proper sound effect and apply"): `Assets/Resources/Chapter3/sfx/` cut by `Docs/tools/c3_sounds.sh`,
  whose header names the three Pixabay sources (squeeze, sprinkle, cookie on the board); oven, pour and drink are cuts of
  the game's own sounds. Played by `Sfx(...)`; a wrong tap plays the game's wrong-item sound (`Nope`). Downloads deleted.
- **Cookies** ("every cookie has two steps ... the deco is optional ... colours easier to tell"): two creams always,
  sprinkles on half (`SprinkleChance`), two cookies of one order never the same; creams white / strong pink / dark
  chocolate (`CreamColor`), sprinkles redrawn as bold rods, the piped line thicker (`c3art_parts.py`).
- **No patience** ("remove the patient system for this chapter ... fixed amount of time per day"): `NoPatience` = true,
  the day lasts `DaySeconds` (150); a customer comes `SpawnGap` (10 s) after the one before once the counter is free
  (it already did). Stars by customers served at the counter (8 = three). The start card has a tap switch back.
- **Room** ("number seven plum evening ... two small table at each end of the window"): room 7
  (`Store/cchapter_2026-12-08_room7/room7_empty.png`); the two seats are the ends of its window seat
  (`SeatLine`, `SeatPos`), a small round table (`smalltable`, cut from the set) in front of each, the guest behind a
  mask (`SeatClip`) so the table covers the legs.
- **Simpler serving** ("the place the cookies goes on serve plate and then go to serve. It's a little bit confusing ...
  people will only order drinks when they sit down"): no serve plate (`UsePlate` = false): a tap on a finished cookie
  sends it to the customer who wants it; counter orders are 1 or 2 cookies, a seated guest orders one drink.


### As a day of the game (21 December 2026, on the branch, in no build)

Owner, 21 December: "the current game play overall looks good, i want you to start building this for real, so chapter 3
should have everything our regular chapter has, pause button, setting button, and for the chichen, put it on the shelf
on the wall" and "do same for kitchen, make things align with our regular game play".

First stage: the same play, inside `GameSceneOne`.

- **Entry:** the game map's chapter 3 place (test builds: `MapScreen.TestOpen`) sets `Chapter3Proto.DayPending` and
  loads `GameSceneOne`. `LevelManager.Start` sees it and runs `Chapter3Start` instead of a regular day: the truck's
  foods, table, pots, customers and orders are switched off, the scene canvas's `bg` is hidden, the phase goes straight
  to play (`GamePhaseManager.PlayWithoutTable`), then `Chapter3Proto.OpenInGame`.
- **Screen:** `Chapter3Proto` on its own canvas (camera space, sorting order -5) under the scene's canvas, so the
  settings button, the pause button and its card (Home, Restart, close), the pull handle and the swipe to the kitchen
  are the game's own. Two table pieces made by the table's own code (`FixedStation`, `ClothFront`) are hidden one frame
  later (`BeginInGame`). `Chapter3Proto.DayOn` is true for as long as the day runs.
- **Hen:** `MoneyFlipClock` (the wallet) is moved onto the room's wall shelf (`ShelfX`, `ShelfTop`, `HenFoot`).
- **Money:** the game's rule. A served counter order tips $ 1 to $ 5 by speed (`TipSeconds` 45 s, +`TipSecondsPerExtra`
  25 s per further cookie, through `ScoreManager.AwardOrderCompletionBonus` and `Pay.Tip`); the drink at the seat $ 2
  within `SeatTipFast` (10 s), else $ 1. Tips go into the wallet as they are earned. Provisional numbers.
- **Kitchen:** the game's `KitchenScene`. On a chapter 3 day `SessionManager.IsFoodItemActive` says yes only for
  "Cookies", so the truck's foods are not shown and a tap on an owned oven bakes cookies at once (3 s, the game's time);
  the bake's end calls `Chapter3Proto.OvenBatch` (`OvenKitchenBase.OnRefill`). `Chapter3Kitchen.Apply` (run with the
  other kitchen builders) adds the big milk carton and the cocoa pot; a tap refills the table's bottle or jug.
  The kitchen window still shows the saved chapter's view (no winter view painted yet).
- **Day end:** `LevelManager.Chapter3DayDone(stars)`: the stars are forced on the star bar (`StarProgressBar.Force`),
  the day's pay (`Pay.DayPay`) goes into the wallet, the game's day-end card shows "DAY DONE!", Day's pay and Tips.
  Next and the pause card's Home lead to the game map; Restart replays the chapter 3 day and takes the day's money back.
- **Saved days (21 December 2026, owner: "build it, chapter 3 needs no candy jar"):** chapter 3 is the third entry of
  `Chapter.DaysPerChapter` (ten days, running day indexes 20 to 29). It is played only where `Chapter.Count` is 3:
  test builds set that at start (`Chapter.TestChapters`), the store game keeps 2, and `Chapter.Of` never names a
  chapter past `Count`, so the store game counts as before. `LevelManager.Start` runs `Chapter3Start` when the
  session's current day lies in chapter 3 (`IsChapter3Day`); `Chapter3DayDone` saves the day like `OnLevelComplete`
  (`OnLevelCompleted`, `RecordLevelStars`, `AnalyticsLog.DayFinished`). Restart and the day-end card are the game's.
- **Map:** chapter 3's page is `MapScreen` page 2: `StarsCh3` (Capricorn since 26 December 2026; it was the Big Dipper),
  `Resources/Map/bg_ch3` (Gemini's winter cabin at night, provisional) and `title_ch3` (made by `Docs/tools/ch3map_art.py`: the job script
  of 21 December, from chapter 2's banner). In test builds a tap on the place opens it free
  (`SessionManager.OpenChapter3ForTest`, save field `chapter3Claimed`); it has no price in stars yet.
- **Days:** `Chapter3Proto.DayShapes` (2, 2, 3, 3, 4, ...: the star cookie on day 3, the round one on day 5, each with
  a "New cookie!" card through `RecipeCard` with the name `C3:<shape>`, the first time the day is played) and
  `DayGuests` (6, 6, 7, 7, 7, 7, 8, 8, 8, 8, 9, 9 since the 21 Dec night timing test: customers to serve for three stars; the top line shows "served 3 / 6").
  `BeginDay` stops every routine of the screen, so the card runs in its own routine started after it (`ShapeCard`).
- **Kitchen window:** `KitchenWindow.Winter` shows `Resources/Chapter3/kitchen_snow_day` (snowy hills and a little
  fence, no tree: owner, 21 December 2026) with `kitchen_snow_night` fading in by `Chapter3Night.Stage`, and hides the
  apple tree (`window_view`, Gemini's pines, is only the fallback now). The waffle machine is chapter 2's only.
- **Night (21 December 2026):** `Chapter3Night` uses the other chapters' rule (timed day: dusk at 65 % of
  `DaySeconds`, night at 85 %; waiting-bar mode: dusk with two customers to go, night with the last; 3 s fades) and
  fades `proto/room_night` over the room (half at dusk, full at night). Art and scripts in
  `Store/cchapter_2026-12-21_night`.
- **No candy jar, no flower pots** in chapter 3 (the table's decor is off; nobody waits).
- **Not yet:** a shop for chapter 3 (after a day the player returns to the chapter's days), its price in stars, the
  first-day lesson, evening light. The old test screen (start card, own kitchen panel) still opens from the main
  menu's test button.
- **Test without hands:** job tmp `c3set.cs` (chapter 3 on, days done, Play on the day card), `c3go.cs` (state, pause, swipe, clock, oven, bottles, settings), `c3btn.cs`
  (Restart, Home, Next), `c3.cs ACTION=2` (the robot's taps; in the game scene `TapOven` bakes without the kitchen).
