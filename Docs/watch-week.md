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
| 8 pm | **Marketing:** the day's topic below | report, Marketing, card `mk47` (`mk44` on 30 December, `mk40` before) |

| Day | Balance, 3 pm | Marketing, 8 pm |
| --- | --- | --- |
| Tue 29 Dec | none (the plan was made) | Search words: where are we found? Done in the afternoon (`Docs/tools/analysis/ranks.py`). 8 pm: better search words, a proposal for name, subtitle and keywords. Done (`words.py`) |
| Wed 30 Dec | The first players on the 20-day chapters: every day of theirs against today's star lines and the robots | First sight: our icon, header and first three pictures beside the games shown for our words |
| Thu 31 Dec | The first ten minutes: where do new players leave, from the tutorial to day 4? | Countries: who sees us, who downloads, which languages would be worth a page (each brings its own 100 keyword letters; table below) |
| Fri 1 Jan | The hard days: days without a star, second tries, who comes back after one | Browse and being featured: what is left after 30 December ("More impressions" below): does the event bring anything, the "You Might Also Like" lists, the nomination |
| Sat 2 Jan | Chapter 3: does anybody miss a star? If not: harder lines, tried with the robot | Outside the store: short videos and communities, with one finished draft of each |
| Sun 3 Jan | Money: what is bought, what never, the doors, coins left over | More ratings (we have 2 in the US): when and how the game asks, what other small games do, all free. (Was: Apple Search Ads; the owner ticked "Only free things", 30 December) |
| Mon 4 Jan | Ads: where they show, who leaves on one, what a player brings | Second reading of all search places (`ranks.py`); open ends of the week; the drafts made ready |
| Tue 5 Jan | Summary: is the balance right, and what would I change? | Summary: at most five proposals, best first, each with effort and what to expect; the owner picks |

A topic may be swapped when the data asks for it (write why in the log below). About two downloads a day: a week brings some fifteen new players. That shows where single players get stuck; it does not
prove percentages. Say so with every number.

## How a round goes

1. `date`; ticks and notes of the report first (`db_get` doc `ticks/state`), act on them; this file's log.
2. The topic. Real counts first; sources with links for anything read on the web; guesses named as guesses.
3. The report: ONE card per round kind (`bal40`, `mk44`), the newest finding on top with a picture or small chart where it helps, older days as one line each. A question to the owner only when it is
   theirs to decide: in Next, with boxes. Few words, plain, "now, then".
4. One line in the log below; findings also in `Docs/analysis-log.md` (numbers) or here (marketing). Commit, push the branch, update the report. Nothing in chat but one line with the link.
5. Signed out of App Store Connect or Unity: ask on Next, go on with what there is.
6. Last round (5 January, evening): the summary card, delete the 3 pm and 8 pm jobs (the 10 am one goes on). How it goes on is decided: `Docs/plan.md`, approved by the owner on 30 December ("the plan is good, i will leave this project to you now"): the numbers daily, a review every Monday from 11 January.

## Asked at the start (report card `plan40`)

- `cur.plan40.free` / `.test`: marketing without money only, or may a small paid test be among the proposals? **Answered 30 December: "Only free things".** No paid test among the proposals.
- `cur.plan40.post` / `.nopost`: would the owner post short videos or a text I make, under their own name? **Not answered** (30 December); asked again on 2 January, together with a finished draft to look at.
- `cur.plan40.ok`: **ticked 30 December, "The plan is good".** The card is off the report.

## Log

| When (Pacific) | Round | Found | Changed |
| --- | --- | --- | --- |
| 29 Dec, 2:40 pm | Marketing | First reading of `ranks.py`, 34 words in US, UK, Philippines (`Docs/player-data/ranks.json`): first for "food truck cafe" everywhere; 25 words not found anywhere (all of cooking, bakery, cafe, restaurant, cozy, cake "game"); the rest far down (food truck 108 / - / 83, food truck chef 58 / 152 / 41, cozy bakery - / - / 64, waffle - / - / 63, cozy cafe 173 / - / 86) | Card `mk40` |
| 29 Dec, 8:03 pm | Marketing | Small "cozy" searches are open to a game of our size, and there the words stand in the game's NAME; ours has 15 of 30 letters free. Proposal below | Card `mk40` (boxes `mk.mk41.cooking/.bakery/.keep/.none`), `words.py`, `Docs/player-data/words-2026-12-29.json`, eight words more in `ranks.py`; topics moved up a day |
| 30 Dec, 9:10 am | Asked by the owner | "why cozy?", "how do we increase impression in app store?", the trend since October. Browse brings four of five downloads and is what fades; the page converts the same; the game keeps new players better than in November (`Docs/analysis-log.md`, 30 December, F40, F41) | Cards `qatrend`, `qaimp`, `qacozy`; the plan ticked good, only free things; chapter 4 put away |
| 30 Dec, 10:05 am | Numbers | 29 December: 3 downloads after two empty days, 3 new (one played four days, two left at tutorial step 4), $0.46, the best day since November. In December four players stopped at that tutorial line, all on an iPad (F42): **31 December's balance round plays the tutorial at iPad size up to step 5**. The owner's own test: 7 buys in 6 days | Card `an1230`, notes on Player data; US 992c11 (Apple's check of 2026.12.29) left out from now on |

| 30 Dec, 10:25-11:05 am | Asked by the owner | "for next release, let's do change for markerting, combine your suggestin for marketin in one card ... for the game title change, tell me more in detail"; "do we curerntly ask player to rate the app? if not, do it". Asia lost the browsers (below); the rating question exists and works | One card `mk44` (boxes `mk.mk44.cooking/.bakery/.keep/.asia/.rate/.all/.note`) in place of `mk40`, `qaimp`, `qacozy`; card `qarate`; release card `new44` |
| 30 Dec, 11:05-11:40 am | Asked by the owner | "changes are good, update report, let's focus on the marteting part. for the name, i am ok changing it, but what is the best name to go with? besides cozy, what are other words that are good for marketing?" | Card `mk44`, part 1 rewritten: boxes `mk.mk45.cooking/.bakery/.short`, What's New `mk.mk45.newkeep/.newshort`; cards `new44`, `qarate` ticked and removed |
| 30 Dec, 11:15 am-12:10 pm | Asked by the owner | "how about simulation? bakery, cooking, relaxing, these are all fine, our game is relaxing too. what other words should we consider?", "and cute", "we can change food truck cafe if needed", "can we launch a/b testing for app name too?" | Card `mk44`, part 1 again: boxes `mk.mk46.test/.one/.cafe` in place of `mk.mk45.cooking/.bakery/.short`; test build 2026.12.30 (0) VALID on TestFlight |
| 30 Dec, 11:25 am-12:20 pm | Report note and chat | Note on `mk44`: "for item 1, go with your pick in this release, but i want a future plan so we can pick the best name based on analysis data, is there harm to change the app name back and forth? ... for 2, yes build it and I also want this in future plan so we monitor and change it dynamically. 3 no change. after day 3 is fine. for item 4 : i ticked. after all of these, when you are ready, submit this release"; ticks `mk.mk44.asia`, `mk.mk45.newshort`. Chat: keep a plan for monitoring, marketing and balance, expand the options, change it with player data; chapter 4 is the next big change, impressions first | **`Docs/plan.md`** (the standing plan; it takes over from this file on 6 January); store build 2026.12.30 (1) VALID; `asc_release.py` knows the name and a second language page; card `mk44` off, cards `rel46`, `plan46`, `qaname` on; the release waits for a yes typed in chat |

| 30 Dec, 11:46-11:50 am | The owner in chat: "send it" | Version 2026.12.30 created with both pages, build (1), reviewer notes, release after approval; header E3 read on the version page (US 1 of 1; the UK page uses the US header and pictures) | **Submitted 11:48 am PST**, submission `28c9f434`; report: cards `rel46` off, MVP cleared |

| 30 Dec, 12:15-12:40 pm | The owner: tick `cur.plan46.ok`; chat: "the plan is good, i will leave this project to you now, also add these to docs in case we lose this session. i will prediocally check in chat with you, you can continue to do things whenever you want to" | `Docs/plan.md` section 9 (for a new session: state, open asks, what comes, the jobs' texts); MANUAL; the three jobs made again with texts that name 2026.12.30 and the plan; the pointer in `Desktop/Sept/CLAUDE.md` | Card `plan46` off the report; baseline of search places saved (56 words, five countries) |

| 30 Dec, 2:20-2:45 pm | The owner in chat: "i will review this project's report once a day, around noon time. so i still want you to do daily analysis so i can see the game performance."; tick `qa.qaname.clear` | `glance.py` and its charts in Analysis; the 10 am job finishes before 11:45; docs | Card `qaname` off |
| 30 Dec, 3:03-3:35 pm | Balance | The first players on the 20-day chapters: three finished days (up to day 5), so days 13 to 20 are not tested by players yet. All store players: days 4 and 5 are the dip, three of eight stopped at day 4. **Changed for the next release:** chapter 1's days 4 to 7, orders of four 1 in 3 -> 1 in 10 (days 4, 5) and 1 in 5 (days 6, 7); model and robot agree (Round 7) | Card `bal40`: "Good, keep it" or "No, days 4 to 7 as they were" |
| 30 Dec, 8:03-8:45 pm | Marketing | First sight: our row in the search list beside 107 other apps. The words on our first pictures are about half as large as the others' (cabin picture: 4 points high in the list), the video's still picture is the same night scene as picture 2, and the video opens with three seconds of map. As a whole we are average: 1.83 % against 1.75 % (Apple, simulation games). "First sight" below | Card `mk47` with a draft: fewer words, twice as large, no new art; boxes `mk.mk47.good/.keep/.note`. Nothing on the store |
| 31 Dec, 10:01-10:40 am | Numbers | **2026.12.30 is live since 30 December, 9:22 pm**, two names on the store, header on. 30 December: 5 new players (Iraq to day 5, Nepal to day 4), 7 ads for less than a cent; the first ten first tries on the 20-day chapters average 2.0 stars, three of them with three. Apple's numbers added at 11:45 am, once the owner had signed in: 1,021 saw us, 9 downloads, the best day of December, before the new names. **For the 3 pm round:** has anybody played 2026.12.30 yet (nobody by 10 am); how many new players since 1 December stopped at "Swipe back to serve" (Malaysia b41e0b did); do the four downloads without a player turn up | Card `an1231`, notes on Player data |
| 31 Dec, 10:32-10:45 am | Marketing, early | First search places with the new names: up in the Philippines and the UK, no change yet where Apple's search still has the old name (Indonesia, Vietnam, part of the US). `ranks.py` now notes which version the answers show | Card `mk48` (`mk.mk48.seen`, `.note`) |
| 31 Dec, 11:40 am-12:00 pm | Balance, early (the owner in chat: "continue") | The first ten minutes: the tutorial loses 31 of 98 at many places, nobody seems stuck; the evening after day 1 loses 25 of 57, and all 15 who bought something there went on (F46). At the new prices nothing but candies is in reach after day 1 | Card `bal48`: Yoga coach 280 -> 150, `cur.bal48.yes` / `.no` / `.note`. **Left for 3 pm:** the tutorial at iPad size up to step 5, a picture of the first shop |
| 31 Dec, 12:00-12:20 pm | Asked by the owner | "for the daily analysis, show me player by plaer so i know how each play plays, like which day etc, what version etc." | "Player by player" in card `an1231`, by `dayplayers.py` and query X3; in every daily card from now on |
| 31 Dec, 1:26-1:55 pm | Asked by the owner ("check report") | Ticks: days 4 to 7 kept, shop prices kept, both analysis cards seen, larger words "Good". In chat: "no need to release right away, keep mornitoring, if more changes needed, we will release" | Store set and video r39 made, shop and map taken again; card `mk49` (`mk.mk49.good`, `.note`); nothing on the store |
| 31 Dec, 3:03-3:25 pm | Balance | The rest of "the first ten minutes": the tutorial played at iPad and iPhone size, nothing in the way (F42 closed); the first shop at the new prices photographed ($ 242 in hand, cheapest 280). Players of 31 December UTC until 3 pm: one new (UK 30da7e, 2026.12.30, left at step 14), US c7e187 (since 25 November, 2026.12.29) opened and closed. The four downloads of 30 December without a player have not turned up. No ticks since 1:25 pm | Card `bal40` (`cur.bal40.seen31`, `.note31`); nothing in the game; `Docs/tools/recipes/tut_sizes` |
| 31 Dec, 8:03-8:30 pm | Marketing | Languages: Vietnam, Indonesia and Thailand bring one in four downloads and see our page in English; 23 of 24 players in Vietnam have a Vietnamese phone, and players with a phone in another language get through day 1 as often as the English ones or more. App Store Connect signed out: Apple's numbers from the reads of 30 and 31 December. `words.py` counted no games outside English stores (fixed) | Card `mk50` with drafts of three pages (`mk.mk50.good` / `.no` / `.note`), for the first release after 27 January; asked to sign in for the 10 am round |
| 1 Jan, 10:01 am | Numbers | 31 December: three players, one new, no ad; Apple not read (signed out). Iraq ca851d had played 12 days on 30 December, not 5 (offline), and finished chapter 1's 20 days on 1 January, the first to do so; first player past day 6 at the new prices: four things owned after nine days, seven at the old prices | Card `an0101`; F48, F49; asked to sign in to App Store Connect. Search places, second reading: 95 of 280 (65, 77), 52 among the first 50 (26, 31); card `mk51` |
| 1 Jan, 2:05 pm | Apple's numbers of 31 December | The owner had signed in. 912 saw the game, 25 opened the page, 1 downloaded. The week: 3,390 against 1,750 people, downloads 17 against 16; Search 3,186 against 1,430, **Browse 233 against 359**. Read for tonight's topic: Browse a day in December 97, 103, 112, 128, 137, 115, 108, 128, 118, 106, 90, 91, 89, 60, 68, 63, 69, 56, 57, 48, 40, 47, 55, 56, 32, 29, 32, 35, 43, 36, 26; its countries 10-20 and 21-31 December: Vietnam 130 and 40, US 108 and 106, Thailand 75 and 17, Indonesia 69 and 35, Japan 58 and 21, Philippines 54 and 21. The event's page shows no numbers: it needs downloads from at least five accounts first | Card `an0101`, the two-week charts |
| 1 Jan, 3:03-3:50 pm | Balance | The hard days: 11 days without a star since 24 December, 9 played again, 2 players stopped there (F51). **Chapter 2 starts with a step:** both players who got there had no star on day 2, half a star on days 3 and 4 (F50). **Changed for the next release:** its days 2 to 7 grow as chapter 1's (Round 8). Few replay a day for more stars, 12 of 86 (F52): **for Sunday, with the money** | Card `bal41` (`cur.bal41.ok`, `.no`, `.note`); `bal40` of 31 December stays until it is ticked; Mechanisms page brought up to 2026.12.30 |

## Marketing findings

### Languages (31 December, evening)

App Store Connect was signed out at 8 pm, so Apple's numbers are those read on 30 and 31 December; the players come from Unity.

- **Who sees us, who downloads** (Apple, 2 November to 29 December; "saw us" from Browse + from Search; downloads from both, without the single ones Apple does not show): Philippines 1,602 + 4,263, 59 downloads; US 516 + 3,615, 44; **Vietnam 706 + 1,031, 25; Indonesia 370 + 1,094, 21;
  Thailand 382 + 812, 13**; Malaysia 187 + 769, 11; Hong Kong 200 from Browse, 5; Taiwan 180 from Browse, 4; Japan 271 + 291, 4; Saudi Arabia 95 + 232, 4; UK 128 + 222, 6. All together 237: Vietnam, Indonesia and Thailand are one in four. In 1 to 29 December their downloads were 12, 9 and 3, the US 21, the Philippines 13.
- **What language is their phone in?** The game notes it with every start (`userLocale` in `gameStarted`; found tonight, nobody had asked before). New players 28 October to 31 December (236; query L1 in `period.sql`): Vietnam 23 of 24 Vietnamese; Thailand 8 of 11 Thai; Indonesia 7 of 20 Indonesian, 13 English;
  Philippines 43 of 43 English; Malaysia 9 English, 3 Chinese, none Malay; Saudi Arabia 3 English, 2 Arabic; Spanish 1 in all, Japanese 3. Chinese 41 in all, 25 of them in China (where the game is off sale: accounts of other countries, and no ads reach them).
- **The English game does not stop them:** phones in another language (59, without Chinese) finished the tutorial 48, day 1 42, three days 14; English phones (136) 83, 66, 25. Few players, and countries differ in more than language; but there is no sign that English sends them away.
- **How Apple picks the page:** the table of [store languages](https://developer.apple.com/help/app-store-connect/reference/app-information/app-store-localizations/) gives English (UK) as the default for Vietnam, Indonesia, Thailand, the Philippines, Malaysia, India and Saudi Arabia, plus the country's own language. A phone in that language
  [sees the page in it, and its search words count in every country where the store knows the language](https://developer.apple.com/help/app-store-connect/manage-app-information/localize-app-information/). Hong Kong and Taiwan read Chinese (Traditional) first. The US store also knows Vietnamese, Spanish (Mexico), both Chinese, Korean, French, Arabic, Portuguese and Russian, so a Vietnamese page counts there too.
- **How crowded are the words** (middle ratings of the first ten, `words.py`, `Docs/player-data/words-2026-12-31-languages.json`; most are also what Apple suggests while somebody types; not the food truck ones and the Thai sweets one). Indonesia: toko roti (bakery) 3, toko roti simulator 2, masak simulator 11, kafe simulator 14, game toko roti 22, game kue 91; game masak 6,786. Vietnam: tiem banh (bakery) 91, game quan cafe 113,
  game quan an 135, nau an khong can mang (cooking without internet) 180; game nau an 3,902. Thailand: cooking without internet 82, sweets-making game 168, coffee shop game 488; cooking game 7,811. Hong Kong: food truck 1, bakery 24, cafe 436. Taiwan: cafe simulator 143, bakery 601. Japan 440 to 11,700. Spanish words in the US 6,700 to 159,000.
- **What others got:** [29 languages, one small app](https://trysonar.app/blog/ai-agent-app-store-localization-case-study): 19 downloads in the 30 days before, 90 after, 47 of 491 words in the first ten after two days (the app itself was translated too); [39 pages and 35 languages in the app](https://mwproducts.biz/en/2026/11/22/app-store-localization-results/): 18 to 115 in 14 days.
  And a warning: [changed search words in five languages](https://alperenguntekin.com/field-notes/breaker-keyword-swap-search-traffic), search fell by 47 % there while ten untouched ones rose: new pages add, rewriting a page that works takes away. Nobody has measured a page alone with an English game; one developer's advice is to
  [translate page and game together](https://dev.to/chobonggi3/shipping-five-small-android-apps-to-178-countries-alone-what-store-localization-actually-changed-c1i) because people leave otherwise. Our own players say the opposite so far (above).
- **Proposal:** Vietnamese, Indonesian, Thai. Texts, checked in length, read back into English by a second reader (another Claude; about twenty stiff places put right; no native speaker has seen them): `Docs/tools/store_texts/languages_draft.py`; each description says that the game is in English. What to expect, my guess: two or three downloads a week more (the three countries bring about seven a week).
- **When:** the first release after 27 January. Earlier, the pages would spoil the reading of the two names in Vietnam and Indonesia (and a little in the US). It needs no work in the game.
- **Later:** Chinese (Traditional) for Hong Kong and Taiwan (9 downloads from Browse, open words, but few Chinese phones there: 2 of 4). **Not worth it:** Spanish (one phone, crowded words), Malay (no phone), Japanese (crowded).

### First sight in the search list (30 December, evening)

- **What was compared:** the first ten for eight US words and six Philippine ones (the pairs the two new names aim at), 107 apps without us; icon and first three pictures from Apple's public search, letter sizes read by the Mac's text recognition.
  Scripts, the list and the readings: `Desktop/Sept/Store/firstsight_2026-12-30/tools` (outside git; the other games' pictures are not kept).
- **What a searcher sees of us:** icon, name (cut after about 22 letters), line, then [up to three pictures or videos](https://developer.apple.com/app-store/search/): the video first, then pictures 1 and 2. While browsing only icon, name and line.
- **The words are too small.** Height of the word line as a share of the picture's width: our first picture 0.064, the middle of the 16 games of the "cozy" and "cute cooking" lists that put words on an upright first picture 0.12 (0.04 to 0.21). In the list a picture is about 115 points wide: our capitals are 3.8 points high,
  Apple's smallest text for apps about twice that. On the iPad our notes are drawn at two thirds of that again (`final_r38.py`, NOTE_SCALE). Apple asks for [short phrases, legible text, and in search a purpose that is obvious at a glance](https://developer.apple.com/app-store/asset-best-practices/).
- **The same scene twice:** the video's still picture is at 5.01 s (`previewFrameTimeCode`), the night picnic, which is also picture 2. The beach, picture 3, is not in the row on an iPhone.
- **The video opens with the map** for 2.7 s, before any food or guest.
- **Draft:** the video starts with `rec38/c1day` ("Cozy cooking"), still picture in that part, the map near the end; pictures 1 "Decorate cookies", 2 "Scoop ice cream", 3 the night, "Serve day and night"; then "Unlock new chapters", "Upgrade your kitchen", "Your cafe journal", "Unlock new guests", "Make hot cocoa".
  Same takes, same note, letters 140 to 170 instead of 56 to 80. Measured the same way: 0.12 to 0.15. Made by `Store/firstsight_2026-12-30/row.py`. On a "good": `final_r38.py` -> r39 with these words, `cut_r38.py` -> r39 with the new order, all eight and the video shown on the report, then the next release (yes in chat).
- **What to expect:** little that can be measured. 2 November to 29 December, Apple: Search showed us to 14,970 and brought 45 downloads (3.0 per 1,000), Browse 5,775 and 192 (33). A test on Apple's page would need far more people than we have (its own examples: 154,000 to 2 million a side).
- **Icon:** 27 of 41 icons in the five US "cozy" and "cute" lists show a face (16 of them an animal), none a truck; in "food truck simulator" (Philippines) five of ten show a truck. Is a face better? The published tests point both ways: [robots lost 3.5 %, a brain won 8 %](https://developer.apple.com/app-store/product-page-optimization/);
  [a pumpkin beat a face by 9.3 %](https://splitmetrics.com/cases/mytona-app-icons-halloween-update). So nothing before the icon test (red or sky) has its answer. An idea for the one after: a guest of ours in the truck's window.
- **A winter picture first?** In [Apple's own example](https://developer.apple.com/videos/play/tech-talks/110349/) an all-year picture beat a Christmas one by 1.5 %, in December. Our cabin is part of the game all year; the draft puts the day picnic before it.
- **A video at all?** [A field experiment, 53 apps, 110,000 people](https://papers.ssrn.com/sol3/papers.cfm?abstract_id=4533039): 4.2 % fewer downloads with one; Apple's example 3 % fewer. For simulation games a better video brought 6.8 % in the App Store, better pictures 7.9 % ([SplitMetrics, 2021](https://f.hubspotusercontent10.net/hubfs/4980268/ASO%20Benchmarks%20and%20Mobile%20Trend%20Report%202021.pdf), averages of their own tests). No reason to take ours out.
- **For later:** one wide picture (3:2) in place of the three in the search list, iOS 27 only: 46 % of the people who saw us in December. It needs no release. The owner chose the header only (24 November), so it waits until the names are read.

### New pick after the owner's words (30 December, noon)

- **US: name `Cozy Cooking: Food Truck Cafe` (29), subtitle `Cute Relaxing Bakery Simulator` (30), keywords** `coffee,shop,kitchen,chef,tycoon,barista,waffle,ice,cream,cookie,maker,baking,dessert,sweet,bread` (96). This replaces the texts below.
- **Asia and UK (English UK page), as the second name of a test:** `Food Truck Cafe Simulator` (25), `Cute Bakery & Cookie Maker` (26), keywords `cozy,cooking,relaxing,waffle,barista,coffee,shop,dessert,cake,picnic,offline,ice,cream,baking` (93).
- **Why the searched words go first:** [4,372 US searches](https://asotool.dev/app-name-keywords), top-ten apps with the search in the name: 48.7 % first when the name starts with it, 12.1 % when it comes later; both-in-name pairs 56.3 % (their [December study](https://asotool.dev/app-store-ranking-factors)). They warn it is no proof. Against it: [Radaso's test](https://radaso.com/asomythbusters-experiments/experiment-is-it-worth-using-a-brand-name-in-the-app-title), no effect.
- **"Food Truck Cafe" stays, second:** the owner would let it go; we are first for it, the icon is a truck, five games already start with "Cozy Cafe", two with "Cozy Cooking" ("Healing ASMR", "Games: Taco Shop").
- **"Relaxing" is in:** the owner says the game is relaxing (I had left it out because of the clock).
- **More words read** (US / Philippines, middle ratings): simulation games 84,490 / 2,031, cooking simulation 10,130 / 1,027, bakery simulation 835 / 243, food truck simulation 492 / 146 (ours 76th and 41st without the word in our texts: the category gives it), relaxing games 63,296 / 4,459, relaxing cooking games 41,676 / 1,190,
  relaxing bakery 2,282 / 58, chill cooking 1,039 / 250, chill games 42,630, calm games 10,260, stress relief games 16,056, bread game 589 / 6, food simulator 2,403 / 70, baker game 13,086 / 3, breakfast game 9,303 / 12.
- **A/B test of names:** Apple's product page tests take icon, screenshots and preview only; custom product pages share the name too. Each language page has its own name, so two names can run side by side in different countries. Judge four weeks after the release: `ranks.py` in US, PH, ID, VN, GB, and Apple's impressions and downloads by country and source, each against its own four weeks before.

### The best name, and words besides "cozy" (30 December, before noon)

- **Pick stays "Food Truck Cafe: Cozy Cooking".** The owner is fine with changing the name; which one is open (card `mk44`). Second "Food Truck Cafe: Cozy Bakery"; third "Cozy Food Truck Cafe" (20 letters, never cut in the search list, but loses the pair "cozy cooking").
- **Apple's own suggestions** (`words.py hints`, US): "cozy coo" gives the plain searches "cozy cooking", "cozy cooking games", "cozy cooking asmr"; "cozy bak", "sweet bak", "happy coo" give only names of games; "cute coo" gives "cute cooking games", "relaxing coo" "relaxing cooking games"; "kawaii coo" no plain search.
- **Mood words in front of "cooking"**, middle ratings of the first ten, US / Philippines: cozy 26 / 14, sweet 212 / 440, little 967 / 108, yummy 1,727 / 21, happy 2,073 / 28, fun 5,546 / 757, kawaii 5,801 / 295, relaxing 7,646 / 373, tiny 9,564 / 20, cute 17,194 / 1,027, tasty 25,574 / 786; plain "cooking game" 159,325 / 6,273.
- **How much they are looked for** (US, 5 to 100; A = Apple's score, else the free checker's estimate): cozy games 54 A, relaxing games 51 A, cozy game 21 A, aesthetic games 36, cute games 20, kawaii games 20, cooking games 66 A, cooking game 26 A, cozy cooking 20, happy cooking 19, sweet bakery 11, cozy bakery 11, cozy cafe 12, barista game 13.
- **Other open searches in the US:** little chef 5 (for children), cooking asmr 27 and coffee maker 28 (not our game), dessert cafe 43 (we are 79th, Philippines 37th), chef simulator 107, sweet cafe 122 (156th). So "sweet" takes the place of "cake" in the hidden words:
  `kitchen,restaurant,chef,simulator,tycoon,barista,waffle,ice,cream,cookie,maker,baking,dessert,sweet` (99).
- **Is "cozy" worn out?** On Steam the word still grows (3.1 % of the games that earned over $100,000 used it in 2025, 0.5 % in 2020; [a collection of the studies](https://gameindustrylibrary.com/research/shared/68-are-cozy-games-gaining-popularity-demand-audience-releases-and-revenue-2020-to-2)); no such count for the App Store.
- Numbers: `Docs/player-data/words-2026-12-30-names.json`.

### The card for the next release (30 December, late morning)

- **Where the browsers went** (Apple's timeseries by country and source, weeks from Monday 9 November to 21 December): Philippines 775, 427, 167, 123, 61, 26, 13; Vietnam 27, 149, 183, 129, 94, 80, 25; Indonesia 26, 57, 101, 40, 77, 24, 28; Thailand 26, 50, 76, 82, 82, 36, 5; Malaysia 9, 30, 48, 32, 29, 14, 8;
  **US 31, 103, 75, 65, 71, 64, 76 (steady)**. Each Asian country showed us for some weeks, then stopped. Philippines, page views from Browse 447 to 8, downloads from Browse 17 to 0 a week.
- **A page "English (UK)":** Apple's [table of store languages](https://developer.apple.com/help/app-store-connect/reference/app-information/app-store-localizations) gives it as the default for the Philippines, Vietnam, Indonesia, Thailand, Malaysia, India, Singapore, the UK and most others; we have only English (US), which stands in for it. In these countries other
  words are open (`Docs/player-data/words-2026-12-30-asia.json`; middle ratings of the first ten): cookie maker 2 (PH), 3 (ID), 4 (VN), 2 (MY), 1 (IN); waffle maker 1 to 4; bakery simulator 1 to 7 (TH 335); food truck simulator 2 to 22, and we are already 45th to 75th.
  **Proposed:** name as on the US page; subtitle `Cute Bakery & Cookie Maker Sim` (30); keywords `simulator,waffle,barista,coffee,shop,dessert,cake,picnic,offline,ice,cream,baking,restaurant,kitchen` (100). "offline" is true: no script waits for a connection, a player from the Philippines played days 1 to 3 offline (15 December).
  Before `submit`: the icon test's treatment has no localization of its own, so it should follow both pages; Apple's rule about equal locales was between treatments. Look at the test's state after the release.
- **How the longer name looks:** the search list cuts a name at about 22 letters (independent [measurements](https://asogauge.com/blog/app-name-and-subtitle/) say 22 to 26; Apple gives no number): "Food Truck Cafe: Cozy...". The words behind the cut still count. The product page shows two lines. The label under the icon is `FoodTruckCafe` (no spaces; the build's display name), untouched.
  Ratings, installs and the numeric link stay; the name can only change with a version, and back with the next.
- **The rating question** exists since 19 November (`RatingPrompt`, once, first shop after day 3). Unity calls the old `[SKStoreReviewController requestReview]`; checked in a small scene-based test app on a simulated iPhone, iOS 27.2: the window comes (about 10 seconds the first time). Never in TestFlight (Apple). Ratings on 30 December: US 2, Indonesia 1, none in 15 other countries.
  **Proposed:** first ask after the first day with three stars from day 2 on, second ask when chapter 2 opens. Of 14 new players of 23 to 29 December, 7 finished day 3.
- **Left alone:** icon, pictures, video (the icon test), other languages (Vietnamese and Indonesian cooking words are not easier than English ones: game nấu ăn 3,902, game masak 6,786; tiệm bánh 91, toko roti 3), a nomination.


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

### More impressions (asked by the owner, 30 December, morning)

- **Two doors, very different:** Browse (Games tab, lists, charts, "You Might Also Like") 34 downloads per 1,000, Search 3. Browse fell from about 1,100 a week in November to 291 (F40). Apple's [definition of the sources](https://developer.apple.com/help/app-store-connect-analytics/acquisition/acquisition/).
- **In my order, all free:** 1. name, subtitle and keywords (`mk44`): [one small app](https://crintech.pro/en/blog/aso-nombre-crinly/), 1,163 impressions in the two weeks before, 3,984 after, no other change. 2. The store page in more languages: each its own name, subtitle, keywords;
  [a casual game](https://radaso.com/case-studies/how-to-triple-organic-impressions-and-installs-for-a-mobile-game-in-a-competitive-app-store-niche) 500 to 3,500 search impressions a day with ten countries' texts (an agency's own case); [a solo developer](https://dev.to/klukyanov/aso-on-my-own-apps-what-actually-moved-app-store-impressions-in-a-month-4jpi) moved his US and Europe share from 3 to 68 % (ads mixed in at the end). 3. Ratings
  (2 in the US): [Apple sorts search](https://developer.apple.com/app-store/search/) by text and by downloads, ratings and reviews. 4. The event, live since 29 December. 5. A nomination [at least three weeks ahead](https://developer.apple.com/help/app-store-connect/manage-featuring-nominations/nominate-your-app-for-featuring/), with the next chapter.
- **Small or not now:** Remove Ads promoted on the page ([it can show in search](https://developer.apple.com/app-store/promoting-in-app-purchases/); needs a picture and the store's purchase hook in the game); [custom product pages with keywords](https://developer.apple.com/app-store/custom-product-pages/) show another page for a search we are already in, so they help the choice more than the reach.
- **Does not help:** more releases (search impressions of a day, hardly a download).

### Why "cozy" (asked by the owner on `mk40`, 30 December)

Middle number of ratings of the first ten (US / Philippines; `Docs/player-data/words-2026-12-30.json`): cozy cooking 26 / 15, fun cooking 5,547 / 758, relaxing cooking 7,647 / 373, cute cooking 17,195 / 1,028; cozy cafe 103 / 43, sweet cafe 123 / 493, cute cafe 3,335 / 498, relaxing cafe 6,686 / 147, happy cafe 22,206 / 1,659.
Apple's own scores: cozy games 54, relaxing games 51, cute games about 20 (estimate). Told the owner what speaks against it: players who want "cozy" may not want a clock and impatient guests.
