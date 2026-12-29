# TODO

Open items as of 28 December 2026, evening. The live game is 2026.12.25 (0), since 26 December 1:46 pm PST, from branch
`worktree-recipe-flow`; the branch is ahead of it (the report's MVP lists by what). The report's Next and Current hold the owner's asks; this file holds what is
left over in the code and the store. Done items are removed (git history and `Docs/history/` keep the record).

## Now

- [ ] **Release 2026.12.28, the 20-day chapters: prepared, NOT submitted** (28 December 2026; record in `Docs/ios-testing-and-release.md` section 6).
  Everything the entries of 26, 27 and 28 December below call "built, in no build" is in test build 2026.12.28 (0) or (1). Still needed: the owner's look at the
  pictures, video and What's New (report card `rel28`, `cur.rel28.*`) and their "yes, release" typed in chat. Then: `Chapter.StoreBuild` true in the store build's
  commit, `asc_release.py 2026.12.28 create`, `whatsnew`, `reviewnotes store_texts/review_notes_next.txt`, `asc_media_r38.py ... --go`, header E3 on the version page, submit.
- [ ] **After 2026.12.28 is live:** `players.py` / `players.sql` learn the 20-day layout before the first analysis of the new version (days were 12/12/15; a coin video pays 20);
  the new store set replaces the old one on the Visuals page; films there are taken again where the look changed; this section is cleaned of what went out.
- [ ] **Open to the owner, ships as it is without an answer:** `qa33`, a replayed early day keeps only the recipes that had come by that day (today it has them all).
- [ ] **App Store event "Winter Cabin Cafe Opens"** (id 6851866704): sent to Apple 25 December 2026, WAITING_FOR_REVIEW then; shows 27
  December 14:00 UTC to 27 January 2027. Look with `asc_event.py status`; if Apple refuses it, tell the owner on the report with a proposal and
  send nothing again without their word. The nomination's text is approved (24 December 2026) and waits for the theme and month of the next
  chapter (`Store/event_2026-12-24`).
- The owner's twelve play-test notes of 25 December 2026 are done and seen (their ticks, 26 December, 9:02 am: clock, one bite, motor
  good). They are in 2026.12.25. The motor is a Mixkit sound and stays out of git (public repo); `UI/button_crunch_back.wav` (0.1 s, Mixkit
  too, since November 2026) is in it.
- Idea, asked on the report 25 December 2026, Q&A cleared 26 December without a tick: a log line just before an ad opens, so an ad the player
  closes the app on is in our own data (`InterstitialAdService`; today the line comes after the ad). Not built.
- [ ] **For the release after 2026.12.25, built 26 December 2026, shown on the report (`cur.capri26.*`, `cur.plate26b.*`, `cur.lamp26.*`, `cur.truck26.*`):** the night light turns off and on with
  a tap (the owner ticked both choices, built the same day: the beam starts at the light behind the shade and grows over `BeamTopFade` 0.22 units, `NightLight.beamUp`; the shop card says "A cosy night glow. / Tap it on and off"; shown as `cur.lamp26b.*`); the map's truck jumps on "This little truck is yours."; chapter 3 is
  Capricorn (title, `StarsCh3`); the guest's plate shows the ordered cookies, is yellow and lies further back, a small candle (`table_candle`, from
  the drafts of 24 December) stands before it, the mug's handle is cut free (`Store/cchapter_2026-12-26_table`). In no test build yet. The store's preview video shows
  the old Big Dipper map for a moment.
- [ ] **The owner's notes of 26 December 2026, later morning.** Built for the release after 2026.12.25: day 2's tutorial in one order (`85f8716d`), the choux platter with a side
  (`Store/redesign/choux_long/platter_side.py`, `side_frames.py`; `Untitled_Artwork 5..9`), no "in tips for three stars" on the day-end card (it was in the store game since
  2026.12.24; the no-star line stays), no text under the $ 700 star. **Waiting for a pick on the report:** the shop as a window with the journal above it, no arrows (`cur.shop26.*`; mock-ups A, B, C in
  `Store/ui/shop_window_2026-12-26`; the shop's panel is scaled 1 x 0.8, so its cookies are drawn a fifth too flat today), and one style for wood, baskets and china
  (`cur.style26.*`; painters and samples in `Store/style_unify_2026-12-26`: `wood.py`, `basket.py`, `china.py`, `lid.py`, `cocoa1.py`; the baskets have only their full frames).
- [ ] **The owner's notes of 26 December 2026, noon.** Built for the release after 2026.12.25, in no test build yet, shown on the report: the recipe's card and demo come after a day's other
  lessons (`cur.recipe26.*`; chapter 1 day 2, chapter 2 day 1, chapter 3 day 1; `systems/01`); chapter 3's happy jump at the counter and the cashier at a paid counter order and a cleaned table's tip
  (`cur.c3happy2.*`; `Docs/chapter3-prototype.md`, Seats and Money). The owner ticked the recipe order and the lamp as good, and picked hearts over the head for the seat: built the same
  afternoon (`SeatHearts`). **Waiting for a pick:** the style study element by element
  (`cur.style26b.*`; the bread basket's frames 1 to 5 are not painted, the coconuts keep a trace of the old tray, `Images/b.png` is not covered).
- [ ] **The owner's notes of 26 December 2026, afternoon.** Built for the release after 2026.12.25, in no test build yet: the guest's plate in chapter 3 is white again with two thin yellow lines
  (the owner's pick of three), and the Extra mug's $ 1 for a cocoa is out again (every guest leaves $ 5 at the wiped table). **Built the same evening, in no test build yet:** the shop as B2, the white case, with paper price labels
  (the owner's tick `cur.shop26c.t2`; `ShopCase`, `systems/05` "The shop"; pieces by `Store/ui/shop_window_2026-12-26/round3/case_sprites.py`; checked on phone and iPad sizes, all three chapters,
  a purchase, the book, a drag). The owner's look at it: `cur.shop26d.*`.
  **"yes icons" came at 1:32 pm:** the product page test is stopped; the icon-only test (A the red icon, B the sky icon on the live pictures, half each) is with Apple's review since 1:48 pm
  (it had to wait until 2026.12.25 was live: Apple reviews two submissions at a time). `python3 -I Docs/tools/asc_ppo.py status` until it runs, `start --icons` if it is approved without a start
  (`Docs/ios-testing-and-release.md` section 5); tell the owner on the report when it runs. **Waiting for words and a yes ("yes event"):** new text for the App Store event (`qa.event26.note`); it means taking the event back from
  review and sending it again.
- [ ] **The owner's asks of 27 December 2026, evening** (report notes and chat). Built on the branch, in no build:
  **Rewards** (the owner: "let's do 20 for coin video, daily reward do 10-30, from day 1 to day 3, day 4 is a star , then reset and start over"): the shop's coin video pays 20 (`RewardedAdButton`, the Shop scene's `_coinsPerAd`; the button picture repainted to GET 20 COINS, `Store/ui/btn_coins20.py`, the old one beside it); Daily Treats 10 / 20 / 30, day 4 a star alone (`DailyTreats.DayCoins`, the card shows the star and "+1"); the treat video 10 to 30 (Claude's choice to match, box `cur.tune28.ad.keep` to undo). Tested in the editor: day 2 and day 4 of the card, the pending coins and star, the shop button.
  **Earnings per day** (the owner: "i want to tune the earning for each day about the same, not exactly the same but around the same, day 1 and 2 is exception ... a rough estimate t osee if we need to tune it at all"; this replaces the equal day lengths): the estimate is on the report card `tune28`. At the same stars a day pays within 12 % in all chapters (three stars: $ 242-250, 246-256, 255-280), because the day's pay is the same everywhere; Claude's conclusion: no tune. Day lengths stay. **More days** (`cur.tune28.days.*`) is still the owner's to decide.
  **Decoration cards**: the cabin's two read "Decoration" / "For cabin" like the kitchen's (`cur.deco28.*`).
  **The wood in the line of 25 December is in the game** (tick `cur.line27.game`): 20 sprites from `Store/style_unify_2026-12-26/out6/` (coffee tray, coconut tray x 6, cocoa trays x 2, candy jar x 10, the guests' table at twice its old size), the two cocoa tray shadows remade (`install6.py`; the pictures before in `orig6/`). The fifth sample is dropped ("forget this section, use the above section's decision"); the pause card on paper and the house clocks' line were never chosen. Report `cur.wood28.*`.
  **Chapter 3's wall in dark navy** (the owner in chat: "show me a draker blue, like a dark navy kind of opque blye"): three depths as drafts on screenshots (`Store/wall_2026-12-27_navy/navy.py`), report `cur.wall28.*`; nothing in the game before a tick.
  The deco jar and the glass style: answered on the report (`qa.glass27.*`); `Docs/art-style.md` section 7 said the jars were drafts, corrected.
  When the release with these is live: `players.py` counts a coin video as 20 from that version on (`Docs/analysis.md`).
- [ ] **The owner's asks of 27 December 2026, night** (chat and report). Built on the branch, in no build:
  **Chapter 3's day is 110 s** ("ok let's do 110 seconds for chapter 3"; tick `cur.tune29.c3.110`): `Chapter3Proto.DaySeconds`, star lines `DayMoney` $ 35 to $ 55 by `Docs/tools/c3_110s.py` (model: an average player's stars 41.1 -> 41.8 of 45, a day pays $ 262 -> 242); seen in the test editor (day ends at 110 s, night fallen); a robot run of all 15 days is still owed before a release. The owner's tick "Good" (`cur.c3time30.good`, 27 December).
  **Day music** ("i want to add all the new music track on the report into our game ... a list, we play one each day then again, loop the entire playlist"): `AudioManager.DayTracks`, seven tracks, one a day (`Docs/systems/06`); the bird cut left the days; the five new files are not in git (`Docs/tools/music_check.sh`, masters in `Store/music_2026-12-27/game`). The owner's tick "Good, that is what I meant" (`cur.music30.good`).
  **The ice cream cup in the glass style** ("the outlines on it is a little too light"): `Resources/IceCream/dish_back.png`, `dish_front.png`, depth c of three (`Store/glass_style_2026-12-24/dish_2026-12-27`). The owner's tick "Good, keep 3" (`cur.glass30.good`).
  **The shop's lock** ("lock shop item if that chapter is not unlocked yet, if unlcoked, let's allow purchase, even if player is not at that chapter right now"): `ShopManager.ChapterLockReason` (`Docs/shop-chapters-2026-12-21.md`). Seen in the running shop: chapter 3's cards locked in chapter 1's shop while chapter 3 is shut, open there once it is open; chapter 1's cards open in chapter 3's shop.
  **Chapter 3's wall stays as it is:** after three rounds of darker blues (`Store/wall_2026-12-27_navy/navy.py`, `navy2.py`, `navy3.py`) the owner ticked "Keep today's wall" (`cur.wall30.keep`, 27 December). Nothing to build.
  **The 20-day idea** ("i kind of want to make each chapter 20 days. day 19 and day 20 is bonus day, for bonus day we alwyas show ads before these two days and we give one star on each of these two days when these days are clicked on for the first time, so we would draw the map with these two days showing as star instead of red dots"; "i like the current game balnce, so we need to some how adjust prices to match right now"; "with the new design, we will remove the gift star on day 10"). NOT built; my answer with numbers is the report card `cur.tune30.*`. The owner's shop ideas for it: chapter 2 starts with 2 ice cream cups and four more are bought one by one (a card bought repeatedly until its max; the two more flavours stay automatic), a faster waffle machine, a bigger coconut plate, a bigger cookie batch (6 a bake; chapter 2's cookies; its card shows a heart-shaped cookie); chapter 1 has the coffee upgrades; upgrades wanted in all three chapters. After a yes: every day planned on the Mechanisms page, the robot plays all 60, save migration (`Docs/chapters-15-days-2026-12-24.md` section 6 lists the work for 15 days; the same list holds).
  **The owner's thinking on the 20 days, same night** (chat; the report's card `tune31` is Claude's answer, ticks `cur.tune31.*`, nothing built): new recipes in about the first half of a chapter, none in the later days, where the shop carries on; the first shop cards dearer, since the first days hand out new things anyway; coins and stars must be spent, so star shop and chapter doors go up "for sure"; only a few new upgrades, not "every basket"; upgrades and harder days together or not at all ("We either do both or do neither"), harder by bigger orders towards a chapter's end but never a day of only four-item orders; the goal: moderately challenging, three stars "only if they are really good player, but it shouldn't be like too difficult", today's balance kept.
  Claude's answer in short: recipe days stay (last new food day 8 in chapters 1 and 2, day 10 in chapter 3); days 13 to 20 grow by one step of orders; five new upgrades in all (a juice jug in chapter 1, the owner's four in chapter 2); chapter 1's cards $ 220 to 380 (now 130 to 290), door $ 900; chapter 2's old prices stay; stars: door 25, star shop 5 / 20 / 25 / 25; the first 12 days untouched and checked by one robot on both games. The model's weights are in `Docs/chapters-15-days-2026-12-24.md` section 4.
  **The ice cream cup card: BUILT, in no build** ("let's start with 3 cups then, i like your design in shop, its one item and has different versions right? not sepreate items"; then, the same night: "for cups, use gpt, show me the panel when this is opened", "don't forget the animation,,actually for cups, remove the bar under it, just show a single cup, same spriets for all is fine", "for desicton just use extra cup for ice cream, similar to coffee plate, and afte rpurchase, the price changes", "when maxed out, not purchasable anymore"): `ShopManager.EnsureIceCupCard`, `IceCreamStation.CupsOwned`, `SessionManager.KeepIceCreamCups` (`Docs/systems/05`, `Docs/shop-chapters-2026-12-21.md`); the cookie `Resources/Cookies/IceCup.png` (`Store/shop_cup_card_2026-12-27/single.py`; the test screenshots in `built/`, the report pictures by `sheet4.py`). Seen in the test editor: $ 100 -> 160 -> 220, the cookie eaten at each buy, the card gone at six, locked at four cups on the small station ("After day 7"), the station with 3 and 4 glasses; an older save with chapter 2 open keeps six, one without starts at three. Report card `cup32` (`cur.cup32.*`).
  **Owed with it:** chapter 2's star lines were set with 4 glasses; how much harder days 1 to 7 are with 3 is not measured (robot or model), and comes with the 20-day estimate.
  **The 20-day card rewritten on the owner's word** (report `tune32`, `cur.tune32.*`): "It's confusing to read. There's too much content ... just tell me your understanding and what you want to change instead of list things", "The items in order is supposed to be random. We're not supposed to fix it to a certain amount in certain days", "Upgrades is up to when player wants to do it ... this is up to player, not up to us", "don't increase level time later in chapter, this does not count as difficulty increase". Their order of work: "Let's first list out all the upgrades in the shop ... then for the star shop we can decide as well ... then we can do estimation on how much difficulty we need to put into the levels ... let's do this 2 things first". The card now holds only: what Claude understood, the upgrades (in the game, and the four to add for chapter 2), the star prices. The estimate of earnings and difficulty follows their ticks.
  **The 20 days are a GO and BUILT on the branch (27 December 2026, night; in no build; plan and every balance round: `Docs/balance-20-days.md`).** Owner: "for the 20 day refractor, I think it looks much better now. What you understood is correct ... Let's ship the ice cream cups upgrades and faster waffle machine and cookie batch. This is a three updates we have for chapter 2 and no longer adding the coconut plate ... The stars looks good, let's do it. And for the price in shop items and the price to unlock chapter, I want you to first to play test and then decide a price for them ... I want you to have a plan documented ... I want to ship this together with everything else in the next release". Cups: "just keep the three cups together instead of spacing them out" (done). Their note on report card `tune33` (doors mainly stars and reachable well before day 20, today's difficulty stays, chapter 3's door dearer in coins) and "test data should be the source of truth, not my rules ... jsut tell me the result later" are in the balance file, section 1. Built: `Chapter` 20/20/20 with two star days, `MigrateToTwentyDays` (five store saves checked through the real load), the maps' 20 places, the star-day gift and ad, stars 25 / 5 / 20 / 25 / 25, `DayPlan` (order sizes of days 13 to 20), `Chapter2Shop` (waffle 4 s, cookies 6 a bake). Report card `tune35` (`cur.tune35.seen`, `.gem`, `.c3hard`; `tune34` before it). **Balanced and played through, 28 December 2026, 1 am:** the old coin prices stay, new cards 240 and 280, doors 25 stars + $ 500 / $ 1,000, three-star lines: chapter 1 days 13 to 20 $ 48, chapter 3 days 16 to 20 $ 58, 58, 60, 60, 62; two robots through all 60 days.
  **Owed:** the star days' ad seen on a device; chapter 3 is easy for an average player (robot: three stars on 18 of 20 days, as in the live game's model): the player data or the owner's tick decides; the owner's answer on `qa33` (a replayed day keeps its own menu: not built); store pictures of what changed, not the game map (the owner changes it themselves);  the analysis tools count days by chapter and day (`players.sql`, `players.py`: a day index of the store game is not the new one: chapter 2's first day moved from 12 to 20, chapter 3's from 24 to 40). **Exactly what `Docs/tools/analysis/players.py` needs before the first analysis of a build after 2026.12.25** (left alone on 27 December: it must still run on the live version, and the lines may move): `CHAPTERS` (1-20, 21-40, 41-60) with the days of 2026.12.25 and older moved at load (13-24 to 21-32, 25-39 to 41-55), the saved player records moved once the same way, `LINES` by version (20 a chapter; chapter 3's lines of the 110 s day), the door's 25 stars (was 15) and its coins, `COIN_AD` 20 (was 50).
  **Chapter 4's place on the map, locked:** a city street corner by three painters, laid on the map at place 1 with the padlock (`Store/map_ch4_2026-12-27/place.py`, `place/`); report card `ch4map` (`c4.place.*`, `c4.map.*`). Not in the game: after the pick it is built locked (grey, padlock, a tap says "Coming soon"), the MORE SOON sign moves to the lower branch, `Chapter.Count` stays 3.
  **Music** (report note of the same evening: "download al the ones i picked above, put them on the report together with the ones in game"): a download waits for "yes music" typed in chat; asked in the report's Next. Then the five files get players on the Backlog card beside the game's six.
  The 15-day card left the Backlog (ticked seen); the plan stays on the Mechanisms page.
- [ ] **The owner's asks of 27 December 2026, afternoon.** On the report, waiting for ticks; nothing below is built unless it says so.
  **Chapter 4** (report section 8, ticks `c4.*`): the owner's idea: "we will serve in a city area, serve from our truck, meaning the kitchen, the window will have customer coming, they are mainly students, workers, office people rush to work or school, so we mainly sell coffees, milks, simple breakfast or snacks but i mainly want to see all kinds of coffees".
  Claude's plan on the report: the screen is the inside of the truck with the serving window, dawn to nine o'clock, the seven customers in commute clothes, a rush feel, 15 days, Gemini or Virgo; a first sheet of twelve coffees built from eight parts (`Store/chapter4_2026-12-27/coffees.py`). After the ticks: the street and window in three drafts (ChatGPT, Gemini, Claude).
  **One last release, then a long rest** (`cur.tune27.*`; the owner: "i also want to push out one final release and leave it out there for a while ... a tune for mechasim again, adjust the day length to be similar, increase days in chapters, but not sure yet", "the day lengh vary too much betwee nchapters", "we probably need to adjust the daily reward and coin reward amount since we changed the game economy").
  Overtaken on 27 December evening by the owner's own numbers and the earnings idea (entry above). Claude's picks had been: day clocks 70 / 80 / 110 s (chapter 1's days 1 and 2 stay 48 s, chapter 2's day 1 70 s), star lines recalculated, a robot run of every day; 15 days in chapters 1 and 2 without the plan's price rise and new upgrades (the save move needs its own test); coin video 50 to 30, treat video 20 to 40, daily treats 20 / 40 / 60 / 100 and the star. The owner is still thinking.
  **Snow globe and winter dolls** BUILT as shop cards and shelf pieces (`cur.deco28.*`; `systems/05`), in no build. The other seven drawings left the report ("remove these").
  **The wood in the line of 25 December**: chosen and built, see the evening entry above.
  **Music:** the game's own six tracks stand on the Backlog card with players (`report_page/music/`, small copies); the nomination card left the report ("remove this section").
  Cooking Fever's level clock: `Docs/history/cooking-fever-2026-12-26.md` section 8.
- [ ] **The owner's asks of 26 December 2026, evening.** On the report, waiting for ticks:
  **the wall:** stays as it is (tick `cur.wall27.keep`, 27 December 2026); the three bluer drafts are in `Store/wall_2026-12-26`.
  **The wood**, fifth sample, DROPPED on 27 December evening for the line of 25 December (now in the game, entry above); kept for the record (`cur.style27.*`; `Store/style_unify_2026-12-26`: `wood5.py`, `report5.py`, `out5/`), a brush line after "the new strokes are too smooth, less handdrawn, redo it, the line is
  too consistent right now": trays, guests' table, decorating boards, jar lid; the two house clocks' line and the pause card on paper are only proposed. The baskets' style is final ("remmebr this style").
  **The line of 25 December, the one chosen** (`qa.line27.*`; the owner asked where the decorating plate's and the house clock's stroke comes from): kit.py's rough round brush, the first sample's; `wood6.py`, `report6.py`, `out6/`. Claude's pick.
  Line colour rule as before: the wood's colour, 7 degrees redder, brightness x 0.53 on light wood and x 0.29 on dark. At the build the cocoa trays' `_sh` shadows are redone.
  **Cafe music, for later** (the owner, 27 December 2026, on fourteen tracks: "keep the ones i ticked, remove others, don't do anything yet"; fetched only on "yes music" typed in chat; report Backlog `music27`): Happy Go Whistle! (Noru, https://opentracks.com/en/bgm/detail/22045); Ukulele of Siesta (Yoshinori Tanaka, https://opentracks.com/en/bgm/detail/14488); Whistle Ukulele Cute Music (STAROSTIN, https://pixabay.com/music/happy-childrens-tunes-whistle-whistle-ukulele-cute-music-263129/); Tropical Marimba And Ukulele (zec53, https://pixabay.com/music/happy-childrens-tunes-tropical-marimba-and-ukulele-287819/); Sunday's Great Adventure (Noru, https://opentracks.com/en/bgm/detail/21406). **The chapter price** is 500 and 1000 coins and always paid (`qa.coin26c.note`, 27 December 2026: built and tested, `systems/08`); the card shows the two prices without words, and the star shop has no limit (owner, the same day; ticked good).
  BUILT the same evening on ticks, in no build yet, ticked good on 27 December (the trash can an eighth larger since then, `binSize` 146 in `Chapter3Proto`; `cur.bin27.*`): the apple and bread baskets (`basket3.py`, `basket3_bread.py`), chapter 3's window seat 1, table front 4 and the gingham basket as the trash can (`Store/cchapter_2026-12-26_window`, `..._bin/basketbin.py`; the pictures they replaced are in `window/game/orig` and `style_unify/orig`).
  `Images/blackboard.png` is gone since 26 December 2026 (tick `cur.style26c.board`): `Canvas/Board` in `GameSceneOne` keeps its children and its `Image`, switched off and without a sprite; `LevelManager` hides the board at the start of a day as before.
  The player record is new (`Docs/player-data/`, the report's Player data page, `analysis.md` "The player record"); coins and stars held at each day's end come with the next build (event `dayPurse`, on Unity's dashboard in both environments; `systems/09`): once it is live, read it in `players.sql` / `players.py`. The same build sends the foods really in play (`foodsOn`, F37 of `analysis-log.md`; fixed 27 December 2026, compiled, not yet seen in a build).
  The game map's side roads and MORE SOON sign are BUILT (the owner's ticks roads 1, sign a; `systems/08`; the owner's look: `cur.map26b.*`). The shop case is ticked good. The apple basket's napkin and daisies are frame 0's in all eight frames. Cooking Fever study: `Docs/history/cooking-fever-2026-12-26.md` (`qa.cf26.*`).
- [ ] **In 2026.12.25 (0), small:** the welcome lines of chapters 1 and 2 show again after the tutorial's Replay; fixed on the branch the same evening
  (`TutorialDirector.replay`), first in test build 2026.12.25 (1). And once, after the update, a player who has been in chapters 1 and 2 finds the
  table of the chapter not played last at the default places (the old save held one table only); from then on both are kept.
- [ ] **Cabin decorations: the owner decides later** (24 December 2026: "don't ship in game yet. I still need to decide later").
  Their nine, on the report's Backlog: S1 `c13_village`, S2 `c14_globe`, S3 `c08b_two_dolls` (without the ginger man), S17
  `g12_carousel`, W2 `c10_stockings`, W3 `c11_picture`, C1 `c06_cat`, C3 `c19_bunny`, C5 `g09_kitten`, all in
  `Store/cchapter_2026-12-24_deco/items`. The code (`CabinDecor`) stays, without art it makes nothing; when they decide, put the
  pieces and places in `game_art.py`'s SET, run it, paste its rows. The eight as built: commit `37dc0eb9`.
  S2 and S3 redrawn in our style on the owner's note of 27 December ("draw s2 and s3 in our art style and show them on the shelf"): `Store/cchapter_2026-12-27_shelf`
  (`shelf27.py`, `out/globe.png`, `out/dolls.png`, the clock's line of 25 December), on the report as `cur.deco27.*`; on the 1320 x 2868 screen the globe stands at x 667, the dolls at 1022, feet at 358, 152 and 150 tall.
- [ ] **Chapters of 15 days (12 main, 3 bonus): a plan, NOT in the game** (the owner, 24 December 2026: "i am not going to change yet,
  but i might in future"; 26 December, tick: "Good: keep this as the plan"). Not answered: the seven upgrades, the special days, the easier try
  after a day without a star (my pick: yes to all three); ask when it is built. Days, star lines, prices, seven new upgrades, what building it takes: `Docs/chapters-15-days-2026-12-24.md`;
  tools in `Docs/tools/chapters15/`; report: Mechanisms section 8 and a line in Backlog. Build only on the owner's word.
  Played on the final star lines by two robots, 25 December: they hold (typical 118 of 135 stars, slow 60, at most 4 tries a day). My
  suggestion: chapter 3's one-star line $ 6 lower from day 8 on.
- [ ] **Local main checkout behind GitHub.** Main on GitHub is the live game since 24 December 2026 (`c522f7c8`).
  `FoodTruckCafe/` itself is open in the owner's Unity editor and still at `e8568af8`: `git pull --ff-only` there when the
  editor is closed.
- [ ] **Store test (product page, A / B / C)**: running since 22 December 2026 10:43 am Pacific; its numbers come with the
  daily analysis (about 10 am Pacific, cron `31 9 * * *`, re-created each session). A shows the new pictures and video since 24
  December, B (sky icon) still the old ones, so its numbers mix two pages. Ending or changing it: the owner's yes.
- [ ] **Players stuck on a day without a star:** watch it in the daily analysis now that the star lines are higher
  (`Docs/economy-2026-12-23.md` section 10).
- [ ] **Not verified on a device:** the live-save migration (`MigrateLiveToTwelveDays`) on a REAL 2026.12.17 save. Watch the
  analysis (days played by app version, players stuck at a day); ask the owner for a device with an old save if one exists.
- [ ] **iPad:** chapter 2's shop panel is taller than its three rows (V3, stays). Not looked at on iPad: the cookie and
  recipe cards, day end card, stars tab, unlock card, pause, settings, tutorial.
- [ ] **Visuals page behind the game** (`visuals.html`): the store set r35, `preview.gif`, the old maps, day-end card and shop
  cards, `new_panels`, no journal pages. Re-shoot when the owner asks for the page.
- [ ] Pink first on a mitten when both mittens are open (from day 7): stripes when the customer at the counter wants a
  striped mitten, the pink coat when they want the pink one; with neither or both ordered, the coat, which turns to
  stripes when yellow or blue is added (told on the report, `qa.start1223.words`).
- [ ] Sounds `Chapter3/sfx/trash` and `stir` have no file (stand-ins play; the cocoa's pour uses `sprinkle`).
- [ ] **Chapter 3, open points for the owner** (23 December 2026):
  - Days 6, 8, 10 and 12 bring nothing new (the bonus days 13-15 neither): more cookies or shop items wanted?
  - A seated customer who is never served keeps their table for the rest of the day (no patience in chapter 3,
    `Chapter3Proto.Tick`); with one table nobody else sits down that day. Noted, not changed.
  - The day ends at 150 s at once; a customer still at the counter is not counted (`Chapter3Proto.Update`).
  - The day model (`Docs/tools/c3_day_model.py`) bakes 8 s and makes a cocoa in 0.8 s; the game bakes 3 s and the cocoa
    station takes 3 s. With the game's values the counts rise by about 0.3 and two tables cost up to 0.7 of a customer
    (the model says about 0.5). Since 23 December 2026 night the stars go by the day's money (`DayMoney`, from the
    economy check's model, not this one): this file's model no longer sets a rule; bring it to the code or drop it.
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
