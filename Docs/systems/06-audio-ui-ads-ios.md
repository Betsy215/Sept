# 06 Audio, UI helpers, scene fades, iOS settings

Last verified against the code: 26 November 2026; test-build lines updated to branch `worktree-recipe-flow` on
21 December 2026. Paths are under `Assets/Scripts`.
Ads moved to `09-ads-analytics-purchases.md`; building and releasing is `Docs/ios-testing-and-release.md`.
(The October 2026 deep note is in `Docs/history/systems_2026-10/`. Its audio clip tables and canvas tables were written
for `AudioManager` and `SceneTransitionManager` code that is unchanged since, but were not re-verified; its ads, Xcode
and version sections are out of date.)

## Audio (`Utils/AudioManager.cs`)

- A persistent singleton with a music source and an SFX source (created in `InitializeAudioManager` when not
  assigned). Clip fields: `mainMenuMusic`, `arrangementPhaseMusic`, `gameplayPlaylist` (two day tracks; the whole day list is `DayTracks`, below), `levelCompleteMusic`,
  `shopMusic`, and the SFX clips (`buttonClickSFX`, `orderCompleteSFX`, `itemPickupSFX`, `levelWinSFX`, `wrongItemSFX`,
  `customerWalkInSFX`, the order and money sounds).
- Who starts music: `AudioManager.OnSceneLoaded` (menu music on a single-mode load of `mainMenuSceneName` when
  `autoStartMainMenuMusic`), `LevelManager` (`PlayArrangementMusic`, `PlayGameplayMusic`, `PlayLevelCompleteMusic`;
  pause stops the music and resume restarts the phase's music), `ShopManager.Start` (`PlayShopMusic`). Scene exits
  call `StopMusic()`.
- **The day's music** (branch, 27 December 2026, the owner: "i want them to be a list, we play one each day then again,
  loop the entire playlist so each day has different musich"): `AudioManager.DayTracks`, seven tracks in a fixed order
  (`#0` Cute music, happy_go_whistle, ukulele_of_siesta, `#1` Piano country music, whistle_ukulele, tropical_marimba,
  sundays_great_adventure; `#n` = the scene's `gameplayPlaylist[n]`, a name = `Resources/Music/<name>`). One track a
  day, looping; `DayTrack()` picks once per `LevelManager` (a pause, the music switch and the kitchen keep it; a replay
  or restart is a new scene and takes the next), the place is kept in PlayerPrefs `ftc.music.daytrack`; a missing track
  is skipped. The same list in all three chapters. The scene's third track (the bird cut, `Assets/Sounds/edited-bird-music.wav`)
  left the list; the file stays in the project, unused. In the live game up to 2026.12.25 a day started at one of the
  scene's three tracks by chance and played them back to back. **The five new tracks are NOT in git** (OpenTracks and
  Pixabay licences forbid passing the files on alone; the repository is public): `Assets/Resources/Music/` is
  gitignored, the masters (WAV at -16 LUFS, made by `make_game.py`, with their `.meta` files: Vorbis quality 0.3,
  streaming, 7.4 MB together) are in `Desktop/Sept/Store/music_2026-12-27/game`, and `Docs/tools/music_check.sh` puts
  back what a checkout lacks; both build scripts run it first. Sources and licences: that folder's README.
- The tutorial days (Day 0 and chapter 2's first-day demo) play no background music (`LevelManager`, `if (TutorialDay)
  return;`, owner 9 December 2026).
- The whole game's loudness: `AudioManager.MasterVolume` = 0.6, set on `AudioListener.volume` at start (owner 9 December
  2026, "slightly lower"; 1 = as before). Ads play outside it.
- **A scene without an AudioListener is silent.** MapScene had none, so no chapter-unlock sound was ever heard there (found
  25 December 2026; in every version up to 2026.12.24). `AudioManager` now puts a listener on the camera of any scene that has none.
  Test sounds with `Docs/tools/recipes/r38/rec7.cs`, which records what the listener hears, not with the log.
- One-shot sounds go through `PlaySFX(clip)`, or `PlaySFX(clip, volume)`; newer features load their clips by name from `Resources/Audio`,
  `Resources/Kitchen` and `Resources/UI`.
- The sound and music switches are saved by `Buttons/SettingsButtonsController.cs` in PlayerPrefs `GlobalAudioState`
  and `GlobalMusicState` (1 = on) and applied through `SetSFXEnabled` / `SetMusicEnabled`.
- Known open items (played twice, unassigned clips, silent menu) are listed in `Docs/TODO.md`.

## UI

- Scene canvases use a 1080 × 1920 reference. Most newer UI is built at runtime by its own class: `MapScreen` (map,
  day card, gift cards), `ShopManager` + `ShopCookies` + `ShopGlass` (tabs, cookie cards, the book), `MenuBook`,
  `TutorialDirector`, `DailyTreats`, `MoneyFlipClock` (the hen board), `StarCelebration`, `UpdateGate`, `CandyGift`.
  Look for the builder class before searching a scene file.
- Player-facing text is hard-coded English in those builders; there is no localisation layer.
- Fonts are loaded by name from `Resources/Fonts & Materials`: `beachday SDF` (map, shop EARNED line) and
  `Delius SDF` (`ShopManager.HandFontPath`, the hand-written panels).
- Buttons: `Buttons/CookiePress.cs` gives the cookie buttons their press and crunch; `ClickPlay`, `ClickContinue`,
  `PauseButton`, `SettingButton` are the older scene buttons. `Utils/Haptics.cs` (with `Assets/Plugins/iOS/Haptics.mm`)
  does the taps on a serve.
- `Utils/SafeAreaFitter.cs` exists for safe-area layouts; `Utils/TableLayer.cs` handles the table's own safe area.
- The red NEW label (`Utils/NewTag.cs`, `Resources/UI/new_tag`): `NewTag.OnUI(rect, middle)` on buttons, tabs, arrows
  (top right corner) and kitchen pieces (middle, since 30 November 2026); `NewTag.OnWorld` on the table's sprites during
  arranging (`GamePhaseManager`, cleared with `NewTag.ClearWorld`). What is new is kept in the save
  (`SessionManager.NoteNew`, `IsNewInBook`, `IsNewToArrange`).
- Two "Preview" classes are the live looks, not drafts: the day-end card plays `LevelControl/DayEndPreview.cs` style 5
  (`DayEndPreview.PreviewStyle`, the owner's pick E of 27 November 2026; 0 would be the old count-down) and the Daily
  Treats card plays `DailyTreats/DailyTreatsPreview.cs` style 3 (`DailyTreats.PreviewStyle`, Spotlight and trail). Edit
  those files to change those cards. `TableLampPreview` and `HangingLightPreview` are editor-only drafts (whole file
  `UNITY_EDITOR`); the night light in the game is `LevelControl/NightLight.cs`. A tap on the bought lamp turns it off and on
  (`LampTap`, `NightLight.Switch`, sound `Resources/Lights/lamp_click`, made here; owner, 26 December 2026): looks only, every night starts
  lit, no tap by day, paused, in a swipe or with the kitchen open; `IceCreamStation.Update` lets a lifted dish be when the lamp is tapped.

## Scene fades (`SceneTransition/SceneTransitionManager.cs`)

`TransitionToScene(name)`: fade out, load, fade in, on its own overlay canvas (sorting order 9999), timed with
unscaled time so it works while paused. A request while a transition is running is ignored; an empty name is
refused; when the manager is inactive the scene loads without a fade. `IsTransitioning()` lets other code wait
(the map's bonus-day reveal does). Created by `SceneTransition/TransitionSetup.cs` in MainMenu.

## Logging and frame rate

`Utils/LogControl.cs`: outside the editor and development builds only warnings and errors are logged.
`Utils/FrameRate.cs`: `targetFrameRate` 60, vSync off.

## iOS project settings that code depends on

- `Assets/Editor/IOSPostBuild.cs` writes `NSUserTrackingUsageDescription` and `ITSAppUsesNonExemptEncryption = false`
  into Info.plist on every export. `Assets/Editor/CommandLineBuild.cs` is the batchmode export entry.
- `Assets/Plugins/iOS/TestFlightCheck.mm` backs `AdsInitializer.IsTestFlightBuild()` (test ads, the
  `development` analytics environment, no between-days ad; on the branch also `Chapter.TestBuild`: 100 test stars,
  `SessionManager.TestStars`; the main-menu test buttons are off there). `Chapter.StoreBuild` (a constant, true only in
  a store build's commit) turns `TestBuild` and `TestExtras` off, because Apple's reviewer passes the same receipt
  check; the ad test mode and the analytics environment do not look at it.
- Notifications: `ProjectSettings/NotificationsSettings.asset` has
  `UnityNotificationRequestAuthorizationOnAppLaunch` = `False` (since 26 November 2026; this is the file the package
  reads, not the copy under `Assets/Editor/com.unity.mobile.notifications/`). The game sends no notifications.
- The version (`bundleVersion`) and build number are set through the recipes in the release guide, never by hand
  here.
