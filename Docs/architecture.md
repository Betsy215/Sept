# Architecture

Last verified against the code: 26 November 2026; flow and menu lines corrected 10 December 2026; updated to branch
`worktree-recipe-flow` (the chapter 3 release: recipes by day, twelve-day chapters, the game map, tips and a day's pay,
chapter 3) on 21 December 2026; chapter 3's shop and cocoa station on 23 December 2026; chapters of 20 days, doors and ads on 28 December 2026.

How the game is put together. The state, the owner's rules and the features in plain words are in `MANUAL.md`
(section 6); numbers players feel are on the report's Mechanisms page. This file and `systems/*.md` say where the
code for each thing is. Paths are under `Assets/Scripts` unless they start with `Assets/`.

## Scenes and flow

Five scenes in the build (`ProjectSettings/EditorBuildSettings.asset`): MainMenu, GameSceneOne, Shop, KitchenScene, Map.

```
MainMenu ──New game (asks first if a save exists)──▶ GameSceneOne as the tutorial ──Let's go──▶ Map (game map)
MainMenu ──Continue──▶ Map (game map)
Map: game map ──tap an open chapter──▶ that chapter's page (a locked one: unlock card, 25 stars and 500 or 1,000 coins)
Map: chapter page ──tap a day, Play on its card──▶ (an ad: every third new day, every star day, every replay; not before the first new day after the app opens, star days excepted) ──▶ GameSceneOne
GameSceneOne ──day-end card, Next──▶ Shop ──Next──▶ Map (the chapter's page)
GameSceneOne ──pause, Home──▶ Map (the chapter's page)            Map ──Home──▶ MainMenu
GameSceneOne ⇄ KitchenScene (loaded additively over the table, unloaded on close)
A chapter 3 day: GameSceneOne without the truck's table; Chapter3Proto plays it on its own canvas
```

- **MainMenu** holds `SessionManager`, the `AudioManager` prefab, `AdsInitializer`, `DailyTreats` and `TransitionSetup`
  (which creates `SceneTransitionManager`). Play (`Buttons/ClickPlay.cs`) acts on pointer-up, waits 2 s, calls
  `StartNewSession()` and opens GameSceneOne, where the tutorial runs. With a save (tutorial seen or a day finished)
  it first asks (`Buttons/NewGameConfirm.cs`, since 3 December 2026); No only closes the question.
  Continue (`Buttons/ClickContinue.cs`) is enabled once the tutorial was seen or a day is finished; it opens Map.
  Both act only when the finger lifts over the button, and share one guard (`ClickPlay.MenuLaunchAccepted`): once
  either is accepted the other ignores taps until the scene has changed (review R3, 26 November 2026).
- **Map** (`Map/MapScreen.cs`) is built in code: the game map (the country painting, one place per chapter, unlock
  with stars), one page per chapter, a day card, Play. Details: `systems/08`.
- **GameSceneOne** is the only gameplay scene; the day comes from the save (`SessionManager.GetCurrentLevelIndex`).
  A day has two phases (`Utils/GamePhaseManager.cs`): arrangement (drag things, the look-only menu book; skipped on day
  1 and in the tutorials) and play. A day's new recipes are granted at its start and shown on "NEW RECIPE!" cards
  (`Utils/RecipeCard.cs`). A chapter 3 day (`LevelManager.Chapter3Start`) switches the truck's table, customers and
  orders off and runs `Chapter3/Chapter3Proto.cs` instead (`Docs/chapter3-prototype.md`).
- **KitchenScene** has no EventSystem and no AudioListener of its own; `Kitchen/KitchenSceneManager.cs` loads it
  additively and switches off every enabled collider outside the `Kitchen` layer while it is open.
- **Shop** (`Shop/ShopManager.cs`) comes after every finished day (chapter 3 too); its Next opens the chapter's page.

Every scene change goes through `SceneTransitionManager.TransitionToScene` (its own fade canvas, unscaled time).

## Objects that outlive a scene

| Object | Where it comes from | Holds |
| --- | --- | --- |
| `SessionManager` (`Session/SessionManager.cs`) | MainMenu scene; `SessionInitializer` creates one in MainMenu, GameSceneOne or Shop if it is missing | The save: coins, days done, stars, purchases, menu, positions. Also hosts `KitchenFlow`'s coroutines |
| `AudioManager` (`Utils/AudioManager.cs`) | Prefab instance in MainMenu; `LevelManager.EnsureAudioManagerExists` as a fallback | Music and sound effects, mute state |
| `SceneTransitionManager` | `TransitionSetup` in MainMenu | The fade and scene loading |
| `KitchenSceneManager` | GameSceneOne scene | Open/close of the kitchen |
| `[InterstitialAdService]` | Created on first use | The between-days ad; also runs `AdsInitializer`'s coroutines |
| `RemoveAdsStore` | Created by `RemoveAds.Init()`, first called from the Shop | Unity IAP listener |
| `KitchenTimerHelper` objects | Created per oven / fruit | Kitchen timers that survive the kitchen closing |
| `[UpdateGate]`, `CookiePress`, `KitchenSwipe` objects | `RuntimeInitializeOnLoadMethod` | Update card, button crunch, swipe listener |

State also lives in statics that no scene load clears: `KitchenClock`, `CooldownRegistry`, `OvenKitchenBase.Recipes`,
`KitchenFlow`, `AppleInKitchen.Count`, `CoconutInKitchen.Count`. `KitchenDay.End()` (`Kitchen/KitchenClock.cs`) resets
them; new kitchen state must be cleared there too. Map and chapter 3 statics: `MapScreen.EnterChapter` (read once by
the next Map), `worldTruckAt`, `worldZoomNow`, `truckStoodAt`; `Chapter3Proto.DayOn` / `Instance` (cleared in its
`OnDestroy` when GameSceneOne unloads), `Chapter3Night.Stage`; `RecipeCard.Pending`; `Chapter.Count`.

## Systems, by script

| System | Scripts | Notes | Detail |
| --- | --- | --- | --- |
| Day | `LevelControl/LevelManager.cs`, `LevelData.cs` | Loads the day's `LevelData` (`Chapter.LevelSlotOf`), runs the day clock, pause, restart, the zero-star rule, the day-end card and its money count-up | `systems/02` |
| Recipes by day | `Utils/RecipeCard.cs`, `SessionManager.RecipeDays` / `UpgradeDays` / `GrantRecipe` | A recipe (or the ice cream station upgrade) comes with its day, on a card | `systems/05` |
| Phase | `Utils/GamePhaseManager.cs` | Arrangement, then play; both the table's and the kitchen's Ready are needed | `systems/02` |
| Orders | `ItemsAndOrders/OrderSystem.cs`, `Customer/PatienceMeter.cs` | Up to two open orders, a thinking pause, patience as flowers | `systems/02` |
| Customers | `Customer/CustomerManager.cs`, `CustomerController.cs`, `*Customer.cs` | One arrival per beat while the clock runs, two slots | `systems/02` |
| Food on the table | `ItemsAndOrders/ServeableItem.cs`, `DraggableFood.cs`, `Refill/*`, `Utils/TableLayer.cs`, `Utils/FixedStation.cs`, `Food/*` | Tap serves, drag only while arranging | `systems/03` |
| Kitchen | `Kitchen/*`, `Food/FoodInKitchen/*` | Ovens with a recipe picker, the choux and cake flow, fruit, blender, arranging, the kitchen clock | `systems/04` |
| Money and stars | `Scoring/ScoreManager.cs`, `Utils/Money.cs` (`Pay`), `StarRule.cs`, `StarProgressBar.cs`, `SimpleScorePopup.cs` | A tip of $ 1-5 per order (food pays nothing, `Pay.TipsOnly`) and the day's pay 100 / 150 / 200 by stars; stars from customers served (chapter 3: from the day's money, `Chapter3Proto.DayMoney`); the receipt flies to the hen in every chapter | `systems/05` |
| Save | `Session/SessionManager.cs` (`SessionData`) | One JSON blob in PlayerPrefs | `systems/05` |
| Shop | `Shop/ShopManager.cs`, `ShopCookies.cs`, `ShopCase.cs` (the look), `ShopGlass.cs`, `ShopFlourish.cs` | Tabs Stars / Coins / $, cookie cards, the book; every card listed, those for other chapters locked (`UsableChapters`) | `systems/05`, `Docs/shop-chapters-2026-12-21.md` |
| Map and chapters | `Map/MapScreen.cs`, `Map/Chapter.cs` | The game map, unlock with stars, chapter pages, days per chapter, star days, bonus days | `systems/08` |
| Chapter 3 | `Chapter3/Chapter3Proto.cs` (with `CookieShop`), `Chapter3Tutorial.cs`, `Chapter3Kitchen.cs` (kitchen pieces and arranging), `Chapter3Night.cs`; `LevelManager.Chapter3Start` / `Chapter3DayDone` | The cookie cafe, fifteen days of 150 s: bake, decorate, serve at the counter (the stars count these customers only), small tables with a drink and a wipe (a tip, no stars), milk and the cocoa station, its shop cards | `systems/08` (days, stars), `systems/05` (money, shop), `systems/04` (kitchen), `Docs/chapter3-prototype.md` (flow, art; older) |
| Ads, purchases, analytics | `Ads/*`, `Purchases/RemoveAds.cs`, `Analytics/AnalyticsLog.cs`, `DailyTreats/*` | | `systems/09` |
| Audio, UI helpers | `Utils/AudioManager.cs`, `Buttons/*`, `SceneTransition/*` | | `systems/06` |
| Tutorials | `Tutorial/TutorialDirector.cs`, `Utils/ArrangeLesson.cs`, `Utils/CandyGift.cs` | Added by `LevelManager.Start` when due | `systems/01` |

## Saving

`SessionManager.SaveSession` writes the whole `SessionData` as JSON to the PlayerPrefs key `FoodTruckSession` and calls
`PlayerPrefs.Save()` after every change. Other keys (settings, Remove Ads, Daily Treats, shop NEW tags, rating prompt,
high score) are listed in `systems/07`. Add fields to `SessionData`; never rename one (old saves would lose it).

## Where to change things

| Want to | Go to |
| --- | --- |
| Tune a day (length, beat, order size, patience) | `Assets/Entity/Level<N>Data.asset`; the scene's `LevelManager.allLevels` holds Level1..12 then Level17..32, picked by `Chapter.LevelSlotOf`. Chapter 3: the statics at the top of `Chapter3Proto` (`DaySeconds`, `DayMoney`, `Designs`, ...); `DayMoney` (the dollars a day asks for three stars, 23 December 2026) comes from the day model of `Docs/economy-2026-12-23.md` (last section); `DayGuests` now only sets the line outside the window. Update the Mechanisms page |
| Change days per chapter or add a chapter | `Map/Chapter.cs` (`DaysPerChapter`, `BonusDaysIn`, `Count`, `LevelSlot`), the assets in `allLevels`, `Resources/Chapter<n>`, a star list (one place per day) and place in `MapScreen`; chapter 3 also `DayGuests`, `DayShapes`, `DayCreams` in `Chapter3Proto` (one entry per day). A changed length needs a save move like `SessionManager.MigrateToTwelveDays`, except in the last chapter (chapter 3 went from 12 to 15 days on 23 December 2026 with none) |
| Change which day brings a recipe | `SessionManager.RecipeDays` / `UpgradeDays` |
| Change a chapter's star price | `SessionManager.Chapter2StarPrice` / `Chapter3StarPrice` |
| Change a chapter's coin price | `SessionManager.Chapter2CoinPrice` / `Chapter3CoinPrice` |
| Change the tips or the day's pay | `Pay.Tip`, `Pay.DayPay` (`Utils/Money.cs`); the `ScoreManager` points table pays only if `Pay.TipsOnly` is false |
| Lock a shop card to chapters | `ShopManager.UsableChapters` |
| Change the star rule | `Scoring/StarRule.cs` |
| Change bake or kitchen times | `OvenKitchenBase.BakeTimes`, `KitchenFlow.MixSeconds/CutSeconds`, `KitchenBlender.StepSeconds`, `IceCreamStation.WaffleSeconds`, `KitchenSpeed.Faster` |
| Add a shop card | Shop.unity (a `ShopItemPrefab` instance), or a runtime card in `ShopManager.Start` (`Ensure...Card`) |
| Change when the first ad shows | `MapScreen.AdEveryDays` (3) and `AdDueBefore`; pacing in `InterstitialAdService`; `NewDayAdsOn` (false: replays and star days only) |
| Change the rewarded coin amount | `RewardedAdButton` in Shop.unity (`_coinsPerAd`, 50 in the scene and in code) |
| Add an analytics event | `AnalyticsLog` and the Unity dashboard's Event Manager (undefined events are dropped) |
| Version and build number | `Docs/ios-testing-and-release.md` |

## Conventions and gotchas

- Foods, characters, upgrades and shop cards are plain strings matched across scripts and scenes (`systems/07`).
- Input is EventSystem-based: a `PhysicsRaycaster` on the GameSceneOne camera and 3D `BoxCollider`s on the items.
  No `OnMouse*`; no 2D colliders on tappable things.
- Pause sets `Time.timeScale = 0` and `KitchenClock.Pause()`. Anything that must move while paused uses unscaled time;
  anything in the kitchen uses `KitchenClock`.
- Test builds (TestFlight, development): `Chapter.TestBuild` → 100 test stars (`SessionManager.TestStars`), $ 1000
  once, the map's SHOP and COOKIES buttons; `Chapter.TestExtras` (TestFlight or the editor) → the tutorial's skip
  button and the served-count line. Both are false when the constant `Chapter.StoreBuild` is true: it is true only in
  the commit a store build is made from (Apple's reviewer has a sandbox receipt like TestFlight; first used for
  2026.12.23 (11), `Docs/ios-testing-and-release.md` section 2). Test ads, no interstitials and the development
  analytics environment stay on the receipt check alone. The main-menu chapter test buttons are off; the editor plays
  like the store (no test stars) unless a recipe sets `MapScreen.OpenAllInEditor`.
- Only three methods are called from scene files (Shop.unity buttons): `ShopManager.LoadNextGameLevel`,
  `ConfirmPurchase`, `CancelPurchase`. `ShopManager.Wire` adds no runtime listener to a button that has one.
- Most newer UI (map, cards, tabs, book, tutorials, gift cards) is built at runtime; look for the builder class.
- `Utils/LogControl.cs` filters `Debug.Log` to warnings and errors outside the editor and development builds.
- `Utils/FrameRate.cs` sets 60 fps.
- Compile check without Unity: the csc command in `CLAUDE.md`.
