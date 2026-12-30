# The plan until chapter 4: watch, be seen, keep the balance

Started 30 December 2026. The owner, in chat that day: "for this game, i am not going to do much besides we monir analysis, do changes for
marketing and game balance, so i wnat you to keep a plan for these, expand our options, change our plan based on player data." and "the next
big change would be chapter 4, but before this, we just monitor and see how to improve marketing, how to improve impression, because
impression drives the most." In the report's note of the same hour: "i want a future plan so we can pick the best name based on analysis
data, is there harm to change the app name back and forth? ... we already have osme plan for analysisp layer data etc, add this to that plan,
so future releases we know what to do"; and for the page for Asia: "I also want this in future plan so we monitor and change it dynamically".

This file is that plan. It is Claude's to keep: brought up to date at every weekly review and whenever a read changes it (section 8 says what
changed and why). How the numbers are read: `Docs/analysis.md`; the record: `Docs/analysis-log.md`; the balance record: `Docs/balance-20-days.md`;
the release steps: `Docs/ios-testing-and-release.md`; the first week of rounds: `Docs/watch-week.md`.

## 1. The aims, in this order

1. **More people see the game** (impressions). Downloads follow them: the page turns about 11 to 12 of 1,000 into downloads since October, whatever we did (F41).
2. **More of those who see it download** (first sight: icon, name, first pictures; then the page).
3. **Those who come stay**: the balance holds its aims (section 6) and nobody is lost to a flaw.

Chapter 4 is the next big change (`chapter4-city-coffee-truck` in memory; one card on the report). Until the owner starts it: no new features,
chapters or art; only store changes, balance numbers and fixes of real bugs.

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

## 3. The rhythm

| When | What | Where it is told |
| --- | --- | --- |
| Every day, 10 am Pacific | The numbers of the last whole UTC day (`Docs/analysis.md`) | report, Analysis; Player data notes |
| To 5 January | Balance at 3 pm, marketing at 8 pm (`Docs/watch-week.md`) | report, cards `bal40`, Marketing |
| From 6 January, every Monday (proposed 30 December, box `cur.plan46.monday`) | **The weekly review:** due reads of section 7, the balance triggers of section 6, the options of section 5 put in order again, this plan corrected | report: one card; section 8 here |
| About every four weeks, and only when a read says what to change | **A release:** at most one store change a page, the balance changes that are tested, fixes | report Next; the yes in chat |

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
  and most other stores. So "the page for Asia" is the page of nearly every country but the US. To check after the first release with it: the name
  Apple shows in Canada and Australia (`itunes.apple.com/lookup?id=6755611355&country=ca`).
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
| 1: 2026.12.30 | **Cozy Cooking: Food Truck Cafe** / Cute Relaxing Bakery Simulator | **Food Truck Cafe Simulator** / Cute Bakery & Cookie Maker | 28 days after live |
| 2: about February | The weaker page takes a name built like the stronger one (searched words first, or the game's name first), in its own words. The stronger page keeps its name; one word of its line below or hidden words may change | | 28 days after |
| 3: about March | The same again | | 28 days after |
| Then | The name that holds stays until chapter 4, whose release may carry a new line below | | |

Candidates in waiting (letters): Cozy Cafe: Cooking Simulator (28), Cozy Bakery: Food Truck Cafe (28), Food Truck Cafe: Cozy Bakery (28), Cute
Cooking: Food Truck Cafe (29), Food Truck Cafe: Cooking Sim (28), Cozy Food Truck Simulator (25). Words in waiting for lines and hidden words:
sweet, bread, tycoon, chef, picnic, offline, calm, chill, casual, restaurant, cake, pastry.

### 4.5 The other page: what is watched and what moves

- Every Monday, by country (Philippines, Vietnam, Indonesia, Thailand, Malaysia, India, UK): people who saw us in Browse and in Search, downloads; places in ph, id, vn, gb.
- At each round `words.py read` for ph and id on the page's words: a hidden word that brought no place after 28 days gives its letters to the next one in waiting.
- If one country carries the page, a page in its own language is the next step (section 5, number 2).
- Hidden words now: `cozy,cosy,cooking,relaxing,waffle,barista,coffee,shop,dessert,cake,picnic,offline,ice,cream,baking` (98). "cosy" is the British spelling, added on 30 December.

## 5. More ways to be seen (the options, best first; put in order again every Monday)

| # | Option | What it could bring | What it costs | State, next step |
| --- | --- | --- | --- | --- |
| 1 | Names, lines below, hidden words, page by page | Search in every country | texts, a release | round 1 goes with 2026.12.30 |
| 2 | More language pages: Vietnamese, Indonesian, Thai; Spanish (Mexico), whose words Apple also reads in the US store | 160 more letters a page; searches in the country's own language | texts only (the US pictures show); the game stays English, the page must say so | read on 31 December (countries and languages), then proposed |
| 3 | First sight in lists: icon, first three pictures, the video's first seconds | more taps for the same impressions; Apple is said to show more of what gets tapped (not documented) | pictures; the icon test must end first | icon test with Apple; round of 30 December, 8 pm |
| 4 | The next App Store event | a card in search and on the page; can be featured | needs something timely in the game (the owner's decision) | "Winter Cabin Cafe Opens" runs to 27 January: read its numbers on 1 January |
| 5 | Outside the store: short videos, cozy game communities | people who search the name, downloads that lift Browse | the owner's account and yes; a finished draft from me | asked again 2 January, with a draft |
| 6 | Ratings (2 in the US) | Apple counts them in search; people trust them | the owner keeps the question after day 3 (30 December) | 3 January: what else is free |
| 7 | Keeping new players (tutorial on iPad, F42; balance) | more who play on, more ratings | fixes, robots | 31 December, balance round |
| 8 | Ask Apple to feature the game | Browse | a form, three weeks ahead | with chapter 4, or with a strong event |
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
| Days that end without a star | the same day does so for three of five players, or two players leave right after one | that day's line or patience |
| Where new players stop (tutorial steps, days 1 to 4) | three in a month at the same place | the place itself (first: step 4 on an iPad, F42) |
| The shop | a player owns all cards of a chapter before day 14; or three players pass day 6 with coins for a card and buy none | prices (round 6 doubled them on 30 December: the first read is the next ten players past day 6) |
| The doors | players hold 25 stars for three days and lack the coins; or the door opens after day 18 | the door's coins, the star lines |
| Chapter 3 (F38: too easy before 2026.12.28) | its first ten player-days on the new lines | its lines |
| Ads | a player closes the app on an ad twice | when the ad comes |

## 7. The log of store changes (one row before each goes out)

| Live | Page | What changed | Aims at | Before | Read on | Result |
| --- | --- | --- | --- | --- | --- | --- |
| 2026.12.30, submitted 30 December 11:48 am PST; live day to be filled in | US (English US) | Name Food Truck Cafe -> Cozy Cooking: Food Truck Cafe; line Cozy Cooking & Bakery Tycoon -> Cute Relaxing Bakery Simulator; hidden words: out restaurant, cake, pastry, diner, time, management (cute moved to the line); in shop, tycoon, barista, cookie, maker, baking, bread | cozy cooking, cozy cooking games, cozy bakery, cute cooking, relaxing cooking, bakery simulator, cooking simulator, cozy sim | `Docs/player-data/ranks.json`, reading of 30 December; Search and Browse by week in `Docs/analysis-log.md` | live day + 28 | |
| the same | All other countries (English UK, new) | A page of its own: Food Truck Cafe Simulator / Cute Bakery & Cookie Maker; hidden words of its own (4.5) | food truck simulator, cafe simulator, bakery simulator, cookie maker, cute bakery, waffle maker; Browse in Asia | the same; Browse by country and week, F43 | live day + 28 | |

**The places before** (`ranks.json`, reading of 30 December 2026, 19:59 UTC, the old name still live; us / gb / ph / id / vn, "-" = not in the first 200):
food truck cafe 1 / 1 / 1 / 1 / 1; cozy food truck 4 / 13 / 2 / 3 / 2; cozy cooking games 93 / - / 13 / 84 / 50; cozy cooking - / - / - / - / 172; cozy bakery - / - / 64 / 68 / 46;
cute bakery - / - / 40 / 40 / 37; food truck simulator - / - / 52 / 47 / 45; bakery simulator - / - / 122 / - / 87; cozy cafe 173 / - / 86 / 188 / 72; food truck chef 58 / 152 / 41 / 63 / 35;
food truck - / - / 83 / 165 / 4 (the US had 108 the day before). Nowhere: cooking simulator, cafe simulator, cookie maker, waffle maker, cozy sim, relaxing cooking, relaxing bakery. 65 places of 280 in all.

Not store changes, but live at the same time (they can move the numbers): shop prices about double, chapter 2 a little more patient, ten small fixes.
Also running: the icon-only test (with Apple since 30 December), the App Store event to 27 January.

## 8. What changed in this plan, and why

| Day | Change | Why |
| --- | --- | --- |
| 30 December 2026 | The plan is made. Rating question stays after day 3. Names: two at once, by country | The owner's words above and their note on card `mk44` ("3 no change. after day 3 is fine", "go with your pick in this release") |
