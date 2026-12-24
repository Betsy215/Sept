# TODO

Open items as of 24 December 2026, morning (branch `worktree-recipe-flow`; the chapter 3 release, 2026.12.23 (11), is LIVE since 24 December 06:45 PST; the live game is this branch; main on GitHub holds the store build). The report's Next and Chapter 3
hold the owner's current asks; this file holds what is left over in the code and the store. Done items are removed (git history and `Docs/history/` keep the record).

## Now

- [x] **Chapter 3 release (Christmas): LIVE since 24 December 2026 06:45 PST.** Version 2026.12.23 (build 11) from
  branch `worktree-recipe-flow`, submitted 23 December 2026 23:48 PST with the owner's yes; review and release took
  about seven hours (record: `Docs/ios-testing-and-release.md` section 6). 2026.12.17 (0) was live 21 to 24
  December. The follow-ups are the open items below.
- [ ] **Local main checkout behind GitHub.** Main on GitHub is the live game since 24 December 2026 (`c522f7c8`, a
  fast-forward, on the owner's yes). `FoodTruckCafe/` itself is open in the owner's Unity editor and still at
  `e8568af8`: `git pull --ff-only` there when the editor is closed.
- [ ] **Store texts of the next release** (owner's ticks, 24 December 2026): `Docs/tools/store_texts/whatsnew_next.txt` (What's New B)
  and `description_next.txt` (three lines changed), **approved** ("The new texts are good", 24 December 13:28). `asc_release.py`'s
  WHATS_NEW and DESCRIPTION_FILE already hold them; the live page (2026.12.23) keeps `description_2026-12-07.txt`. Two more lines are proposed on the report (`cur.texts1224.two`): recipes and customers come with the days now, not with coins.
- [ ] **The event is BUILT as a draft** in App Store Connect (24 December 2026, owner: "this page looks good, build it"; id 6851866704,
  `Docs/tools/asc_event.py status`). It has no dates and is not sent. **The owner's yes is given** (chat, 24 December 2026: "Shall I send it to Apple with the release, for 31 days?" - "yes"). Send it only once 2026.12.24 is LIVE (Apple reviews it against the newest live version, and its link works from that version on): `asc_event.py dates <start> 31 --go`, `submit --go`, start at least a day ahead.
- [ ] **App Store event "Winter Cabin Cafe Opens"** (owner's ticks, 24 December 2026; **picture: the day version**, chat; start it on the next release's day, up to 31 days): pictures, a mock-up of where it shows and the nomination draft in
  `Store/event_2026-12-24`; the game's link is `foodtruckcafe://` (`iOSURLSchemes`, first in build 2026.12.24 (1)): it only
  opens the game. Created in App Store Connect after the owner's yes in chat; Apple reviews it by itself.
- [ ] **After the release: film the recipe demos again** (owner, 24 December 2026: "remove these recordings, but do
  recordings again after the fix, and move them to visual tab ... do these after we are done with the release"): all
  fourteen, with their words, on the report's Visuals page. Scripts: `Docs/tools/recipes/r38/film.py`, `film3.py`.
- [ ] **Device check of a migrated save.** The live-save migration (`MigrateLiveToTwelveDays`) was never run on a
  REAL 2026.12.17 save on a device; players updating from 2026.12.17 go through it now. Watch the analysis for it
  (days played by app version, players stuck at a day) and ask the owner for a device with an old save if one exists.
- [ ] **Next release** (owner, 23 December night: "tomorrow we will probably do another release, then we can update
  new event section and update other texts if needed"): the store texts (item "Store texts no longer true" below)
  and the event section, with their words and their yes; the owner's answers on the report (star numbers, balance
  options, sounds, tutorial words); the small bugs of build (11) listed below. Version of that day's date.
- [ ] **Store test (product page, A / B / C)**: running since 22 December 2026 10:43 am Pacific (it started itself on
  approval; `Docs/analysis-log.md`); its numbers come with the daily analysis (about noon, cron `7 12 * * *`,
  re-created each session). It keeps running through the release of 2026.12.23 (live 24 December 14:45 UTC): from then on A
  shows the new pictures and video, B (sky icon) still shows the old pictures, so its numbers mix two pages. Ending or changing it: the owner's yes.
- [x] **Header E3 on the live 2026.12.23:** checked 24 December 2026, "1 of 1 Header Asset".
- [ ] **Store texts no longer true** (not changed on 23 December: "don't change other texts, just change what's new").
  Owner: "tomorrow we will probably do another release, then we can update new event section and update other texts
  if needed". For that release, with their words and yes: the description says "unlock new recipes" / "buy new
  recipes" (recipes come by day now), "Match the right oven to each unique bakery item" (any oven bakes any recipe),
  "patience daisies" (check the wording against the game), and nothing about chapter 3 or the game map; the
  promotional text was changed on the live page on 24 December (owner's yes in chat; "Now open: a warm cozy cabin!"). The list is also on the report (Marketing, card `relwhatsnew`). Store words for the place: "warm cozy cabin", not "snowy cabin".
- [ ] **For the owner's morning of 24 December** (check whether each was done; the report's Next says what was):
  a TestFlight test build WITH the testers' extras (2026.12.24 (0), `Chapter.StoreBuild` false); the Game scene
  pictures of the report (`gs_1223`) shot again after round 11; a visual check at iPad size.
- [ ] **The release after 2026.12.23** (the owner's play feedback of 24 December 2026; the report's Current holds the
  cards): built on the branch: stars by tips in chapters 1 and 2, customers by day and no customer traits, recipe and
  cookie demos, words during the demos, chapter 3's fresh day after its tutorial, the ticket receipt, the chalk-glass
  jars, welcome notes on the map, coins and stars on the level maps, an ad every third day, the big decorating tray
  from day 1, chapter 3's day 4 at $ 35 and bonus days at $ 50, iPad V1, V2, V4. The shelf clock is the snowy cabin,
  design E, the owner's pick (`Chapter3Proto.ShelfClock`). The star lines of all three chapters are set after two whole robot games (`Docs/economy-2026-12-23.md` section 10); an ad before a new chapter's first day map; cards and demos of a chapter 3 day once.
- [ ] **In build 2026.12.23 (11), small, found by the bug hunt of 23 December night, not fixed** (none blocks play):
  - Fixed on the branch on 24 December, in the next build: no "chapter complete" after chapter 3's day 15; a launch
    with only chapter 3 days never counted as "a day played" for the ad rule; a tip in a day's last 0.2 s left a
    receipt over the day-end card.
  - A comment at `KitchenArrange.cs:455` does not match the code (cosmetic).
  - iPad layout (24 December): V1, V2 and V4 fixed on the branch (map opening zoom, chapter 3's bubble under the shelf,
    the journal star sticker). V3, chapter 2's shop panel taller than its three rows, stays. Not looked at on iPad: new
    cookie and recipe cards, day end card, stars tab, unlock card, pause, settings, tutorial.
  - Not verified by a run: the live-save migration (`MigrateLiveToTwelveDays`) on a REAL 2026.12.17 save on a device
    (the test checklist's "Old save" line); the start order `GamePhaseManager.Start` before `LevelManager.Start`
    (item (a) at the end of this file).
- [ ] **Report pictures that predate the build** (report audit, 23 December night): `gs_1223/g01`-`g78` (before
  round 11; being shot again), `rel_1223/obj_seats.jpg`, `round10_1223/shadows.jpg`, `days1221/screens.jpg`; on the
  Visuals page (`visuals.html`): the store set r35, `preview.gif`, the old maps, the old day-end card, the old shop
  cards, `new_panels`, and no journal pages. Re-shoot when the owner asks for the Visuals page or after the next round.
- [x] **Chapter 3, round 9 (23 December 2026):** all in: the cocoa trays (`Chapter3/proto/cocoa_tray` 276 x 92,
  `cocoa_tray2` 320 x 82; picture only, the bag and the mugs take the taps), the blue-dot cloth under the milk
  (`milk_cloth`, 246 x 122; a plain towel version is in `Store/cchapter_2026-12-23_round9/art3`), the cleaning cloth
  redrawn whole (`clean_cloth`), the eating table's top at 41 % (the seated waist).
- [x] **Chapter 3, round 10 (23 December 2026 afternoon):** fixed places on the serve table with the trash can at the
  far right, gingham cloth under the milk, deeper cookie trays, plate 5, yellow zig-zag on the green tree, new trash
  can, the big tray's own picture, boards on the cream wall and a half-circle window, milk levels with a moving
  surface, the bubble on the standing customer's head (the head position had been lost in builds 5 and 6), the striped
  mitten in any order. Later the same day: day 1 is the green tree and the pink snowflake mitten (four creams, was
  five; the striped mitten went to day 7 and brings blue), the star shop's Dining table costs 12 stars (was 25) and
  reads "Add one more dining set in the cabin". Scripts and option sheets: `Store/cchapter_2026-12-23_round10`.
- [ ] **Shelf decorations for the shop**: banked for the next release (owner, 23 December 2026: "for this feature,
  let's bank it, we will do in next release"); twelve drafts in `Store/cchapter_2026-12-23_shelfdeco` (report Backlog, K1).
- [ ] The shop card `Cookies/C3ShopBoard` still shows the old stretched board, not `board_big`.
- [ ] Pink first on a mitten when both mittens are open (from day 7): stripes when the customer at the counter wants a
  striped mitten, the pink coat when they want the pink one; with neither or both ordered, the coat, which turns to
  stripes when yellow or blue is added (told on the report, `qa.start1223.words`).
- [ ] Sounds `Chapter3/sfx/trash` and `stir` have no file (stand-ins play; the cocoa's pour uses `sprinkle`).
- [ ] **Chapter 3, open points for the owner** (23 December 2026):
  - Days 6, 8, 10 and 12 bring nothing new (the bonus days 13-15 neither): more cookies or shop items wanted?
  - A seated customer who is never served keeps their table for the rest of the day (no patience in chapter 3,
    `Chapter3Proto.Tick`); with one table nobody else sits down that day. Noted, not changed.
  - The day ends at 150 s at once; a customer still at the counter is not counted (`Chapter3Proto.Update`).
  - The "NEW COOKIE!" cards show on every play of a day not yet done (no seen flag), so again after a zero-star day.
  - The day model (`Docs/tools/c3_day_model.py`) bakes 8 s and makes a cocoa in 0.8 s; the game bakes 3 s and the cocoa
    station takes 3 s. With the game's values the counts rise by about 0.3 and two tables cost up to 0.7 of a customer
    (the model says about 0.5). Since 23 December 2026 night the stars go by the day's money (`DayMoney`, from the
    economy check's model, not this one): this file's model no longer sets a rule; bring it to the code or drop it.
  - `Chapter3Proto.DayCreams` is not read (the rack fills by the open designs).
- [ ] **Chapter 3, art still open** (`Docs/chapter3-prototype.md`):
  - Seated sprites (`Resources/Customers/Winter/Sit`, `Store/characters/seated_2026-12-21/notes.md`): the Chef's apron
    differs between rest and bite; a sliver of the Businessman's collar; the Kid's pale hand; the bite pose holds no
    cookie (`Chapter3Proto.SitBite` shows an empty hand at the mouth).
  - Test-only `Chapter3/proto/kitchen.png` (the old test screen's kitchen) shows grass. The screen is unreachable now
    (`Chapter3TestButton.Allowed` false), so players never see it.
- [ ] **Docs behind the code:** `Docs/chapter3-prototype.md` and `Docs/shop-chapters-2026-12-21.md` are as of
  21 December 2026 (twelve days, ten designs, the cocoa jar, Warm oven, Big cocoa jar). Current: `MANUAL.md` section
  10, `systems/02`, `systems/05`, `systems/08` and the report's Mechanisms page.
- [ ] **Code scans** (`Docs/review-2026-12-07-code.md`, `Docs/review-2026-12-10-code.md`): C3-C6 and R15 still open
  (minor); fixed on main 10 December: R13 (candy spent on a full customer), R6 / C2 (an ad that never reports its end
  froze the day or Restart: now the game goes on after 90 s). 10 December: no blocker; D1 (handle lesson at either end of the edge) fixed on main, live since 2026.12.17.
- [ ] **Unity IAP 4 is unsupported since 8 June 2026** (Package Manager log, 4.15.1). It works today; a later Unity or
  Xcode step may force IAP 5 (a different API: `RemoveAds`, `RemoveAdsStore`). Plan the move before it is forced.
- [ ] **Hot phones:** Unity 6's `adjustIOSFPSUsingThermalState` (on) drops to 30 / 15 fps when the phone is hot.
  Smoothness only; check once on a warm device.
- [x] **Ice cream station overlap** (P1): fixed on main 10 December 2026, live since 2026.12.17 (see Known issues).
- [ ] **Funnel again** after 2026.12.07 / 2026.12.09 have been live 1-2 weeks (report Analysis, real numbers and per
  1,000 impressions, Apple's UTC days).
- [ ] **Privacy label**: App Privacy should list Usage Data / Product Interaction (not linked, not tracking) for Unity
  Analytics (in the game since 16 October 2026); no API, the owner sets it in App Store Connect. Not confirmed yet.

## Ideas, not started (owner's backlog)

- **Update card, two ideas** (11 December 2026, shown on the report, not picked): ask Apple again when the phone comes back online (today `UpdateGate` asks once per launch, so a player who starts offline is never asked); wait 12 hours after a release instead of 36 (`HoursOnStore`; with a release every two days the card is rarely due).
- [ ] Shop item: a clock on the table's back band that shows the day's time left (owner, 17 October 2026).
- [ ] Roll cake (owner's spec of 15 November 2026: the oven bakes a roll, a tap cuts a slice, serve cut slices; memory
  note `roll-cake-feature`); art waits on the owner.
- [ ] The locked star card Chef (20) says "Coming soon": what it does is the owner's to decide. (The Dining table, 12
  stars, is the cabin's second table since 23 December 2026.)
- [ ] Marketing: keywords, an Apple Search Ads test, short-video clips, cozy-game communities, a featuring request;
  iPhone Duo screenshots before April 2027 (memory note `app-store-page-aso`).
- [ ] Merge Unity's SKAdNetwork id list into `Assets/Editor/IOSPostBuild.cs` (not done; Unity Ads may already add its own).

## Known issues, not fixed (owner's call)

- **Keep the minimum iOS at 15.0 while 2026.11.23 copies are around** (23 November 2026). The update card in 2026.11.23
  does not check the store version's minimum iOS (fixed from 2026.11.24): if a later release needs a newer iOS than a
  player's phone has, a 2026.11.23 copy would show the blocking card with an update the phone cannot install. Same if the
  game leaves a country's store (the lookup asks the US store).
- The chapter 2 shop still sells the coffee machine upgrade (650) though coffee is a chapter 1 food (its
  `upgradeFoodType` CoffeeMachine is not in `SessionManager.FoodChapter`). Fix: `{ "CoffeeMachine", 1 }` there, after
  checking nothing else reads it through `IsFoodItemPurchased`. Most players buy it in chapter 1, where it leaves the shop.
  FIXED ON THE BRANCH (21 December 2026): outside chapter 1 the card is locked "Chapter 1" (`ShopManager.UsableChapters`).
- `Level13Data..Level16Data.asset` are unused (chapter 1 shrank to 12 days), on the branch also `Level29..32`
  (chapter 2 has twelve days); `LevelData.starThreshold1..3` and `ordersPerLevel` are no longer read for stars or the
  day's end. Harmless. The branch keeps unused prototype pictures in `Resources/Chapter3/proto` (heart, star, round and
  man layer sets, tableset, bigcocoa, cocoa_0-4, cocoajar_0-4 (the cocoa jar, replaced by the station's bag on
  23 December 2026), cup_cocoa, oven_done), the unreachable test screen code, and the shop pictures and `CookieShop.Defs`
  entries of three cards no longer sold (`C3ShopPot`, `C3ShopMilk`, `C3ShopPlate`: kept for old saves).
- From the 7 to 8 October review and the 13 October play test, not rechecked since:
  - Leaving a day through Pause, Home keeps the coins earned so far and the day replays; Restart rolls them back.
  - Players from 26.03.29 lost bought coffee upgrades in that build (it never saved them); nothing to recover.
  - The item-served sound plays twice per correct serve; several clips are unassigned (button click, item pickup,
    wrong item, level win).
  - Bread and Cake reject a wrong tap silently; other foods buzz.
  - Play and Continue clicks ignore Sound Off.
  - Rewarded ad status labels are unassigned in the Shop scene, so they never show.
  - `drag.anim` has an animation event with an empty function name.
  - Settings panel animator runs on scaled time, so it freezes while paused.
  - The ringer switch mutes the game (Ambient audio session). Standard for casual games.
  - Editor only: "AudioManager: Cannot play music. Clip: False" once at menu start; Unity Ads shows a Placeholder ad.

- **Saved food places drift by the wiggle (found 18 December 2026, not fixed).** Ready saves each food's place while
  it still wiggles (`GamePhaseManager.OnDoneButtonClicked` saves before `StopWiggle`), so a place moves by up to about
  0.01 units a day. Harmless so far; the fix is to stop the wiggle before saving.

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
- [ ] Game map: chapters 2 and 3 locked at 15 stars each, either order (each free once the chapter before is
  finished); unlock card, unlock show; TestFlight shows 100 extra stars.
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

- Kitchen, 30 November 2026 (play test): when the counter is full, the choux tray and the mixer fall back to their places in the opening under the counter, and those two places overlap each other (Def "chouxplate" foot 0.2861, "mixer" foot 0.40): both red until one is dragged. The common case (cake bought after the choux) is fixed in KitchenArrange.FirstCheck; this one needs the mixer's fallback moved right (about 0.45) and checked inside the opening.

- Table, chapter 2: the Coconut that stayed under the ice cream station with seven foods on (play test, 30 November 2026; also live) is FIXED ON MAIN 1 December 2026 (FixedStation.PushOthersOff falls back to the drag rule's free places; checked in the editor: the coconut goes to (1.05, -2.24), Ready lit). Not in build 2026.11.30 (3).
- Kitchen, chapter 2 (play test, 30 November 2026): in build 2026.11.30 (3) a player who bought Choux then Cake in chapter 1 and never arranged meets a red blender and choux tray on chapter 2's first morning. FIXED ON MAIN after the submission (KitchenArrange: `Home`, the red seated tray goes to its own place under the counter when the table is full; checked in the editor), NOT in build (3). Left: in chapter 1 the tray is still seated on the blender's future place (the blender piece does not exist there), so chapter 2 moves it into the opening; and the mixer's fallback still overlaps the tray's.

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
- **P1 of review-2026-12-07-playtest.md: FIXED ON MAIN 10 December 2026.** After "Two more flavours" the station is as wide as the table; a full table then had no free place for the food it covered (checked: 0 of 156 places), and `PushOthersOff` read stale boxes and a drag test with no food list. Now `FixedStation.PushOthersOff` measures fresh boxes, its fallback uses its own box test (`BoxClear`), and when a food still has no place `Repack` places every movable food again, biggest first, each at the free place nearest its own (or leaves all as they were). Editor re-test with `Docs/tools/recipes/pt1207/p1_run.sh`: before the upgrade unchanged; after it no red, Ready on, the Cake above the waffle machine, the bread basket a row up.
- **Owner's decisions, 8 December 2026 (report ticks):** balance of chapter 1 days 6-10 (B1 of review-2026-12-07-playtest.md): **keep as it is** (cur.bal1207.keep). Unity 6 + Xcode 27 TestFlight build 2026.12.07 (2): **looks good, use it from the next release** (cur.sdk1207.good): merge branch `sdk27-unity6` into main.
- **Open, from the 8 December funnel analysis** (report Marketing card mkfunnel, numbers in Docs/history/report_analysis_marketing_2026-12-07.html): icon test old vs new with Apple's Product Page Optimization (both icons in one build; ticks mk.funnel1208.icontest / .oldicon, not answered yet); ideas for keeping players after day 1 (mk.funnel1208.day1).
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
  `PlayWithoutTable` also set `firstDaySkipped = true`); (b) cosmetic: `MapScreen.CheerOpenedChapters` keeps its flags
  in global PlayerPrefs (`ftc_chapter_cheered_<n>`), so after New Game an opened chapter gets no fanfare (fix: delete
  the keys in `SessionManager.StartNewSession`); (c) `MapScreen.CameFromDay` is never set true (dead branch).
- **Ads:** `InterstitialAdService.NewDayAdsOn` false for this release (owner). A retry from the map of a day not yet
  finished counts as a new day (no ad); say so if the owner asks.
- **Holding plate name:** the owner was not sure of the word; "holding plate" is in the tutorial and the docs, code
  names keep `plate` / `PlateOn` / `C3ShopPlate`.
- **Double tap on a part-made cookie** with an empty hand now moves it to the plate (it shook before); watch the
  owner's test notes for accidental moves.
