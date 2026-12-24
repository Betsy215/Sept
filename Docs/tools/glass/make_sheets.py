"""The report pictures (JPG, at most 1600 px wide, no text in them). Each thing stands on its real surface:
the kitchen's own background at the bottle's place, the chapter 3 cloth colour (244,226,201), the red gingham cloth.
Before is always left, after right, same scale.
Run: ../artkit/venv/bin/python -I make_sheets.py"""
import os, numpy as np
from PIL import Image
HERE = os.path.dirname(os.path.abspath(__file__)); os.makedirs(HERE + '/sheets', exist_ok=True)
A = '/Users/betzthebest/Desktop/Sept/FoodTruckCafe/.claude/worktrees/recipe-flow/Assets/'
PAPER = (250, 247, 242); CH3 = (244, 226, 201)
def spr(path, box=None):
    im = Image.open(path).convert('RGBA'); return im.crop(box) if box else im
def on_flat(im, colour, scale):
    im = im.resize((round(im.width * scale), round(im.height * scale)), Image.LANCZOS)
    t = Image.new('RGB', im.size, colour); t.paste(im, (0, 0), im); return t
def on_pic(im, bg, scale):
    im = im.resize((round(im.width * scale), round(im.height * scale)), Image.LANCZOS)
    t = bg.resize(im.size, Image.BICUBIC).convert('RGB'); t.paste(im, (0, 0), im); return t
def row(cells, gap=10):
    h = max(c.height for c in cells); w = sum(c.width for c in cells) + gap * (len(cells) - 1)
    s = Image.new('RGB', (w, h), PAPER); x = 0
    for c in cells: s.paste(c, (x, (h - c.height) // 2)); x += c.width + gap
    return s
def pair(b, a): return row([b, a], gap=4)
def stack(rows, gap=22, margin=18):
    w = max(r.width for r in rows) + 2 * margin; h = sum(r.height for r in rows) + gap * (len(rows) - 1) + 2 * margin
    s = Image.new('RGB', (w, h), PAPER); y = margin
    for r in rows: s.paste(r, ((w - r.width) // 2, y)); y += r.height + gap
    return s
def save(s, name):
    assert s.width <= 1600, s.size
    s.save(HERE + '/sheets/' + name, quality=92); print(name, s.size)

# ---- 1. the references alone
kbg = Image.open(A + 'Images/Kitchen/kitchen_bg_notree.png').convert('RGBA')
box = (312, 1126, 537, 1396)                                          # the bottle's own place in the kitchen (layer IMG_4470 at 380,1159)
c = kbg.crop(box); c.alpha_composite(spr(A + 'Images/Kitchen/IMG_4470 1.png'), (377 - box[0], 1156 - box[1]))
juice = c.convert('RGB').resize((round(c.width * 2.55), round(c.height * 2.55)), Image.LANCZOS)
milk = [on_flat(spr(A + 'Resources/Chapter3/proto/milk_%d.png' % n, (0, 0, 222, 336)), CH3, 2.05) for n in (0, 3)]
save(stack([row([juice] + milk, gap=14)]), '1_references.jpg')

# ---- 2. table items: the candy jar where it stands (chapters 1 and 2): on the cloth's far edge, the lower part over the
# red gingham, the upper part over the bushes behind the table (day green, from a real day capture). Frames 0, 3, 6, 9.
cloth = Image.open(A + 'Images/knockout 1.PNG').convert('RGBA')
SC = 1.2; JB = (120, 20, 430, 420); K = 2.26 * SC / 1.2            # cloth pixels to sheet pixels (cloth 255 px per world unit; the jar's 480 px canvas = 1 unit)
cw, chh = round((JB[2] - JB[0]) * SC), round((JB[3] - JB[1]) * SC)
edge = round((379 - JB[1]) * SC - 0.52 * 240 * SC)                    # the cloth's far edge: 0.52 jar widths above the jar's foot (measured on a capture)
bgc = Image.new('RGBA', (cw, chh), (104, 143, 60, 255))
strip = cloth.crop((440, 0, 440 + round(cw / K), round((chh - edge) / K))).resize((cw, chh - edge), Image.BICUBIC)
bgc.paste(strip, (0, edge))
def on_bg(im, bg, scale):
    im = im.resize((round(im.width * scale), round(im.height * scale)), Image.LANCZOS); t = bg.copy(); t.alpha_composite(im); return t.convert('RGB')
rows = []
for a_, b_ in ((0, 3), (6, 9)):
    ps = [pair(on_bg(spr(HERE + '/orig/Resources/Decor/candy_jar_%d.png' % n, JB), bgc, SC), on_bg(spr(HERE + '/out/Resources/Decor/candy_jar_%d.png' % n, JB), bgc, SC)) for n in (a_, b_)]
    rows.append(row(ps, gap=26))
save(stack(rows), '2_table_candy_jar.jpg')

# ---- 3. chapter 3 items: the decorating jar, then the cocoa jar (0, 2, 4), on the chapter 3 cloth colour
j = pair(on_flat(spr(HERE + '/orig/Resources/Chapter3/proto/jar.png'), CH3, 2.4), on_flat(spr(HERE + '/out/Resources/Chapter3/proto/jar.png'), CH3, 2.4))
cs = [pair(on_flat(spr(HERE + '/orig/Resources/Chapter3/proto/cocoajar_%d.png' % n), CH3, 2.0), on_flat(spr(HERE + '/out/Resources/Chapter3/proto/cocoajar_%d.png' % n), CH3, 2.0)) for n in (0, 2, 4)]
save(stack([j, row(cs, gap=26)]), '3_chapter3_jars.jpg')

# ---- 4. the new decorating jar beside the chapter 3 milk bottle (reference), on the chapter 3 cloth colour, at the
# sizes the game draws them (milk bottle 118 units for 222 px, jar 120 units for 264 px)
U = 4.2
m = on_flat(spr(A + 'Resources/Chapter3/proto/milk_2.png', (0, 0, 222, 336)), CH3, U * 118 / 222)
jn = on_flat(spr(HERE + '/out/Resources/Chapter3/proto/jar.png'), CH3, U * 120 / 264)
save(stack([row([m, jn], gap=14)]), '4_chapter3_new_jar_beside_milk_bottle.jpg')

# ---- 5, 6. measured and left as they are (the owner's and the artist's own glass)
cl2 = cloth.crop((330, 300, 330 + 300, 300 + 300))
pit = on_pic(spr(A + 'Images/Juice/Untitled_Artwork 17.png'), cl2, 0.72); gl = on_pic(spr(A + 'Images/Juice/Untitled_Artwork 20.png'), cl2, 0.9)
dish = spr(A + 'Resources/IceCream/dish_back.png'); dish.alpha_composite(spr(A + 'Resources/IceCream/dish_front.png')); dish = on_pic(dish, cl2, 1.5)
save(stack([row([pit, gl, dish], gap=14)]), '5_table_left_as_is.jpg')
sx, sy = 126, 244                                                     # the shelf set's own place on the kitchen picture (sets.json)
kb = kbg.crop((sx - 30, sy - 40, sx + 220, sy + 172)); kb.alpha_composite(spr(A + 'Resources/Kitchen/decor/set_shelf.png'), (30, 40)); kb = kb.crop((0, 0, 250, 212)).convert('RGB')
sh = kb.resize((kb.width * 3, kb.height * 3), Image.LANCZOS)
bl = on_flat(spr(A + 'Resources/Kitchen/blender.png'), (173, 141, 112), 1.7)   # the kitchen picture's own wood colour
save(stack([row([sh, bl], gap=14)]), '6_kitchen_left_as_is.jpg')
