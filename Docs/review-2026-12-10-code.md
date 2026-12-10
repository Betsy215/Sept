# Code review, 10 December 2026

A read-only review of `main` at `e2b6f67d`. Its `Assets/` match version 2026.12.09 (1), which Apple is reviewing now
(build commit `d295f5d7`; nothing in `Assets/`, `ProjectSettings/` or `Packages/` changed after it). It covers every
change since the live build 2026.12.07 (1) (`git diff e207cd31..HEAD -- Assets ProjectSettings Packages`):
- the Unity 6.3 / SDK 27 upgrade (project settings, packages, `Editor/PodfileIos15.cs`);
- the night light, pick 12 (`NightLight.cs`, `Resources/Lights/LightAdd.shader`);
- the Chef and Yoga card notes and the "New customer!" label (`ShopManager.cs`);
- the seven test-note fixes of 9 December (`AudioManager`, `LevelManager`, `DayNightTint`, `TutorialDirector`,
  `HandleLesson`, `ArrangeLesson`, `PullHandle`, `ShopGlass`, `BeanContainer`, `Level1Data`, `Level2Data`);
- the baked outlines on the 30 customer PNGs (same pixel sizes, no `.meta` changes, so pivots and sizes are as before).

Nothing in the code was changed by this review, and the Unity editor was not used (only its log was read).
Compile check (the csc command in `CLAUDE.md`, `900b0aEDbg.dag`, Unity 6.3 defines): **0 errors**, 150 warnings:
- 147 are obsolete APIs: `FindObjectOfType` 84, `FindObjectsOfType` 41, TMP `enableWordWrapping` 21, Analytics
  `StartDataCollection` 1;
- 3 are unused variables.

Severity: blocker = the review or most players are hit; should fix = a player can hit it and it costs them something;
minor = an edge case, cosmetic, or test-only. "Confirmed" = the code path was followed to the end. "Plausible" = read
in the code but not reproduced, with the reason given.

**No blocker and nothing urgent for 2026.12.09 (1).** The new light, the shop labels, the quieter sound, the daylight
tutorials with no music, five brews and the harder days 1 and 2 hold up on the normal paths. The one new finding is
cosmetic.

**Acted on the same day (10 December 2026, main, after the review):** D1 fixed in `PullHandle.LessonBegin/LessonAt` (a knob
at either end of its edge moves on the side with room: full reach, back, half, back; stepped in the editor from the
top, middle and bottom; the bottom had the same still legs before); the four doc points at
the end fixed (`systems/01`, `systems/06`, `mechanisms.html`, the `NightLight.cs` header comment). The IAP 5 and
hot-phone frame-rate notes went to `Docs/TODO.md`. R13 fixed too: `OrderSystem.GiveFlowerToLowest` refuses when every
open order is full, so the jar shakes and keeps the candy (tested in the editor). R6 / C2 fixed: `InterstitialAdService.ShownWatchdog`
runs the continuation 90 s after the ad started when no end callback came (tested in the editor by reflection).
Full play test after the fixes (`driver_pt1207.py`, fast player, fresh game, chapter 1 days 1-12 and chapter 2 days
1-16; logs `Captures/pt1207/pt_fix1210*`): run 1 found a new Cake nudged onto the Bread (fixed, `KeepBoxesOnTable`);
run 2: 28 of 28 days, 26 with 3 stars and 2 with 2, no exceptions, the only arrival overlap is the known driver artefact
on chapter 1 day 2 (the arranging lesson ended mid-carry, 7 December review). The station after "Two more flavours"
arrives clear (it was red in the 7 December run).

## New findings (changes since 2026.12.07 (1))

| id | sev | what | where | sure |
| --- | --- | --- | --- | --- |
| D1 | minor | **The handle lesson can show a hand that presses and nothing moves for 0.8 s.** The lesson's path now always goes up first (`LessonPath` 0 → 1). `LessonAt` stops the knob at the top of its edge (`Min(hi, from + reach)`). If the player left the table handle at the very top, the first leg has nowhere to go. The hand sits still for 0.8 s, then the knob goes down and back. The old code went down when there was no room above. The handle's place is kept between days, so a player who parked it at the top on day 1 or 2 sees this in the day 3 lesson. The same goes for the kitchen handle and the day 2 arrangement lesson. Nothing breaks. Fix if wanted: when `hi - from` is small, run the path mirrored (down first). | `Utils/PullHandle.cs:164-172`, `Tutorial/HandleLesson.cs:60`, `Utils/ArrangeLesson.cs:121` | confirmed path; cosmetic |

## Checked and clean (new code)

- **Night light (`NightLight.cs`):**
  - A night without the lamp looks exactly as before. The sheet alpha moved from the sprite colour (`Dim * k`) into
    the texture (`Dim`, colour `k`), and the result is the same.
  - The pool, beam and customer glow are built only when `LightAdd` loads, and every use is null-guarded. `air` and
    `halo` are always built with the fixture.
  - The `addMaterial` is destroyed in `OnDestroy`.
  - The table scan is per frame only while the lamp comes on, then every 0.25 s as before.
  - The customer shade runs only once the lamp is lit, and is cleared back to white if `lit` drops.
  - The tint cache (`Color32`) only skips a write when the colour is the same.
  - `LightOn` still turns true, so `TutorialDirector.LightFirst` cannot hang. By day it no longer waits for the
    light at all.
  - The shader is built-in pipeline CG (the project has no SRP), lives in `Resources`, and was compiled into both
    iOS exports, 2026.12.09-0 and -1 (`Compiling shader "FoodTruck/LightAdd"` in the editor log).
  - The kitchen canvas sits on a sorting layer above `FoodItems`, so the beam does not light the kitchen.
- **Daylight tutorials and no music (`AtNight = false`, `LevelManager.TutorialDay`):**
  - `TutorialDay` uses the same checks that add the director in `Start` and that set `dayClockDisabled`.
  - Pause and Resume inside a demo stay silent (`StartGameplayMusic` / `StartArrangementMusic`). So does turning
    music back on in Settings (`AudioManager` default branch).
  - The menu music cannot carry into Day 0, because `ClickPlay` stops it. The Map stops it before the chapter 2 demo.
  - Both demos end in a scene reload (Day 0 to the Map; chapter 2's Let's go reloads the real day), so the next real
    day gets its music.
  - The tutorial flags reset correctly (`ReplayRequested` is cleared in `Begin`).
  - `IsDue2` reads the current level's chapter, so a chapter 1 bonus day is never silenced.
  - A lamp bought before the chapter 2 demo is built, but the demo stays at day stage 0, so it never drops.
- **Quieter game:** `AudioListener.volume = 0.6` is set once when the persistent `AudioManager` is created. Nothing
  else in the code writes `AudioListener`, and the sound and music switches use their own flags.
- **Shop card notes and "New customer!" (`ShopManager.ShowPurchasePopup`):**
  - The scene's Chef and Yoga cards are `itemName` "Chef" / "Yoga" with `itemType` Character.
  - The star shop's hire cards (`StarYoga`, `StarChef`) are Decor, so they get neither the note nor the label.
  - The label is a clone of the info label, made on the first popup of the visit, before `TextStars.Place` adds any
    star picture under that label, so it carries no stray stars.
  - Owned cards never open a popup (`!isPurchased`).
  - A note for the owner: the Chef note says "Hire him later with stars", but the star shop's Chef card is still the
    locked "Coming soon" card. These are the owner's words; it only matters if that card stays locked for long.
- **Shop tab shadow (`ShopGlass`):** the shadows are now siblings behind the pills. They are hidden with a hidden tab,
  shown only for the open tab, and null-safe when the shadow picture is missing.
- **Five brews (`BeanContainer`):**
  - The scene wires 6 pictures. Levels 5..1 show pictures 6, 5, 4, 3, 2, and level 0 hides the hopper.
  - The level is not saved, so old saves are unaffected.
  - Refill is still `RefillToFull` from the kitchen coffee bags.
- **Days 1 and 2 (`Level1Data` max 3, `Level2Data` min 2):**
  - Order items are drawn with repeats allowed, so a short day 1 menu can always fill 3 items.
  - 3-item orders use the 2x2 bubble layout that later days already use.
  - `ClampMinOrderItems` keeps min ≤ max.
  - The Day 0 demo uses set orders, so it is not affected.
- **`PodfileIos15` (editor only):** it runs between the resolver's Podfile write (40) and `pod install` (50), and it
  skips a Podfile that already has a `post_install`. It cannot affect the player.

### Unity 6.3 upgrade (6000.3.30f1)

Only APIs this code uses were checked.
- **`FindObjectOfType` / `FindObjectsOfType` (125 uses):** obsolete but unchanged. The Unity 6 wrappers call
  `FindFirstObjectByType` / `FindObjectsByType(..., InstanceID)`, the same sort the 2022.3 versions used. No call site
  relies on another order. Plausible (from Unity's own wrapper code as documented; not stepped through).
- **TextMeshPro now lives inside `com.unity.ugui` 2.0.0** (the `com.unity.textmeshpro` 3.0.7 package is gone).
  `enableWordWrapping` is obsolete, but its setter maps to `textWrappingMode`. The fonts and TMP Settings in
  `Assets/TextMesh Pro` are kept.
- **Input:** `activeInputHandler: 0` (the old Input Manager) is unchanged and still supported. The `Input.*` uses
  (`KitchenSwipe`, `IceCreamStation`, `ArrangeLesson`, `MenuBook`, `GamePhaseManager`) behave as before.
- **No Rigidbody velocity, WWW, http:// or built-in Arial font in the code.** `UpdateGate` uses https. The one
  built-in font is `LegacyRuntime.ttf`, in the TestFlight-only Chapter 2 button.
- **Frame rate:** `FrameRate.cs` still sets 60 fps with vSync off. New in the upgraded player settings:
  `adjustIOSFPSUsingThermalState: 1` (Unity 6's default). On a hot phone (thermal state serious / critical) Unity
  drops to 30 / 15 fps. The game's movement uses `deltaTime` / `unscaledDeltaTime`, so this costs smoothness only.
  Plausible (not tested on a hot device).
- **Audio:** `muteOtherAudioSources: 0` is unchanged, so the game still mixes with a podcast. That matches the
  owner's volume note.
- **PlayerPrefs and the save:** same bundle id, and the same NSUserDefaults store on iOS, so saves carry over.
- **Unity IAP 4.15.1 (was 4.12.2):**
  - The 4.13-4.15 changes are Google Play billing, StoreKit 1 build support and a macOS fix. Nothing changes the
    Apple paths this game uses (`hasReceipt` at init, `ProcessPurchase`, `RestoreTransactions`).
  - Not a bug, a heads-up: the Package Manager logs "Unity IAP 4 is unsupported as of June 8, 2026. IAP 5 is the
    supported version going forward." A later Unity or Xcode step may force IAP 5, which has a different API.
- **Unity Ads 4.19.0 (was 4.17.0):** iOS stability fixes only. The API calls used here are unchanged.
- **Editor log:** no game-script exceptions. One "Script attached to 'Canvas' in MainMenu is missing" during the build
  is old: a disabled component whose script (guid `51c1a61e…`) was deleted in the project's first weeks. Harmless.

## Items still open from earlier reviews

| id | status on 10 Dec | where |
| --- | --- | --- |
| C1 Remove Ads ad on a day 1 Restart after a reinstall | **Fixed, and the fix holds.** `RemoveAds.Init()` runs in `LevelManager.Start`, so the receipt check starts with every day. Only a Restart in the first seconds of that day, before the store answers, could still show an ad (as `systems/09` now says). | `LevelControl/LevelManager.cs:94` |
| C2 Restart frozen by an ad with no callback | **Still present** (unchanged). | `LevelControl/LevelManager.cs:368, 391-406`, `Ads/InterstitialAdService.cs:202-217` |
| C3 day 3 handle lesson under a long candy gift | **Still present** (unchanged). | `Tutorial/DayLessons.cs:105`, `Utils/CandyGift.cs:138-139`, `Kitchen/KitchenSceneManager.cs:42` |
| C4 kitchen clock resumed by the candy gift during a lesson | **Still present**, no effect today. | `Utils/GamePhaseManager.cs:423, 433`, `Utils/CandyGift.cs` |
| C5 lesson ended from outside leaves the kitchen open / swipes dead | **Still present.** The 9 Dec path change makes each handle demo about 1 s longer but does not touch the slide window. | `Tutorial/DayLessons.cs:117-124`, `Tutorial/HandleLesson.cs:37, 44`, `Kitchen/KitchenSwipe.cs` |
| C6 App Review sees "Skip tutorial (test)" | **Still present**, and lower risk than thought: 2026.12.07 (1) passed review with it. 2026.12.09 (1) has the same button. | `Tutorial/TestTutorialSkip.cs:18` |
| R6 an ad that never calls back | **Still present.** | `Ads/InterstitialAdService.cs:202-217` |
| R13 candy spent for nothing | **Still present** (`GiveFlowerToLowest` returns true for a full customer). | `ItemsAndOrders/OrderSystem.cs:702-712` |
| R15 15 Stars could be credited twice | **Still present** (stars saved before the transaction id). | `Purchases/RemoveAds.cs:183-190` |
| 2 Dec C1-C9, R14, R16, R19 | Not rechecked (owner, 3 Dec: "all those are fine"). | |

The docs the 7 December review flagged (`architecture.md` lines 14/16/24, `systems/09` lines 87-88) have been corrected.

## Docs that are now wrong

- **`Docs/systems/01-scene-flow-and-startup.md:100`:** "keeps the first customer back until `NightLight.LightOn` (the
  light drops in 0.4 s after the scene starts…)". Since 9 December the tutorials play by day with no light.
  `LightFirst` waits only 0.4 s (`TutorialDirector.AtNight = false`).
- **`Docs/systems/06-audio-ui-ads-ios.md:15-18`** (who starts music):
  - It has no word that the Day 0 and chapter 2 demos play no background music (`LevelManager.TutorialDay`, and the
    resume guard in `AudioManager.SetMusicEnabled`).
  - It does not mention the master volume of 0.6 (`AudioManager.MasterVolume`, `AudioListener.volume`).
- **`Docs/tools/report_page/mechanisms.html`, the days table (lines 129-130):** it still says chapter 1 day 1 has
  "1 to 2" items per order and day 2 "1 to 3". It is now day 1 "1 to 3" and day 2 "2 to 3".
- **`Assets/Scripts/LevelControl/NightLight.cs:12-14`** (class comment): "It casts a warm pool on the tablecloth only …
  the customers and the background are left as they are". The 9 December block below it now shades the customers
  and adds a beam and a glow behind them.
