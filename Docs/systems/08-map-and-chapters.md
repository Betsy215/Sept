# 08 Map and chapters

> **On the branch since 27 December 2026 (not live): 20 days a chapter.** `Chapter.DaysPerChapter = {20, 20, 20}`, day indexes
> 0-19, 20-39, 40-59; days 19 and 20 of every chapter are star days (`Chapter.IsStarDay`): a star on the level map
> (`MapScreen.IsStarPlace`, always shown, `Stars` / `StarsCh2` / `StarsCh3` hold 20 places each), an ad before them always
> (`MapScreen.PlayDay`), one star at the first opening (`StarDayGiftDue`, `GiveStarDayStar`, `starDayGifts`, the gift card).
> The gift stars of chapter 1's day 10 and chapter 2's day 8 are gone (`Day9StarDue`, `Chapter2StarDue` answer false), and no
> bonus days are revealed any more. A door costs 25 stars (`Chapter2StarPrice`, `Chapter3StarPrice`) and 500 / 1,000 coins.
> Saves: `SessionManager.MigrateToTwentyDays`. Where the text below says 12 or 15 days, day 10 or day 8 star days, bonus days
> or 15 stars, it describes the live game (2026.12.25). The balance: `Docs/balance-20-days.md`.

Last verified against the code: 21 December 2026, branch `worktree-recipe-flow` (the chapter 3 release); chapter
lengths, which chapter is open and chapter 3's days on 23 December 2026. Paths are under `Assets/Scripts`. The live
game's rules (up to 2026.12.17) are in the last section.

## Chapters (`Map/Chapter.cs`)

- `DaysPerChapter = { 12, 12, 15 }`. Chapters 1 and 2: 10 main days and `BonusDays` 2 (owner, 21 December 2026).
  Chapter 3: 12 main days and 3 bonus days (owner, 23 December 2026: "longer than previous ones, maybe around 15 days
  total, 3 of them are bonus days"). `BonusDaysIn(chapter)` = 3 for chapter 3, else 2; `MainDaysIn(chapter)`. Chapter
  3 is the last chapter, so its longer run moved no day index of a save (no migration). `Count = 3` in every build (a
  field, so a recipe can still flip it); `TestChapters` keeps it at least 3 in test builds.
- No chapter field in the save. Everything derives from the **running day index** (0-based): chapter 1 is 0-11,
  chapter 2 12-23, chapter 3 24-38. `Of(dayIndex)` never names a chapter past `Count`; `FirstDay`, `DaysIn`,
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
- Never write 10, 12, 15 or 24 in code; go through `Chapter`.

## Which chapter is open (`Session/SessionManager.cs`)

| Member | Meaning |
| --- | --- |
| `IsChapterOpen(c)` | 1 always. 2: `chapter2Claimed` or a chapter 2 day done. 3: `chapter3Claimed` or a chapter 3 day done. False past `Chapter.Count`. Finishing the chapter before no longer opens it (owner, 27 December 2026: "chapters always needs to be unlocked with star and coins, besides chapter 1"; it did up to 2026.12.25). `KeepOpenChapters` (once on load, `SessionData.openVersion`) keeps open what an older save had open that way. The star shop has no limit for it (owner, the same day: "don't make the star shop change") |
| `StarPrice(c)` | 15 stars for chapter 2 (`Chapter2StarPrice`) and chapter 3 (`Chapter3StarPrice`), in either order |
| `CoinPrice(c)` | Coins as well, since 26 December 2026 (owner: "use both coin and stars to unlock a new chapter ... for three, ask for more coins ... Let's just put a number there and put it on the UI"): $ 500 for chapter 2 (`Chapter2CoinPrice`), $ 1000 for chapter 3 (`Chapter3CoinPrice`). A number to test; how it was set: `economy-2026-12-23.md` section 12 |
| `CanUnlockChapter(c)`, `UnlockChapterWithStars(c)` | Enough `StarsAvailable` and `CanAfford(CoinPrice)`: the coins go first (`DeductScore`), then `starsSpent` += price, the claimed flag saved |
| `TestStars` | 100 in test builds (`Chapter.TestBuild`: TestFlight or development build, never the editor, never with `Chapter.StoreBuild` true), added to `StarsAvailable`. A game that spent test stars and is opened by a store build gets the missing stars added to `starsGranted` once on load (`SessionManager`, after `GiveTestMoney`), so its count is never below zero |
| `OpenChapter2ForTest`, `OpenChapter3ForTest` | Free open, only from the map's `TestOpen` (the editor flag `MapScreen.OpenAllInEditor`) |
| `ChaptersOpen`, `ChaptersStarted`, `ChaptersOpenMax` | Older helpers, still read in a few places |
| `Chapter2OpensAfterDays` = 10 | Kept name: chapter 1's last main day, its star day (`Day9StarDue`: 9 days done, the gift star not given) |
| `Chapter2StarDay` = 8 | Chapter 2's star day (`Chapter2StarDue`, `chapter2StarGiven`) |
| `Chapter2CeremonyDue` | Always false (the ceremony that opened chapter 2 is gone) |
| `CurrentChapter` | Chapter of the save's current day (`Chapter.Of(GetCurrentLevelIndex())`) |

`OnLevelCompleted` moves `currentLevel` to the next day, or at a chapter's last day to the next chapter's first
unfinished day when that chapter is open; a locked next chapter leaves it on this chapter's last day (so the shop after
it still reads this chapter), and the game map opens next; its hand points at the next chapter's lock once the player
can pay (`MapScreen`, `handAt`), at the finished chapter before that.

**Zero-star rule** (21 December 2026): a day that ends with no star and was not done before is not saved as done
(`LevelManager.NoStar`), so the map offers it again; the day-end card says "NO STAR YET" and "Earn a star to open the
next day"; tips stay, Next still goes to the shop. A done day replayed with no star stays done.

## The game map (`Map/MapScreen.cs`, scene `Map`, `BuildWorld`)

The map opens on the game map, unless `EnterChapter` is set (the shop's Next and the pause card's Home set it; the
tutorial's Let's go clears it) and that chapter still has a day to play: then on that chapter's page.

- **The country:** ChatGPT's painting (`Resources/Map/world_map_a`, `_b`, 1500 x 3200, drawn 1.2 times; sized and traced
  by `Docs/tools/worldmap_ai.py`, which prints `WorldRoad`, `WorldStops`, `WorldAreas`) in a ScrollRect, inside a ring
  of far land (`world_far`, `world_edge`) under drifting clouds (`BuildClouds`, `cloud_1..4`, `MapCloudDrift`; painted
  by `Docs/tools/worldmap_far.py`). Since 26 December 2026 two side roads leave the main road to the east and run under
  the clouds (painted into the two tiles from the painting's own road; `Store/map_roads_2026-12-26`: `roadkit.py`,
  `v1.py`, originals in `orig/`; `worldmap_far.py` was run again, so the far land carries them on), and a MORE SOON road
  sign stands by the upper one (`Resources/Map/sign_more`, placed in `BuildWorld` under the clouds at painting point
  1187.5, 1223; the owner's picks "roads 1" and "sign a"). Pinch zoom (`MapPinch`, up to 1.7; the mouse wheel in the editor), opening at 0.88
  on the middle of the three places (`WorldMiddle`). No title, no chapter names.
- **Places:** one tap area per chapter (530 x 400 at `WorldAreas`). Each may carry a raised object
  `Map/place_ch1..3`. Open: a pill with the chapter's stars (x of three a day: / 36, chapter 3 / 45), NEW
  while no day of it is done (chapters 2 and 3), a slow pulse on today's chapter. Locked: a padlock and a price pill
  that shines and pulses once the player can pay.
- **Truck and hand:** the truck stands at the chapter played last (`worldTruckAt`, reset by `ForgetTruck`) with a cream
  outline (`Map/truck_outline`); the tutorial's cookie hand bobs over today's chapter's place.
- **Bottom row:** coins pill, stars pill (`StarsAvailable`), Home. The two pills are `BuildWallet`, drawn the same on
  every chapter's page too (24 December 2026; the pages had the coins alone). A short screen (an iPad, a 16:9 phone: 1920 units
  high against an iPhone's 2346) cannot hold the three places with their tags over the pills at the opening zoom of
  0.88 (chapter 1's "36 / 36" stood half under the stars pill, the iPad check of 24 December 2026): there the map
  opens further out (`WorldFit`, about 0.81) with the places between the top and the pills (`WorldOpening`). A tall
  screen opens as before. Once the player pinches, the zoom is theirs (`worldPinched`).
- **Welcome, once:** a new game's first look at the map (`SessionManager.MapWelcomeDue`: nothing played, not seen)
  shows `WelcomeLines` on the tutorial's taped note, one sentence at a time, a tap anywhere for the next (owner, 24
  December 2026: "use one banner for each sentence instead of all at once"). The truck jumps while "This little truck is
  yours." shows, and only then (`HopTruck`; owner, 26 December 2026); then `MarkMapWelcomeSeen` and the map is
  the player's. No place opens while it shows.
- **TapPlace:** open → the truck drives along the painted road (`WorldPath`, the view follows), then the chapter's page.
  A motor (`Resources/Map/truck_drive`, the owner's pick 4, a tractor, "volume small": `EngineShare` 0.55 of the effects' volume; the wav is
  not in git, `.gitignore`) runs while it moves; the unlock fanfare plays at 0.7 of its volume.
  A chapter opened for the first time has an ad before its page (24 December 2026), and since 25 December every switch to another chapter (`ChapterAd`, `IsSwitch`; `systems/09`).
  Locked → `OpenUnlockCard`: the star and its number, the coin cookie (`UI/tab_coin`) and its number under it,
  pictures in one column, numbers starting on one line, no dollar sign (each red while the player is short of it, as a price in the shop), no words (owner, 27 December 2026: "the icons are clear enough") and one UNLOCK cookie, greyed while either is
  missing; a tap beside the card closes it. UNLOCK → `UnlockChapterWithStars` → `UnlockShow` (padlock pops, chime, sparkles, map
  redrawn with NEW). Refused while a card, a drive, a pinch or a ceremony is running.

## A chapter's page (`Build`)

One page per chapter on its own canvas (1080 x 1920, Expand), pictures in `Resources/Map` (`bg_ch1..3`,
`title_ch1..3`). Star positions, one place per day: `Stars` (Scorpio) and `StarsCh2` (Cancer) 12 each, `StarsCh3`
15 (Capricorn since 26 December 2026, the owner's wish for a zodiac sign like the others; the Big Dipper before: the real stars as they
stand in the sky, evened out, day 1 the horn, 6 the foot, 10 the tail; the line `LineClose` leads from day 15 back to day 2 and comes with
the bonus days; the title is painted by `Docs/tools/ch3map_art.py --title`). A page draws as many days as
its list has places, so a longer chapter needs a longer list. No page arrows (`ChapterArrows` false); a button at the left edge leads back to the game map
(`BackToWorldButton`).

- **Days:** a played day or today can be tapped (`TapDay`): the truck drives there, then `OpenDay` shows the day card
  (day in its chapter, stars, Play, Cancel; "Bonus day!" on a bonus day, `IsBonusDay`). Today's card opens by itself
  (`OpenTodaySoon`).
- **Play** (`PlayDay`): `SetCurrentLevel(day)`, music stops, the between-days ad from day index 1 on or on any replay
  (`FirstAdDay` = 1, pacing in `InterstitialAdService`), then GameSceneOne. On the branch since 23 December 2026 only a
  replay has the ad (`InterstitialAdService.NewDayAdsOn` false; 09-ads-analytics-purchases.md).
- **Test buttons** (`Chapter.TestBuild` or the editor; none in a store build, `Chapter.StoreBuild`): SHOP under the chapter title; on chapter 3's page also
  COOKIES: ALL / BY DAY (`Chapter3Proto.TestAllCookies`, kept in PlayerPrefs, read when a day starts: every design,
  all four trays and all seven creams on any day).
- **Star days:** chapter 1's day 10 (`SpecialDay` = `Chapter2OpensAfterDays` - 1) is drawn as the big star; when it
  is reached the gift card gives one star (`StarGiftCard`, `GiveDay9Star`, `day9StarGiven`). Chapter 2's day 8 is a
  smaller star with its own gift star (`Chapter2StarDue`, `GiveChapter2Star`). Chapter 3 has none.
  While a gift is pending, taps are refused (`Day9Moments`).
- **Bonus days:** the chapter's last `Chapter.BonusDaysIn` days (two; chapter 3 three: days 13-15), hidden until
  revealed once (`RevealBonus`, `MarkBonusShown`, `SessionData.bonusShown`): chapter 1 when day 10 is reached, chapter
  2 when day 9 is reached (its star day done), chapter 3 when day 12 is reached.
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
- Chapter 3 is the cookie cafe, played by `Chapter3Proto` in GameSceneOne: its days below, the play in `systems/02`,
  money and shop in `systems/05`, the kitchen in `systems/04`; `Docs/chapter3-prototype.md` (flow, art, code map; last
  verified 21 December 2026).

## Chapter 3's days (`Chapter3/Chapter3Proto.cs`)

Fifteen days of `DaySeconds` 150 s, no LevelData. One entry per day in `DayMoney`, `DayGuests`, `DayShapes` and `DayCreams`
(`DayCreams` is not read: a cream is on the rack when an open design uses it). A design opens on its `day` in
`Designs` (shape, `steps`, `after`) with a "NEW COOKIE!" card; hot cocoa on `CocoaDay` 4 with a "NEW RECIPE!" card.
After the cards each new cookie is made once on the board by a hand, and the cocoa once in its mug
(`Chapter3Demo.cs`, `NewDemo`, 24 December 2026: the game's own `TapTray`, `TapTool`, `TapBoard`, `TapCocoa`, with
the clock held; the demo's cookie and cup are taken away again). On day 1 the first-day tutorial comes first, with the tree (26 December 2026; the cards came first
until then); when it ends the day starts from the beginning (`FreshDay`: trays, milk,
board, tables, clock and the day's money as at a day's start), then the day's "NEW COOKIE!" cards, the mitten's demo and "We're open!".
**Words during a demo** (owner, 24 December 2026: "just some short ones, for short animation, just one line is fine, for
longer ones, you can do a few"): the tutorials' taped note, `RecipeDemo.Say`: on the kitchen's floor at the bottom, at
chapter 3's counter over the room's floor. One line for juice, coconut, cookies and the blender (`Words`); choux and cake
go on with the oven, the mixer and the board (`CookWords`); a chapter 3 cookie names each cream and the jar as the hand
takes it.
The demo's hand is twice as quick as in the kitchen (`RecipeDemo.Pace` 2: two cookies on day 1 took 37 s, now about 24).

**The shelf clock** (owner, 24 December 2026: "the full circle means a day, so it kind of tracks the progress of how
much time is left"): `Chapter3Proto.ShelfClock` puts `Chapter3/proto/shelfclock_body`, `_passed` and `_hand` on the
shelf right of the hen, over the night picture; `ClockTurn` turns the hand once round per day and tints the part gone.
Design E of six, the snowy cabin (the owner's pick, 24 December 2026) (`Store/clock_ch3_2026-12-24/specs.txt` has every design's measurements): another design = its three
pictures under the same names and its `ClockPivot` / `ClockFoot`.

**The same clock on the table of chapters 1 and 2** (owner, 25 December 2026: "together with the fixed item on the table ... the bottom
of it should line up with the other items"): `Utils/TableClock.cs`, in the back row left of the hen (`TableBackRowAlign`), without the
snow. All three redrawn that day with the thick rough outline of the hen and the pots (`Store/kitchen_redraw_2026-12-25/clock.py`).
Wood, never a white wall (owner, the same evening: "i like the wooden cabin, it looks more like the cabin in chapter 3, don't use white
wall ... the art of the new one you draw looks good, but recolor it"): `clock.py`'s 'cabin' colours are the first clock's own browns, green
hand, blue for the part gone; the white one is kept as `old/v1_*`.

**Chapter 3's sounds, 25 December 2026** (owner): a served cookie = one bite, the shop's crunch (`UI/button_crunch_go`; two at first, "just use one bite"); wiping
a table = `Chapter3/sfx/clean` (candidates and licences: `Store/audio/clean_drive_2026-12-25/SOURCES.md`); refilling the cocoa bag in the
kitchen = the coffee beans' sound (`BeansSound`). The lifted cocoa bag has a whole soft shadow under it (`CocoaAirShadow`).

**The counter bubble stays under the wall shelf** (`bubbleCeiling`, `ShelfUnder`): on an iPad a bubble of two cookies
shrinks to fit (at most to 0.68); a phone has the room and is unchanged.

Steps: digits are creams (0 white, 1 chocolate, 2 red, 3 green, 4 blue, 5 pink, 6 yellow), `j` the decorating jar.

| Day | New that day | Steps | Trays | Stars 3 / 2 / 1 at (the day's money, $) |
| --- | --- | --- | --- | --- |
| 1 | Green tree with ornaments; Pink snowflake mitten | tree `36j`; mitten `50j` | tree, mitten | 50 / 35 / 28 |
| 2 | Gingerbread in a red dress | man `02j` | + gingerbread | 55 / 38 / 30 |
| 3 | White Christmas tree | tree `03j` | 3 | 55 / 38 / 30 |
| 4 | Gingerbread in overalls; hot cocoa | man `03j` | 3 | 60 / 42 / 33 |
| 5 | Cabin with round windows | cabin `16` | + cabin | 70 / 49 / 38 |
| 6 | nothing | | 4 | 70 / 49 / 38 |
| 7 | Striped mitten | mitten `6450` | 4 | 65 / 46 / 36 |
| 8 | nothing | | 4 | 70 / 49 / 38 |
| 9 | Chocolate gingerbread | man `102` | 4 | 75 / 52 / 41 |
| 10 | nothing | | 4 | 75 / 52 / 41 |
| 11 | Snowy cabin | cabin `106` | 4 | 75 / 52 / 41 |
| 12 | nothing | | 4 | 75 / 52 / 41 |
| 13-15 (bonus) | nothing | | 4 | 80 / 56 / 44 |

- **Stars** (`StarsNow`, `MoneyStars`, `EndDay`; since 23 December 2026 night, the owner: "use money to measure stars
  for chapter 3 so we don't have to count customers"): 3 = the day's money reaches `DayMoney`, 2 = 70 % of it,
  1 = 55 % (`StarRule.MoneyLine`, as in chapters 1 and 2; 80 % and more than half until 24 December 2026). A day with
  no star names the tips that open the next day on its end card (`LevelManager.NoStarHint`). The day's money = the tips paid today (`ScoreManager.PaidTipsToday`): the counter's
  $ 1 to 5 by speed and $ 5 for each table cleaned; the day's pay is not in it. The star count follows the money
  all day but the hen draws no stars (`MoneyFlipClock.ShowStars` false); they show on the day end card (`Hud` → `StarProgressBar.Live`). `DayGuests` (6,6,6,7,7,7,7,7,8,8,8,8,9,9,9), the old rule's customers to
  serve at the counter, now only sets the length of the line outside the window (`FillLine`).
- **Where the numbers come from:** the day model (`Docs/tools/c3_star_lines.py` with `c3sim.py`) and a robot's days
  (`Docs/economy-2026-12-23.md`, section 10). Raised on 24 December 2026: with the old lines ($ 30 to 50) an average
  player had three stars every day. Now they have about 30 of 45 stars with one table and 41 with every card; a slow
  player is held up on the later days until they buy some; a careful one has 43 to 45. Day 7 asks less (the striped
  mitten, the hardest cookie). Change a rule: run the model, then `DayMoney` and the Mechanisms page.
- **Cards and demos once:** a day's "New cookie!" cards and their demos are shown the first time only, also when the day
  is tried again (`NewSeenId`, a lesson mark in the save; 24 December 2026). Day 1 keeps them until its tutorial is done.
- Creams go on in any order, each once (`CanAdd`); a cookie is a design when its steps fit it (`Fits`: the `after`
  pairs name creams that lie over others, the jar is last). The green tree is green cream, a yellow cream zig-zag,
  then the jar. The striped mitten takes yellow, blue, pink and white in any order, each as stripes; a part-made cookie
  remembers which design it is shown as (`Cookie.prefer`, `Prefer`): where two designs share their first creams (pink
  on a mitten: the pink mitten's coat, day 1, or the striped mitten's pink stripes, day 7, `mitten_s5`), it is the one
  the customer at the counter is waiting for; with neither or both ordered it is the first in `Designs` (the coat), and
  it turns to stripes when yellow or blue joins it (`Canon`, `StageFile`). Chapter 3 has no star day.

## Before 18 December 2026 (live versions up to 2026.12.17)

`DaysPerChapter = { 12, 16 }`, `Count = 2`; chapter 2 opened after chapter 1's day 9 (`chapter2Claimed` by the map's
ceremony, a chime and the truck driving to the arrow), with day 9's star on a gift card; chapter 2's star day was day 6;
each chapter's last three days were bonus days; the map opened on the chapter of the current day with page arrows; no
game map, no star prices. The day assets were Level1..12 then Level17..32, one per running index.
