# 04 Kitchen

Last verified against the code: 26 November 2026; kitchen by chapter, chapter 3 and the decoration prices updated to
branch `worktree-recipe-flow` (the chapter 3 release) on 21 December 2026; the third oven and the chapter 3 day on 23 December 2026. Paths are under `Assets/Scripts`. Times are quoted from the code
constants; the Mechanisms page is the player-facing list.
(The October 2026 note is in `Docs/history/systems_2026-10/`; it describes one oven per food, real-time timers that
ran through pause, and none of the flow, arranging, blender or clock below.)

## Opening and closing

`Kitchen/KitchenSceneManager.cs` (persistent, lives in GameSceneOne): `OpenKitchen` loads `KitchenScene` additively
and disables every enabled collider outside the `Kitchen` layer; `CloseKitchen` re-enables those and unloads the
scene. Open is refused while paused (`Time.timeScale == 0`), while already open and while the last unload is still
running. A single-mode scene load resets its state.
Callers: `Utils/PullHandle.cs` (the handle on the screen edge), `Kitchen/KitchenSwipe.cs` (swipe right opens, left
closes, with the slide; play phase only), `OpenKitchenButton` / `CloseKitchenButton`, `GamePhaseManager` (the two
Ready buttons) and `TutorialDirector`.

Because the scene is unloaded on every close, **anything that must survive a close lives outside it**: statics,
`KitchenTimerHelper` objects (DontDestroyOnLoad) or the `SessionManager` object.

## Kitchen clock and the day's reset (`Kitchen/KitchenClock.cs`)

- `KitchenClock.Now` is real time minus the time spent paused; `Delta` is the unscaled frame time, 0 while paused;
  `Wait(seconds)` waits in kitchen time. `LevelManager.PauseGame/ResumeGame` call `Pause()`/`Resume()` (so does
  `CandyGift` around its card). Every kitchen timer and animation uses this clock, so ovens keep baking while the
  kitchen is closed and stop while the game is paused.
- `KitchenDay.End()` stops and clears everything: `KitchenTimerHelper.CancelAll()`, `CooldownRegistry.ClearAll()`,
  `OvenKitchenBase.Recipes.Clear()`, apples and coconuts back to full, `KitchenFlow.Reset()`.
  Called from `LevelManager`: `OnLevelComplete`, `ShowLevelCompletePopup` (3 s later), `RestartLevel`,
  `LoadNextLevel` (day-end Next), `GoToMap` (pause Home), `GoToMainMenu`, `OnAllLevelsComplete`; and from
  `TutorialDirector` at Let's go and Replay. `KitchenArrange.BeginDay()` also calls `KitchenFlow.Reset()`.
  **New kitchen state must be cleared in `KitchenDay.End()`.**
- `SessionManager.StartNewSession` separately cancels timers, clears cooldowns and refills the coconuts.
- `Kitchen/KitchenSpeed.cs`: the star-shop item `StarKitchen` (25 stars since 2026.12.28). `Factor` is 0.75 once owned, else 1, times
  `CookieShop.OvenFactor` (1 since 23 December 2026: the warm oven card became the Third oven); ovens,
  fruit regrowth, `KitchenItemWithTimer` waits, the flow's mix and cut steps and the blender multiply by it.
  The table's waffle machine (`IceCreamStation.WaffleSeconds`) does not.

## Timers

`Food/FoodInKitchen/KitchenItemWithTimer.cs` holds three things:
- `CooldownRegistry` (static): pick time per key, on the kitchen clock.
- `KitchenTimerHelper` (persistent object per key, named `[OvenHelper] <key>` or `[TimerHelper] <key>`): one
  coroutine per key; a reloaded kitchen object re-attaches its callback to a running timer.
- `KitchenItemWithTimer` (base class for a thing that is tapped, hides and comes back after `respawnDelay`).
Callbacks can run on a destroyed kitchen object (the kitchen closed mid-wait); `OvenKitchenBase` caches its key and
guards with `this == null` for that reason.

## Ovens (`Food/FoodInKitchen/OvenKitchenBase.cs`, `OvenAssigner.cs`)

- Any oven bakes any recipe. A tap on an idle, owned oven opens `OvenPicker` with `OvenAssigner.RecipesOnTheMenu()`
  (the oven foods Bread, Choux, Cake, Cookies that are active today); with one recipe the bake starts at once.
- `BakeTimes`: Bread 5 s, Choux 3, Cake 3, Cookies 3 (× `KitchenSpeed.Factor`). State: the pick time in
  `CooldownRegistry` and the recipe in the static `Recipes`, both under the key `"Oven:<parent name>/<object name>"`.
- Owned ovens: `SessionManager.OvensOwned` (the `Oven` upgrade level, 1 at the start). The shop's `OvenUpgrade` card
  sells the second ("Second oven", `MaxUpgradeLevel` 2); the third is the "Third oven" card (`CookieShop.Oven`,
  `C3ShopOven`, $ 240, locked "After 2nd oven", usable in every chapter; `PurchaseDecor` sets the level to 3) since
  23 December 2026. `OvenAssigner` orders the ovens by spot and locks the rest.
- At the end of a bake: Bread and Cookies refill the table (`OnRefill`; Cookies through `Cookies.AddBake`, or on a
  chapter 3 day a batch onto the cookie trays, `Chapter3Proto.OvenBatch`); Choux and Cake go to `KitchenFlow.Baked`. A recipe handled by the flow cannot be started while its plate is busy or another
  oven bakes it.
- The three subclasses (`BreadOvenInKitchen`, `ChouxOvenInKitchen`, `CakeOvenInKitchen`) are empty; the scene points
  at them.

## The flow for choux and cake (`Kitchen/KitchenFlow.cs`)

Stages per dessert: `Empty → Baked → Creamed → Done`. The mixer step (`MixSeconds` 2.5) and the board step
(`CutSeconds` 2) each take one dessert at a time, the longest-waiting first. Steps start by themselves
(`AutoWaitSeconds` 0); `TapMixer` / `TapBoard` start a waiting one at once. After `Done` the picture shows
(`ShowSeconds` 0.9), leaves by `DoneStyle` (1 = sparkles) and `Deliver` refills the table item and earns the journal
page. Coroutines run on the `SessionManager` object; a `generation` counter drops running steps on `Reset()`.

## Other kitchen things

| Thing | Script | What a tap does |
| --- | --- | --- |
| Apples on the tree | `Food/FoodInKitchen/AppleInKitchen.cs` | Takes one of 4 (`Full`) to the basket; all four grow back `respawnDelay` s after the last one |
| Coconuts on the palm (chapter 2) | `CoconutInKitchen.cs`, built by `Kitchen/KitchenWindow.cs` | Takes one of 4 to the tray when it has room; regrow like the apples |
| Juice | `JuiceInKitchen.cs` | Refills the table's juice |
| Coffee bags | `CoffeeInKitchen.cs` | Refills the bean container. Hidden when Coffee is not active (chapter 1 only, `Start`, since 18 December 2026) |
| Blender | `Kitchen/KitchenBlender.cs` | Refills every ice cream well (`IceCreamStation.RefillAll`); `StepSeconds` 0.6 per flavour. Built only when IceCream is active (chapter 2) |
| Kitchen waffle machine | `Kitchen/KitchenWaffleMachine.cs` | Not built: `OnTheTable = true` (the machine is on the table, `IceCreamStation`); chapter 2 only (`CurrentChapter != 2` returns) |
| Milk carton, cocoa bag (chapter 3) | `Chapter3/Chapter3Kitchen.cs` | A tap refills the cookie cafe's milk or the cocoa station's bag to 4 serves (`Chapter3Proto.TapBig`); the cocoa bag from hot cocoa's day 4, drawn a little larger (196 x 212) than the table's bag (140 x 152) |

`Kitchen/KitchenFoodGate.cs` shows a kitchen object only when its `associatedFoodType` is active
(`SessionManager.IsFoodItemActive`). `Kitchen/KitchenGlow.cs` and `Utils/GlowFx.cs` draw the tap-me glows.
`OvenKitchenBase.Awake` is where the per-load builders run: `OvenAssigner.EnsureAssigned`, `KitchenWindow.Apply`,
`KitchenBlender.Apply`, `KitchenWaffleMachine.Apply`, `KitchenArrange.Apply`, `KitchenGlow.Apply`,
`Chapter3Kitchen.Apply` (does nothing outside a chapter 3 day).

## The kitchen window by chapter (`Kitchen/KitchenWindow.cs`)

Chapter 1: the scene's apple tree view. Chapter 2: the beach, palm and coconuts (`Chapter.Art`). Chapter 3 and later
(`CurrentChapter >= 3`, `Winter`): `Resources/Chapter3/kitchen_snow_day` (snowy hills and a fence, no tree) in the
glass, `kitchen_snow_night` fading in by `Chapter3Night.Stage` (`KitchenWindowNight.chapter3`), the apple tree hidden;
`Chapter3/window_view` is the fallback.

## On a chapter 3 day

`SessionManager.IsFoodItemActive` is true for "Cookies" only, so `KitchenFoodGate` hides every truck food's piece and
`OvenAssigner` offers one recipe: a tap on an idle owned oven bakes cookies at once (3 s, `BakeTimes`; the batch
goes to the table's trays, `Chapter3Proto.OvenBatch`: 4 cookies, 6 with the Big baking sheet). From the chapter's
second day the kitchen is arranged before the day (`Chapter3Proto.ArrangeFirst` in `Chapter3Kitchen.cs`, owner,
23 December 2026): after the day's cards the kitchen opens with its two pieces movable (`KitchenArrange` Defs `c3milk`,
`c3cocoa`: drag, snap, red overlap, saved with the other kitchen places); a copy of the game's Ready button
("Chapter3Ready") starts the day and is grey while a piece is red. `KitchenDecor` still shows the bought decorations.
Detail: `Docs/chapter3-prototype.md` (last verified 21 December 2026).

## Arranging the kitchen (`Kitchen/KitchenArrange.cs`)

Nine movable pieces (`Blender`, `cutboard`, `whisk`, `basket`, `cake`, `coffee`, `chouxplate`, `mixer`, `juice`); the
ovens stay. Pieces can be dragged only while the table is being arranged (`Arranging()`: arrangement phase, not day 1,
no tutorial). A place is the piece's foot as a share of the kitchen picture. The day's arrangement is kept in the
static `working` and written to the save at Ready (`Commit` → `SessionData.kitchenPlaces`, `kitchenLayout` =
`LayoutVersion`). A piece that overlaps or does not fit turns red; `AnyRed` keeps the day from starting.

**Every chapter keeps its own kitchen** (25 December 2026; the owner asked whether places are saved: they are):
`SessionManager.TakeKitchenOf(chapter)` swaps `kitchenPlaces` with `otherKitchens` (`kitchenChapter`). A save from before that: its
one kitchen counts for every chapter, except chapter 2's if the player has not been there. Chapter 2 starts from places of its own
(`KitchenArrange.Beach`: the blender alone in its corner, the baskets on the shelf where chapter 1 has the coffee bags;
`BeachMixer` is tried first for the mixer), so nothing overlaps, on iPad too. The choux tray is seated before the mixer.

## Kitchen decorations (29 November 2026)

`Kitchen/KitchenDecor.cs`. The owner sells the kitchen's decorations: "leave the egg basket in it, leave the awning in
it. everything [else] strip out of kitchen. use the original art we have". On every kitchen load (`OvenKitchenBase`,
after `KitchenWindow.Apply`) `KitchenDecor.Apply` swaps the scene's `bg` picture for `Resources/Kitchen/decor/bg_bare`
(the artist's kitchen without ten things) and draws each owned set back over it, first child of `bg`, anchored as shares
of the 1080 x 1920 picture: `set_top` (vase, plant pot, bunny plate), `set_rail` (hanging flowers, mitt, towel),
`set_shelf` (jar, pump bottle, hen dish), `rug`. A kitchen with all four is pixel for pixel the old picture (within 9 of
255; the rug's rim up to 47). A set bought since the last day wears NEW (`newThings` key `Decor:<name>`).
Shop: four coin cards, all named "Decoration" with the words "For kitchen" (`ShopManager.EnsureKitchenDecorCards`):
`KDecorTop` 230, `KDecorRail` 260, `KDecorShelf` 300, `KDecorRug` 140 since 21 December 2026 (550 / 650 / 750 / 350 in
the store versions up to 2026.12.17; this note said 450 / 550 / 650 / 250); card picture `Resources/Cookies/<name>`, else the
set's own art. Save: `SessionData.kitchenDecor` (looks only; NOT `purchasedDecor`, which adds patience) and
`kitchenDecorVersion`: a save from before this (version 0) with a finished day keeps all four; a new game has none.
Art, places and proof: `Store/kitchen_decor_sets_2026-11-29` (`sets.json`, `notes.md`).


## The new recipe's demo (`Utils/RecipeDemo.cs`, 24 December 2026)

Owner: "first time when a new recipe is unlocked, after we show the new recipe card, go to kitchen and play the
animation of the entire flow ... use a hand to click on wherever the player needs to interact with ... there's not
gonna be any hand during the animation because it's automatic".

- On a day with another lesson the card and its demo come after that lesson (26 December 2026, `systems/01`): on
  chapter 1 day 2 after both Readys (`GamePhaseManager.RecipeThenPlay` → `RecipeCard.Run(true)`). Otherwise the card
  opens the day.
- Started by `RecipeCard.Run` after the last card (time running again, `RecipeCard.Running` still true), for Juice,
  Choux, Cake, Coconut, Cookies and `IceCreamUpgrade` (`RecipeDemo.Has`). Not in a guided tutorial, not on a chapter 3
  day (its cookies have their own demo on the counter, `Chapter3/Chapter3Demo.cs`). `RecipeDemo.On` switches it off.
- The kitchen slides open (`KitchenSwipe.SlideOpen`), a hand (`Tutorial/pointer_hand`, on an overlay canvas whose
  sheet takes every tap) comes down on the thing and presses, the kitchen's own code does the rest, the kitchen
  slides shut:
  - oven foods: the hand taps the first idle owned oven, the real picker opens (`OvenPicker.Open`), the hand taps the
    recipe's note (`Note_<recipe>`); then no hand until the bake and, for choux and cake, the mixer and the board are
    done (`OvenKitchenBase.IsRecipeBaking`, `KitchenFlow.Busy`). One recipe on the menu: the oven starts at once.
  - Juice: the hand taps the bottle (`JuiceInKitchen.OnPointerClick`: sound, pop, refill).
  - Coconut: `CoconutInKitchen.DemoTake` (one coconut off the palm; the count is put back when the demo ends).
  - `IceCreamUpgrade`: the hand taps the blender (`BlenderAnim.Blend`).
- While it runs: `KitchenArrange.Arranging()` is false (no drag sheets, no Ready in the kitchen), the table's
  arranging UI and the day 2 hint are put away and come back after; `KitchenFlow.Demo` keeps the demo's dessert from
  earning the journal page.
- It cannot hold the day: the steps run through `RecipeDemo.Safe` (an exception or 45 s on the wall clock,
  `MaxSeconds`, ends it), and `RecipeCard.Prepare` calls `RecipeDemo.Reset` at the next day's load: a demo whose
  coroutine died with a scene change would otherwise leave `Running` and `KitchenFlow.Demo` set, and no later demo
  would play (seen 24 December 2026 when a test script changed the day under a running demo).
- The demo's own waits count game time (`WaitForSeconds`, `Time.deltaTime`); the kitchen it drives counts real time
  (`KitchenClock`). At time scale 1 they are the same. Filming it: record in real time, not with
  `Time.captureFramerate` (the ovens' timers do not follow the capture clock; `Docs/tools/recipes/r38/README.md`).

