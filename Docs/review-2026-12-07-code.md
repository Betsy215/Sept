# Code review, 7 December 2026

A read-only review of `main` at `7bd40bfd`: version 2026.12.07 (0), which Apple is reviewing now. It covers every
script change since the live build 2026.11.30 (4) (`git diff d15c85d3..HEAD -- Assets`: 21 script files, plus the
price edits in `Shop.unity` and `timeBonusMultiplier` 10 to 5 in `GameSceneOne.unity`). After that it takes a shorter
pass over the main gameplay loop. Nothing in the code was changed by this review, and the Unity editor was not used.
The findings of 2 December (C1-C9 there) are not repeated here; the owner reviewed them on 3 December.
Compile check (the csc command in `CLAUDE.md`, `900b0aEDbg.dag`): **0 errors**.

Severity: blocker = the review or most players are hit; should fix = a player can hit it and it costs them something
(an ad they paid to remove, a stuck screen); minor = an edge case, cosmetic, or test-only.
"Confirmed" = the code path was followed to the end. "Plausible" = read in the code but not reproduced, with the reason given.

**No blocker found.** The NEW GAME question, the day 3 handle lesson, the first-day ad skip, ads from day 4, the
replay ad and the Restart fixes all hold up on the normal paths.

## New findings (changes since 2026.11.30)

| id | sev | what | where | sure |
| --- | --- | --- | --- | --- |
| C1 | should fix | **A Remove Ads buyer can get an ad on a day 1 Restart after a reinstall.** Ad-free status after a reinstall comes back only when Unity IAP starts, and that happens only in the Shop (`RemoveAds.Init` from `ShopManager`). Until 3 December no ad could show before the first shop visit, and `systems/09` says the setup is safe only for that reason. The new replay ad in `RestartLevel` breaks that: it calls `ShowAfterLevelThen` on any day. On day 1, `DayPlayedThisLaunch` is already true (the play phase started), `RemoveAds.Owned` is still false, and the ad has been loaded since launch (`AdsInitializer.Announce` preloads it). Steps: buy Remove Ads, delete the app, install it again (or a new phone), New game, Day 0, then day 1 and either Pause > Restart or the day-end card's Try again. Result: a full interstitial. The Map's replay ad cannot reach this, because replaying needs a finished day, and a finished day goes through the Shop. | `LevelControl/LevelManager.cs:402`, `Ads/InterstitialAdService.cs:174`, `Purchases/RemoveAds.cs:120-128`, `Shop/ShopManager.cs:1127, 1163` | confirmed (path read end to end; the store's receipt check runs only in the Shop) |
| C2 | minor | **An ad that never calls back now also freezes Restart (the R6 problem by a new route).** `RestartLevel` sets `Time.timeScale = 0`, hides the pause and day-end panels, sets `restarting` (so `PauseGame` is ignored), and waits for the ad's `reload`. The interstitial watchdog stops at `OnUnityAdsShowStart`. If the ad then closes with no complete or failure callback, `reload` never runs. The player sees a frozen day with no panel and a pause button that does nothing, and the only way out is to close the app. Coins are kept, because the take-back now runs inside `reload`. Before 3 December, Restart had no ad, so it could not get stuck like this. Fix: a second watchdog after ShowStart, e.g. 90 s real time, then `Finish()`. Or in `RestartLevel`, a real-time fallback coroutine that runs `reload` once, guarded by a bool. | `LevelControl/LevelManager.cs:364, 386-402`, `Ads/InterstitialAdService.cs:209-217` | confirmed path; needs the ad SDK to drop its callback, which is rare |
| C3 | minor | **The day 3 handle lesson can start over the candy gift card and skip its kitchen half.** `DayLesson.Main` waits for `CandyGift.Running` for at most 120 s of unscaled time. The gift card waits for its Let's go with no limit (`CardShow`, `auto = float.MaxValue`) and keeps `Time.timeScale = 0`. If the player leaves the card up for over 2 minutes, the lesson starts under the card. The card is on canvas 900 and the lesson on 50, so the card stays on top and can still be tapped. Leaving the app in the background during the card may also do it: the first frame back has a large `unscaledDeltaTime`. While time is frozen, `KitchenSceneManager.OpenKitchen` refuses (`timeScale == 0`), so step 2 waits 5 s and is skipped. The lesson is still marked seen (`handle_anytime`), so that player never sees the kitchen handle demo. No lock. Fix: have the wait also stop while `Time.timeScale == 0`, or drop the 120 s limit while `CandyGift.Running`. | `Tutorial/DayLessons.cs:105`, `Utils/CandyGift.cs:138-139`, `Kitchen/KitchenSceneManager.cs:42`, `Tutorial/HandleLesson.cs:35-46` | plausible (needs a 2-minute wait or time in the background) |
| C4 | minor | **The lesson's kitchen-clock hold is undone by the candy gift.** `DayLessons.OnPlayStart` runs before `CandyGift.Run` in `StartPlayPhase`. The lesson pauses `KitchenClock` first, and the gift pauses it again, which does nothing because the pause is a flag, not a count. When the gift ends it calls `KitchenClock.Resume()`, so the kitchen clock runs during the whole handle lesson. On day 3 this is harmless: the kitchen starts the day empty and the trees full, so nothing ticks. It matters only if a later lesson runs on a day where the kitchen is busy. | `Utils/GamePhaseManager.cs:423, 433`, `Utils/CandyGift.cs:83, 94`, `Kitchen/KitchenClock.cs:15-16` | confirmed, no effect today |
| C5 | minor | **A lesson ended from outside leaves the kitchen open, and can leave kitchen swipes dead.** Two things end a lesson from outside: the 45 s safety limit (`DayLesson.Update`) and, on TestFlight, the Skip button (`SkipTodayForTest`). The safety limit destroys the lesson without closing the kitchen. The day goes on with the kitchen open, and the player closes it by hand. If either one fires during the 0.18-0.22 s slide, `KitchenSwipe.sliding` stays true: the slide coroutine runs inside the lesson's coroutine and dies with it. After that, every swipe answers "not now" until the app is closed. The truck button still works. The safety limit uses real time, so if the app sits in the background mid-lesson, it may fire at once on return (time in the background counts on iOS; not checked). | `Tutorial/DayLessons.cs:117-124`, `Tutorial/HandleLesson.cs:37, 44`, `Kitchen/KitchenSwipe.cs:70, 93-125` | plausible, rare |
| C6 | minor | **App Review sees the red "Skip tutorial (test)" button.** `TestTutorialSkip.Allowed` uses `AdsInitializer.IsTestFlightBuild()`, which checks for a `sandboxReceipt`. App Review devices also run with a sandbox receipt, so the reviewer gets the button on Day 0, day 2 and day 3, and gets no between-day ads. The Chapter 2 test button on the menu has used the same check and passed review before, so the risk is small. If a review is rejected for test UI, this is why. | `Tutorial/TestTutorialSkip.cs:17`, `Assets/Plugins/iOS/TestFlightCheck.mm:5-9`, `Utils/Chapter2TestButton.cs:18` | plausible (Apple behaviour, not checked on a device) |

### Suggested fix for C1 (small, not applied)

Option A, the smallest: start Unity IAP in the game scene too, so the receipt check has answered long before a day
can be restarted. `RemoveAds.Init()` is an idempotent `Ensure`:

```diff
 // LevelManager.Start (or AdsInitializer.Announce)
+        RemoveAds.Init();   // the receipt check (Remove Ads after a reinstall) must answer before any Restart ad
```

Option B: no between-day ad until Unity IAP has answered once in this app run. The store adds a static `Initialized`
flag set in `OnInitialized`, and `ShowAfterLevelThen` runs the continuation at once while that flag is false. This also
covers any future earlier ad. On a normal run it changes nothing: the first Map ad of a run is already skipped
(`DayPlayedThisLaunch`), and the second one comes after a shop visit.

## Checked and clean (new code)

- **NEW GAME (`ClickPlay`, `NewGameConfirm`):**
  - The question shows only when Continue would be lit (`tutorialSeen || levelsCompleted >= 1`).
  - The dim blocks the menu underneath, and a second tap cannot open a second popup (`Showing`).
  - Yes runs `Launch`, which keeps the shared `MenuLaunchAccepted` guard, so Continue then Yes still cannot start a game over the save.
  - No only closes.
  - The static `current` is cleared in `OnDestroy`, also when the menu scene unloads.
  - Daily Treats coins wait in PlayerPrefs until New or Continue, so No loses nothing.
  - `StartNewSession` keeps the paid stars (`starsBought`).
  - The Daily Treats board is destroyed when closed, so the `GameObject.Find("DailyTreatsCanvas")` check cannot block New game for good.
- **Restart (`LevelManager.RestartLevel`):**
  - `restarting` is an instance field, so it is fresh after the reload.
  - The double tap on Try again (`TryAgainLabel` invokes the button) is blocked.
  - With no ad ready, `reload` runs at once and puts `timeScale` back to 1.
  - Every freeze site (`CandyGift`, `PauseGame`, `RestartLevel`) is undone on its exit paths.
  - The pay rate is kept through the static `restartPayFactor`.
  - The three-star bonus is added back after the take-back.
  - The Day 0 and chapter 2 demos skip the ad (`DemoRunning`).
- **Ads:**
  - The `FirstAdDay = 3` test uses the running day index, so every chapter 2 day may show an ad.
  - The replay test `day - FirstDay(chapter) < DaysDoneIn(chapter)` is per chapter and right for chapter 2.
  - `MapScreen.CameFromDay` is never set true any more, so that branch, which had no first-day guard, is dead.
  - `DayPlayedThisLaunch` is set when the play phase starts (the Day 0 demo too) and is never cleared within a run. That is the intent.
- **Day lessons (`DayLessons`, `HandleLesson`):**
  - The lesson runs only on the first visit to chapter 1 day 3 (`DaysDoneIn(1) == 2`), never with a `TutorialDirector`.
  - Old saves have `lessonsSeen` null, and every reader allows for that.
  - `Hold` freezes the order timer, which also stops the day clock (`LevelManager.Update`), and holds the first customer (`SpawnLoop` waits on `HoldArrivals`). `EnableGameplaySystems` clears neither.
  - `OnDestroy` always lets the day go.
  - The blocker (canvas 50) covers the pause button (scene canvases 0-2) and the ScreenSpaceCamera kitchen canvas.
  - `KitchenSwipe.SlideOpen/SlideClose` bypass `MayListen`, so the new `DayLessons.Running` check does not block the lesson itself.
  - `PullHandle.LessonEnd` puts the knob back where the player left it.
- **Prices:**
  - The star costs 2000 coins: the card's price, text and popup all read `CoinStarPrice`.
  - The kitchen decorations cost 550 / 650 / 750 / 350, taken from `KitchenDecor.Defs`.
  - The Shop.unity prices (210 / 320 / 580 / oven 600) match their texts.
  - No price is stored in the save.
- **`TestTutorialSkip`:** not created in store builds (see C6 for App Review).

## Broader pass (main loop)

Read for this pass:
- the day clock and `TryEndDay`;
- `OrderSystem` complete and expire;
- the shop purchase path (`TryPurchaseItem`: pay first, refund on failure, star shop, oven card);
- the shop's rewarded coin ad;
- `ProcessPurchase` for Remove Ads and 15 Stars;
- `StartNewSession` and `LoadSession` for old saves;
- every `Time.timeScale = 0` site.

No new bug a player can hit was found beyond C1-C6 and the items still open below.

## Items still open from earlier reviews

| id | status on 7 Dec | where |
| --- | --- | --- |
| R6 an ad that never calls back | **Still present.** It now also freezes Restart (C2). With ads from day 4 and on every replay, more players reach it than on 2 Dec. | `Ads/InterstitialAdService.cs:202-217` |
| R13 candy spent for nothing | **Still present** (`GiveFlowerToLowest` returns true for a full customer). | `ItemsAndOrders/OrderSystem.cs:702-712` |
| R15 15 Stars could be credited twice | **Still present** (stars saved before the transaction id). | `Purchases/RemoveAds.cs:183-190` |
| 2 Dec C1-C9, R14, R16, R19 | Not rechecked (owner, 3 Dec: "all those are fine"). | |

## Docs that are now wrong

- **`Docs/architecture.md`:**
  - Line 14 says "Play (always a new game)", and line 24 says "`StartNewSession()` (the old save is replaced, no confirm)". With a saved game, NEW GAME now asks first (`NewGameConfirm`).
  - Line 16 says "between-days ad, from the third day on". It is from day 4 (`FirstAdDay = 3`), on every replay of any day, and on Restart, but never on the first day played after the app opens.
- **`Docs/systems/09-ads-analytics-purchases.md:87-88`:** "This is safe only because no ad shows before the first shop visit". That is no longer true: see C1.
