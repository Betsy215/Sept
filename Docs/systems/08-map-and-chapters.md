# 08 Map and chapters

Last verified against the code: 21 December 2026, branch `worktree-recipe-flow` (the chapter 3 release, test build
2026.12.21 (4)). Paths are under `Assets/Scripts`. The live game's rules (up to 2026.12.17) are in the last section.

## Chapters (`Map/Chapter.cs`)

- `DaysPerChapter = { 12, 12, 12 }`: 10 main days and `BonusDays` 2 each (owner, 21 December 2026). `Count = 3` in
  every build (a field, so a recipe can still flip it); `TestChapters` keeps it at least 3 in test builds.
- No chapter field in the save. Everything derives from the **running day index** (0-based): chapter 1 is 0-11,
  chapter 2 12-23, chapter 3 24-35. `Of(dayIndex)` never names a chapter past `Count`; `FirstDay`, `DaysIn`,
  `MainDaysIn`, `TotalDays`, `IsLastDay`. The save, `levelStars` and analytics use the running index; the player sees
  `DayInChapter`.
- `LevelSlotOf(dayIndex)`: which of the scene's `LevelManager.allLevels` a day plays. Chapter 1 plays Level1-12,
  chapter 2 Level17-28 (Level29-32 and Level13-16 unused). Chapter 3 plays no LevelData (its numbers are in
  `Chapter3Proto`; the clamp hands it the last slot, read only by the star bar's setup).
- `Art<T>(chapter, name)` loads `Resources/Chapter<n>/<name>`, null in chapter 1.
- Winter outfits: `IsWinter(chapter)` = chapter 3 only (`WinterChapters`) or `PreviewWinter`. Since 21 December 2026
  chapter 1 no longer wears them in December and January (`HolidaySeason` is still in the code, unused by `IsWinter`).
- `PayFactors` / `PayFactor` are 1 while `Pay.TipsOnly` (the money rule: `systems/05`).
- Old chapter lengths for the save moves: `OldDaysPerChapter` {12, 16, 10} (before 18 December), `MidDays` 10 /
  `MidBonus` 3 (18 to 21 December). A store save (both version fields 0) goes straight to twelve-day chapters
  (`SessionManager.MigrateLiveToTwelveDays`: chapter 1's days and chapter 2's first twelve keep their indexes, chapter
  2's old days 13-16 are dropped and their stars stay spendable as granted stars). A save of the test builds of 18 to
  21 December goes through `MigrateToRecipeFlow` (`flowVersion`) and `MigrateToTwelveDays` (`daysVersion`). Coins and
  purchases are kept; bonus days are shown again.
- Never write 10, 12 or 24 in code; go through `Chapter`.

## Which chapter is open (`Session/SessionManager.cs`)

| Member | Meaning |
| --- | --- |
| `IsChapterOpen(c)` | 1 always. 2: `chapter2Claimed`, a chapter 2 day done, or all 12 chapter 1 days done. 3: `chapter3Claimed` or a chapter 3 day done. False past `Chapter.Count` |
| `StarPrice(c)` | 15 stars for chapter 2 (`Chapter2StarPrice`) and chapter 3 (`Chapter3StarPrice`), in either order |
| `CanUnlockChapter(c)`, `UnlockChapterWithStars(c)` | Enough `StarsAvailable`: `starsSpent` += price, the claimed flag saved |
| `TestStars` | 100 in test builds (`Chapter.TestBuild`: TestFlight or development build, never the editor), added to `StarsAvailable` |
| `OpenChapter2ForTest`, `OpenChapter3ForTest` | Free open, only from the map's `TestOpen` (the editor flag `MapScreen.OpenAllInEditor`) |
| `ChaptersOpen`, `ChaptersStarted`, `ChaptersOpenMax` | Older helpers, still read in a few places |
| `Chapter2OpensAfterDays` = 10 | Kept name: chapter 1's last main day, its star day (`Day9StarDue`: 9 days done, the gift star not given) |
| `Chapter2StarDay` = 8 | Chapter 2's star day (`Chapter2StarDue`, `chapter2StarGiven`) |
| `Chapter2CeremonyDue` | Always false (the ceremony that opened chapter 2 is gone) |
| `CurrentChapter` | Chapter of the save's current day (`Chapter.Of(GetCurrentLevelIndex())`) |

`OnLevelCompleted` moves `currentLevel` to the next day, or at a chapter's last day to the next chapter's first
unfinished day when that chapter is open; a locked next chapter leaves it on this chapter's last day (so the shop after
it still reads this chapter). Chapter 2 is open by then anyway once chapter 1 is complete (`IsChapterOpen`); chapter 3
must be bought.

**Zero-star rule** (21 December 2026): a day that ends with no star and was not done before is not saved as done
(`LevelManager.NoStar`), so the map offers it again; the day-end card says "NO STAR YET" and "Earn a star to open the
next day"; tips stay, Next still goes to the shop. A done day replayed with no star stays done.

## The game map (`Map/MapScreen.cs`, scene `Map`, `BuildWorld`)

The map opens on the game map, unless `EnterChapter` is set (the shop's Next and the pause card's Home set it; the
tutorial's Let's go clears it) and that chapter still has a day to play: then on that chapter's page.

- **The country:** ChatGPT's painting (`Resources/Map/world_map_a`, `_b`, 1500 x 3200, drawn 1.2 times; sized and traced
  by `Docs/tools/worldmap_ai.py`, which prints `WorldRoad`, `WorldStops`, `WorldAreas`) in a ScrollRect, inside a ring
  of far land (`world_far`, `world_edge`) under drifting clouds (`BuildClouds`, `cloud_1..4`, `MapCloudDrift`; painted
  by `Docs/tools/worldmap_far.py`). Pinch zoom (`MapPinch`, up to 1.7; the mouse wheel in the editor), opening at 0.88
  on the middle of the three places (`WorldMiddle`). No title, no chapter names.
- **Places:** one tap area per chapter (530 x 400 at `WorldAreas`). Each may carry a raised object
  `Map/place_ch1..3` (not drawn yet: the painting alone shows). Open: a pill with the chapter's stars (x / 36), NEW
  while no day of it is done (chapters 2 and 3), a slow pulse on today's chapter. Locked: a padlock and a price pill
  that shines and pulses once the player can pay.
- **Truck and hand:** the truck stands at the chapter played last (`worldTruckAt`, reset by `ForgetTruck`) with a cream
  outline (`Map/truck_outline`); the tutorial's cookie hand bobs over today's chapter's place.
- **Bottom row:** coins pill, stars pill (`StarsAvailable`), Home.
- **TapPlace:** open → the truck drives along the painted road (`WorldPath`, the view follows), then the chapter's page.
  Locked → `OpenUnlockCard`: the price, "Unlock with 15 stars?" Yes / No, or "You have x of 15 stars" and "Earn stars
  by serving every customer". Yes → `UnlockChapterWithStars` → `UnlockShow` (padlock pops, chime, sparkles, map
  redrawn with NEW). Refused while a card, a drive, a pinch or a ceremony is running.

## A chapter's page (`Build`)

One page per chapter on its own canvas (1080 x 1920, Expand), pictures in `Resources/Map` (`bg_ch1..3`,
`title_ch1..3`). Star positions: `Stars` (Scorpio), `StarsCh2` (Cancer), `StarsCh3` (the Big Dipper, provisional), 12
each. No page arrows (`ChapterArrows` false); a button at the left edge leads back to the game map
(`BackToWorldButton`).

- **Days:** a played day or today can be tapped (`TapDay`): the truck drives there, then `OpenDay` shows the day card
  (day in its chapter, stars, Play, Cancel; "Bonus day!" on a bonus day, `IsBonusDay`). Today's card opens by itself
  (`OpenTodaySoon`).
- **Play** (`PlayDay`): `SetCurrentLevel(day)`, music stops, the between-days ad from day index 1 on or on any replay
  (`FirstAdDay` = 1, pacing in `InterstitialAdService`), then GameSceneOne.
- **Star days:** chapter 1's day 10 (`SpecialDay` = `Chapter2OpensAfterDays` - 1) is drawn as the big star; when it
  is reached the gift card gives one star (`StarGiftCard`, `GiveDay9Star`, `day9StarGiven`). Chapter 2's day 8 is a
  smaller star with its own gift star (`Chapter2StarDue`, `GiveChapter2Star`). Chapter 3 has none.
  While a gift is pending, taps are refused (`Day9Moments`).
- **Bonus days:** hidden until revealed once (`RevealBonus`, `MarkBonusShown`, `SessionData.bonusShown`): chapters 1
  and 3 when day 10 is reached, chapter 2 when day 9 is reached (its star day done).
- **Chapter 2's first visit:** `Chapter2Welcome` when `Chapter2WelcomeDue` (→ `chapter2MapSeen`).
- **Home:** `GoHome` → MainMenu. The truck's last spot per page is static (`truckStoodAt`).

## Chapter-specific behaviour elsewhere

- Foods by chapter: `SessionManager.FoodChapter` (Bread, Coffee, Apple 1; IceCream, Coconut 2), recipes by day
  (`RecipeDays`, `UpgradeDays`), `FixedFood` (`systems/03`, `systems/05`).
- Patience: four flowers and a third more time from chapter 2 on (`PatienceMeter.Flowers`, `CustomerManager`).
- Art through `Chapter.Art`: `shop_bg` (`ShopManager.Start`; chapter 3 has its own), `cloth` and `cloth_front`
  (`TableLayer`), `bg_day`, `bg_night`, the chapter 2 kitchen window (`KitchenWindow`); chapter 3's snow window
  (`KitchenWindow.Winter`).
- Kitchen by chapter: coffee bags chapter 1 only, blender and waffle machine chapter 2 only (`systems/04`).
- Shop cards locked outside their chapters (`ShopManager.UsableChapters`, `systems/05`).
- Chapter 2's first day: `TutorialDirector.Begin2` (`systems/01`).
- Chapter 3 is the cookie cafe, played by `Chapter3Proto` in GameSceneOne: `Docs/chapter3-prototype.md`.

## Before 18 December 2026 (live versions up to 2026.12.17)

`DaysPerChapter = { 12, 16 }`, `Count = 2`; chapter 2 opened after chapter 1's day 9 (`chapter2Claimed` by the map's
ceremony, a chime and the truck driving to the arrow), with day 9's star on a gift card; chapter 2's star day was day 6;
each chapter's last three days were bonus days; the map opened on the chapter of the current day with page arrows; no
game map, no star prices. The day assets were Level1..12 then Level17..32, one per running index.
