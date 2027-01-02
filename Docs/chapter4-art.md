# Chapter 4: concept art, a few pictures a day

Started 31 December 2026. Chats and files of the day: `Store/chapter4_2026-12-31` (not in git). **Drawings only: nothing is built, nothing goes into the game before the owner picks it.**

## 1. The owner's idea (chat, 31 December 2026, dictated)

- "I'm actually thinking about to draw some concept design for chapter 4 ... in a coffee shop instead of the initial idea where I think I mentioned it's just in the
  kitchen ... so we drive our truck there and serve coffee there."
- "this coffee shop is on a very busy street and we are going to have tables inside our coffee shop as well, similar to chapter 3."
- "The main things are going to be making all kinds of drinks on the counter, so instead of doing cookies work, going to do drinks."
- The mood: the old shopping street of the HBO Harry Potter series (Diagon Alley): "a coffee shop window if you look out, you see that big busy street. There's all kinds of
  shop and people walking around."
- "start working with GPT and Gemini to design all kinds of images for chapter 4. It could be the background, the entire game scene, the coffee items, equipments, tables,
  customers, all kinds of elements, and we can do a few a day. I will review every day and ... pick some so let's try to use our art style ... First, to do an analysis and try
  to get those designs on a report every day ... We can just use up the quota every day."

This replaces the idea of 27 December (serving from the truck's window; its card: `Docs/history/report_ch4_coffee_card_2026-12-31.html`). Its twelve coffees: espresso,
americano, latte, cappuccino, flat white, macchiato, mocha, caramel latte, iced latte, cold brew, affogato, dalgona.

## 2. How it fits the game (my reading)

- One new action per chapter: 1 serve, 2 scoop, 3 decorate, **4 make drinks**.
- The screen of chapter 3 carries it: a guest at the counter, two tables behind, a wall shelf for the money hen, the clock and decorations, tools under the counter.
- A drink could be made like a cookie: take a cup, then three taps (coffee, milk or ice, topping). Few things on the counter, many drinks. A proposal; the owner has not decided.
- **The street is our own.** Same mood, but no names, signs, shops, houses or people from the series, books or films, and never their names in a brief.

## 3. How a day goes

About 6:45 pm: ChatGPT's pictures come back 24 hours after the day's first one (31 December: 6:24 pm), and the set is ready when the owner reads the report at noon.

1. Ticks `c4.*`, the notes `c4.shop.note` and `c4.d<n>.note`, and chat decide what is drawn.
2. Folder `Store/chapter4_<date>/`: `briefs/`, `chatgpt/`, `gemini/`, `items/` (cut), `mock/`. Start from a copy of `Store/chapter4_2026-12-31` (`refs.py`, `ref_people.py`,
   `cut.py`, `mock.py`, `report.py`, `paste.sh`, `save_clip.sh`).
3. **The reference pictures make the style:** `ref/scene.png` (chapter 3's empty room with its table), `ref/items.png` (coffee machine, milk, cocoa jar, mug, juice, plate),
   `ref/people.png` (four of our customers), `ref/truck.png` (chapter 1's shop page with the writing on the boards painted over, because Gemini copies letters).
   One reference and one brief per new chat; say the layout in words and heights.
4. ChatGPT: main page, paste the picture, wait 6 s, click the box, paste the brief. Gemini: the same; the picture's "..." menu, Copy, `save_clip.sh`. A Gemini chat that hangs at
   "Thinking" for over three minutes: look at the chat list after a minute (the picture often sits there), else Stop and send again in a new chat.
5. Look at every picture at full size: letters, hands, camera, left-over snow (chapter 3's reference brings snow: say "no snow").
6. Report, section 8: a card "Day n", numbered pictures, a tick under each, one note box. What is liked moves to one card "Liked so far"; the rest goes off the page.

**What the limits really allow** (measured 31 December 2026): ChatGPT 3 pictures. Gemini: 8 pictures = 65 % of one 5-hour refill and 3 % of the week, so about 12 pictures a refill and
far more a week than we need. 1 January 2027: 11 Gemini pictures = 96 % of a refill, 5 % of the week; ChatGPT 3 again, back 24 hours after the day's first (6:49 pm), so **start with Gemini, ChatGPT after**.

**What works in the briefs** (1 January 2027):

- Gemini: begin with **"Draw a picture: ..."** and keep it under about 200 words. "Please create an image" with a long text was answered with words only twice, with an error once, and hung once. Stop after four minutes, new chat.
- Sheets of things: the reference is `ref/drinks.png` (ChatGPT's twelve drinks), not `ref/items.png`: Gemini then keeps the thick lines. Say "simple chunky rounded shapes with few details" and, for things with corners, "turned straight to us, never from a corner".
- The same thing in several states: the reference is that one thing alone, large, on white (`ref/machine.png`, `ref/latte.png`).
- Another light: send the finished picture back ("paint exactly the same ... only the light changes"); every line stays in its place.
- ChatGPT: the copy button under the picture puts the PNG on the clipboard.

## 4. Day by day

### Day 1, 31 December 2026 (`Store/chapter4_2026-12-31`), ticks `c4.shop.good`, `c4.d1.1` to `c4.d1.9`

| No. | Picture | By |
| --- | --- | --- |
| 1 | Green room, one wide arched window, day; the same at night | ChatGPT; Gemini |
| 2 | Brick and plum, three arched windows, hanging lamps | Gemini |
| 3 | Cream and teal shop front with a door, checkered floor, our truck in the street | Gemini |
| 4 | The street close up, empty pavement (has snow from the reference) | ChatGPT |
| 5 | Outside: our truck beside the coffee shop, for the shop page | Gemini |
| 6 | Twelve drinks | ChatGPT |
| 7 | Twelve things for the counter | Gemini |
| 8 | Six tables with seats (letters on the sewing machine table painted over) | Gemini |
| 9 | Six new customers: student, postman, musician, old gentleman, flower seller, office worker | Gemini |
| in the idea card | Three drinks step by step: latte, iced latte, mocha, four pictures each | Gemini |

My pick of the rooms: 1 (its heights match chapter 3's screen almost exactly; 2 and 3 are 9:16, a phone cuts their sides, so the tables would have to move in).

**Liked by the owner:** nothing ticked yet.

### Day 2, 1 January 2027 (`Store/chapter4_2027-01-01`), card `c4d2`, ticks `c4.d2.1` to `c4.d2.10`, note `c4.d2.note`

No tick and no note since day 1 (the owner had not looked yet), so day 1 stays on the page whole and the pictures came from the "Next" list.

| No. | Picture | By |
| --- | --- | --- |
| 1 | Attic room, a wide low window over roofs and street, blue counter; day and night | ChatGPT; Gemini |
| 2 | Round corner shop, five tall panes, plum wall, red bench, curved counter with a brass rail | ChatGPT |
| 3 | Day 1's street without snow, full of people, by day; the same by night | ChatGPT; Gemini |
| 4 | Twelve more coffees: black, flat white, macchiato, Vienna; whipped (dalgona), cold brew, with sparkling water and lemon, iced mocha; pumpkin, rose, honey, lavender | Gemini |
| 5 | Twelve milk pictures in the latte cup | Gemini |
| 6 | The machine at rest, with cups, running, full, steaming milk; a green one with three handles as an upgrade | Gemini |
| 7 | Eight empty cups, four glasses | Gemini |
| 8 | Twelve breakfast things and cakes | Gemini |
| 9 | Twelve things for the shelf and the counter (second try; the first was too thin-lined and seen from a corner: `gemini/shelf_first.png`) | Gemini |
| 10 | Twelve people walking past, six to each side; too brown, ask for more colours | Gemini |

My pick of the day: 1. Both rooms take the game's things at chapter 3's sizes; the counter starts lower than in day 1's rooms (69 % of the screen, not 63 %), so there is more floor and less counter.

### Next, if the owner says nothing else

1. Happy faces for the new customers they like (waiting and happy, same person).
2. The people on the street again with more colours, and as far-away small figures.
3. The six tables of day 1 in the room they like.
4. The steps of the new coffees (four pictures each, like the latte's), first those the owner likes.
5. The chapter on the map: the coffee shop as a level picture, the road to it.
6. Day 1's round green room or day 2's attic in two more colours.

## 5. The job's text (`17 18 * * *`, every day; session-only, ends after 30 days)

```
Food Truck Cafe, daily ART round for chapter 4, about 6:45 pm Pacific (the owner, 31 December 2026 in chat: "start working with GPT and Gemini to design all kinds of images for chapter 4 ... we can do a few a day. I will review every day ... We can just use up the quota every day"). First cd to /Users/betzthebest/Desktop/Sept/FoodTruckCafe/.claude/worktrees/recipe-flow and read Docs/chapter4-art.md (idea, what was liked, how to work, what comes next) and Docs/plan.md section 9.
1. Read the report's ticks (db_get ticks/state) and comments, and the owner's last words in chat. Ticks c4.* and the notes c4.shop.note, c4.d<n>.note say what is liked and what to change: write them into Docs/chapter4-art.md.
2. Choose the day's pictures: first what the owner asked for or liked (more of it, the change they named), then the "Next" list. Briefs start from our own game pictures as the style reference; no project or person names and no personal details in the briefs; no names, shops or people from any film, book or series.
3. ChatGPT: up to its free limit (2 to 3 pictures; back 24 hours after the day's first). Gemini: about 8 pictures, not more than one 5-hour refill (gemini.google.com/usage). No account change, no upgrade, no purchase. Signed out: ask the owner on the report, go on with the other.
4. Save everything in Desktop/Sept/Store/chapter4_<date>/ (briefs, pictures, cut pieces), look at every picture closely (letters, wrong hands, style, camera), leave out the bad ones, lay good pieces into a whole scene with mock.py where it helps.
5. Report, section 8: one card "Day <n>" with numbered pictures, a tick under each, one note box, few words; earlier days: keep only what was liked, in one card "Liked so far"; not liked or unticked after the owner has looked goes off the page (files stay in Store). Update the line under Next. Page check, picture check at 1000 and 420 px, publish with the version check, commit and push the branch.
Nothing goes into the game, no store action, no post, no message, no money. In chat one line with the link.
```
