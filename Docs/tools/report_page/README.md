> **30 December 2026 (owner reads the page once a day, about noon):** the day's analysis is up before 11:45 am; the card `glance` (two-week charts, between `<!--GLANCE-->` and `<!--/GLANCE-->`, written by `Docs/tools/analysis/glance.py`) always stands at the top of Analysis, the day's card below it.
>
> **24 December 2026 (owner):** every work item is one card in **Current** with its pictures, its choice boxes (my pick named) and one note box, kept together; no decisions card in Next. A note that says build / good / ok means: do it and delete the card. Done things are deleted. Next is the short You / Me grid.
>
> **27 November 2026:** Q&A is back (removed by mistake 26 Nov; the owner meant clear its read content). **28 November:** Chapter 3 pictures are capped at 300 px tall (`#ch3-sec`, owner: "too large, it's hard to view"); every picture on the page opens full screen on a tap (`#lightbox`). Chapter 3 is its own section after Current (owner: "move the chapter 3 section below current section"). Sections: Next, Q&A, Current, Chapter 3, MVP, Backlog, Analysis, Marketing (numbered 1 to 8; was 1 to 7). Answers to the owner's questions go in Q&A; cleared once read. **28 November:** Q&A has a `qa.clear` box ("Clear: I have read this section"): ticked, the page hides `#qa-body` at once; the next session deletes the cards inside `#qa-body` and sets `qa.clear` back to false (db_write) before adding new Q&A content. In tick lists write `<span><strong>Title</strong> rest</span>`, never `<b>` (it is styled as a 22 px letter column).

> **24 December 2026 (owner): seven sections: Next, Q&A, Current, MVP, Backlog, Analysis, Marketing.** The temporary release sections (Release, Game scene, Backgrounds, Sound effects, Objects) are gone, and so is Chapter 3 ("remove chapter 3 section"). "Move the visual things to visual tabs": finished pictures, store pictures and video live on `visuals.html` (chapter 3 = its section 10, with the owner's two reference pictures); "keep the things I haven't reviewed on Current": each unreviewed thing keeps its box in Current, linking to Visuals when the pictures are there. This line wins over the 27-28 November note above.

# The report: how to write it and how to use it

The owner reads the report, not the terminal. It is the HTML artifact
https://claude.ai/artifact/VeYt7HSLpyotQEW5sTMvPP (slug `e7fe0ca8-59d9-4f3f-b8c6-7ed7a3495e06`), built from the files in
this folder. Style: the owner's bakery pages (Nunito, cream page, pastel cards, numbered circle headings, sticky section
bar). Chat replies are one line with the link; every answer goes in the page (owner, 24 December 2026: "your answer needs to be in report not on chat"). The old Claude Doc
726347e1-dd8c-42fd-917b-be80474ff9ae is history only (everything before 9 November 2026).

## Pages and sections (fixed; never add, rename, remove or reorder unless the owner asks)

`index.html`, the report; since 27 December 2026 an eighth section, **Chapter 4** (the owner: "create a section for chapter 4"; ticks `c4.*`), after Marketing; seven sections since 24 December 2026: the six below plus **Q&A** between Next and Current (an answer to
the owner's question goes in Q&A):

1. **Next**: two cards, **You** (what the owner should look at or decide, my questions with tick boxes) and **Me** (what
   I do next). The owner reads it first: rewrite both at the start and end of every batch. Two or three lines each.
2. **Current**: the work in progress and the answers to the owner's questions, newest first: a card per piece of work
   with a short bold lead, pictures, one line per option, then tick boxes for the owner's choice. Since 24 November 2026
   the C chapter work lives here too.
3. **MVP**: only the changes that go into the NEXT release, one line each (owner, 25 December 2026: "this section is to
   track the current changes so we know what changes we have for next release, so clear and only keep record of this").
   Approved Current cards move here. **Sending a version to Apple and updating MVP are one step** (owner, 26 December
   2026: "everytime we push a releae out, this section need to be updated ... i only want to see the new changes, that has
   not been release yet"): the same turn, its lines go to the release record (`Docs/ios-testing-and-release.md` section 6)
   and leave the page; do not wait until it is live. Older text: `Docs/history/report_mvp_2026-12-25.html`.
4. **Backlog**: one check list; items leave only when the owner says so.
5. **Analysis**: store and ads numbers only (App Store Connect, Unity Analytics/Ads), UTC; each refresh replaces the
   last. Exclude the owner's own phone from player counts (production USER_ID `ec14c6a5031c84057b578cfdccaa95c1`).
6. **Marketing** (always present): the App Store page, ratings, keywords, screenshots, video, events, header.

Three more pages that "clear/clean up the report" never touches:
- `visuals.html` **Visuals**: real captures of the live build (store page, menu and maps, each chapter's day,
  tutorial, chapter change, screen sizes, shop, journal).
- `mechanisms.html` **Mechanisms** (owner, 23 Nov 2026: "keep it forever ... game data and information"): the game in
  numbers (sale prices, kitchen times, days and chapters, customers per day, day lengths and money). Keep it current
  whenever a number changes. Section 8 (the plan for longer chapters) is written by `Docs/tools/chapters15/page15.py`: change it there.
- `players.html` **Player data** (owner, 26 December 2026: "a separate page in the report called this player data ...
  I want you to have some more control over this"): how real players get through the days, for tuning. Written whole
  by `Docs/tools/analysis/players.py` from `Docs/player-data/players.json`; never edit it by hand
  (`Docs/analysis.md`, "The player record"). It has no boxes (only `index.html` carries the script that saves them): the owner's note box for it, `pd.note`, is on a card of `index.html`. Publish it with the other pages.

The **C chapter** page existed 19 to 24 November 2026 and was removed by the owner ("this becomes the main focus now,
let's put updates on the report itself").

## Writing rules (the owner's, collected)

- **Fewer words, always.** No process narration, no hedging, no restating the ask, no instruction text ("tick the box
  to..."). One picture beats a paragraph.
- **Real pictures only**: captures from the editor or device, or real mocks at the right size. Game-scene mocks are
  phone-size (1320 x 2868) and laid out like the game (the background scaled to the screen height and centre-cropped,
  the cloth from the screen middle, the drop at the cloth's edge row). One place per picture (table, kitchen, shop or UI;
  never a shop icon in a kitchen sheet); the caption names it.
- **Comparisons side by side**: e.g. a new shop page next to chapter 1's and chapter 2's.
- **Every card has a box that closes it** (owner, 26 December 2026: "each item card should have at least a checkbox for
  either seen/good/no it's fine depends on the context, but basically for me say this is ok and remove this card off
  report"): Seen, Good or No, it's fine, in the words that fit the card, in every section. Ticked = the card goes. Before
  publishing, look that no card is without one (a note box alone is not enough).
- **Every option gets its own tick**; add "More ideas" when brainstorming.
- **Approved → MVP**: when the owner ticks a choice or says "good", drop the card from Current and add a line to MVP.
  Questions answered or "Seen" are removed.
- Dates are absolute ("24 November"), never "today".
- Alt text on every image describes what it shows (the owner may read it; it is also how a future session knows).

## The tick routine (every exchange that touches the report)

1. `db_get(slug, "ticks/state")`: `{"<data-id>": true|false, "<data-id>@": "<iso time>"}`. Also `read_comments(slug)`.
2. Act on the ticks before any other write: delete Seen/approved entries, carry out ticked choices (or say in the card
   why one cannot be done), move approved work to MVP.
3. Make the batch's changes, refresh Next, publish, commit this folder, push.

Tick ids are unique and dated: `<section>.<topic+date>.<choice>`, e.g. `cur.c24.shop.desert`,
`next.day16.no` (ids starting `qa.` are from the removed Q&A section). Old ids stay in the db; the page reads only ids it still has.

The page's markup: `<div class="card">`, `<figure><img ...><figcaption>`, `<ul class="checks"><li><label><input
type="checkbox" data-id="..."> Label</label></li></ul>`. The page script saves ticks itself (it declares
`{db:{}, user:{}}`).

## Feedback boxes instead of "change" ticks (owner, 5 December 2026)

Owner: "for change option, remove the checkbox, give a input area for my input, i will directly put my feedback there,
and have a submit button next to the input." So:

- Any option that asks the owner to tell me something ("Change something", "Change the words", "Other times", "tell me
  which", "tell me in chat") is NEVER a checkbox. It is a feedback box:
  `<li class="fb"><span class="fblab">Change something:</span><div class="fbrow"><textarea data-fb="cur.topic1205.change"
  rows="2" placeholder="Write what to change"></textarea><button type="button" data-fbsend="cur.topic1205.change">Submit</button>
  </div><span class="fbsaved" data-fbsaved="cur.topic1205.change"></span></li>` inside the card's `ul.checks`.
- Submit saves the text into `ticks/state` under the box's id (a string, not true/false) with `<id>@` = the time; the
  page shows "sent <time>" and refills the box on the next load. Choices (pick 1, 2, 3, Good, Seen) stay checkboxes.
- Every session: `db_get ticks/state` and look for string values as well as ticks; act on the text like a chat message
  from the owner (quote it in the commit and memory), then answer on the card.

## Publishing

- **The save script must not depend on an element that a clean-up can remove** (23 December 2026): the `#saved` status
  label was deleted from the page that morning; after it the first Submit of a page load saved, then
  `saved.textContent` threw, `busy` stayed true and every later Submit hung on "saving…" (the owner's answers of that
  evening never reached `ticks/state`; they sent a screenshot). Fixed: `const saved=document.getElementById('saved')||{};`
  and the catch body in its own `try`. After any change to the page's scripts or status elements, submit two boxes in a
  row and read both back with `db_get`.

- **The tick script saves only what was clicked** (4 December 2026): it re-reads `ticks/state` and writes the clicked ids on top. Before that it saved its whole in-memory copy, so a page left open undid any `db_write` I made after it loaded (the Q&A clear reset came back). After a `db_write`, read the doc again at the next session to confirm it held.

- **Keep `<div id="lightbox"><img alt=""></div>` right before the scripts** (the 1 December clean-up deleted it and picture zoom was dead until 4 December). The same page's parts are handed to the 26 agent as `docs/report-kit/` in Betsy215/26 (4 December 2026).

- **Old pictures (24 December 2026):** 514 files no page shows any more were taken out of this folder; every one is in git at `eac25a7f`
  (`git show eac25a7f:Docs/tools/report_page/<path>`). `Docs/history/report_ch3_cards_dropped_2026-12-22.html` and
  `report_chapter3_drafts_2026-12-09.html` point at 111 of them. Take a picture out, here and on the page, when its card goes.
- Pictures go in a dated subfolder here (e.g. `c24/`, `bonus/`, `stars/`, `visuals/`), JPEG, sheets about 900 px tall.
- Before `publish_files` on the existing artifact, call `list_files` (or use the last publish result) and pass
  `base_version` = the live version. Default patch mode keeps files not named; list deleted pictures in `remove`.
- Small text changes: `edit_version` (exact unique `old_text`).
- A new section id needs a chip in `nav.toc` (only when the owner asks for a section).
- Before every publish: `python3 -I Docs/tools/report_check.py` (open tags, ids and ticks used twice, dead links, media no page uses); it must say ALL CLEAR.
- After every publish: `git add Docs/tools/report_page && git commit && git push origin <the branch you work on>`.
- **Chapter 3 section pictures:** CSS `#ch3-sec img` caps every picture at 300 px tall (click to zoom). For a large
  picture wrap it in `<figure class="big" ...>` (then `width:100%` of its figure works); option grids use
  `display:flex;flex-wrap:wrap` with figures of `flex:0 0 360px` (owner asked for bigger option pictures).
- **Layout board** (card `c3layout`, since 1 December 2026): an interactive layer board (room wall/floor, serve
  table, the customer with her bubble, draggable table sets, sliders) generated by
  `Store/cchapter_2026-12-01_cabin/layout/build_board.py` (writes `ch3lay/*` and `ch3lay/card.html`, which is pasted
  over the old card; then `proportions.py` writes wall/floor/buttons layers and `ch3prop/p*.jpg`). Its JS sizes
  images with `style.setProperty(..., 'important')` to beat the `#ch3-sec img` rule. The owner's board settings are
  saved in the db doc `layout/c3` (not `ticks/state`); read them with `db_get` before changing proportions.
- **Testing a page with JS:** serve this folder with `python3 -m http.server 8765 --bind 127.0.0.1` and open it in
  Chrome; `claude.use` is missing there, so ticks/db show "not saved" (expected). Stop the server afterwards.

## "Clean up the report" means

Remove everything answered, approved or seen; Current and Backlog may end as "Nothing open."; MVP keeps the next
release's list (or "nothing yet"); Next is rewritten; Visuals and Mechanisms stay untouched.
