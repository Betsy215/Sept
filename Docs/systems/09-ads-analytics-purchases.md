# 09 Ads, analytics and purchases

Last verified against the code: 26 November 2026; day numbers, `dayEarnings` and chapter 3 events updated to branch
`worktree-recipe-flow` (the chapter 3 release) on 21 December 2026; chapter 3's day numbers on 23 December 2026. Paths are under `Assets/Scripts`. Dashboard ids and store facts
are in `MANUAL.md` section 1 and `Docs/ios-testing-and-release.md`.

## Starting Unity Ads (`Ads/AdsInitializer.cs`, on the MainMenu scene)

1. `Awake` stores the game id (`_iOSGameId`) and the test-mode flag in statics, then runs
   `RequestTrackingThenInitialize` on the persistent `InterstitialAdService` object.
2. On iOS, when tracking permission is undetermined: waits until the app is focused (up to 5 s) plus 0.5 s, asks,
   then polls for the answer for up to 15 s.
3. `Keep()` loops once a second until `Advertisement.isInitialized`: it calls `Advertisement.Initialize` when a try
   is due. A failed try is retried after 5, 15, 30, 60 s, then every 120 s (300 s when Unity reports an ad blocker);
   a try with no answer in 45 s counts as failed; while the phone reports no network the next try waits (at most a
   minute).
4. `Ensure()` (called by everything that wants an ad, and when the app returns from the background) brings a waiting
   try forward, at most one every 5 s.
5. On success `Announce()` runs once: `AnalyticsLog.AdsStarted(tries, seconds)`, `OnReady`, and
   `InterstitialAdService.Preload()`.

Test mode: the Inspector flag or `IsTestFlightBuild()` (a sandbox receipt, `Assets/Plugins/iOS/TestFlightCheck.mm`).

## The between-days ad (`Ads/InterstitialAdService.cs`, unit `Interstitial_iOS`)

**24 December 2026 (owner, next release):** "between level ads. Let's actually add it back. Let's add it every three
levels, like after level three, level six, level nine". `NewDayAdsOn` is true again and `MapScreen.AdDueBefore(day)`
(`AdEveryDays` 3) lets a new day's ad come only before days 4, 7, 10 and 13 of a chapter; other new days log
`dayStart` / `notDue`. Replays keep their ad every time.

**A new chapter's first time, 24 December 2026 (owner, next release):** "add an ad when a new chapter is unlocked, and
opened up for the first time, we show an ads before show the level map, but just for the first time always".
`MapScreen.FirstVisitAd(chapter)`: chapters 2 and 3, once in a game (`SessionManager.FirstVisitDue`, `MarkVisited`,
saved as `SessionData.chaptersVisited`), before the chapter's day map is drawn: after the truck's drive on the game map
(`DriveToPlace`), or on a black cover when the shop's Next leads from a finished chapter straight into the new one
(`FirstVisitThenPage`). It counts as used whether an ad was there or not; the game never waits for one. A chapter with a
finished day, or chapter 2 once welcomed in an older save, never gets it. `ShowAfterLevelThen(..., always: true)`: it
also comes on the first screen after opening the app and, as Unity's test ad, in TestFlight builds. Remove Ads and the
45 s gap hold. Logged as `adSlot` place `chapterOpen`, `day` = the chapter's first day.

**Every switch to another chapter, 25 December 2026 (owner, for the release after 2026.12.24):** "everytime the player
swithes chapter to play, i want an ads before opening up the level map"; "make sure the ads is not for everytime open a
chatper, but only when we swtiches a chapter". `MapScreen.ChapterAd(chapter)` (was `FirstVisitAd`) runs for a first visit
(place `chapterOpen`) or a switch (place `chapterSwitch`). `IsSwitch(chapter)`: another chapter than the one whose days were
opened last (`SessionManager.MapChapter`, saved as `mapChapter`, set by `Build()` whenever a chapter's days open). Opening the
same chapter again never brings one; nor does the first chapter opened after a launch when it is the one last opened or the
one the current level is in. The switch is saved before the ad, so closing the app during it does not repeat it. The page
the game opens by itself for the star ceremony is no switch. Same `always: true`: it shows in TestFlight as Unity's test ad.
Tested in the editor, 15 cases (`Docs/tools/recipes/r38/sw*.sh`).

**23 December 2026 (owner, branch `worktree-recipe-flow`):** "for this release, i want no between level ads but we
will have ads on replay everytime". `InterstitialAdService.NewDayAdsOn` is false: `MapScreen.PlayDay` shows no ad when a
new day starts (logged `dayStart` / `betweenOff`) and none after a finished day before the shop (`afterDay` /
`betweenOff`). Replays keep the ad: a finished day played again from the map (`dayStart`, `replay` true) and Restart
inside a day (`restart`); for them `ShowAfterLevelThen(..., replay: true)` also skips the first-day-of-a-launch rule.
The 45 s gap, Remove Ads and the TestFlight skip are unchanged. `NewDayAdsOn = true` brings everything below back.

**18 December 2026 (owner):** the first between-days ad comes when day 2 starts (`MapScreen.FirstAdDay = 1`, "we used to show ads every day right after day 1 ... if no impact, let's add it back"; the analysis of 18 December found no link between the ad days and how far players go). **7 December 2026 (owner):** the first between-days ad comes when day 4 starts (`MapScreen.FirstAdDay = 3`, "i want to
add between day ads starting day 4 instead of 6"; it was day 6 from 29 November, day 3 before). One switch turns the ad off altogether: `InterstitialAdService.BetweenDayAdsOn`
(true now; false = nothing loaded or shown and Remove Ads leaves the shop, `RemoveAds.Available`). Where a line below
says day 3 or day 6 elsewhere, read day 4.

- **Where it shows:** only from `MapScreen.PlayDay`, after Play on a day card and before GameSceneOne, when
  `day >= MapScreen.FirstAdDay` or the day is a replay (`FirstAdDay` 1 since 18 December 2026: the second day of the
  game is the first that starts with an ad; it was 3). Nothing shows
  after a day ends or around the shop.
- `ShowAfterLevelThen(continuation, place, levelIndex)` logs one `adSlot` event for every call (see Analytics) and runs the continuation at once, with no ad, when: the build is a TestFlight
  build; `RemoveAds.Owned`; fewer than `MinSecondsBetweenAds` (45 s) since the last ad; no ad is loaded (it starts a
  load); or one is already showing. Otherwise it shows the ad and runs the continuation when the ad completes, is
  skipped or fails.
- Watchdog: if `OnUnityAdsShowStart` has not arrived 12 s after `Show`, the continuation runs anyway. Once the ad has
  started, a second watchdog runs the continuation 90 s later if neither complete nor failure ever arrives
  (`ShownWatchdog`, 10 December 2026, review R6 / C2: the day and Restart stayed frozen); it skips `Preload`, since
  the ad may still be up. `Finish` and the watchdogs run the continuation only once.
- Loading: `Preload()` after Unity Ads starts, after every ad and when the app comes back; a failed load is retried
  after 10, 20, 40, 80 s, then every 120 s; a load with no answer in 30 s counts as failed.

## Rewarded ads (unit `Rewarded_iOS`)

| Where | Script | Pays |
| --- | --- | --- |
| Shop coin button | `Ads/RewardedAdButton.cs` | `_coinsPerAd` (20 from the release after 2026.12.25, the owner on 27 December 2026: "let's do 20 for coin video"; 50 live; the number is the Shop scene's, and the button's words are baked into `Assets/Images/coinsbutton.png`, repainted by `Store/ui/btn_coins20.py`) through `AddScoreImmediately`, only on `COMPLETED` and with an active session |
| Daily Treats "One more treat" (MainMenu) | `DailyTreats/DailyTreatsAd.cs` | 10 to 30 coins at random on `COMPLETED` (20 to 50 live; lowered with the coin video on 27 December 2026, Claude's choice, on the report for the owner), into the Daily Treats pending coins |

Remove Ads does not affect these. Daily Treats coins (`DailyTreats.CoinsFor(day)`: 10, 20, 30, then on the fourth day a star alone, no coins, and the row
starts again: the owner, 27 December 2026, "daily reward do 10-30, from day 1 to day 3, day 4 is a star , then reset and
start over"; live in 2026.12.25: 10, 20, 30, then 60 and the star; 30, 50, 70, 150 before 20 December 2026) wait in PlayerPrefs `ftc.daily.pending` and are added to the wallet by `ContinueSession` or
`StartNewSession` (`DailyTreats.TakePending`).

## Analytics (`Analytics/AnalyticsLog.cs`, Unity Analytics)

Started before the first scene. Environment: `development` in the editor and on TestFlight, `production` in store
builds. Events recorded before the service is ready are queued (up to 50). Every event must be defined in the Unity
dashboard's Event Manager with the same parameter names, or Unity drops it. `Flush()` is called at the milestones
marked below and when the app loses focus.

| Event | Parameters | Sent from | Flush |
| --- | --- | --- | --- |
| `tutorialStep` | `stepNumber` (int), `stepText` (string) | `TutorialDirector`, each caption | no |

From the build after 2026.11.24 the tutorials open without the "A customer walks up" caption (the light drops in and the customer comes first; the first caption shows with the order bubble), so step 1 is "She wants a coffee and a bread" and chapter 1 has 14 steps; compare step numbers across versions by `stepText`.
| `tutorialFinished` | `stepNumber` (captions shown) | `TutorialDirector`, chapter 1 tutorial's end | yes |
| `dayStarted` | `day`, `foodsOn` (enabled foods, comma-separated) | `GamePhaseManager.StartPlayPhase`, not in a tutorial | yes |
| `dayFinished` | `day`, `stars`, `dayEarnings` | `LevelManager.OnLevelComplete` | yes |
| `dayPurse` | `day`, `coins` (int, the wallet), `starsHeld` (int, stars in hand) | `AnalyticsLog.DayFinished`, right after `dayFinished` (26 December 2026, in builds after 2026.12.25; for the player record, `Docs/analysis.md`). An event of its own, so a slip in its schema can never cost a `dayFinished` | yes |
| `dayLeft` | `day`, `reason` (`restart` or `menu`) | `LevelManager.RestartLevel`, `GoToMainMenu`, only before the day has ended | yes |
| `shopPurchase` | `itemName`, `price` | `ShopManager.ConfirmPurchase` on success | yes |
| `adWatched` | `adType` (`interstitial`, `rewarded`, `dailyTreat`), `completed` (bool) | the three ad scripts' show-complete callbacks | no |
| `adsStarted` | `tries`, `seconds` | `AdsInitializer.Announce` (its schema was missing on the dashboard until 11 December 2026, so Unity dropped it for three weeks) | no |
| `adSlot` | `adType`, `place`, `day`, `result`, `reason`, `detail`, `online` (bool) | `InterstitialAdService.ShowAfterLevelThen`: exactly one per between-days ad chance; also `MapScreen.PlayDay` (`earlyDay`) and the coin and treat ads when they come on screen (`AnalyticsLog.AdShown`, result `shown`) | no |
| `adProblem` | `adType` (`ads`, `interstitial`, `rewarded`, `dailyTreat`), `stage` (`start`, `load`, `show`), `reason` (Unity Ads' error name), `detail` (its message, 120 characters), `online` | `AdsInitializer.Failed`, the three ad scripts' load and show failures; once per launch for each (adType, stage, reason) | no |

**Why a play brought no ad (`adSlot`, 11 December 2026, in builds after 2026.12.09).** `result` is one of:

| `result` | Meaning | Lost income? |
| --- | --- | --- |
| `shown` | the ad came on screen (`OnUnityAdsShowStart`; Unity Ads counts an impression there) | no |
| `earlyDay` | a first play of a day before `MapScreen.FirstAdDay` (day 1 since 18 December 2026; days 1 to 3 before) | by design |
| `betweenOff` | a new day's start, or the end of a day, while `NewDayAdsOn` is false (branch, 23 December 2026) | by design |
| `firstDay` | the first day after opening the app (`DayPlayedThisLaunch`) | by design |
| `tooSoon` | under 45 s since the last ad (`MinSecondsBetweenAds`) | by design |
| `removeAds` | Remove Ads is owned | by design |
| `testBuild` | TestFlight build (development data only) | by design |
| `busy` | an ad is already up | by design |
| `offline` | no ad loaded and the phone reports no network | yes |
| `notStarted` | Unity Ads has not started; `reason` = its start error (`AD_BLOCKER_DETECTED`, `INTERNAL_ERROR`, `NO_ANSWER`) | yes |
| `loading` | an ad was asked for and has not arrived yet | yes |
| `loadFailed` | Unity Ads gave no ad; `reason` = `NO_FILL`, `TIMEOUT`, `NO_ANSWER`, ... | yes |
| `showFailed`, `noCallback` | an ad was ready and did not come up | yes |

`place` is `dayStart`, `restart` or `afterDay` (between days), `chapterOpen` (a new chapter's first time, 24 December 2026), `chapterSwitch` (another chapter than the last one, 25 December 2026), `shop` (coin ad), `treats` (treat ad). `online` is
`Application.internetReachability != NotReachable` (`AnalyticsLog.Online`). Offline events are kept by Unity's SDK
and uploaded later, so an offline day shows as events that arrive hours late (`collectInsertedTimestamp` against
`eventTimestamp`). How these are read: `Docs/analysis.md`.

**A new event or parameter:** create it in the Event Manager in BOTH environments before the build ships (Add New,
Custom Parameter, then Custom Event with "Copy event to other environments" = development and "Enable event"
ticked), then send one from the editor and look for it under Event Browser, Valid Events (development). The
Event Browser's list runs about five minutes behind and fills in piece by piece (26 December 2026: `dayFinished`
showed some minutes before the `dayPurse` of the same upload): wait, press Refresh, and open the row's `<>` to read
the parameters. The Event Manager opens only from the sidebar, not by its address.

`day` is the running day index + 1, not the per-chapter number the player sees. Live versions up to 2026.12.17:
chapter 1 is 1-12, chapter 2 13-28. Branch `worktree-recipe-flow`: TestFlight builds 2026.12.20 (0) to 2026.12.21 (2)
had ten-day chapters (chapter 2 from 11); from 2026.12.21 (3) chapters of twelve: chapter 1 1-12, chapter 2 13-24,
chapter 3 25-36, and 25-39 since chapter 3 has fifteen days (23 December 2026, after test build 2026.12.23 (5)). **Since 2026.12.28 every chapter has twenty days: chapter 1 is 1-20, chapter 2 21-40, chapter 3 41-60.** So `day` 25-28 means chapter 2 in 2026.12.17 and older and chapter 3 from the chapter 3 release (2026.12.23, live 24 December 2026 14:45 UTC): split by
app version. A store save moved by `MigrateLiveToTwelveDays` keeps its day numbers 1-24. Chapter 3 days send `dayStarted` from `LevelManager.Chapter3Start` (`foodsOn` lists the truck's foods,
not the cookies) and `dayFinished` from `Chapter3DayDone`. A zero-star day still sends `dayFinished` (with `stars` 0)
though it is not saved as done.

Known gaps, as the code stands: the pause menu's Home (`LevelManager.GoToMap`) records no `dayLeft`;
`dayEarnings` is `ScoreManager.GetCurrentScore()` before the replay factor in 2026.12.17 and older, tips + the day's pay paid
from 2026.12.23 on (`Pay.TipsOnly`); star-tab buys are logged with their star
price in `price`; Remove Ads and 15 Stars purchases are not logged. `adWatched` is sent only when an ad ends, and players close the
app to get away from an ad, so about a quarter of Unity Ads' impressions never reach it (27 November to 11 December
2026: 109 impressions, 83 `adWatched`); count ads by `adSlot` with `result = shown` in builds that have it (sent and
uploaded when the ad starts).

## Purchases (`Purchases/RemoveAds.cs`, Unity IAP)

- Products: `com.BetzzzGame.FoodTruckCafe.removeads` (non-consumable) and `...stars15` (consumable, `StarPack.Stars` 15).
- **Unity IAP starts when a day starts and in the Shop:** `RemoveAds.Init()` is called from `LevelManager.Start`
  (since 2026.12.07 (1), code scan C1 of 7 December 2026) and from `ShopManager.EnsureRemoveAdsCard` and
  `EnsureStarPackCard`; it is idempotent, creates the persistent `RemoveAdsStore`, which waits up to 10 s for Unity
  Services and calls `UnityPurchasing.Initialize`.
- Remove Ads ownership is the PlayerPrefs flag `ftc_ads_removed` (`RemoveAds.Owned`), set by `ProcessPurchase` or, in
  `OnInitialized`, when the product has a receipt. After a reinstall the flag is rebuilt as soon as the first day
  starts (the store answers within seconds). Only a Restart in the first seconds of that day could still
  show an ad before the answer.
- 15 Stars: `ProcessPurchase` adds the stars (`SessionManager.AddBoughtStars`), then stores the transaction id in
  `ftc_starpack_done` (the last 20) so a repeated delivery is not paid twice; with no active session it returns
  `Pending` and the store delivers again later.
- The shop shows the $ tab, the cards and Restore only while `RemoveAds.Available` / `StarPack.Available`.
- Restore: `RemoveAds.Restore` → `IAppleExtensions.RestoreTransactions`.
