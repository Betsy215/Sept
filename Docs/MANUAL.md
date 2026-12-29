# Food Truck Cafe: manual for Claude

Read this first in every session on this project. It is the current state: what the game is, the owner's rules,
where things live, how the game works now, and how each recurring job is done. Dated change notes are in
`Docs/history/` (the 12 to 13 October log, the pre-rewrite manual and TODO, the October system notes and the
finished plans are there).

Last updated 28 December 2026, night. What happened when is in git and in `Docs/history/`; the releases are in section 1 and in
`Docs/ios-testing-and-release.md` section 6.

**Known bugs and ideas** are in `Docs/TODO.md`, nowhere else. The dated reviews, economy notes and play tests of November and
December 2026 they came from are finished and lie in `Docs/history/`; `Docs/architecture.md` and `Docs/systems/*.md` describe
the code (each says when it was last checked).

**Chapter 3 (winter) and the secret chapter (Day of the Dead):** the owner's plan for the rest of 2026 is in
`Docs/chapter3-and-secret-plan.md` (15 November 2026). Read it before any work on either.

## 1. State of the project

**THE LIVE GAME IS THIS BRANCH (`worktree-recipe-flow`), NOT MAIN. Version 2026.12.25 with store build (0) is LIVE on the
App Store since 26 December 2026 1:46 pm PST** (21:46 UTC; store build commit `08bdeef3`; submitted 25 December 5:57 pm PST on the
owner's word: "let's draft rlease and send it out, for what's new, keep the same as last time."). In it: the owner's twelve
play-test notes of 25 December (clock, sounds, plates, beach table and kitchen, welcome lines), the ad at a chapter switch, the
small fixes of 24 December. Record: `Docs/ios-testing-and-release.md` section 6. Before it: 2026.12.24 (2), live 25 to 26 December.
Main on GitHub stands at the store build of 2026.12.23 (`c522f7c8`, 24 December, the owner's yes); new work stays on this branch,
which is ahead of it. The LOCAL main checkout (`FoodTruckCafe/`) still stands at an older commit, because the owner's Unity editor
has it open: `git pull --ff-only` there once they have closed it. **A fix for the live game is made on this branch. Every later
submission, release or store-text change needs the owner's yes again.**

**The next release is 2026.12.28 (3), the 20-day chapters (as of 28 December 2026, night):** built on this branch (store build commit `c5615af8`), reviewed and tested
(`Docs/ios-testing-and-release.md` section 6, `Docs/balance-20-days.md`), its store page ready, release by itself on approval. The owner's yes for it is given (28 December). It is sent when Apple has one of
its two review places free: the App Store event (since 25 December) and the icon-only product page test (since 26 December) hold both (section 5 there; report card `slot28`).

**Three things a new session does not inherit (owner asked on 24 December that they be handed over):**
1. **Working folder.** Work in the chapter 3 worktree, `FoodTruckCafe/.claude/worktrees/recipe-flow` (branch
   `worktree-recipe-flow`), NOT in `FoodTruckCafe/`, whose files are the old game (2026.12.17) until it is pulled.
2. **Daily analysis.** The 10 am schedule (`31 9 * * *`, the last whole UTC day; owner, 28 December 2026) lives only inside a session: run `CronList` and create it again
   (`Docs/analysis.md`).
3. **Report.** Edit `Docs/tools/report_page/index.html` by hand and update the artifact with only the changed files.
   The helper that wrote the 23-24 December regions (`report_night.py`) was a scratch script and is gone.
4. **Answers.** The owner reads the report, not the chat (rule 3).

**A new session does this first:** (1) read the report's ticks and feedback boxes (`db_get` doc `ticks/state`) and act on
them; (2) the event's state, `asc_event.py status`; (3) `CronList`, re-create the daily analysis job
(`Docs/analysis.md`); (4) `Docs/TODO.md`, section "Now". Test builds take the day's date (`asc_release.py <ver> status`
shows what is on TestFlight); `Chapter.StoreBuild` must be false in them (it is false in the tree).

On this branch
`Docs/architecture.md` and `Docs/systems/*.md` describe the branch (each says which parts and when); section 6
below still describes the game of main (2026.12.17, live until 24 December 2026), NOT today's live game. What the branch changes, and where it is written:

- **Recipes unlock by day** (18 December 2026): no recipe cards in the shop; each comes on a "NEW RECIPE!" card at the
  start of its day (`Utils/RecipeCard.cs`, `SessionManager.RecipeDays`: chapter 1 day 2 Juice, 5 Choux, 8 Cake;
  chapter 2 day 1 Ice cream, 3 Coconut, 6 Cookies; `UpgradeDays`: chapter 2 day 8 the big ice cream station, four wells
  from that morning, `UpgradeComesToday`). Bread, Coffee, Apple chapter 1 only; the menu book is look-only.
  A day played again keeps its own menu (28 December 2026, `SessionManager.ComesLater`, `MenuIsShorter`): `systems/03`.
  `systems/03`, `systems/05`, `Docs/recipe-flow-plan.md` (plan and log).
- **Chapter lengths (since 2026.12.28; 12, 12 and 15 days in 2026.12.23 to 2026.12.25)**: every chapter
  has 20 days, 18 and two star days (19 and 20): `Chapter.DaysPerChapter = {20, 20, 20}`, `BonusDaysIn` = 2, `IsStarDay`.
  Running day indexes: chapter 1 0-19, chapter 2 20-39, chapter 3 40-59. A star day is a star on the level map, always has an
  ad before it, and gives one star the first time it is opened (`SessionManager.StarDayGiftDue` / `GiveStarDayStar`, the map's
  gift card); the gift stars of chapter 1's day 10 and chapter 2's day 8 are gone. A save of the 12/12/15 layout is moved once
  by `MigrateToTwentyDays` (`daysVersion` 2; the older migrations run first and count in the old layout through
  `Chapter.CountInTwelveDays`). Days 13 to 20 play the level of the chapter's last older day (`Chapter.LevelSlotOf`) with
  bigger orders more often (`DayPlan`); a day's clock does not grow (owner). **Balance, prices, every test round:
  `Docs/balance-20-days.md`** (tools `Docs/tools/balance20`, robots `Docs/tools/autoplay/driver_20.py`, `driver_20c3.py`).
  `systems/08`.
- **The game map**: the menu and the tutorial open a country painting with one place per chapter; chapters 2 and 3
  open for 25 stars each (15 up to 2026.12.25) plus coins (500 chapter 2, 1000 chapter 3, `SessionManager.CoinPrice`, since 26 December
  2026, a number to test), in either order (`SessionManager.StarPrice`), **always paid** since 27 December 2026 (owner:
  "chapters always needs to be unlocked with star and coins, besides chapter 1"; up to 2026.12.25 finishing a chapter opened
  the next for nothing; older saves keep what was open, `KeepOpenChapters`); the unlock card shows the two prices and the
  button, no words, and the star shop sells whatever the player can pay (owner, the same day); a chapter's own page holds its days. A day with
  no star does not open the next one (zero-star rule). `systems/08`.
- **Money: tips and a day's pay** (20 December 2026; `Pay` in `Utils/Money.cs`): food pays nothing, a tip of $ 1-5 by
  speed, the day's pay 100 / 150 / 200 by stars; shop prices at about a third, then up a fifth on 21 December. The
  CLAUDE.md money rule (whole dollars, `Money.Whole`, `Money.Format`, `CanAfford`) is unchanged. `systems/05`.
- **Chapter 3, the cookie cafe** (winter cabin): twenty days of 110 s (since 27 December 2026, the owner: "ok let's do 110 seconds for chapter 3"; 150 s up to 2026.12.25); nine cookie designs that come on days 1 to 11
  (`Chapter3Proto.Designs`), cream rack, decorating board and jar, ovens of the game's kitchen, customers who sit down
  at a small table, milk, hot cocoa from day 4, night room, snowy kitchen window. Stars go by the day's money (its tips,
  the tables' $ 5 included) against `DayMoney` ($ 45 to 80 by day, one star at 40 % of it, since 28 December 2026; since 23 December 2026 night, before that by the
  customers served at the counter). Four coin cards (`CookieShop`) and the star shop's second table. Section 10 has the state; the day
  table is in `systems/08`, shop and money in `systems/05`. `Docs/chapter3-prototype.md` (the flow of a day, art, code
  map) was last verified on 21 December 2026: where it differs, these are newer.
- **Shop by chapter**: every card listed in every chapter; cards for another chapter locked with their chapter
  (`ShopManager.UsableChapters`). `Docs/shop-chapters-2026-12-21.md`.
- **Test builds**: TestFlight plays with the chapters locked like the store, with 100 extra stars
  (`SessionManager.TestStars`) and the other testers' extras (section 10, "Test builds only"); the main-menu chapter 2
  and chapter 3 test buttons are gone. A STORE build has none of them: `Chapter.StoreBuild` (section 9). Chapter 1 customers no
  longer wear winter outfits (winter is chapter 3's).
- Robot play tests: `Docs/tools/autoplay/driver_pt1218.py` + `analyze_pt1218.py` (results in the plan's log; they
  predate the twelve-day chapters). Studies: `Docs/history/progression-study-2026-12-21.md`. Open items: `Docs/TODO.md`.
- Analytics: `day` 25-39 is chapter 3 from 2026.12.23 on; 25-28 is chapter 2's old days 13-16 in 2026.12.17 and older: split by app
  version (`systems/09`).

| Item | Value |
| --- | --- |
| Game | Food Truck Cafe, a portrait 2D bakery-truck game for iPhone and iPad |
| Engine | Unity 6.3 LTS (6000.3.30f1) with Xcode 27.2 (iOS 27 SDK) since 9 December 2026; before that 2022.3.50f1. C#, Unity Ads package 4.19.0, iOS target 15.0 |
| Owner | Betsy (GitHub Betsy215, developer name BetzzzGame). Use they/them unless told otherwise |
| Bundle id / app id / team | `com.BetzzzGame.FoodTruckCafe` / 6755611355 / XY39924J9T |
| Repo | https://github.com/Betsy215/Sept (**public**: never commit keys, issuer ids or tokens), work on branch `worktree-recipe-flow` (row "Main") |
| Live | **2026.12.25 (build 0)**, live since **26 December 2026 1:46 pm PST** (21:46 UTC; 19.8 hours after the submission; in review from about 1:30 pm), from branch `worktree-recipe-flow` (store build commit `08bdeef3`). Submitted 25 December 2026 5:57 pm PST on the owner's word, release AFTER_APPROVAL. Version id `2b22ecd7-dd6d-42f4-bd07-5c8eeb24011c`, build id `26ab59ea-5e6e-4125-aeed-40c123622a82`, review submission `8b123d6c-455b-418e-a19a-940fb40164b7`. Header E3 on its page ("1 of 1 Header Asset", read 26 December on the live version). Record: `Docs/ios-testing-and-release.md` section 6 |
| Before it | **2026.12.24 (build 2)**, live 25 to 26 December 2026 (from 25 December 12:16 pm PST, 20:16 UTC; 21.5 hours after the submission), from branch `worktree-recipe-flow` (store build commit `d6455457`). Submitted 24 December 14:48 PST on the owner's word ("submit it automatically after you are done with everything"). Version id `6ad3b106-4ac2-40d9-a6e3-bbcb97627ab3`, review submission `33374534-125e-4cec-9872-e0e9d4e5cc3f`. Header E3 on its page ("1 of 1 Header Asset", read 25 December). Record: `Docs/ios-testing-and-release.md` section 6 |
| Earlier | **2026.12.23 (build 11)**, the chapter 3 release, live 24 to 25 December 2026 (from 24 December 06:45 PST), from branch `worktree-recipe-flow` (store build commit `c522f7c8`, `Chapter.StoreBuild` true in that commit only; NOT from main). Submitted 23 December 2026 23:48 PST, release AFTER_APPROVAL; review and release took about seven hours. Version id `aa6776b5-3313-4737-bd48-4f02a3fc5a12`, review submission `5e8547e6-d0a3-49cf-ba3f-0eb4f8e6d397`. What's New (owner approved; "nine new designs", the code has nine): constant `WHATS_NEW` in `Docs/tools/asc_release.py`. New with it: eight iPhone and eight iPad pictures (`Store/screenshots/final_r37`), preview `Store/video/FoodTruckCafe_preview_r37.mp4` in both iPhone slots. NOT changed (owner: "don't change other texts, just change what's new"): description, promotional text, keywords, subtitle; several lines of them are no longer true for this version (`Docs/TODO.md`, "Store texts"). Header E3 checked on the live version 24 December 2026. The 2026.12.23 train is closed: test builds are 2026.12.24 (n) |
| Earlier | **2026.12.17 (0)**, live 21 to 24 December 2026, from main (live since 21 December 2026 03:31 PST; submitted 17 December 16:23, auto release; What's New "Winter outfits for customers. / Bug fixing."; the 2026.12.16 submission was pulled and its version record renamed, so texts and header carried over; header checked on the live day). In it since 2026.12.09 (1): the winter customers (all seven, `Resources/Customers/Winter`, same baked outline) worn in chapter 1 in December and January (`Chapter.HolidaySeason`; the branch drops this rule), the second app icon AppIconSky for Apple's product page test (`IOSPostBuild.AddAlternateIcon`; test builds 2026.12.16 (0), 2026.12.12 (0), 2026.12.11 (0) led up to it), candy effect 5 (`CandyEffect.cs`), and: **Ad reason logging, 11 December 2026** (owner asked): events `adSlot` (one per between-days ad chance and what became of it; coin and treat ads when they start) and `adProblem` (Unity Ads' own start, load and show errors), schemas live in both Unity environments, read by the checks in `Docs/analysis.md` (`Docs/systems/09-ads-analytics-purchases.md`). And five game fixes since 2026.12.09 (1), 10 December 2026: a handle left at the top or bottom of its edge now moves through the whole handle lesson, on the side with room (`PullHandle.LessonBegin/LessonAt`, review D1; stepped in the editor); the ice cream station no longer covers a food after "Two more flavours" (`FixedStation.PushOthersOff` + `Repack`, P1 of 7 December; re-tested in the editor); the candy jar keeps its candy when every customer is already full (`OrderSystem.GiveFlowerToLowest`, R13); an ad that never reports its end no longer freezes the day or Restart: the game goes on after 90 s (`InterstitialAdService.ShownWatchdog`, R6 / C2); a newly bought Cake no longer starts the morning red on the Bread (`GamePhaseManager.KeepBoxesOnTable` before the push-off, found by the 10 December play test). The product page test (A now, B sky icon, C red strip pictures and video) was sent to review 21 December 2026 and runs since 22 December 2026 (`Docs/tools/asc_ppo.py`, `Docs/ios-testing-and-release.md` section 5, numbers in `Docs/analysis-log.md`). |
| Earlier | **2026.12.09 (build 1)**, live 10 to 21 December 2026 (submitted 9 December 16:15, auto release; header E3 checked the live day). What's New: "Update visual and light effect." In it: customer outlines, the new night light, shop card notes, the 9 December test notes; first store build from Unity 6.3 + Xcode 27. Before it: **2026.12.07 (build 1)**, live since 8 December 2026 06:15 PST (auto release after approval; built with Unity 2022.3.50f1 / Xcode 26.3). In it since 2026.11.30: half tips and new prices (star 2000), beach days (day 1 58 s, the rest 75 s), no between-day ad on the first day after opening the app, ads from day 4 (was 6), ad on every replay, New game asks first, the day 3 handle lesson, release-review fixes, Remove Ads checked at day start. Store texts new with it: subtitle "Cozy Cooking & Bakery Tycoon", single-word keywords, evergreen description with a Hire Staff section (`Docs/tools/store_texts/description_2026-12-07.txt`), beach promo, What's New (owner): "Change game balance, update promotional texts." Header E3 showed "1 of 1 Header Asset" on the version before submission; NOT re-checked on the live day (owner, 8 December: "never miind"). Before it: **2026.11.30 (build 4)**, live since 2 December 2026 (auto release after approval; header E3 checked on the live version that day: "1 of 1 Header Asset"). What's New (owner): "New outfits for customers. New deco item for kitchen. UI changes and bug fixes." In it: kitchen decorations for coins, beach outfits in chapter 2, the Day 0 tutorial (Welcome board, tip note, flowers note), red NEW label, bonus-day label, chapter 2 star day, between-day ads from day 6, new app icon, chapter 2 kitchen Home fallback and the Coconut drag-rule fix. Store set `Store/screenshots/final_r35`, preview `Store/video/FoodTruckCafe_preview_r36.mp4`. Before it: 2026.11.24 (1), 2026.11.23 (2), 2026.11.20 (0), 2026.11.18 (3), 26.11.22 (35, 15 Stars purchase), 26.11.21 (28, Remove Ads US$1.99), 26.11.13 (24) |
| Build route | **Unity 6.3 LTS + Xcode 27 (iOS 27 SDK) is the build route** since 9 December 2026 (branch `sdk27-unity6` merged into main, 410c37b1; 2026.12.09 is the first store build from it). Open main only with 6000.3.30f1; opening it with 2022.3.50f1 would be a downgrade. After each export reset `preloadedAssets: []` and `enableFrameTimingStats: 0` in ProjectSettings.asset and `git checkout ProjectSettings/VersionControlSettings.asset` |
| Main | On GitHub main is the live game (`c522f7c8`, moved forward 24 December 2026 on the owner's yes). New work and store builds are on `worktree-recipe-flow`, which is ahead of it. The owner's local checkout is older until its editor is closed and it is pulled |
| Version rule | Since 18 November 2026: version = YYYY.MM.DD of the build day, builds 0, 1, 2 that day; a version that went live closes its train (next test builds take the next day's date). Set with the setver recipe, check with getver; `Docs/tools/test_build.sh <ver>-<n>` exports, archives and uploads to TestFlight; afterwards only reset `preloadedAssets:` to `[]` in ProjectSettings.asset (a `git checkout` of ProjectSettings reverts the version) |
| Release tool | `Docs/tools/asc_release.py` (status, create, build, whatsnew, auto, submit, release); store texts as constants in it; pictures and video `Docs/tools/asc_media_r38.py` (dry run unless `--go`). No submission, release or store-text change without the owner's yes each time |
| Next | The report's MVP and `Docs/TODO.md`, "Now". The owner plays the next test build when they ask for it; the nine cabin decorations wait in the report's Backlog, not in the game |
| Unity Ads | Dashboard project 568be95c, game id 6074412, placements `Interstitial_iOS` and `Rewarded_iOS`; TestFlight builds show test ads (sandbox receipt check) |

## 2. The owner's rules

1. **The game is live. Change code only for a real, confirmed bug** or what the owner asks for. No refactors or
   re-tuning on your own; write ideas into `Docs/TODO.md`. The "Leave alone" list there holds things the owner chose
   not to fix.
2. **No App Store submission, release, pricing or availability change without an explicit yes in the same
   conversation.** A TestFlight upload is fine when the owner asks for a build. A yes covers that one action: the
   submission of 2026.12.23 was the owner's yes of 23 December 2026 night; the next one needs its own. **On a release
   only What's New changes** unless the owner names other texts (owner, 23 December 2026: "don't change other texts,
   just change what's new"). Store words say "warm cozy cabin", not "snowy cabin" (owner, same night).
3. **The owner reads the report, not the terminal. Answers go in the report, never in chat** (owner, 24 December 2026:
   "your answer needs to be in report not on chat, i use report to communicate with you"). Every question they type gets
   a card in **Q&A** in the same turn, results go in Current, a build that is ready and any ask for a yes go in Next.
   The chat reply is ONE line, "it is on the report", with the link: no summary, no list, no answer repeated. Since 9 November 2026 the report is the HTML page
   "Food Truck Cafe", https://claude.ai/artifact/VeYt7HSLpyotQEW5sTMvPP (slug `e7fe0ca8-59d9-4f3f-b8c6-7ed7a3495e06`),
   in the style of the owner's bakery pages (they asked for it: "the style is cuter"; the Claude Doc stopped
   scrolling on their MacBook). Source, structure and update recipe: `Docs/tools/report_page/README.md`.
   The structure is fixed (owner, 9 November: "the report had fixed sections ... stop keep changing it"):
   **Next** (You / Me), **Q&A** (the owner's questions, newest first), **Current** (today's work, newest first),
   **MVP** (only changes not released yet; updated the same turn a release is sent to Apple, owner 26 December 2026), **Backlog**, **Analysis** (store and ads numbers only), **Marketing** (since 18 November 2026: the App
   Store page, ratings, keywords, events; always there), plus two pages that "clear the report" never touches:
   **Visuals** (real captures) and **Mechanisms** (game data in numbers: prices, kitchen times, days, customers per
   day, day lengths and money). The C chapter page existed 19 to 24 November 2026; the owner removed it ("this becomes
   the main focus now") and C chapter work now goes in the main sections (Current with ticks, Next).
   **Q&A is back since 27 November 2026** (the owner meant clear its content, not remove it; 26 Nov it was removed by mistake): the sections are Next, Q&A,
   Current, Chapter 3 (its own section since 28 November 2026), MVP, Backlog, Analysis, Marketing; an answer to the owner's question goes in Q&A, cleared once read (Q&A's Clear box, tick qa.clear, hides it; the next session deletes it).
   **Release** (under Next, since 23 December 2026; owner: "add a release section in this report, we add release
   releated thing there"): everything of a release goes there (status, store pictures, video, What's New, what is ready).
   **Since 24 December 2026 (owner: "all these should be in current seciton, that;s how we use report. keep each work
   item together with its screenshtos if there is any, don't sperate them. for done things, remove. for things i say
   build, or good, etc, just do it and remove off report"): every work item is ONE card in Current that holds its
   pictures, its choice boxes with my pick and its one note box; no decisions card in Next (that was the rule of 23
   December). A note that says build / good / ok: do it and delete the card. Done things are deleted.** A choice that asks for words is a
   feedback box (textarea + Submit), not a check box; after any change to the page's script, save two boxes in a row
   as a check (`Docs/tools/report_page/README.md`, the Submit bug of 23 December 2026).
   Never add, rename, remove or reorder a section unless the owner asks.
   At the end of every exchange: read the ticks, drop approved cards (approved work moves to MVP), refresh Next, publish.
   Every Q&A and Current entry ends with check boxes ("Seen, remove this", then the choices); they are the
   owner's action buttons and are saved in the page's db (doc `ticks/state`). Every session that touches the
   report reads them first (`db_get`), deletes the Seen entries and acts on the ticked choices before any other write.
   Fewer words always; one picture beats a paragraph; real captures only; no instruction text in the page.
   The old Claude Doc "FoodTruckCafe Code Review", https://claude.ai/code/artifact/726347e1-dd8c-42fd-917b-be80474ff9ae,
   holds everything up to 9 November (Report and Visuals tabs) and is history only.
   Chat replies are one line plus the link; everything else goes in the page (rule 3).
4. **Decide, don't ask**, except for real owner choices (store wording, art direction, anything outward-facing).
5. **Never type passwords**; the owner signs in to App Store Connect, Unity and Apple themselves.
6. Commit each working change with a message saying what was broken or added, push (main work to `origin main`;
   on branch `worktree-recipe-flow` push that branch, never main), end the message with the Claude co-author line
   from the session.
7. Keep the Godot game (Desktop/Godot) separate. Stay inside Desktop/Sept.
8. Art: the owner's own paintings are kept; AI only adds missing parts or repaints at a new angle with the art kept
   (see section 8). Never regenerate faces.

## 3. Where things are

| Path | What | In git |
| --- | --- | --- |
| `Desktop/Sept/FoodTruckCafe` | Unity project and repo | yes |
| `FoodTruckCafe/Assets/Scripts` | Game code by area: `LevelControl`, `ItemsAndOrders`, `Customer`, `Food`, `Kitchen`, `Map`, `Shop`, `Session`, `Scoring`, `Ads`, `Purchases`, `Analytics`, `DailyTreats`, `Tutorial`, `Utils`; on the branch also `Chapter3` | yes |
| `FoodTruckCafe/Assets/Entity/Level*Data.asset` | Day data. The scene's `LevelManager.allLevels` holds Level1..12 and Level17..32; live: chapter 1 plays Level1..12, chapter 2 Level17..32; branch: chapter 2 Level17..28 (`Chapter.LevelSlotOf`), chapter 3 none. Level13..16 are unused leftovers of the 16-day chapter 1 | yes |
| `FoodTruckCafe/Assets/Resources` | Pictures and sounds loaded by name (`Chapter2/`, `Chapter3/` (branch), `Kitchen/`, `IceCream/`, `Cookies/`, `Customers/` (`Beach`, `Winter`, `Winter/Sit`), `Journal/`, `Map/`, `UI/` (`icons/` recipe card pictures), `Decor/`, `Yoga/`, `Audio/`, ...) | yes |
| `FoodTruckCafe/Docs/tools` | Release tools (`test_build.sh`, `asc_*.py`), the bridge client (`unity_mcp.py`, `unity_mcp_long.py`), art helpers (`glow_brush.py`, `cloth_front.py`, `icecream_row_cut.py`, ...), `c3_day_model.py` (the model behind chapter 3's customers per day), `report_page/` (the report's source) | yes |
| `FoodTruckCafe/Docs/tools/recipes` | Editor recipes (`*.cs` method bodies for `execute_code`), capture scripts `capture_*.sh`, per-round folders `r37`, `r38`, `r39_store` and older ones (newest last; `r37/README.md`: stills, film recorder and iPad takes in the window-less editor), `ap/` session and play recipes | yes |
| `FoodTruckCafe/Docs/tools/autoplay` | Play tests in the editor: `driver_20.py` (chapters 1 and 2, 40 days) and `driver_20c3.py` (chapter 3, 20 days), both with an average, a fast or a slow player; `replay_menu_test.py` (a replayed day's own menu), `save_moves_test.py` (old saved games opened by today's code); older drivers and their recipes | yes |
| `FoodTruckCafe/Art/kitchen_layers` | The owner's kitchen painting as 21 layer PNGs | yes |
| `FoodTruckCafe/Captures`, `Assets/Screenshots` | Capture logs; where the bridge's `shot` writes | no (gitignored) |
| `Desktop/Sept/Builds` | Xcode exports `iOS-<ver>-<n>`, `archives/` (archives, logs, `exportOptions-upload.plist`) | no |
| `Desktop/Sept/Store/screenshots` | Store picture sets. `final_r38` (+ `raw_r38`): the set of 2026.12.28 (the owner's ticks, 28 December), live once that version is; upload `Docs/tools/asc_media_r38.py`, recipes `Docs/tools/recipes/r39_store`. `final_r37` (+ `final_r37.py`, raw takes `raw_r37/iphone` and `raw_r37/ipad`): eight iPhone 6.9-inch and eight iPad 13-inch pictures of 2026.12.23, **the live set** since 24 December 2026. `final_r35`: the set before it (2026.11.30 to 2026.12.17; product page test arm B still shows it). `final_r33`: the red strip set, treatment C of the product page test | no |
| `Desktop/Sept/Store/video` | Preview cuts: `FoodTruckCafe_preview_r38.mp4`, the preview of 2026.12.28 (live once that version is). `cut_r37.py` makes `FoodTruckCafe_preview_r37.mp4` (29.5 s, 886 x 1920, 30 fps; **the live preview** since 2026.12.23; footage and filming scripts in `FoodTruckCafe/Captures/rec37`, copies of the scripts in `Docs/tools/recipes/r37`); `FoodTruckCafe_preview_r36.mp4` was the preview before it (arm B of the product page test still shows it); `_r31` is treatment C of the product page test. The raw takes of r29, r31 and r35 were deleted on 24 December 2026 (the owner's yes); the finished cuts and pictures are kept | no |
| `Desktop/Sept/Store/report` | Visuals page builders (`visuals_r33.py` newest) and old report pictures | no |
| `Desktop/Sept/Store/<topic>_<date>` | Art work per topic and day (e.g. `cookies_2026-11-17`, `cchapter_2026-11-24c`); each has its scripts and `prompts.md` for ChatGPT/Gemini briefs | no |
| `Desktop/Sept/Store/redesign`, `Store/ui`, `Store/characters`, `Store/chapter2`, `Store/artkit` | Older art work: table items and kitchen flow (`redesign/ai`, `redesign/kitchen_flow_2026-11-20`), UI papers and glass, customer sprites (the 13 November 2026 repaints cut by `characters/cut_pil2.py`, the Boy's own head by `boy_headswap.py`), chapter 2 art, the art scripts and brush engine (`artkit/brush`) | no |
| `Desktop/Sept/Store/artkit/venv` | Python with numpy, scipy, pillow, opencv, psd-tools (plain `python3` has no numpy) | no |
| iCloud Drive `FoodTruckCafe art/` | Hand-off to the owner: one flat folder, one object per PNG. Their drop places: `Updates/` (art; check it at the start of every art batch) and `bugs/` (TestFlight bug screenshots; check every session, delete an image once its bug is fixed). Never delete owner-made folders | no |
| `~/.private_keys/AuthKey_<id>.p8`, `asc.json` | App Store Connect API key, key id, issuer | never |

## 4. Doc map

| File | Read when |
| --- | --- |
| `CLAUDE.md` | Always loaded. Coding rules and the offline compile command |
| `Docs/ios-testing-and-release.md` | **The release guide**: test builds, TestFlight, store releases, store assets, upload errors |
| `Docs/tools/report_page/README.md` | **The report guide**: the page's source, sections, ticks and the update recipe |
| `Docs/analysis.md` | **The analysis routine**: sources, the ten checks that run with every analysis (plays without ads, ads without income, old versions, dropped events), the Unity Ads recipe; **the schedule** (owner, 28 December 2026: every day about 10 am Pacific, cron `31 9 * * *`, for the last whole UTC day; Monday and Thursday again when the store test ends; run by a recurring job in the Claude session; a new session re-creates the job if `CronList` does not show it); queries in `Docs/tools/analysis/` (`checks.sql`, `period.sql`) |
| `Docs/analysis-log.md` | **The analysis record** (owner, 12 December 2026): definitions, what changed when, the tables kept up after every analysis (store funnel, day by day, drop-off by version, ads), numbered findings with status, open questions, decisions. Add to it after every analysis; cleared report cards go to `Docs/history/` |
| `Docs/art-style.md` | **The art style guide**: the game's looks and how new art is made and briefed |
| `Docs/architecture.md` | Before touching gameplay code: scenes and flow, objects that outlive a scene, which script does what, where to change things (verified 26 November 2026) |
| `Docs/systems/*.md` | Before changing one system; short notes verified against the code on 26 November 2026 (index in `Docs/systems/README.md`): 01 scene flow and startup, 02 days/orders/customers, 03 food/drag/stock, 04 kitchen, 05 money/stars/save/shop, 06 audio/UI/fades/iOS settings, 07 identifiers and PlayerPrefs keys, 08 map and chapters, 09 ads/analytics/purchases. Correct the note in the same commit as the code |
| `Docs/chapter3-and-secret-plan.md` | Before any chapter 3 (winter) or secret chapter work: the owner's plan of 15 November 2026 |
| `Docs/chapter3-prototype.md` | Chapter 3 as built on the branch: the flow of a day, art, the code map (the prototype's notes at the end). Last verified 21 December 2026: its day table, shop and cocoa parts are older than section 10, `systems/05` and `systems/08` |
| `Docs/shop-chapters-2026-12-21.md` | Which shop card works in which chapter, with prices (branch) |
| `Docs/recipe-flow-plan.md`, `Docs/history/progression-study-2026-12-21.md` | The branch's plan and dated log (recipes by day, game map, money); the owner's harder-days idea, studied, not built |
| `Docs/TODO.md` | Open items, Leave alone, known issues |
| `Docs/history/` | History only, never the current state: dated logs, the old manual and TODO, the October 2026 system notes (`systems_2026-10/`, `maintenance_2026-10-07.md`), the finished plans for chapter 2 and the menu book (`chapter2-plan_2026-10-14.md`, `menu-book-plan_2026-10-14.md`) and the October economy model (`economy_sim_2026-10-12.py`) |
| Memory notes (`~/.claude/projects/-Users-betzthebest-Desktop-Sept/memory/`) | The owner's picks and the detail behind each feature, by topic; code wins where they disagree |

## 5. Working in the code

- Press Play from `Assets/Scenes/MainMenu.unity`; other scenes need the managers it creates. Scenes: MainMenu, Map,
  GameSceneOne (the table), KitchenScene (loaded over the table), Shop.
- Compile without Unity: the csc command in `CLAUDE.md` (no output = compiles). Use the newest `Library/Bee/artifacts/*.dag`.
- Strings are identifiers (foods, characters, upgrades, shop cards): grep everywhere before renaming. Add serialized
  fields, never rename them. Three Shop methods are wired in scenes (`LoadNextGameLevel`, `ConfirmPurchase`, `CancelPurchase`).
- Input is EventSystem-based (3D BoxColliders plus a PhysicsRaycaster). No `OnMouse*`.
- Money is whole dollars since 26 November 2026 (still a float through `SessionManager.RoundToCents`, `CanAfford`):
  round anything new that reaches the wallet with `Money.Whole`, show every amount with `Money.Format` ("$ 1814": a space, no comma).
- Most new UI is built at runtime in code (map, receipts, cards, tutorials, journal, gift cards); look for the builder
  class before searching the scene.
- **Never edit a scene file on disk while the editor has it open** (a "modified externally" dialog blocks the bridge).
  Edit scenes through `execute_code` (open, change, save, reopen MainMenu) or with the editor closed.
- A new food needs its sale price in the ScoreManager points table, a `SessionManager.FoodStation` entry, a menu sticker
  and a shop card with a cookie picture (`Resources/Cookies/<card name>.png`).
- Days are counted with one running index in the save and analytics (20 a chapter since 2026.12.28: chapter 2's first day is index 20,
  chapter 3's is 40; 12 and 24 in the versions before); the player sees days per chapter (`Chapter.DayInChapter`). Go through
  `Chapter.FirstDay / DaysIn / Of / TotalDays`, never a number.
- Hidden work stays out of releases behind `Chapter.Count` (3 on the branch, so chapter 3 ships with it) and
  test-build checks (`AdsInitializer.IsTestFlightBuild`, `Chapter.TestBuild`); the main-menu test buttons are off on
  the branch. See `Docs/chapter3-and-secret-plan.md`.

## 6. The game as it is now (24 November 2026)

**This section describes main (2026.12.17), which was the live game until 24 December 2026. It is NOT today's live
game.** The live game (2026.12.23, branch `worktree-recipe-flow`) differs in recipes, chapter lengths, the map, money,
the shop and chapter 3: read section 1's branch note, `Docs/architecture.md` and `Docs/systems/*.md` for it; what
is not named there (customers, patience, the table, the kitchen pieces, ads, purchases) still plays as written here.

Numbers players feel (sale prices, kitchen times, customers per day, day lengths, money) are on the report's
Mechanisms page, source `Docs/tools/report_page/mechanisms.html`; keep it current when they change.
How real players get through the days is on the report's Player data page (`players.html`, written by
`Docs/tools/analysis/players.py` from `Docs/player-data/players.json`; the owner gave this record to Claude to manage,
26 December 2026; `Docs/analysis.md`, "The player record"): players with five or more days in full, one line for the rest.

- **Flow:** MainMenu (scrolling iced-cookie background, `ScrollingBg`; cookie truck; Daily Treats) → Play/Continue →
  new game: the "Day 0" tutorial demo (`TutorialDirector.Run`; back since 29 November 2026 night, the soft opening
  inside day 1 is switched off, `TutorialDirector.SoftOpening`) → Map → day 1 → day-end → Shop → Map →
  tap a day → day card → Play → between-days interstitial (from day 2 on since 18 December 2026 (owner: "if no impact, let's add it back"), from day 4 since 7 December 2026, was day 6 from 29 November: owner, "i want to add between day ads starting day 4 instead of 6"; `MapScreen.FirstAdDay` = 3; off switch `InterstitialAdService.BetweenDayAdsOn`; Remove Ads, TestFlight
  and a 45 s spacing skip it) → GameSceneOne: arrangement (none on day 1, `GamePhaseManager.SkipsArrangement`; day 2
  teaches it on the real coffee machine and coffee bags, `ArrangeLesson`), Ready, the day → day-end journal page
  (stars, sale, tips; the Cookie sprinkles celebration, `StarCelebration`) → Next → Shop → Next → Map. Pause Home →
  Map. `UpdateGate` blocks an outdated copy with an UPDATE card once a store version is 36 h old (from 2026.11.23 on).
  `RatingPrompt` asks Apple's rating popup once, in the first shop after day 3.
- **Chapters:** `Chapter.DaysPerChapter = { 12, 16 }`, `Chapter.Count = 2`. Chapter 1 is the picnic field, chapter 2
  the beach (`Resources/Chapter2`: day and night backgrounds, cloth, palm, shop background; `Chapter.Art`). Day numbers
  restart per chapter for the player. **Chapter 2 opens after chapter 1 day 9** (`SessionManager.Chapter2OpensAfterDays`):
  day 9's star comes on a gift card when day 9 is reached, and when day 9 is finished the map opens chapter 2 by itself
  (`chapter2Claimed`, a chime, the truck drives to the arrow); days 10 to 12 stay playable. **Bonus days:** each
  chapter's last three days are hidden until the day before them is reached, then revealed once on the map
  (`MapScreen.BonusDays`, `SessionData.bonusShown`). The map truck is the truck cookie, stands at the next day and
  drives to a tapped day before its card opens. Chapter 2's first day: its own tutorial (waffle machine, blender,
  ice cream) and the gift of a fourth patience flower; every ice cream that day is a waffle bowl of one or two scoops.
- **Days:** a day lasts `dayDurationSeconds` (chapter 1: 48 s on days 1-2, 58 s from day 3; chapter 2: day 1 58 s with
  1-2 items per order and a customer every 6 s, days 2-16 75 s; was 95 s for all until 5 December 2026: owner "a same
  time for all of the days ... maybe shorter for first day", option A). A customer sets off every `timeBetweenOrders`
  (4 s chapter 1, 5 s chapter 2, 6 s on its first day), at most two waiting.
  The day ends when the clock is out and no customer is left (`LevelManager.TryEndDay`); `ordersPerLevel` no longer
  ends a day. No countdown; `DayNightTint` goes to dusk at 65 % and night at 85 % of the clock (fireflies and lit truck
  windows at night). The day's end, Restart, Home and the shop's Next stop the whole kitchen (`KitchenDay.End`).
- **Orders and patience:** `OrderSystem` keeps two slots (`ActiveOrder`; `TryServeItem` serves the oldest order needing
  the food). A customer thinks 2 s (three dots, `OrderSystem.ThinkSeconds`) before the order shows. Patience is three
  flowers in chapter 1, four hibiscus in chapter 2 (`PatienceMeter.BaseFlowers / Chapter2Flowers`), each as long;
  every served item fills the meter up to the next whole flower. The receipt rises where the bubble was with a tip
  level by flowers left: Perfect (green tag, the cha-ching), Nice (yellow), Just OK (grey) (`OrderSystem.ServedLevel`,
  sounds in `Resources/Audio/Orders`). Haptics on serve (`Haptics.cs`).
- **Money:** sale price per item (ScoreManager points table; Mechanisms has the list) plus a tip of price x seconds
  left x 5 % (was 10 % until 3 December 2026: "too much coin") x the customer's tip multiplier; a replayed day pays half (`LevelManager.ReplayPayFactor`); a star bonus
  of 10 / 30 / 60 for 1 / 2 / 3 stars, paid up to the day's best (a better replay pays the difference; `LevelManager.StarBonus`). `SessionManager` holds the wallet; the hen board (`MoneyFlipClock`) counts it.
- **Stars (since 2026.12.24):** chapters 1 and 2 by the day's tips against a line per
  day (`StarRule.DayMoney`; three stars at the line, two at 70 %, one at 55 %, in chapter 3 40 %, else none and the next day stays shut);
  no customer has a trait (no double tips, no hurry, no longer wait, no big order). Grandma and the Businessman are
  not sold any more: they come by day with a "NEW CUSTOMER!" card (chapter 1 days 4 and 7); the shop keeps the Yoga
  coach and the Chef. The tip receipt is a ticket (`Resources/UI/tip_ticket_0..2`). `Docs/economy-2026-12-23.md` section 10.
- **Stars, live:** from customers served whole, not money (`StarRule`, owner 14 November 2026): 3 = every customer, 2 = 80 %
  (`TwoStarPercent`, rounded to whole customers), 1 = more than half. The hen shows the projected end of the day.
  `LevelData.starThreshold1..3` are no longer read. Stars are also a currency: earned stars + bought (15 Stars, US$0.99)
  + granted (day 9) + bought with coins (1 star for 2000; was 999 until 4 December 2026) - spent (`SessionManager.StarsAvailable`).
- **Table:** cloth with a front drop into the bottom safe area (`TableLayer.UpdateClothFront`, `Resources/Table/cloth_front`,
  `Chapter2/cloth_front`; made by `Docs/tools/cloth_front.py`). The back band holds the fixed things aligned on one line
  (`TableBackRowAlign`): the pull handle to the kitchen (`PullHandle`, switch `KitchenButtonOverTable.Handle`; movable up
  and down while arranging), the hen, the flower pots (`DecorGate`, +15 % patience each) and the candy jar. Every food
  starts with its whole box inside the drag area. The coffee station row (machine, cups, tray; `FixedStation`) keeps
  its moved spot. A swipe right opens the kitchen, left closes it (`KitchenSwipe`).
- **Candy jar:** not on the table and not sold before day 3; when day 3's play begins the jar arrives on a gift card
  with two candies (`CandyGift`), then candies are a shop buy (three per buy). A tap gives one candy to the customer
  lowest on patience and fills their flowers to full (`CandyJar`, `SessionManager.Candies`).
- **Menu book:** `MenuBook` (button beside Ready during the arrangement): sticker carousel on the oven-note paper; a food
  plays when bought AND on (`SessionManager.IsFoodItemActive`, `SessionData.enabledFoodItems`, saved across days);
  no caps (`StationCap` 99), at least two on (`CanDisableFood`). Chapter-only foods (`SessionManager.FoodChapter`):
  Apple and Coffee chapter 1, IceCream and Coconut chapter 2; Cookies and Coconut stay locked in the shop until
  chapter 2 opens (`UnlockChapter`).
- **Kitchen** (`KitchenScene`, slides in over the table; its clock stops on pause, `KitchenClock`):
  ovens (one at the start, `OvenUpgrade` card 500 for the second and third, `SessionManager.OvensOwned`); a tap on an
  idle oven opens the recipe picker (`OvenPicker` in `OvenAssigner.cs`); bake times `OvenKitchenBase.BakeTimes`
  (Bread 5 s, Choux, Cake, Cookies 3 s). **Kitchen flow for choux and cake** (`KitchenFlow`): the bake lands on the
  baking tray or cake stand in the kitchen, the mixer runs, the fruit board cuts, the done picture sparkles
  (`DoneStyle 1`) and the table refills; it runs by itself (a tap starts the next step at once). Apples and coconuts
  grow back; the blender refills the ice cream wells (`KitchenBlender`). **Kitchen arrangement** (`KitchenArrange`):
  blender, board, whisk, basket, cake, coffee bags, baking tray, mixer and juice can be moved on the counter top
  (cabinet openings snap); a red piece keeps Ready off. Tap-me glows on usable things (`KitchenGlow`, `GlowFx`).
  The **Kitchen upgrade** (25 stars, `KitchenSpeed.Factor` 0.75) makes every kitchen wait a quarter shorter.
- **Chapter 2 foods:** **Ice cream** (`IceCreamStation` on the table, no purchase): wells of four scoops per flavour,
  two flavours until the "Two more flavours" card (900, `IceCreamUpgrade`); cones from a row of six refilled by the
  waffle machine behind the station (tap: a session bakes two); build a cone by tapping wells (up to three scoops), a
  tap on the cone serves the matching order (count and flavours, `OrderItemInstance.variant`). **Coconut** (700): picked
  from the palm in the chapter 2 kitchen, five on the tray.
- **Shop** (`ShopManager`, `ShopCookies`, `ShopCase`; since 26 December 2026, not released yet: a white glass case with mint shelves,
  paper price labels, no arrows, the book on top; `ShopGlass` is the pane before it and the fallback): three pill tabs, Stars | Coins | $
  (Coins first). Every card is an iced cookie; a bought cookie is eaten in bites with a crunch and the item leaves the
  shop for the book (`ShopManager.IsOwned`; candies, the star pack and the oven card until three ovens stay). NEW tags
  on unseen cards and tabs (`NewTag`); cards the player cannot afford show a red price and do not open. Locked cards
  show a padlock: Chef (20 stars) "Coming soon" and Dining table (20 stars, "Opens with chapter 3"). Coin prices on the branch (set by the balance of the 20-day chapters,
  `Docs/balance-20-days.md`): sold from chapter 1 on Yoga coach 130, Rug 140, Coffee plates 160, Green plant 180, Counter top
  230, Second oven 240, Third oven 240 (after the second), Coffee machine 260, Rail 260, Chef 290, Shelf 300, Flower pot 360
  (all as live); chapter 2 Ice cream cups 100 / 160 / 220 (one card, `ShopManager.IceCupPrices`), Faster waffles 240 and
  Bigger batch 280 (`Chapter2Shop`); chapter 3 Extra mug 100, Winter dolls 140, Big tray 150, Baking sheet 150, Snow globe 160; a star
  for 700 coins. Foods and the other customers come by day, not from the shop. Stars tab: the **yoga lady** (staff, 25 stars,
  `YogaHire`: poses in the background, each finished pose fills every waiting customer to full), Kitchen upgrade 25, Dining
  table 20, Night light 5 (live: 15, 15, 12, 3). $ tab: Remove Ads US$1.99
  (`RemoveAds`, stops the between-days ad only) and 15 Stars US$0.99 (`StarPack`, consumable), shown only while the
  App Store offers them; Restore purchases.
- **The book** (button above the shop's up arrow): a red book with three tabs: Journal (milestone pages, earned by
  `SessionManager.EarnJournal`: open, star3, icecream, cake, choux, machine, kitchen; `Resources/Journal`), Staff (once
  someone is hired), My cookies (owned things). A new page shows itself in the shop and flies into the book.
- **Customers:** Girl, Boy, Kid, Grandma, Businessman, Chef, Yoga (`Assets/Scripts/Customer`; next release: nobody has a trait, Grandma and the Businessman come by day, `Docs/systems/02`); the repainted set of
  13 November 2026 (faces kept). The Girl is forced only while a tutorial runs.
- **Daily Treats** (`DailyTreats.cs`, MainMenu): a four-day row on a mint card, 10, 20 and 30 coins, then a star alone on day 4 (from the release after 2026.12.25; live: 60 coins and the star),
  paid into the next Continue or new game (`ftc.daily.*` PlayerPrefs), waits until the first tutorial is done; "One more
  treat" rewarded ad after collecting (`DailyTreatsAd`).
- **UI look:** buttons are cookies that press down with a crunch (`CookiePress`), panels are paper (doily day card,
  journal page day end, receipt), hand-written font Delius in the shop popups and the book. 60 fps (`FrameRate`).
- **Ads, purchases, analytics:** Unity Ads (`AdsInitializer` retries a failed start: 5, 15, 30, 60 s then every 120 s;
  `InterstitialAdService`, `RewardedAdButton`); Unity IAP (`RemoveAds.cs`); Unity Analytics (`AnalyticsLog`: tutorial
  steps, day start/finish/left, purchases, ads; store builds to `production`, editor and TestFlight to `development`;
  a new event or parameter must be defined on the Unity dashboard first).
- **Test-only:** the "Chapter 2 test" main-menu button (editor and TestFlight only, `Chapter2TestButton`: everything
  bought, chapter 2's first day, 100 stars); a test-build count line on the day-end receipt.

## 7. Driving the Unity editor

- Open: `open -a /Applications/Unity/Hub/Editor/6000.3.30f1/Unity.app --args -projectPath <repo>`. The MCP for Unity
  bridge (http://127.0.0.1:8080/mcp) starts on load (Auto-Start).
- From the shell: `python3 Docs/tools/unity_mcp.py exec <file.cs>` (runs the file as a method body in the editor),
  `call <tool> '<json>'` (e.g. `call refresh_unity '{}'` after editing scripts, stop play first; `call manage_editor
  '{"action":"play"}'`; `call read_console` with `include_stacktrace` false), `shot <name>` (Game view capture to
  `Assets/Screenshots/<name>.png`), `reset`. **When a call fails, delete `Docs/tools/.mcp_session` first and retry**
  (needed after every editor restart). `no_unity_session` while Unity runs = the plugin ended its session: only the
  owner's click in Window > MCP for Unity (or a script reload) brings it back. `unity_mcp_long.py` is the same client
  with a 2400 s timeout (exports). Two editors open: set `UNITY_INSTANCE`.
- Recipes in `Docs/tools/recipes` (exec in place): sessions `ap/fresh_session.cs`, `ap/ch1_session.cs`,
  `ap/ch2_full.cs` (chapter 2 with everything bought), `newgame.cs`; play `startday.cs`, `state.cs`, `serve.cs`,
  `kitchen.cs`, `bake.cs`, `closekitchen.cs`, `tomap.cs`, `toshop.cs`, `tomenu.cs`, `ff_dusk.cs` / `ff_night.cs`,
  `ap/stop.cs`; Game view size `gv_<Store1320|iPad|iPhoneSE|Preview886|iPhone16ProMax>.cs` (set it **before** Play:
  `TableLayer` sizes the cloth once); version `setver.cs` / `getver.cs`. The newest round's recipes are in `r33/`, `r34/`.
- **Captures:** `recipes/capture_r33.sh` (the store set, iPhone 6.9-inch and iPad 13-inch; the newest of the
  `capture_rNN.sh` series, each a copy of the last with new names); `recipes/r34/*_capture.py` record frame-by-frame
  videos with the editor paused and stepped (star celebrations, candy gift, bonus days, map). The report's Visuals page:
  run a capture, then `Store/report/visuals_r33.py` (art venv) writes `Docs/tools/report_page/visuals/`.
  Real captures only in the report.
- **Autoplay:** `mkdir -p /tmp/ap && cp Docs/tools/recipes/gv_Store1320.cs /tmp/`, then
  `python3 Docs/tools/autoplay/driver_now.py 1.5 1.0` (time scale, seconds per action: fresh session, tutorial,
  chapter 1's 12 days with the shop between) or `driver_ch2_now.py` (chapter 2's 16 days from a full session); logs in
  `/tmp/ap/run.log` and `/tmp/ap/days.tsv` (`run_ch2.log`, `days_ch2.tsv`). Kill stray drivers first
  (`pgrep -f driver`). The older `driver.py` / `driver_ch2.py` predate the 12-day chapter.
- **The window-less editor** (the route used for all branch work since 20 December 2026; the owner's own window
  editor on main stays untouched): `bash Docs/tools/editor_nowindow.sh <log file>` in the background starts the
  checkout's editor without a window, joined to the bridge; no dialogs can block it. It opens an empty scene (open
  `Assets/Scenes/MainMenu.unity` before Play) and its screen is 640 x 480: set the play size first
  (`recipes/r37/setres.cs` 1320 x 2868, `setres_ipad.cs` 2064 x 2752, `PlayModeWindow.SetCustomRenderingResolution`).
  A Game view capture, `ScreenCapture` and `WaitForEndOfFrame` do not work there. Stills: `recipes/r37/rtshot2.cs`
  (cameras and canvases rendered into a RenderTexture). Film: `recipes/r37/rec37c.cs` (hooks
  `EditorApplication.update`, `Time.captureFramerate = 30`, one picture per game frame; `recwait.py PART FRAME` times a
  tap by the film's clock). Its `execute_code` compiler has no local functions and rejects a lambda parameter named
  like an outer local. Stop the editor before a build (`test_build_batch.sh` needs the project closed). Two editors
  open: `recipes/r37/wt.py` sets `UNITY_INSTANCE` to the worktree's.
- Editor quirks: Unity Ads shows a "Placeholder" ad in play mode; a recompile wipes editor statics; after an iOS
  export a modal "No Adaptive Performance provider found" can block Play (only a human click clears it; the empty
  `com.unity.adaptiveperformance.none` package is meant to stop it); never `git checkout` during an export.

## 8. Art pipeline

The style rules, the looks per place and how to brief ChatGPT and Gemini are in `Docs/art-style.md`. In short:

- **Owner's art first.** AI only adds missing parts or repaints at a new angle with the art kept; never regenerate a
  face. New art = three drafts (ChatGPT, Gemini, mine) side by side in the report; nothing goes in before the owner picks.
- Work lives in `Store/<topic>_<date>/` with its scripts and `prompts.md`. ChatGPT's free plan gives about three
  pictures a day; pull pictures out of the pages with the clipboard trick or `Docs/tools/recv.py` (memory notes
  `chatgpt-drafts-nov9`, `night-fixes-2026-10-26`).
- Table items are seen from a 40-degree camera (ellipse 0.77); table shadows are one near-black (20, 16, 24) at 60 %
  in each item's own shape; kitchen pieces keep their painted shadows. Tap-me glows: `Docs/tools/glow_brush.py`.
- Buttons and shop cards are iced cookies (Gemini's look, `Store/cookies_2026-11-17`); panels are paper.
- Use `Store/artkit/venv/bin/python` for image scripts. Hand-offs go to the flat iCloud folder (section 3).

**Visual check list** (owner, 23 December 2026: "add this kind of thing to your documentation so in the future ... these
are the things you should check"). For every new or changed screen, in an editor shot at phone size:

- **Inside the frame lines.** A card or panel with a drawn border or inner line: everything (buttons, text, icons)
  stays inside that line with clear padding (about 4 % of the card width); nothing touches or crosses a line. Measure
  the line's inside in the picture's pixels and size the content from it, as `MapScreen.OpenUnlockCard` does.
- **Layers.** Bubbles, receipts and popups sit over the scene art and the hen; only the pause and settings panels go over
  them. Check the canvases' sorting orders when a new layer is added.
- **Fit to content.** Bubbles and badges hug what is in them; no big empty areas inside a frame.
- **Perspective.** Things on a table follow that table's angle (a flat top shows its plates nearly edge-on).
- **Surfaces.** Cream stages are smooth and flat; texture or dots only where the design adds a decoration.
- Text fits its box at the longest wording; fonts match the screen's other buttons; nothing under the notch or the home bar.

## 9. Store and release

The steps are in `Docs/ios-testing-and-release.md` (test build: setver/getver, `bash Docs/tools/test_build.sh
<ver>-<n>`, or for the branch `bash Docs/tools/test_build_batch.sh <ver>-<n>` with the version committed in
ProjectSettings and the editor closed; reset `preloadedAssets:` to `[]` and `enableFrameTimingStats` to 0, commit,
push; release: `asc_release.py <ver> create`, `build <n>`, `whatsnew <file>`, `auto`, `submit`, `release`, `status`;
pictures and video: `asc_media_r38.py <ver> screenshots|ipad|preview --go`). No submission, release or store-text
change without the owner's yes each time.

- **A store build is not a test build with another number** (since 2026.12.23 (11)): Apple's reviewer has a sandbox
  receipt like TestFlight, so the testers' extras would show. Set `Chapter.StoreBuild = true`
  (`Assets/Scripts/Map/Chapter.cs`) in its own commit, compile, build from that commit, then set it back to false in
  the next commit. `Docs/ios-testing-and-release.md` section 2, "The store build".
- **Store page of 2026.12.28** (on its version page, not live yet): What's New in the owner's words (`store_texts/whatsnew_2026-12-28.txt`), `final_r38`, preview r38, header E3; everything else as below.
- **Store page now:** live **2026.12.25 (0)** since 26 December 2026, with the subtitle "Cozy Cooking & Bakery Tycoon",
  description `Docs/tools/store_texts/description_2026-12-25.txt`, promotional text "Now open: a warm cozy cabin!" (since 24 December),
  What's New B (`WHATS_NEW` in `Docs/tools/asc_release.py`), screenshots
  `Store/screenshots/final_r37` (eight iPhone, eight iPad), preview `Store/video/FoodTruckCafe_preview_r37.mp4`,
  header E3 (`Store/store_header_2026-11-24/tray/header_E3_upload.png`; checked on this version, 26 December 2026). Before it, until 24 December: 2026.12.17 (0) with `final_r35` and preview r36.
  Apple's first product page test (A as live, B sky icon, C red strip pictures and video) ran from 22 to 26 December 2026
  and was stopped on the owner's word; an icon-only test (A red icon, B sky icon, both on the live pictures, half the
  visitors each) is with Apple's review since 26 December 2026, 1:48 pm PST (`Docs/ios-testing-and-release.md` section 5). Purchases: Remove Ads US$1.99, 15 Stars US$0.99. Not on sale in China mainland (since 18 November 2026).
  App Store page analysis and ideas: memory note `app-store-page-aso`.
- Store rules learned: previews 15 to 30 s, 886 x 1920, in-game footage only; screenshots 1320 x 2868 (iPhone 6.9-inch)
  and 2064 x 2752 (iPad 13-inch); iPhone Duo screenshots required from April 2027; age rating Advertising = Yes.
- Player data: Unity Analytics SQL Data Explorer, production environment (recipe in memory note `unity-analytics`);
  the report's Analysis section holds the reads. Leave the owner's own devices out of every count.

## 10. Open work

See the report's Next and MVP and `Docs/TODO.md`. What follows is
what the live build plays. Waiting on the owner (report, decisions
card in Next and the cards beside it): the star numbers (`DayMoney`), four balance options from the check of build
(11) (`Docs/economy-2026-12-23.md` section 9: bonus days $ 55 to 50, day 4 $ 40 to 35, the mug, oven and sheet cards
do little in chapter 3, money and stars pile up; nothing changed), two missing sounds, the tutorial's words.

**Chapter 3 (winter cabin cafe), state on 23 December 2026.** Built on branch `worktree-recipe-flow`, played in
GameSceneOne by `Chapter3Proto`; opened on the game map for 25 stars and 1000 coins (always, since 27 December 2026).

- **Days:** twenty, 18 + 2 star days (up to 2026.12.25 fifteen, 12 main + 3 bonus; `Chapter.DaysPerChapter`, `BonusDaysIn`), each 110 s (`Chapter3Proto.DaySeconds`; 150 s up to 2026.12.25, the star lines `DayMoney`: $ 45 to $ 80 since 28 December 2026, `Docs/balance-20-days.md` round 4), four snowflakes as patience (`Chapter3Flakes.cs`, same day). One
  customer at the counter orders one or two decorated cookies; served, they sit at a small table if one is free (one
  table; the star shop's Dining table, 12 stars, "Add one more dining set in the cabin", adds the second), order a drink and leave an empty plate to wipe.
- **Stars:** by the day's money since 23 December 2026 night (owner: "use money to measure stars for chapter 3 so we
  don't have to count customers, for money, choose balance ... consider that most of customers sit on the table in a
  level"). The money = the day's tips (`ScoreManager.PaidTipsToday`): the counter's $ 1 to 5 by speed and $ 5 for
  each table cleaned; not the day's pay. `Chapter3Proto.DayMoney` = 30,35,35,40,40,40,35,40,40,40,40,40,55,55,55
  (3 stars = that many dollars, 2 = 80 % rounded, 1 = more than half; `MoneyStars`, `StarsNow`, `EndDay`). The count
  follows the money during the day, but the hen draws no stars (`MoneyFlipClock.ShowStars` is false, owner 14 November):
  they show on the day end card (`Hud` → `StarProgressBar.Live`). From the day model (one table,
  two ovens; `Docs/economy-2026-12-23.md`, last section): an average player earns $ 55 to 63 a day ($ 50 on day 7), a slow one
  about $ 40, a very slow one about $ 30, a careful one about $ 80; a second table adds about $ 10, so the Dining table now helps
  the stars. `DayGuests` (6,6,6,7,7,7,7,7,8,8,8,8,9,9,9) is no longer the star rule: it only sets the length of the
  line outside the window (`FillLine`). Until that night the stars counted the customers served at the counter
  against `DayGuests`.
- **New cookies by day** (`Designs`): day 1 green tree (green cream, yellow cream zig-zag, jar: "36j") and pink snowflake mitten (four creams on day
  1: green, yellow, pink, white);
  day 2 gingerbread in a red dress; day 3 white tree; day 4 gingerbread in overalls and hot cocoa; day 5 cabin with
  round windows ("16"); day 7 striped mitten (yellow, blue, pink and the white cuff in any order, all stripes; brings blue); day 9 chocolate gingerbread; day 11 snowy cabin ("106"). Days 6,
  8, 10 and 12 to 15 bring nothing new.
- **Drinks:** milk (carton and bottle, four serves: a tap picks the milk up, a tap on the seated customer pours;
  refilled from the kitchen's carton). Hot cocoa from day 4 at the cocoa station on the serve table (the powder bag
  and a red mug, one object: a tap makes a cocoa in about 3 s, the bag pours and the spoon stirs, like the coffee
  machine; a tap on the full mug serves it; four serves, refilled from the kitchen's cocoa bag; the shop's Extra mug
  adds a second mug; its $ 1 on the table tip after a cocoa, in 2026.12.24 and 2026.12.25, is out again since 26 December 2026). A customer's glass or mug leaves the table with them; the empty plate waits for the wipe.
- **Holding plate** (the plate between the trays; called the serve plate or serving plate before 23 December 2026;
  owner: "i want the cookie can be put in serve plate at any state and bring back to deco plate"): two places side by
  side (three until 23 December 2026 night). A tap
  on a cookie on the decorating tray with nothing in the hand, or a tap on the plate itself with anything in the hand
  (`TapPlateSpot`), rests it on the plate at any stage: plain, part made, or finished with nobody asking. A tap on a
  plate cookie serves it when it is finished and ordered, and otherwise brings it back to the decorating tray (a shake
  when no place is free). A finished, ordered cookie on the decorating tray is served straight away, as before. The
  trash can takes a cookie from either place.
- **Day 1 tutorial** (`Chapter3Tutorial`): after the example tree and the milk it has the player use the holding plate
  and the trash can once each (owner, 23 December 2026): a cookie from a tray, one cream on it ("Tap the pink cream,
  then the cookie": the cream an open design of that shape starts with, `FirstCream`), "Tap the holding plate: the
  cookie waits there", "You can hold cookies here to use later" (the owner's words, 23 December 2026 night; the hand
  points at the cookie to tap back; it said "Tap the cookie to bring it back"), "Don't need it? Tap the trash can, then the cookie". The day
  stays held (`tutHold`) to the end of the tutorial, the first table cleaned: one customer only, nobody else walks in
  before that (owner, 23 December 2026 night). All its words: report, Q&A, "Chapter 3 tutorial texts".
- **Receipts in chapter 3** (owner, 23 December 2026 night): the pill shows over the person (over the seat they go to
  when served at the counter, over their head at the counter when no seat is free, over the seat of the table just
  cleaned; `SeatReceipt` 345 over the seat's place; on the tutorial day, while the day is held, over the counter
  head so the lesson's note does not cover it), stays 0.35 s after its pop and flies to the hen, shrinking
  (`Chapter3Proto.ReceiptOver`,
  `SimpleScorePopup.NextFlyToScreen`, `FlyAndDestroy`). Chapters 1 and 2 since the same night (owner: "did we change
  the receipt card style to all chapters? if so, apply fly to all chapters"; it is the same card): their receipt
  shows where it always did (the served side, the old height), stays the same 0.35 s and flies to the hen
  (`OrderSystem.CompleteOrder` sets `NextFlyToScreen` from `MoneyFlipClock.HenScreenPoint`); the Day 0 tutorial's
  `HoldNext` still keeps it for the tip note first.
- **Test builds only** (`Chapter.TestBuild`: TestFlight or a development build, and `Chapter.StoreBuild` false;
  never a store player): 100 stars (`SessionManager.TestStars`), $ 1000 once per game (`TestMoney`,
  `SessionData.testMoneyGiven`), the map's SHOP button, and on chapter 3's level map COOKIES: ALL / BY DAY
  (`Chapter3Proto.TestAllCookies`, PlayerPrefs): every cookie design, shape and cream open on any day. Also off in a
  store build (`Chapter.TestExtras`): the red "Skip tutorial (test)" button and the testers' served-count line. Apple's
  reviewer has a sandbox receipt too, which is why the store build carries the switch: `StoreBuild` is a constant, true
  only in the commit a store build is made from (2026.12.23 (11) was the first). Left on the receipt check on purpose:
  Unity test ads, no interstitials and the development analytics environment (they keep reviewer and tester runs out
  of the real numbers). A tester who spent gift stars and then installs the store build: the load path adds the
  missing stars to `starsGranted` once, so the count never goes below zero (`SessionManager`, after `GiveTestMoney`).
- **Locked shop cards** show the lock only, no words, and a tap says nothing (owner, 23 December 2026).
- **Table shadows** (owner, 23 December 2026: "use that same style for chapter 3 items. everything on table"): every
  thing on the serve table has the chapters 1 and 2 shadow: its own shape, (20,16,24) at 60 %, cast to the lower left,
  a crisp edge. Separate pictures `Chapter3/proto/<item>_sh.png` (trays, both boards, carton, bottle, cocoa trays, bag,
  mug, bin), placed by `Chapter3Proto.ShadeTable` / `Shade` from the pads in
  `Store/cchapter_2026-12-23_round10/shadows/out/pads.json` (rules and measurements in its `notes.md`; rebuild with
  `make_shadows.py`). The plate and the deco jar carry theirs painted in. A new table item needs its `_sh` picture
  and a `Shade` line.
- **Window, daylight to night** (owner, 23 December 2026: "outside of the window should be from daylight to night"):
  `Chapter3/proto/room.png` shows a pale snowy day through the glass (only the glass differs from the earlier dark
  view; made by `Store/cchapter_2026-12-23_round10/daywindow/build.py`, the earlier picture in its `orig/`);
  `Chapter3Night` fades `room_night.png` over it at dusk and night as before. The window frame pictures are unchanged.
- **Shelf string lights** (owner, 23 December 2026): `Chapter3/proto/shelf_lights.png`, a full-room layer over the
  night picture, so they are lit day and night (`Store/cchapter_2026-12-23_round10/lights/lights.py`).
- **Ads on the branch** (owner, 23 December 2026: "for this release, i want no between level ads but we will have ads
  on replay everytime"): no ad when a new day starts or after a finished day (`InterstitialAdService.NewDayAdsOn`
  false); a finished day played again from the map and Restart inside a day show the ad every time, also as the
  first play after the app opens; still at least 45 s between two ads, none with Remove Ads or on TestFlight.
- **Shop** (`CookieShop`): Big decorating tray $ 150 (from day 1 since 24 December 2026; after day 2 before), Extra mug $ 100 (after day 4; $ 200 until 23 December 2026 night), Third oven $ 240
  (after the second oven; works in every chapter), Big baking sheet $ 150 ($ 300 until 24 December 2026) (the cabin decorations of 24 December 2026 are not in the game: `systems/05`). The holding plate is always on the table;
  the Big cocoa jar and the Second milk bottle are no longer sold.
- **Art of 23 December 2026:** room with a half-circle arch window whose feet touch the screen's edges, a plain upper
  wall and upright boards on the cream band (`Store/cchapter_2026-12-23_round10/wall`; the window numbers are in
  `Chapter3Proto.MakeLine`); dark green cookie trays, drawn deeper than painted (208 x 146 since 23 December night, 220 before; cookies on the floor:
  `TrayPlace`); the cream bags of 20-22 December (108 x 249); red mugs with an empty handle gap; the served milk is the
  juice icon's glass (`cup_milk`, `table_milk`); serving plate 5, the enamel square with a saffron rim
  (`Store/cchapter_2026-12-23_plate2`, option 5 of seven), drawn at the table's angle since 23 December night (0.654
  of its depth, 230 wide on the table, two cookies of 100 side by side: `PlateSlot`); small eating table 13, its top at 41 % of the screen, the
  seated waist (`SmallTableTopLine`; the knee row is 43 %).
- **Serve table, fixed places (23 December 2026, round 10):** nothing on the serve table is moved by the player (the
  kitchen still is). Back row: four trays and the plate. Front row from the left: milk on its blue gingham cloth
  (`milk_cloth`, the kitchen table's cloth; it bounds the carton and the bottle), deco jar, decorating tray, cocoa on
  its tray, trash can at the far right (`BeginDay`, "the front row"). **Since round 11 (23 December night) the
  decorating tray stands on the table's middle, whatever its size**: milk and jar at its left with three equal gaps,
  the cocoa station and the bin at its right with three equal gaps; that side is the tight one, so the station and the
  bin are drawn smaller there when they must (`cocoaScale`, 0.8 to 1: the second mug, the wider board). The default
  board is 336 x 211 (cookie 184 at (0, 24); it was 290 x 182 and the cookie's top stuck out). The shop's Big decorating tray is
  the same wooden board made wider (`board_big`, 961 x 447 drawn 365 wide, two cookies of 150 at (-78, 15) and (78, 15);
  `Store/cchapter_2026-12-23_round11/board/wide_board.py`; the paper-lined tray of round 10 is in its `orig/`). Trash
  can 3 of 3, the pot without handles (`Store/cchapter_2026-12-23_round11/bin/bin3.py`, 127 high). The milk's cloth
  lies 9 to the left of the milk's middle, so the carton and the bottle stand in its middle. Wall pattern 2
  (snowflakes) and the window seat run into the arch frame (`round11/wall/wall2.py`, `round11/seat`). The
  milk bottle's five levels carry the surface line at the milk's top (`milk`). The standing customer's bubble stands
  on their own head (`HeadTop`, from the sprite's outline). The wiping cloth stays.
- **Art of 26 December 2026 (the owner's picks, for the release after 2026.12.25):** the window has an inner cream wall and base blocks and a
  rounded cushion, the table's front has hearts, pink corner brackets and a pink-striped rail (`table.png`), the trash can is a woven basket with a red
  gingham liner. The four room pictures come from one script, `Store/cchapter_2026-12-26_window/build_game.py`: `room`, `room_night` and the two
  `window_frame` overlays (the bars over the line of customers outside) must always be made together. In full night the day's bars are
  switched off (`barsDay` in `Chapter3Proto.LineTick`): two soft-edged overlays on top of each other show as a light line. Chapter 1's apple
  and bread baskets are in the kitchen basket's style (`Store/style_unify_2026-12-26/out3`).

Still open: `Docs/TODO.md`. Decisions that still hold (owner): one customer at a time in the middle of the serve table;
a fixed menu of milk and cookies (hot cocoa added as a recipe on day 4); winter outfits for chapter 3 only (process and
lessons: `Store/characters/winter_playbook.md`); a small chapter 3 shop ("mainly about making the cookies"). The secret
Day of the Dead chapter: `Docs/chapter3-and-secret-plan.md`. Detail and paths: memory note `cchapter-indoor-cafe`.

## 11. Keeping this manual current

Change it when a fact changes, in place: this file is the current state, not a diary. Put dated notes in
`Docs/history/`, game numbers on the report's Mechanisms page, and save new editor recipes to `Docs/tools/recipes`
(`/tmp` and the scratchpad are wiped).
