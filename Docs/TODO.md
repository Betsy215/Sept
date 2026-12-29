# TODO

Open items as of 28 December 2026, night. Version 2026.12.28 (3) is with Apple since 10:06 pm PST that day; the live game is 2026.12.25 (0), both from branch
`worktree-recipe-flow`. The report's Next and Current hold the owner's asks; this file holds what is left over in the code and the store. Done items are
removed (git history and `Docs/history/` keep the record; the list before this release: `Docs/history/TODO_now_2026-12-28_before_release.md`).

## Now

- [ ] **2026.12.28 (3)** (`Docs/ios-testing-and-release.md` section 6): waits for Apple's review and releases by itself on approval. On the day it goes live: Apple's lookup and
  `asc_release.py 2026.12.28 status`; header E3 on the live version's page ("1 of 1 Header Asset", else pick it again and Publish: the owner's standing yes); the report's
  first line, `Docs/MANUAL.md` section 1; the next test build takes its build day as the version.
- [ ] **The icon-only test goes back to Apple** when one of the two review places is free (the owner's yes, 28 December 2026: it was taken back only to let the release in): `asc_ppo.py submit --icons`,
  then `status --icons`; a row in `Docs/analysis-log.md` section 2.
- [ ] **First analysis on 2026.12.28:** `players.py` and `players.sql` know the 20-day layout since 28 December (days of older versions are turned into the new numbers, star lines
  and the coin video by version, coins and stars in hand from `dayPurse`). The ad check C1 in `checks.sql` too;
  `period.sql` lists raw days: chapter 2 starts at day 21 (13 before), chapter 3 at 41 (25). Watch: do players come through chapter 1's higher door (25 stars, $ 500), and do the snowflakes ever cost a guest?
- [ ] **Chapter 4** (report section 8, ticks `c4.*`): a city street, coffees from the truck's window; `Store/chapter4_2026-12-27`. Its place on the map, locked, waits for a pick of painter
  and place (`Store/map_ch4_2026-12-27/place.py`); then built grey under a padlock, a tap says "Coming soon", the MORE SOON sign moves to the lower branch, `Chapter.Count` stays 3.
- [ ] **App Store event "Winter Cabin Cafe Opens"** (id 6851866704): with Apple's review since 25 December 2026; shows 27 December 14:00 UTC to 27 January 2027. `asc_event.py status`, once a
  day with the analysis. If Apple refuses it: a proposal on the report, nothing sent again without the owner's word. The nomination's text is approved (24 December) and waits for the
  next chapter's theme and month (`Store/event_2026-12-24`).
- [ ] **Icon-only store test** (A red icon, B sky icon, half each): with Apple's review since 26 December 2026. `asc_ppo.py status`; `start --icons` if it is approved without a start
  (`Docs/ios-testing-and-release.md` section 5). Ending or changing it: the owner's yes.
- [ ] **Cabin decorations: the owner decides later** (24 December 2026: "don't ship in game yet. I still need to decide later"). In the shop since 2026.12.28: the snow globe and the winter dolls.
  Kept on the report's list then: S1 `c13_village`, S17 `g12_carousel`, W2 `c10_stockings`, W3 `c11_picture`, C1 `c06_cat`, C3 `c19_bunny`, C5 `g09_kitten`, all in
  `Store/cchapter_2026-12-24_deco/items` ("remove these", 27 December: off the report). The code (`CabinDecor`) stays; the eight as built: commit `37dc0eb9`.
- [ ] **A replayed day's menu, two small things** (review of 28 December 2026, seen by reading the code): with choux or cake held and the bread basket moved to the counter's left
  end, a replay of chapter 1's days 1 to 4 brings the old whisk back at its place, over the basket, and the kitchen then stands at its first places for that day (the kept
  one is untouched); and from the last customer's leaving to the end card (3 s) the kitchen already shows the next day's things.
- [ ] **Not verified on a device:** the ad before a star day; the move of an old save (2026.12.17 or 2026.12.25) into the 20-day chapters (tested in the editor only). Watch the analysis:
  players stuck at a day, days played by version.
- [ ] **Players stuck on a day without a star:** watch it in the daily analysis (one star: 55 % of the day's line, 40 % in chapter 3).
- [ ] **Local main checkout behind GitHub.** `FoodTruckCafe/` is open in the owner's Unity editor and still at `e8568af8`; main on GitHub is the store build of 2026.12.23 (`c522f7c8`); the live
  game is the branch. `git pull --ff-only` there when the editor is closed; whether main is brought up to the branch is the owner's word.
- [ ] **Recipe demos on the Visuals page** are the films of 24 December (older room, glasses and plates). Film them again when the owner asks.
- [ ] Idea (report, 25 December 2026, cleared without a tick): a log line just before an ad opens, so an ad the player closes the app on is in our own data (`InterstitialAdService`). Not built.
- [ ] **iPad, not looked at:** the recipe cards, the stars tab, the unlock card, pause, settings, the tutorials of chapters 1 and 2.
- [ ] Pink first on a mitten when both mittens are open (from day 7): stripes when the customer at the counter wants a
  striped mitten, the pink coat when they want the pink one; with neither or both ordered, the coat, which turns to
  stripes when yellow or blue is added (told on the report, `qa.start1223.words`).
- [ ] Sounds `Chapter3/sfx/trash` and `stir` have no file (stand-ins play; the cocoa's pour uses `sprinkle`).
- [ ] **Chapter 3, small:** a seated customer who is never served keeps their table for the rest of the day (the snowflakes are only for the counter); with one table nobody else
  sits down that day. The day ends at 110 s at once; a customer still at the counter is not counted (`Chapter3Proto.Update`).
- [ ] **Chapter 3, art still open** (`Docs/chapter3-prototype.md`):
  - Seated sprites (`Resources/Customers/Winter/Sit`, `Store/characters/seated_2026-12-21/notes.md`): the Chef's apron
    differs between rest and bite; a sliver of the Businessman's collar; the Kid's pale hand; the bite pose holds no
    cookie (`Chapter3Proto.SitBite` shows an empty hand at the mouth).
  - Test-only `Chapter3/proto/kitchen.png` (the old test screen's kitchen) shows grass. The screen is unreachable now
    (`Chapter3TestButton.Allowed` false), so players never see it.
- [ ] **Code scans** (`Docs/history/review-2026-12-07-code.md`, `Docs/history/review-2026-12-10-code.md`): C3-C6 and R15 still open
  (minor); fixed on main 10 December: R13 (candy spent on a full customer), R6 / C2 (an ad that never reports its end
  froze the day or Restart: now the game goes on after 90 s). 10 December: no blocker; D1 (handle lesson at either end of the edge) fixed on main, live since 2026.12.17.
- [ ] **Unity IAP 4 is unsupported since 8 June 2026** (Package Manager log, 4.15.1). It works today; a later Unity or
  Xcode step may force IAP 5 (a different API: `RemoveAds`, `RemoveAdsStore`). Plan the move before it is forced.
- [ ] **Hot phones:** Unity 6's `adjustIOSFPSUsingThermalState` (on) drops to 30 / 15 fps when the phone is hot.
  Smoothness only; check once on a warm device.
- [ ] **Privacy label**: App Privacy should list Usage Data / Product Interaction (not linked, not tracking) for Unity
  Analytics (in the game since 16 October 2026); no API, the owner sets it in App Store Connect. Not confirmed yet.

## Ideas, not started (owner's backlog)

- **Update card, two ideas** (11 December 2026, shown on the report, not picked): ask Apple again when the phone comes back online (today `UpdateGate` asks once per launch, so a player who starts offline is never asked); wait 12 hours after a release instead of 36 (`HoursOnStore`; with a release every two days the card is rarely due).
- [ ] Shop item: a clock on the table's back band that shows the day's time left (owner, 17 October 2026).
- [ ] Roll cake (owner's spec of 15 November 2026: the oven bakes a roll, a tap cuts a slice, serve cut slices; memory
  note `roll-cake-feature`); art waits on the owner.
- [ ] The locked star card Chef (20) says "Coming soon": what it does is the owner's to decide. (The Dining table, 20
  stars, is the cabin's second table since 23 December 2026.)
- [ ] Marketing: keywords, an Apple Search Ads test, short-video clips, cozy-game communities, a featuring request;
  iPhone Duo screenshots before April 2027 (memory note `app-store-page-aso`).
- [ ] Merge Unity's SKAdNetwork id list into `Assets/Editor/IOSPostBuild.cs` (not done; Unity Ads may already add its own).

## Known issues, not fixed (owner's call)

- **Keep the minimum iOS at 15.0 while 2026.11.23 copies are around** (23 November 2026). The update card in 2026.11.23
  does not check the store version's minimum iOS (fixed from 2026.11.24): if a later release needs a newer iOS than a
  player's phone has, a 2026.11.23 copy would show the blocking card with an update the phone cannot install. Same if the
  game leaves a country's store (the lookup asks the US store).
- `Level13Data..Level16Data.asset` are unused (chapter 1 shrank to 12 days), on the branch also `Level29..32`
  (chapter 2 has twelve days); `LevelData.starThreshold1..3` and `ordersPerLevel` are no longer read for stars or the
  day's end. Harmless. The branch keeps unused prototype pictures in `Resources/Chapter3/proto` (heart, star, round and
  man layer sets, tableset, bigcocoa, cocoa_0-4, cocoajar_0-4 (the cocoa jar, replaced by the station's bag on
  23 December 2026), cup_cocoa, oven_done), the unreachable test screen code, and the shop pictures and `CookieShop.Defs`
  entries of three cards no longer sold (`C3ShopPot`, `C3ShopMilk`, `C3ShopPlate`: kept for old saves).
- From the 7 to 8 October review and the 13 October play test, not rechecked since:
  - Leaving a day through Pause, Home keeps the coins earned so far and the day replays; Restart rolls them back.
  - Players from 26.03.29 lost bought coffee upgrades in that build (it never saved them); nothing to recover.
  - Bread and Cake reject a wrong tap silently; other foods buzz.
  - The old click clips (button click, item pickup, Play and Continue) were deleted in February 2026; the cookie crunch
    (`CookiePress`) sounds for every button and obeys Sound Off. No clip: wrong item, level win.
  - Rewarded ad status labels are unassigned in the Shop scene, so they never show.
  - `drag.anim` has an animation event with an empty function name.
  - The ringer switch mutes the game (Ambient audio session). Standard for casual games.
  - Editor only: "AudioManager: Cannot play music. Clip: False" once at menu start; Unity Ads shows a Placeholder ad.

## Leave alone (owner's decision, 7 October 2026)

The game is live and working. These were reviewed and the owner chose not to change them. Do not "fix" them.

- Main menu music set to None in the MainMenu scene (silent menu is accepted).
- Unused packages (Visual Scripting, XR Management, Mobile feature set, 2D feature set extras, Timeline): keep.
- `Assets/Plugins/iOS/NSUserTrackingUsageDescription.plist`: leave (never reaches the export; harmless).
- Choux sprite cropping: needs a device test; stays under Someday.
- MP3 sound effects re-encoded to Vorbis: fine as is.
- Debug flag defaults: leave.
- Buttons under the notch and home indicator: leave for now. `SafeAreaFitter` exists if this changes.
- AudioManager prefab vs scene overrides: fine, not every clip is meant to be wired.
- Hold-to-refill only on Melon (an inactive object): leave. Details in `Docs/history/maintenance_2026-10-07.md`
  (section "Refill system").
- Orphan entries Pie, Mont Blanc and Log Cake in the ScoreManager points table: harmless.
- Kitchen bakes continuing through pause and into the Shop (since 20 to 23 November 2026 the kitchen clock stops on
  pause and `KitchenDay.End` clears the kitchen at the day's end, Restart, Home and the shop's Next).
- Small scene leftovers (missing script on the MainMenu Canvas, dead Inspector call on the kitchen back button,
  silent pause button, unreferenced scripts): leave unless they break something.
- Upgrade shop items are one-shot by design.

## Clean-up ideas (not to do without the owner)

- `StartArrangementPhase` runs twice per level load (harmless, guarded).
- Money state lives in both `ScoreManager` and `SessionManager`; new money features go through SessionManager.
- String identifiers for foods, characters, upgrades and cards; a shared constants class would make renames safe.
- Git history is large (Library was committed early on); only worth rewriting on a fresh clone.

## Someday (needs device testing)

- [ ] Crop the Choux source art (`Untitled_Artwork 5` to `9`) so it can sit at 512 px.

## Test checklist for a release build

Lines for the chapter 3 release (branch) first; the older lines below still hold where they do not clash.

- [ ] Fresh install: the tutorial, then the game map with the hand over chapter 1; chapter 1's page; day 1.
- [ ] Recipe cards: chapter 1 days 2 (Juice), 5 (Choux), 8 (Cake); chapter 2 days 1 (Ice cream), 3 (Coconut),
  6 (Cookies), 8 (the big ice cream station, four wells from the morning). None of them in the shop.
- [ ] Zero stars: "NO STAR YET", the next day stays closed; one star opens it.
- [ ] Chapter 1 day 10 star gift; bonus days 11-12 appear at day 10. Chapter 2 day 8 star; its bonus days at day 9.
  Chapter 3: fifteen places on its page, bonus days 13-15 appear at day 12.
- [ ] Game map: chapters 2 and 3 locked at 15 stars and 500 / 1000 coins, either order, also after a finished chapter; unlock card, unlock show; TestFlight shows 100 extra stars.
- [ ] Chapter 3: day 1 the tutorial (with the holding plate and trash can lesson), green tree and pink snowflake mitten (cards), milk only; from day 2 the kitchen arranged
  first; day 4 hot cocoa card, the cocoa station (bag pours, spoon stirs, about 3 s, full mug serves), kitchen cocoa
  bag refills it; one table (two with the Dining table), seated pictures, the bite, the glass or mug gone when they
  leave, wipe and its tip; stars by the day's money (day 1: $ 30 / 24 / 16; shown on the day end card, the hen draws no stars); the kitchen bakes onto the trays; evening and
  night, snowy kitchen window; day-end card, shop with chapter 3 background and its cards (Big decorating tray after day
  2, Extra mug after day 4, Third oven after the second, Big baking sheet); Restart, Home.
- [ ] Shop in each chapter: every card listed, the others locked with their chapter.
- [ ] Old save (a 2026.12.17 player in chapter 2): days, stars, coins and purchases kept after the update.

- [ ] Fresh install: tracking prompt once; the tutorial plays (apple tree tap, kitchen swipe); Let's go opens the map.
- [ ] Day 1 has no arrangement; day 2 shows the arranging lesson; no ad before day 3, one after Play from day 3.
- [ ] Two customers, thinking dots, flowers wilt and refill on each serve; receipt tip levels right; the receipt flies
      to the hen (chapters 1 and 2 since 23 December 2026 night; on Day 0 it waits for the tip note first).
- [ ] Day ends after the clock and the last customer; dusk and night on the way; stars by customers served.
- [ ] Kitchen: ovens and the picker, choux and cake flow (mixer, board), arranging (red blocks Ready); stops at day end.
- [ ] Day 3 candy gift once; candies in the shop after day 3.
- [ ] Day 9: the star card, chapter 2 opens on finishing it; bonus days revealed once.
- [ ] Chapter 2: gift flower, ice cream wells, cones and waffle machine, blender refill, coconuts.
- [ ] Shop: tabs, NEW tags, eaten cookie, book (journal, staff, cookies); $ tab and Restore on device.
- [ ] iPad and iPhone SE: hen, handle, pots and jar in line, nothing off screen.
- [ ] Daily Treats pays on the next Continue; kill the app mid-chapter, reopen, Continue: map and stars right.

- Ideas kept from the report's Backlog (moved here 1 December 2026, when the owner asked for a report with only chapter 3 and the release):
  - Sky cookie truck picture (icon 6): kept for another use
  - Ask for a rating sooner: after the first 3-star day.
  - Fewer early ads: none right after a 1- or 2-star day.
  - Winter chapter on the App Store: feature request and an In-App Event.
  - Search words: "cooking game", "bakery" in the subtitle; all 100 keyword letters.
  - Rewarded ads players want: double coins at the day end, retry with extra time.
  - More ad networks for better pay in Asia.
  - Store page in Indonesian, Vietnamese and Thai.
  - Short videos, a Reddit post and a press email at the winter launch.
- **Owner's decisions, 8 December 2026 (report ticks):** balance of chapter 1 days 6-10 (B1 of Docs/history/review-2026-12-07-playtest.md): **keep as it is** (cur.bal1207.keep). Unity 6 + Xcode 27 TestFlight build 2026.12.07 (2): **looks good, use it from the next release** (cur.sdk1207.good): merge branch `sdk27-unity6` into main.
- **Parked 7 December 2026:** semi-realistic customer art (semi clay etc.); the owner said "never mind". Samples in ../Store/characters/style_2026-12-07.

## 23 December 2026 night (branch worktree-recipe-flow)

- **Store build switch: DONE** (`Chapter.StoreBuild`, `Chapter.TestExtras`; first used for 2026.12.23 (11)). Off in a
  store build: `SessionManager.TestStars`, `GiveTestMoney`, the map's SHOP and COOKIES buttons,
  `Chapter3Proto.TestAllCookies`, `TestTutorialSkip.Allowed`, `LevelManager.ShowServedCountForTesters`. Left on the
  receipt check on purpose: Unity test ads, no interstitials, the development analytics environment. The steps:
  `Docs/ios-testing-and-release.md` section 2, step 0. Remember to set it back to false after every store build.
- **Bug scan of rounds 6 to 10 (23 December night), fixed in round 11:** the cleaned-table tip showed no receipt and
  left an empty "ScorePopup" object (`SimpleScorePopup`, the `NextExact` branch returned before the receipt was built);
  the NEW labels were never cleared on chapter 3 days (`ClearNewToArrange` now in `Chapter3Proto.ArrangeDone`).
  **Still open, small:** (a) latent: `GamePhaseManager.Start` always runs `StartArrangementPhase`; if it ever ran after
  `LevelManager.Start` a chapter 3 day would fall back to ARRANGEMENT (today it runs first; fix idea: in
  `PlayWithoutTable` also set `firstDaySkipped = true`); (b) `MapScreen.CameFromDay` is never set true (dead branch).
- **Ads:** `InterstitialAdService.NewDayAdsOn` false for this release (owner). A retry from the map of a day not yet
  finished counts as a new day (no ad); say so if the owner asks.
- **Holding plate name:** the owner was not sure of the word; "holding plate" is in the tutorial and the docs, code
  names keep `plate` / `PlateOn` / `C3ShopPlate`.
- **Double tap on a part-made cookie** with an empty hand now moves it to the plate (it shook before); watch the
  owner's test notes for accidental moves.
