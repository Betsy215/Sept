# 01 Scene flow and startup

Last verified against the code: 26 November 2026; scene table, startup and chapter 3 updated to branch
`worktree-recipe-flow` (the chapter 3 release) on 21 December 2026. Paths are under `Assets/Scripts`.
(The October 2026 deep note with startup timelines is in `Docs/history/systems_2026-10/`; it describes four scenes
and the old flow.)

## Scenes

Build order (`ProjectSettings/EditorBuildSettings.asset`): MainMenu, GameSceneOne, Shop, KitchenScene, Map.

| From | Action | Code | To |
| --- | --- | --- | --- |
| MainMenu | Play | `Buttons/ClickPlay.cs` `WaitForDelay`: `StartNewSession()`, then GameSceneOne when `TutorialDirector.IsDue` (true for a new session), else its `_sceneName` (Map in the scene) | GameSceneOne (tutorial) |
| MainMenu | Continue | `Buttons/ClickContinue.cs`: `ContinueSession()`, `_sceneName` (Map in the scene) | Map (the game map) |
| GameSceneOne | Tutorial's Let's go | `TutorialDirector` (chapter 1): coins restored, `MarkTutorialSeen`, `KitchenDay.End()`, `MapScreen.EnterChapter = false` | Map (the game map) |
| Map, game map | Tap an open chapter's place | `MapScreen.TapPlace` → `DriveToPlace` → `Build` | that chapter's page |
| Map, game map | Tap a locked place | `MapScreen.OpenUnlockCard` (25 stars and coins, `systems/08`) | stays |
| Map, chapter page | Left-edge button | `MapScreen.ShowWorld` | the game map |
| Map | Play on a day card | `MapScreen.PlayDay`: `SetCurrentLevel(day)`, the between-days ad from day index 1 on (day 2, `FirstAdDay` = 1 since 18 December 2026; was 3 from 7 December) | GameSceneOne (a chapter 3 day: `Chapter3Proto` inside it) |
| Map | Home | `MapScreen.GoHome` | MainMenu |
| GameSceneOne | Day-end card, Next | `LevelManager.LoadNextLevel` | Shop |
| GameSceneOne | Day-end card or pause, Restart | `LevelManager.RestartLevel` (coins back to the day-start snapshot, the three-star bonus kept) | GameSceneOne |
| GameSceneOne | Pause, Home | `LevelManager.GoToMap` (`EnterChapter = true`) | Map, the chapter's page |
| Shop | Next | `ShopManager.LoadNextGameLevel` (called from the scene's button; refused while the purchase popup is open; `EnterChapter = true`) | Map, the chapter's page (the game map once the chapter is all done) |
| GameSceneOne | Pull handle, swipe right, kitchen button | `KitchenSceneManager.OpenKitchen` (through `Utils/PullHandle.cs`, `Kitchen/KitchenSwipe.cs`, `Kitchen/OpenKitchenButton.cs`) | KitchenScene, additive |

`LevelManager.GoToMainMenu` (wired to the day-end card's main-menu button field) and `ShopManager.OnMainMenuClicked`
also exist and open MainMenu.

All loads go through `SceneTransition/SceneTransitionManager.cs` `TransitionToScene`: a fade on its own canvas
(sorting order 9999) in unscaled time; a second request while one is running is ignored.

## Startup

- Before the first scene (`RuntimeInitializeOnLoadMethod`, BeforeSceneLoad): `Utils/LogControl.cs` (log filter),
  `Utils/FrameRate.cs` (60 fps), `Analytics/AnalyticsLog.cs` (starts Unity Services and analytics).
- After the first scene: `Utils/UpdateGate.cs` (iPhone only: asks Apple's lookup once per launch; shows the UPDATE
  card on MainMenu, Map or Shop, never over a day), `Utils/RatingPrompt.cs` (listens for the Shop scene),
  `Buttons/CookiePress.cs`, `Kitchen/KitchenSwipe.cs`. `Utils/Chapter2TestButton.cs` and `Chapter3TestButton` (in
  `Chapter3/Chapter3Proto.cs`) still hook in but build nothing (`Allowed` false since 21 December 2026: TestFlight
  plays with the chapters locked and 100 test stars, `SessionManager.TestStars`). BeforeSceneLoad:
  `Chapter.TestChapters` (chapter 3 on in test builds; `Count` is 3 everywhere now).
- MainMenu: `SessionManager.Awake` loads the save (`FoodTruckSession`); `AdsInitializer.Awake` asks for tracking
  permission and starts Unity Ads (`systems/09`); `AudioManager` starts menu music on every single-mode load of
  MainMenu when `autoStartMainMenuMusic` is set; `DailyTreats` shows its card (it needs a session that has seen the
  tutorial or finished a day).
- GameSceneOne, `LevelManager.Start`: on a chapter 3 day (`IsChapter3Day`) only `Chapter3Start` runs (the truck's
  table, customers and orders off, `Chapter3Proto.OpenInGame`; `Docs/chapter3-prototype.md`). Otherwise it
  registers with `SessionManager`, `RecipeCard.Prepare(saved day)` (the day's recipes are granted before anything is
  set up), `LoadLevel(saved day)`, sets up the buttons,
  `CandyJar.Ensure()`, then adds at most one tutorial: `TutorialDirector.Begin` when day index 0 and `IsDue`
  (session active, `tutorialSeen` false, no day finished), else `Begin2` when `IsDue2` (chapter 2, no chapter 2 day
  finished, `tutorial2Seen` false). On other days it adds `MenuBook` (look-only since 18 December 2026:
  `MenuBook.LookOnly`, no switching, no carousel, no auto-open). It always adds `DayNightTint`. When recipes were
  granted, `RecipeCard.Run` shows one "NEW RECIPE!" card each with the game held (time scale 0); the menu book and day
  lessons wait for `RecipeCard.Running`. Since 24 December 2026 the card is followed, still under
  `Running`, by the recipe's demo in the kitchen (`Utils/RecipeDemo.cs`, `systems/04`). A new customer's card comes
  before a recipe's, so the recipe's card is followed by its demo. **Since 26 December 2026 the card does not open a day
  that has another lesson** (`RecipeCard.WaitsForLessons`: a `TutorialDirector` in the scene, or the first arrangement):
  there the other lesson comes first, see "The first arrangement" below.
- `LoadLevel` → `ApplyLevelSettings` (order settings from `LevelData`, which foods are on the table, hen board,
  customers) → `StartLevel` (`SnapshotScoreBeforeLevel`, `GamePhaseManager.StartArrangementPhase`).

## Pause and time scale

`LevelManager.PauseGame` sets `Time.timeScale = 0`, calls `KitchenClock.Pause()` and stops the music; it is refused
once the day is ending. `ResumeGame` reverses it. Every exit from the day (`RestartLevel`, `LoadNextLevel`, `GoToMap`,
`GoToMainMenu`) sets the time scale to 1, resumes the kitchen clock and calls `KitchenDay.End()`. `MapScreen.Start`
also sets the time scale to 1.

## Tutorials

- **Chapter 1's tutorial is the "Day 0" demo again** (owner, 29 November 2026, night; `TutorialDirector.SoftOpening`
  = false; `Begin` / `Run`): one customer (the Girl) before the first real day, a coffee and a bread; "These flowers show
  patience. Tap to go on" (flowers hop and glow) and "Serve before the last one falls!"; the two serves; "Faster you
  serve, more tips you earn!" (3.5 s); the coffee machine; the kitchen (oven, coffee bags, one apple off the tree,
  the arrows on the other places); back; the end card (doily paper, Let's go and Replay cookies). No day clock, coins
  given back, then the map and a normal day 1. The soft opening below stays in the code behind the switch.
- (Switched off) Chapter 1, a new player's day 1 as the soft opening (29 November 2026),
  `TutorialDirector.Begin` / `RunDay1`, a real day. One customer at a time on day 1 (always). The basket starts with one
  apple and one bread and no coffee (`RefillableItem.SetCount`). The first six customers are set
  (`CustomerManager.Day1Line` / `SoftLine`, owner 29 November 2026): Girl, Boy, Kid, Girl, Boy, Kid. (1) the Girl:
  apple + bread, served with the hand; (2) the Boy: a bread, the swipe to the kitchen, the oven, the swipe back, serve;
  (3) the Kid: one coffee and none ready: tap the machine, wait, serve; (4) the Girl, two apples: every apple off the
  kitchen tree (four taps since 29 November
  2026, then "All picked! New apples grow in a moment"), the coffee bags, back, serve. During
  1-4 `OrderSystem.freezeTimer` holds the flowers and the day clock (`LevelManager.Update`). (5) patience and tips on
  the fifth customer (the Boy, one apple; the sixth, the Kid, orders an apple and a bread with no lesson:
  `OrderSystem.forcedNextOrder` + `forcedNextThinks`) (29 November 2026, the owner missed the two passing banners): the clock runs only until her order
  shows (`OrderSystem.AnyThinking`; the thinking dots need the clock), then it stands still with the hand on her
  flowers and "These flowers show patience. Tap to go on"; a tap, `HandOver` (taps free, clock and flowers run,
  `tutorialSeen` saved), "Serve before the last one falls!"; when the order closes the game stands still again
  (`guiding`, `freezeTimer`, `CustomerManager.HoldArrivals`) for "Faster you serve, more tips you earn!" (3.5 s, no tap, since the owner's TestFlight note of 29 November 2026); then
  the director is gone, so
  customers 6-9 are a normal day 1 (11 s patience, `CustomerManager.SoftOpening`). `TutorialDirector.DemoRunning`
  (any Day 0 demo, chapter 1's and chapter 2's: no day clock, no dayStarted), `SoftDayRunning`, `Guiding` (any tutorial that
  still steers the taps: kitchen swipe, pull handle, kitchen arranging wait).
- Chapter 2's first day: `Begin2` (one customer at a time: `maxConcurrentOrders = 1`). At its end the coins of the demo
  are restored, `tutorial2Seen` is saved and the scene reloads into the real day.
- The first arrangement (day 2): the hint card and moving hand (`GamePhaseManager.HintDue`, `Utils/ArrangeLesson.cs`),
  saved as `arrangeTutorialSeen`. Since 26 December 2026 (owner: "the day two tutorial is a little messy", then "Let's do
  the recipe tutorial after the other tutorials") day 2 goes: the table (the hint comes 0.6 s of real time after the day
  is laid out, `GamePhaseManager.HintSoon`: the load holds the time scale at 0; the hand carries a food the player knows
  over free table to a free place and back, `LessonMove`, `DraggableFood.PathFree`; it was the coffee station, over the
  juice and the apples, all red) → the kitchen (the coffee bags) → after both Readys the juice's "New recipe!" card and
  its demo together (`GamePhaseManager.RecipeThenPlay`, `RecipeCard.Run(true)`) → "We're open!". **The rule for every
  day: the recipe's card and demo come after the day's other lessons.** Three days have both: chapter 1 day 2 (above),
  chapter 2 day 1 (`TutorialDirector.Run2`: welcome lines, the flower gift, then the ice cream's card, then its steps)
  and chapter 3 day 1 (the whole tutorial with the tree cookie, then on the fresh day the "New cookie!" cards and the
  mitten's demo, `Chapter3Proto.FreshDay` → `ShapeCard`; `Docs/chapter3-prototype.md`). A day left before its waiting
  card gets the card again (`RecipeCard.Prepare`). On every other recipe day the card opens the day and its demo follows
  at once, before arranging: the player sees the new food before placing it. The handle's lesson is day 3's alone (`Tutorial/HandleLesson.cs`; day 2 had
  it twice more, with words that mixed opening and moving): its note is one line in the sky, its drag has no stops.
  The hand is the tutorials' own cookie hand everywhere. In the kitchen every place a piece may stand is lit while the hint is up
  (`KitchenArrange.ShowPlaces`: the counter and the four cabinets). Every taped note plays `UI/page_flip`
  (`TapedNote.Flip`). A settled note sways about its tape and a warm glow breathes under it (`TapedNote.Sway`, effect E,
  owner 29 November 2026; the glow is a sibling picture `NoteGlow`, `Resources/Tutorial/note_glow`). A new game's
  coffee station and baskets start around the middle of the table (`FixedStation.DefaultLift`,
  `GamePhaseManager.DefaultPlaces`).
- **Welcome lines** (owner, 25 December 2026, "these lines should show up one by one same as chapter 3"): the first day of chapters 1
  and 2 opens its tutorial with `TutorialDirector.Welcome1` (four notes) and `Welcome2` (three), a tap for the next, first visit only.
- (Off since 18 December 2026: `SessionManager.MenuTutorialDue` is false, there is no menu to change.) The first menu (day 2, when the menu book first opens): the banner "You can remove or add items to today's menu" under
  the paper and a hand that peels one sticker off to the strip and puts it back (pictures only, the save is untouched;
  `MenuBook.Lesson`). Due by `SessionManager.MenuTutorialDue`: `menuTutorialSeen` false, at most day 1 finished and the
  menu never changed, so players who already used the menu skip it. A touch after the demo, Done or Ready removes the banner.
- The tutorials' opening: under the "Welcome!" board, then `CustomerManager.HoldArrivals` lets the first customer walk up; she thinks as in a day, and the first caption shows with the order bubble. Since 9 December 2026 the tutorials play by day (`TutorialDirector.AtNight` = false: no night tint, no night light to wait for) and with no background music (`LevelManager`, `TutorialDay`). From 27 November to 9 December they played at night and waited for `NightLight.LightOn`; that code stays behind the switch.
- **The tutorials of all three chapters keep their notes** (owner, 24 December 2026: "i didn't mean to change existing
  tutorial"): a shorter version of that morning was taken back before any build; do not trim them. New that day and kept:
  chapter 3's day starts fresh after its tutorial (`FreshDay`), and every new recipe's demo has its own words
  (`RecipeDemo.Say`, `Docs/systems/08`).
- Every tutorial banner (TutorialDirector's caption, the menu lesson, the arrangement hint on the table and in the
  kitchen) is the taped note (`Tutorial/TapedNote.cs`, owner 27 November 2026): `Resources/Tutorial/note_paper`
  (9-sliced, 200 ppu) with `note_tape` centred on top, Delius bold. It slides in on a tilt and settles with a little
  flutter (about 0.7 s) when it newly shows; new words on a note already up just change.
- Every day's start (not chapter 2's demo): the start-of-day board, `LevelControl/DayBoard.cs` (owner's pick 5 "for now",
  29 November 2026): a white cloud cookie on blue star ribbons drops in, bounces, sways and floats off (2.9 s, unscaled
  time, never blocks a tap). Day 1 says "Soft opening" (its lesson waits for `DayBoard.Showing` to end), other days
  "We're open!"; the Day 0 tutorial opens under a "Welcome!" board (`DayBoard.Show("welcome")`, owner 30 November 2026). Art `Resources/UI/DayBoard/board_*.png`, painted by `Store/ui/day_board_cloud_2026-11-28/game_board.py`.
- Outfits per chapter (`CustomerController.WearWinterOutfit`): chapter 2 wears `Resources/Customers/Beach` (in the game
  since 29 November 2026; installed by `Store/characters/summer_2026-11-26/install/install_beach.py`), winter chapters
  (`Chapter.WinterChapters`, chapter 3) `Resources/Customers/Winter` (all seven since 17 December 2026). Files
  `{Name}_neutral|_happy`. Chapter 1 keeps its everyday outfits all year since 21 December 2026 (`Chapter.IsWinter`; the
  December-January rule shipped in 2026.12.17). Chapter 3's guests load their winter and seated pictures themselves
  (`Chapter3Proto.Face`, `Sit`).
- Day 3: the candy jar's gift when play begins (`Utils/CandyGift.cs`, `candyGiftSeen`).
- One-time day lessons (`Tutorial/DayLessons.cs`, owner 3 December 2026): one table row per lesson (id, chapter, day,
  class); `GamePhaseManager.StartPlayPhase` calls `DayLessons.OnPlayStart` (not while a Day 0 demo runs), which starts a
  due lesson after the candy gift and the day board are gone. The lesson holds the day (no customer, clock and patience
  wait), is saved in `SessionData.lessonsSeen` when it ends, and lets go after a safety limit; only the first time a day
  is reached. Today one lesson: chapter 1 day 3, `Tutorial/HandleLesson.cs` (the table's handle glows and a hand slides
  it; the kitchen opens by itself and its handle is shown the same way, no note; the kitchen closes). `KitchenSwipe`
  ignores swipes while `DayLessons.Running`. A new day lesson = one row there and one small `DayLesson` class.
- TestFlight and editor only: a "Skip tutorial" button at the top of a day that has a tutorial to come or running
  (`Tutorial/TestTutorialSkip.cs`, owner 3 December 2026). It skips the Day 0 demo and chapter 2's first-day demo as if
  Let's go were pressed, marks day 2's arrangement and menu lessons and any day lesson seen. `TestTutorialSkip.Allowed`
  is the editor or `AdsInitializer.IsTestFlightBuild()`, so a store build never creates it.
- While chapter 2's demo runs: no `dayStarted` analytics, no day clock (`dayClockDisabled`), the customer is the Girl
  (`CustomerManager.SelectCustomerForLevel`). Day 1's soft opening: the Girl, the Boy and the Kid come first.
