# 08 Map and chapters

Last verified against the code: 26 November 2026. Paths are under `Assets/Scripts`.

## Chapters (`Map/Chapter.cs`)

- `DaysPerChapter = { 12, 16 }`, `Count = 2`. `Count` is a field, so hidden work can stay behind it.
- There is no chapter field in the save. Everything derives from the **running day index** (0-based; chapter 2's
  first day is index 12): `Of(dayIndex)`, `FirstDay(chapter)`, `DaysIn(chapter)`, `TotalDays`, `IsLastDay(dayIndex)`.
  The save, `levelStars` and analytics use the running index.
- What the player sees restarts per chapter: `DayInChapter(dayIndex)` (the day card, the in-game label).
- `Art<T>(chapter, name)` loads `Resources/Chapter<n>/<name>` and returns null in chapter 1 (the scene's art stays).
- `LevelManager.allLevels` must hold the days in the same order (Level1..12, then Level17..32).
- Never write 12, 16 or 28 in code; go through `Chapter`.

## Which chapter is open (`Session/SessionManager.cs`)

| Member | Meaning |
| --- | --- |
| `CurrentChapter` | Chapter of the day being played (`Chapter.Of(GetCurrentLevelIndex())`) |
| `DaysDoneIn(chapter)` | Days finished in that chapter: the larger of `chapterDone[chapter-1]` and what `levelsCompleted` implies |
| `Chapter2OpensAfterDays` = 9 | Chapter 2 opens after chapter 1's day 9 |
| `Day9StarDue` | Day 9 is reached (8 days done), its star not given yet |
| `Chapter2CeremonyDue` | Day 9 is done and `chapter2Claimed` is false |
| `ChaptersOpen` | 2 once `chapter2Claimed` is saved, or once chapter 2 has a finished day or chapter 1 is complete (`ChaptersStarted`) |

The chapters run side by side after that: each open chapter has its own next day (`NextDayIn`), and chapter 1's days
10 to 12 stay playable. `OnLevelCompleted` moves `currentLevel` to the next day, or at a chapter's last day to the next
chapter's first unfinished day.

**Recipe-flow branch only (21 December 2026, not on main, in no build):** a day that ends with no star is not
saved as done (`LevelManager.NoStar`: `OnLevelCompleted` is skipped), so the map offers it again; a day already
done keeps its place on a replay. Chapter 3 costs 20 stars on the map once chapter 2 is open
(`SessionManager.StarPrice`). The game map there is ChatGPT's painting (`Docs/tools/worldmap_ai.py`). Details:
`Docs/recipe-flow-plan.md`.

## The map (`Map/MapScreen.cs`, scene `Map`)

Built in code in `Start` → `Build()` on its own canvas (1080 × 1920, match mode Expand); pictures in
`Resources/Map`. One page per chapter (`page`), star positions in `Stars` (12) and `StarsCh2` (16).

- **Opening page:** the chapter of the player's current day, limited to `ChaptersOpen`; chapter 1's page once per run
  while `Chapter2CeremonyDue`.
- **Days:** a played day or today can be tapped (`TapDay`): the truck drives there, then `OpenDay` shows the day card
  (day number in its chapter, stars, Play, Cancel). Today's card opens by itself once the map is up
  (`OpenTodaySoon`), after any pending day 9 moment.
- **Play** (`PlayDay`): `SessionManager.SetCurrentLevel(day)`, music stops, then the between-days ad when
  `day >= FirstAdDay` (1, a running index: no ad before day 1 only; 18 December 2026, was 3 from 7 December, 5 from 29 November), then GameSceneOne. The
  `CameFromDay` branch above it is dead: nothing sets `CameFromDay` to true.
- **Day 9** (`SpecialDay` = 8, chapter 1 only): `Day9Moments` runs from `Start` when something is pending:
  `StarGiftCard` when `Day9StarDue` (→ `GiveDay9Star`: one star in `starsGranted`, `day9StarGiven`), then
  `Chapter2Ceremony` when day 9 is done (→ `ClaimChapter2`: `chapter2Claimed`). While either is pending, taps and
  page arrows are refused.
- **Chapter 2's first visit:** `Chapter2Welcome` when `Chapter2WelcomeDue` (→ `chapter2MapSeen`).
- **Bonus days** (`BonusDays` = 3): a chapter's last three days are not drawn until the day before them is reached;
  then `RevealBonus` plays once and `MarkBonusShown(chapter)` saves it (`SessionData.bonusShown`).
  Chapter 2 (29 November 2026): its bonus days (14 to 16) appear when its star day, day 6, is finished
  (`SessionManager.Chapter2StarDay`). A bonus day's card says "Bonus day!" under the day (`MapScreen.IsBonusDay`).
- **Chapter 2's star day** (29 November 2026): day 6 is drawn as a star (150 units, glow) like chapter 1's day 9; when
  it is reached (day 5 done) the gift card gives one star once (`Chapter2StarDue`, `GiveChapter2Star`,
  `SessionData.chapter2StarGiven`); a player already past it gets the star the next time the chapter 2 map shows.
- **Arrows:** `ShowPage` rebuilds the canvas for another chapter; the next page is open when `ChaptersOpen` allows.
- **Home:** `GoHome` → MainMenu.
- The truck's last spot per page is static (`truckStoodAt`); `ForgetTruck()` is called by `StartNewSession`.

## Chapter-specific behaviour elsewhere

- Foods: `SessionManager.FoodChapter`, `UnlockChapter`, `FixedFood` (`systems/05`, `systems/03`).
- Patience: four flowers and a third more time in chapter 2 (`PatienceMeter.Flowers`, `CustomerManager`).
- Art swaps through `Chapter.Art`: `shop_bg` (`ShopManager.Start`), `cloth` and `cloth_front` (`TableLayer`), `bg_day`
  (`LevelManager.ApplyVisualSettings`), `bg_night` (`DayNightTint`), the beach, palm and coconuts in the kitchen window
  (`Kitchen/KitchenWindow.cs`).
- Chapter 2's first day: `TutorialDirector.Begin2` (`systems/01`).

## Chapter 3 (since 21 December 2026, test builds only)

`DaysPerChapter = { 10, 10, 10 }`; `Count` stays 2 in the store game and is 3 in test builds (`Chapter.TestChapters`).
`Chapter.Of` never returns a chapter past `Count`. A chapter 3 day is played by `Chapter3Proto` inside GameSceneOne
(`LevelManager.Chapter3Start`), not by the truck's table. Map page 2 (`StarsCh3`, `bg_ch3`, `title_ch3`), opening in
test builds through `OpenChapter3ForTest` (`chapter3Claimed`). Everything else: `Docs/chapter3-prototype.md`, last
section. Still to do before a release: its price in stars, its shop, `Count = 3`.
