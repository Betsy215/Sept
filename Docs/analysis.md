# The analysis routine

How every "analysis" for the owner is made, and the checks that run with it. Written 11 December 2026, after a
player finished all 28 days without one ad and the owner had to notice it and ask why (owner: "i want you to catch
these mismatch during analysis instead of me noticing and asking").

**The rule: every analysis runs every check below, and anything a check flags goes on the analysis card with its
reason, in the same turn.** A number that does not fit (plays with no ads, ads with no income, an old version still
played, events Unity refused) is reported before the owner sees it. If the reason cannot be proven, say what is known
and what would prove it.

Before answering "does the game do X": grep the code and `Docs/MANUAL.md`. On 11 December I answered "the game has no
update check" from memory; `UpdateGate.cs` had been in every build since 2026.11.24.

## Sources

| What | Where | Notes |
| --- | --- | --- |
| Impressions, page views, downloads | App Store Connect, Analytics, Metrics (`appstoreconnect.apple.com/apps/6755611355/analytics/metrics`) | Days are UTC. The API key cannot read analytics; read the page in Chrome. If signed out, ask the owner to log in |
| What players did | Unity Analytics, SQL Data Explorer, table `EVENTS` (production environment) | `Docs/tools/analysis/explorer_helper.js` + `checks.sql` |
| Ad requests, impressions, revenue | Unity Ads, Reporting (`.../monetization/reporting`) | Days are UTC. Recipe below |
| Events Unity refused | Unity Analytics, Event Manager (production) | Banner "Events failed to import" and the Invalid Events column |

Days are UTC everywhere; count players on the same UTC day as Apple's numbers. Every table shows the real counts
AND the rate per 1,000 impressions (owner, 10 December 2026).

Devices left out of player numbers (first six characters of USER_ID): the owner `85d598` (since 3 December 2026; the same id
on TestFlight and on the App Store copy) and `ec14c6` (before); the editor
`4cc8b6`; Apple's reviewers `a443a7`, `a481a5`, `780d66`, `9610b1`, `01811e`, `bd097a`, `aec58c` (2026.12.16, 17 Dec), `1ba4a8` (2026.12.17, 18 Dec), `22aefd` (2026.12.17, 21 Dec), `fe6f72` (2026.12.23, 24 Dec), `e8ab9e` (2026.12.24, 24 Dec), `fa1887` (2026.12.28, 28 Dec), `992c11` (2026.12.29, 29 Dec), `3f7b38` (2026.12.30, 30 Dec), `2d36a3` (2026.12.25, 25 Dec; a launch within minutes of a submission, with no tutorial step, is Apple's check). Unity Ads' report cannot
leave them out, so check C4 keeps them in.

**The owner's own play** (owner, 25 December 2026: "save my device id so you know it's me"): every analysis says when and
what the owner played, from both environments, and never counts it. After a reinstall the id can change: look for the
phone's model in `clientDevice` and for play in `development` at the same hours. Going from TestFlight back to the store copy
shows at Apple as a US redownload.

**New or returning?** `newPlayer` only means a new install. Before calling a player new (25 December 2026: two US
"new" players were not):
1. Apple's redownloads of that day by country (`storefront`) and by iOS version (`platformVersion`; with a
   `dimensionFilters` of `{dimensionKey:'storefront', optionKeys:['143441']}` both at once for the US).
2. The phone: `EVENT_JSON:deviceModel` in `newPlayer` (not in `clientDevice`, which has the screen, the chip and no model), `osVersion`, `timezoneOffset`, and earlier players with the
   same model and iOS in that country. `idfv` changes when the game is deleted, so it cannot link them.
3. `timezoneOffset` is an hour off at times (the same phone reports -0700 and -0800): use it as a hint only.

**Reading long results:** JavaScript answers are cut at 1,000 characters. Write the output into a `<pre>` in the tab's own body
and read it with `get_page_text`.

## The checks

Run them with `python3 Docs/tools/analysis/build_checks.py <first day> > run.js`, paste `run.js` into the SQL Data
Explorer page (after `explorer_helper.js`), read each with `__f('C1')` ... `__f('C10')` (C8 and C9 are read on the dashboards, not by a query).

| Check | Question | Flag when | What it usually means |
| --- | --- | --- | --- |
| **C1** ad chances against ads shown, per player | Did every player who reached ad days see ads? | a player with 2 or more ad chances saw under half, or missed 2 or more while online | `offline` (events arrived hours late): no ad possible. Online and missed: no ad was loaded (no fill, slow network) or quick restarts inside the 45-second rule; look at the player's timeline |
| **C2** `adSlot` by result | Why did each ad chance pass without an ad? (builds after 2026.12.09) | any `offline`, `notStarted`, `loading`, `loadFailed`, `showFailed`, `noCallback`; say how many chances and players each | `notStarted` + `AD_BLOCKER_DETECTED` = an ad blocker. `loadFailed` + `NO_FILL` = Unity had no ad for that country. Many `firstDay` / `earlyDay` = the game's own rules leave few chances (tell the owner the share) |
| **C3** `adProblem` and `adsStarted` | Did Unity Ads refuse to start, load or show? | any `adProblem`; `adsStarted` with `tries` above 1; players with day starts and no `adsStarted` while online | Unity Ads' own reason is in `reason` / `detail` |
| **C4** ads in the game against Unity Ads' report, per day and country | Does Unity count what the game showed, and pay for it? | game `started` and Unity impressions differ by more than 2 a day (old builds: Unity up to a quarter higher is normal, they only log an ad's end); a country with impressions and revenue 0; many requests with few impressions | Unity lower than the game: impressions not counted (invalid traffic, test mode). Revenue 0: low-paying country. Requests without impressions: no fill |
| **C5** offline play | Who played without internet? | any player with finished days that arrived more than 2 hours late | Those days can show no ad and no update card |
| **C6** old versions | Is anyone online on an old version more than 36 hours after the newest release went live? | such a player exists | The update card (`UpdateGate`) should have stopped them: check the release times (each release restarts the 36 hours), then the card itself |
| **C7** the funnel's own sanity | Do day starts, day ends and launches fit together? | more day ends than starts on a day; launches with no events after | Lost events or a new code path that skips a log |
| **C8** Event Manager | Is Unity dropping any event? | the "Events failed to import" banner, or Invalid Events above 0 for a custom event | A schema or parameter is missing on the dashboard (adsStarted, 23 November to 11 December 2026) |
| **C9** downloads against new players | Do Apple's downloads show up as new players? | Unity `newPlayer` under half of Apple's first-time downloads over a week | Downloads never opened, or analytics not starting |
| **C10** closing the app to get away from an ad | Do players quit when an ad comes up? | any launch on the newest version that ends and is opened again within 10 seconds | An ad comes too early after opening the app. Old builds: 18 of 29 players on 2026.11.24 did it; none on 2026.12.07, where the first day after opening has no ad |

What the checks found on their first run (27 November to 11 December 2026): two players with ad chances and no ads,
both offline (0ce198 DE, 33 chances; 05bfca DE, 6); one online player (5062fd VN) with 24 chances and 13 ads, the
rest lost to quick restarts of one day and an ad that was not loaded; 109 Unity impressions against 83 logged ads:
the 26 others are almost all ads the player got away from by closing the app (the ad started, so Unity counts it; it never
ended, so no `adWatched`; e.g. 488062, US, 5 December: four launches closed inside 45 seconds, four impressions);
`adsStarted` dropped for three weeks (no schema). Under the rules of 2026.12.07
(ads from day 4, none on the first day after opening the app) 13 day starts gave 1 ad chance.

Second run, 12 December 2026 (for 11 December): C10 flagged 2026.12.09 falsely, because the Unity 6 build changes the
`sessionID` a few seconds after the launch; the query now counts by `gameStarted`. Unity Ads' report has no request
from China in a week in which three Chinese players played: Unity Ads does not start there. The report's cards count
"saw the game" and "opened the page" in Apple's **Unique Devices** metrics (Impressions (Unique Devices), Product
Page Views (Unique Devices)), downloads in First-Time Downloads; also read Usage, Crashes after a new version.

## Unity Ads' numbers by day and country

**Since December 2026 the dashboard is "Monetization" (`/monetization-v2/reporting/performance`) and the recipe below
no longer fires.** Since 24 December 2026 open it from the side menu (Monetization, then Performance): the address alone
says "Page not found", the Event Manager's too (Analytics, Event Manager). Read the table view (Last 7 days, Daily) with `get_page_text`; for countries tick Country under
Dimensions, expand a day's row, then untick Country again (the view is saved). Apple: the App Store Connect tab can
POST `/analytics/api/v1/data/timeseries` itself (see the record, entry of 17 December 2026).


Open `.../projects/568be95c-.../monetization/reporting`, hook XHR for `stats/v1` (same hook as the helper, test
`/stats\/v1/`), tick a metric off and on so the page sends its request, then re-POST the captured **metrics** request
(the one whose body has `metrics`, never the `report-configs` one, which saves the owner's report settings) with
`{metrics:['requests/network','impressions/network','revenue/network'], groupBy:['day','country'], start, end, strictTimeRange:true}`.
The answer's `stats` rows carry `timestamp` (UTC day), `country` (lower case) and the three metrics.
Unity counts an ad at its start, the game logs it at its end, and an ad closed with the app never: compare hours with that in mind
(27 December 2026: an ad begun 21:59:55 and logged 22:00:48 had looked like one too many).

## The schedule

**Since 29 December 2026: every day about 10 am Pacific, for the last whole UTC day** (owner, 28 December 2026: "what is the best
time to do analysis based on the timezones unity/app connect use, let's pick a time and use that time to do analysis"). Cron
`31 9 * * *` (it fires up to 30 minutes late; the job of 28 December fires at 10:01).
Until 5 January 2027 two more rounds a day, balance at 3 pm and marketing at 8 pm: `Docs/watch-week.md`.

- App Store Connect, Unity Analytics and Unity Ads all count UTC days: a day ends at 4 pm Pacific (5 pm in summer time).
- Unity Ads runs up to ten hours behind (23 December, 20:45 UTC: data to 16:00; 28 December, 20:45 UTC: data to 11:00), the game's events up to about 70 minutes, more after
  offline play. Apple's finished day was there at every morning read, the earliest 17:00-17:06 UTC (9 am Pacific in winter); before that
  nobody has looked, and Apple's help names no hour. Read then, a day changed later by one or two people at most (363 to 365, 567 to 568).
- 10 am Pacific is 18:00 UTC in winter and 17:00 UTC in summer time: inside what was seen, both halves of the year.
- **On the report before 11:45 am, every day, with no end date** (owner, 30 December 2026: "i will review this project's report once a day, around noon time. so i
  still want you to do daily analysis so i can see the game performance"). The Analysis section always shows **the two-week charts** (saw the game, downloaded, finished
  day 1, ad income): write the day's row into table 3.2 of the record (a number that could not be read: "not read", never empty or 0), a release day's note beginning "**<version> live at ...**", then run
  `python3 -I Docs/tools/analysis/glance.py`. They stay when the owner ticks the day's card away. `glance.py show` prints the week sums for the card.
- **Player by player** (the owner, 31 December 2026: "for the daily analysis, show me player by plaer so i know how each play plays, like which day etc, what version etc."): the day's card lists every player of that day, by
  `python3 -I Docs/tools/analysis/dayplayers.py <UTC day>`, between `<!--PLAYERS-->` and `<!--/PLAYERS-->` in the card. It needs three results of `players.sql` for that day in the raw folder: X1, X2 (as for the player record) and X3 (one row a player and day, every version;
  save its lines as `X3_<from>_<to>.txt`). For each player: country, device, version, new or back (and how far before), time and minutes, each day played with stars and money, what they bought after which day, ads, where they stopped. `show` prints the same in words.
  `earned` on a replayed day is the tips alone. The last whole card as a pattern: `git show ea495f8e:Docs/tools/report_page/index.html`, card `an1231`. When a day has more than about fifteen players, keep the ones who finished a day in full and give the rest one line each.
- **Only the whole day** goes into the card and the tables; the day still running only when the owner asks for today.
- The same job looks once at Apple's open reviews (`asc_ppo.py status`, `asc_event.py status`); the hourly watch was stopped on the
  owner's word on 28 December 2026 ("we don't need to do hourly watch for the review").

**From 21 to 28 December 2026: every day about noon, while the App Store product page test runs** (owner: "we are doing
the AB test. I want to leave this test on for a while ... do analysis every day once a day"). Cron then `7 12 * * *`.
(That test, A / B sky icon / C red strip, was stopped on 26 December 2026; an icon-only test, A red icon and B sky icon on the same pictures,
follows once Apple has reviewed it: `asc_ppo.py status` says which one runs, `Docs/ios-testing-and-release.md` section 5 has both. The daily rhythm stays.)
Each daily analysis carries the test's numbers (`Docs/tools/asc_ppo.py status`, App Store Connect's test page), and
the days that ended with no star (`dayFinished`, `stars` 0). The new version on the recipe-flow branch waited for the owner's word; it came on
23 December 2026 night: version 2026.12.23 (11) was submitted (23:48 PST) and went live on 24 December 2026 at 06:45 PST
(14:45 UTC; Apple's analytics days are UTC, so 24 December UTC is a mixed day: before / after comparisons use 23
December UTC and earlier against 25 December UTC and later, and every day table is split by app version). The test
keeps running through the release; from 24 December on its numbers mix two versions of the page (new pictures and
video on A, the old ones still on B), so say so in each read. When the test ends the
schedule below returns.

Since 14 December 2026 the analysis is no longer made every day (owner: "in stead of doing analysis everyday, let's
do it maybe every few days to see a more meaningful result ... do it automatically and report it to me recurringly").

| When (Pacific) | Covers (UTC days) |
| --- | --- |
| Monday, about noon | Thursday to Sunday (4 days) |
| Thursday, about noon | Monday to Wednesday (3 days) |
| First Monday of a month | also the month against the month before |

- **How it runs:** a recurring job in the Claude session (`CronCreate`, cron `7 12 * * 1,4`; its prompt names this
  section). Such jobs live only in the open session and end after 30 days: the last run creates the job again, and
  **every new session checks `CronList` and creates it again if it is missing**, then makes up a missed report.
- **It needs** Chrome signed in to App Store Connect and Unity. Signed out: write that on the report's Next (the
  owner logs in; never type a password), report what Unity gives, and add Apple's numbers when the login is back.
- **Each report is ONE card** in the report's Analysis section, replacing the last, and an entry in the record:
  1. One line: better, the same or worse than the period before, and why.
  2. The days of the period, the period's total, and the period before: saw the game, opened the page, downloaded,
     new players, finished day 1, ads shown, income (real numbers and per 1,000).
  3. The last 7 days against the 7 before (every weekday once on each side), with reached day 4 and came back the
     next day.
  4. Where new players stop, by version (table 3.4 of the record).
  5. The ten checks: flags with their reason; one line for what is clear.
  6. "Worth doing": at most three points. No game change without the owner's tick or ask.
- **Queries:** `Docs/tools/analysis/period.sql` (P1 per day, P2 cohorts by first day, P3 by version, P4 players on
  day 4 or later, P5 every player of every day, P6 ad events one by one), built with
  `python3 Docs/tools/analysis/build_checks.py period.sql <first day> [P1 ...]`; the checks as before.
- **The player record** is brought up to date with every report and every analysis the owner asks for ("The player
  record" below): the important notes into `notes.json`, `players.sql` for the days since the last pull, then `players.py`.
- **Between reports:** nothing, unless the owner asks. A release gets its before and after in the first report
  that has three full days of the new version.
- The SQL Data Explorer's editor is empty on opening: type `select 1` and click Run once so the helper can copy the
  request; leaving the page then needs `force` (the "unsaved changes" dialog is about that query).

## The record

After every analysis, in the same turn, add it to `Docs/analysis-log.md` (owner, 12 December 2026: "keep a well
documented record about our analysis, so we can keep monitoring and improving the game"): a dated entry, the new
rows in its tables, and findings and open questions added, updated or closed. The report shows the newest card only.

**The important notes go on the Player data page, with every analysis** (owner, 27 December 2026: "for today's analysis, i want
you to keep the important notes to player data tab, do this everytime you do analysis, document this"): add a dated entry on
top of `Docs/player-data/notes.json` (date, what it covers, then five to nine notes: a short bold claim and its numbers), run
`players.py`, update the page. Only what helps to tune the game later: stars, hard days, where players stop, replays, ads,
money and stars held, the week's funnel. Plain words, Pacific times. Correct an older note that new data overturns and say when.

## The player record

Owner, 26 December 2026: "I want you to record the meaningful player data by meaningful I mean they actually played
several days, I think at least five days ... so we can in the future, if we need to balance the mechanism, tune the
money, the difficulty, we can use these as reference ... for some other players like who only played one day or just
several days, we don't have to keep a record of their whole data, but keep some simple data ... You can record
whatever you want, and you can keep modify the way you record ... I want you to have some more control over this
player data recording thing". The aim, same note: "a good balance of difficulty, and we want player to have the motive
to replay and 3 stars is good".

- **Scope:** play on app versions 2026.12.23 and later (tips and a day's pay; live since 24 December 2026 14:45 UTC),
  production, without the excluded devices above.
- **Kept in detail:** every player who finished 5 or more different game days on these versions. Per try of a day:
  UTC time, version, stars or how it ended (`left` with its reason, `none` = no end logged: the app was closed),
  earnings, the day's pay in them, tips, the stars today's lines would give for those tips, seconds, foods on. Per
  day: best stars, tries to pass, tries after passing (played again by choice). Per player: country, iPhone or iPad,
  first seen, versions, play on older versions, launches, play days, purchases in order (coins or stars, after which
  day), ads, where they stopped, totals, the state at each chapter's end, and their events (`log`).
- **Kept for everyone else:** one line (first and last seen, versions, days finished with their stars, tries,
  purchases). A player who reaches five days later moves up with the whole history, as long as the raw files are
  there; without them only what came after, and the old line stays in `earlier`.
- **Across the players in detail** (`days`): each game day as played: players, stars of the first try played to its
  end, the same by today's lines, restarts before it, tries to pass, played again, median tips beside the day's
  lines, median seconds. This is the tuning reference.
- **Where:** the store `Docs/player-data/players.json` (in git); the page `Docs/tools/report_page/players.html`
  ("Player data" in the report's navigation; written by the tool, never by hand, and without boxes: the owner's notes on it are `pd.note` in
  `ticks/state`, a box on the report's own page); the raw query results in `Desktop/Sept/Store/analysis/player_data_raw/` (not in git).
- **Privacy (the repository is public):** in git only the first six characters of a player id, the country code and
  iPhone or iPad. No device model, OS version, IP or vendor id; the query itself turns the model into iPhone or iPad.
  Whole ids stay in the raw folder.
- **To update:** `python3 Docs/tools/analysis/build_checks.py players.sql <first UTC day> > run_players.js`, paste it
  into the SQL Data Explorer (production, helper as in "Sources"), save `__f('X1')` and `__f('X2')` as they come as
  `X1_<from>_<to>.tsv` and `X2_<from>_<to>.tsv` in the raw folder, then `python3 Docs/tools/analysis/players.py`.
  Days that overlap an earlier pull do no harm (key: player + event time + event), and the store alone is enough to
  build on (it holds the events of the players in detail). Start the pull a day before the last one's end.
- **Getting a result out of the page:** put the text into a `<pre>` inside an `<article>` appended to the body;
  `get_page_text` then returns that element alone. Compare `crypto.subtle` SHA-256 of the text plus a line break with
  `shasum -a 256` of the saved file before using it (26 December 2026: 366 events, both files matched).
- **Every analysis updates it and may change what is recorded** (the owner gave this to Claude to manage): add the
  field in `players.py` (`build` for the players in detail, `short` for the others, `page` for the page) and the
  column in `players.sql`; the store is written again from the events each time, so old players get the new field.
  Say on the page's "What is kept" what changed.
- **How to read it:** `dayEarnings` = tips + the day's pay paid now (100 / 150 / 200 for 1 / 2 / 3 stars, on a
  better replay only the gain), so tips = earnings less that pay; the tool works it out from the day's earlier
  tries (checked on 2026.12.24: every try's stars follow from its tips and `StarRule`'s lines). Version 2026.12.23
  gave stars in chapters 1 and 2 by customers served and had lower lines in chapter 3: compare by tips and by "today's
  lines", not by its stars. Items whose name starts with `Star` are paid in stars. A restart logs `dayLeft`;
  closing the app logs nothing.
- **Foods on** (`foodsOn`) is dead data in builds from 18 December 2026 up to 2026.12.25: "Bread,Coffee,Apple" for every new
  player on every day (finding F37). Right from the first build after 27 December 2026.
- **Not in the data:** the wallet, daily treats (coins and the gift star), the gift stars of day 9 and chapter 2,
  what a treat ad paid. `coins_left_estimate` = earned, less spent, plus 50 a coin video (a coin video pays 20 from the release after 2026.12.25: `players.py` must then count by version); for a player with play on
  older versions it leaves out what they carried in. A chapter opened for 15 stars is not logged: the tool sees it
  when the chapter's first day starts before the chapter before is done. The gap closes with the event `dayPurse`
  (`day`, `coins`, `starsHeld`: what the player holds as a day ends), in builds after 2026.12.25 (26 December 2026;
  defined in Unity's Event Manager in both environments the same day). Once a build with it is live: add it to
  `players.sql` and let `players.py` show the real wallet and stars in hand beside the estimate (two days' coins
  apart, less what was earned and spent between, is what treats, gifts and a chapter's price moved). **In the data since 2026.12.29's first players (30 December 2026).** "Try again" on the
  day-end card takes that try's tips back before the day runs again, so `earned` and `coins_left_estimate` are too high after it; the purse is right.

## The card

- A scheduled report follows "The schedule" above; the points below hold for it and for a single day asked for in between.
- Lead with one line: is the day normal, and against what (a usual day = the last full week's average).
- The funnel table: impressions, page views, downloads, new players, day 1 finished; real numbers and per 1,000.
- A **Checks** line: "all ten clear", or one bullet per flag with the reason and what is being done.
- Single days swing a lot at 2 to 9 downloads a day: compare weeks before calling a day good or bad.

## Version boundaries (read before comparing days across versions)

Branch `worktree-recipe-flow` changes what three numbers mean. They change with the first RELEASE made from it (the
store version of that day; TestFlight builds 2026.12.20 (0) and later already have them, on the owner's device only):

- **Day indexes** (`day` in the events, from 1): 2026.12.17 and older chapter 1 1-12, chapter 2 13-28; 2026.12.23 to 2026.12.25 chapters at 1, 13 and 25; **since 2026.12.28
  at 1, 21 and 41** (twenty days each). `players.py` (`norm`) and check C1 turn the older numbers into the new ones; `period.sql` does not: query by app version.
- **`dayFinished.dayEarnings`:** tips + the day's pay paid for that day (about 120 to 280). Before: the level score
  (sale + tips at full rate, 300 to 900).
- **`shopPurchase.price`:** coin prices are about a third of the old ones (Yoga 110, was 320).

