# Food Truck Cafe: art style guide

What the game looks like and how new art is made. Written 24 November 2026 from the owner's feedback since October
(the detailed studies are in `Desktop/Sept/Store/brushes/STYLE.md`, outside git). The owner's word wins over this guide.

## 1. Rules that never change

- **The owner's own paintings stay.** AI may only add missing parts or repaint at a new angle with the art kept; paste
  the original pixels back where they exist. **Never regenerate a customer's face**: a face the owner says changed gets
  its original pixels back (`Store/characters`, `boy_headswap.py`).
- **Nothing goes into the game before the owner picks it** (a tick in the report or their words).
- **Three-way drafts for new art**: brief ChatGPT and Gemini, paint my own version, show all side by side in the report;
  the owner often mixes ("I like yours, but..."). Treat the owner's ideas as suggestions during brainstorming and add
  versions of my own.
- **One place per picture** in any sheet (table, kitchen, shop or UI); a shop icon beside kitchen items was once read
  as a kitchen object.
- **Copy the reference, measure it**: when the owner says "same as X", measure X's pixels (size, position, colours,
  curve) and copy the numbers instead of guessing.

## 2. The game's looks, by place

| Place | Look | Reference files |
| --- | --- | --- |
| Backgrounds (day scenes, shop pages, map) | Soft gouache/watercolour on paper, airy light palette, big simple masses framing the top corners, calm open centre and calm lower half | `Assets/Images/bg.png` (ch 1), `Assets/Resources/Chapter2/bg_day.png`, `bg_night.png`, `shop_bg.png`, `Assets/Images/truckbg.png` |
| Table items (food and stations on the cloth) | Textured gouache, thick soft outline in a darker shade of each fill, light from the upper right, **one shadow in the item's own shape, near-black (20,16,24) at 60 % (since 16 Nov 2026; the October navy 45,45,66 is retired)**, camera 40 degrees above the table: round rims are ovals 0.77 as tall as wide, boxes front-on | the owner's juice pitcher, apple basket, cookie plate |
| Kitchen items | Flat calm Procreate gouache, simple rounded shapes, outline 5 to 8 % of the object's size in a darker shade (charcoal only on dark appliances), heavier on the shadow side, light from the upper left, one broad soft shade patch, soft grey-violet contact shadow; front view | `Art/kitchen_layers` (21 layers), `Assets/Images/Kitchen/kitchen_bg_notree.png` |
| Cloths | Painted fabric with soft creases, seen from the 40-degree table camera, with a front drop that bends over the table edge (`Docs/tools/cloth_front.py`) | `Assets/Images/knockout 1.PNG` (ch 1 red gingham), `Resources/Chapter2/cloth.png` (blue stripes) |
| Buttons | **Cookies** (iced cookies, Gemini's look picked 17 Nov 2026) | `Store/cookies_2026-11-17`, start menu `Assets/Images/IMG_0452.png` |
| Panels | **Paper** (receipts, stickers, the finish card, day card, Daily Treats' mint checked card); the only other material is the wooden board | `Resources/DailyTreats/board_paper.png`, `Resources/Map/day_paper.png`, `Assets/Images/board.png` |
| Tap-me glow | Bright at the edge, fading outward, width 4 px + 15 % of the piece's shorter side, cool white; never a Gaussian blur | `Docs/tools/glow_brush.py` |
| Text | Two fonts, loaded by name: **beachday** (`beachday SDF`) for titles, money and captions (map, hen board, menu book, Daily Treats, the shop's EARNED line, tutorial captions) and **Delius** (`Delius SDF`, since 19 Nov 2026) for hand-written text (shop popups and the book, the words on the day-end card, the tutorial and update cards; the menu stickers' names and prices since 26 Nov 2026) | `Assets/TextMesh Pro/Resources/Fonts & Materials` |

What the owner has rejected: pencil-thin outlines (mine at 2 % read as pencil), glossy 3D shading, glowing light
effects, detailed "AI Christmas illustration" decoration, soft grey blob shadows on the table, wiggly edges.

## 3. Screen geometry (check every mock against it)

- Game scene on a phone (e.g. 1320 x 2868): the 1080 x 1920 background is scaled to the screen **height** and centre-
  cropped, so only the middle ~82 % of its width shows (x about 98..982); keep important content inside x 110..970.
- The table: camera half-height 5 world units; the cloth is 4.6 x 5 world from the screen's vertical middle down; its
  drop starts 0.456 world above the cloth's bottom (the cloth image's EDGE row, 1666 of 1834 at the chapter 2 size).
  Mocks place cloth and drop exactly so (`Store/cchapter_2026-11-24c/cloth/gingham_textures.py` `preview()`).
- Customers stand in the band just above the cloth; their size in play: see any real capture
  (`Store/table_bounds_2026-11-23/c2_capture_fixed.png`).
- Shop page: the same grid for every chapter (chapter 1 and 2 put the red truck at x ~512..1032 of 1080 with its tyres
  near y 1062, framing in the top corners, a calm lower half for the shop cards). Show a new page side by side with
  chapters 1 and 2 (`Store/cchapter_2026-11-24c/shop/side.py`).
- Every scene needs a **day and a night** version, pixel-aligned (DayNightTint fades `bg_day` into `bg_night`).

## 4. Working with ChatGPT and Gemini

- **Brief shape**: "Please create an image." Image 1 = the shape (the game's art or my draft), image 2 = the style or
  camera reference: the owner's own paintings (kitchen layers, the cookie plate, `Store/redesign/ai/ref_camera_plate.png`),
  never the polished AI items. Say what each image is, then "repaint exactly as it is ... in the game's style", the
  grid of states, light and shadow, "plain white background, wide white gaps, no words".
- **Style paragraphs** for table and kitchen items, and words that help or hurt: `Store/brushes/STYLE.md` section
  "What to tell ChatGPT". Hurt: "watercolour" alone, "realistic", "3D", "isometric", "cartoon", any text in an image.
- **How many a day** (both accounts are free; read 31 December 2026). ChatGPT: 2 pictures, sometimes 3, back 24 hours after the day's first one
  (its help page names no number). Gemini: refills every 5 hours up to a weekly limit (`gemini.google.com/usage` shows both; support.google.com/gemini/answer/16275805);
  a sitting gave 3 to 4 pictures in November, 10 on 8 December; on 28 November the week stood at 30 % after three full sittings, so about 4 a day
  should last the week (an estimate). One sheet holds 12 small things (about 280 px each from ChatGPT, 200 px from Gemini) or 6 table items.
- **ChatGPT** keeps a given shape. Typing right after an
  upload loses the text: wait, click the box, type. Pull a picture: `fetch(img.src, {credentials:'omit'})` → canvas →
  blob, a one-time click listener calls `navigator.clipboard.write`, one real click, then osascript
  `the clipboard as «class PNGf»` into a file.
- **Gemini** keeps a style but redraws shapes; paints any words it sees. Paste images with osascript
  `set the clipboard to (read POSIX file ... as «class PNGf»)` + cmd+v; pull with the picture's own "Copy image" button
  (hover the picture first) + osascript.
- For indoor/decor style the best reference is the kitchen background (Gemini restyled ChatGPT's cabin room toward it
  well, 24 Nov 2026).

## 5. My own painting

- Python: `Desktop/Sept/Store/artkit/venv/bin/python -I` (numpy, scipy, pillow, opencv, psd tools).
- Brush kit: `Store/artkit/brush` (26 brushes; `kitchen_style.Pic`: flat gouache fills with grain, a darker soft line,
  one soft shade; `ks2.py` painter). Recent scene painters: `Store/cchapter_2026-11-24b/claude/lib.py`,
  `Store/cchapter_2026-11-24c/claude/room.py`, `.../shop/shop*.py`, cloths `.../cloth/gingham_textures.py`.
- Sprites: hard clean cut-out edge, no halo; one object per PNG.

## 6. Hand-off to the owner

iCloud Drive `FoodTruckCafe art/`: ONE flat folder, one object per PNG, named `<group>_<object>.png`, table items at 40
degrees, no docs, PSDs or sheets. The owner's own `Updates/` subfolder is their drop place (check it at the start of an
art batch; never delete owner folders). Bug screenshots arrive in `FoodTruckCafe art/bugs`.

## 7. Glass: the chalk-glass style

Studied 24 December 2026. **In the game since 24 December 2026** (commit `8cfcb82d`, live in 2026.12.24): the candy jar, chapter 3's decorating jar and the cocoa jar carry it (checked again on 27 December 2026 with `Docs/tools/glass/measure2.py`: the decorating jar's white line 4.6 % left, 7.1 % right; the candy jar 5.0 % and 6.5 %; no glass in play is outside the style). The painters and the pictures before are in `Store/glass_style_2026-12-24/`.

The owner, 24 December 2026: "I like the style of the two juice bottles and the milk glass bottles. It has a chalk
outline, a little bit hand-drawn, and the bottle itself has some transparent color on it ... change all the other
glass objects to match the style."

### The references

| Reference | File | Where |
| --- | --- | --- |
| Kitchen juice bottle | `Assets/Images/Kitchen/IMG_4470 1.png` (95 x 210; the artist's layer `Art/kitchen_layers/IMG_4470.PNG`) | kitchen, in the dark cabinet |
| Milk bottle | `Assets/Resources/Chapter3/proto/milk_0..4.png` (222 x 360; the artist's layer `IMG_4468.PNG`) | chapter 3 table |

### What the style is

Glass is drawn with a **thick white chalk line**, a **blue-grey band behind the line** (the glass wall) and an
**almost clear middle**, so the table or shelf shows through. One or two **round white dabs** sit on the shoulders.
There is **no dark line, no thin line, no reflection, no base ellipse**. What is inside (juice, milk, candies) is a
flat, simple shape inside the wall. Lids and corks have no outline.

### The numbers (measured from the references' pixels)

Sizes are shares of the glass's **smaller side** (its width for a bottle or a jar). Script: `Docs/tools/glass/measure2.py`.

| Part | Juice bottle (72 px wide) | Milk bottle (182 px wide) | Rule |
| --- | --- | --- | --- |
| White line, colour | (247,249,251) | (251,252,253) | (250,252,253) |
| White line, how solid | 92 % | 97 % | 97 %, a little chalk grain |
| White line, width | 5 to 6 px = 7 to 8 %, both sides | 9 px = 4.9 % left, 13 to 26 px = 7 to 14 % right, about 9 % at the foot | **5 % left, 6.5 to 7 % right and foot**; never under 4 % |
| Width along the edge | 5 to 7 px | 8 to 9 px left | drifts slowly, about 15 % up and down |
| Outer edge | 8 px soft white glow at 20 % (it stands in a dark cabinet) | hard, 1 px soft | hard and smooth; the glow only for kitchen things on dark |
| Silhouette | slow wobble 0.7 px (0.9 %), grain 0.2 px | slow wobble 2.1 px (1.2 %), grain 0.2 px | smooth; under 1.5 % wobble |
| Band behind the line | grey (208,209,210), solid, 4 to 5 px = 6 to 7 % | blue-grey (191,208,219), solid, 12 px = 6.6 % left, 2 to 6 px = 1 to 3 % right | **(191,208,219)**, solid; 4 to 6 % left, 2 % right and foot; its inner edge fades over about 3.5 % |
| Middle of the glass | clear, a white veil at 19 % | (226,236,245) at 14 % (10 to 19 %) | **(226,236,245) at 14 %**, flat |
| White marks | a second white line 3 to 5 px wide inside the right wall | two round white dabs on the shoulders, about 13 to 15 % across | one or two round dabs; or one white stroke down a tall bottle |
| Dark pixels (darker than mid grey) | 0 % (only the soft shadow under the foot) | 0 % | **none** |
| Contents | flat orange (230,162,80), a lighter oval on top | flat white (231,240,247), a pale blue band at the surface (207,223,234) | flat block inside the band |
| Lid | cork, flat brown, no outline | white stopper, no outline | no outline |

The same hand, already matching (measured, left as they are): the table juice pitcher (white line 14 px = 6 %) and
juice glass (10 to 12 px = 5.4 to 6.5 %), the kitchen blender jug (12 px = 4.6 % with a blue band 3.5 %).

What did not match, in numbers (before): the candy jar and the chapter 3 decorating jar had a white line of only
2 to 5 px = 1 to 2 % on parts of the edge, blue-grey edge pixels (200,220,232), a body at **57 %** (four times the
reference) and painted reflections and a base ellipse. The chapter 3 cocoa jar had a dark grey edge (139,152,154),
a 1 to 2 px line and a solid body (100 %).

### How to make a new glass object

By script (what the drafts use): `Docs/tools/glass/glasskit.py`.

1. Make the silhouette: one smooth mask of the whole vessel (the part under a lid included).
2. `lay = glasskit.paint(sil, width=<smaller side in px>, dabs=[(cx, cy, rx, ry), ...])` paints the line, the band and
   the dabs from the numbers above. For an open jar add the rim as one chalk stroke (`arcs=`) and thin the line at the
   top (`top=-0.03`, `band_top=-0.03`).
3. `glasskit.compose(lay, shadow=..., contents=..., keep=...)` stacks: shadow, the 14 % middle, the contents (inside
   the band only), the band, the line, the dabs, then the kept parts (lid, cork) on top.
4. Look at it at full size beside the milk bottle on the surface it will stand on.

Rules that stay as they are: table things keep the one table shadow, (20,16,24) at 60 %, in the picture; kitchen
things keep the artist's painted shadows; sprites keep a hard clean cut-out edge; shop cards and buttons are iced
cookies, so a glass on a cookie icon is icing, not this style.

Two things to know:

- White chalk on a white or cream surface (the white gingham squares, the chapter 3 cloth) does not show; the
  blue-grey band carries the shape there. The owner's own juice pitcher behaves the same.
- The wall is thicker than a realistic glass edge (about 10 % against 3 %), so contents must sit a little further
  from the edge.

### What to tell ChatGPT or Gemini

Attach the milk bottle (`milk_2.png`) and the kitchen juice bottle, plus the object to redraw. Text:

> Redraw this jar in the hand-painted style of the two attached bottles. A thick white chalk outline all round the
> glass, about one sixteenth of the jar's width, a little thicker on the right side and at the foot. The outer edge
> of the outline is clean and smooth; its inner edge is slightly grainy like chalk. Just inside the outline, a soft
> blue-grey band (the glass wall) that fades toward the middle. The middle of the glass is almost clear: only a very
> faint pale blue veil, so the background shows through. Two small round white dabs on the shoulders. No dark
> outline, no black or grey lines, no thin lines, no reflections, no shine streaks, no gradients, no ellipse for the
> base. The things inside are flat and simple and stay inside the wall. The lid is a flat shape with no outline.
> Same shape, same size, same position as the original. Flat plain grey background. No text.

Words that hurt (section 4, plus what glass adds): "watercolour" alone, "realistic", "3D",
"isometric", "cartoon", any text in the picture; for glass also "shiny", "glossy", "reflections", "crystal".

### Inventory (24 December 2026)

| Object | Files (under `Assets/`) | Place | Status |
| --- | --- | --- | --- |
| Kitchen juice bottle | `Images/Kitchen/IMG_4470 1.png` | kitchen | reference |
| Milk bottle | `Resources/Chapter3/proto/milk_0..4.png` (+ `milk_sh.png`) | chapter 3 table | reference |
| Juice pitcher and its fill frames | `Images/Juice/Untitled_Artwork 15..19.png` | table | owner's own, matches, left |
| Juice glass | `Images/Juice/Untitled_Artwork 20.png` | table | owner's own, matches, left |
| Ice cream glass dish | `Resources/IceCream/dish_back.png`, `dish_front.png` | chapter 2 table | **repainted 27 December 2026** in the chalk-glass style (owner: "work on the ice cream up using glass style, the outlines on it is a little too light"): same canvas (237 x 245) and the same front/back split; wall tone (116,146,172), deeper than the style's because the glass stands on cream stripes; painter `Store/glass_style_2026-12-24/dish_2026-12-27/dish.py` (three depths in `out/a|b|c`, c is in the game; the owner's drawing in `orig/`); report `cur.glass30.*` |
| Milk glass, cup of milk | `Resources/Chapter3/proto/table_milk.png`, `cup_milk.png` | chapter 3 | white, full of milk, no dark line; left |
| Blender jug | `Resources/Kitchen/blender.png` (+ fill, churn frames) | kitchen | artist's own, matches, left |
| Shelf jar and pump bottle | `Resources/Kitchen/decor/set_shelf.png` | kitchen | artist's own; pale line 7 % wide but cream-grey (206,203,196) with a thin dark sketch line; left (a script whitening left a speckled edge) |
| **Candy jar** | `Resources/Decor/candy_jar_0..9.png` | table, chapters 1 and 2 | **restyled draft** |
| **Decorating jar** | `Resources/Chapter3/proto/jar.png` | chapter 3 table | **restyled draft** |
| Cocoa jar | `Resources/Chapter3/proto/cocoajar_0..4.png` | chapter 3, not loaded by any script | rough restyled draft |
| Second blender | `Resources/Kitchen/blender2.png`, `blender2_fill.png` | kitchen, not loaded by any script | realistic silver blender; not restyled |
| Coffee machine's bean bowl | part of `Images/coffee/*.png` (18 frames) | table | part of the machine's own painting; not restyled |
| Cookie icons that show glass | `Resources/Cookies/Juice.png`, `C3ShopMilk.png`, `Candies.png` | shop | iced cookies by rule; not glass |

Drafts: `Store/glass_style_2026-12-24/out/<path under Assets>`; untouched copies: `.../orig/<same path>`.
Scripts in `Docs/tools/glass/`: `glasskit.py` (the painter), `restyle_candy_jar.py`, `restyle_deco_jar.py`, `restyle_cocoa_jar.py`,
`measure2.py` (the numbers), `make_sheets.py` (the report pictures).
