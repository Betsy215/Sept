# Recipes unlock by day: plan and progress

The owner's decision of 18 December 2026 (chat). Read this first when resuming the work; tick the steps as they land.
The work lives on the branch `worktree-recipe-flow` (worktree `.claude/worktrees/recipe-flow`) until it is merged into
main for the play test in Unity. Nothing here goes to TestFlight or the store without the owner's yes.

## What the owner decided

- "instead of using money to buy everything, i want recipes ... being unlocked along the game, and other things are
  being purchased"; "let's unlock item in the beginning of a day, show a new recipe card - a new UI we need to build".
- Chapter 1 (7 + 3 days): Bread, Coffee, Apple from the start, **chapter 1 only**; day 2 Juice, day 4 Choux, day 7 Cake.
- Chapter 2 (7 + 3 days): Juice, Choux, Cake come along; day 1 Ice cream, day 3 Coconut, day 5 Cookies; Ice cream and
  Coconut chapter 2 only.
- The kitchen hides or shows a food's things by chapter.
- No more choosing foods on the menu ("oven item will never exceeds three"); a menu card stays to look at while arranging.
- Money, chapter 1, "if they play pretty well": coffee machine upgrade, coffee plates upgrade, Yoga, one plant, one or
  two kitchen decorations, at least one extra oven, one more customer; "if play really good, should unlock slightly
  more". After chapter 2 "pretty much everything".
- Settled the same day: nothing affordable after day 1 is fine (Yoga stays $320); "let's make chapter 2 earns less";
  bonus days stay as the reward; the star gift moves to the last main day; existing players keep coins, stars and
  everything bought; foods switched off come back on; every food must fit the table.

## Stage 2: the game map (owner, 18 December 2026, later)

"I want to add a map for the game ... each chapter is a location on the map, and when click into that location, we then
go inside that chapter instead of a sequential map ... player be able to play different levels in different chapter
and the items they purchase helps out different chapters too ... Let's call this game map. I want each chapter to have
its kind of own landscape that looks like that chapter, and the truck drives between ... instead of unlocking chapter 2
later in chapter one, we would need to move this chapter a little forward, or we can add the unlock button on the map
and use stars to unlock chapter".

My picks (told to the owner, on the report card `qamap`, box `qa.map1218.words`):
- Flow: main menu -> game map (locations: picnic park = chapter 1, beach = chapter 2, a closed winter cabin = chapter
  3 "coming soon") -> tap a location, the truck drives there -> that chapter's own day list (today's map, one chapter).
- Chapter 2 opens with an unlock button on the map, paid with stars: 10 stars (my pick). It replaces "chapter 2 opens
  after day N" and the chapter 2 ceremony; chapter 1 needs no unlock.
- Recipes stay tied to their chapter's days; a chapter shows the common recipes the player already has.
- Art: three drafts of the game map (ChatGPT, Gemini, mine) for the owner's pick; code is built on a placeholder.
- The robot play test covers both orders (chapter 1 first; hopping to chapter 2 early).

Steps: G1 [ ] GameMap screen (locations, lock/unlock with stars, truck drive); G2 [ ] chapter day list per location
(MapScreen for one chapter); G3 [ ] chapter 2 unlock moved from days to stars, ceremony and day-N star gift reworked;
G4 [ ] art drafts on the report; G5 [ ] saves: players already in chapter 2 keep it open.

## Numbers behind it (play test of 3 December, `Store/review_2026-12-03`)

- Chapter 1 list: $3,330 (one decoration) to $3,880 (two) at today's prices. Income days 1-7: slower player $3,170,
  perfect $5,000; with three more days $4,760 / $8,010. So chapter 1 prices and pay stay.
- Chapter 2: about $5,900 left to buy after the list; ten days paid roughly $11,000 to $16,000. Needs a pay factor;
  first guess 0.65, set by the robot run.

## Steps

1. [x] `Chapter.DaysPerChapter` {10, 10}; chapter 2 opens after day 7; the 20 day assets chosen and re-spread;
       gift stars, bonus days, lessons, candy day checked.
2. [x] Save migration: old day indexes (12 + 16) to new (10 + 10); stars and bonus-paid lists remapped; coins, stars,
       purchases untouched; a save version field.
3. [x] Recipe grants at the start of a day (`RecipeUnlocks`), with the "New recipe!" card; recipes of passed days
       granted on load.
4. [x] Shop: Juice, Choux, Cake, Cookies, Coconut cards gone.
5. [x] Bread chapter 1 only; kitchen pieces checked in both chapters (18 December: coffee bags hide outside chapter 1,
   `CoffeeInKitchen.Start`; the blender hides outside chapter 2, `KitchenBlender.Apply` asks `IsFoodItemActive`).
6. [x] Menu: no switching; menu card to look at in arrangement; menu lesson removed; all owned foods on.
7. [x] Chapter 2 pay factor.
8. [ ] Table fit: every food of a chapter on the table with all upgrades, both chapters.
9. [ ] Robot play test of both chapters; money table on the report; tune.
10. [ ] Docs (MANUAL, systems, Mechanisms page), analysis checks (day numbers changed meaning from this version on).

## Log

- 18 Dec 2026: plan written; code map requested. Game map added as stage 2 the same afternoon.
- 18 Dec 2026, afternoon: steps 1-4, 6, 7 built on the branch (commits "Recipes by day ...", "Menu book is look-only").
  How it is built: `Chapter.DaysPerChapter {10,10}`, `Chapter.LevelSlotOf` (which of the scene's 28 old day assets a day
  plays), `Chapter.PayFactors {1, 0.55}` (applied in `LevelManager.LoadLevel` on top of the replay half);
  `SessionManager.RecipeDays / RecipesDueAt / GrantRecipe / GrantPassedRecipes / MigrateToRecipeFlow` and the save
  fields `flowVersion`, `recipeCardsSeen`; `Utils/RecipeCard.cs` (Prepare before the day is set up, Run from
  `LevelManager.Start`; the day waits at timeScale 0; the menu, the lessons and chapter 2's demo wait for
  `RecipeCard.Running`); `ShopManager.RemovedCards`; `MenuBook.LookOnly` (no switching, no carousel, no auto-open);
  `SessionManager.IsFoodItemEnabled` always true; `MenuTutorialDue` false; the map's day spots cut to ten per chapter,
  `SpecialDay` = the last main day.
  Tested in a second editor opened on the worktree (see "How to test" below): migration on six made-up saves, the card
  on chapter 1 day 2 and chapter 2 day 1 (then its tutorial), the look-only menu. Robot run `driver_pt1218.py` started.
  Open: step 5 kitchen check (coffee bags in chapter 2), step 8 table fit, step 9 tune `PayFactors`, step 10 docs.
  Known choice to confirm with the owner (report card `curflow`): chapter 2 pays 55 % per order while the painted menu
  stickers show full prices; the other lever is fewer customers a day.

## How to test this branch (the main editor shows main, not this)

- A second Unity editor on the worktree: `cp -Rc <main>/Library <worktree>/Library` (copy-on-write clone), delete
  `Library/EditorInstance.json` and the `*-lock` files, then start
  `/Applications/Unity/Hub/Editor/6000.3.30f1/Unity.app/Contents/MacOS/Unity -projectPath <worktree>`. It joins the same
  bridge; calls must name it: `UNITY_INSTANCE=recipe-flow@<hash> python3 Docs/tools/unity_mcp.py ...` (the bridge lists
  both when no instance is given).
- BOTH EDITORS SHARE ONE SAVED GAME (PlayerPrefs "FoodTruckSession"). The worktree's code rewrites it in the new
  format. The save from before is in `Captures/session_before_recipeflow_1218.json` (worktree) ; put it back with
  `restore_pt.cs` in edit mode before using the main editor's saved game again.
- When the window editor stands on a dialog (every bridge call answers `success:false` with nulls; seen 20 December:
  "Enable Frame Timing Stats" at a build's start, "Packages with Errors" at the editor's start): close it and use the
  editor WITHOUT a window, `bash Docs/tools/editor_nowindow.sh` in the background. Bridge, play mode and the robot
  drivers work in it (no Game view pictures). Open `Assets/Scenes/MainMenu.unity` before Play. Test builds without an
  open editor: `bash Docs/tools/test_build_batch.sh <ver>-<n>`.
- The editor recompiles during play (setting 0, auto refresh on): do not edit C# in the worktree while a robot run plays.

## Log, 18 December, evening

- Slower robot (tag `normal`) played both chapters: chapter 1 $ 3,795 (days 1-7), $ 5,753 (ten days); chapter 2 at 0.55
  $ 6,914, everything bought by its day 7 with $ 2,887 over. `Chapter.PayFactors[1]` set to 0.40. Perfect player (tag
  `fast`) started on 0.40.
- Verified in that run: ten-day maps, day-7 gift star, bonus days reveal, six recipe cards on their days, chapter 2
  without bread/coffee/apple.
- Table fault found and fixed (`FixedStation.PushOthersOff`): a food moved off the fixed station could be placed over
  the table's edge; the clamp slid it back onto its neighbour (Juice + Choux red on chapter 2 day 1). Old fault, also
  on main. Still open (TODO): saved food positions include the wiggle offset (`GamePhaseManager` Ready), a drift of
  about 0.01 a day.
- Stage 2, the game map, built: see `MapScreen` region "the game map". From the menu the game map; after a day the
  chapter's days (`MapScreen.EnterChapter`). Chapter 2: 10 stars (`SessionManager.UnlockChapter2WithStars`). Tested by
  hand in the second editor (locked, too few stars, unlock, drive, chapter 2 page). Placeholder art.
- Chapter 3 play prototype built: `Docs/chapter3-prototype.md`.
- Still to do: perfect player's table on the report; three map drafts; docs (MANUAL, systems, Mechanisms page);
  analysis checks for the new day indexes; kitchen pieces per chapter; restore the old saved game for the main editor.
- Later the same evening: perfect robot (tag `fast`, pay 0.40) chapter 1 $ 6,039 / $ 9,779, chapter 2 $ 6,702; slower robot
  again (tag `normal40`) chapter 1 $ 3,455 / $ 5,506, chapter 2 $ 4,928, the last shop piece after chapter 2 day 9, $ 654
  left. All three runs clean. Game map: back to the map and the chapter 1 tap tested; migration re-run on the six made-up
  saves with the new chapter 2 rule (stars kept, +1 gift star where chapter 2 was earned without it). The main editor's
  old-format saved game was put back (`Captures/session_before_recipeflow_1218.json`).
- 20 December, the owner's notes: (1) game map "should first look like a map, a landscape, then the chapters are small
  areas inside the map, and the map should be bigger than the three chapters": `MapScreen.BuildWorld` now shows one
  painting of 1500 x 3200 (two tiles `Resources/Map/world_map_a/_b.png`, drawn 1.2 times, in a ScrollRect dragged both
  ways), the chapters are tap areas of 530 x 400 on its road with a dashed line in the painting, the truck drives along
  `WorldRoad` (Catmull-Rom, same curve as the painted road) and the view follows it. The painting is my draft
  (`Docs/tools/worldmap.py`, which prints the road for the code); the old placeholder pictures and `worldart.py` are
  gone. Tested: lock, card, unlock, drive to chapter 2 and back, chapter 3 tap does nothing. (2) recipe card: "Now on
  your menu!" removed, Let's go 38 higher. (3) chapter 3 test rebuilt on the sketch with the real pieces:
  `Docs/chapter3-prototype.md`.

- **20 December 2026, second batch:** recipe card shows the food's picture alone (`RecipeCard.Icon`, pictures in `Resources/UI/icons`, cut from the stickers by `Docs/tools/food_icons.py`; no sticker, no price). Game map: pinch zoom (`MapPinch`, from the map's whole width to 1.7 times; mouse wheel in the editor) and, in test builds only, every chapter open (`MapScreen.TestOpen`, `SessionManager.OpenChapter2ForTest`; chapter 3 opens the chapter 3 test). Test build 2026.12.20 (0) uploaded from this branch at 11:27 am (`wtbuild.sh` shape: `test_build.sh` with the worktree's editor). Owner's money idea (tips + a day's pay by stars, no food prices): my view is on the report (card `qaecon`, ticks `qa.econ1220.go` / `.words` / `.seen`); nothing built.

## Log, 20 December

- Test build 2026.12.20 (0) at 11:30, 2026.12.20 (1) at 13:41 (chapter 3 third batch, `Docs/chapter3-prototype.md`);
  build 1 went through the window-less export.
- MONEY RULE CHANGED on the owner's tick (`qa.econ1220.go`) and note ("we made a big change to the game economy ...
  just change it"): tips and a day's pay, prices at about a third. All of it in `Docs/systems/05-scoring-session-shop.md`
  (section Money). In no build yet; a build needs the owner's yes.
- Robots with the new money (window-less editor, logs `Captures/pt1218/pt_tipsn_*`, `pt_tipsf_*`): slower player chapter 1
  $ 1,508 (stars 2,1,2,1,1,1,1,2,2,1), chapter 2 $ 2,201; it bought Yoga, coffee plates, rug, Grandma, green plant, two
  ovens and the coffee machine in chapter 1 and the last card (Businessman) on chapter 2 day 9, $ 429 left. Perfect
  player chapter 1 $ 2,561, chapter 2 $ 2,750, three stars every day, whole shop by chapter 2 day 3, $ 2,031 left.
  Perfect / slower: 1.70 and 1.25 (old money: 1.78 and 1.36). Checked in play: receipt "Tip: $ 5 / 10 / 15", day-end
  card rows on a replay from 1 to 3 stars (Day's pay $ 100 = the gain), shop cards and popup, migration of an old-money
  save (paid 30/10/60 became 150/100/200, coins kept). Pictures without a Game view: canvases put on the camera for one
  render (job-tmp `rtshot.cs`; recipe kept as `Docs/tools/recipes/rtshot.cs`).


## Log, 21 December 2026

- **Game map, clouds** (owner: "i want the map to include something more when zoom out, but those areas are covered
  with cloud, meaning not showing yet"): a ring of far land around the country (`MapScreen.WorldRing`, 400 x 560
  painting pixels a side; `Resources/Map/world_far`, `world_edge`, `cloud_1..4`, painted by `Docs/tools/worldmap_far.py`),
  clouds outside the country and just over its border (`BuildClouds`, fixed seed, two drifting layers), pinching out
  reaches the whole larger map. Checked in play with pictures.
- **Chapter 3 as a day of the game**, first stage: see `Docs/chapter3-prototype.md`, last section. Checked in play:
  day start, settings, pause card, kitchen (oven bake to the trays, big bottles), tips into the wallet, day-end card,
  Restart, Home, Next, and a regular day afterwards.
- In no build (owner: "go ahead and fix but dont;t push new build yet").
- **Chapter 3's ten days** (owner's tick "build it, chapter 3 needs no candy jar", 21 December): third entry of
  `Chapter.DaysPerChapter`, map page, saved stars, shapes by day with a "New cookie!" card, winter kitchen window.
  Checked in play: the page from the game map, day 1 to its day-end card and back to the page, the cards of days 3 and
  5, Restart, the bonus days at day 7, all ten done, a regular chapter 1 day afterwards.
- **Owner's idea of 21 December** (harder days, a star to open the next day, ads only on replays): nothing built.
  Study in `Docs/history/progression-study-2026-12-21.md`; my plan in seven steps on the report (card qahard, ticks qa.hard.*).
- Owner's ticks of 21 December: recipe card good (cur.flow1218.card), replay ads stay as they are (an.1217.keep),
  seated sprites for all seven (cur.seat1220.good; Store/characters/seated_2026-12-21).
- **Seated and eating sprites** (21 December): 14 sprites (seven people, rest and bite) in
  `Store/characters/seated_2026-12-21` (`outlined/`, `hands.json` = where the food goes, `seat.json` = seat line and
  head top, `notes.md` = every painted spot and the known flaws). Not in the game; report card c3seat1221
  (tick cur.seat1221.use).
- **21 December, afternoon, the owner's three yeses in chat:** test build **2026.12.21 (0)** from this branch
  (`test_build_batch.sh`, VALID 13:01) with the money rule, the map clouds and chapter 3's ten days; the store test sent
  to review (`Docs/ios-testing-and-release.md` section 5); map drafts from ChatGPT and Gemini in
  `Store/map_drafts_2026-12-21` (`layout_ab.png` = my painting as the layout, `style_ref.jpg` = the chapter 1 shop
  painting; ChatGPT 859 x 1832 keeps the layout and the map's 15:32 shape, Gemini 756 x 1344 added a road and fields),
  report card qamap, ticks qa.map1221.pick.1|2|3. The harder-days card was ticked Seen with nothing chosen: nothing built.
- **21 December, later, the owner's notes in chat (on the branch, in no build):**
  - **Zero-star rule** ("if it's zero star the next day will not be unlocked"): `LevelManager.NoStar`. A day that
    ends with no star and was not done before is not saved as done (`OnLevelCompleted` skipped, no high score); the
    card says "NO STAR YET" with "Earn a star to open the next day" between the title and the stars; Next still goes
    to the shop, the tips stay. A done day replayed with no star stays done. All three chapters (`Chapter3DayDone`
    too). Tested in the window-less editor (new day stays index 4 / done 4; replay keeps done 4; two stars give
    done 5; chapter 3 day 1 stays). Open proposals on report card qastar: A chapter 3 costs 20 stars (qa.star.a),
    B days from day 4 tuned so three stars need a shop upgrade, robots first (qa.star.b).
  - **The game map is ChatGPT's painting** (`Store/map_drafts_2026-12-21/chatgpt_2.png`, 858 x 1832: chapters close
    together in the middle, beach along the shore, detail only at the three places), sized to 1500 x 3200 by
    `Docs/tools/worldmap_ai.py PAINTING Assets/Resources/Map [CHECK.jpg]`, which writes the two tiles, traces the
    road by colour and prints `WorldRoad`, `WorldStops`, `WorldAreas` for `MapScreen.cs`; then
    `Docs/tools/worldmap_far.py` for the far land. The map opens at zoom 0.88 on the middle of the three places
    (`WorldMiddle`), so all three show at once. Report card qamap (qa.map2.words, qa.map2.seen).
  - **Chapter 3 room in thick brush strokes** (owner: style of blue-rooms picture 5, window and wall colour of
    picture 6, no wall pattern, no rug, plain wooden floor, snow blue used more, serve table colour open, the scene
    calm so the cookies are the most colourful): four Gemini drafts on the game's layout in
    `Store/cchapter_2026-12-21_thick` (`g1` plain wall + dusty pink gingham, `g2` snow blue boards + snow blue
    gingham, `g3` soft stripes + cream cloth with snow blue lines, `g4` navy boards + plain snow blue cloth;
    `ref1-3` = what Gemini was given; chat https://gemini.google.com/app/046f6a041093ec8c). Each is 672 x 1460 on
    the layout of `proto/room.png`: room = the whole picture, table front = from row 911/1564 down. Report card
    c3thick (cur.c3thick.1-4, cur.c3thick.words); nothing in the game. After the pick: small tables and kitchen in
    the same strokes.
  - **Analysis daily while the store test runs; no release of this branch until the owner says** (`Docs/analysis.md`).
- **21 December, 2 pm:** owner "push everything available to a test build": **2026.12.21 (1)** (map v2, zero-star rule
  and all before). Ticks of 1:59 pm: qa.star.a (chapter 3 costs 20 stars), Seen on qastar, qac3days, qaecon2, qamap
  (cards removed); B not ticked (days unchanged). **Chapter 3 price built after that export** (in no build):
  `SessionManager.Chapter3StarPrice = 20`, `StarPrice(chapter)`, `CanUnlockChapter(chapter)` (chapter 3 only once
  chapter 2 is open), `UnlockChapterWithStars(chapter)`; the map's padlock pill, unlock card ("Open CHAPTER 2 first"
  while chapter 2 is locked) and unlock show use them. Test builds still open every chapter free (`MapScreen.TestOpen`).
  No "finished chapter 2 opens chapter 3" safety net, on purpose: stars gate it (up to 60 from chapters 1 and 2, 10 spent).
- **21 December, 2:30 pm, owner's cream note** ("white cream, chocolate cream, red, green ... also blue, pink and
  yellow"; a rack "that has all the slots, but only the ones that we unlocked is showing cream and the other one
  showing empty slots ... to show potentials"; "under the table I want everything mostly to be the cream rack"; the
  decor jar "on the table directly"; no candy jar, no patience in chapter 3). Built on the branch, in no build:
  seven creams in rack order (`CreamColor`, `BagNames`; red, green, blue and yellow bags are the pink bag recoloured
  by `Store/cchapter_2026-12-21_cream/cream_art.py`, which also took the cabinet's middle post out of `table.png` and
  `room.png`, originals in `orig/`, and drew `rack.png`); creams open by day (`DayCreams` 3,4,4,5,5,6,6,7,7,7,
  provisional; white, chocolate, red on day 1), a slot not open yet is an empty stand and ignores taps, a cream that
  opens today shines; orders pick from the open creams; tools renumbered (`ToolJar` = 7, `ToolTrash` = 8); the jar
  stands on the table's front left; trash, milk and cocoa at the cabinet's right end. `CandyJar.Ensure` skips chapter
  3 days and the shop hides Candies after one. Checked in play: day 1 (three creams, four empty stands), day 8 (seven,
  yellow shining), a cookie decorated yellow then green.
- **21 December, 3 pm, owner's test notes (new game).** (1) After the tutorial the game map opens first, not
  chapter 1's days ("right after tutorial, show the game map, only when they click into chapter one, we show level
  map"): `TutorialDirector` sets `MapScreen.EnterChapter = false`. The truck stands at the chapter played last
  (`worldTruckAt`, reset by `ForgetTruck` on a new game) with a cream sticker outline (`Resources/Map/truck_outline.png`,
  the truck's shape grown 96 px a side) and the tutorial's cookie hand bobbing above it, hidden once it drives. After a
  day and the shop the player still goes straight to the chapter's days. (2) "chapter 1 customers are winter sprites,
  fix it": `Chapter.IsWinter` no longer adds chapter 1 in December and January (the holiday rule shipped in
  2026.12.17); winter outfits are chapter 3's only. 2026.12.17 kept the rule while it was live (until 24 December 2026); 2026.12.23 dropped it.
- **23 December 2026, night: the branch went to Apple.** Rounds 6 to 11 of the owner's notes (chapter 3 with fifteen
  days, the cocoa station, fixed places on the serve table, the holding plate, receipts that fly to the hen, stars by
  the day's money) are written up in `MANUAL.md` section 10 and `systems/05`, `systems/08`. With the owner's yes in
  chat, store build 2026.12.23 (11) was made (`Chapter.StoreBuild` true in its commit only) and the version submitted
  at 23:48 PST with new pictures, a new preview video and a new What's New. **It went live on 24 December 2026 at 06:45 PST** (review about seven hours). Record:
  `Docs/ios-testing-and-release.md` section 6. The branch is still not merged into main, so main is behind the
  live game (it holds the 2026.12.17 game; the newer report source lives here): whether main becomes this branch
  is asked of the owner on the report, 24 December.
