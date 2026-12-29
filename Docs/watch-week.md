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
- **A release already sent** (2026.12.29) goes live by itself; then the header check and the icon-only test back to Apple (the owner's yes of 28 December 2026).
- No new features, chapters or art in this week.

## Three rounds a day (session jobs, `CronList`; made again in a new session)

| About | Round | Where it is told |
| --- | --- | --- |
| 10 am | **Numbers:** the last whole UTC day (`Docs/analysis.md`), Apple's reviews | report, Analysis |
| 3 pm | **Balance:** the day's topic below, player by player | report, Current, card `bal40` |
| 8 pm | **Marketing:** the day's topic below | report, Marketing, card `mk40` |

| Day | Balance, 3 pm | Marketing, 8 pm |
| --- | --- | --- |
| Tue 29 Dec | none (the plan was made) | Search words: where are we found? Done in the afternoon (`Docs/tools/analysis/ranks.py`); the 8 pm round begins the next topic |
| Wed 30 Dec | The first players on the 20-day chapters: every day of theirs against today's star lines and the robots | Better search words: what a small game can win; a proposal for subtitle and keywords |
| Thu 31 Dec | The first ten minutes: where do new players leave, from the tutorial to day 4? | First sight: our icon, header and first three pictures beside the games shown for our words |
| Fri 1 Jan | The hard days: days without a star, second tries, who comes back after one | Countries: who sees us, who downloads, which languages would be worth a page |
| Sat 2 Jan | Chapter 3: does anybody miss a star? If not: harder lines, tried with the robot | Browse and being featured: why Apple shows us less, the nomination, the next event |
| Sun 3 Jan | Money: what is bought, what never, the doors, coins left over | Outside the store: short videos and communities, with one finished draft of each |
| Mon 4 Jan | Ads: where they show, who leaves on one, what a player brings | Apple Search Ads: what a small test would cost and could tell |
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
