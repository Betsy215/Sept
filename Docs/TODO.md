# TODO

Open items as of 31 December 2026, morning. The live game is 2026.12.30 (1) since 30 December, 9:22 pm PST, from branch
`worktree-recipe-flow`. The report's Next and Current hold the owner's asks; this file holds what is left over in the code and the store. Done items are
removed (git history and `Docs/history/` keep the record; the list before this release: `Docs/history/TODO_now_2026-12-28_before_release.md`).

## Now

**Development pauses** (owner, 29 December 2026: "pretty much everything I wanted to change I have done"; new chapters "not anytime soon"). Until 5 January 2027 three rounds a day by myself: `Docs/watch-week.md`.

- [ ] **Watch the doubled shop prices** (the owner, 30 December 2026; `Docs/balance-20-days.md` Round 6; live with 2026.12.30 since 30 December, 9:22 pm PST): does the shelf last in the real players' data, and do they reach chapter 3's door ($ 1,000)? First read: the first ten players past day 6 (`Docs/plan.md` section 6).
- [ ] **Watch the two store names** (live since the same minute): `ranks.py` once a day to 6 January, then with the Monday review; read on 27 January 2027 (`Docs/plan.md` 4.3 and section 7).
- [ ] **Chapter 1, days 4 to 7: orders of four come in slowly** (30 December 2026, `Docs/balance-20-days.md` Round 7): built on the branch, robot-tested, kept by the owner (`cur.bal40.ok`, 31 December), NOT in 2026.12.30; next release. Way back: `DayPlan.cs` days 4 to 7 to `Even234`, `days20.py` too.
- [ ] **Chapter 2, days 2 to 7: orders grow as in chapter 1** (1 January 2027, `Docs/balance-20-days.md` Round 8): built on the branch, robot-tested, waits for the owner's tick (card `bal41`), NOT in 2026.12.30; next release. Way back: `DayPlan.cs` Chapter2 days 2 to 7 to `Even234`, `days20.py` too.
- [ ] **Store pictures with larger words and another start of the video** (marketing round of 30 December 2026; ticked "Good" on 31 December): set and video r39 are made (`Store/screenshots/final_r39.py` with `raw_r39`, `Store/video/cut_r39.py`), shown on report card `mk49`. Goes into the store with the next release, on the yes in chat; the video's still picture: `previewFrameTimeCode` 00:00:01:22. Upload: a copy of `Docs/tools/asc_media_r38.py`. The shop and the map were taken again (new prices, 20 days a chapter): `Docs/tools/recipes/r40_store`.
- [ ] **Old files, 48 GB:** the owner ticked "Yes, delete all four" on 29 December; moved to `Desktop/Sept/To delete 2026-12-29` (its READ ME says what). Deleted for good on a yes typed in chat; then report the free space.
- [ ] **The icon-only test is with Apple again** since 30 December 2026, 8:32 am PST (the owner's yes, 28 December: "the test goes back as soon as a place is free"). `asc_ppo.py status --icons` once a day with the analysis;
  a row in `Docs/analysis-log.md` section 2 when it starts. A red icon, B sky icon, half each; `start --icons` if Apple approves it without a start date.
- [ ] **First analysis on 2026.12.28:** `players.py` and `players.sql` know the 20-day layout since 28 December (days of older versions are turned into the new numbers, star lines
  and the coin video by version, coins and stars in hand from `dayPurse`). The ad check C1 in `checks.sql` too;
  `period.sql` lists raw days: chapter 2 starts at day 21 (13 before), chapter 3 at 41 (25). Watch: do players come through chapter 1's higher door (25 stars, $ 500), do the snowflakes ever cost a guest, and does anybody miss a star in chapter 3 (no robot and no real player has so far; if so there too, its lines go up: `Docs/balance-20-days.md`, round 5)?
- [ ] **Downloads** (owner's question, 29 December: none on 27 and 28 December): look at them in every daily analysis; still this low about 4 January: a proposal for the store page on the report (`Docs/analysis-log.md`, 29 December, F22).
- [ ] **Chapter 4: concept art every evening** since 31 December 2026 (the owner: a coffee shop on a busy street, drinks made on the counter). Everything in `Docs/chapter4-art.md`; report section 8. Nothing is built, nothing on the map, until the owner starts it. (30 December: "for chapter 4 ,clear everthing for now".)
  The dropped cards (place on the map, the plan for the city morning, how coffees are made): `Docs/history/report_ch4_cards_dropped_2026-12-30.html`; art in `Store/chapter4_2026-12-27` and `Store/map_ch4_2026-12-27`.
- [ ] **App Store event "Winter Cabin Cafe Opens"** (id 6851866704): **on the store** (`PUBLISHED`, seen on the public page in the US, UK and PH, 30 December 2026, 8:35 am PST), until 27 January 2027, 14:00 UTC. Look in the analysis whether it
  brings visits (1 January 2027: none shown yet). The nomination's text is approved (24 December) and waits for the next chapter's theme and month (`Store/event_2026-12-24`); a second one, for iPhone Duo, is drafted and waits on card `mk52`.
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
  (minor); fixed on main 10 December: R13 (candy spent on a full customer), R6 / C2 (a between-days ad that never reports its end
  froze the day or Restart: now the game goes on after 90 s; a Daily Treats or coin video has no such way out yet). 29 December: nine fixes in 2026.12.29,
  ten more in the afternoon, **on the branch, in no build yet** (`Docs/history/review-2026-12-29-code.md`, second scan; four small things left as they are there). 10 December: no blocker; D1 (handle lesson at either end of the edge) fixed on main, live since 2026.12.17.
- [ ] **Unity IAP 4 is unsupported since 8 June 2026** (Package Manager log, 4.15.1). It works today; a later Unity or
  Xcode step may force IAP 5 (a different API: `RemoveAds`, `RemoveAdsStore`). Plan the move before it is forced.
- [ ] **Hot phones:** Unity 6's `adjustIOSFPSUsingThermalState` (on) drops to 30 / 15 fps when the phone is hot.
  Smoothness only; check once on a warm device.
- [ ] **Privacy label**: App Privacy should list Usage Data / Product Interaction (not linked, not tracking) for Unity
  Analytics (in the game since 16 October 2026); no API, the owner sets it in App Store Connect. Not confirmed yet.

## Ideas, not started (owner's backlog)

- **Update card, two ideas** (11 December 2026, shown on the report, not picked): ask Apple again when the phone comes back online (today `UpdateGate` asks once per launch, so a player who starts offline is never asked); wait 12 hours after a release instead of 36 (`HoursOnStore`; with a release every two days the card is rarely due).
- [ ] Roll cake (owner's spec of 15 November 2026: the oven bakes a roll, a tap cuts a slice, serve cut slices; memory
  note `roll-cake-feature`); art waits on the owner.
- [ ] The locked star card Chef (20) says "Coming soon": what it does is the owner's to decide. (The Dining table, 20
  stars, is the cabin's second table since 23 December 2026.)
- [ ] Marketing: a new store name, subtitle and keywords are proposed (29 December 2026, `Docs/watch-week.md` "Better search words"; the owner picks on card `mk44`, which holds all marketing for the next release, then a yes in chat, then a release); an Apple Search Ads test, short-video clips, cozy-game communities, a featuring request;
  iPhone Duo screenshots before April 2027, proposed for the next release (card `mk52`); try the game in Apple's Duo simulator first.

## Known issues, not fixed (owner's call)

- **Keep the minimum iOS at 15.0 while 2026.11.23 copies are around** (23 November 2026). The update card in 2026.11.23
  does not check the store version's minimum iOS (fixed from 2026.11.24): if a later release needs a newer iOS than a
  player's phone has, a 2026.11.23 copy would show the blocking card with an update the phone cannot install. Same if the
  game leaves a country's store (the lookup asks the US store).
- `Level13Data..Level16Data.asset` are unused; `LevelData.starThreshold1..3` and `ordersPerLevel` are no longer read for stars or the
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

For the game since 2026.12.28 (rewritten 29 December 2026; the older list is in git). Tools: `Docs/tools/recipes/r38` (tutorials, cards, demos), `r39_store`
(pictures), `Docs/tools/autoplay/driver_20.py` and `driver_20c3.py` (a robot through all 60 days), `replay_menu_test.py`, `save_moves_test.py`.

- [ ] Fresh install: tracking prompt once; welcome notes on the game map, the hand over chapter 1, its page, day 1 with the tutorial; no arrangement on day 1, the arranging
  lesson on day 2.
- [ ] Recipe cards and demos: chapter 1 days 2 (Juice), 5 (Choux), 8 (Cake); chapter 2 days 1 (Ice cream), 3 (Coconut), 6 (Cookies), 8 (big ice cream station);
  chapter 3 days 1 to 5, 7, 9, 10. None of them in the shop.
- [ ] Zero stars: "NO STAR YET", the next day stays closed, one star opens it. Stars by the day's tips in every chapter.
- [ ] Star days 19 and 20 of each chapter: drawn as stars from the start, one star at the first opening only, an ad before each.
- [ ] Game map: chapters 2 and 3 locked at 25 stars and $ 500 / 1,000, either order; unlock card, unlock show, one ad at a new or switched chapter; TestFlight shows 100 extra
  stars, a store build none.
- [ ] Ads: every third new day, every star day, every replay and restart; none before the first new day after opening the app (star days excepted), none within 45 s.
- [ ] A replayed day: that day's menu and kitchen, today's arrangement untouched afterwards.
- [ ] Chapter 2: ice cream cups 3 at the start, more in the shop one by one until sold out; bigger cookie batch, faster waffle machine; blender, coconuts.
- [ ] Chapter 3: the tutorial on day 1; four snowflakes over the counter's order (45 s, 70 s for two cookies), the guest leaves after the last; milk, from day 4 cocoa; one
  table, two with the Dining table; wipe and tip; the day ends at 110 s; evening and night.
- [ ] Shop in each chapter: tabs, NEW tags, cards of a locked chapter locked, those of an open one for sale; eaten cookie; journal; $ tab and Restore on a device.
- [ ] Old saves (2026.12.17 and 2026.12.25): days, stars, coins and purchases kept after the update.
- [ ] Kitchen: ovens and the picker, choux and cake (mixer, board), arranging (red blocks Ready); stops at the day's end.
- [ ] iPad and a 16:9 phone (iPhone SE): notes clear of the hand, hen, handle, pots and jar in line, nothing off screen.
- [ ] Daily Treats pays on the next Continue; kill the app in the middle of a day, reopen, Continue: map, stars and coins right.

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
