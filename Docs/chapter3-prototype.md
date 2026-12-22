# Chapter 3 play prototype (test builds only)

Owner, 18 December 2026: "let's prototype and build out chapter 3 in a test build so we can first test out the game play
flow ... we don't have to worry about the design for this test build. I just want to test the play."

## What it is

One self-contained test screen, `Assets/Scripts/Chapter3/Chapter3Proto.cs`, opened by the **Chapter 3 test** button on the
main menu (editor, development and TestFlight builds only: `Chapter3TestButton`, same gate as the chapter 2 test button).
It is a UI overlay on the main menu scene. It uses nothing of the real game's day: no save, no wallet, no level data, no
OrderSystem, no CustomerManager. `Chapter.Count` stays 2. Store builds never show the button.

## Look (rebuilt 20 December 2026)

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

## The play (the owner's words and report answers `qa.c3p.*`)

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

## Testing it without hands

`execute_code` recipe (kept in this doc's history: job tmp `c3.cs`): `Chapter3Proto.Open(); Chapter3Proto.Instance.BeginDay(2)`,
then the public taps `TapTray(i)`, `TapTool(t)` (0-2 bags, 3 jar, 4 trash), `TapBoard(slot)`, `TapPlate(slot)`,
`TapDrink(1|2)`, `TapOven(i)`, `TapBig(1|2)`, `ShowKitchen(bool)`; `State()` returns everything on one line.

## Not in it yet (on purpose)

Real customers/orders code, the shop, money into the wallet, tutorial, sounds of its own, real art, the kitchen swipe,
more than one decoration, days and unlocks. When the play is right, the real build goes through OrderSystem and
CustomerManager (hook points are listed in memory note cchapter-indoor-cafe and `Docs/chapter3-and-secret-plan.md`).

## Changes of 20 December 2026, second batch (owner's notes before the test build)

- **Decorating board:** the wooden turning board of the 14 December layout (`parts/board.png`, enlarged by `c3art_parts.py`) replaces the metal tray; cookies lie on it in the tilted view (`CookieView(..., false, 196, BoardSlot)`).
- **Trash can:** in the cabinet under the table, right of the three icing bags (bags moved closer together); no longer on the tabletop.
- **Kitchen ovens:** on the game's own oven spots, read from `KitchenScene.unity` (`Canvas/bg/ovens/spot1`, `spot2`: the right-hand column). `oven0` is the blue oven (IMG_4464) on top, `oven1` the white one (IMG_4461) under it. Nothing stands on the left cabinet.
- **Entry from the game map (test builds):** `MapScreen.TapPlace(3)` drives the truck to chapter 3's place and calls `Chapter3Proto.Open()`; the red X returns to the map. `MapScreen.TestOpen` is true in TestFlight and development builds only (`MapScreen.OpenAllInEditor` switches it on in the editor for tests).
- **Sitting and eating customers:** first ChatGPT lineups of 20 December in `Store/characters/seated_2026-12-20` (REST = seated, BITE = one empty hand lifted; the game would draw the food into the hand). Drafts on the report (card `c3seat1220`, ticks `cur.seat1220.good` / `.words`); nothing in the game.

## Changes of 20 December 2026, third batch (in test build 2026.12.20 (1))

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


## As a day of the game (21 December 2026, on the branch, in no build)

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
- **Map:** chapter 3's page is `MapScreen` page 2: `StarsCh3` (the Big Dipper, seven main days and three bonus days),
  `Resources/Map/bg_ch3` (Gemini's winter cabin at night, provisional) and `title_ch3` (made by `Docs/tools/ch3map_art.py`: the job script
  of 21 December, from chapter 2's banner). In test builds a tap on the place opens it free
  (`SessionManager.OpenChapter3ForTest`, save field `chapter3Claimed`); it has no price in stars yet.
- **Days:** `Chapter3Proto.DayShapes` (2, 2, 3, 3, 4, ...: the star cookie on day 3, the round one on day 5, each with
  a "New cookie!" card through `RecipeCard` with the name `C3:<shape>`, the first time the day is played) and
  `DayGuests` (6, 6, 7, 7, 8, ...: customers to serve for three stars; the top line shows "served 3 / 6").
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
