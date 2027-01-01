# Analysis record

The standing record of what the numbers have shown, so the game can be watched and improved over time.
Started 12 December 2026 (owner: "keep a well documented record about our analysis, so we can keep monitoring and
improving the game"). How an analysis is made, and the ten checks, are in `Docs/analysis.md`.

**Keeping it:** after every analysis, in the same turn: (1) add a dated entry in section 7, (2) add the day or week
to the tables in section 3, (3) add, update or close findings in section 4 and questions in section 5.
Numbers are never rewritten silently: a corrected number gets a note saying what it was and why it changed.
The report's Analysis section shows only the newest card; when the owner clears it, the cards go to `Docs/history/`
and this file stays the record. Since 14 December 2026 an analysis is made every Monday and Thursday, not every day
(`Docs/analysis.md`, "The schedule"). From 21 December 2026, while the store's product page test runs, it is daily
again, each entry with the test's numbers. From 29 December 2026 it runs about 10 am Pacific instead of noon and covers the last
whole UTC day only (`Docs/analysis.md`, "The schedule", has the reasons).

## 1. How to read the numbers

| Word in tables | Exactly |
| --- | --- |
| Saw the game | App Store Connect, Metrics, **Impressions (Unique Devices)** |
| Opened the page | **Product Page Views (Unique Devices)** |
| Downloaded | **First-Time Downloads** (no redownloads, no updates) |
| New players | Unity Analytics `newPlayer` events of that day (a few first launches send none; noted where known) |
| Finished day N | Of that day's new players, how many **ever** finished day N. Recent days still grow for a few days |
| Per 1,000 | Per 1,000 who saw the game. The owner's base for every comparison since 8 December 2026 |
| Ads shown, income | Unity Ads' own report. It cannot leave the owner's store-build tests out |

- **Days are UTC days** at Apple, Unity Analytics and Unity Ads: a "day" runs 4 pm to 4 pm Pacific.
- **Left out of player numbers:** the owner `85d598` (both environments, since 3 December) and `ec14c6` (before); the editor `4cc8b6`; Apple's review `a443a7`,
  `a481a5`, `780d66`, `9610b1`, `01811e`, `bd097a`, `aec58c` (2026.12.16), `1ba4a8` and `22aefd` (2026.12.17), `fe6f72` (2026.12.23), `e8ab9e` (2026.12.24).
- **Country:** Unity's country is where the phone is (its network); Apple's is the account's store. A "China" player
  is usually a person in China with another country's Apple account. China mainland is off sale since 18 November.
- **Small numbers:** 2 to 9 downloads a day. One day proves nothing; compare weeks.
- **A `newPlayer` is a new install, not always a new person** (25 December): who deletes the game and downloads it again gets a
  new id. How to tell: `Docs/analysis.md`, "New or returning?". Rows before 24 December were not checked for this.
- **`gameEnded` before a launch:** Unity's SDK sends `gameEnded` only when the app quits in order
  (`Application.quitting`), never on a crash. A reopen after `gameEnded` = the player closed the app (23 December).

## 2. What changed when

Needed to read every table: a jump or a drop is usually one of these.

| When (Pacific) | What |
| --- | --- |
| 13 Nov 2026 | 26.11.13 live |
| 14 to 25 Nov | Six releases in 12 days (26.11.21 with Remove Ads, 26.11.22 with 15 Stars, 26.11.18, 26.11.20, 2026.11.24): many impressions, weak ones |
| 18 Nov | China mainland taken off sale |
| 24 Nov | **2026.11.24**: update card (`UpdateGate`, due 36 hours after a release); the between-days ad moved to the start of the day, from day 3. Header picture published on the store page that evening |
| 2 Dec | **2026.11.30** live (release-day spike: 550 saw the game): new icon (cookie truck); between-days ads from day 6 |
| 8 Dec, 6:15 am | **2026.12.07** live: new store texts (subtitle, keywords, description, promotional text); half tips and new prices; ads from day 4 or any replay, **never on the first day after opening the app** |
| 10 Dec, 12:25 pm | **2026.12.09** live: Unity 6 build; customer outline, night light, chef's note, "New customer!" cards |
| 11 Dec | `adsStarted` created on Unity's dashboard (it had been thrown away since 2026.11.24); arrives from 1:33 pm |
| 11 and 12 Dec | TestFlight only: 2026.12.11 (0) and 2026.12.12 (0) with the ad reason logging (`adSlot`, `adProblem`), five fixes, candy effect 5. **Not on the store**: the store has no ad reasons yet |
| 14 Dec | Analysis every Monday and Thursday instead of every day (owner) |
| 17 Dec, 4:22 pm | **2026.12.17 (0)** submitted (winter customers in chapter 1, candy effect 5, the ad reason logging, the second icon); it replaced 2026.12.16 of the same morning. **Still "Waiting for Review" on 20 December, 9:40 am** (read in App Store Connect): the store runs 2026.12.09 |
| 21 Dec, 3:31 am | **2026.12.17 live** (11:31 UTC; 83 hours after the submission): the store now has the winter customers, candy effect 5, the second icon and the ad reasons (`adSlot`, `adProblem`). The update card for players on 2026.12.09 is due from 22 December, 23:31 UTC |
| 21 Dec, 12:59 pm | Apple's product page test (A the page as now, B sky icon, C red strip pictures + video; 66 % of visitors to B and C) **sent to review**. Still `IN_REVIEW` on 22 December, 18:20 UTC (`asc_ppo.py status`): no test numbers yet. **`APPROVED` on 23 December, 16:00 UTC**, not started (Apple's `startDate` field reads 22 December 10:43 am Pacific; the test runs only when started, with the owner's yes) |
| 22 Dec, 10:43 am | **The product page test runs** (corrected 23 December noon: it started itself when Apple approved it; the API keeps the state `APPROVED` with this `startDate`, Apple's analytics page shows it as Running since 22 December. The entries of 23 December morning read it as "not started"). First table read 23 December 20:55 UTC: no impressions yet |
| 23 Dec, 11:48 pm | **2026.12.23 (11)** submitted (the chapter 3 release: the game map, chapters of 12 / 12 / 15 days, recipes by day, tips and a day's pay, the cookie cabin; eight new pictures for iPhone and iPad, a new preview video; description, promotional text and keywords unchanged). Release by itself once approved. Until it went live the store ran 2026.12.17 |
| 24 Dec, 6:45 am | **2026.12.23 live** (14:45 UTC; 7 hours after the submission; Apple's lookup `currentVersionReleaseDate` 2026-12-24T14:45:55Z). Apple's analytics days are UTC: **24 December UTC is a mixed day** (2026.12.17 until 14:45, 2026.12.23 after), 23 December UTC is the last full day of 2026.12.17, 25 December UTC the first full day of 2026.12.23; compare before / after on full days and by app version. The store page changed at the same moment: eight new pictures and the new preview on the default page (arm A of the product page test); **arm B (sky icon) still shows the old pictures and video**, arm C its red strip set, so the test's numbers mix two pages from this day on (say so in each read). In this version `day` 25-39 is chapter 3 (in 2026.12.17 and older 25-28 is chapter 2's old days 13-16): split every day table by app version. Players updating from 2026.12.17 go through the save migration to chapters of 12 days (never run on a real device save; watch for players stuck) |
| 25 Dec, 12:16 pm | **2026.12.24 live** (20:16 UTC; 21.5 hours after the submission): higher star lines by tips, demos for new recipes, customers by day, ads before days 4, 7, 10 (13) and once before a new chapter's first map; What's New B and three description lines. **25 December UTC is a mixed day** (2026.12.23 until 20:16); 26 December UTC is mixed too (row of 26 December, 1:46 pm) |
| 25 Dec, 12:50 pm | App Store event "Winter Cabin Cafe Opens" sent to review, 27 December 14:00 UTC to 27 January 14:00 UTC. If it shows, visits from it count as a new source in Apple's analytics |
| 25 Dec, 5:57 pm | **2026.12.25 (0)** submitted: an ad at every switch to another chapter, a day clock on the table, sound on the map, each chapter its own table and kitchen, welcome lines in chapters 1 and 2. What's New unchanged, two description lines new. Live by itself once approved: 2026.12.24 then has only a few days of its own numbers, compare by app version |
| 26 Dec, 1:32 pm | **The product page test (A, B sky icon, C red strip) is stopped** (21:32 UTC; the owner's "yes icons"). From then on every visitor sees the live page, until the icon-only test (A red icon, B sky icon, the same pictures, half each) is through Apple's review; it could not be sent yet, Apple had two submissions in review already. **26 December UTC is a mixed day for the store** (three pages until 21:32, one after) |
| 26 Dec, 1:46 pm | **2026.12.25 live** (21:46 UTC; 19.8 hours after the submission): an ad at every switch to another chapter, a day clock on the table, sound on the map, each chapter its own table and kitchen, welcome lines in chapters 1 and 2. **26 December UTC is a mixed day** (2026.12.24 until 21:46), 27 December UTC the first full day of 2026.12.25. 2026.12.24 was live for 25.5 hours and has no full UTC day of its own: compare by app version, not by day |
| 26 Dec, 1:48 pm | The icon-only product page test (A red icon, B sky icon, the same pictures, half the visitors each) sent to Apple's review (21:48 UTC). Nothing changes on the store until it is approved: every visitor sees A |
| 28 Dec, 10:05 pm | The icon-only test taken back from Apple's review, unreviewed, to make room for the release (the owner's yes); sent again when a place is free. Nothing changes on the store: every visitor sees A |
| 28 Dec, 10:06 pm | **2026.12.28 (3)** submitted (29 December 06:06 UTC): 20 days a chapter with star days, doors at 25 stars and 500 / 1,000 coins, snowflakes in chapter 3, new shop case, new star lines, replayed days with their own menu; new pictures and preview (r38), What's New in the owner's words. Live by itself once approved; from then on day numbers count 20 a chapter |
| 29 Dec, about 10 am | **2026.12.28 live** (`READY_FOR_DISTRIBUTION` read at 10:03 am; in review at 9:54; about 12 hours after the submission; Apple's public lookup still showed 2026.12.25 then). 29 December UTC is a mixed day |
| 29 Dec, 2:10 pm | **2026.12.29 (0)** submitted (22:10 UTC): nine bug fixes, the shop's star prices first; nothing in the balance, the ads or the store page changed but "Bug fixes." at the end of What's New. Live by itself once approved: numbers of 2026.12.28 and 2026.12.29 can be read together |
| 29 Dec, 10:27 pm | **2026.12.29 live** (30 December 06:27 UTC; about 8 hours after the submission). 2026.12.28 was live for 12.5 hours. Balance, ads and store page unchanged: read both versions together |
| 29 Dec night | **The App Store event "Winter Cabin Cafe Opens" is on the store** (`PUBLISHED`, first seen 30 December, 8:31 am; still waiting on 29 December, 8:03 pm), until 27 January 14:00 UTC. A new card on our page and maybe in search: look for its own source in Apple's numbers from 30 December UTC on |
| 30 Dec, 8:32 am | The icon-only test sent to Apple's review again (16:32 UTC). Every visitor sees A until it starts |
| 30 Dec, about 9:20 am | **The owner played six days on their own phone, on the TestFlight copy** (told in chat at 9:20 as the App Store version, corrected at 9:47: "nvm, i played the test flight version"). Their ids are left out of all player counts. TestFlight shows no ads between days (`testBuild`), so none was seen; right as built |
| 30 Dec, 9:22 pm | **2026.12.30 live** (31 December 05:22:42 UTC, Apple's lookup; 9.6 hours after the submission): shop prices about double, chapter 2 a little more patient, ten small fixes. **The store has two names from here on:** "Cozy Cooking: Food Truck Cafe" (US page; also shown in Germany and Japan) and "Food Truck Cafe Simulator" (the new English (UK) page: UK, Philippines, Vietnam, Indonesia, India, Malaysia, Thailand, Canada, Australia), each with its own line and hidden words. **31 December UTC is a mixed day**; 1 January UTC is the first full day of both names |

The rating question is asked once, in the first shop after day 3 (`RatingPrompt`).

## 3. Tables to keep up

### 3.1 The store funnel by period

Real numbers; in brackets per 1,000 who saw the game.

| Period | Saw the game | Opened the page | Downloaded | Finished day 1 | Finished day 2 |
| --- | ---: | ---: | ---: | ---: | ---: |
| 8-13 Nov: before the release run | 886 | 118 (133) | 13 (15) | 3 (3.4) | 2 (2.3) |
| 14-25 Nov: six releases in 12 days | 9,135 | 1,506 (165) | 104 (11) | 43 (4.7) | 22 (2.4) |
| 26 Nov-1 Dec: header on, old icon | 1,414 | 366 (259) | 33 (23) | 18 (13) | 10 (7.1) |
| 2-7 Dec: new icon + header | 1,597 | 342 (214) | 23 (14) | 12 (7.5) | 6 (3.8) |
| 4-10 Dec: seven days (2026.11.30, then 12.07, 12.09) | 2,109 | 399 (189) | 33 (16) | 22 (10) | 11 (5.2) |
| 6-12 Dec: seven days (2026.11.30, 12.07, 12.09) | 2,142 | 368 (172) | 32 (15) | 19 (8.9) | 8 (3.7) |
| 3-9 Dec: seven days (release day 8 Dec) | 1,954 | 406 (208) | 33 (17) | 21 (11) | 10 (5.1) |
| 10-16 Dec: seven days (2026.12.09 only) | 1,482 | 269 (182) | 22 (15) | 12 (8.1) | 8 (5.4) |
| 14-16 Dec: three days | 459 | 90 (196) | 8 (17) | 5 (11) | 3 (6.5) |
| 17-19 Dec: three days | 434 | 81 (187) | 9 (21) | 4 (9.2) | 2 (4.6) |
| 13-19 Dec: seven days (2026.12.09 only) | 1,064 | 216 (203) | 23 (22) | 13 (12) | 9 (8.5) |
| 17-20 Dec: four days | 578 | 104 (180) | 10 (17) | 4 (6.9) | 2 (3.5) |
| 14-20 Dec: seven days (2026.12.09 only) | 1,037 | 194 (187) | 18 (17) | 9 (8.7) | 5 (4.8) |
| 7-13 Dec: seven days (release day 8 Dec; read 21 Dec) | 2,115 | 361 (171) | 34 (16) | 20 (9.5) | 11 (5.2) |
| 21 Dec: release day of 2026.12.17 (live 11:31 UTC) | 567 | 19 (34) | 2 (3.5) | 1 (1.8) | 1 (1.8) |
| 15-21 Dec: seven days (release day 21 Dec) | 1,459 | 182 (125) | 16 (11) | 8 (5.5) | 6 (4.1) |
| 15-20 Dec: the same without the release day | 892 | 163 (183) | 14 (16) | 7 (7.8) | 5 (5.6) |
| 8-14 Dec: seven days (release day 8 Dec; read 22 Dec) | 2,075 | 340 (164) | 33 (16) | 20 (9.6) | 10 (4.8) |
| 16-21 Dec: six days (release day 21 Dec; 22 Dec not read, App Store Connect signed out) | 1,308 | 151 (115) | 14 (11) | 6 (4.6) | 4 (3.1) |
| 9-14 Dec: six days (no release day) | 1,459 | 269 (184) | 27 (19) | 15 (10) | 8 (5.5) |
| 22 Dec: one day (read 23 Dec 20:50 UTC) | 127 | 16 (126) | 3 (24) | 0 | 0 |
| 16-22 Dec: seven days (release day 21 Dec, counted at 568) | 1,436 | 167 (116) | 17 (12) | 6 (4.2) | 4 (2.8) |
| 16-20 and 22 Dec: the same without the release day (six days) | 868 | 148 (171) | 15 (17) | 5 (5.8) | 3 (3.5) |
| 9-15 Dec: seven days (no release day) | 1,610 | 300 (186) | 29 (18) | 17 (11) | 10 (6.2) |
| 24 Dec: release day of 2026.12.23 (live 14:45 UTC) | 481 | 35 (73) | 3 (6.2) | 5 (10) | 2 (4.2) |
| 18-24 Dec: seven days (release days 21 and 24 Dec) | 1,751 | 165 (94) | 16 (9.1) | 9 (5.1) | 4 (2.3) |
| 18-20, 22 and 23 Dec: the same without the release days (five days) | 702 | 111 (158) | 11 (16) | 3 (4.3) | 1 (1.4) |
| 11-17 Dec: seven days (no release day) | 1,266 | 248 (196) | 24 (19) | 13 (10) | 9 (7.1) |
| 26 Dec: release day of 2026.12.25 (live 21:46 UTC) | 392 | 21 (54) | 3 (7.7) | 3 (7.7) | 2 (5.1) |
| 20-26 Dec: seven days (release days 21, 24, 26 Dec; 2026.12.24 live 25 Dec) | 2,116 | 153 (72) | 15 (7.1) | 12 (5.7) | 7 (3.3) |
| 21-27 Dec: seven days (the same three release days) | 2,307 | 147 (64) | 14 (6.1) | 12 (5.2) | 7 (3.0) |
| 28 Dec: one day (read 29 Dec 22:03 UTC) | 103 | 14 (136) | 0 | 0 | 0 |
| 22-28 Dec: seven days (release days 24 and 26 Dec; 2026.12.24 live 25 Dec) | 1,842 | 142 (77) | 12 (6.5) | 11 (6.0) | 6 (3.3) |
| 29 Dec: release day of 2026.12.28 (live about 18:00 UTC; read 30 Dec 18:10 UTC) | 368 | 18 (49) | 3 (8.2) | 1 (2.7) | 1 (2.7) |
| 23-29 Dec: seven days (release days 24, 26, 29 Dec; 2026.12.24 live 25 Dec) | 2,084 | 144 (69) | 12 (5.8) | 12 (5.8) | 7 (3.4) |
| 24-30 Dec: seven days (release days 24, 26, 29, 30 Dec; 2026.12.24 live 25 Dec) | 2,959 | 147 (50) | 19 (6.4) | 14 (4.7) | 8 (2.7) |
| 31 Dec: release day of 2026.12.30 (live 05:22 UTC; read 1 Jan 22:05 UTC) | 912 | 25 (27) | 1 (1.1) | 0 | 0 |
| 25-31 Dec: seven days (release days 25, 26, 29, 30, 31 Dec) | 3,390 | 137 (40) | 17 (5.0) | 9 (2.7) | 6 (1.8) |
| 14-20 Dec: the seven days before, no release day | 1,037 | 194 (187) | 18 (17) | 9 (8.7) | 5 (4.8) |
| **8 Nov-7 Dec: 30 days** | 13,032 | 2,332 (179) | 173 (13) | 76 (5.8) | 40 (3.1) |

Further down the same 30 days, per 1,000: 11 open the game, 7.7 finish the tutorial, 1.6 finish day 3, 1.2 reach
day 6; ads about $0.20 (about $2.60 in all).

Against Apple's benchmarks (read 8 December): page-to-download 1.25 %, between the 25th (0.84 %) and the 50th
percentile (1.81 %); day-1 retention 10 % against 25.6 % at the 25th percentile.
Where page views come from (30 days to 7 December): Browse about 73 a day, Search about 5.

### 3.2 Day by day

| Day (UTC) | Saw | Page | Downloads | New players | Finished day 1 | Finished day 2 | Ads shown (Unity) | Income | Note |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | --- |
| 2 Dec | 550 | 66 | 5 | | | | | | 2026.11.30 release day |
| 3 Dec | 208 | 60 | 2 | 1 | 0 | 0 | | | |
| 4 Dec | 225 | 56 | 3 | 4 | 3 | 1 | 4 | $0.092 | |
| 5 Dec | 229 | 56 | 4 | 2 | 2 | 2 | 5 | $0.053 | US player closed four ads by quitting |
| 6 Dec | 200 | 52 | 4 | 6 | 4 | 2 | 6 | $0.007 | |
| 7 Dec | 185 | 52 | 5 | 7 | 1 | 0 | 3 | $0.046 | |
| 8 Dec | 614 | 71 | 6 | 8 | 5 | 2 | 3 | $0.039 | 2026.12.07 release day |
| 9 Dec | 293 | 59 | 9 | 8 | 6 | 3 | 3 | $0.030 | best day of the week |
| 10 Dec | 365 | 53 | 2 | 1 (2 by first launch) | 1 | 1 | 8 | $0.009 | 2026.12.09 live at 20:25 UTC. Apple showed 363 on 12 December, 365 on 13 December |
| 11 Dec | 301 | 45 | 4 | 4 | 1 | 0 | 1 | $0.002 | first full day of 2026.12.09 |
| 12 Dec | 184 | 36 | 2 | 2 | 1 | 0 | 0 | $0 | fewest who saw the game this month |
| 13 Dec | 171 | 45 | 6 | 6 | 4 | 4 | 14 | $0.079 | Apple's numbers read 17 December. One US player: 7 ads, $0.062 |
| 14 Dec | 145 | 31 | 4 | 4 | 2 | 0 | 2 | $0.003 | fewest who saw the game since November; Unity 2 ads (VN, ID), none logged |
| 15 Dec | 151 | 31 | 2 | 2 | 2 | 2 | 22 | $0.081 | US 3ee971: days 1-7, 19 day starts, 17 between-days ads (F23); Philippines 66e0d1 played offline |
| 16 Dec | 163 | 28 | 2 | 1 | 1 | 1 | 2 | $0.005 | Vietnam b4dec5 reached day 4 on its first day |
| 17 Dec | 149 | 32 | 4 | 2 | 2 | 2 | 3 | $0.022 | Apple read 18 Dec. Malaysia 8f458a: tutorial and days 1-4 in 26 minutes. Apple reviewer aec58c (2026.12.16) left out |
| 18 Dec | 150 | 29 | 3 | 2 | 1 | 0 | 0 | $0 | Vietnam c17af1 left at tutorial step 14; Spain f31ef4 finished day 1 and left. Apple reviewer 1ba4a8 (2026.12.17) left out |
| 19 Dec | 135 | 20 | 2 | 2 | 1 | 0 | 1 | $0.003 | fewest who saw the game and opened the page in this table; Unity 1 ad (Malaysia), none logged (F21); Japan fa5177 played with no `adsStarted` (F25) |
| 20 Dec | 144 | 23 | 1 | 0 | 0 | 0 | 0 | $0 | **nobody played** (F26): no event from any device, no ad request at Unity Ads; the first such day in this table. 2026.12.17 went live the next morning (21 Dec, 11:31 UTC) |
| 21 Dec | 567 | 19 | 2 | 5 | 1 | 1 | 2 | $0.016 | **2026.12.17 release day.** Search showed the game 531 times (93 a day before) but only 6 opened the page from it; 34 per 1,000 opened the page, the fewest in this table (F27). New players include Ireland 22aefd (likely Apple's reviewer) and US c70766 (26.10.26); UK 2bc9bd (tutorial, day 1) sent no `newPlayer`. Unity's 2 ads (France, Malaysia) are 2026.12.09 players with no ad event (F21). 1 redownload, crashes 0 |
| 22 Dec | 127 | 16 | 3 | 2 | 0 | 0 | 5 | $0.038 | **Fewest who saw the game and opened the page in this table** (Apple read 23 December 20:50 UTC; it was not read in the morning, signed out). Search 88 saw, Browse 47; page views Browse 14, Search 2; downloads Browse 1, Search 1, Unavailable 1; crashes 0. The release-day Search spike is gone (F27). 3 players, all on 2026.12.17: France e98f7c (back, days 2-5, 4 ads logged, Unity 5), Ukraine 768c1e (opened, under a second), Vietnam 2a8855 (left at tutorial step 5). All 5 day ends three stars |
| 23 Dec | 146 | 23 | 2 | 1 | 1 | 1 | 11 | **$0.42** | **Highest ad income of any day since at least 27 November** (F30); final, read 24 December. Search 97 saw, Browse 55; page views Browse 22, Search 1; both downloads from Search; crashes 0. One player, Indonesia 3222db (new, 2026.12.17, 15:01-15:52 UTC): days 1-6, 6 between-days ads and 2 coin videos logged, Unity 11 ads |
| 24 Dec | 481 | 35 | 3 | 5 | 5 | 2 | 8 | $0.05 | **2026.12.23 live at 14:45 UTC (release day).** Search 430 saw, Browse 56; page views Browse 26, Search 9; downloads Browse 2, Search 1 (Vietnam, Saudi Arabia, Georgia); 3 redownloads, all US; 26 updates; crashes 0. New: US d3b223 (days 1-37, F31), US 3ccc94 (days 1-3), Vietnam eac379, Saudi Arabia 394876 and Philippines 978ff5 (2026.12.17) day 1. All 43 days ended with three stars |
| 25 Dec | 257 | 16 | 1 | 2 | 2 | 1 | 5 | $0.08 | **2026.12.24 live at 20:16 UTC.** Apple read 26 December 20:33 UTC: Search 232 saw, Browse 32; page views Browse 12, Search 4; the download US, Search, iOS 27.2 (US 516e10); 0 redownloads, 26 updates, crashes 0; saw by country US 108, Indonesia 23, Malaysia 17, Philippines 15, Vietnam 11. Game and Unity Ads final: 4 players, 7 day ends. France e98f7c, the first save moved from 2026.12.17 to 2026.12.23: day 6. US 3ccc94 back: day 4, left on the Restart ad (F32). Taiwan c64086, new, on 2026.12.09: day 1. US 516e10, new, the first player of 2026.12.24 (21:50 UTC): days 1-5, two stars on each (F35) |
| 26 Dec | 392 | 21 | 3 | 3 | 3 | 2 | 17 | $0.27 | **2026.12.25 live at 21:46 UTC.** Game and Unity Ads final (read 27 December 18:52-19:02 UTC). Apple read 27 December about 22:00 UTC: Search 367 saw, Browse 29; page views Browse 13, Search 9; downloads US 2, Vietnam 1 (Search 2, Browse 1), 1 redownload (US), 38 updates, crashes 0; saw by country US 162, Philippines 43, Vietnam 32, Indonesia 25, Malaysia 16. New: Georgia 89e5b1 (2026.12.23, all 12 days of chapter 1 in 37 minutes), Vietnam 694588 (2026.12.24, day 1), US c174aa (2026.12.24, days 1-9 in the morning, back at 21:54 UTC for days 10-14, 9 ads). Back: US 516e10 (days 6-11), Malaysia 32078a (2026.12.23, days 3-4). 43 day starts, 43 day ends. Stars on 2026.12.24: F35; chapter 2's door: F36 |
| 27 Dec | 336 | 17 | **0** | 0 | 0 | 0 | 7 | $0.13 | **No download, the first such day in this table.** Final, read 28 December 20:40-20:55 UTC: Search 306 saw, Browse 31, App Referrer 1; page views Browse 12, Search 5; saw by country US 135, Philippines 33, Vietnam 32, Indonesia 28; 37 updates, 0 redownloads, crashes 0. 40 ad requests. 2 players, 20 day ends: US 516e10 (2026.12.24) chapter 1 day 12, all of chapter 2 and chapter 3 days 1-4 (F38); Saudi Arabia 969729 (first played 3 November on 26.10.26, now 2026.12.23) day 1. Nobody on 2026.12.25 |
| 28 Dec | 103 | 14 | **0** | 0 | 0 | 0 | 0 | $0 | **Fewest who saw the game in this table, and the second day in a row without a download.** Game and Unity Ads final (read 29 December 18:05-18:15 UTC); Apple read 29 December 22:03 UTC, after the owner had signed in: Search 71 saw (306 the day before: the Search spike of the release of 26 December is over, F39), Browse 35, App Referrer 1; page views Browse 10, Search 3; saw by country Philippines 27, US 24, Japan 8, UK 8; 13 updates, 0 redownloads, crashes 0. 4 ad requests. 2 players: Saudi Arabia 394876 (iPad, 2026.12.25) 10:12 UTC, day 2 started, nothing after; Malaysia 22087f 20:25-20:27, 2026.12.09, 14 s later 2026.12.25, day 3 with tips $20, no star |
| 29 Dec | 369 | 18 | 3 | 3 | 1 | 1 | 14 | **$0.46** | **2026.12.28 live about 18:00 UTC. Downloads again after two empty days, and the best income since 27 November.** Final, read 30 December 18:05-18:20 UTC (Unity Ads updated to 13:00 UTC). Search 327 saw, Browse 43; page views Browse 13, Search 5; downloads Browse 2, Search 1 (Australia, Hong Kong, Philippines), 1 redownload (US, nobody in our data fits it), 13 updates, crashes 0; saw by country US 120, India 39, Philippines 36, Indonesia 32, Vietnam 24. 150 ad requests. 5 players: US c174aa finished chapters 2 and 3 on 2026.12.25 (31 starts, 13 of the 14 ads); new Australia 25c81d and Philippines 039af8 (tutorial step 4), China f13eac (days 1-4, 4 buys); Vietnam 83dcf0 on 26.11.22. US 992c11 (2026.12.29, 22:14 UTC, four minutes after the submission, no tutorial step) is Apple's check |
| 30 Dec | 1,021 | 26 | 9 | 5 | 3 | 2 | 7 | $0.00 | **2026.12.29 live at 06:27 UTC.** Five new players, as many as on 24 December. Game and Unity Ads final, read 31 December 18:02-18:12 UTC (Unity Ads updated to 23:00 UTC); **Apple read about 11:40 am Pacific (signed out until then): the most people in a day of December and, with 9 December, the most downloads;** Search 991 (71 to 102 a day without an update; updates of 21, 24, 26, 29 December: 532, 430, 367, 328), Browse 36, web 1; downloads Search 7, Browse 2; US 4, Hong Kong, India, Malaysia, New Zealand, Vietnam 1 each; iPhone 6, iPad 3; 1 redownload, 42 updates, 0 crashes. 29 ad requests, 7 ads, $0.0035 ($0.50 a thousand; 29 December, a US player: $33). 7 players: new on 2026.12.29 Nepal 7efe34 (iPad, days 1-4, stars 3, 2, 2, none), Iraq ca851d (iPad, days 1-5, stars 2, 2, 3, 3, 1, 7 buys), India 990527 (day 1, two stars), China 1cce88 (day 1 begun, not finished), Malaysia b41e0b (left at tutorial step 14); opened only, on 2026.12.25: Philippines 039af8, Germany 05bfca (last here on 1 December, day 9). US 3f7b38 (2026.12.30, 19:59 UTC, 11 minutes after the submission) is Apple's check |
| 31 Dec | 912 | 25 | 1 | 1 | 0 | 0 | 0 | $0.00 | **2026.12.30 live at 05:22 UTC, with the two new names.** Game and Unity Ads read 1 January 18:01-18:10 UTC; Apple read 22:05 UTC, once the owner had signed in: Search 888 saw, Browse 26 (**the fewest from Browse in December**); page views Search 16 (the most from Search in December), Browse 9; the download UK, Search, iPhone (30da7e); 0 redownloads, 32 updates, crashes 0; saw by country India 174, US 157, Indonesia 107, Vietnam 86, Philippines 75, Malaysia 69, Singapore 35, Thailand 32. Apple now gives 1,024 for 30 December (the row keeps 1,021), still 9 downloads. UK 30da7e left in the tutorial; Iraq ca851d day 13 |

Read 14 December 2026 (17:00 UTC); 13-16 December read 17 December (17:30 UTC); 17-19 December read 20 December (17:30 UTC; Apple now gives 303 for 11 December, the row keeps the 301 read then). Cohort columns for the last three days can still grow.
20 December read 21 December (17:06-17:12 UTC); 7-19 December read again then: Apple, the game and Unity Ads give the same numbers as in the rows above.
21 December read 22 December (Apple 18:10 UTC, Unity Analytics 18:15-18:28, Unity Ads data to 15:00 UTC); 8-20 December read again then: Apple's numbers equal the rows above.
22 December read 23 December (Unity Analytics 16:20-16:45 UTC, Unity Ads data to 16:00 UTC). App Store Connect was signed out: Apple's row stays empty until the owner logs in; 15-21 December not read again at Apple. Unity Ads' 16-21 December equal the rows above.
23 December (partial) read 23 December (Unity Ads 17:10-17:30 UTC, data to 16:00 UTC; Unity Analytics 17:35-17:45 UTC). Unity Ads' 9-22 December read again then (Monetization, 9-23 Dec, Daily): the same as the rows above (9 Dec 3 ads $0.03 ... 22 Dec 5 ads $0.04, at the dashboard's cent rounding). Apple not read (signed out).
22 December's Apple numbers read 23 December 20:50 UTC (timeseries API, by the main session; 14-22 December). 14-20 December equal the rows above; **21 December now reads 568 saw the game** (the row keeps the 567 read on 22 December; the sums of 16-22 December use 568). 23 December read again 20:45-20:53 UTC (Unity Analytics P1, P5, the day ends, the checks; Unity Ads Last 7 days Daily and Today Hourly by Country and Placement, still "last updated today at 16:00 UTC"; Event Manager): nothing new.
23 December (complete) and 24 December (partial) read 24 December, 20:38-20:45 UTC: Apple 9-23 December (timeseries API; 9-22 December as in the rows above, 21 December 568), Unity Analytics, Unity Ads (Last 7 days, Daily; Today, Hourly, Country). From this read on Ireland 22aefd (21 December) and US fe6f72 (24 December) are left out as Apple's reviewers: 21 December then has 4 new players, not 5 (the row keeps 5).
24 December (complete) and 25 December (partial) read 25 December, 18:13-18:21 UTC: Apple 10-24 December (timeseries API; 10-23 December as in the rows above, 11 December 303), Unity Analytics, Unity Ads (18-24 December Daily; 24-25 December Hourly by Country), Event Manager. From this read on US e8ab9e (2026.12.24, 24 December 22:53 UTC, 5 minutes after the submission, 20 seconds, no tutorial step) is left out as Apple's reviewer.
A usual day (18-24 December, with the release days of 21 and 24 December): 250 saw the game, 24 opened the page, 2.3 downloaded, 2.3 new players, 1.3 finished day 1; 3.9 ads and $0.08.
A usual day (17-23 December, with the release day of 21 December): 203 saw the game, 23 opened the page, 2.4 downloaded, 1.9 new players, 0.9 finished day 1; 3.1 ads and $0.07 (without 23 December's $0.42: $0.013).
A usual day (16-22 December, with the release day): 205 saw the game, 24 opened the page, 2.4 downloaded, 2 new players, 0.9 finished day 1; 1.9 ads and $0.012. Without 21 December: 145 saw the game, 25 opened the page (171 per 1,000), 2.5 downloaded (17).
A usual day (16-22 December, game and Unity Ads only): 2 new players, 0.9 finished day 1, 1.9 ads, $0.012.
A usual day (15-21 December, with the release day): 208 saw the game, 26 opened the page, 2.3 downloaded, 1.1 finished day 1; 4.3 ads and $0.018.
A usual day (14-20 December): 148 saw the game, 28 opened the page, 2.6 downloaded, 1.3 finished day 1; 4 ads and $0.016.
A usual day (13-19 December): 152 saw the game, 31 opened the page, 3.3 downloaded, 1.9 finished day 1; 6 ads and $0.027.
A usual day (10-16 December): 212 saw the game, 38 opened the page, 3.1 downloaded, 1.7 finished day 1; 7 ads and $0.026.
A usual day (4-10 December): 301 saw the game, 57 opened the page, 4.7 downloaded, 3.1 finished day 1, 1.6
finished day 2; about 5 ads and $0.04.
A usual day (6-12 December): 306 saw the game, 53 opened the page, 4.6 downloaded, 2.7 finished day 1, 1.1
finished day 2; about 3 ads and $0.02.

By period, players and ads (query P2 and Unity Ads; read 14 December). The store side is in 3.1.

| Period | New players | Finished day 1 | Finished day 2 | Finished day 3 | Reached day 4 | Came back the next day | Ads shown (Unity) | Income |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 30 Nov-6 Dec: seven days | 27 | 15 (56 %) | 7 | 3 | 3 | 4 | 50 | $0.31 |
| 7-13 Dec: seven days | 36 | 19 (53 %) | 10 | 5 | 1 | 4 | 32 | $0.20 |
| 7-9 Dec: three days (release day 8 Dec) | 23 | 12 | 5 | 3 | 1 | 2 | 9 | $0.12 |
| 10-13 Dec: four days | 13 | 7 | 5 | 2 | 0 | 2 | 23 | $0.09 |
| 3-9 Dec: seven days | 36 | 21 (58 %) | 10 | 5 | 3 | 5 | 28 | $0.35 |
| 10-16 Dec: seven days | 20 | 12 (60 %) | 8 | 5 | 3 | 3 | 49 | $0.18 |
| 14-16 Dec: three days | 7 | 5 | 3 | 3 | 3 | 1 | 26 | $0.09 |
| 17-19 Dec: three days | 6 | 4 | 2 | 1 | 1 | 0 | 4 | $0.026 |
| 6-12 Dec: seven days | 36 | 19 (53 %) | 8 | 3 | 1 | 4 | 24 | $0.13 |
| 13-19 Dec: seven days | 19 | 13 (68 %) | 9 | 6 | 4 | 3 | 44 | $0.19 |
| 17-20 Dec: four days | 6 | 4 | 2 | 1 | 1 | 0 | 4 | $0.026 |
| 14-20 Dec: seven days | 13 | 9 (69 %) | 5 | 4 | 4 | 1 | 30 | $0.11 |
| 21 Dec: one day (release day) | 5 | 1 | 1 | 1 | 1 | 1 | 2 | $0.016 |
| 15-21 Dec: seven days | 14 | 8 (57 %) | 6 | 5 | 5 | 2 | 30 | $0.13 |
| 8-14 Dec: seven days | 33 | 20 (61 %) | 10 | 5 | 1 | 4 | 31 | $0.16 |
| 22 Dec: one day | 2 | 0 | 0 | 0 | 0 | 0 | 5 | $0.038 |
| 16-22 Dec: seven days | 14 | 6 (43 %) | 4 | 3 | 3 | 1 | 13 | $0.084 |
| 9-15 Dec: seven days | 27 | 17 (63 %) | 10 | 6 | 2 | 5 | 50 | $0.20 |
| 24 Dec: one day (release day; 2 of the 5 had the game before) | 5 | 5 (100 %) | 2 | 2 | 2 | 1 | 8 | $0.05 |
| 18-24 Dec: seven days (2 of the 16 had the game before; without them 14, 7, 2) | 16 | 9 (56 %) | 4 | 4 | 4 | 3 | 27 | $0.53 |
| 11-17 Dec: seven days | 21 | 13 (62 %) | 9 | 6 | 4 | 3 | 44 | $0.19 |
| 20-26 Dec: seven days (2 of the 17 had the game before) | 17 | 12 (71 %) | 7 | 7 | 7 | 4 | 48 | $0.88 |
| 22-28 Dec: seven days (2 of the 13 had the game before) | 13 | 11 (85 %) | 6 | 6 | 6 | 3 | 53 | $0.99 |
| 29 Dec: one day (release day) | 3 | 1 | 1 | 1 | 1 | 1 | 14 | $0.46 |
| 23-29 Dec: seven days (2 of the 14 had the game before) | 14 | 12 (86 %) | 7 | 7 | 7 | 4 | 62 | $1.42 |
| 30 Dec: one day (release day) | 5 | 3 | 2 | 2 | 2 | 0 | 7 | $0.00 |
| 24-30 Dec: seven days (2 of the 18 had the game before) | 18 | 14 (78 %) | 8 | 8 | 8 | 3 | 58 | $1.00 |
| 17-23 Dec: seven days (without Apple's 22aefd) | 13 | 6 (46 %) | 4 | 3 | 3 | 2 | 22 | $0.50 |
| 31 Dec: one day | 1 | 0 | 0 | 0 | 0 | 0 | 0 | $0.00 |
| 25-31 Dec: seven days | 14 | 9 (64 %) | 6 | 6 | 6 | 3 | 50 | $0.95 |

7-13 Dec read again on 21 December: 20 finished day 1 (56 %) and 11 day 2; the row keeps the 19 and 10 read on 14
December. The one more is Malaysia b18720: new on 7 December (2026.11.30), gone during day 1, back on 21 December
on 2026.12.09, finished days 1 and 2.

21 December's day 1 to day 4 are one player, France e98f7c (day 1 on 2026.12.09 on 21 December, back on 22 December
on 2026.12.17, days 2 to 5). The rows of 21 December and of 15-21 December were read 22 December, 18:20 UTC.

### 3.3 Week by week, how new players do

Read 5 December (from the baseline saved 7 December); the last week has 5 days.

| Week | New players | Finished tutorial | Finished day 1 | Reached day 3 | Ad income |
| --- | ---: | ---: | ---: | ---: | ---: |
| 9-15 Nov | 29 | ? | ? | ? | $0.18 |
| 16-22 Nov | 46 | 63 % | 48 % | 9 % | $0.57 |
| 23-29 Nov | 43 | 74 % | 63 % | 26 % | $0.57 |
| 30 Nov-4 Dec | 18 | 78 % | 44 % | 11 % | $0.28 |
| 30 Nov-6 Dec | 27 | 78 % (21) | 56 % (15) | 15 % (4) | $0.31 |
| 7-13 Dec | 36 | 61 % (22) | 56 % (20) | 17 % (6) | $0.20 |
| 14-20 Dec | 13 | 77 % (10) | 69 % (9) | 31 % (4) | $0.11 |
| 21-27 Dec (read 28 December) | 17 | ? | 71 % (12) | ? (7 started day 4) | $1.01 |

The last three rows were read 21 December, by the week of the first day: finished tutorial = sent
`tutorialFinished`; reached day 3 = started day 3 or later (the same query gives 43 new players, 74 % and 63 % for
23-29 Nov, and 13 of 43 on day 3 by now). The newest week can still grow.

### 3.4 Where new players stop, by version

New players since 27 November, read 14 December (query P3 of `period.sql`). A player counts once, at the furthest
point reached. "Reached day 4" = started day 4 or later.

| Version | New players | Opened only | Left in the tutorial | Tutorial done, no day | Day 1 started, not finished | Finished day 1 | Finished day 2 | Finished day 3 | Reached day 4 | Came back on another day |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 2026.11.24 | 24 | 1 | 4 | 1 | 2 | 16 (67 %) | 7 | 4 | 4 | 5 |
| 2026.11.30 | 25 | 1 | 4 | 2 | 1 | 17 (68 %) | 9 | 5 | 4 | 6 |
| 2026.12.07 | 14 | 1 | 5 | 1 | 0 | 7 (50 %) | 4 | 1 | 0 | 3 |
| 2026.12.09 (to 23 Dec 16:45 UTC) | 26 | 2 | 6 | 1 | 1 | 16 (62 %) | 10 | 7 | 5 | 5 |
| 2026.12.17 (live 21 Dec 11:31 UTC; to 24 Dec 20:45 UTC) | 5 | 1 | 2 | 0 | 0 | 2 (40 %) | 1 | 1 | 1 | 1 |
| 2026.12.23 (live 24 Dec 14:45 UTC; to 26 Dec 20:10 UTC) | 5 | 0 | 0 | 0 | 0 | 5 (100 %) | 3 | 3 | 3 | 1 |
| 2026.12.24 (live 25 Dec 20:16 to 26 Dec 21:46 UTC; read 27 Dec 19:00 UTC) | 3 | 0 | 0 | 0 | 0 | 3 (100 %) | 2 | 2 | 2 | 1 |
| 2026.12.25 (live 26 Dec 21:46 to 29 Dec about 18:00 UTC; read 30 Dec 18:10 UTC) | 3 | 0 | 2 | 0 | 0 | 1 (33 %) | 1 | 1 | 1 | 1 |

Read 28 December: all rows unchanged but one: 2026.12.23 has 2 back on another day (Saudi Arabia 394876, on 28 December, now on 2026.12.25).

Read 27 December: all other rows unchanged. Saudi Arabia 969729 is not in the table: first launch 3 November on 26.10.26.

Read 26 December: 2026.12.23 has one more, Georgia 89e5b1 (the download of 24 December, opened 26 December 00:21 UTC: all 12 days of chapter 1). 2026.12.24: US 516e10, Vietnam 694588, US c174aa. 2026.12.09 unchanged (27 new, 17 finished day 1). Without US 2d36a3 (2026.12.25, 26 December 02:02 UTC, five minutes after the submission, an iPhone SE, no tutorial step: Apple's check of the release).

Read 25 December: 2026.12.17 unchanged (5 new). 2026.12.09 has one more, Taiwan c64086 (25 December 16:15 UTC, day 1), so 27 new, 17 finished
day 1; its row above is the read of 23 December. 2026.12.23: US d3b223 and 3ccc94, Vietnam eac379, Saudi Arabia 394876. Apple counts no first-time
US download on 23 or 24 December but 3 US redownloads on 24 December: both US players had had the game before.

Read 24 December: 2026.12.17 without Ireland 22aefd (Apple's reviewer), with Philippines 978ff5 (24 December, day 1);
Indonesia 3222db opened the game again the next day. 2026.12.23 without US fe6f72 (Apple's reviewer, 07:53 UTC, before
the version was live).

Read 23 December noon (20:45 UTC): no event of any player since 15:52 UTC, so both rows stand as read at 16:45 UTC
(P3 not run again).

Read 23 December: the 2026.12.09 row is unchanged. 2026.12.17 has one more, Indonesia 3222db (23 December 15:01 UTC):
tutorial and days 1 to 6 in 50 minutes, the first new player of this version to finish day 1. Vietnam 2a8855 stayed
at tutorial step 5 (22 December 14:49 UTC). UK 2bc9bd is still not counted (no `newPlayer`).

Read 22 December. The 2026.12.09 row was 9 day 2, 6 day 3, 4 reached day 4, 4 back (read 21 December): the one more is
France e98f7c, new on 2026.12.09 on 21 December, who updated and played days 2 to 5 on 22 December (counted at the
version of the first launch). 2026.12.17: Ireland 22aefd and Ukraine 768c1e (22 December, open about a second) opened
only; India a8e51e (tutorial step 16, no `tutorialFinished`) and Vietnam 2a8855 (22 December, step 5 at the read) in
the tutorial. UK 2bc9bd (tutorial and day 1) is still not counted: no `newPlayer`. The two first launches of 22
December both sent `newPlayer`.

Notes of the read of 21 December: the 2026.11.30 row was 2 "day 1 started, not finished", 16 finished day 1 (64 %), 8 day 2, 5 back
until then: Malaysia b18720 (new 7 December) came back on 21 December and finished days 1 and 2. The 2026.12.09 row
stood at 24 new, 1 opened only, 15 finished day 1 (63 %) to the end of 20 December (as read 20 December); the two
more are 21 December's (Singapore 3cb965, opened only; France e98f7c, finished day 1). The 2026.12.17 row is its
first five and a half hours: Ireland 22aefd (opened only; likely Apple's reviewer, section 5) and India a8e51e (at
tutorial step 16 at the read); UK 2bc9bd finished the tutorial and day 1 but sent no `newPlayer`, so the query
does not count it. The query also finds first launches on versions older than 27 November, not in the table:
26.10.26 (US c70766, 21 December, left at tutorial step 3), 26.11.13 (US 9cb49f, 12 December, the same step), 26.11.22.

History of the 2026.12.09 row: 20 new, 13 finished day 1 (65 %), 9 day 2, 6 day 3, 4 reached day 4, 3 back (read 17 December). 13 new, 7 finished day 1, none day 4 (read 14 December). 5 new, 2 finished day 1 (read 12 December); 9 new, 5 finished day 1, 2 day 2, 1 day
3, none back (read 13 December). 2026.11.30 "reached day 4" was 3 by the query of 13 December (not kept); the saved
query P3 gives 4, and the cohorts by day (P2) add up to the same 8 for the two versions.

Came back the day after the first day (UTC days), by when they started: 27 Nov-1 Dec 3 of 23; 2-7 Dec 4 of 24;
8-12 Dec 2 of 23; 7-13 Dec 4 of 36 (30 Nov-6 Dec: 4 of 27); 13-19 Dec 3 of 19 (6-12 Dec: 4 of 36); 14-20 Dec 1 of
13 (7-13 Dec: 4 of 36); 15-21 Dec 2 of 14 (8-14 Dec: 4 of 33); 16-22 Dec 1 of 14 (9-15 Dec: 5 of 27).

The tutorial has 16 steps and takes about one minute; day 1 takes about one minute.

### 3.5 Ads

Between-days ad chances against ads shown, 27 November to 11 December:

| Version | Players | Day starts | Ad chances | Of these offline | Shown | Coin and treat ads |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 2026.11.24 | 22 | 122 | 84 | 38 | 40 | 0 |
| 2026.11.30 | 22 | 86 | 32 | 0 | 24 | 5 |
| 2026.12.07 | 8 | 13 | 1 | 0 | 1 | 7 |
| 2026.12.09 | 1 | 1 | 0 | 0 | 0 | 0 |

Unity Ads' own numbers, 27 November to 11 December (with the owner's store-build tests, 5 ads):

| Country | Ad requests | Ads shown | Logged in the game | Income | Per 1,000 ads |
| --- | ---: | ---: | ---: | ---: | ---: |
| United States | 234 | 25 | 19 | $0.25 | $9.84 |
| Vietnam | 209 | 49 | 44 | $0.04 | $0.78 |
| Philippines | 62 | 10 | 7 | $0.04 | $4.40 |
| Malaysia | 53 | 14 | 10 | $0.16 | $11.50 |
| Other countries | 70 | 11 | 3 | $0.08 | $6.91 |
| **All** | 628 | 109 | 83 | $0.57 | $5.18 |

Players on day 4 or later (the only ones a between-days ad can reach since 2026.12.07), per UTC day, with the ads
the game logged to the end. Read 13 December.

| Day | Players | On day 4 or later | Days they started | Their countries | Between-days ads | Chosen ads (coin, treat) | Income (Unity) |
| --- | ---: | ---: | ---: | --- | ---: | ---: | ---: |
| 27 Nov | 4 | 3 | 20 | MY, PH, VN | 22 | 0 | $0.026 |
| 28 Nov | 6 | 0 | 0 | | 1 | 0 | $0.016 |
| 29 Nov | 6 | 2 | 7 | VN | 9 | 0 | $0.087 |
| 30 Nov | 7 | 2 | 16 | DE, VN | 8 | 0 | $0.049 |
| 1 Dec | 7 | 0 | 0 | | 0 | 0 | $0 |
| 2 Dec | 5 | 2 | 28 | US, VN | 18 | 1 | $0.025 |
| 3 Dec | 3 | 1 | 1 | US | 1 | 0 | $0.085 |
| 4 Dec | 6 | 2 | 3 | MY, VN | 1 | 2 | $0.092 |
| 5 Dec | 3 | 1 | 1 | US | 0 | 0 | $0.053 |
| 6 Dec | 7 | 1 | 5 | MY | 2 | 2 | $0.007 |
| 7 Dec | 9 | 0 | 0 | | 0 | 0 | $0.046 |
| 8 Dec | 10 | 1 | 5 | PH | 2 | 0 | $0.039 |
| 9 Dec | 9 | 1 | 10 | DE | 0 | 2 | $0.030 |
| 10 Dec | 6 | 2 | 22 | CN, DE | 1 | 6 | $0.009 |
| 11 Dec | 5 | 0 | 0 | | 0 | 0 | $0.002 |
| 12 Dec | 3 | 0 | 0 | | 0 | 0 | $0 |
| 13 Dec | 7 | 0 | 0 | | 5 | 5 | $0.079 |
| 14 Dec | 6 | 0 | 0 | | 0 | 0 | $0.003 |
| 15 Dec | 3 | 1 | 8 | US | 17 | 2 | $0.081 |
| 16 Dec | 2 | 2 | 2 | PH, VN | 0 | 2 | $0.005 |
| 17 Dec | 3 | 1 | 1 | MY | 1 | 1 | $0.022 |
| 18 Dec | 2 | 0 | 0 | | 0 | 0 | $0 |
| 19 Dec | 4 | 0 | 0 | | 0 | 0 | $0.003 |
| 20 Dec | 0 | 0 | 0 | | 0 | 0 | $0 |
| 21 Dec | 7 | 0 | 0 | | 0 | 0 | $0.016 |
| 22 Dec | 3 | 1 | 3 | FR | 3 | 1 | $0.038 |
| 23 Dec | 1 | 1 | 5 | ID | 6 | 2 | $0.42 |
| 24 Dec | 6 | 1 | 52 | US | 0 | 1 | $0.05 |
| 25 Dec | 4 | 3 | 5 | FR, US | 2 | 1 | $0.08 |
| 26 Dec | 5 | 4 | 35 | GE, MY, US | 11 | 2 | $0.27 |
| 27 Dec (partial, to 19:00 UTC) | 2 | 1 | 1 | US | 0 | 1 | $0.06 |
| 29 Dec | 5 | 2 | 34 | CN, US | 12 | 1 | $0.46 |

13 December: the 5 between-days ads went to one player on days 2 and 3 (US 444ae2): a day started again brings the
ad, whatever the day (F20).

By week: 29 Nov-5 Dec 37 between-days ads and 3 chosen, $0.39; 6-12 Dec 5 and 10, $0.13; 13-19 Dec 23 and 10, $0.19
(Unity: 183 requests, 44 ads, against 133 and 24). By Monday-to-Sunday week: 7-13 Dec 8 between-days ads and 13
chosen, $0.20; 14-20 Dec 18 and 5, $0.11 (Unity: 145 requests, 30 ads, $3.81 per 1,000 ads, against 149, 32 and $6.40).
Unity Ads, 20 December: no request, no ad (nobody played). 17-19 December read again 21 December: the same day
totals (16 requests and 3 ads; 4 and 0; 3 and 1); the countries below were not read again.
Unity Ads by day and country, 17-19 December: 17 Dec Malaysia 13 requests, 3 ads, $0.022, Vietnam 2 requests, US 1
(Apple's reviewer); 18 Dec Spain 2, Vietnam 1, US 1 (reviewer), no ad; 19 Dec Malaysia 3 requests, 1 ad, $0.003.
Unity Ads by day, 13 December: US 20 requests, 7 ads, $0.062; UK 3, 1, $0.012; Indonesia 15, 6, $0.005.
What one ad pays at Unity, 13 November to 13 December: US 1.3 cents (65 ads), Malaysia 0.8 (30), Philippines 0.45
(55), Indonesia 0.23 (24), Thailand 0.19 (13), Saudi Arabia 0.15 (1), Vietnam 0.08 (51), Japan 0.05 (26).

Unity Ads, 21 December (Monetization, Country ticked for the read and unticked again): France 6 requests, 1 ad,
$0.013; Malaysia 4, 1, $0.003; UK, Ireland, India, Singapore 1 request each and the US 2, no ad. Day: 16 requests, 2
ads, $0.016. The game logged no ad that day: both are 2026.12.09 players (France e98f7c, Malaysia b18720), whose
build logs an ad only at its end (F21). 15-21 December: 150 requests, 30 ads, $0.13, $4.25 per 1,000 ads (8-14
December 135, 31, $0.16, $5.2). 22 December is not in Unity's report yet (it shows full days); the game logged 4 ads
by 18:20 UTC, all France e98f7c, each with its start (`adSlot` shown) and its end (`adWatched`).

Unity Ads, 22 December (Country ticked for the read and unticked again): France 18 requests, 5 ads, $0.038 ($7.57 per
1,000 ads); Ukraine 1 request and Vietnam 1, no ad. The game logged 4 (France). 16-22 December: 69 requests, 13 ads,
$0.084, $6.49 per 1,000 ads; 9-15 December about 216 requests, 50 ads, $0.20. On 2026.12.17 every `adSlot` shown
carries the same second as its `adWatched` (12 of 12 ads, 22-23 December): the start is logged when the ad ends (F29).

Unity Ads, 23 December, partial (data to 16:00 UTC; Today, Hourly, Placement and Country ticked for the read; the
saved view was not changed): 40 requests, 11 ads, **$0.42, $38.08 per 1,000 ads**, all Indonesia, all in the hour
15:00-16:00 UTC. Between-days ad (Interstitial_iOS) 9 ads, $0.36, $40.51 per 1,000; coin video (Rewarded_iOS) 2 ads,
$0.05, $27.15 per 1,000. The game logged 6 between-days ads and 2 coin videos (both `shop`; no daily treat video),
all Indonesia 3222db. By placement and country, for comparison (no time grouping):

| Period | Between-days ads | Per 1,000 | Coin and treat videos | Per 1,000 | By country (ads, per 1,000) |
| --- | ---: | ---: | ---: | ---: | --- |
| 9-15 Dec | 29, $0.14 | $4.70 | 21, $0.07 | $3.22 | between-days: US 24 $5.45, ID 3 $0.81, PH 1, VN 1; videos: US 5 $7.61, UK 1 $12.20, VN 8 $1.32, ID 5 $0.78, SA 1, TH 1 |
| 16-22 Dec | 6, $0.04 | $6.14 | 7, $0.05 | $6.79 | between-days: MY 3 $6.67, FR 3 $5.62; videos: FR 3 $11.46, MY 2 $4.11, PH 1 $3.48, VN 1 $1.48 |
| 23 Dec | 9, $0.36 | $40.51 | 2, $0.05 | $27.15 | all Indonesia |

At Indonesia's price of 9-15 December (about $0.80 per 1,000) the same 11 ads would have paid about $0.01: almost all
of the day's $0.42 is the price per ad, not the number of ads (F30).

Unity Ads, 23 December, second read (20:48-20:52 UTC; Today, Hourly, Country and Placement ticked for the read,
then unticked; range, Daily and the line chart put back): **unchanged.** 40 requests, 11 ads, $0.42, $38.08 per
1,000, one hour (15:00-16:00 UTC), all Indonesia; Interstitial_iOS 9 ads $0.36, Rewarded_iOS 2 ads $0.05. The page
still says "Data was last updated today at 16:00 UTC"; the player's whole visit (15:01-15:52 UTC) is inside it.
16-22 December read again: 69 requests, 13 ads, $0.08, $6.49 per 1,000, each day as in the rows above.

Unity Ads, 24 December, partial (data to 19:00 UTC; Today, Hourly, Country ticked for the read; range, Daily and the
line chart put back): 47 requests, 6 ads, $0.04, $6.42 per 1,000. Indonesia 1 ad at 04:00-05:00 UTC, $14.28 per 1,000
(F30); US 1 ad at 17:00-18:00 and 4 at 18:00-19:00 UTC; Vietnam no ad. The game logged 1: the owner's phone (85d598, the
store version, day 4 played again, 18:13 UTC). 3 of the US ads fit the Restart ads d3b223 closed with the app (F32).
17-23 December: 99 requests, 22 ads, $0.50, $22.65 per 1,000 ads (10-16 December about 199, 49, $0.18).

Unity Ads, 24 December (whole day) and 25 December (to 17:00 UTC), read 25 December 18:16 UTC (Hourly, Country; view put back): 24 December
55 requests, 8 ads, $0.05, $6.27 per 1,000: Indonesia 04:00 one, US 17:00 one, 18:00 four, 21:00 two ($0.012). 25 December 14 requests, 4 ads,
$0.06, all 13:00-14:00 UTC: US 2 ($0.05, $25.36 per 1,000), France 2 ($0.014, $6.96). 18-24 December: 138 requests, 27 ads, $0.53, $19.49 per 1,000
ads (11-17 December 44 ads, $0.19).

**Restart ads on 2026.12.23, one by one** (all players but the owner, 24 December 14:45 to 25 December 18:15 UTC). Restart pressed 20 times; 14 brought no
ad (d3b223, Unity Ads not started, F33); of the 6 with an ad **1 was watched and 5 ended with the player leaving the app:**

| When (UTC) | Player | Day | What happened |
| --- | --- | ---: | --- |
| 24 Dec 18:30, 18:31, 18:51 | US d3b223 | 14, 14, 23 | app closed within 4 s, opened again within 5 s |
| 24 Dec 21:53:26 | US d3b223 | 38 | app closed 2 s later; not back since |
| 25 Dec 13:17:21 | France e98f7c | 6 | watched (59 s), played on, three stars |
| 25 Dec 13:20:10 | US 3ccc94 | 4 | no event after Restart; not back at the read. Unity counts 2 US ads that hour, the game logged one (the daily treat, 13:17) |

**Between-days ads by what came after them** (owner's question of 21 December, card `qahard`: no ad between days,
ads on replays only). Each between-days ad watched to the end (`adWatched` interstitial) is matched with the next day
the player started: a day already finished = a replay; a day started before but not finished = a retry; else a new day.
Read 22 December, from 27 November, devices left out as usual. 2026.12.17 also logs the place: `dayStart` (before a
day, from the map) or `restart` (the Restart button after or during a day).

| Versions (rules) | Ads | Before a new day | Replay of a finished day | Retry of an unfinished day | Players |
| --- | ---: | ---: | ---: | ---: | ---: |
| 2026.11.24, 2026.11.30 (from day 3, then day 6; replays not special) | 64 | 56 (88 %) | 4 | 4 | 12 (7 + 5) |
| 2026.12.07, 2026.12.09 (from day 4 and every replay; never the first day after opening) | 24 | 6 (25 %) | 16 | 2 | 4 |
| 2026.12.17 (the same rules; to 23 Dec 20:45 UTC) | 9 | 5 | 4 (3 `restart`, 1 `dayStart`) | 0 | 2 |
| **2026.12.07 and later** | **33** | **11 (33 %)** | **20 (61 %)** | **2 (6 %)** | 6 |

Most of the replay ads are two US players: 3ee971 (15 December, 17 ads) and 444ae2 (13 December, 5). With ads on
replays only and today's players, about 3 in 10 of these ads would go, and the coin and treat ads (chosen) would stay.
At 27 ads in 15 days the share rests on two people.

Read again 23 December noon (20:45 UTC; one row per ad, the same matching). The 2026.12.17 row was 3, 2, 1, 0 and
the total 27, 8 (30 %), 17 (63 %), 2 (7 %), 5 players on 22 December; 2026.12.07 and 2026.12.09 are unchanged (24: 6,
16, 2). The 6 more are Indonesia 3222db, 23 December: 3 before the new days 4, 5 and 6 (`dayStart`); 2 on the Restart
button after days 2 and 3 ended with 2 stars; 1 from the map before day 3, 92 seconds after the Restart ad (that
Restart ad was followed by no day start, so both sit before the same replay of day 3). 2026.12.17 alone: 9 ads, 5
before a new day, 4 with a replay, 3 of them on Restart. Since 2026.12.07: 33 ads in 16 days, a third before a new
day, two thirds with a day played again.

The chosen ads of the same versions, apart (`adWatched`, not interstitial): 20, of which 14 coin videos and 6 daily
treats.

| Version | Between-days ads | Coin videos | Daily treats | Players with an ad |
| --- | ---: | ---: | ---: | --- |
| 2026.12.07 | 1 | 7 | 0 | e77557, 4c3ed3 |
| 2026.12.09 | 23 | 5 | 5 | 3ee971, 444ae2, 8f458a, d14f20, 66e0d1, b4dec5, 857d13 |
| 2026.12.17 (to 23 Dec 20:45 UTC) | 9 | 2 | 1 | 3222db, e98f7c |
| **2026.12.07 and later** | **33** | **14** | **6** | 11 |

With ads on replays only and these players, a third of the between-days ads would go (11 of 33); the 20 chosen ads
would stay. Unity's report cannot split the income the same way (it knows the placement, not what came after).

Share of ads watched to the end: 73 % the week before 24 November, then 27 % and 19 % after the ad moved to the
start of the day (read 5 December).

## 4. Findings

Status words: **open** (still true, nothing done), **acted** (a change shipped; watch its effect), **closed**.

| # | Finding | Evidence | Status |
| --- | --- | --- | --- |
| F1 | **The store decides most of it: few people see the game, and what they see comes from release days.** Impressions come mostly from Browse, and spike on release days with weaker visitors | 14-25 Nov: 9,135 saw it, 11 downloads per 1,000, against 23 in the calm week after. 2 Dec 550 and 8 Dec 614 against about 220 on the days around | open |
| F2 | **Downloads per 1,000 fell after the new icon** (23 to 14). Likely real, not proven (z about 1.8) | 26 Nov-1 Dec against 2-7 Dec, table 3.1 | closed 26 December 2026: the icon test has run since 22 December; the card is closed (tick `mk.funnel1208.fine`) |
| F3 | **The biggest loss inside the game is right after day 1.** Of 173 downloads, 76 finished day 1 and 40 day 2; day-1 retention 10 % against 25.6 % at Apple's 25th percentile | Table 3.1; benchmarks | open: the owner may ask for ideas (`mk.funnel1208.day1`) **25 December:** still so. 60 first-time players finished day 1 since 27 November, 27 never started day 2, 18 of them gone within 15 seconds of the day's end. All four first-time players of 24-25 December stopped there. Proposed: day 1's end card shows what comes next (`an.1225.day1`) **Decided 26 December 2026 (ticks `an.1225.fine`, `mk.funnel1208.fine`): "No, it's fine".** The end card stays, no ideas asked. Keep measuring; do not propose it again unless the numbers change |
| F4 | **About a third of new players leave before finishing day 1, on every version** | Table 3.4: 33 %, 36 %, 50 %, 60 % (the last two on 14 and 5 players) | watching: 14 December 2026.12.09 stands at 46 % of 13 (50 % on 2026.12.07): not worse; still small numbers |
| F5 | **Players closed the app to get away from the between-days ad** when it came right after opening the game. One lost five days by pressing Play afterwards | 18 of 29 players on 2026.11.24, 5 of 30 on 2026.11.30 closed and reopened within 10 seconds; US player 488062, 5 December | acted in 2026.12.07 (no ad on the first day after opening): 0 of 16 there, 0 real cases on 2026.12.09. Play now asks before erasing |
| F6 | **The price of F5's rule: almost no between-days ad chances** | 2026.12.07: 13 day starts gave 1 chance; most ads are now coin and treat ads (7 against 1) | open: income per player to be compared once 2026.12.07 and later have a few weeks |
| F7 | **Unity counts more ads than the game logged** (109 against 83): an ad counts at Unity when it starts, the game logged only its end | 27 Nov-11 Dec; the 26 others are almost all ads ended by quitting the app | acted: ad starts are logged in the TestFlight builds; closes when a store build has it. 21 December: 2026.12.17 is live with it; the first `adSlot` of a store player came that afternoon (UK 2bc9bd, `earlyDay`). Closes when a few days show the game's started ads equal to Unity's. 22 December: the first ads of a store player on 2026.12.17 (France e98f7c): 4 starts and 4 ends logged; Unity's count for 22 December comes with the next report. 23 December: Unity 5 against 4 logged; and the start is logged only when the ad ends (F29), so this logging cannot close F7 |
| F8 | **Offline play explains most "ad chances without ads"** | 41 of 193 finished days arrived more than 2 hours late, from 3 of 46 players; Germany 0ce198: 33 chances, 32 offline | closed as a cause; the same player stays under F9 |
| F9 | **One player online and still without ads: Unity Ads did not start on that device** (ad blocker or filtered network likely) | Germany 0ce198, 11 December: online, one ad chance, no ad, no ad request from Germany at Unity that day | open: the reason logging will say why once that player updates |
| F10 | **Players in China get no ads at all** | Three players from China, 8-12 December; no ad request from China at Unity all week (the same was seen 18 November) | closed: Unity Ads does not reach phones there; China is off sale |
| F11 | **Vietnam gives almost half the ads and 7 % of the income** | Table 3.5: 49 of 109 ads, $0.04 of $0.57 | open (nothing to do in the game) |
| F12 | **Fewer ads are watched to the end since the ad sits at the start of the day** | 73 % before 24 November, 27 % and 19 % after | open |
| F13 | **Chapter 2 day 1 lost players** | 4 of 9 who reached it stopped there (read 5 December) | acted in 2026.12.07 (chapter 2 day 1 made shorter); not measured again yet |
| F14 | **`adsStarted` was thrown away by Unity for three weeks** (never created on the dashboard) | Event Manager banner, 11 December | closed 11 December; check C8 watches for the next one |
| F15 | **The new players match Apple's downloads** | 4-10 December: 36 new players against 33 first-time downloads and 3 redownloads | closed (check C9) |
| F16 | **The players who come play well** | 5-6 December: all 7 who started day 1 got three stars; Malaysia 55e1dc played days 1-7 and watched every ad | background |
| F17 | **A check can be wrong after a new engine version** | 12 December: "closing the app on an ad" showed 4 cases on 2026.12.09; the Unity 6 build changes its session number seconds after opening. Counted by app openings: 1 restart, no ad involved | closed: query corrected (`checks.sql` C10) |
| F18 | **Daily ad income swings between $0 and $0.09, and depends on one or two players a day** | 10-12 December: $0.009, $0.002, $0 (8 ads in Vietnam, 1 in Saudi Arabia, none) against $0.04 a day on 4-9 December (about four ads a day in Malaysia, the US, the Philippines, about 1 cent each). Nothing broken: only one player reached an ad moment, and the returning players were Germany (F9) and China (F10) | watching: see F19 for the cause |
| F19 | **Between-days ad income needs players on day 4 or later, and there are almost none. No new player of 2026.12.07 or 2026.12.09 has reached day 4** | 13 December: 23 new players since 8 December, 1 reached day 3, none day 4; 2 of 23 came back the next day. 9-13 December the only players on day 4 or later were Germany 0ce198 (F9) and China (F10): 32 days started, no ad. Between-days ads logged fell from 37 (29 Nov-5 Dec) to 5 (6-12 Dec), income from $0.39 to $0.13 (table in 3.5) | open: it is F3 (loss after day 1) seen from the income side; the owner asked twice why income is near 0 (12 and 13 December). 14 December: 27 new players on the two versions, 3 finished day 3, none started day 4. **17 December: the first ones did:** 4 of 20 new players on 2026.12.09 reached day 4 (US 3ee971, Philippines 66e0d1, Vietnam b4dec5, Malaysia 8f458a on 17 December) 22 December: 5 of 14 new players of 15-21 December reached day 4 (1 of 33 in 8-14 December); the newest, France e98f7c, played days 2-5 on 2026.12.17 the day after its first visit. 23 December: Indonesia 3222db (new, 2026.12.17) played days 1-6 in its first 50 minutes, 6 between-days ads and 2 coin videos |
| F20 | **A day started again brings the between-days ad before day 4, and one player in a well-paying country outweighs days of others** | 13 December, US 444ae2 (new, 2026.12.09): started day 2 five times and day 3 twice in one evening; 5 between-days ads (the first on 2026.12.09, all 5 chances shown) and 2 chosen ads; $0.062 against $0.011 for 10-12 December together | open: shows the ads work on 2026.12.09; income follows who plays on, and where |
| F21 | **Unity counts ads the store version cannot see: an ad closed before its end leaves no event** | 13 December: Indonesia 6 at Unity against 3 logged, UK 1 against 0 (a player who opened the game for one minute); US 7 against 7 | open: same cause as F7; the ad-start logging is only in the TestFlight builds. 14 December: Unity 2 (Vietnam, Indonesia) against 0 logged; Indonesia fits 857d13 quitting and reopening at 13:24 UTC, Vietnam not explained. 2026.12.16 (submitted 17 December) carries `adSlot`, which will tell. 19 December: Malaysia 1 at Unity against 0 logged; the only Malaysian player, 22087f (back; last finished day 2), had the game open 8 minutes without starting a day: a coin or treat video closed before its end fits. From 21 December 2026.12.17 logs every ad's start: on that version check C4 should agree with Unity to within 2 a day. 21 December: Unity 2 ads (France, Malaysia), the game 0; both players on 2026.12.09 (e98f7c, b18720), so the same cause; no case on 2026.12.17 yet. 22 December: Unity 5 (France), the game 4, all on 2026.12.17: the first case there (inside check C4's 2); an ad closed by quitting at 13:13:53 UTC would fit, and F29 says why the game cannot see it |
| F22 | **Apple showed the game to about half as many people on 14-16 December**, from Browse and from Search alike; what the visitors did stayed the same | Saw the game 153 a day against 256 on 10-13 Dec and about 280 on 3-9 Dec; Browse 64 a day (119 on 30 Nov-6 Dec), Search 95 (162). Per 1,000 who saw it: 196 opened the page (175 before), 17 downloaded (14). Nothing in the game changed (2026.12.09 since 10 December) | open: **it lasts.** 22 December: 127 saw the game, the fewest in table 3.2 (Search 88, as before; Browse 47 against 58 a day on 17-20 December), 16 opened the page, also the fewest. Earlier: 17-19 December 145 a day (Browse 61, Search 89), 187 per 1,000 opened the page, 21 downloaded. No release-day spike yet: 2026.12.17 still waits for review (F24). 17-20 December 145 a day (Browse 58, Search 93; 20 December 144); seven days 14-20 Dec 1,037 against 2,115 on 7-13 Dec. 2026.12.17 went live 21 December: the next report shows whether a release still brings a spike. 21 December (release day of 2026.12.17): 567 saw the game, but the spike brought almost no visits (F27). Without that day 15-20 December has 149 a day and 183 per 1,000 opened the page, 16 downloaded: level 24 December (release day): Search 430, Browse 56, F34 **28 December: Browse goes on falling, and until 20 December nearly all downloads came from there.** By source, weeks 7-13 / 14-20 / 21-27 December: Browse saw 730 / 421 / 290, page views 341 / 186 / 112, downloads 31 / 15 / 5; Search saw 1,480 / 654 / 2,053 (release days), downloads 3 / 3 / 8. Browse 25-27 December: 32, 29, 31 a day, the lowest of December (1-9 December 97 to 137). Those who see it there open the page a little less often (47, 44, 39 %), so most of the fall is that Apple shows it less. Cause unknown; the App Store event, with Apple since 25 December, is the one thing under way that Apple can show on its browse pages |
| F23 | **Replays bring an ad almost every time: one player saw 17 between-days ads in an hour**, and brought nearly all the period's income | US 3ee971, 15 December, new: days 1 to 7 in two hours, 19 day starts (day 2 four times, day 3 four times), 17 between-days ads about every 2 to 3 minutes, 2 chosen ads; did not come back on 16 or 17 December. Unity: 22 ads, $0.081 of the period's $0.089 | open: the owner's choice (report ticks `an.1217.*`): keep, or space replay ads out. 21 December, owner's tick `an.1217.keep`: replay ads stay. 22 December: of 27 between-days ads on 2026.12.07 and later, 19 came with a day played again (17 replays of a finished day, 2 retries) and 8 before a new day (table in 3.5; F28) |
| F24 | **Apple's review is slow: 2026.12.17 has waited since 17 December, 4:22 pm Pacific** (65 hours at the read; the two releases before took 16 and 20 hours). Until it is live the store has no ad reasons (`adSlot`), no winter customers and no second icon, and the product page test cannot start | App Store Connect, 20 December 9:40 am: "Waiting for Review"; no player on 2026.12.17 in the data except Apple's own device 1ba4a8 (18 December 02:32 UTC, 10 seconds) | **closed 21 December:** approved and live 21 December 11:31 UTC (3:31 am Pacific), 83 hours after the submission. Was: open, nothing to do but wait; likely the holiday queue (not proven) |
| F25 | **One player in Japan played online and Unity Ads never started** | fa5177, 19 December 00:51-00:53 UTC, new, 2026.12.09: tutorial and day 1 finished, events arrived at once, no `adsStarted`, no ad request from Japan at Unity that day. Other players' `adsStarted` came 0 to 16 seconds after opening | watching: one case; an ad blocker or filtered network would look the same (F9). The store build cannot say why (`adProblem` comes with 2026.12.17) 21-22 December: no new case. Ukraine 768c1e (22 December, 2026.12.17) has no `adsStarted`, but the app was open about a second: not a case |
| F26 | **20 December: nobody played.** The first day without a single player since at least 27 November (table 3.5) | Unity Analytics has no event of any device with that date (19 December's last at 20:42 UTC, 21 December's first at 03:53); Unity Ads no request; Apple 144 saw the game, 23 opened the page, 1 downloaded, and 0 sessions among the devices that share usage. The days around have 2 to 4 players, and no one new on 17-19 December came back | watching: one day. At about 3 players a day an empty day comes by chance now and then; it shows how few return (1 of 13 new players of 14-20 December came back the next day). Events of a player who was offline could still arrive. 21 December: 7 players again (5 new). One empty day so far |
| F27 | **The release day of 2026.12.17 brought a spike of impressions from Search, but almost no visits** | 21 December: 567 saw the game (Search 531, Browse 40; Search about 93 a day before), 19 opened the page (Browse 13, Search 6): 34 per 1,000 against 187 on a usual day, 2 downloaded. The release days of 2 and 8 December (550 and 614 saw) brought 66 and 71 page views | **closed 23 December: one day only.** 22 December: Search showed the game 88 times (88, 102, 78, 102 on 17-20 December), 2 page views from Search; 127 saw the game in all. Why this release day brought Search impressions without visits stays unknown. Was: open, cause unknown; 22 December not read in the morning (App Store Connect signed out) |
| F28 | **On 2026.12.07 and later 7 in 10 between-days ads come with a day played again; 3 in 10 come before a new day** | 27 ads: 17 before a replay of a finished day, 2 before a retry, 8 before a new day; most from two US players (3ee971, 444ae2). On 2026.11.24 and 2026.11.30, 56 of 64 came before a new day (table in 3.5) | open: for the owner's choice on card `qahard` (ads on replays only). Two players carry the share. 23 December noon: 33 ads, 20 before a replay, 2 before a retry, 11 before a new day (a third); 2026.12.17 alone 9 ads, 5 before a new day, 4 with a replay (3 on the Restart button); chosen ads apart: 14 coin videos, 6 daily treats |
| F29 | **On the iPhone the game logs an ad's start only when the ad ends.** The 2026.12.17 logging was meant to record each ad when it comes up (F7), but iOS pauses the game while an ad is on screen, so Unity Ads' "show started" reaches the game at the end | 12 of 12 ads on 2026.12.17 (22-23 December): `adSlot` shown and `adWatched` in the same second. 22 December: Unity counted 5 ads in France, the game 4 | open: an ad closed by quitting stays invisible to the game, on every version; check C4's tolerance of 2 a day stays. Worth a look in code only if the owner wants ad escapes counted (Backlog, not a game bug). 23 December: Unity 11 ads, the game 8 (all Indonesia 3222db): 3 more, outside check C4's 2. Two app closes fit at most part of it (15:23:08 during day 4, 15:31:42 14 s after day 6 ended); not explained. Noon read (20:50 UTC): the same 11 against 8 25 December, owner's question: Unity counts the impression at the start, so the closed ads are in its number; what they pay depends on the campaign (Unity's docs: start, completed view, click or install), so a closed ad can pay less or nothing. Offered on the report (`qa.adlog.do`): an event just before `Show`, so that closed ads are in the game's log too **27 December:** 26 December Unity 17 ads, the game 13: three closed with the app (516e10, 694588, c174aa) and one not explained (US, between-days placement, 21:00-22:00 UTC, $0.02; the only US player of that hour, c174aa, had a `firstDay` slot at 21:54 and one ad, ended 22:00:48, which Unity has at 22:00). 27 December 2 against 1: 516e10 closed the app on it **28 December: all 7 ads of 27 December are explained.** Unity 7, the game 2: 516e10 closed the app on five (12:27, 19:53, 20:09, 21:02, 23:22 UTC), each in an hour where Unity has the ad. **Closed ads are paid:** in the four hours whose only ad was a closed one Unity paid $0.06, $0.02, $0.01 and $0.01, together $0.10 of the day's $0.13 |
| F30 | **23 December (partial): the highest ad income of any day since at least 27 November, $0.42, from one new player in Indonesia, because Unity paid about 50 times its usual price per ad there** | Unity Ads to 16:00 UTC: 11 ads, $0.42, $38.08 per 1,000, all Indonesia, all 15:00-16:00 UTC; between-days ads $40.51 per 1,000, coin videos $27.15 (Indonesia 9-15 Dec: $0.81 and $0.78). Analytics: one production player, 3222db (ID, new, 2026.12.17, 15:01-15:52 UTC, days 1-6, 6 between-days ads + 2 coin videos, 7 buys); no other player that day. 16-22 Dec: $0.012 a day, 1.9 ads, $6.49 per 1,000; 9-15 Dec $0.029, 7.1 ads, $4.08. Not the owner (the owner's iPhone 85d598 and the editor 4cc8b6 were in the development environment, 0 ads, and Unity has no US ad today), not Apple's review, not a logging loop, not the product page test (approved, not started), no release (2026.12.17 since 21 Dec). Unity's auction pays more for an ad that is clicked or leads to an install (Unity's own help pages: ad start, completed view, click, install, in rising order); with 11 ads one such ad, or one advertiser bidding high for this phone in the year-end season, moves the day. Which one cannot be seen in the dashboard | open: one player; expect the usual cents a day again. Unity labels the number "Est. Revenue"; earlier days have not changed between reads (21 and 22 Dec, 9-15 Dec), so a large cut is not expected, but the next report reads 23 December again as a full day. **Noon read, 20:50 UTC: unchanged** ($0.42, 11 ads, 40 requests, data still to 16:00 UTC). 3222db has not come back (last event 15:52 UTC) and nobody else played, so it has not grown either **24 December: closed.** Unity kept the $0.42 (40 requests, 11 ads) on the full day. Indonesia's only ad on 24 December paid $14.28 per 1,000: still above its usual $0.80, one ad |
| F31 | **A good player finishes the whole new game in three hours, with three stars every day: 2026.12.23 is too easy at the top** | US d3b223, 24 December, 17:22-20:30 UTC, new, iPhone 12: days 1 to 37 of 39, three stars on all 37, 27 buys. 17 restarts, all their own choice (days 14, 23, 25-27, 29, 31, 33, 37). Tips a day (`dayEarnings` less the day's pay): chapter 1 $48-70, chapter 2 $65-112, chapter 3 $100-140, where three stars ask $30-50. The robot's careful player makes $105-135 there. The owner's phone, same version: $33-53 in chapter 1, five days with three stars, three with two | acting: the next release raises chapter 3's lines (owner, 24 December: "moderate challenging") **25 December:** both US players had had the game before (3 US redownloads, no first-time US download): a player who knows the game, not a beginner. Counted on the lines of 2026.12.24, d3b223's tips give three stars on all 37 days again (the nearest day 15 % over the line; chapter 3 $100-140 against $50-80; special guests tip a little less there): the best players stay at three stars, as the careful robot does; the average player is the one the new lines reach. Judge on 2026.12.24's own players **Second read, 25 December:** d3b223 is almost certainly 03f864, 2131ab and a40c24, a player who has finished every release before: this says how strong an old hand is, nothing about beginners |
| F32 | **On the new version one player closed the app each time Restart should bring an ad (3 of 3)** | US d3b223, 24 December 18:30, 18:31 and 18:51 UTC: Restart, the app closed 2 to 4 seconds later and opened again within 5; Unity counts 3 ads that fit, the game none (F29). The first case since 2026.12.07 (F5, C10). 2026.12.23 has ads on replays and Restart only | watching: one player. Harder days bring more restarts; if a second player does it, propose no ad on Restart (replays from the map keep theirs) **25 December: a second player.** US 3ccc94, day 4, 13:20:10 UTC: Restart, then no event; Unity counts the ad. d3b223 a fourth time (24 December 21:53, day 38, not back since). In all 5 of 6 Restart ads ended with the player leaving, 1 was watched (France e98f7c); table in 3.5. For both US players it is the last thing they did in the game. **Proposed on the report (`an.1225.restart`): no ad on Restart; replays from the map keep theirs.** The rule is the owner's of 23 December; 2026.12.24, with Apple, still has the Restart ad **Decided 26 December 2026 (tick `an.1225.keep`): the ad on Restart stays.** Do not propose it again unless the numbers change **26 December, 2026.12.24: all 7 ads on a day played again were watched to the end** (US c174aa 5 on Restart, Georgia 89e5b1 2 on 2026.12.23), which fits the decision. **The ad before day 10 is where the app gets closed now:** US 516e10 (26 December 00:54:39 UTC, 24 s after day 9: app closed, opened again 3 s later, no ad since the first day after opening has none, played on) and US c174aa (12:37 UTC, after day 9, the 8th ad in 33 minutes: not back at the read); Unity counts an ad in each of those hours that the game never logged. Vietnam 694588 closed the app on a video of their own choice after day 1 (05:13 UTC). Watching: two players **27 December, 2026.12.24, the whole of it so far:** of 8 ads before a new day or chapter 3 were watched to the end, 2 skipped, 3 closed with the app (both before day 10; 516e10 on 27 December 12:27:23 UTC, 7 s after the last purchase, as chapter 2 opens: Unity 1 ad in that hour, $0.06). Of 5 ads on a day played again none was closed that way. Closing is not leaving: c174aa came back nine hours later, 516e10 after 3 seconds the first time **27 December, 516e10 twice more on chapter 2's ads:** 19:53:53 UTC before day 4 (back 3 seconds later, no ad then: the first day after opening has none) and 20:09:18 before day 10 (not back at the read, 22:00 UTC). The one ad they let run, before day 7, was skipped **28 December: 516e10 closed the app on 5 of their 6 between-days ads of 27 December** (chapter 2 opening, its days 4 and 10, chapter 3 opening, its day 4; day 7 skipped) and came back each time: after 3, 4 and 6 seconds, 42 minutes and 7 hours. Since the first day after opening has no ad, closing works as a skip. In all 9 such ads: 1 to the end, 2 skipped, 6 closed. No proposal: Unity pays them (F29) and the player stays |
| F33 | **For one player Unity Ads stopped starting in the middle of a visit** | US d3b223, from 18:52 UTC to the end (20:30): two launches with `adProblem` UNKNOWN, "UnityAds.GatewayResponseError error 0", no `adsStarted`, 14 Restart chances `notStarted`; the phone was online (events arrived within a minute) and the game keeps trying (AdsInitializer: after 5, 15, 30, 60, then every 120 s). Four starts before it were fine, and Vietnam and the Philippines started normally the same day | watching: an ad blocker or the player's network would look like this, a refusal by Unity too; not proven 25 December: over. The same player's next launch (24 December 21:51 UTC) started Unity Ads in the first second; no new case on 24-25 December: closed unless it comes back |
| F34 | **A release still brings a day of Search impressions, and this one brought visits too** | 24 December: 481 saw the game (Search 430, about 95 a day before; US 137, India 64), 35 opened the page (73 per 1,000), 3 downloaded and 3 came back (redownloads). The release day before, 21 December: 568, 19 (33), 2 and 1. New on the page that day: the pictures, the video and, from 21:00 UTC, the promotional line | watching: one day; read 25-27 December for what stays |
| F35 | **The star lines of 2026.12.24 make the game moderately hard, and the first players stay** | Day ends 24-26 December (to 26 December 20:10 UTC): 2026.12.24 27 days of 3 players: three stars 6 (22 %), two 14 (52 %), one 6 (22 %), none 1; 2026.12.23 59 days of 6 players: three stars 54 (92 %), two 5. US 516e10: days 1-11 in four visits over nine hours, two stars on days 1-5, one on 6-8, 9 buys, day 11 with no star played again for two. US c174aa: days 1-9 in 44 minutes, days 5, 6 (three times) and 8 played again until the stars were better. The owner's own days 1-5 on the test build: 3, 2, 2, 3, 2 | watching: three players. Look again when ten have played 2026.12.24; no change to the lines before **27 December:** 33 days of the same 3 players: three stars 8 (24 %), two 17 (52 %), one 6 (18 %), none 2 (6 %); first tries 27: 6, 14, 5, 2. 2026.12.23 60 days of 7 players: 54 (90 %), 6, 0, 0. Both US players finished chapter 1 (c174aa 29 stars, 516e10 21 of 36, never three on a day) **27 December, 22:00 UTC:** 44 days of the same 3 players: three stars 8 (18 %), two 23 (52 %), one 9 (20 %), none 4 (9 %). Three of the four days without a star were tried again at once and passed; one player (c174aa) left on it **28 December:** 51 days of the same 3 players: three stars 11 (22 %), two 26 (51 %), one 10 (20 %), none 4 (8 %). In chapters 1 and 2 alone 8 of 47 have three stars; the other three are chapter 3's days 2-4 (F38) |
| F36 | **Chapter 2's door: three of the four players who finished chapter 1 since 24 December stopped there** | Georgia 89e5b1 (35 stars): Play on chapter 2's day 1, gone before it began. US c174aa (29 stars): the ad watched, day 1 three stars, day 2 no star ($22 tips, one star asks $25), last seen 26 December 22:04 UTC. US 516e10 (21 stars): closed the app on the ad as chapter 2 opens, 27 December 12:27 UTC. US d3b223 (36 stars, an old hand) went on to day 37, but restarted day 2 twice first. Chapter 2's day 2 is the first of 75 s and 11 customers (day 1: 58 s) | watching: three players, each at another step, and both US players have come back after closing the app before. If two more stop there, propose something (day 2's lines, or no ad at the first opening). No change now **27 December, 19:43 UTC: 516e10 came back after 7 hours and played chapter 2 days 1-9 in 25 minutes** (stars 1; none, 2; none, 2; 1; 1; 2; 2; 2; 2; tips 21; 22, 32; 19, 38; 27; 26; 43; 44; 41; 47), so two of four played on. First tries without a star: day 2, 2 of 3 players; day 3, 1 of 2; none from day 4 on. The open point is days 2 and 3, not the door **28 December: 516e10 finished chapter 2** (20 of 36 stars, 14 tries, $2,103 earned) and opened chapter 3 at 21:02 UTC on 27 December. Days 2 and 3 stay the only days there without a star **29 December: c174aa came back after three days** and went through chapter 2: first tries on its days 1-12: 3, 0, 1, 0, 1, 1, 1, 0, 3, 2, 2, 2 stars, 18 tries. Of the four who finished chapter 1 since 24 December two have now finished chapter 2; its days 2 to 8 are the stretch where people get stuck |
| F37 | **`foodsOn` in `dayStarted` was dead data since 18 December: "Bread,Coffee,Apple" for every new player on every day** | 86 of the 87 different player-days from 24 to 27 December; the other is France, an older save with Juice in the list; recipes by day (juice day 2, choux 5, cake 8, chapter 2's three) never showed. The event sent the save's old menu book list, which nothing keeps up since the menu is no longer chosen | **fixed 27 December in code** (`AnalyticsLog.FoodsInPlay`: the foods `IsFoodItemActive` says are in play; chapter 3 "Cookies"), compiled; in the next build. Until then do not read foods from the player record |
| F38 | **Chapter 3 is too easy: an average player gets three stars there at once** | US 516e10, 2026.12.24, 27 December: never three stars in the 24 days of chapters 1 and 2 (first tries about 74 % and 71 % of the three-star line), then in chapter 3 day 1 $42 of 50 (two stars, the tutorial day), day 2 $56 of 55, day 3 $90 of 55, day 4 $84 of 60. They earn at the same pace as before (chapter 2 days 4-12 $41 in 75 s, chapter 3 days 3-4 $87 in 150 s: $33 and $35 a minute); the line asks about half as much a minute ($42 against $22 to 24). The second player ever in chapter 3; the first, d3b223, had three stars on all 13 days (F31) | **proposed on the report (28 December):** the next release keeps the same ease (110 s, lines 35 to 62; at this pace about $64 a day, three stars on every day; the average robot had 18 of 20). Raise the lines to about 45 to 80, then let the robots play it. **Done 28 December, the owner's tick `cur.tune35.c3hard`:** lines 45 to 80, one star at 40 % of the line, snowflakes as patience (`Docs/balance-20-days.md` round 4); in the release after 2026.12.25 **29 December: confirmed by a third player, and changed.** c174aa (US, 2026.12.25, 29 December): three stars on 6 of 12 days of chapter 1, 3 of 12 of chapter 2, 10 of 15 of chapter 3. 2026.12.28 (live 29 December) has 110 s and lines 45 to 80: at the same pace c174aa would get two stars on 13 of the 15 days, one star on 2, three on none |
| F39 | **The conversion rate falls when an update goes live, because Search shows the game to many who do not download; the page itself has not got worse** | 21-27 December against 14-20: Search 2,053 against 654 saw it (0.4 % downloaded, 0.5 % before), Browse 290 against 421; of those who opened the page 8.8 % against 9.2 % downloaded. The same on 2, 8 and 21 December | known effect: compare downloads and the rate by source, never the whole rate over a release. Browse (F22) is the real loss |
| F40 | **Browse brings four of five downloads, and Browse is what fades. One impression from Browse is worth about ten from Search** | 9 November to 29 December: Browse 5,564 saw it, 190 downloads (34 per 1,000); Search 14,160, 42 (3.0). Browse a week from 9 November: 1,028, 1,104, 1,078, 834, 730, 421, 291. Started on 14-16 November, 995 of about 1,150 in the Philippines. In no public chart of its categories in 13 countries (30 December); 3 of 10 neighbours in the US and 4 of 10 in Vietnam show us under "You Might Also Like" | open: the levers are in `Docs/watch-week.md`, "More impressions"; the cause is not known. Goes with F1, F22, F39 |
| F41 | **Impressions aside, the store page converts the same since October, and the game keeps its new players better** | Downloads per 1,000 who saw it: October 11 (without 15 October), November 12, December 11. New players who finished three game days within 48 hours: November 14 of 130, December 19 of 89 (Fisher p 0.04; country mix and returning players are in it); table in the entry of 30 December | open: read again about 15 January with 7 full days for all of December (query P7) |
| F42 | **New players leave the tutorial at many places; four stopped at the same line, "Faster you serve, more tips you earn!" (step 4), all four on an iPad** | New players since 1 December, 96: 30 never got through the tutorial. Last line seen: "Tap the bread to serve it" (steps 2, 3 or 16) 10, step 4 4 (Philippines 094e47, Vietnam 40157f, Australia 25c81d, Philippines 039af8; after 19 to 111 s), "Swipe back to serve" 2, others 1 or 2 each, 6 before the first line. iPad 22 of 36 through (61 %), iPhone 44 of 60 (73 %) | **31 December: they were not stuck.** The note needs no tap and stands 3.5 s; they left 0.7, 1.2, 3.0 and 3.3 s after it came (the game sends its events the moment it loses the screen, so the last line is where they left). Leavers since 1 December 31 of 98, at fourteen different places; longest waits before leaving at the first tap, "Tap the bread" (US 14 to 37 s). "Swipe back to serve": three on iPhones (Vietnam, Malaysia, UK 30da7e, the first player on 2026.12.30), after 2.6, 6.4 and 7.3 s; others need 7 s there with the walk of the next customer. From opening to the first line: 15 s until 2026.12.17, 24 to 37 s since 2026.12.23 (map and welcome lines); nobody of 17 left in that time (6 of 81 before). **31 December, 3 pm, played in the editor at 2064 x 2752 and 1320 x 2868** (`Docs/tools/recipes/tut_sizes`): every note readable, no hand or note covers what is to be tapped, the four's note stands beside the receipt for 3.5 s. "Swipe back to serve" (three in December) shows a big hand going left; after the swipe the next customer walks 5 s with nothing said, 5 of the 7 s players spend there. Nothing changed: no fault found, and tutorial steps are the owner's. If more leave there: let her stand at the table already |
| F46 | **The largest single loss of the first ten minutes is the evening after day 1, and whoever buys something there goes on** | New players since 1 December (98, read 31 December 19:50 UTC, `period.sql` P8, P9 and single queries): tutorial done 67, day 1 started 63, done 57, day 2 started 36, done 32, day 3 done 23, day 4 started 18, done 16. Of the 25 who finished day 1 and not day 2, 19 had three stars, 5 two, 1 none; 21 never started day 2. First shop (between day 1 and day 2): bought something 15, all 15 finished day 2; bought nothing 42, 17 finished day 2. Not proof: who closes the game on the day-end card never sees the shop and counts as "bought nothing"; who likes the game also buys. Since 23 December better: 17 new, 13 tutorial, 12 day 1, 8 day 2, 7 day 4; before 81, 54, 45, 24, 9 | At the prices of 2026.12.30 nothing but the candies ($ 100) is in reach after day 1 (model, 400 days a pace: at most $ 258, middle 237 to 246, slow 174; cheapest card $ 280, star shop from 5 stars; before: rug 140, Yoga 130, plates 160). On the first screen all nine prices are red with $ 242 in hand; the Yoga coach is $ 38 away, two coin videos. Asked the owner on card `bal48` (Yoga coach 280 -> 150): "No, keep the prices", 31 December. Read: share of day-1 finishers who finish day 2 on 2026.12.30, after about 12 of them (before: 8 of 12 since 23 December, 24 of 45 earlier) |
| F48 | **The doubled shop prices hold back the shopping as meant (first player)** | Things owned (without candies and star cards) after nine days: Vietnam d3a600 on 2026.12.30 four (yoga coach, coffee plates, coffee machine, small plant) of $1,701 earned; Iraq ca851d at the old prices seven (yoga coach, rug, coffee plates, small plant, second oven, kitchen top, third oven) of $1,783. Vietnam spent the last $200 on candies and stopped with $11 | open: nine more players past day 6 on 2026.12.30 (`Docs/plan.md` section 6) |
| F49 | **The first player through a 20-day chapter: Iraq ca851d, 45 minutes of play on three days** | 30 December to 1 January: first tries 2, 2, 3, 3, 1, 0, 3, 2, 2, 2, 2, 1, 2, 2, 3, 3, 3, 2, 3, 2 = 2.15 a day. 27 stars in hand after day 15, 39 after day 19 (without the 5 for the night light). Coins and stars for the beach (25 and $500) on the evenings of days 15, 17 and 19; bought the flower pot, the Chef and the yoga lady (25 stars) instead; after day 20 $707 and 17 stars, so eight stars are missing now. The map shows an open door with a shining lock, a hand and a glow on the map button (`MapScreen.cs`), so it was seen or the map was never opened: not in the data | open: does the next player with 25 stars go to the beach? If two more do not, the evening card should say it |
| F50 | **Chapter 2 starts with a step: both players who got there had no star on day 2** | Since 24 December: US c174aa and 516e10, first tries of chapter 2, average 2.0, 0.0, 0.5, 0.5, 1.0, 1.5, 1.5, 1.0, 2.5, 2.0 on days 1 to 10; in chapter 1 1.9. The model shows it at every pace, also at today's 5.5 s patience | changed on the branch, 1 January 2027: orders grow slowly on days 2 to 7 (`Docs/balance-20-days.md` Round 8); next release |
| F51 | **A day without a star is played again, and the second try works; it is not what sends players away** | Since 24 December: 11 such days of 6 players (Vietnam d3a600, Iraq ca851d, US c174aa four, US 516e10 three, Malaysia 22087f, Nepal 7efe34). 9 were played again: seven within 9 to 68 seconds, one after 5 hours, one after 2.7 days; the day was done at the second try 7 times, at the third once, with 2.0 stars on average. Two stopped there (22087f day 3, 7efe34 day 4). After a day with one star 20 of 20 went on, with two 60 of 66, with three 34 of 36 (players of today counted as they stand) | no change to the star lines |
| F52 | **Since December hardly anybody plays a day again just for more stars** | The next day played after a day with one or two stars was the same day 12 of 86 times since 24 December; 62 of 180 from 28 October to 23 December (older versions, stars by other rules). A replay pays its tips only (about $ 35), the next day $ 180 to 190 and two new stars. Not the ad before a replay (since 2026.12.07): 2026.12.07 to 12.17 had it and still 16 of 36. Nobody restarted a day in the middle since 2026.12.24 either (35 times by 9 players on 2026.11.30 to 12.23); the event itself is in order | open: with the money, 3 January. The owner wants players "to replay" |
| F47 | **Most players outside the US and the Philippines have a phone in their own language, and the English game does not stop them** | New players 28 October to 31 December, 236 (`period.sql` L1): phone in Vietnamese 23 of 24 in Vietnam, in Thai 8 of 11, in Indonesian 7 of 20; Philippines 43 of 43 English. Finished day 1: other languages 42 of 59 (without Chinese), English 66 of 136, Chinese 18 of 41. Apple, 2 November to 29 December: Vietnam 25, Indonesia 21, Thailand 13 of 237 downloads | open: store pages in these three languages are drafted (`Docs/watch-week.md`, "Languages"; card `mk50`), for the first release after 27 January. Afterwards read these countries' people from Search and downloads, 28 days against 28 |
| F43 | **The people we lost in Browse are in Asia: each country showed us for some weeks, then stopped. The US never moved** | Browse impressions by week from Monday 9 November to 21 December: Philippines 775, 427, 167, 123, 61, 26, 13; Vietnam 27, 149, 183, 129, 94, 80, 25; Indonesia 26, 57, 101, 40, 77, 24, 28; Thailand 26, 50, 76, 82, 82, 36, 5; Malaysia 9, 30, 48, 32, 29, 14, 8; US 31, 103, 75, 65, 71, 64, 76 | cause unknown. These countries default to "English (UK)" in the store and we have no such page; proposed on card `mk44` (30 December). Read the same table four weeks after it is live |
| F44 | **Days 4 and 5 are the dip of the first week; half of those who finish day 4 stop there or a day later** | First tries of every store player since 24 December, today's lines, average stars: 2.7 (13), 2.3 (8), 2.2 (10), 2.0 (8), 1.8 (5), 2.4 (5) on days 1 to 6. Of eight who finished day 4, 7efe34, 32078a and f13eac stopped there, ca851d after day 5. Two left right after a day without a star (22087f, 7efe34) | orders of four things now come in slowly on days 4 to 7 (branch, next release; `Docs/balance-20-days.md` Round 7). Few players: read again after ten first tries on that version |
| F45 | **Our conversion is that of a typical simulation game; the iPad brings a third of the downloads** | Apple's benchmarks (read 30 December, 8:20 pm): 30 November to 6 December 1.81 % against a median of 1.79 %, 7 to 13 December 1.83 % against 1.75 % (75th percentile 3.6 %). 2 November to 29 December by source: Search 14,970 saw us, 225 opened the page, 45 downloaded; Browse 5,775, 2,872, 192. Of those who open the page from Browse, the US downloads 35 of 298, the Philippines 43 of 882. iPad: 80 of 237 downloads, 42 % of the search impressions. In December 46 % of the people who saw us had iOS 27 | more people who see us stays the first aim; draft of larger words on the pictures, card `mk47`. The iPad has no video and even smaller words: mind it in the next set |

## 5. Open questions, and what would answer them

| Question | What to look at | When |
| --- | --- | --- |
| Do new players do worse on 2026.12.09 (Unity 6)? | Answered 17 December: no (20 new players, 65 % finished day 1, 4 reached day 4; crashes 0) | closed |
| Did the new store texts (8 December) change who opens the page and who downloads? | Page views and downloads per 1,000, two calm weeks after 8 December against 26 Nov-7 Dec; leave release days out | from about 22 December |
| Old icon or new icon? | Apple's product page test (both icons must be in the build), or two calm weeks each | test created and sent to review 21 December 12:59 pm Pacific (owner's yes); `IN_REVIEW` on 22 December 18:20 UTC; **`APPROVED`, not started, on 23 December 16:00 UTC** (starting it needs the owner's yes in chat). Numbers from the first analysis after it starts. **Corrected 23 December noon: it runs since 22 December 10:43 am Pacific** (started itself on approval). First read 20:55 UTC: A, B and C 0 impressions, "Collecting Data": nothing to read yet; at about 130 visitors and 3 downloads a day over three pages a result needs weeks **24 December 20:40 UTC, first numbers:** A 9 unique impressions, 18.60 % conversion; B 6, 35.06 %, +88.48 %, confidence 10.5 %; C 9, 18.60 %, 0.00 %, confidence 2.2 %; B and C "Collecting Data". 24 people in all: nothing to read. It kept running through the release |
| How much income did "no ad on the first day after opening" cost, and what did it save in players? | Ads and income per player who reached day 4, by version; players lost on ad days | when 2026.12.07 and later have about 30 players past day 4 |
| Was France e98f7c's close on 22 December 13:13 UTC (8 s after a treat video) a crash? | Answered 23 December: no. Its last event before the reopen is `gameEnded`, which Unity sends only when the app quits in order. Apple's crash count for 22 December was not read (signed out); the API key has no crash numbers. 23 December noon: Apple counts 0 crashes on 22 December | closed |
| Why does each ad chance pass without an ad? | `adSlot` by result and reason (check C2), `adProblem` (C3) | 2026.12.17 is live since 21 December (first `adSlot` that day): from the report of 24 December. 21-22 December (to 18:20 UTC): 8 slots, 4 shown (2 before a new day, 1 restart, 1 daily treat), 4 `earlyDay` (days 1 to 3, the game's own rule); no lost chance |
| Does anyone stay on an old version while online? | Check C6: each release restarts the 36 hours, so with a release every two days the update card is almost never due | every analysis. 2026.12.17 restarted the 36 hours on 21 December 11:31 UTC: players on 2026.12.09 should meet the card from 22 December 23:31 UTC |
| Is Ireland 22aefd Apple's review device? | 2026.12.17, 21 December 11:30:42-11:30:54 UTC: opened 12 seconds, no tutorial step, 25 seconds before the review closed (11:31:07). No player could have had the version yet. If yes it joins the devices left out (`checks.sql`, `build_checks.py`, `Docs/analysis.md`); until then the queries count it as a new player of 21 December. 22 December: it has not come back; it logged `adsStarted` and nothing else | before the report of 24 December (lists not changed by the analysis helper) **Answered 24 December: yes, treated as one** (it opened the version before anyone could have it); left out from now on, with US fe6f72 (2026.12.23, 24 December 07:53 UTC, five minutes after the version was sent and seven hours before it was live) |
| Did 2026.12.17 (winter customers, second icon) change who downloads and how new players do? | Before and after, per 1,000 who saw the game; leave the release day out | the first report with three full days of the version (22-24 December): Monday 28 December |
| Do first launches on 2026.12.17 lose their `newPlayer`? | UK 2bc9bd, 21 December: tutorial and day 1 with no `newPlayer` (seen before: 10 December, and UK d6cb8b on 13 December). Count launches whose first event is `gameStarted` with no `newPlayer`, by version. 22 December: both first launches of the day on 2026.12.17 (Ukraine 768c1e, Vietnam 2a8855) sent it; 23 December Indonesia 3222db sent it too | report of 24 December 24 December: all three first launches sent it; closed |
| Does Unity keep 23 December's $0.42, and does Indonesia's high price last? | Unity Ads 23 December read again as a full day (Placement and Country); Indonesia's price per 1,000 on the next days with Indonesian players. If the price falls back to about $1 the day was one ad clicked or installed, or one high bid (F30). 23 December 20:50 UTC: still $0.42, no new ad | report of 24 December **Answered 24 December: yes, $0.42 on the full day** (F30); closed |
| Does an older save open well on 2026.12.23 (the move from 2026.12.17)? | Players with events on 2026.12.17 or older and then on 2026.12.23: the day they continue on, their coins and stars, no second tutorial | 24 December: nobody yet (6 hours after the release). The update card is due from 26 December 02:45 UTC **25 December, first one:** France e98f7c, last on 2026.12.17 on 22 December with days 2-5 finished, went on at day 6 on 2026.12.23: no second tutorial, three stars, two buys. One save; keep looking **26 December, second one:** Malaysia 32078a, first played 19 November on 2026.11.18, opened 2026.12.23: no second tutorial, days 3 and 4 (two stars), six buys ($1,430 of old coins), a treat video. Unity refused one of its day ends: kept on the phone since November, "Event timestamp outside valid boundaries" (C8), nothing to fix **27 December, third one:** Saudi Arabia 969729, tutorial done on 3 November on 26.10.26 and day 1 left: opened 2026.12.23, no second tutorial, day 1 finished with two stars |
| Did the shorter chapter 2 day 1 help? | Players who reach chapter 2 day 1 and finish it, 2026.12.07 and later | when 10 or more have reached it |

## 6. What the owner decided from the numbers

| When | Decision | Result so far |
| --- | --- | --- |
| 18 Nov | China mainland off sale (no ads reach phones there; purchases need an approval number) | The stuck review was approved minutes later |
| 24 Nov | Between-days ad moved to the start of the day | Fewer ads watched to the end (F12); players quitting on the ad (F5) |
| 29 Nov, 7 Dec | First between-days ad on day 6, then day 4 | See F6 |
| 5 to 7 Dec | No ad on the first day after opening the app; Play asks before erasing a saved game | Quitting on the ad stopped (F5) |
| 7 Dec | New store texts; rating question kept after day 3 | Too early (section 5) |
| 8 Dec | Every comparison is counted per 1,000 who saw the game | In use |
| 10 Dec | Real numbers always beside the per-1,000 numbers; days are UTC | In use |
| 11 Dec | Every analysis runs the ten checks and reports what does not fit, unasked | `Docs/analysis.md` |
| 11 Dec | Log why each ad chance passed (`adSlot`, `adProblem`); create `adsStarted` | In TestFlight, not on the store |
| 12 Dec | Keep this record | This file |
| 14 Dec | Analysis every few days instead of every day, run on its own and reported on the report | Monday and Thursday about noon (`Docs/analysis.md`, "The schedule"); first report 14 December |
| 17 Dec | Ship 2026.12.16 ("Bug fixing."), which carries the ad reason logging and the second icon | Submitted 17 December 9:08 am Pacific; replaced the same day by 2026.12.17 (winter customers), submitted 4:22 pm, still waiting for review on 20 December |
| 18 Dec | Between-days ad from day 2 again (no link found between the ad's first day and how far players go) | On main, in no build yet |
| 24 Dec | New promotional line on the live page ("Now open: a warm cozy cabin! ..."), chat: "yes change it" | On the store since 24 December about 1 pm Pacific, on all three pages of the test alike; it leads the page, so read page-to-download before and after |
| 26 Dec | Asked whether the product page test can test only the icons: B and C still show pictures from before chapter 3 (A got the cabin pictures on 24 December), so it no longer tests one thing. Proposed: stop it, start a new test with A the red icon and B the sky icon on the live pictures, half the visitors each, no C | "yes icons" came the same afternoon: the old test was stopped at 1:32 pm Pacific (after four days: A 48 saw it, 3.00 %; B 35, 5.17 %; C 30, 6.56 %; confidence 0 %); the new one is made and waits for a place in Apple's review (section 2) |
| 26 Dec | Found 2026.12.24's difficulty good and asked whether 2026.12.25 is harder | It is not: customers, patience, order sizes and star lines are the same in both builds (code compared, `d6455457` to `08bdeef3`); only chapter 3's Big baking sheet ($ 150, was $ 300) and the Extra mug's $ 1 tip are kinder |

## 7. Entries

Newest first. The report cards of each entry are kept in `Docs/history/`.

### 1 January 2027: daily analysis, 31 December (whole day)

- **One line:** a quiet last day of the year: three players, one of them new, no day 1 finished by a new player, no ad. In the store 912 people saw the game and one downloaded it.
- **Read:** 1 January, 18:01-18:10 UTC (10:01 am Pacific). Unity Analytics production (P1 from 25 December, P2 from 18 December, P5, C1, C2, C6, C10, X1-X3 from 30 December, the tutorial lines of the new ones), Unity Ads (25-31 December, Daily; updated to 17:00 UTC), Event Manager and Event Browser; the store by key (page tests, event, release).
- **Apple's numbers, added 1 January, 22:05 UTC (2:05 pm Pacific), once the owner had signed in:** 912 saw the game, 25 opened the page, 1 downloaded it (UK, from Search: 30da7e). By source: Search 888, Browse 26.
- **25-31 December against 18-24 December in the store:** saw the game 3,390 against 1,750, page 137 against 165, downloads 17 against 16 (5.0 and 9.1 per 1,000). Search 3,186 against 1,430 people and 12 against 6 downloads; **Browse 233 against 359 people and 5 against 9 downloads.** Five updates in the week brought the extra people in Search (F39); Browse goes on falling (F40).
- **The event's numbers:** none shown. Apple's page says an event must bring downloads from at least five accounts before results appear.
- **Players:** UK 30da7e, iPhone, new, 2026.12.30, 18:08 UTC: 90 seconds, left at tutorial step 14, "Swipe back to serve". Iraq ca851d, iPad, 2026.12.29, 11:40: day 13 with two stars, $193, bought the shelf. US c7e187, iPhone, here since 25 November, opened the game once at 20:37 and did nothing.
- **Correction to 30 December:** Iraq ca851d did not stop after day 5. They went on without internet that evening and finished 12 days (20:10-20:41 UTC, 28 minutes), and day 1 again for its third star; those events arrived up to 37 hours later. The day had 21 day starts and 20 ends, not 12 and 11. New players, day 1 and ads of that day stay as they were.
- **25-31 December against 18-24 December:** new players 14 against 16, finished day 1 9 against 9, reached day 4 6 against 4, came back the next day 3 against 3, ads 50 against 27, $0.95 against $0.53.
- **Stars on the 20-day lines** (2026.12.28 and later, to 31 December): 18 first tries of three players, days 1 to 13: three stars 4, two 10, one 2, none 2; 1.9 a day. With 1 January so far 37 tries of six players: 8, 23, 3, 3; 2.0. As aimed at; the triggers are not met.
- **Already seen on 1 January** (whole day in tomorrow's card): Iraq ca851d finished day 20, the first through a 20-day chapter (F49); Vietnam d3a600, the first past day 6 at the new prices, nine days in 18 minutes (F48); China f13eac day 6; Japan cc7a9f day 1; Malaysia 680952 left in the tutorial at step 5; Malaysia 32078a back after six weeks, opened it once.
- **Checks:** C1: China f13eac 2 chances, no ad (Unity Ads does not start in China; F10); Iraq 4 of 8 chances offline. C2: `offline` 4 (Iraq), `notStarted` 2 (China), the rest `notDue` or shown. C3: `adProblem` 5, all UNKNOWN: China 3 (Unity Ads does not start there), Iraq 2 (offline); `adsStarted` one try each. C4: 31 December 0 and 0; 30 December Unity 7, the game 5. C5: Iraq (30 December, above).
  C6: 2026.12.28 (China f13eac, 1 January 07:57 UTC) and 2026.12.29: allowed until 1 January, 17:22 UTC (36 hours after the release). C7 clear. C8: one `adsStarted` refused, "Event timestamp outside valid boundaries": an event of 25 November that had waited five weeks on c7e187's phone; harmless, no banner. C9 (read at 22:05 UTC): one download, one new player, both UK. The four downloads of 30 December without a player: still open. C10: one relaunch within 10 seconds on 2026.12.29 (Iraq, no ad before it) and one on 2026.12.28 (China, no ad).
- **The owner:** no play since their TestFlight test of 30 December, 9:21-9:45 am (production and development read).
- **Store:** icon-only test waiting for review (since 30 December, 8:32 am); event published, to 27 January; both pages live.
- **Search places, second reading with the new names** (18:01-18:21 UTC): 95 of 280 (65 before, 77 the day after), 52 among the first 50 (26, 31). Details: `Docs/plan.md` section 7. Card `mk51`.
- Card: `an0101`.
- **3 pm, the hard days** (read 23:05-23:10 UTC; X1, X2 from 31 December and four single queries on days and stars since 28 October): F50, F51, F52; chapter 2's days 2 to 7 changed for the next release. Two more new players since the morning: US 746644 (18:25 UTC, left right after the tutorial) and Indonesia d4ebf0 (19:10 UTC, day 1 with two stars).

### 31 December 2026: daily analysis, 30 December (whole day)

- **One line:** 1,021 people saw the game and 9 downloaded it, the best day of December in the store; five new players from five countries, two of them on day 4 and 5 the same hour; almost no ad money, because the ads ran in Nepal and Iraq.
- **Why so many:** Search, 991. An update brings such a day (532 on 21 December), this one almost twice as many; the App Store event was on the store since the night before. The two cannot be told apart. India 161 from Search (38 the day before), Indonesia 119 (30), Philippines, Malaysia 71 (12), Japan 14 (1). **Before the new names** (live 31 December 05:22 UTC): so 30 December belongs to the time before in the read of 27 January, and as a release day it is left out.
- **Read:** 31 December, 18:02-18:15 UTC (10:02 am Pacific). Unity Analytics production (P1 from 24 December, P2 from 17 December, P3 from 27 November, P5, C1, C2, C5, C6, C10, every event of 30 December, X1, X2) and development; Unity Ads (24-30 December, Daily; updated to 23:00 UTC); Event Manager;
  the public store page (US, UK) and Apple's lookup in thirteen countries.
- **24-30 December against 17-23 December:** new players 18 against 13, finished day 1 14 against 6, reached day 4 8 against 3, came back the next day 3 against 2, ads 58 against 22, $0.99 against $0.50 (Unity's own sum says $1.00). Saw the game 2,959 against 1,418, page 147 against 162, downloads 19 against 17: twice the people, hardly more visits; most of the extra ones only pass by in Search.
- **First read of the 20-day star lines** (2026.12.28 and later): ten first tries of three players, days 1 to 5: three stars three times, two stars five times, one star once, none once; 2.0 on average. The aim is about two a day and three not usual; the trigger (more than half with three stars, or under 1.3 a day) is not met. Nothing to change.
- **The shop, for the last time at the old prices:** Iraq ca851d 7 buys in 5 days ($790 of $983 earned, and 5 stars for the string lights), four of them after day 4; Nepal 7efe34 2 buys ($430 of $625). The doubled prices are live since 31 December 05:22 UTC; their first ten players past day 6 are still to come.
- **The wallet is in the data now:** `dayPurse` (first version with players: 2026.12.29) gives coins and stars held at each day's end. Iraq: 213 coins, 6 stars, the same as `players.py` works out. Nepal: 215 coins,
  $32 less than the sum of the days, because "Try again" on the day-end card takes the first try's tips back (`LevelManager.RestartLevel`, as built). So `players.py`'s estimate is too high for older versions wherever a day was tried again that way (f13eac, c174aa); from 2026.12.29 on read `coins` instead.
- **Tutorial:** all five new players on 2026.12.29 got past step 4, two of them on an iPad (F42: four had stopped there in December, all on an iPad). Malaysia b41e0b stopped at step 14, "Swipe back to serve", 64 seconds in.
- **China 1cce88:** day 1 begun 13:56:44 UTC, away for about five minutes, back for a minute, day not finished.
- **Checks:** C1 clear (Nepal 2 of 2, Iraq 1 of 1). C2 five shown, the rest `notDue`. C3: China only, Unity Ads does not start there. C4: Unity 7, the game 5 (within 2). C5 clear. C6 clear: 2026.12.25 was still allowed, each release starts the 36 hours anew. C7: 12 starts, 11 ends (China). C8 clear (0 invalid, no banner).
  C9: Apple 9 downloads (US 4, Hong Kong, India, Malaysia, New Zealand, Vietnam), the game 5 new players (India, Malaysia, China = Hong Kong, Nepal and Iraq perhaps with a US account): four have not opened the game up to the read. C10 clear.
- **The owner:** no play after their test of 30 December, 9:21-9:45 am.
- **31 December so far (to 18:02 UTC):** no event from any player since 30 December, 22:05 UTC; nobody on 2026.12.30 yet, 12.7 hours after it went live. Its analytics work (Apple's check sent events). Looked at again in the 3 pm round.
- **Store:** 2026.12.30 live; header E3 on the US and the UK page (the page's own picture compared with ours; "1 of 1 Header Asset" read about 11:40 am); icon test waiting for review; event on the store.
- **Search places, first reading with the new names** (18:06-18:32 UTC, `ranks.json`): 77 of 280 against 65 the day before; Philippines and UK already search with the new name, Indonesia, Vietnam and part of the US not yet. Details: `Docs/plan.md` section 7. Card `mk48`.
- Card: `an1231`.

### 30 December 2026: daily analysis, 29 December (whole day)

- **One line:** a normal day again: 3 downloads after two days without one, and one US player finished the old version's 39 days and brought $0.46, the best income since 27 November.
- **Read:** 30 December, 18:05-18:25 UTC (10:05 am Pacific). Apple's timeseries (16-29 December, by source and country 25-29), its In-App Events page; Unity Analytics production (P1 from 15 December, P5, C2, C3, C6, C10, every event since 28 December, X1, X2, tutorial leavers
  since 1 December) and development (the owner's play); Unity Ads (23-29 December, Daily; updated to 13:00 UTC); Event Manager.
- **23-29 December against 16-22 December:** saw the game 2,084 against 1,436 (three release days against one), page 144 (69 per 1,000) against 167 (116), downloads 12 (5.8) against 17 (12), new players 14 against 13, finished day 1 12 against 6, reached day 4 7 against 3, ads 62 against 13, $1.42 against $0.08.
- **China f13eac** (iPad, 2026.12.25, 12 minutes): days 1-3 three stars, day 4 three times for the third star (tips $35, $33, $37, two stars each), 4 buys in 4 days: Yoga 130, rug 140, coffee plates 160, coffee machine 260, of $977 earned. One thing a day, the pace the owner found too fast the same morning (`Docs/balance-20-days.md`, Round 6).
- **Tutorial:** Australia 25c81d (111 s) and Philippines 039af8 (33 s) stopped at step 4; the Philippines opened the game once more on 30 December and did not play. F42.
- **Chapter 3 on 2026.12.28 or later:** nobody has been there yet.
- **The owner:** 30 December, 17:21-17:45 UTC, TestFlight 2026.12.29 (development environment): days 1-6, stars 3, 3, 3, 3, 2, 2, seven buys for $1,340 of $1,393 earned. The chance before day 4 is logged `testBuild`: why they saw no ad.
- **Checks:** C1 one flag, China f13eac, 3 chances and no ad: Unity Ads does not start in China (C2 `notStarted` 3, C3 `UNKNOWN`), as always. C4 clear (13 in the game, 14 at Unity). C5 clear (1 minute). C6: Vietnam 83dcf0 on 26.11.22, older than the update card (24 November), two launches, day 1
  begun. C7 clear (38 starts, 37 ends). C8 clear (0 invalid, no banner). C9 clear (3 downloads, 3 new; China's is Apple's Hong Kong account). C10 clear on the new versions; 83dcf0 closed and opened again once.
- **App Store event:** on the store; Apple shows its numbers only from five downloads on. **Icon test:** waiting for review.
- **30 December so far (partial, to 18:05 UTC), for tomorrow:** the first four new players on 2026.12.29: Nepal 7efe34 (days 1-4, stars 3, 2, 2, none; 2 buys, 2 ads skipped, 1 coin video; closed after day 4), India 990527 (day 1, two stars), Malaysia b41e0b (tutorial step 14), China 1cce88 (day 1).
- Card: `an1230`.

### 30 December 2026, morning, asked by the owner ("i want to know in gerneral, is the game getting better performance, if we rule out the impression factor, starting from october to nov to december , what is the trend?"; "how do we increase impression in app store?")

- **One line:** the store page converts as in October and November; inside the game new players get further than in November (F41). What is missing is impressions from Browse (F40).
- **Read:** 30 December, about 17:15 UTC. Apple's timeseries by source, 1 October to 29 December; Unity Analytics production, query P7 (237 people with a first event since 28 October, the first day with data).

| Apple | October | November | 1-29 December |
| --- | ---: | ---: | ---: |
| Saw it: Browse / Search | 224 / 2,153 | 3,606 / 9,536 | 2,212 / 5,595 |
| Opened the page: Browse / Search | 119 / 77 | 1,915 / 139 | 978 / 90 |
| Downloads: Browse / Search / no source | 13 / 32 / 0 | 124 / 27 / 6 | 69 / 19 / 1 |
| Per 1,000 from Browse | 58 (few) | 34 | 31 |
| Per 1,000 from Search | 15 | 2.8 | 3.4 |

  October has one day out of line: 15 October, 20 downloads. Without it 25 of about 2,320, 11 per 1,000. (Daily unique devices added up, so one person can count on several days.)

| New players by first day (UTC) | 28-31 Oct | 1-15 Nov | 16-30 Nov | 1-15 Dec | 16-28 Dec |
| --- | ---: | ---: | ---: | ---: | ---: |
| New players | 8 | 31 | 99 | 65 | 24 |
| Finished the tutorial | 5 | 13 (42 %) | 65 (66 %) | 44 (68 %) | 18 (75 %) |
| Finished day 1 within 48 hours | 3 | 6 (19 %) | 53 (54 %) | 35 (54 %) | 17 (71 %) |
| Finished 3 different days | 1 | 1 (3 %) | 13 (13 %) | 10 (15 %) | 9 (38 %) |
| Minutes played, mean / middle | 6.9 / 1.5 | 1.6 / 1.3 | 7.2 / 1.9 | 5.6 / 2.1 | 15.5 / 3.5 |
| Ads watched to the end, per player | 1.6 | 0.3 | 1.1 | 0.9 | 1.3 |
| Opened again on another day within 7 days | 2 | 1 (3 %) | 16 (16 %) | 12 (18 %) | 6 (25 %, still growing) |

- **How sure:** November against December, day 1 45 % and 58 % (Fisher p 0.07), three days 11 % and 21 % (0.04), back within a week 13 % and 20 % (0.19). The half months 16-30 November and 1-15 December are the same; the last step rests on 24 people, 10 of them since 2026.12.23
  (all 10 finished day 1). Without the three known to have had the game before (d3b223, 3ccc94, 516e10): 14 of 21 day 1, 6 of 21 three days, 4 of 21 back. The mix of countries moved too (Philippines 34 of 130 in November, 7 of 89 in December); without the Philippines and China: three days 11 of 85 and 17 of 70.
- **Since 29 December (partial):** 8 new, 5 of them on 2026.12.29; for the 10 am read.
- **Search on release days:** 2, 8, 21, 24, 26, 29 December 466, 510, 532, 430, 367, 327 against 90 to 100 on other days; hardly any downloads from them (F27, F39).
- Cards: `qatrend`, `qaimp`, `qacozy` in the report's Q&A.

### 29 December 2026, afternoon, asked by the owner ("is it normal that both 27th and 28th has no downloads at all?")

- **One line:** unusual, no sign of a fault: the first days without a download since 4 November (52 days), because few people open the page now, plus some bad luck.
- **Read:** 29 December 22:12 UTC, Apple's timeseries, 1 October to 28 December by day, December by source.
- **How likely:** 31 page views on the two days; 14-26 December 32 downloads from 324 page views (1 in 10.1), so three expected; none at all about 4 % (7 % with December's
  own rate, 86 of 1,025). At 15 page views a day one empty day in four or five is normal from here on.
- **Browse (F22):** saw 114 a day on 1-7 December, 41 on 22-28 December, 32 on 25-28 December; page views 53 and 16 a day. Search has 71 on 28 December, a little under its usual 90.
- **Changed just before:** the page test ended on 26 December 21:32 UTC (two of three visitors had seen B or C with the older pictures); too few visitors to say if it matters.
- **Checked:** Apple's lookup shows the game, free, in the US, UK, Canada, Australia, the Philippines and Vietnam; the first new players of 29 December came the same day.
- **What I said:** look at it daily; if downloads stay this low for a week (to about 4 January), a proposal for the page on the report.
- Card: `dl39` in the report's Q&A.

### 29 December 2026: daily analysis, 28 December (whole day)

- **One line:** the quietest day in a week: nobody new, two old players for about a minute each, no ads, no income. 103 saw the game, the fewest in
  table 3.2; 14 opened the page, nobody downloaded (Apple read at 22:03 UTC the same day, once the owner had signed in).
- **Read:** 29 December, 18:05-18:15 UTC (10:05 am Pacific). Unity Analytics production (P1, P2 from 15 December, P5, C2, C4, C7, C10, every event since 28 December, X1,
  X2) and development (only the Mac's editors since 27 December), Unity Ads (22-28 December, Daily; updated to 18:00 UTC), Event Manager.
- **22-28 December against 15-21 December:** new players 13 against 13, finished day 1 11 against 8, reached day 4 6 against 5, ads 53 against 30, $0.99 against $0.13.
- **Malaysia 22087f** (first seen 6 December, days 1 and 2 then, an 8 second look on 19 December): day 3, tips $20 of 42 (one star asks 23), closed.
- **Checks:** C1 clear (no chance: both on their first day after opening). C2 clear (`notDue` 2). C3 clear on 28 December. C4 clear (0 and 0). C5 clear (1 minute).
  C6 clear: the one launch on 2026.12.09 was followed 14 seconds later by 2026.12.25. C7 clear (2 starts, 1 end). C8 clear (0 invalid, no banner). C9 clear (0 new
  players, 0 downloads). C10 clear.
- **29 December so far (partial, to 18:10 UTC), for tomorrow:** new: Australia 25c81d and Philippines 039af8 (both stopped at tutorial step 4), China f13eac (days 1-4, three
  tries at day 4 for the third star, 4 buys; Unity Ads `notStarted` as always in China). US c174aa finished chapter 3 (F36, F38). Vietnam 83dcf0 on 26.11.22, older than the update card.
  US fa1887 (2026.12.28, 06:11 UTC, five minutes after the submission, no tutorial step) is Apple's check and joins the devices left out.
- **Changed in the tools:** `players.sql` took the versions named 26.x for newer ones (text comparison); it asks for 2026.x now.
- **App Store event:** still waiting. **Icon test:** with us since 28 December; goes back when the owner has answered about a fix release.
- Card: `an1229`.

### 28 December 2026, evening, asked by the owner ("there seem to be a drop in convertion rate in last few days, why", "did anything changed?")

- **One line:** the page converts as before; the mix changed. Four updates in six days (21, 24, 25, 26 December) brought many people from Search, who download at
  0.4 %, while Browse, at about 3.5 %, went on fading (F39).
- **Read:** 29 December 04:50 UTC (8:50 pm Pacific), Apple's timeseries, 1 October to 27 December by source, 14-27 December by storefront, platform, page type.
- **Apple's Conversion Rate** = (first-time downloads + redownloads) / Impressions (Unique Devices), checked on 20, 24 and 26 December. By day, 14-27 December:
  2.76, 1.32, 1.23, 2.68, 2.0, 1.48, 0.69, 0.53, 2.36, 1.36, 1.25, 0.39, 1.02, 0 %.

| | 28 Nov-4 Dec | 7-13 Dec | 14-20 Dec | 21-27 Dec | 25-27 Dec |
| --- | ---: | ---: | ---: | ---: | ---: |
| Search: saw | 1,182 | 1,480 | 654 | 2,053 | 905 |
| Search: downloads | 6 (0.5 %) | 3 (0.2 %) | 3 (0.5 %) | 8 (0.4 %) | 3 (0.3 %) |
| Browse: saw | 852 | 730 | 421 | 290 | 92 |
| Browse: downloads | 29 (3.4 %) | 31 (4.2 %) | 15 (3.6 %) | 5 (1.7 %) | 1 (1.1 %) |
| Share of Search | 58 % | 67 % | 61 % | 88 % | 91 % |
| Page views to downloads | 8.0 % | 9.4 % | 9.2 % | 8.8 % | 7.3 % |

  Browse's own rate, 15 of 421 against 5 of 290, can be chance (Fisher p 0.17). One download of 22 December has no source.
- **Search by storefront, 14-20 against 21-27 December:** US 131 / 625, India 13 / 178, Thailand 15 / 112, Malaysia 50 / 148, Philippines 121 / 213.
- **Browse since October, a day:** 4 (early October), 28 (7-13 November), 238 (14-20 November, 583 on the 15th), 163 (21-27 November), 122, 104 (7-13 December), 60, 41, 31
  (25-27 December). It came with the releases of mid November and has faded since; the releases of December did not lift it.
- **What changed on the store in the days asked about:** the updates; new pictures and video on 24 December; description lines on 24, 25 and 26 December; the page
  test's other icons, 22 to 26 December. Name, subtitle, keywords and the live icon did not.
- **What I said:** leave the page as it is, judge downloads and not the rate; 2026.12.28 will probably push the rate down again; the App Store event (still
  waiting at Apple) is the thing that may help Browse.
- Card: `conv38` in the report's Q&A.

### 28 December 2026, asked by the owner ("do one right now"): 27 December (whole day)

- **One line:** 335 saw the game, 17 opened the page (51 per 1,000), nobody downloaded; two old players, 20 day ends, 7 ads, $0.13. 516e10 shows that
  chapter 3 is too easy (F38); Browse, until 20 December the source of nearly all downloads, keeps falling (F22).
- **Read:** 28 December, 20:40-20:55 UTC (12:40 pm Pacific). Apple (timeseries API, 1-27 December by source, 25-27 December by country), Unity Analytics
  production (P1, P2 from 14 December, P3, P5, C2-C4, C6, C10, every event since 27 December, X1, X2, the phones) and development (nothing on an iPhone
  since 27 December), Unity Ads (21-27 December Daily; 27 December Hourly; put back; "last updated today at 11:00 UTC"), Event Manager. All signed in.
- **21-27 December against 14-20 December:** saw 2,307 against 1,037; page 147 (64) against 194 (187); downloads 14 (6.1) against 18 (17); redownloads 5
  against 0; new players 17 against 13 (2 of the 17 had the game before); finished day 1 12 against 9; reached day 4 7 against 4; back the next day 4
  against 1; Unity requests 308 against 145, ads 55 against 30, income $1.01 against $0.11 (Indonesia, 23 December: $0.42 of it).
- **516e10, 27 December (UTC):** 12:24 chapter 1 day 12; 19:43-20:09 chapter 2 days 1-9; 20:51-21:02 days 10-12 (2, 1, 2 stars; tips 52, 37, 54); chapter 3
  21:02 day 1 $42 (2), 21:08-23:05 day 2 $56 (3; the app in the background for most of two hours), day 3 $90 (3), 23:22 day 4 $84 (3), 23:26 day 5 begun, last
  sign 23:27. Chapter 3's first shop day: cookie sheet 300, cutting board 150, mug 100, a star for 700 coins. $360 left by the tool's estimate; at chapter
  2's end 41 stars and $588, so the next release's door to chapter 3 (25 stars, $1,000) would have waited for coins.
- **The owner:** nothing played on the phone, in production or development, since 26 December.
- **Checks:** C1 clear (516e10's 6 chances all have an ad at Unity). C2 clear (`notDue`, `firstDay`, `betweenOff`: the rules). C3 clear (no `adProblem`). C4 7
  against 2, all five explained (F29). C5 clear (1 minute). C6 clear: the update card is due since 28 December 09:46 UTC, nobody on an old version after it. C7
  clear (21 starts, 20 ends, the open one is day 5). C8 clear (0 invalid). C9 clear (0 and 0). C10: 3 of 6 launches on 2026.12.24, all 516e10, known.
- **Found and fixed:** `players.sql` read the device model in `clientDevice`, where it is not (it is in `newPlayer`), and called every iPad an iPhone. Malaysia
  32078a and Saudi Arabia 394876 play on iPads; the record is corrected.
- **Icon test and App Store event:** both still waiting for Apple's review.
- Card: `an1228` in the report's Analysis; the chapter 3 question is card `tune35`.

### 27 December 2026, second read (about 22:00 UTC, 2 pm Pacific): Apple's numbers ("appconnect logged in") and 516e10's chapter 2

- **One line:** 26 December 392 saw the game, 21 opened the page (54 per 1,000), 3 downloaded (7.7); 516e10 came back and went through
  chapter 2's door to day 9 (F36).
- **Apple, 20-26 December:** 2,116 saw, 153 page (72 per 1,000), 15 downloads (7.1), 5 redownloads; 13-19 December 1,064, 216 (203), 23 (22).
  The week had three release days (21, 24, 26 December: 567, 481 and 392 saw, nearly all Search), which bring many who only see the icon in a
  search; the page views fell in number too (153 against 216).
- **Unity Ads 27 December to 22:00 UTC:** 34 requests, 6 ads, $0.13 (12:00 1, 17:00 1, 19:00 1, 20:00 2, 21:00 1; all US but 17:00). The ad of
  21:00-22:00 has no event in the game's log.
- **The ad of 26 December 21:00-22:00 UTC is explained** (C4's open one): c174aa's ad as chapter 2 opened started 21:59:55 and was logged at
  its end, 22:00:48. Unity counts an ad at its start, the game at its end: compare hours with that in mind.
- **C9 clear:** 26 December 3 downloads, 3 new players. The owner's phone: no production events today.
- **F32, F35, F36** updated. The important notes stand on the Player data page from now on (`Docs/player-data/notes.json`, owner's ask).
- **For the game:** real players spend their stars before a chapter ends (33 of 36, 18 of 35), so at the always-paid chapter price
  (owner, 27 December) some will stand at the lock short of stars; the owner wants no limit in the star shop. Watch it.

### 27 December 2026, asked by the owner ("do a new analysis session"): 26 December (whole day) and 27 December so far

- **One line:** 26 December was a busy day (5 players, 3 new, 43 day ends, 17 ads, $0.27); the star lines of 2026.12.24 hold with both US
  players through chapter 1 (F35); the last three players to reach chapter 2 stopped at its door (F36).
- **Read:** 27 December, 18:50-19:02 UTC (10:50 am Pacific). Unity Analytics production (P2 from 12 December, P3, P5, X1 and X2 from 25
  December, C1-C7, C10, stars by version, 969729's whole history), development (the owner's play), Unity Ads (last 7 days Daily; 26-27
  December Hourly by Country and Placement, data to 18:00 UTC; put back), Event Manager. **App Store Connect was signed out:** no Apple
  numbers; asked for on the report's Next. This is also the day's noon job.
- **26 December, final (game, Unity Ads):** 3 new, all finished day 1, 2 reached day 4; Unity 115 requests, 17 ads, $0.27 (US 12 ads,
  Georgia 3, Vietnam 1, Malaysia 1). New against the read of the day before: c174aa's second visit, 21:54-22:05 UTC.
- **27 December to 19:00 UTC:** 2 players, 2 day ends, 8 requests, 2 ads, $0.06; no new player; nobody on 2026.12.25 in its first 21 hours.
- **c174aa** (iPhone 16 Pro Max): days 10 $38 of 48, 11 $43 of 50, 12 $53 of 50, chapter 2 day 1 $41 of 36, day 2 $22 of 45 (none); third oven
  240, flower pot 360; the ad at chapter 2's opening watched. In all 14 days, 19 tries, 9 buys for $1,930, 9 ads.
- **516e10** (iPhone 16 Pro): day 12 $39 of 50, third oven 240, then the app closed 7 s later, most likely on chapter 2's ad (Unity has one US between-days ad in that hour, the game none, and no other place has one there). In all 12 days, 13 tries, 10 buys for
  $1,890; $435 in hand at chapter 1's end by the tool's estimate (so short of the 500 coins the next release asks, had it opened chapter 2 early).
- **969729** (Saudi Arabia): 17:22-17:25 UTC, a treat video to the end, day 1 two stars ($26 of 34).
- **The owner** (TestFlight 2026.12.25 (1), development): 26 December 18:21-19:57 UTC days 1-5 (3, 2, 2, 3, 2), chapter 3 opened 19:57;
  23:34-23:38 chapter 2 day 1, two stars. Nothing in production.
- **Seven days (20-26 Dec) against the seven before (13-19 Dec):** new 17 against 19 (2 of the 17 had the game before); finished day 1 12 (71
  %) against 13 (68 %); day 2 7 against 9; reached day 4 7 against 4; back the next day 4 against 3; Unity requests 268 against 183, ads 48
  against 44, income $0.88 against $0.19 (Indonesia, 23 December: $0.42 of it). Per 1,000 when Apple is read.
- **The 19 ads of 26 and 27 December by place:** before days 4, 7, 10: 5 (2 to the end, 1 skipped, 2 closed with the app); as chapter 2
  opens: 2 (1, 0, 1); a day played again: 7 (4, 3, 0); chosen videos: 4 (3, 0, 1); 1 only Unity has.
- **Checks (26-27 December):** C1 clear (c174aa 7 chances, 516e10 1, 89e5b1 2, all shown; the chapter ads come on top). C2 clear (20 `notDue`,
  17 `betweenOff`, 2 `firstDay` are the rules). C3 `adProblem` 1, Georgia, known. **C4 flag:** 17 against 13 and 2 against 1, one ad of the
  five not explained (F29). C5 clear (0 minutes). C6 clear: the 36 hours restarted with 2026.12.25, due from 28 December 09:46 UTC. C7 clear
  (43 and 43, 2 and 2). C8 clear (0 invalid, no banner). C9 waits for Apple. C10: 1 of 5 launches on 2026.12.24, 516e10's of 26 December,
  known; 0 of 3 on 2026.12.23.
- **New:** F36, F37 (a logging fault, fixed in code). F29, F32, F35 grow. Player record updated (4 in detail, 7 others). No game change proposed.
- Card: `an1227` in the report's Analysis.

### 26 December 2026, asked by the owner ("do a analysis now"): 25 December (whole day) and 26 December so far, the first day of 2026.12.24

- **One line:** the star lines of 2026.12.24 work: 6 of 27 days ended with three stars (2026.12.23: 54 of 59), and both US players who
  started on it played on, to day 11 and to day 9 (F35). Both closed the app when the ad before day 10 came (F32).
- **Read:** 26 December, 20:10-20:30 UTC (12:10 pm Pacific). Unity Analytics production (per player and day, every event since 25 December
  20:00 UTC, P1, P2 from 12 December, P3, C1-C7, C10, stars by version, the phones in `newPlayer`), development (the owner's play), Unity Ads
  (19-25 December Daily; 26 December Hourly; put back to Last 7 days, Daily), Event Manager and Event Browser. **App Store Connect was signed
  out:** no Apple numbers (saw the game, page, downloads, redownloads, the page test); asked for on the report's Next.
- **25 December (final, game and Unity Ads):** 4 players, 2 new (Taiwan c64086 on 2026.12.09, US 516e10 on 2026.12.24), 7 day ends; Unity 5
  ads, 22 requests, $0.08.
- **26 December so far:** 5 players, 3 new, 38 day ends; the game logged 12 ads, Unity (to 16:00 UTC) 15, 103 requests, $0.24.
- **Players of 2026.12.24** (live 25 December 20:16 UTC): US 516e10 (iPhone 16 Pro, UTC-5): 25 December 21:50-21:59 days 1-4, 23:26 day 5,
  26 December 00:02-01:40 days 6-11, 06:32 day 11 again; stars 2, 2, 2, 2, 2, 1, 1, 1, 2, 2, 0 then 2; 9 buys; the ad before day 4 skipped, the one before day 7 watched to the end (corrected in the second read below).
  US c174aa (iPhone 16 Pro Max, UTC-5): 26 December 11:53-12:37, days 1-9; stars 3, 1, 2, 2, 1 then 2, 2 then 1, 2, 3, 3, 2 then 3, 3; 7 buys;
  7 ads ended in the log: 5 watched to the end, 2 skipped (corrected in the second read below). Vietnam 694588 (iPhone 13): 05:10-05:13, tutorial and day 1, three stars.
- **Other players:** Georgia 89e5b1 (2026.12.23, new, 00:21-00:58): tutorial and all 12 days of chapter 1, nine with three stars at once (corrected: days 4, 8 and 12 had two), days 4
  and 8 again for the third, day 12 two; StarLight, StarKitchen and 4 coin buys; 3 ads: a coin video watched, two replay ads skipped; stopped as chapter 1 ended. Malaysia 32078a
  (back after 19 November, 15:40-15:47): days 3-4, 6 buys. Not new or returning checked against Apple's redownloads (signed out): the two US
  phones differ (iPhone17,1 and iPhone17,2), earlier US players had both models.
- **Not counted:** the owner, TestFlight 2026.12.25 (1), 26 December 18:21-20:00 UTC, days 1-5 with 3, 2, 2, 3, 2 stars (25 December
  18:13-18:28, TestFlight 2026.12.24 (3), as read then). US 2d36a3: Apple's check of 2026.12.25 (26 December 02:02-02:05 UTC, five minutes
  after the submission); joins the devices left out.
- **Seven days (19-25 Dec) against the seven before (12-18 Dec), game and Unity Ads:** new players 16 against 19 (2 of the 16 had the game
  before); finished day 1 10 (63 %) against 13 (68 %); day 2 5 against 9; reached day 4 5 against 4; back the next day 4 against 3; Unity ads
  32 against 43; income $0.61 against $0.19. Per 1,000 who saw the game: when Apple is read.
- **The 15 ads of 26 December (Unity, to 16:00 UTC), by hour against the game's log:** before days 4, 7, 10: 5 (2 watched to the end, 1 skipped, 2 closed with the
  app); a day played again: 7 (4 to the end, 3 skipped); coin and treat videos: 3 (2 to the end, 1 closed with the app). `adSlot` "shown" and `adWatched`
  are both written when an ad ends, so an ad closed with the app leaves no event: Unity has one ad more than the game in 00:00-01:00 (516e10),
  05:00-06:00 (694588) and 12:00-13:00 (c174aa), each the hour that player closed the app.
- **Checks (25-26 December):** C1 clear (c174aa 7 of 7, 89e5b1 2 of 2, 516e10 2 of 2, e98f7c 1 of 1). C2 clear (no `offline`, `notStarted`,
  `loadFailed`; 20 `notDue`, 18 `betweenOff`, 1 `firstDay` are the rules). **C3:** `adProblem` 1, Georgia 89e5b1, a load that timed out after 30
  s; the next ad loaded. **C4 flag:** 26 December Unity 15 against 12 logged: the three ads closed with the app (above). 25 December 5 against
  3, as read on the 25th plus 516e10's ad of 21:58. C5 clear (longest delay 86 minutes, 516e10). C6 clear: 2026.12.23 last played 26 December
  15:45 UTC, the 36 hours of 2026.12.24 end 27 December 08:16 UTC. C7 clear (26 December 38 starts, 38 ends). **C8 flag:** `dayFinished` 1
  invalid, Malaysia 32078a, an event kept on the phone since November ("Event timestamp outside valid boundaries"); no banner; nothing to fix.
  C9 waits for Apple. **C10 flag:** 1 of 5 launches on 2026.12.24 (516e10, the ad before day 10); 2026.12.23 1 of 5 (France, 25 December, known).
- **Changed in the tools:** 2d36a3 joins the devices left out (`build_checks.py`, `checks.sql`, `Docs/analysis.md`).
- **New / grown:** F35 new; F32 grows (the ad before day 10). No game change proposed: two players.
- Card: `an1226` in the report's Analysis.
- **Second read, 20:33-20:40 UTC (12:33 pm Pacific), after the owner signed in to App Store Connect and asked for more detail** ("on the analysis, do it more
  in details", "how does the ab test go so far?"). Apple's timeseries (12-25 December, by source, country, iOS version), the page test's
  page, and every event of every player since 25 December again. No game event after 26 December 15:47 UTC.
  - **Apple, 12 to 25 December, a day:** saw 184, 171, 145, 151, 163, 149, 150, 135, 144, 568, 127, 147, 481, 257; page 36, 45, 31, 31, 28,
    32, 29, 20, 23, 19, 16, 23, 35, 16; downloads 2, 6, 4, 2, 2, 4, 3, 2, 1, 2, 3, 2, 3, 1; redownloads 1 on 21 December, 3 on 24 December;
    updates 11, 8, 4, 1, 1, 0, 2, 3, 4, 23, 29, 6, 26, 26; crashes 0.
  - **Seven days (19-25 Dec) against the seven before (12-18 Dec), real and per 1,000 who saw the game:** saw 1,859 against 1,113; page 152
    (82) against 232 (208); downloads 14 (7.5) against 23 (21); redownloads 4 against 0; new players 16 (8.6) against 19 (17); finished day 1
    10 (5.4) against 13 (12); reached day 4 5 (2.7) against 4 (3.6); back the next day 4 (2.2) against 3 (2.7); Unity ads 32 (17) against 43
    (39); income $0.61 ($0.33) against $0.19 ($0.17). 25 December: page 62 per 1,000, downloads 3.9, new players 7.8, ads 19, income $0.31.
  - **Page visits fell from about 33 a day (12-18 December) to about 22 (19-25 December), downloads from 3.3 to 2**, from 19 December on:
    before the page test (22 December) and before both releases. Cause not known; Christmas week is a guess. Compare again after New Year.
  - **C9 clear:** 14 downloads and 4 redownloads against 16 new players in the week.
  - **The page test, day 5 (to 25 December):** A 48 unique impressions, 3.00 %; B (sky icon) 35, 5.17 %, +72 %, confidence 0 %; C (red
    strip pictures) 30, 6.56 %, +119 %, confidence 0 %. One or two downloads an arm: no result. At about 25 people a day Apple's 90 % needs
    six weeks or more, if the difference is real.
  - **Stars on 2026.12.24, first tries apart from days played again:** first tries 21: three stars 4 (19 %), two 11 (52 %), one 5 (24 %),
    none 1 (5 %); played again 6: three 2, two 3, one 1.
  - **Tips against the line (three stars; two at 70 %, one at 55 %):** 516e10 days 1-11: $26 of 34, 30 of 36, 40 of 42, 35 of 46, 39 of
    48, 28, 29, 32, 38, 37 of 48, 26 of 50 (one star needed 27.5), again 36. c174aa days 1-9: $41 of 34, 24 of 36 (two stars needed 25.2),
    37 of 42, 35 of 46, 33 of 48 (two needed 33.6), 41, 53, 44, 55 of 48. 694588 day 1: $38 of 34.
  - **Buys:** 516e10 9 for $1,650 (coffee plates 160, small plant 180, kitchen rug 140, second oven 240, coffee machine 260, Yoga 130,
    candies 90 twice, flower pot 360). c174aa 7 for $1,330 (coffee machine 260, coffee plates 160, small plant 180, second oven 240, candies
    90, kitchen rug 140, kitchen rail 260). 89e5b1: night light (3 stars), kitchen upgrade (15 stars), second oven, coffee plates, coffee
    machine, Chef ($950). 32078a 6 for $1,430. e98f7c kitchen top 230 and rail 260.
  - **The 20 ads of 25 and 26 December, by place.** 2026.12.24 (three players): before day 4: 2 (1 to the end, 1 skipped); before day 7: 2
    (1, 1); before day 10: 2, both closed with the app (516e10 opened it again 3 seconds later and got no ad, the `firstDay` rule; c174aa
    has not come back); a day played again: 5 (4 to the end, 1 skipped), all c174aa; a chosen video: 1, closed with the app (694588).
    2026.12.23 (four players): a day played again: 4 (1 to the end, 2 skipped, 1 closed with the app); chosen videos: 4 (3 to the end, 1
    closed with the app).
  - **89e5b1's last event** is `adSlot` 13 `dayStart` `betweenOff`, 15 seconds after day 12: Play on chapter 2's first day, no `dayStarted`
    after it. Whether chapter 2's tutorial steps were seen was not read.
  - Card: `an1226`, rewritten player by player; the answers on the ads' places and the page test are Q&A cards `qaads`, `qaab`.
  - The day's noon job fired late, at 21:04 UTC, 25 minutes after this read: nothing read a third time; this entry is the day's analysis.
    2026.12.25 and the App Store event were both still WAITING_FOR_REVIEW then.

### 25 December 2026, noon job (read 20:59-21:01 UTC): nothing new since the two reads of the morning

- **Read:** Unity Analytics production (per day, per player, per version, C2-C7 and C10; C1 not run again, no new ad chance since the morning), Event Manager, Unity Ads (last updated 17:00 UTC),
  Apple (newest day still 24 December), the product page test. All signed in.
- **Players:** the last event of any player is still TW c64086, 16:33 UTC. 25 December so far: 1 new, 3 players, 2 day ends (both three stars),
  2 ads. Nobody has opened 2026.12.24, live since 20:16 UTC. The save migration has still one case, France e98f7c, fine.
- **Store and test:** unchanged. A 35 unique impressions 3.99 %, B 28 5.95 % (confidence 0.3 %), C 19 10.84 % (0.5 %): "Collecting Data".
  Unity Ads 18-24 December: 27 impressions, $0.53, as in the morning.
- **Checks:** no new flag. C1 to C4 and C10 as in the entries below; C5, C7, C8 clear (0 invalid events in the last 24 hours); C6 clear, the 36 hours of
  2026.12.24 end on 27 December 08:16 UTC. C9 waits for Apple's 25 December.
- **Next:** the first players of 2026.12.24 on 26 December; its first full UTC day is 26 December, read on the 27th.

### 25 December 2026, second read: 24 and 25 December player by player, asked by the owner ("redo the analysis more carefully about yesterday and today, player by player")

- **One line:** four first-time players in two days, all four finished day 1 with three stars and stopped there; the two who
  played on, both in the US, had had the game before.
- **Corrects the first read below:** "5 new players on 24 December, all finished day 1" were 3 first-time players (VN, PH, SA) and 2
  returning ones (US d3b223, 3ccc94). The first read took "two reached day 4" as a good sign; no first-time player did.
- **Read:** 25 December, 18:35-18:45 UTC: every event of every player of the two days, the phones (`clientDevice`), Apple's
  redownloads by country and iOS version since 28 October, first-time downloads by country since 8 December.
- **First-time players:** VN eac379 (24 December 18:14-18:18 UTC, closed 92 s after the day), PH 978ff5 (19:34-19:36, 2026.12.17,
  nothing after the day's end), SA 394876 (20:58-21:00, closed 2 s after), TW c64086 (25 December 16:15-16:33, 2026.12.09,
  closed 9 s after; probably Apple's one Taiwanese download of 9 December, opened 16 days later). Nobody bought anything.
  Georgia's download has not been opened.
- **Returning:** d3b223 is almost certainly 03f864 (31 October), 2131ab (21-22 November) and a40c24 (2-3 December): `iPhone13,2` on
  iOS 26.7.x each time, nearly all three stars, the whole game in a day or two; Apple counts a US redownload on iOS 26.7 on 21
  November, 2 December and 24 December, the first days of the last three ids. 3ccc94 is likely 444ae2 (13 December):
  `iPhone17,3`, iOS 27.2.1, a US redownload on iOS 27.2 on 24 December.
- **The third US redownload of 24 December** (iOS 27.2) is very likely the owner's phone: on TestFlight until 23 December 21:06
  Pacific, on the store copy from 24 December 08:32.
- **The owner's play (Pacific; not counted):** 23 December 08:39-21:06 TestFlight (days 25, 26, 1, 2), 24 December 08:32-10:13 store
  copy (days 1-7, 25), 25 December 10:13-10:28 TestFlight 2026.12.24 (3) (days 26, 27, 28 with 3, 3, 2 stars).
- **After day 1, first-time players since 27 November** (left-out ids and the three returning ids of the US players away): 60
  finished day 1; 27 never started day 2; 18 of them have no event later than 15 seconds after the day's end. Bought
  something between day 1 and day 2: 16 of 18 went on; bought nothing: 17 of 42. By newest version: 2026.11.24 6 of 15 went
  on, 2026.11.30 7 of 14, 2026.12.07 3 of 6, 2026.12.09 15 of 20, 2026.12.17 1 of 2, 2026.12.23 1 of 3.
- **Seven days without the two returning players:** finished day 1 7 of 14 new players (4.0 per 1,000), day 2 2 (1.1); 11-17
  December 13 (10) and 9 (7.1), not checked for returning players. Too few to call a change.
- **The 12 ads, matched:** Restart 6 (d3b223 4, 3ccc94 1, e98f7c 1): 1 watched, 4 closed with the app, 1 without any event after it (likely
  closed). Chosen videos 3 (3ccc94 2 watched, e98f7c 1 closed with the app). The owner 1, skipped. Not matched 2: Indonesia
  24 December 04:00-05:00 UTC, US 17:00-18:00 UTC.
- **Proposed:** day 1's end card shows what comes next (`an.1225.day1`), no ad on Restart (`an.1225.restart` / `.keep`).
- Card: `an1225`, rewritten.

### 25 December 2026: 24 December (whole day) and 25 December so far, asked by the owner ("do a new analysis for data yesterday and today")

*First read; the second read above corrects who is new.*

- **One line:** the release day brought 481 people who saw the game, 35 on the page, 3 downloads and 3 returning players; all 5 new
  players finished day 1. On 2026.12.23, 5 of 6 Restart ads ended with the player leaving the app (F32).
- **Read:** 25 December, 18:13-18:21 UTC (10:13 am Pacific). Apple (timeseries API, 10-24 December, by source, country and iOS version; the
  test's page), Unity Analytics production (P1, P2, P3, P5, day ends by stars, every event of the players of both days, checks), Unity Ads
  (18-24 December Daily; 24-25 December Hourly by Country), Event Manager. All signed in. Apple has no 25 December yet.
- **24 December against the release day before (21 December) and a usual day (18-24 December), real and per 1,000 who saw the game:** saw 481
  against 568 and 250; page 35 (73) against 19 (33) and 24 (94); downloads 3 (6.2) against 2 (3.5) and 2.3 (9.1); new players 5 (10)
  against 4 (7.0) and 2.3 (9.1); finished day 1 5 (10) against 1 (1.8) and 1.3 (5.1); Unity ads 8 (17) against 2 (3.5) and 3.9 (15);
  income $0.05 ($0.10) against $0.016 ($0.03) and $0.08 ($0.30). Redownloads 3 (US), updates 26, crashes 0. 24 December is a mixed day
  (2026.12.17 until 14:45 UTC).
- **Seven days (18-24 Dec) against the seven before (11-17 Dec), real and per 1,000:** saw 1,751 against 1,266; page 165 (94) against 248
  (196); downloads 16 (9.1) against 24 (19); new players 16 (9.1) against 21 (17); finished day 1 9, 56 % (5.1) against 13, 62 % (10);
  reached day 4 4 (2.3) against 4 (3.2); back the next day 3 (1.7) against 3 (2.4); Unity ads 27 (15) against 44 (35); income $0.53
  ($0.30) against $0.19 ($0.15), $0.42 of it one player on 23 December (F30). Without the two release days: page 158, downloads 16 per 1,000.
- **2026.12.23, first 27 hours:** 4 new players, all finished day 1; 2 (both US) reached day 4. 43 days ended, all with three stars; none
  with fewer. US d3b223: days 1-37, then left day 38 on the Restart ad. US 3ccc94: days 1-3 on the 24th, back on the 25th, left day 4 on
  the Restart ad. Vietnam eac379 and Saudi Arabia 394876: day 1. **First save moved** (France e98f7c, from 2026.12.17): fine (section 5).
  Older versions: Philippines 978ff5 (2026.12.17, day 1), Taiwan c64086 (new on 2026.12.09, day 1), Indonesia 3222db (opened only).
- **The same days on the lines of 2026.12.24** (tips = `dayEarnings` less the day's $200): 42 of 43 days would still have three stars; 3ccc94's
  day 2 two ($30, the line $36). d3b223 all 37 (F31). Days end without a star only for slower players than these.
- **Product page test:** running, day 4. A 35 unique impressions, 3.99 %; B 28, 5.95 %, confidence 0.3 %; C 19, 10.84 %, confidence 0.5 %.
  "Collecting Data": not meaningful. A shows the new pictures and video, B the old ones. Nothing started, stopped or changed.
- **2026.12.24:** `WAITING_FOR_REVIEW` at 18:20 UTC, 19 hours after the submission.
- **Checks (24-25 December):** **C1 flag:** d3b223, 18 chances, 0 seen to the end (4 closed, 14 not started). **C2 flag:** 14 `notStarted`, all
  d3b223, over since 21:51 UTC (F33); 52 `betweenOff` are the release's own rule. **C3 flag:** `adProblem` 2, both d3b223; 15 starts, one try each.
  **C4 flag:** 24 December Unity 8 against 2 logged: 4 fit d3b223's Restart ads, 2 not explained (as read on the 24th). 25 December 4 against 2:
  one fits 3ccc94's Restart ad; the other is France 13:00-14:00, where e98f7c closed the app 13:16:00 and opened it again 4 s later, before any
  day (so an ad of their own choice). C5 clear. C6 clear (2026.12.17 last played 24 December 19:36; 2026.12.09 inside the 36 hours). C7 clear.
  C8 clear, all 30 events (Invalid Events 0). C9 clear (16 downloads and 4 redownloads against 16 new players in seven days; Georgia's download
  was not opened). **C10 flag:** 4 of 13 launches on 2026.12.23: d3b223 three, e98f7c one.
- **Changed in the tools:** e8ab9e joins the devices left out (`checks.sql`, `build_checks.py`, `Docs/analysis.md`).
- **New / closed:** F34 new; F32 grows, proposal on the report; F33 closed.
- Card: `an1225` in the report's Analysis.

### 24 December 2026: daily analysis (23 December; 24 December so far, the release day of 2026.12.23)

- **One line:** 23 December was a usual store day (146 saw the game, 23 opened the page, 2 downloaded) with the best ad
  income so far ($0.42, final). 24 December, the first hours of 2026.12.23: 3 new players, all finished day 1; one US
  player played 37 of the 39 days in three hours with three stars on every one (F31).
- **Read:** 24 December, 20:38-20:45 UTC. Apple (timeseries API, 9-23 December, by source; the test's analytics page),
  Unity Analytics production (P1, P2 from 9 December, P3, P5, checks C1-C7 and C10 from 23 December, every event of 24
  December by device), Unity Ads (Last 7 days, Daily; Today, Hourly by Country), Event Manager. All signed in.
- **23 December against a usual day (17-23 December), real and per 1,000 who saw the game:** saw 146 against 203; page 23
  (158) against 23 (114); downloads 2 (14) against 2.4 (12); new players 1 (6.8) against 1.9 (9.2); finished day 1 1
  (6.8) against 0.9 (4.2); Unity ads 11 (75) against 3.1 (16); income $0.42 ($2.88) against $0.07 ($0.35). Without the
  release day (21 December) a usual day has 142 saw, 24 page (168 per 1,000), 2.5 downloads (18). Sources: Search 97 saw,
  Browse 55; page views Browse 22, Search 1; downloads Search 2. Crashes 0 on every day of 9-23 December.
- **Seven days (17-23 Dec) against the seven before (10-16 Dec), real and per 1,000:** saw 1,419 against 1,482; page 162
  (114) against 269 (182); downloads 17 (12) against 22 (15); new players 13 (9.2) against 20 (13); finished day 1 6,
  46 % (4.2) against 12, 60 % (8.1); reached day 4 3 (2.1) against 3 (2.0); back the next day 2 (1.4) against 3 (2.0);
  Unity ads 22 (16) against 49 (33); income $0.50 ($0.35) against $0.18 ($0.12). Without 21 December (568 saw, 19 opened
  the page): page 168, downloads 18 per 1,000: near the week before.
- **Asked by the owner, 24 December 21:30 UTC: "are you sure there is no time/day mismatch"** ($0.42 against the 37 days). Read again:
  none. Unity Ads by hour and country: 23 December all 11 impressions and $0.42 in 15:00-16:00 UTC, Indonesia; 24 December to 20:00 UTC
  US 17:00-18:00 one ($0.002), 18:00-19:00 four ($0.022), Indonesia 04:00-05:00 one ($0.014). Game: 3222db (ID, 2026.12.17)
  23 December 15:01-15:52, d3b223 (US, 2026.12.23) 24 December 17:22-20:30; phone time and `collectInsertedTimestamp` equal to the minute.
  New since the read: Saudi Arabia 394876 (2026.12.23), 20:58-21:00 UTC, day 1. Lesson: two players on two days never in one headline.
- **2026.12.23, first six hours (24 December 14:45-20:45 UTC):** US d3b223 (above, F31, F32, F33); Vietnam eac379:
  tutorial and day 1, three stars, 4 minutes. Philippines 978ff5 (first launch 19:34 UTC) still got 2026.12.17
  (tutorial, day 1, three stars). Indonesia 3222db opened 2026.12.17 for a moment (04:40 UTC). 39 days ended: all three
  stars; **none without a star**, on 23 December none either (6 with three, 3 with two).
- **Save from 2026.12.17 to 2026.12.23:** no player has made the step yet; nothing to read.
- **The owner's phone (85d598, the store version, 16:32-18:13 UTC; left out of every count):** 8 days: 1-3, 7 and 25
  three stars, 4-6 two stars; 1 ad (day 4 again). Tips $45, 45, 53, 42, 45, 33, 44; chapter 3 day 1 $75. Useful for the
  star lines, with d3b223's (F31): the live version's Grandma and Businessman still tip more than the next release's.
- **Product page test:** running, day 3. A 9 unique impressions, 18.60 %; B 6, 35.06 %, confidence 10.5 %; C 9, 18.60 %,
  confidence 2.2 %. "Collecting Data". Not meaningful. From 24 December the pages mix two versions: A has the new pictures
  and video, B still the old ones. Nothing started, stopped or changed.
- **Checks (23-24 December):** **C1 flag:** d3b223 17 chances, 0 seen to the end (F32, F33); 3222db 5 and 6. **C2 flag:**
  14 `notStarted` on Restart, all d3b223 (F33); 43 `betweenOff` are the release's own rule (no ad before a new day). **C3
  flag:** `adProblem` 2, both d3b223; `adsStarted` 10, one try each. **C4 flag:** 24 December Unity 6 against 1 logged:
  3 fit the Restart ads closed with the app (F32), 2 not explained (US 17:00-18:00, d3b223 closed the app 17:36;
  Indonesia 04:40, open for less than a minute), the F29 pattern. 23 December 11 against 8, as read then. C5 clear. C6
  clear: 2026.12.17 was last played 19:36 UTC, inside the 36 hours. C7 clear (24 December 56 starts, 39 ends, 17
  `dayLeft`). C8 clear for the first 13 of 30 events (Invalid Events 0, no banner; adProblem, adSlot, adsStarted,
  adWatched and the day events among them); the rest of the list was not read. C9 clear (17 downloads and 1 redownload
  against 13 new players in seven days). **C10 flag:** 3 of 7 launches on 2026.12.23, all d3b223 (F32); 2026.12.17 0 of 5.
- **Changed in the tools:** `checks.sql` C1 knows the ad rules of 2026.12.23 (replays and Restart) and of the next
  release (also before days 4, 7, 10, 13 of a chapter); 22aefd and fe6f72 join the devices left out.
- **New / closed:** F31, F32, F33 new; F30 closed.
- Card: `an1224` in the report's Analysis; yesterday's card is in `Docs/history/report_analysis_2026-12-23.html`.

### 23 December 2026, noon: daily analysis, second read (22 December complete with Apple; 23 December so far)

- **One line:** 22 December was the quietest store day in the day table: 127 saw the game and 16 opened the page (126
  per 1,000), but 3 downloaded (24 per 1,000; a usual day has 2.4). The release-day Search spike was gone after one day
  (F27 closed). 23 December: nothing new since the morning. Indonesia 3222db has not come back, nobody else played,
  and Unity's $0.42 is unchanged.
- **Read:** 23 December, 20:42-20:55 UTC (about 12:45 pm Pacific). Apple by the main session at 20:50 UTC (timeseries
  API, Unique Devices, 14-22 December; 23 December not out). Unity Analytics production (P1 from 8 December, P5 and
  the day ends with stars from 22 December, every device of 22-23 December, checks C1-C7 and C10 from 23 December, the
  ad split per ad from 27 November, chosen ads by version). Nothing changed since 17:40 UTC, so P2, P3 and P4 were not
  run again. Unity Monetization (Last 7 days Daily; Today Hourly by Country and Placement; put back to Last 7 days,
  Daily, no extra dimension, line chart). Event Manager. Unity signed in.
- **Store (Apple), 22 Dec:** 127 saw, 16 opened the page, 3 first-time downloads, 0 redownloads, 0 crashes. Sources:
  saw Search 88, Browse 47; page views Browse 14, Search 2; downloads Browse 1, Search 1, Unavailable 1. 21 December
  now reads 568 saw (567 on 22 December); 14-20 December as in the table. Crashes 0 on every day of 14-22 December.
- **22 Dec against a usual day (16-22 Dec, 205 saw a day), real and per 1,000:** page 16 (126) against 24 (116);
  downloads 3 (24) against 2.4 (12); new players 2 (16) against 2 (9.7); finished day 1 0 against 0.9 (4.2); Unity ads 5
  (39) against 1.9 (9.1); income $0.038 ($0.30) against $0.012 ($0.06). The usual day holds the release day; without it
  145 saw a day, 171 per 1,000 opened the page, 17 downloaded.
- **Product page test "Icon and pictures, Dec 2026":** running since 22 December 10:43 am Pacific (it started itself on
  approval; the API still says `APPROVED` with that `startDate`, Apple's analytics page says Running; the morning
  entries were wrong to call it "not started"). Table at 20:55 UTC: A (original) 0 unique impressions, 0.00 %; B (sky
  icon) 0, 0.00 %, improvement 0.00 %, confidence 0 %, "Collecting Data"; C (red strip pictures) 0, 0.00 %, 0 %,
  "Collecting Data". Apple's analytics run a day or two behind: **not meaningful, nothing to read yet.** The normal
  metrics show only "Default Product Page" for 21-22 December. Nothing started, stopped or changed by this analysis.
- **Game, 22 Dec:** as read in the morning (3 players on 2026.12.17: France e98f7c days 2-5, Ukraine 768c1e opened
  under a second, Vietnam 2a8855 left at tutorial step 5). 5 day ends, all three stars.
- **23 December so far (to 20:48 UTC):** 1 player, Indonesia 3222db, 15:01-15:52 UTC; no event of any device after
  15:52 UTC. P1: 1 new, 3 launches, 10 day starts, 9 day ends, 6 between-days ads, 2 chosen. Day ends by stars: 3 with
  2 stars (days 2, 3, 6), 6 with 3 stars; **none with 0 stars** (22 December: 5 of 5 three stars).
- **Unity Ads:** 23 December $0.42, 40 requests, 11 ads, $38.08 per 1,000, all Indonesia, all 15:00-16:00 UTC
  (between-days 9, $0.36; coin videos 2, $0.05): **the same as at 17:10 UTC, neither cut nor grown**; the page still
  says data to 16:00 UTC. 16-22 December 69 requests, 13 ads, $0.08, $6.49 per 1,000, unchanged.
- **Seven days (16-22 Dec) against the seven before (9-15 Dec), real and per 1,000:** saw 1,436 against 1,610; page 167
  (116) against 300 (186); downloads 17 (12) against 29 (18); new players 14 (9.7) against 27 (17); finished day 1 6,
  43 % (4.2) against 17, 63 % (11); reached day 4 3 (2.1) against 2 (1.2); came back the next day 1 (0.7) against 5
  (3.1); Unity ads 13 (9.1) against 50 (31); income $0.084 ($0.06) against $0.20 ($0.13). Without the release day
  (868 saw in six days): page 148 (171), downloads 15 (17): level per visitor with the week before. Apple shows the
  game to fewer people (145 a day against 230), and fewer of the new players finished day 1.
- **Version table:** unchanged. 2026.12.17 5 new (2 opened only, 2 in the tutorial, 1 finished days 1-6); 2026.12.09
  26 new, 16 finished day 1.
- **Between-days ads and replay ads (3.5, F28):** since 2026.12.07 33 between-days ads watched to the end (27 on 22
  December; the 6 more are 3222db): 11 before a new day (33 %), 20 before a replay of a finished day (61 %), 2 before
  a retry (6 %); 6 players. 2026.12.17 alone: 9, of which 5 before a new day and 4 with a replay, 3 of these on the
  Restart button. Chosen ads apart: 20 (14 coin videos, 6 daily treats). Ads on replays only would drop a third of
  the between-days ads.
- **Checks (23 December to 20:48 UTC; all as in the morning):** C1 clear (3222db: 5 chances, 6 shown). C2 clear: 4
  shown `dayStart`, 2 `restart`, 2 `shop`, 3 `earlyDay`, 2 `firstDay`; nothing lost. C3 clear: `adsStarted` 3, one try
  each; no `adProblem`. **C4 flag, unchanged:** Unity 11 ads, the game 8 started and 8 ended (Indonesia): 3 more,
  outside the 2 allowed; an ad closed by quitting leaves no event (F29), the two app closes fit at most part; not
  explained. 22 December 5 against 4 (inside 2). C5 clear (no late day). C6 clear (only 2026.12.17). C7 clear (10
  starts, 9 ends: day 4 cut by the close). C8 clear: no banner, Invalid Events 0 for all 25 events. **C9 clear, now
  with Apple:** 16-22 December 17 first-time downloads and 1 redownload against 14 `newPlayer` (and UK 2bc9bd without
  one); 22 December 3 against 2. C10 clear (0 of 3 launches).
- **Closed / updated:** F27 closed (one day only). F30, F29, F28, F22 updated. Section 2 and the icon question in
  section 5 corrected: the test runs. Apple counts 0 crashes on 22 December (the closed crash question).
- Card: `an1223c`, written to the job's tmp folder (`an1223c_card.html`) for the main session to put in the report's
  Analysis.

### 23 December 2026, 9:40 am Pacific: today so far (23 December, PARTIAL day), asked by the owner ("why is it so high")

- **One line:** the number that is high is Unity's ad income: $0.42 by 16:00 UTC, more than any whole day since at least
  27 November, where the record's day tables start (best before: $0.092 on 4 December) and about 35 times a usual day of 16-22 December ($0.012). It is one new
  player in Indonesia, and Unity paid about 50 times its usual Indonesian price per ad. Nothing is broken; expect
  cents again (F30).
- **Day boundaries:** UTC. Unity Ads' "today" = 23 December 00:00-16:00 UTC (22 December 4 pm to 23 December 8 am
  Pacific; "Data was last updated today at 16:00 UTC. Reports are based on UTC."). Unity Analytics read to about
  17:40 UTC. Apple's 23 December began 22 December 4 pm Pacific; **not read** (App Store Connect signed out; the API
  key has no analytics).
- **Read:** 23 December 17:10-17:50 UTC. Unity Monetization (9-23 Dec Daily; Today Hourly by Placement and Country;
  9-15 and 16-22 Dec by Placement and Country without time grouping; the saved view checked unchanged afterwards),
  Unity Analytics production (P1 from 9 December, P5, P6, checks C1-C7 and C10 from 23 December), development
  (devices since 22 December), Event Manager (last 24 hours), `asc_ppo.py status` (read only).
- **Unity Ads, today so far:** 40 requests, 11 ads, $0.42, $38.08 per 1,000 ads. Usual day 16-22 Dec: 9.9 requests,
  1.9 ads, $0.012, $6.49 per 1,000. 9-15 Dec: 30.9, 7.1, $0.029, $4.08. Ads are 6 and 1.5 times a usual day; the
  price per ad is 6 and 9 times. All 11 are Indonesia, all in 15:00-16:00 UTC: between-days ads 9 ($0.36, $40.51 per
  1,000), coin videos 2 ($0.05, $27.15); Indonesia paid $0.81 and $0.78 per 1,000 on 9-15 December. At that price the
  11 ads make about $0.01. Table by placement and country in 3.5.
- **Who:** one production player all day, Indonesia 3222db (new, 2026.12.17, 15:01-15:52 UTC): tutorial and days
  1-6, days 2, 3 and 6 played again; 6 between-days ads (4 before a day, 2 on Restart), 2 coin videos in the shop
  (no daily treat video), 7 buys; 3 launches (closed the app 15:23:08 during day 4 and 15:31:42 after day 6). A
  real person at a human pace (not Apple's review, which stops at tutorial step 3; not the owner).
- **The owner's testing this morning:** the owner's iPhone 85d598 (TestFlight 2026.12.22) sent 32 events to the
  development environment, 23 December 01:50-16:52 UTC, 3 days started, 0 ads; the editor 4cc8b6 also development.
  TestFlight shows no between-days ad and test ads only; Unity Ads has no US ad today. None of it is in the $0.42.
- **Ruled out:** a logging loop or a new build (one version, 2026.12.17, live since 21 December; no event repeats; the
  game logged 8 ads, Unity 11); a store change (the product page test is `APPROVED`, not started; no release); many
  players (1). **Likely cause (medium):** Unity's auction pays more for an ad that is clicked or that leads to an
  install, and most advertisers pay only per install; at 11 ads one such ad, or one advertiser bidding high for this
  phone in the year-end season, makes the day. Both ad types were high, which fits a high bid better than a single
  install. The dashboard cannot show one ad's price, so which one stays open.
- **Is it final:** Unity calls it "Est. Revenue". Earlier days have not changed between reads (21 Dec $0.016, 22 Dec
  $0.038, 9-15 Dec $0.20, all the same today), so a big cut is not expected; it can still grow if the player comes
  back today. The 24 December report reads 23 December again as a full day.
- **Game, 9-23 December:** P1 unchanged for 9-22 December; 23 December so far 1 player, 1 new, 3 launches, 10 day
  starts, 9 day ends, 6 between-days ads and 2 chosen ads.
- **Checks (23 December to about 17:40 UTC):** C1 clear. C2 clear: 4 shown before a day, 2 on Restart, 2 coin videos,
  3 `earlyDay` (days 1-3), 2 `firstDay` (after reopening). C3 clear: `adsStarted` 3, one try each, no `adProblem`.
  **C4 flag:** Unity 11 ads, the game 8 started and 8 ended (Indonesia): 3 more, outside the 2 allowed. An ad closed
  by quitting leaves no event (F29); the two app closes fit at most part of it; not explained. C5 clear (longest lag
  2 minutes). C6 clear (only 2026.12.17). C7 clear (10 starts, 9 ends: day 4 cut by the close). C8 clear (no banner;
  Invalid Events 0 for every event in the last 24 hours). C9 not checked (Apple not read; 1 `newPlayer`). C10 clear
  (0 of 3 launches).
- **New:** F30. F29 updated (3 more at Unity). Question added in section 5.
- Card: written for the main session to put in the report's Analysis (not published from here).

### 23 December 2026: daily analysis (22 December)

- **One line:** a quiet day in the game, and Apple's numbers are missing: App Store Connect was signed out, so the
  funnel and the follow-up of the release-day spike (F27) wait for the owner's login. The game: 3 players, 2 new,
  none finished day 1; the French player of 21 December came back and played days 2-5. Unity 5 ads, $0.038 (usual
  day of 16-22 Dec: 1.9 and $0.012). No day ended without a star (5 on 22 December, 9 on 23 December so far).
- **Read:** 23 December, 16:20-16:47 UTC (8:47 am Pacific). Unity Analytics (P1, P2, P4 from 8 December, P3 from 27
  November, P5, P6 and the checks from 22 December, the day ends with their stars, and a query pairing each ad's
  start and end), Unity Monetization (Last 7 days, Daily, data to 16:00 UTC; Country ticked for 22 December, then
  unticked, view back to the chart), Event Manager (last 24 hours). Product page test: `asc_ppo.py status` (read
  only). **App Store Connect signed out** (login page): no Apple numbers for 22 December, 15-21 not read again, no
  crash count. The API key has no analytics and no crash counts (diagnostic signatures give only hangs, launches
  and disk writes).
- **Store (Apple), 22 Dec:** not read. Missing: saw the game, opened the page, downloads, redownloads, crashes,
  sources; also whether Apple revised 15-21 December.
- **Product page test:** `APPROVED` (was `IN_REVIEW` on 22 December). Not started; Apple's `startDate` field reads 22
  December 10:43 am Pacific, end date 22 March 2027, 66 % of visitors to B and C. No test numbers. Not started or
  changed by this analysis: starting it needs the owner's yes in chat.
- **Game, 22 Dec (3 players, all 2026.12.17):** Ukraine 768c1e (new, opened under a second, 12:04 UTC), France e98f7c
  (back: days 2 to 5 and day 5 again, all three stars, 7 buys; a treat video, 3 between-days ads), Vietnam 2a8855
  (new, left at tutorial step 5 after 2 minutes, 14:49 UTC).
- **23 December so far (to 16:45 UTC; not in the period):** 1 player, Indonesia 3222db (new, 2026.12.17, 15:01-15:52
  UTC): tutorial and days 1 to 6 in 50 minutes; days 2, 3 and 6 played again after 2 stars, then 3 stars; 6
  between-days ads (2 on restarts, 1 before replaying day 3 92 seconds after the restart ad, 3 before days 4-6), 2
  coin videos, all watched; 7 buys; closed the app during day 4 (`gameEnded`, back 27 s later, no ad involved) and
  after day 6 (back 18 minutes later, `firstDay` skipped the ad).
- **Seven days (16-22 Dec) against the seven before (9-15 Dec), game and Unity Ads:** new players 14 against 27;
  finished day 1 6 (43 %) against 17 (63 %); day 2 4 against 10; day 3 3 against 6; reached day 4 3 against 2; came
  back the next day 1 against 5; Unity ads 13 against 50, income $0.084 against $0.20, requests 69 against about 216.
  Apple, six days each without 22 December: 16-21 Dec 1,308 saw, 151 opened the page (115 per 1,000), 14 downloaded
  (11); 9-14 Dec 1,459, 269 (184), 27 (19). Without the 21 December release day 16-20 Dec has 178 and 16 per 1,000:
  the store per visitor is level, the game had half the new players and fewer finished day 1 (6 of 14 at small
  numbers). Per 1,000 for 16-22 needs Apple's 22 December.
- **Version table:** 2026.12.09 unchanged (26 new, 16 finished day 1). 2026.12.17 5 new: 2 opened only, 2 in the
  tutorial, 1 finished days 1-6 (Indonesia, 23 December). UK 2bc9bd still not counted (no `newPlayer`).
- **Checks (22 December and 23 December to 16:45 UTC):** C1 clear (no player under half). C2 clear: 2026.12.17 6
  `earlyDay` (FR days 2, 2, 3; ID days 1-3), 2 `firstDay` (ID after reopening), 12 shown (6 `dayStart`, 3 `restart`,
  2 `shop`, 1 `treats`); nothing lost. C3 clear: no `adProblem`; `adsStarted` 6 times, 3 players, one try each;
  Ukraine 768c1e has none, open under a second. C4: 22 Dec Unity 5 ads (France), the game 4 started and 4 ended:
  inside 2; the one more fits an ad closed by quitting (below). 16-21 December Unity unchanged. C5 clear. C6 clear:
  only 2026.12.17 played (4 players, all online); no 2026.12.09 player after its update card came due (22 December
  23:31 UTC). C7 clear (22 Dec 6 starts, 5 ends: e98f7c started day 2 twice; 23 Dec 10 and 9: 3222db's day 4 cut by
  closing the app). C8 clear (no banner; Invalid Events 0 for every event). C9: 22 Dec 2 `newPlayer`, Apple's
  downloads not read; 16-21 Dec 14 downloads, 12 new players: clear. **C10:** 1 of 7 launches on 2026.12.17, the
  same case as yesterday (France e98f7c, 22 Dec 13:13). **Answered:** the event before the reopen is `gameEnded`,
  which Unity's SDK sends only when the app quits in order (`Application.quitting`), never on a crash: the player
  closed the app 8 seconds after the treat video. Not a crash. 23 December: no reopen within 10 seconds.
- **New (F29):** on 2026.12.17 every ad's `adSlot` shown carries the same second as its `adWatched` (12 of 12). iOS
  pauses the game while an ad is on screen, so Unity Ads' "show started" reaches the game when the ad ends. An ad
  closed by quitting leaves no event on any version; Unity's 5 against 4 on 22 December may be one (France quit at
  13:13:53, 8 s after a treat video). Not a game bug; written up, no code change.
- Card: `an1223`, written to the job's tmp folder for the main session to put in the report's Analysis.

### 22 December 2026: daily analysis (21 December, the release day of 2026.12.17)

- **One line:** the release day brought Apple's usual spike of impressions (567 saw the game against 148 on a usual
  day), all from Search, but almost nobody opened the page: 19 (34 per 1,000, usual 187), 2 downloaded (3.5, usual
  17) (F27). The game: 7 players, 5 new, 1 finished day 1 (that one played on to day 5 the next day); Unity 2 ads,
  $0.016 (usual 4.3 and $0.016). No day ended without a star (9 days ended on 21-22 December, all 2 or 3 stars).
- **Read:** 22 December, 18:10-18:28 UTC. App Store Connect (timeseries API of the Analytics page, in a new tab),
  Unity Analytics (P1, P2, P4 from 8 December, P3 from 27 November, P5, P6 and the checks from 21 December, plus a
  query for the ad split, 3.5), Unity Monetization (Last 7 days, Daily; data to 15:00 UTC; Country and Ad Format
  ticked for the read of 21 December, then unticked), Event Manager (last 24 hours). Product page test:
  `asc_ppo.py status` (read only). All signed in. 22 December is not a full day; its players are listed apart.
- **Store (Apple, Unique Devices), 21 Dec:** 567 saw, 19 opened the page, 2 downloaded, 1 redownload, crashes 0.
  Sources: Search 531 saw (88, 102, 78, 102 on 17-20 Dec), Browse 40 (58 a day); page views Browse 13, Search 6;
  downloads Browse 1, Search 1. 8-20 December read again: unchanged.
- **Product page test:** `IN_REVIEW` (sent 21 December 12:59 pm Pacific; A the page as now, B sky icon, C red strip
  pictures and video; 66 % of visitors to B and C). Not running: no test numbers. Not started or changed by this
  analysis.
- **Game, 21 Dec (7 players):** US c70766 (first launch of 26.10.26, left at tutorial step 3), Singapore 3cb965 (new,
  2026.12.09, 3 seconds), Malaysia b18720 (back, 2026.12.09, days 1-2, 1 buy), Ireland 22aefd (2026.12.17, 12
  seconds, likely Apple's reviewer), UK 2bc9bd (2026.12.17, tutorial and day 1 with three stars, no `newPlayer`),
  India a8e51e (new, 2026.12.17, tutorial step 16, no day), France e98f7c (new, 2026.12.09, day 1, 2 buys; opened
  again at 19:15 and 19:35 without playing).
- **22 December so far (to 18:20 UTC; not in the period):** 3 players. France e98f7c came back on 2026.12.17, the
  first player to update: days 2 to 5 in 17 minutes, day 5 played again, all three stars, 7 buys; ads: a daily treat
  video, then `earlyDay` on days 2, 2 and 3, shown before days 4 and 5, shown on the restart of day 5 (4 ads, all
  watched to the end). Ukraine 768c1e (new, opened about a second), Vietnam 2a8855 (new, tutorial step 5 at the read).
- **Seven days (15-21 Dec, with the release day) against the seven before (8-14 Dec, with the 8 December release
  day):** saw 1,459 against 2,075; page 182 (125 per 1,000) against 340 (164); downloads 16 (11) against 33 (16); new
  players 14 (9.6) against 33 (16); finished day 1 8 (57 %; 5.5) against 20 (61 %; 9.6); reached day 4 5 (3.4)
  against 1 (0.5); came back the next day 2 (1.4) against 4 (1.9); Unity ads 30 (21) against 31 (15), income $0.13
  ($0.087 per 1,000) against $0.16 ($0.078), requests 150 against 135. Without 21 December, 15-20 December per 1,000:
  183 opened the page, 16 downloaded: the store is level; the release spike only lowers the per-1,000 numbers.
- **Version table:** 2026.12.09 26 new, 16 finished day 1, 10 day 2, 7 day 3, 5 reached day 4, 5 back (e98f7c added
  to day 2 on). 2026.12.17 4 new: 2 opened only, 2 in the tutorial; 0 finished day 1 by the query (UK 2bc9bd did, with
  no `newPlayer`).
- **Between-days ads and replay ads (owner's question, card `qahard`):** on 2026.12.07 and later 27 between-days ads
  were watched to the end: 8 before a new day (30 %), 17 before a replay of a finished day, 2 before a retry. Before
  2026.12.07, 56 of 64 came before a new day. Most replay ads are two US players. Table in 3.5; F28.
- **Checks (21 December and 22 December to 18:20 UTC):** C1 clear (e98f7c: 3 chances, 3 shown). C2 clear: 2026.12.17
  has 4 `earlyDay` (GB day 1; FR days 2, 2, 3), 4 shown (2 `dayStart`, 1 `restart`, 1 `treats`); no `offline`,
  `notStarted`, `loading`, `loadFailed`, `showFailed` or `noCallback`. C3 clear: no `adProblem`; `adsStarted` with
  one try each (2026.12.17 6 times, 5 players; 2026.12.09 5, 3); Ukraine 768c1e has none, open about a second; US
  c70766 on 26.10.26 has none (that build predates the event). C4: 21 Dec Unity 2 ads (France, Malaysia), the game 0:
  both 2026.12.09 players (F21), inside 2; 22 Dec the game 4 started, 4 ended (France), Unity's day not out yet. C5
  clear (e98f7c's last event of 21 December reached Unity with the next launch, 17.6 hours later; it was the app's
  close, not offline play). C6 clear: 2026.12.09 played online up to 21 December 19:35 UTC, before its update card is
  due (22 December 23:31 UTC); the US 26.10.26 first launch has no update card (known, entry of 21 December). C7
  clear (21 Dec 4 starts, 4 ends; 22 Dec 6 and 5, e98f7c started day 2 twice). C8 clear (no banner; Invalid Events 0).
  C9 clear: 21 Dec 2 downloads, 5 `newPlayer` (one likely the reviewer, one the 26.10.26 device); seven days 16 and
  14. **C10 flag:** 1 of 7 launches on 2026.12.17: e98f7c, 22 Dec 13:13:53, the app closed 8 seconds after a daily
  treat video ended (watched to the end, `adWatched` logged) and was opened again 4 seconds later. Not an escape from
  an ad (the ad had ended); cause unknown (a crash after the video would look the same; Apple's crashes for 22
  December are not out yet). Watching.
- Card: `an1222`, to be put in the report's Analysis by the main session (written by its analysis helper).

### 21 December 2026: Thursday to Sunday (17 to 20 December); yesterday, 20 December, asked by the owner

- **One line:** the store is the same as 14-16 December (145 saw the game a day against 153; 17 downloads per 1,000
  both times), the game is quieter: 6 new players in four days against 7 in three, 4 finished day 1 (5), 1 reached
  day 4 (3), none came back the next day, ads $0.026 against $0.089. **Yesterday, 20 December, nobody played at
  all** (F26): 144 saw the game, 23 opened the page, 1 downloaded; no event, no ad request, $0. A usual day (13-19
  December) has 152, 31, 3.3 downloads, 2.7 new players, 6 ads and $0.027. **2026.12.17 went live on 21 December,
  11:31 UTC.**
- **Read:** 21 December, 17:06-17:12 UTC. Unity Analytics (P1, P2, P4 from 6 December, P3 from 27 November, P5, P6
  and the checks from 17 December), Unity Monetization (Last 7 days, Daily; updated 16:00 UTC), Event Manager, App
  Store Connect (timeseries API of the Analytics page; versions and review submissions). All four were signed in.
  Country was not ticked in Monetization (the view is saved): 20 December has no row, and 17-19 December's day
  totals equal those read on 20 December, whose countries stand. 19 December read again: nothing changed (4
  players, 2 new, 3 day starts, 1 end). 21 December is not a full day; its players are listed apart.
- **Store (Apple, Unique Devices):** 17 Dec 149 saw, 32 opened the page, 4 downloaded; 18 Dec 150, 29, 3; 19 Dec
  135, 20, 2; 20 Dec 144, 23, 1. Period 578, 104 (180 per 1,000), 10 (17); 14-16 Dec 459, 90 (196), 8 (17). Sources
  17-20 Dec: Browse 69, 56, 57, 48 who saw the game (58 a day; 64 on 14-16 Dec), Search 88, 102, 78, 102 (93; 95).
  Page views from Browse 31, 27, 20, 22; from Search 2, 2, 0, 1. No redownloads, crashes 0. 20 December: 160 per
  1,000 opened the page (usual 203), 6.9 downloaded (usual 22): the one download is the fewest of the month.
- **Game (9 players, all on 2026.12.09; the same nine as in the entry of 20 December):** 17 Dec Malaysia 8f458a
  (new, days 1-4 in 26 minutes, 1 between-days ad, 1 chosen ad, 2 buys), China dbd845 (new, days 1-2, 1 buy), Vietnam
  1e7626 (back, started day 2); 18 Dec Vietnam c17af1 (new, left at tutorial step 14), Spain f31ef4 (new, day 1); 19
  Dec Japan fa5177 (new, day 1), China e56e4c (new, left in day 1), Malaysia 22087f (back, no day), China 3f8cea
  (back, started day 3). **20 Dec: no one**, not even a left-out device. None of the six new players came back the
  next day.
- **21 December so far (to 17:06 UTC; not in the period):** 7 players. Before the release: US c70766 (first launch
  on the eight-week-old 26.10.26, left at tutorial step 3), Singapore 3cb965 (new, 2026.12.09, open 3 seconds),
  Malaysia b18720 (new on 7 December, back, days 1-2, 1 buy). After it: Ireland 22aefd (2026.12.17, 11:30:42, 12
  seconds: likely Apple's reviewer, section 5), UK 2bc9bd (2026.12.17, tutorial and day 1 with three stars, no
  `newPlayer`), India a8e51e (2026.12.17, new, at tutorial step 16), France e98f7c (2026.12.09, new, day 1, 2 buys).
  **The first `adSlot` of a store player:** 2bc9bd, `earlyDay` at the start of day 1.
- **Seven days (14-20 Dec) against the seven before (7-13 Dec, with the 8 December release day):** saw 1,037
  against 2,115; page 194 (187 per 1,000) against 361 (171); downloads 18 (17) against 34 (16); new players 13 (13)
  against 36 (17); finished day 1 9 (69 %; 8.7 per 1,000) against 20 (56 %; 9.5); reached day 4 4 (3.9) against 1
  (0.5); came back the next day 1 (1.0) against 4 (1.9); Unity ads 30 (29) against 32 (15), income $0.11 ($0.11 per
  1,000) against $0.20 ($0.10), requests 145 against 149. Half as many saw the game; per 1,000 the store and the
  income are level, more reached day 4, fewer came back. (7-13 Dec: 2,115 counts Apple's 303 for 11 December;
  finished day 1 was 19 until b18720 came back on 21 December.)
- **Version table:** 2026.12.09 to the end of 20 December as read on 20 December: 24 new players, 15 finished day 1
  (63 %), 9 day 2, 6 day 3, 4 reached day 4, 4 came back on another day. With 21 December: 26, 16 (62 %), 2 opened
  only. 2026.11.30: 17 finished day 1 (was 16), 9 day 2 (8): b18720. 2026.12.17: 2 by the query in its first hours
  (one is likely the reviewer).
- **Checks (17 to 20 December):** C1 clear (one ad chance, shown: 8f458a). C2 no row in the period (no store build
  with `adSlot` until 21 December; that day 1 row, `earlyDay`, UK). C3 no `adProblem`; `adsStarted` 6 times, 5
  players, one try each; **flag kept:** Japan fa5177 online with no `adsStarted` (F25), no new case; the three
  players in China have none (F10). C4 17 Dec Unity 3 against 2 logged (Malaysia), 18 Dec 0 and 0, 19 Dec Unity 1
  against 0 (F21, fits 22087f), 20 Dec 0 and 0 with no request: inside 2 a day. C5 clear. C6 clear in the period
  (only 2026.12.09); on 21 December a US device first opened 26.10.26, which has no update card (the same was seen
  on 12 December with 26.11.13: both US, both left at tutorial step 3). C7 clear (17 Dec 7 starts and 6 ends, 18
  Dec 1 and 1, 19 Dec 3 and 1, 20 Dec none). C8 clear (no banner; Invalid Events 0 on all 30 events; `adSlot` has
  its first valid event). C9 clear (10 downloads, 6 new players; seven days 18 and 13); 20 December's one download
  did not open the game that day. C10 clear (0 of 10 launches).
- **2026.12.17:** live. Review submitted 18 December 00:22 UTC, closed 21 December 11:31 UTC (3:31 am Pacific), 83
  hours; "Ready for Distribution" in App Store Connect at the read. First real players at 15:39 (UK) and 16:29 UTC
  (India). The header check, the product page test and the before-and-after (first report with three full days:
  28 December) follow from here. F24 closed.
- Card: to be put in the report's Analysis by the main session (this entry was written by its analysis helper).

### 20 December 2026: 17 to 19 December, asked by the owner ("a new analysis for the past few days")

- **One line:** the store is the same as 14-16 December (434 saw the game against 459, 9 downloads against 8), the
  game is quieter: 6 new players, 4 finished day 1, only 1 reached day 4 (3 before), none came back the next day, and
  ads brought $0.026 against $0.089 (no replaying US player this time). Still 2026.12.09: **2026.12.17 has been
  waiting for Apple's review since 17 December 4:22 pm** (F24).
- **Read:** 20 December, 17:25-17:45 UTC. Unity Analytics (P1-P6 from 3 December, the checks from 17 December),
  Unity Monetization (Last 7 days, Daily, by country), Event Manager, App Store Connect (timeseries API of the
  Analytics page; versions and review submissions). All four were signed in. 20 December is not a full UTC day and
  has no event yet; it is left out.
- **Store (Apple, Unique Devices):** 17 Dec 149 saw, 32 opened the page, 4 downloaded; 18 Dec 150, 29, 3; 19 Dec 135,
  20, 2. Period 434, 81 (187 per 1,000), 9 (21); 14-16 Dec 459, 90 (196), 8 (17). Sources 17-19 Dec: Browse 69, 56,
  57 who saw the game (64 a day on 14-16 Dec), Search 88, 102, 78 (95). Page views from Browse 31, 27, 20; from
  Search 2, 2, 0. No redownloads, crashes 0. 19 December has the fewest page views of the month.
- **Game (9 players, all on 2026.12.09):** new: Malaysia 8f458a (17 Dec, days 1-4 in 26 minutes, 1 between-days ad, 1
  chosen ad, 2 buys), China dbd845 (17 Dec, days 1-2, 1 buy), Vietnam c17af1 (18 Dec, left at tutorial step 14), Spain
  f31ef4 (18 Dec, day 1 in 2 minutes), Japan fa5177 (19 Dec, day 1 in 2 minutes), China e56e4c (19 Dec, started day 1,
  left in it). Back: Vietnam 1e7626 (17 Dec, started day 2), Malaysia 22087f (first seen 6 December; 19 Dec, open 8
  minutes, no day), China 3f8cea (first seen 19 November; 19 Dec, started day 3, left after 5 seconds). No one
  who was new on 17 or 18 December came back the next day; 19 December's two cannot be known yet.
- **Seven days (13-19 Dec) against the seven before (6-12 Dec, with the 8 December release day):** saw 1,064 against
  2,144; page 216 (203 per 1,000) against 368 (172); downloads 23 (22) against 32 (15); new players 19 (18) against
  36 (17); finished day 1 13 (68 %; 12 per 1,000) against 19 (53 %; 8.9); reached day 4 4 (3.8) against 1 (0.5); came
  back the next day 3 (2.8) against 4 (1.9); Unity ads 44 (41) against 24 (11), income $0.19 ($0.18 per 1,000)
  against $0.13 ($0.06). Half as many saw the game, but more of them downloaded, finished day 1 and reached day 4.
- **Version table:** 2026.12.09 has 24 new players: 15 finished day 1 (63 %), 9 day 2, 6 day 3, 4 reached day 4, 4
  came back on another day. The four new ones since 17 December: 2 finished day 1, none went further.
- **Checks (17 December on):** C1 clear (one ad chance, shown). C2 no rows (no store build with `adSlot`; 2026.12.17
  waits for review). C3 `adsStarted` 6 times, 5 players, one try each; **flag:** Japan fa5177 played online with no
  `adsStarted` (F25); the three players in China have none either (F10, known). C4 17 Dec Unity 3 against 2 logged
  (Malaysia), 18 Dec 0 and 0, 19 Dec Unity 1 (Malaysia) against 0 logged: inside 2 a day, the F21 pattern, fits
  22087f. The US requests (1 a day on 17 and 18 Dec) are Apple's reviewers. C5 clear. C6 clear (only 2026.12.09
  played; it is the newest live version). C7 clear (17 Dec 7 starts and 6 ends, 18 Dec 1 and 1, 19 Dec 3 and 1: two
  days left open, 3f8cea and e56e4c). C8 clear (no banner; Invalid Events 0 on all 25 events). C9 clear (9
  downloads, 6 new players; seven days 23 and 19). C10 clear (0 of 10 launches).
- **2026.12.17:** "Waiting for Review" since 18 December 00:22 UTC (17 December 4:22 pm Pacific); 2026.12.09 is the
  live version. Nothing to say yet about the winter customers, the second icon or the ad reasons. The header check
  and the product page test wait for the release day.
- Card: to be put in the report's Analysis by the main session (this entry was written by its analysis helper).

### 18 December 2026: yesterday, 17 December, asked by the owner

- **One line:** a normal day: 2 new players (usual 2.9), both finished day 1 (usual 1.7), one reached day 4 on its
  first visit; Unity 3 ads, $0.022 (usual 7 and $0.026).
- **Store (Apple, read after the owner's login):** 149 saw the game, 32 opened the page (215 per 1,000; usual 179), 4
  downloaded (27; usual 15), no crashes. C9: 4 downloads, 2 new players (one day; fine).
- **Game:** Malaysia 8f458a: tutorial, days 1-4 in 26 minutes (03:58-04:24 UTC), 2 shop buys, 1 between-days ad, 1
  coin/treat ad. China dbd845: days 1-2 (11:00-11:04). Vietnam 1e7626 (new on 14-16 Dec) back, started day 2, did
  not finish it. 18 December so far: Vietnam c17af1 new, left at tutorial step 14.
- **Apple's reviewers found in the data:** aec58c (US, 2026.12.16, 17 Dec 17:15 UTC, 7 minutes after that
  submission) and 1ba4a8 (US, 2026.12.17, 18 Dec 02:32 UTC); both stop at tutorial step 2 and log `adsStarted`. Both
  added to the excluded devices (`checks.sql`, `build_checks.py`, `Docs/analysis.md`). P2 had counted 3 new players
  on 17 December; the real count is 2.
- **Checks (17 December on):** C1 clear. C2 no rows (no store build with `adSlot` yet; 2026.12.17 has it). C3 clear
  (`adsStarted` one try each). C4 Unity 3 impressions, 16 requests, $0.022; game 2 ads logged (MY): inside 2. C5 clear.
  C6 clear (2026.12.09 plus the reviewers' builds). C7 clear (7 starts, 6 ends, a day left open by 1e7626). C8 clear
  (no banner, Invalid Events 0). C9 waits for Apple. C10 clear.
- **Unity Ads, 11-17 Dec against 4-10 Dec:** $0.19 against $0.27 (-31 %), requests 188 (+21 %), impressions 44
  (+38 %), eCPM $4.35 (-50 %): more ads, cheaper countries.
- **Owner's question the same day: "there used to be players who finish all the game or more than 10 levels, why not
  anymore"** (Q&A card `qadeep`, ticks `qa.deep1218.*`). 12 players ever finished day 8+ (03f864 US 16, e74e52 JP 20,
  263916 ID 17, 0ce198 DE 28, 05bfca DE 8, 2131ab US 28, 425b7c PH 12, 599414 ID 18, 5062fd VN 12, 3d8e9c MY 13, 376dfc
  VN 12, a40c24 US 19), first days 31 Oct-2 Dec, versions 26.10.26-2026.11.30; mostly in one or two long sittings.
  Finished day 1/3/4/5/8, distinct players, before 2026.12.07 (20 Nov on): 58/21/16/15/9; 2026.12.07+: 21/8/4/1/0.
  Day 4 to day 5: 15 of 16 against 1 of 4 (Fisher about 0.01). Day earnings 2026.12.07+ against before: day 3 414/632,
  day 4 572/767, day 5 509/876; day 3 one-star ends 4/12 against 5/29. New players by week: 52, 43, 27, 36, 10 (to 17
  Dec). Players who stopped at day 3-4 on 2026.12.09 (488062, d14f20, d6cb8b, b4dec5, 66e0d1, e3fd4f) closed the app
  15-60 s after a day's end, when the next day's ad (from day 4) is due; unproven until 2026.12.17's `adSlot`. Rating
  prompt (since 19 Nov) ruled out. Offered: first between-days ad back to day 6; wait for the ad data; tips.
- **Owner: "we used to show ads every day right after day 1 ... if no impact, let's add it back".** Checked: players who
  finished day 3, by version, finished day 5 / day 8, buys by day 3, between-days ads per finished day: before 24 Nov
  (ad after every day) 15 -> 11 / 9, 1.4, 0.24; 2026.11.24 (from day 3) 5 -> 5 / 2, 1.6, 0.80; 2026.11.30 (from day 6)
  5 -> 2 / 1, 3.8, 0.39; 2026.12.07+ (from day 4, half tips) 7 -> 1 / 0, 1.1, 0.56. No link between ad days and depth;
  the ad hypothesis is dropped. Done on main: `MapScreen.FirstAdDay` = 1 (ad before every day from day 2; the first
  day after opening and the 45 s spacing stay); check C1 counts day 2 on for builds after 2026.12.17. Tips are the
  main suspect now; card offers giving back tips from day 3.
- Card: `an1218` in the report's Analysis (carries the open replay-ads choice `an.1217.keep` / `an.1217.space`).

### 17 December 2026: Monday to Wednesday (14 to 16 December), asked by the owner at 9 am

- **One line:** fewer people saw the game (half), but those who came went further: 5 of 7 new players finished day 1
  and 3 reached day 4, the first on 2026.12.09; ads $0.09, nearly all from one US player who replayed days (F23).
- **Store (Apple, Unique Devices):** 14-16 Dec 459 saw the game, 90 opened the page (196 per 1,000), 8 downloaded
  (17); 10-13 Dec 1,023, 179 (175), 14 (14). Browse and Search both fell by about half (F22). Apple's 13 December
  numbers added (171, 45, 6). Crashes 0. App Store Connect was signed in again.
- **Game:** 7 new players (Philippines 7a7eec, 66e0d1; Vietnam 40157f, 1e7626, b4dec5; Saudi Arabia 1e663e; US
  3ee971). 40157f left at tutorial step 4, 1e663e at step 13. Philippines 66e0d1 played days 1-3 offline (events 14
  hours late), back on 16 December for day 4. US 488062 (5 December's player) back on 15 December for days 1-3.
- **Seven days (10-16 Dec) against the seven before (3-9 Dec):** saw 1,482 against 1,954; page 269 (182) against
  406 (208); downloads 22 (15) against 33 (17); new players 20 against 36; finished day 1 12 (60 %) against 21 (58 %);
  reached day 4 3 against 3; Unity ads 49 against 28, income $0.18 against $0.35 (fewer US and Malaysian ads).
- **Version table:** 2026.12.09 has 20 new players: 65 % finished day 1 (54 % on 14 December; 50 % on 2026.12.07),
  4 reached day 4 (none on 2026.12.07). The open question "do new players do worse on Unity 6?": no.
- **Checks (14 December on):** C1 clear. C2 no data (the store build has no `adSlot`; 2026.12.16 will). C3 clear
  (`adsStarted` 15 times, 10 players, one try each). C4 flagged 14 December, 2 Unity ads (Vietnam, Indonesia) with
  none logged (F21); 15 December 22 at Unity against 19 logged (inside the usual quarter); 16 December 2 and 2. C5
  no late days on `dayFinished` (66e0d1's lag was on other events). C6 clear (only 2026.12.09). C7 clear. C8 clear.
  C9 8 downloads against 7 new players. C10 two reopens 3 and 4 seconds after a normal quit (857d13, 488062), no ad.
- **Unity Ads is now "Monetization" with a new reporting page** (`.../monetization-v2/reporting/performance`): the
  old XHR recipe no longer fires; read the table view (Daily, Last 7 days), add Country in Dimensions and expand a
  day's row, then remove Country again.
- **Apple's numbers through the page's own API:** `POST /analytics/api/v1/data/timeseries` from the App Store
  Connect tab (header `X-Requested-By: dev.apple.com`), body `{adamId:["6755611355"], measures:[...],
  frequency:"day", startTime, endTime, group:null | {metric, dimension:"source", rank:"DESCENDING", limit:10},
  dimensionFilters:[]}`; measures `impressionsTotalUnique`, `pageViewUnique`, `units`, `redownloads`, `crashes`.
- Card: `an1217` in the report's Analysis.

### 14 December 2026: first report of the new rhythm (10 to 13 December); yesterday, 13 December

- **The owner changed the rhythm:** an analysis every few days, automatic, reported on the report. Plan: Monday
  (Thursday to Sunday) and Thursday (Monday to Wednesday) about noon; plan card `qaplan1214` in the report's Q&A
  with a box for changes. The owner then asked for yesterday's day as well.
- **Store: Apple's numbers for 13 December are missing.** App Store Connect was signed out in Chrome at 9:40 am
  Pacific; the owner is asked on Next to log in. Second try at 4:05 pm Pacific: still the login page. To add: the 13 Dec row of 3.2, the row 7-13 Dec of 3.1, crashes,
  check C9. 10-12 December: 850 saw the game, 134 opened the page (158 per 1,000), 8 downloaded (9.4).
- **13 December, game:** 7 players, 6 new, 4 finished day 1. US 444ae2: tutorial, days 1 to 3, day 2 started five
  times and day 3 twice, 7 ads (F20). Indonesia d14f20 (days 1 to 3, two chosen ads, a buy), 857d13 (days 1 and 2,
  one chosen ad, a buy; back on 14 December), afcd8b (left at tutorial step 9). China bcb9d5 (day 1; back on 14
  December). US c793a9 (left at tutorial step 7). UK d6cb8b: one launch of a minute, no `newPlayer`, no step.
- **13 December, ads:** 14 shown at Unity, $0.079 (US 7, $0.062; UK 1, $0.012; Indonesia 6, $0.005); the game
  logged 10 to the end (5 between days, 5 chosen). The best income day since 4 December.
- **Four days (10-13 Dec) against the three before (7-9 Dec):** 13 new players against 23, 7 finished day 1 against
  12, 23 ads against 9, $0.09 against $0.12. **Seven days (7-13 Dec) against the seven before:** table in 3.2.
- **Checks (6 to 14 December):** C1 first between-days chances on 2026.12.09: 5, all shown (US). C2 no data (store
  build). C3 `adsStarted` on 2026.12.09: 15 events, 10 players (US, VN, GB, NZ, ID, DE, PH), one try each, none from
  China. C4 flagged: 14 at Unity against 10 logged (F21). C5 no new offline play. C6 clear: only 2026.12.09 played
  since 12 December 01:45 UTC. C7 clear. C8 clear (no banner, Invalid 0). C9 7-12 December 30 new players against
  28 downloads; 13 December waits for Apple. C10 two quick reopens on 2026.12.09 (31d01d known; 857d13 on 14
  December, 9 seconds after opening, no ad on screen).
- **New in the tools:** `Docs/tools/analysis/period.sql` (P1 to P6), `build_checks.py period.sql ...`.
- Card: `an1213` in the report's Analysis.

### 13 December 2026: yesterday, 12 December; why Unity shows 0 income

- **Store:** 184 saw the game (fewest this month; a usual day about 300), 36 opened the page (196 per 1,000),
  2 downloaded (11). No crash at Apple. Apple now shows 365 for 10 December (was 363).
- **Game:** 3 players. New: Germany ee9062 (2026.12.09: tutorial, day 1 with three stars, left in day 2 after three
  minutes); United States 9cb49f (26.11.13, left at tutorial step 3). Back: China 31d01d (now on 2026.12.09,
  finished day 2).
- **Ads:** none shown, $0; 6 requests (Germany 4, US 2).
- **The owner asked: "i see 0 income for 10th and 11th on unity, why".** Unity's report shows cents: $0.0095 and
  $0.0015. The cause is F19: no player who can get ads was on day 4 or later. New table in 3.5 (players on day 4 or
  later per day). Answer card `qarev1213`.
- **13 December so far (to 15:00 UTC):** 4 new players (Indonesia afcd8b, d14f20, 857d13; China bcb9d5); 3 finished
  day 1, 2 day 2, 1 day 3; 3 chosen ads logged, Unity counts 6 ads in Indonesia, $0.005. To check in the next
  analysis: the 3 ads Unity counts and the game did not (check C4).
- **Checks:** C1 no player of 2026.12.09 has had a between-days chance; C2 no data (store build); C3 `adsStarted`
  from 5 players on 2026.12.09 (Indonesia, Germany, New Zealand), one try each, none from the two players in China
  (F10); C5 no new offline play; C6 clear (2026.11.24 last online 11 December 12:34 UTC; 26.11.13 has no update
  card); C7 clear; C8 clear; C9 36 new players against 32 downloads, 6-12 December; C10 one restart (31d01d, known).
- Card: `an1212` in the report's Analysis.

### 12 December 2026: yesterday, 11 December (first full day of 2026.12.09)

- **Store:** 301 saw the game, 45 opened the page (150 per 1,000), 4 downloaded (13). A normal day.
- **Game:** 4 new players, all on 2026.12.09, none stayed longer than two minutes: Cambodia b06663 left before the
  first tutorial step; China 5d37c5 at step 13 of 16; Saudi Arabia 4c26df did the tutorial and day 1 (two stars);
  New Zealand 8ef650 finished the tutorial and left before day 1. Germany 0ce198 came back, online, replayed days 2
  and 3. Apple shows no crash.
- **Ads:** the game logged none; Unity 6 requests, 1 ad (Saudi Arabia), $0.002. Most likely the coin video in the
  shop after day 1, ended by quitting; the store build cannot prove it.
- **Checks:** C10 false alarm found and corrected (F17); Germany online without an ad (F9); China without ad
  requests (F10); a US player (9cb49f) opened the four-week-old 26.11.13 for the first time on 12 December (that
  version has no update card). Clear: C5, C7, C8, C9; C2 has no data until a store build has the logging.
- **Owner asked the same day why Unity's income was very low three days running** (10-12 December): F18. Answer card
  `qarev1212` in the report's Q&A.
- **Owner cleared the report's Analysis section and asked for this record.** The open icon and day-1 choice moved to
  the report's Marketing section (card `mkicon`, ticks `mk.funnel1208.*`).
- Cards: `Docs/history/report_analysis_2026-12-12.html`.

### 11 December 2026: the checks, first run (27 November to 11 December) and 10 December

- The ten checks were written after Germany 0ce198 finished all 28 days without one ad and the owner had to ask why.
  Findings F5 to F8, F11, F14 and tables 3.5.
- 10 December: 363 saw the game, 53 opened the page, 2 downloaded. New: Vietnam e77557 (tutorial, days 1 and 2,
  seven ads, bought the juice and an upgrade), Taiwan b1fac7 (left at tutorial step 4). Germany 0ce198 played days
  13 to 28 in 51 minutes: the first player to finish the whole game.
- Cards: `Docs/history/report_analysis_2026-12-12.html`.

### 8 to 10 December 2026: the funnel from impressions; first days of 2026.12.07

- The 30-day funnel (table 3.1), sources and benchmarks; findings F1 to F3. The owner set the per-1,000 base.
- 8 December (release day): 614 saw the game, 71 opened the page, 6 downloaded; 9 December: 293, 59, 9.
- The day rule: Apple's days are UTC; the 8 and 9 December cards were corrected for it on 10 December.
- Cards: end of `Docs/history/report_analysis_marketing_2026-12-07.html`.

### 5 to 7 December 2026: four weeks, and the baseline before 2026.12.07

- "Fewer people, but not worse players": new players fell by half from 26 November (7 a day to 4); those who come
  play as well or better (table 3.3). Findings F12, F13, F16.
- Baseline saved for the before and after of the new store texts and balance:
  `Docs/history/report_analysis_marketing_2026-12-07.html` (also the App Store text strategy).

## 8. Players worth remembering

| Player | Country | Why |
| --- | --- | --- |
| 0ce198 | Germany | Since 21 November, still on 2026.11.24. First to finish all 28 days (10 December). Mostly offline; no ad ever (F8, F9) |
| 488062 | United States | 5 December: closed four ads by quitting, then pressed Play and lost five days (F5) |
| 5062fd | Vietnam | 2026.11.30: restarted day 13 again and again; 13 of 24 ads shown |
| 55e1dc | Malaysia | 5-6 December: days 1 to 7, 13 buys, watched all four ads (F16) |
| e77557 | Vietnam | 10 December: seven ads in one sitting, about one cent in all (F11) |
| 444ae2 | United States | 13 December: day 2 started five times, 7 ads, $0.062 in one evening (F20). Likely back as 3ccc94 on 24-25 December (days 1-3, then the Restart ad on day 4) |
| 31d01d, e3fd4f, 5d37c5, bcb9d5 | China | Play without ads (F10) |
| e98f7c | France | New 21 December on 2026.12.09 (day 1); 22 December the first player back on 2026.12.17: days 2-5, a replay, 7 buys, 4 ads, all with their start and end logged. 25 December the first save moved to 2026.12.23 (day 6) |
| d3b223 | United States | 24 December, 2026.12.23: days 1-37 in three hours, three stars on every one (F31); closed the app on all four of its Restart ads (F32). Almost certainly also 03f864 (31 October, 16 days), 2131ab (21 November, all 28) and a40c24 (2 December, 19 days): downloads the game again for a release and plays it through |
| c174aa | United States | 26 December, 2026.12.24, iPhone 16 Pro Max: days 1-9 in 44 minutes, played days again for the stars, 9 ads; closed the app on the ad before day 10 and came back nine hours later for days 10-14 (chapter 1 with 29 stars, no star on chapter 2's day 2); **29 December, 15:09-17:23 UTC, 2026.12.25: days 14-39, the whole of chapters 2 and 3**, 52 stars after chapter 2, 92 at the end, none spent, candies eleven times, 11 between-days ads, one coin video; stopped after the last day (F32, F35, F36, F38) |
| 516e10 | United States | 25-27 December, the first player of 2026.12.24, iPhone 16 Pro: chapter 1 in five visits, 21 stars, never three on a day; on 27 December all of chapter 2 (20 stars) and chapter 3 days 1-4, three stars from its day 2 on (F38); 25 buys, nine times candies, no star spent (52 held); closed the app on six of nine between-days ads and came back each time. Last seen in chapter 3 day 5, 27 December 23:27 UTC (F32, F35, F36, F38) |
| 89e5b1 | Georgia | 26 December, 2026.12.23: all 12 days of chapter 1 in 37 minutes, bought the night light and the kitchen with stars, 3 ads (a coin video watched, two replay ads skipped); left as chapter 2's first day opened |
| 969729 | Saudi Arabia | 3 November the tutorial on 26.10.26; back 54 days later on 2026.12.23, day 1 finished |

**Decision, 21 December 2026 (owner's tick an.1217.keep):** replay ads stay as they are (not spaced out). The owner
is weighing a larger change the same day: no ad between days, ads on replays only (report card qahard); the next
analysis reports the split between between-days ads and replay ads.
