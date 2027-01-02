# The plan until chapter 4: watch, be seen, keep the balance

Started 30 December 2026. The owner, in chat that day: "for this game, i am not going to do much besides we monir analysis, do changes for
marketing and game balance, so i wnat you to keep a plan for these, expand our options, change our plan based on player data." and "the next
big change would be chapter 4, but before this, we just monitor and see how to improve marketing, how to improve impression, because
impression drives the most." In the report's note of the same hour: "i want a future plan so we can pick the best name based on analysis
data, is there harm to change the app name back and forth? ... we already have osme plan for analysisp layer data etc, add this to that plan,
so future releases we know what to do"; and for the page for Asia: "I also want this in future plan so we monitor and change it dynamically".

**Approved by the owner on 30 December 2026**: they ticked "The plan is good" on report card `plan46` (12:15 pm PST) and wrote in chat: "the plan is
good, i will leave this project to you now, also add these to docs in case we lose this session. i will prediocally check in chat with you, you can
continue to do things whenever you want to". So: I work on this plan without waiting for them, at the hours I choose; they look into the chat now and
then, and read the report. What needs their yes (section 2) still needs it. **A new session starts at section 9.**

This file is that plan. It is Claude's to keep: brought up to date at every weekly review and whenever a read changes it (section 8 says what
changed and why). How the numbers are read: `Docs/analysis.md`; the record: `Docs/analysis-log.md`; the balance record: `Docs/balance-20-days.md`;
the release steps: `Docs/ios-testing-and-release.md`; the first week of rounds: `Docs/watch-week.md`.

## 1. The aims, in this order

1. **More people see the game** (impressions). Downloads follow them: the page turns about 11 to 12 of 1,000 into downloads since October, whatever we did (F41).
2. **More of those who see it download** (first sight: icon, name, first pictures; then the page).
3. **Those who come stay**: the balance holds its aims (section 6) and nobody is lost to a flaw.

Chapter 4 is the next big change. **Since 31 December 2026 its concept art is drawn every evening** (the owner's word; `Docs/chapter4-art.md`), nothing is built. Until the owner starts it: no new features,
chapters or art of my own; only store changes, balance numbers and fixes of real bugs. Sprites only from the owner's list (section 8, 31 December).

**Where we stand (30 December 2026):** a calm week shows the game to about 1,000 people, 190 open the page, 18 download (14 to 20 December).
Browse brings four of five downloads and has fallen from about 1,000 people a week in November to about 300, all of it in Asia (F40, F43); the
US never moved. One person from Browse is worth about ten from Search (34 against 3 downloads per 1,000). Ratings: 2 in the US, 1 in Indonesia.
In no country's top 100 free games, Simulation or Casual (read 30 December; `itunes.apple.com/<cc>/rss/topfreeapplications/limit=200/genre=7015/json`).

## 2. What needs the owner, and what does not

- **Alone:** reading, robots, research, drafts, this plan, the report; balance numbers on the branch, tested, told as "now, then"
  (`feedback-balance-test-data-is-truth`).
- **A yes typed in chat, each time:** anything on the store (a release, a name, a page, texts, pictures, an event, prices), any post or message,
  any account, any money. A tick or a note on the report decides WHAT; the yes in chat lets it go out.
- **Only free things** (owner's tick, 30 December).
- **"I will leave this project to you now"** (30 December) widens when and how much I work, not what may go out: the line above stands.
  What waits for them goes to the report's Next, "You", and into one chat line, since they check the chat now and then.

## 3. The rhythm

| When | What | Where it is told |
| --- | --- | --- |
| Every day, 10 am Pacific, on the report before 11:45 | The numbers of the last whole UTC day (`Docs/analysis.md`), the two-week charts (`glance.py`) | report, Analysis; Player data notes |
| Every day about noon | **The owner reads the report** (30 December 2026: "i will review this project's report once a day, around noon time. so i still want you to do daily analysis so i can see the game performance") | what waits for them stands on Next, "You", before then; their ticks are read in the 3 pm round |
| To 5 January | Balance at 3 pm, marketing at 8 pm (`Docs/watch-week.md`) | report, cards `bal40`, Marketing |
| From 6 January, every Monday (first one 11 January; the day is my choice: the owner approved the plan, left the Monday box unticked and wrote "you can continue to do things whenever you want to") | **The weekly review:** due reads of section 7, the balance triggers of section 6, the options of section 5 put in order again, this plan corrected | report: one card; section 8 here |
| When enough changes are needed, not by the calendar (the owner, 31 December 2026: "no need to release right away, keep mornitoring, if more changes needed, we will release") | **A release:** at most one store change a page, the balance changes that are tested, fixes | report Next; the yes in chat |

Every store change is an experiment: before it goes out it gets a row in section 7 with what it aims at, the numbers before and the day it is read.
A release without such a row changes nothing on the store but What's New.

## 4. Names and pages

### 4.1 What is known (read 29 and 30 December 2026)

- **The name weighs most in Apple's search; a word in it is a way in, not a way up.** 1,482 name changes: of apps missing from a search, 38 % were
  in it after adding the word, 5 % without; 4 of those 165 reached the first ten; apps under 100 ratings got in 14 % of the time
  ([openaso](https://openaso.ai/reference/title-subtitle)). 2,910 name edits: 16 % of the new word pairs stood in the first 250 after 28 days,
  10 % without the edit; edits of the line below alone showed nothing ([AppSigma](https://appsigma.io/blog/new-word-in-app-title-ranking-timing)).
- **A name that starts with the searched words stands first more often:** 48.7 % against 12.1 % among top-ten apps that carry the search in the
  name ([4,372 US searches](https://asotool.dev/app-name-keywords)); they say themselves it is no proof. One test saw no difference
  ([Radaso](https://radaso.com/asomythbusters-experiments/experiment-is-it-worth-using-a-brand-name-in-the-app-title)).
- **It works at once, both ways.** 918 changes: a word that entered the name gained 22 places on the first day, 25 after two weeks; 178 words taken
  out lost 18 places on the first reading ([Applyra](https://www.applyra.io/blog/how-long-aso-changes-take-effect)).
- **Places settle in two to four weeks** ([Sonar](https://trysonar.app/blog/how-long-app-store-keyword-changes-take),
  [AppTweak](https://www.apptweak.com/en/aso-blog/measuring-the-effects-of-app-updates-on-keyword-visibility): first peak after 9 days, read after three to four weeks).
- **Apple cannot A/B test a name:** its product page tests take icon, screenshots and preview only. Each language page has its own name, so two
  names can run side by side in different countries ([how others do it](https://appmetis.com/guides/measure-the-impact-of-aso-changes)).
- **Who sees which page** ([Apple's table](https://developer.apple.com/help/app-store-connect/reference/app-information/app-store-localizations/)):
  the US store reads English (US). English (UK) is the first language of the Philippines, Vietnam, Indonesia, India, Thailand, Malaysia, the UK
  and most other stores. So "the page for Asia" is the page of nearly every country but the US. **Read on 31 December 2026, the first morning with two names:** Canada, Australia, the UK, the Philippines, Vietnam, Indonesia,
  India, Malaysia and Thailand show "Food Truck Cafe Simulator"; the US, Germany and Japan "Cozy Cooking: Food Truck Cafe" (probably because their own language has no page of ours, so our main language, English (US), shows).
- **Our size:** 2 ratings. Words where the first ten games are small are the ones to aim at (`Docs/tools/analysis/words.py`,
  `Docs/player-data/words-2026-12-29.json`, `words-2026-12-30-asia.json`, `words-2026-12-30-names.json`).

### 4.2 Is there harm in changing the name back and forth?

No penalty is known: Apple sets no limit ("you can change the name when you create a new version") and no study found a reset. It has a price:

1. **Every change is a release with a review.** Apple can refuse a name (guideline 2.3.7: unique, no word stuffing; its page guide warns of generic names).
2. **What a word won goes with the word,** as fast as it came (the 178 removals above).
3. **Places need two to four weeks to settle.** A change before that teaches nothing, and the page never leaves its unsettled weeks.
4. **A name we give up is free for others** (Apple: one app per name in each language), so the way back can close.
5. **People who know the game** look for "Food Truck Cafe"; we are first for it in every country read.

So the rules:

- At most **one name change a page every four weeks**; a page's name, line below and hidden words never change in the same release again (this
  first release changes all three: we accept learning less from it).
- **"Food Truck Cafe" stays in every name**, whole.
- **A name that lost does not come back.** A name that won stays until it loses.
- Never a release only to move a name sooner.

### 4.3 How a name is judged

Read 28 days after the day it went live, against the 28 days before; release days left out; days finished (Apple: two days back).

1. **Places** for the name's own pairs: `python3 -I Docs/tools/analysis/ranks.py` (us, gb, ph, id, vn; 56 words). Daily in the first week, then with the Monday review. First sign.
2. **People who saw us from Search**, that page's countries (App Store Connect, Metrics, by source and territory; `Docs/analysis.md`).
3. **Downloads from Search**, the same way.
4. **The check:** Browse, and the other page. If they moved the same way, it was the season or a release, not the name.

| Reading | Means | Then |
| --- | --- | --- |
| Its pairs enter the first 50 (one or more the first 10) and Search shows us to clearly more people than the usual swing between calm weeks | the name works | it stays; the next release tries one word of its line below or hidden words |
| "food truck cafe" is no longer first, or Search shows us to clearly fewer | the name hurts | the next candidate at the next release |
| Neither | unclear | four more weeks without a change; then the next candidate |

"Clearly": more than the widest gap between two calm four-week blocks before the change (measure it at the first read; our weeks are small and swing).
About 95 people a day come from Search and about two a day download in all: only big differences show. Say so with every read.

### 4.4 The rounds

| Round | US page | The other page (English UK) | Read |
| --- | --- | --- | --- |
| 1: 2026.12.30 (live 30 December) | **Cozy Cooking: Food Truck Cafe** / Cute Relaxing Bakery Simulator | **Food Truck Cafe Simulator** / Cute Bakery & Cookie Maker | 27 January 2027 |
| 2: about February | The weaker page takes a name built like the stronger one (searched words first, or the game's name first), in its own words. The stronger page keeps its name; one word of its line below or hidden words may change | | 28 days after |
| 3: about March | The same again | | 28 days after |
| Then | The name that holds stays until chapter 4, whose release may carry a new line below | | |

Candidates in waiting (letters): Cozy Cafe: Cooking Simulator (28), Cozy Bakery: Food Truck Cafe (28), Food Truck Cafe: Cozy Bakery (28), Cute
Cooking: Food Truck Cafe (29), Food Truck Cafe: Cooking Sim (28), Cozy Food Truck Simulator (25). Words in waiting for lines and hidden words:
sweet, bread, tycoon, chef, picnic, offline, calm, chill, casual, restaurant, cake, pastry.

### 4.5 The other page: what is watched and what moves

- Every Monday, by country (Philippines, Vietnam, Indonesia, Thailand, Malaysia, India, UK): people who saw us in Browse and in Search, downloads; places in ph, id, vn, gb.
- At each round `words.py read` for ph and id on the page's words: a hidden word that brought no place after 28 days gives its letters to the next one in waiting.
- Pages in the countries' own languages: section 5, number 2 (Vietnamese, Indonesian, Thai drafted on 31 December). Once they are live, `ranks.py` also reads their words, and Vietnam, Indonesia and Thailand no longer count for the name of the English page.
- Hidden words now: `cozy,cosy,cooking,relaxing,waffle,barista,coffee,shop,dessert,cake,picnic,offline,ice,cream,baking` (98). "cosy" is the British spelling, added on 30 December.

## 5. More ways to be seen (the options, best first; put in order again every Monday)

| # | Option | What it could bring | What it costs | State, next step |
| --- | --- | --- | --- | --- |
| 1 | Names, lines below, hidden words, page by page | Search in every country | texts, a release | round 1 is live since 30 December, 9:22 pm; read on 27 January |
| 2 | More language pages: **Vietnamese, Indonesian, Thai**; later Chinese (Traditional) for Hong Kong and Taiwan | the three countries bring one in four downloads; their phones are in their own language (Vietnam 23 of 24 players); each page 160 more letters, open words (bakery, cafe). My guess: two or three downloads a week more | texts only (the US pictures show); the game stays English, each page says so | read 31 December (`Docs/watch-week.md`, "Languages"); texts drafted (`Docs/tools/store_texts/languages_draft.py`); card `mk50`; on a yes with the first release after 27 January, so the two names are read first. Spanish, Malay, Japanese: not worth it |
| 3 | First sight in lists: icon, first three pictures, the video's first seconds | more taps for the same impressions; Apple is said to show more of what gets tapped (not documented). Not provable at our size | words on the pictures and the video's order; no new art | read 30 December (`Docs/watch-week.md`, "First sight"): words half as large as the others', the night scene twice, the video opens with the map. Draft ticked "Good" on 31 December: set r39 and video r39 are made (`Store/screenshots/final_r39.py`, `Store/video/cut_r39.py`; report card `mk49`), for the next release. Icon: after the icon test |
| 4 | The next App Store event | a card in search and on the page; can be featured | needs something timely in the game (the owner's decision) | "Winter Cabin Cafe Opens" runs to 27 January: read on 1 January: Apple shows no views and no downloads of it, Browse unchanged. An event helps when Apple picks it: send the next one together with a nomination |
| 5 | Outside the store: short videos, cozy game communities | people who search the name, downloads that lift Browse | the owner's account and yes; a finished draft from me | asked again 2 January, with a draft |
| 6 | Ratings (2 in the US) | Apple counts them in search; people trust them | the owner keeps the question after day 3 (30 December) | 3 January: what else is free |
| 7 | Keeping new players (tutorial on iPad, F42; balance) | more who play on, more ratings | fixes, robots | 31 December, balance round |
| 8 | **Ask Apple to feature the game** (never done) | Browse; the small games that were picked got thousands of downloads, most who ask probably hear nothing | a form, free, three weeks ahead; the owner's yes in chat | 1 January: text drafted (`Docs/tools/store_texts/nomination_duo.txt`), card `mk52` waits for the owner. Best with chapter 4; a free try with the next release |
| 8b | iPhone Duo pictures on the store page | the badge "made for iPhone Duo", a reason for number 8; required from April 2027 | pictures only; first a look in Apple's simulator. A sideways layout is work: the owner's decision | with the next release, if `mk.mk52.good` |
| 3b | One wide picture in the search list instead of three small ones (iOS 27, no release needed) | readable at a glance for about 46 % of the people | one picture from art we have; the owner's yes (they chose the header only, 24 November) | after the names are read |
| 9 | Pages for one theme each (beach, cabin), shown for matching searches | better fit for those searches, not more people | pictures in another order | later |
| 10 | Charts: a country's top free game lists | Browse there | nothing to do: a sign to watch | in none today; looked at monthly |
| - | Releases only to be seen | 300 to 500 more people from Search for a day, hardly a download (F27, F34, F39) | - | not done |
| - | Paid ads | - | money | not planned (owner: only free) |

A new idea goes into this table with its row; an idea that a read has killed stays, struck out by its state, so it is not tried twice.

## 6. The balance

The aims stand as in `Docs/balance-20-days.md` section 2 (the owner's): moderately hard; a typical player about two stars a day and not usually
three; a good one three on most days; stuck now and then; the next door's 25 stars around day 12 to 14; the shop not bought out early.

About fifteen new players a week, three or four of them past day 4. So a single player shows where somebody gets stuck; a number changes only on
the counts below, or when a robot shows the same. Every change: robot before and after, told on the report as "now, then", shipped with the next release.

| Watched (Player data page, `players.py`) | I change something when | Then |
| --- | --- | --- |
| Stars at the first try, by chapter | ten or more player-days of a chapter show three stars on more than half of them, or fewer than 1.3 stars a day | that chapter's star lines |
| Days that end without a star | the same day does so for three of five players, or two players leave right after one | that day's line or patience. **Done 1 January:** chapter 2's days 2 to 7 (both players without a star on day 2, the model the same; Round 8, F50), next release. Chapter 1 day 3: two of seven, watched |
| Where new players stop (tutorial steps, days 1 to 4) | three in a month at the same place | the place itself (step 4 on an iPad and "Swipe back to serve" were looked at on 31 December: no fault, F42) |
| The shop | a player owns all cards of a chapter before day 14; or three players pass day 6 with coins for a card and buy none | prices (round 6 doubled them on 30 December: the first read is the next ten players past day 6; **1 of 10 on 1 January:** Vietnam d3a600 owns four things after nine days, Iraq at the old prices had seven, F48) |
| The doors | players hold 25 stars for three days and lack the coins; or the door opens after day 18; or three players hold the door's stars and coins and spend them in the shop (1 of 3 on 1 January: Iraq ca851d, F49) | the door's coins, the star lines; for the third case a word on the evening card that the beach can be opened |
| The evening after day 1 (F46), on 2026.12.30 and later | fewer than half of the first 12 who finish day 1 also finish day 2 | something other than a price: the cheaper Yoga coach (280 -> 150) was offered on 31 December and the owner ticked "No, keep the prices"; ask about it again only with new numbers of 2026.12.30 |
| Chapter 3 (F38: too easy before 2026.12.28) | its first ten player-days on the new lines | its lines |
| Ads | a player closes the app on an ad twice | when the ad comes |

## 7. The log of store changes (one row before each goes out)

| Live | Page | What changed | Aims at | Before | Read on | Result |
| --- | --- | --- | --- | --- | --- | --- |
| 2026.12.30, **live 30 December 2026, 9:22 pm PST** (31 December 05:22 UTC) | US (English US) | Name Food Truck Cafe -> Cozy Cooking: Food Truck Cafe; line Cozy Cooking & Bakery Tycoon -> Cute Relaxing Bakery Simulator; hidden words: out restaurant, cake, pastry, diner, time, management (cute moved to the line); in shop, tycoon, barista, cookie, maker, baking, bread | cozy cooking, cozy cooking games, cozy bakery, cute cooking, relaxing cooking, bakery simulator, cooking simulator, cozy sim | `Docs/player-data/ranks.json`, reading of 30 December; Search and Browse by week in `Docs/analysis-log.md` | 27 January 2027 | |
| the same | All other countries (English UK, new) | A page of its own: Food Truck Cafe Simulator / Cute Bakery & Cookie Maker; hidden words of its own (4.5) | food truck simulator, cafe simulator, bakery simulator, cookie maker, cute bakery, waffle maker; Browse in Asia | the same; Browse by country and week, F43 | 27 January 2027 | |

**The places before** (`ranks.json`, reading of 30 December 2026, 19:59 UTC, the old name still live; us / gb / ph / id / vn, "-" = not in the first 200):
food truck cafe 1 / 1 / 1 / 1 / 1; cozy food truck 4 / 13 / 2 / 3 / 2; cozy cooking games 93 / - / 13 / 84 / 50; cozy cooking - / - / - / - / 172; cozy bakery - / - / 64 / 68 / 46;
cute bakery - / - / 40 / 40 / 37; food truck simulator - / - / 52 / 47 / 45; bakery simulator - / - / 122 / - / 87; cozy cafe 173 / - / 86 / 188 / 72; food truck chef 58 / 152 / 41 / 63 / 35;
food truck - / - / 83 / 165 / 4 (the US had 108 the day before). Nowhere: cooking simulator, cafe simulator, cookie maker, waffle maker, cozy sim, relaxing cooking, relaxing bakery. 65 places of 280 in all.

**The first reading with the new names** (31 December 2026, 18:06-18:32 UTC, 13 hours after going live): 77 places of 280. **Not a clean one: Apple's search changes over country by country.** Asked about 18:35 UTC with one word, "cozy food truck":
the Philippines and the UK answered with 2026.12.30 and the new name, Indonesia, Vietnam and the US still with 2026.12.29 and "Food Truck Cafe". All 35 places in Indonesia and Vietnam were the same as the day before; the US was mixed (six words new).
- Philippines 16 -> 21 places: cozy bakery 64 -> 13, cozy food truck 2 -> 1, cute cafe 161 -> 61; new: cute cooking 32, relaxing cooking 32, barista simulator 38, cozy coffee shop 50, cozy cooking 71; lost: food truck (83), pastry (99).
- UK 3 -> 5: food truck chef 152 -> 72; new: cozy cooking 57, cozy bakery 81. "Cozy food truck" was 13 in the reading and 1 a few minutes later.
- US 11 -> 16: cozy cafe 173 -> 100, bakery tycoon 166 -> 101; new: barista simulator 88, relaxing cooking 93, waffle maker 124, cute cooking 139, bakery simulator 151, coffee shop simulator 166; worse: food truck tycoon 27 -> 48; lost: cafe tycoon (166). "Cozy cooking" itself: still not among the first 200.
- The large words (cooking game, bakery game, cafe game, cookie maker and so on): nowhere, as before.

**The second reading** (1 January 2027, 18:01-18:21 UTC, 37 hours after going live): **95 places of 280** (65 before, 77 the day after); **52 of them among the first 50** (26 before, 31). Now Indonesia, Vietnam and the US search with the new names too. By country (30 December -> 31 December -> 1 January): Vietnam 18 -> 18 -> 25, Philippines 16 -> 21 -> 23, Indonesia 17 -> 17 -> 21, US 11 -> 16 -> 19, UK 3 -> 5 -> 7.
- US: **cozy cooking nowhere -> 19**, cozy bakery nowhere -> 34, cozy cooking games 93 -> 36, cozy cafe 173 -> 64, cozy food truck 4 -> 1, food truck nowhere -> 159, relaxing bakery nowhere -> 130; bakery simulator 151 -> lost.
- Indonesia, Vietnam: cozy cooking nowhere -> 26, 172 -> 16; cute cooking 122 -> 26, 119 -> 17; food truck simulator 47 -> 18, 45 -> 19; cozy cooking games 84 -> 29, 50 -> 17; waffle maker nowhere -> 17, 12; relaxing bakery nowhere -> 25, 19; Vietnam cozy bakery 46 -> 13, bakery simulator 87 -> 23. Lost: food truck tycoon (Indonesia, 64), cafe tycoon (both), pastry (Indonesia).
- Philippines: food truck simulator 52 -> 32, waffle maker nowhere -> 16, relaxing bakery nowhere -> 25. UK: cozy food truck 13 -> 1, waffle maker nowhere -> 105, food truck simulator nowhere -> 172.
- The large words still nowhere. New names often stand high in their first days and settle later: nothing is decided before 27 January.

Not store changes, but live at the same time (they can move the numbers): shop prices about double, chapter 2 a little more patient, ten small fixes.
Also running: the icon-only test (with Apple since 30 December), the App Store event to 27 January.

## 8. What changed in this plan, and why

| Day | Change | Why |
| --- | --- | --- |
| 30 December 2026 | The plan is made. Rating question stays after day 3. Names: two at once, by country | The owner's words above and their note on card `mk44` ("3 no change. after day 3 is fine", "go with your pick in this release") |
| 30 December 2026, 12:15 pm | Approved; the project is left to me; a section for a new session (9) | The owner's tick `cur.plan46.ok` and their chat line (top of this file) |
| 30 December 2026, 8:45 pm | Option 3 has a draft (larger words, another first video scene); option 3b is new. Pictures may go out in the same release as a name: the name is judged by places and by the people who see us in Search, the pictures by page views and downloads per 1,000 | First look at the search lists beside 107 other apps |
| 31 December 2026, 2:45 pm | Sprite work may go on during the pause, on the owner's list; my proposal on report card `spr50` (`qa.spr50.good`, `.note`): every day at 1 pm, 6 pictures (ChatGPT 2, Gemini 4) = 12 small things, or 6 table items, or 2 customers, or 1 room. Starts when the list is in chat; nothing goes into the game before they pick it | The owner in chat: "another thing i want to do while we are on pause of developemnt - since gpt and gemini has quota ... i think we can do sprite works everyday, first tell me how many sprites everyday and when we should do that, i wil give you al ist of things i want to create" |
| 31 December 2026, 6:20 pm | The list: **concept art for chapter 4**, a coffee shop on a busy street, every day, drawn by ChatGPT and Gemini in our style, on the report each day. Day 1 drawn the same evening; job at 6:45 pm (ChatGPT's pictures come back 24 hours after the first). `Docs/chapter4-art.md` | The owner in chat: "start working with GPT and Gemini to design all kinds of images for chapter 4 ... We can just use up the quota every day" |
| 31 December 2026, 1:30 pm | No release by the calendar; shop prices stay; days 4 to 7 and the larger words are for the next release | The owner in chat: "no need to release right away, keep mornitoring, if more changes needed, we will release", and the ticks `cur.bal48.no`, `cur.bal40.ok`, `mk.mk47.good` |
| 31 December 2026, noon | Every daily card shows the day's players one by one | The owner in chat: "for the daily analysis, show me player by plaer so i know how each play plays, like which day etc, what version etc." |
| 31 December 2026, 10:30 am | 2026.12.30 is live; both names are read on 27 January 2027 | Live 30 December, 9:22 pm PST, plus 28 days |
| 30 December 2026, 2:20 pm | The daily analysis is a standing ask, also after 5 January, and is on the report before noon; two-week charts always stand in Analysis | The owner in chat (section 3) |
| 1 January 2027, 8:20 pm | Option 8 (ask Apple) has a text and waits for the owner; 8b (iPhone Duo pictures) is new; option 4 read: nothing to see yet | `Docs/watch-week.md`, "Browse and being featured" |

## 9. If the session is lost: a new session picks up here

The owner asked for this on 30 December 2026 ("add these to docs in case we lose this session").

**Where to work and what to read.** `/Users/betzthebest/Desktop/Sept/FoodTruckCafe/.claude/worktrees/recipe-flow` (branch `worktree-recipe-flow`; `FoodTruckCafe/` itself
is main and far behind). There: `Docs/MANUAL.md` section 1 (state, the owner's rules), this file, `Docs/watch-week.md` (to 5 January 2027), `Docs/analysis.md`.
The memories `handoff-xmas-release`, `standing-plan-until-chapter4`, `app-store-page-aso` say the same in short.

**The state on 31 December 2026, 2 pm PST.**

- Live: **2026.12.30 (1)** since 30 December, 9:22 pm PST, with both names and header E3. With Apple: **the icon-only test** (`eb546df4-470f-415b-b0b0-3673d9a4e30f`). The store event runs to 27 January 2027.
- Open with the owner: (1) a yes typed in chat before `Desktop/Sept/To delete 2026-12-29` (48 GB) is deleted for good; (2) would they post short videos or a text
  under their own name: asked again on 2 January with a finished draft; (3) card `mk49`: the finished set r39 and the video (`mk.mk49.good`); (4) chapter 4's drawings, cards `c4shop`, `c4d1` and `c4d2` (`c4.*`). No release for now (their words above, section 3).
- The report: Next as above, Current empty, MVP two lines, Marketing: card `mk49`.
- **On the branch, not in 2026.12.30** (30 December, 3:35 pm): chapter 1's days 4 to 7 get orders of four more slowly (`Docs/balance-20-days.md` Round 7). The owner ticked "Good, keep it" on 31 December; goes out with the next release, with the store pictures and video r39.
  Since 1 January also chapter 2's days 2 to 7 (Round 8), card `bal41` (`cur.bal41.ok`, `.no`, `.note`).
  The live game is commit `7915c722`; a fix release starts from the branch's tip and so carries both changes.

**When a release goes live** (`asc_release.py <version> status` says READY_FOR_DISTRIBUTION; done for 2026.12.30 on 31 December 2026, only point 3's daily `ranks.py` runs on, to 6 January):

1. The header: the live version page shows "1 of 1 Header Asset" (own Chrome tab, never the owner's), or without a sign-in the public page's data (`"uber"`, `Docs/ios-testing-and-release.md` section 6, 2026.12.30). If not: `header_E3_upload.png` again and Publish (the owner's
   standing yes covers that same header only).
2. The name each country shows: `https://itunes.apple.com/lookup?id=6755611355&country=us` (then `gb`, `ph`, `ca`, `au`), field `trackName`. Canada and Australia
   were not verified beforehand: write into section 7 which name they got.
3. Section 7: the live day; the read day is 28 days later. `python3 -I Docs/tools/analysis/ranks.py` once a day for a week, then weekly.
4. `Docs/MANUAL.md` section 1, the release record in `Docs/ios-testing-and-release.md` section 6, `Docs/analysis-log.md` section 2, `Docs/TODO.md`, the report's
   first line and Next, the memory `handoff-xmas-release`. One chat line to the owner.

**What comes, in order.** To 5 January: the topics of `Docs/watch-week.md`; 5 January: the two summaries, the 3 pm and 8 pm jobs deleted. From 11 January: the Monday
review (section 3). About 20 January: a proposal for the next store event, since the cabin event ends on 27 January (an event needs the yes in chat and Apple's
review). 27 January 2027, 28 days after 2026.12.30 went live: the read of both names (4.3), one card, and with it the proposal for the next release (the yes in chat). Chapter 4: concept art
every evening (`Docs/chapter4-art.md`); building only when the owner starts it.

**The jobs.** They live only inside a session and end by themselves after 30 days: `CronList`, and create what is missing with `CronCreate` and the texts below
(local time; they fire up to 30 minutes late).

`31 9 * * *`, every day, with the weekly review on Mondays:

```
Food Truck Cafe, daily NUMBERS round, about 10 am Pacific. The owner approved the plan on 30 December 2026 ("the plan is good, i will leave this project to you now ... you can continue to do things whenever you want to"): read Docs/plan.md sections 2, 3, 6, 7 and 9 first; to 5 January 2027 also Docs/watch-week.md. Work in /Users/betzthebest/Desktop/Sept/FoodTruckCafe/.claude/worktrees/recipe-flow, not main. Follow Docs/analysis.md: the last WHOLE UTC day (4 pm to 4 pm Pacific, 5 pm in summer time), not the day still running; all checks C1-C10, real counts and per 1,000 impressions, players by app version. The owner reads the report once a day around noon (30 December 2026: "i will review this project's report once a day, around noon time. so i still want you to do daily analysis so i can see the game performance"): the report is updated before 11:45 am, with everything that waits for them on Next, "You". Read the report's ticks first and act on them, replace the Analysis card with the newest one, with every player of the day one by one in it (31 December 2026: "for the daily analysis, show me player by plaer so i know how each play plays, like which day etc, what version etc."; X1, X2, X3 of players.sql, then `python3 -I Docs/tools/analysis/dayplayers.py <UTC day>` between <!--PLAYERS--> and <!--/PLAYERS-->), write the day's row into table 3.2 of Docs/analysis-log.md and then run `python3 -I Docs/tools/analysis/glance.py` (the two-week charts above the card; they always stay), keep the important notes on the Player data page (Docs/player-data/notes.json, players.py), add the entry, rows and findings to Docs/analysis-log.md, update only the changed files of the report, commit and push the branch. Watch the balance triggers of Docs/plan.md section 6 (the shop prices doubled with 2026.12.30: read the first ten players past day 6) and the downloads.
On a Monday from 11 January 2027 also the weekly review of Docs/plan.md section 3: the due reads of section 7, the triggers of section 6, the options of section 5 in order again, the plan corrected (section 8), one card on the report.
Change nothing in the store beyond the next lines; anything else on the store, any post, message, account or money needs a yes the owner types in chat. If a site is signed out, ask the owner on the report to sign in and go on with the rest (Apple's numbers are then added in the 3 pm round, or as soon as they are signed in).
Look once at Apple: `python3 -I Docs/tools/asc_ppo.py status --icons` (the icon-only test, id d4ed33ee-dbbf-4d30-ab92-19b8a10645c6, with Apple since 30 December 2026): approved without a startDate: `asc_ppo.py start --icons` (the owner's yes of 28 December 2026). `python3 -I Docs/tools/asc_event.py status` (event 6851866704, to 27 January 2027). Release 2026.12.30 is live since 30 December 2026, 9:22 pm PST, with two store names (US page and all other countries): `python3 -I Docs/tools/analysis/ranks.py` once a day to 6 January 2027 (about 20 minutes, run it in the background), then on Mondays; the names are read on 27 January 2027 (Docs/plan.md 4.3). Still waiting: one short line. Approved or running: the report's Next "Me" and Marketing lines, the docs, the memories handoff-xmas-release and icon-product-page-test. Rejected: Apple's words (read only) and a proposal in the report's Next; send nothing again without the owner's word. NEVER use `asc_release.py cancel` (it cancels every waiting submission). This job ends by itself after 30 days: on its last run create it again with the text in Docs/plan.md section 9. In chat one line with the link.
```

`33 14 * * *`, to 5 January 2027:

```
Food Truck Cafe, daily BALANCE round, about 3 pm Pacific, to 5 January 2027 (the owner, chat, 29 December 2026: "monitor the player data, try to analyze our game balance ... a few times a day and for several days"; 30 December: "the plan is good, i will leave this project to you now"). Work in /Users/betzthebest/Desktop/Sept/FoodTruckCafe/.claude/worktrees/recipe-flow, not main. Read Docs/watch-week.md first (rules, today's balance topic, "How a round goes"), Docs/plan.md section 6 and Docs/balance-20-days.md. Report ticks first and act on them (the owner reads the report around noon, so their answers of the day are there now); if the morning's analysis lacked Apple's numbers and App Store Connect is signed in now, add them first. Do today's topic with the real players' data (Unity SQL page, Docs/analysis.md) and, where it helps, the robot in the worktree's own window-less editor (never the owner's editor); balance numbers may be tried on the branch, tested and told as now -> then. Nothing on the store, no release, no post, no money. Write the one card `bal40` in the report's Current (newest finding on top, older days one line each, few plain words, a small chart or picture where it helps), the log line in Docs/watch-week.md, findings in Docs/analysis-log.md or Docs/balance-20-days.md; commit, push the branch, update only the changed files of the report. A question only when it is the owner's to decide: in Next, with boxes. In chat one line with the link. On 5 January 2027 write the summary; after that date do nothing and delete this job: the balance goes on in the Monday review (Docs/plan.md section 3).
```

`17 18 * * *`, every day, chapter 4's drawings: the text is in `Docs/chapter4-art.md` section 5.

`33 19 * * *`, to 5 January 2027:

```
Food Truck Cafe, daily MARKETING round, about 8 pm Pacific, to 5 January 2027 (the owner, chat, 29 December 2026: "try to come up with ways of marketing improvements ... a few times a day and for several days"; 30 December: "we just monitor and see how to improve marketing, how to improve impression, because impression drives the most"). Work in /Users/betzthebest/Desktop/Sept/FoodTruckCafe/.claude/worktrees/recipe-flow, not main. Read Docs/watch-week.md first (rules, today's marketing topic, "How a round goes"), Docs/plan.md sections 4, 5 and 7 and the memory app-store-page-aso. Report ticks first and act on them. Do today's topic: research on the web (sources with links; no project or person names and no personal details in searches or AI briefs), Apple's numbers when signed in, `python3 -I Docs/tools/analysis/ranks.py` (once a day at most). Drafts only: nothing on the store, no post, no message, no account, no money; each of those needs a yes the owner types in chat. Write the one card `mk47` in the report's Marketing (newest finding on top, older days one line each, few plain words, a picture or small chart where it helps; store texts never name counts of chapters or days and never promise what is not in the game), the log line and the findings in Docs/watch-week.md, a new or moved option in Docs/plan.md section 5; commit, push the branch, update only the changed files of the report. A question only when it is the owner's to decide: in Next, with boxes. In chat one line with the link. On 5 January 2027 write the summary with at most five proposals, best first, then delete the 3 pm and 8 pm jobs (CronList). Do not ask how to go on: the owner approved Docs/plan.md on 30 December 2026; the daily numbers go on, with the weekly review on Mondays.
```

