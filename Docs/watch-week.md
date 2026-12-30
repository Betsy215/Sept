# The watch week: 30 December 2026 to 5 January 2027

The owner, in chat, 29 December 2026 (dictated): "I think we have come to a milestone where I think pretty much everything I wanted to change I have done. The next part would be adding chapters ...
but I don't wanna do that anytime soon ... during this time of a pause of development. I think we should monitor the player data, try to analyze our game balance and also try to come up with
ways of marketing improvements for this. We probably need some time, not just one day or two, but a few days ... I want you to have some kind of plan that you can do to it yourself automatically
and so for the next few days I'm gonna leave this project to you. You can ask me questions if you want directions or need help to make decisions. Also for your feedbacks, you can write them down
on the report for me to review. We can do this ... a few times a day and for several days."

## What I do alone, and what waits for the owner

- **Alone:** read the data, play tests with the robot in the worktree's own editor, research on the web, drafts, tools, docs, the report. Balance numbers may be tried on this branch
  (`feedback-balance-test-data-is-truth`), tested, and told as "now, then".
- **Waits for a yes typed in chat, each time:** anything on the store (texts, pictures, prices, a release, an event), any post or message to anybody, any money, any new account.
- **2026.12.29 is live** since 29 December, 10:27 pm PST; header checked, icon-only test back with Apple 30 December, 8:32 am (the owner's yes of 28 December 2026).
- No new features, chapters or art in this week.

## Three rounds a day (session jobs, `CronList`; made again in a new session)

| About | Round | Where it is told |
| --- | --- | --- |
| 10 am | **Numbers:** the last whole UTC day (`Docs/analysis.md`), Apple's reviews | report, Analysis |
| 3 pm | **Balance:** the day's topic below, player by player | report, Current, card `bal40` |
| 8 pm | **Marketing:** the day's topic below | report, Marketing, card `mk40` |

| Day | Balance, 3 pm | Marketing, 8 pm |
| --- | --- | --- |
| Tue 29 Dec | none (the plan was made) | Search words: where are we found? Done in the afternoon (`Docs/tools/analysis/ranks.py`). 8 pm: better search words, a proposal for name, subtitle and keywords. Done (`words.py`) |
| Wed 30 Dec | The first players on the 20-day chapters: every day of theirs against today's star lines and the robots | First sight: our icon, header and first three pictures beside the games shown for our words |
| Thu 31 Dec | The first ten minutes: where do new players leave, from the tutorial to day 4? | Countries: who sees us, who downloads, which languages would be worth a page (each brings its own 100 keyword letters; table below) |
| Fri 1 Jan | The hard days: days without a star, second tries, who comes back after one | Browse and being featured: why Apple shows us less, the nomination, the next event |
| Sat 2 Jan | Chapter 3: does anybody miss a star? If not: harder lines, tried with the robot | Outside the store: short videos and communities, with one finished draft of each |
| Sun 3 Jan | Money: what is bought, what never, the doors, coins left over | Apple Search Ads: what a small test would cost and could tell |
| Mon 4 Jan | Ads: where they show, who leaves on one, what a player brings | Second reading of all search places (`ranks.py`); open ends of the week; the drafts made ready |
| Tue 5 Jan | Summary: is the balance right, and what would I change? | Summary: at most five proposals, best first, each with effort and what to expect; the owner picks |

A topic may be swapped when the data asks for it (write why in the log below). About two downloads a day: a week brings some fifteen new players. That shows where single players get stuck; it does not
prove percentages. Say so with every number.

## How a round goes

1. `date`; ticks and notes of the report first (`db_get` doc `ticks/state`), act on them; this file's log.
2. The topic. Real counts first; sources with links for anything read on the web; guesses named as guesses.
3. The report: ONE card per round kind (`bal40`, `mk40`), the newest finding on top with a picture or small chart where it helps, older days as one line each. A question to the owner only when it is
   theirs to decide: in Next, with boxes. Few words, plain, "now, then".
4. One line in the log below; findings also in `Docs/analysis-log.md` (numbers) or here (marketing). Commit, push the branch, update the report. Nothing in chat but one line with the link.
5. Signed out of App Store Connect or Unity: ask on Next, go on with what there is.
6. Last round (5 January, evening): the summary card, delete the 3 pm and 8 pm jobs (the 10 am one goes on), ask the owner how to go on.

## Asked at the start (report card `plan40`)

- `cur.plan40.free` / `.test`: marketing without money only, or may a small paid test be among the proposals? (I go on without money until answered.)
- `cur.plan40.post` / `.nopost`: would the owner post short videos or a text I make, under their own name? (Drafts are made either way, 3 January.)
- `cur.plan40.note`: directions.

## Log

| When (Pacific) | Round | Found | Changed |
| --- | --- | --- | --- |
| 29 Dec, 2:40 pm | Marketing | First reading of `ranks.py`, 34 words in US, UK, Philippines (`Docs/player-data/ranks.json`): first for "food truck cafe" everywhere; 25 words not found anywhere (all of cooking, bakery, cafe, restaurant, cozy, cake "game"); the rest far down (food truck 108 / - / 83, food truck chef 58 / 152 / 41, cozy bakery - / - / 64, waffle - / - / 63, cozy cafe 173 / - / 86) | Card `mk40` |
| 29 Dec, 8:03 pm | Marketing | Small "cozy" searches are open to a game of our size, and there the words stand in the game's NAME; ours has 15 of 30 letters free. Proposal below | Card `mk40` (boxes `mk.mk41.cooking/.bakery/.keep/.none`), `words.py`, `Docs/player-data/words-2026-12-29.json`, eight words more in `ranks.py`; topics moved up a day |

## Marketing findings

### Better search words (29 December, evening)

**The proposal (waits for the owner's tick, then a yes in chat, then a release; nothing is on the store):**

| Field | Now | Then (my pick) | Or |
| --- | --- | --- | --- |
| Name, 30 | Food Truck Cafe (15) | **Food Truck Cafe: Cozy Cooking** (29) | Food Truck Cafe: Cozy Bakery (28) |
| Subtitle, 30 | Cozy Cooking & Bakery Tycoon (28) | **Cute Bakery & Coffee Shop Sim** (29) | Cute Cooking & Coffee Shop Sim (30) |
| Keywords, 100 | restaurant,kitchen,chef,coffee,dessert,cake,pastry,diner,cute,sweet,waffle,ice,cream,time,management (100) | `kitchen,restaurant,chef,simulator,tycoon,barista,waffle,ice,cream,cookie,maker,baking,dessert,cake` (98) | the same |

"Keep the name": then subtitle and keywords as in "then", with "cozy" and "cooking" put into the keywords for "dessert" and "cake". The label under the icon on the phone (Unity's product name) stays "Food Truck Cafe".

**Why (112 words read in the US and the Philippines, `words.py`; middle number of ratings of the first ten games, US):** cooking games 130,702; restaurant games 140,973; bakery games 22,853; time management games 17,017;
against cozy cafe 102, cozy cooking 26, cozy baking 29, cozy bakery 1, waffle game 17, barista game 120, coffee shop simulator 72, cozy coffee shop 135. For cozy cooking, cozy cafe and cozy bakery the US first tens hold 19 games
with fewer than 100 ratings; 16 of them have both words in the name (Philippines 6 of 17, so the name is not the only way). Ours: cozy cooking not found, cozy bakery not found (Philippines 64), cozy cafe 173 (86), although "Cozy Cooking & Bakery Tycoon" has been the subtitle since
8 December. Where "food truck" from our name meets "cozy" from the subtitle ("cozy food truck") we are 4th in the US and 2nd in the Philippines.
- **Why cooking and not bakery:** Apple's suggestion list gives "cozy cooking" and "cozy cooking games" themselves, but for "cozy bakery" only names of games. Popularity (free checker of appalize.com, 5 to 100): cozy cooking about 20, cozy cafe 12, cozy bakery 11, all three estimates with wide ranges;
  Apple's own scores: cooking games 66, cozy games 54, offline games 71. So these are small searches.
- **What renaming did for others:** [2,910 title edits](https://appsigma.io/blog/new-word-in-app-title-ranking-timing): 16.2 % of the searches completed by a new name word reached the first 250 within 28 days, 10.2 % without one; the gain is in the first 50, none in the first ten; 4,756 subtitle-only edits showed no gain.
  [One small app](https://crintech.pro/en/blog/aso-nombre-crinly/) went from 15 to 89 downloads in two weeks after a new name, subtitle and keywords (one case, not a promise).
- **How long:** new words are read within about a day, the place settles in [two to four weeks](https://trysonar.app/blog/how-long-app-store-keyword-changes-take); so judge four weeks after the release with `ranks.py`, and change words at most once a month.
  A good result: found in the first 50 for "cozy cooking" and "cozy cafe" in the US. A bad one: "food truck tycoon" (27 now, "tycoon" moves from the subtitle to the keywords) falls away and nothing comes in.
- **Rules:** Apple reads name, subtitle, keywords and category ([App Store search](https://developer.apple.com/app-store/search/)); a name is at most 30 letters, no other games' names, no irrelevant words ([guideline 2.3.7](https://developer.apple.com/app-store/review/guidelines/)); Apple also advises against
  generic names, a small risk of a rejection. Text in screenshots: Apple does not say it is read; [a test of 64 phrases](https://www.consultmyapp.com/blog/-is-apple-now-indexing-screenshot-titles-on-the-app-store) found no good sign of it.
- **This changes my advice of 5 December** ("no need to fill the name"): then a guess from reading, now our own reading of the first tens.

**Left for later rounds:**
- **"offline"** (Apple's score 59, "offline games" 71): not winnable in the US, maybe in the Philippines ("cozy offline games": six small games in the first ten). The code never waits for an ad, so the game should play without internet; play it once without a network before the word is used. Players without internet see no ads.
- **More room:** every extra language page brings its own name, subtitle and keywords. By a [2022 test](https://www.apptweak.com/en/aso-blog/how-to-benefit-from-cross-localization-on-the-app-store) the US store also reads Spanish (Mexico), and the Philippines, Vietnam, Indonesia, Malaysia, India and Thailand read English (UK). For 31 December.
- **Gingerbread and Christmas cookie words** are easy and in the game (chapter 3), but only from October on.

