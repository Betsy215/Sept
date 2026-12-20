"""Chapter 3 play prototype: its pictures, made from the pieces already drafted for chapter 3 (20 Dec 2026).

Owner, 20 December 2026: "chapter 3 serve table should use some of our previous plan - it has under the table cabin";
"the chapter 3 design should use elements we were working on in the chapter 3 section instead of out of nowhere, the
test build designs are too draft". So nothing here is drawn new:

- room, cloth and the open cabinet under the table: Gemini's painting of the owner's layout sketch, restretched to the
  sketch's lines exactly as Store/cchapter_2026-12-14_cookie/compose.py did for report pictures layout 1 and 2
  (wall to 34.5 % of the screen, floor to 58.5 %, tabletop to 81 %, the cabinet below);
- cookies, trays, icing bags, sprinkles, cocoa pot, milk glass, cocoa mug: that folder's parts/ (report card c3cookie);
  each cookie's icing is cut out of its painted stages and made white, so the game can colour it with any cream;
- milk: the kitchen artist's bottle (on the table) and carton (in the kitchen), the "do not forget" card;
- serve plate: the owner's cookie plate (chapter 2); table sets: report ch3lay; bubbles, ovens, kitchen: the game's own.

Usage: python3 c3art_parts.py OUTDIR      (OUTDIR = Assets/Resources/Chapter3/proto). PIL only.
c3art.py (the flat placeholder shapes of 18 December) is superseded by this file."""
import sys, os, math, colorsys
from PIL import Image, ImageChops, ImageFilter, ImageStat, ImageEnhance, ImageDraw
OUT = sys.argv[1]
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SEPT = '/Users/betzthebest/Desktop/Sept'
CK = SEPT + '/Store/cchapter_2026-12-14_cookie/'
L = Image.LANCZOS
def part(n): return Image.open(CK + 'parts/' + n + '.png').convert('RGBA')
def save(im, n): im.save(OUT + '/' + n + '.png'); return im
def up(im, k):  # a small painted piece shown bigger: resize, then a little sharpening
    return im.resize((round(im.width * k), round(im.height * k)), L).filter(ImageFilter.UnsharpMask(2, 60, 2))

# ---------------- the room with the table and its cabinet (compose.py's room(), without numpy)
W, H = 720, 1564; WALL, TOP, SHELF = 540, 915, 1270
r = Image.open(CK + 'gem/room_empty.png').convert('RGB'); sw = r.width
room = Image.new('RGB', (W, H))
# wall and floor: room 7 "plum evening" of the inspiration round (Store/cchapter_2026-12-08_room7, Gemini's painting with
# its shelf cleared), width-fit from its top. Owner, 20 December 2026: "It is number seven plum evening. It has a window
# and there is some seats on the window. I want to utilize that design. put two small table at each end of the window so
# that the two seating area is gonna be there instead of on the floor". Until then: the layout painting's blue room
# (r rows 0..498 as the wall to WALL, the floor below it).
r7 = Image.open(SEPT + '/Store/cchapter_2026-12-08_room7/room7_empty.png').convert('RGB')
room.paste(r7.crop((0, 0, r7.width, round(TOP * r7.width / W))).resize((W, TOP), L).filter(ImageFilter.UnsharpMask(2, 40, 2)), (0, 0))
sh = r.crop((0, 1257, sw, 1459)).resize((W, H - SHELF), L); room.paste(sh, (0, SHELF))
room.paste(sh.crop((0, 0, W, 6)).resize((W, 60)), (0, SHELF - 60))               # dark wood behind the cloth's drop edge
cl = r.crop((0, 962, sw, 1262)).resize((W, SHELF - TOP + 22), L).convert('RGBA')  # the cloth with its drop over the cabinet
px = cl.load()
for y in range(cl.height - 45, cl.height):                                        # cabinet wood under the scallops: see-through
    for x in range(W):
        cr, cg, cb, _ = px[x, y]
        if cr > cb + 45 and cg < 175 and cr < 215: px[x, y] = (cr, cg, cb, 0)
room = room.convert('RGBA'); room.alpha_composite(cl, (0, TOP - 4)); room = room.convert('RGB')
save(room, 'room')
save(room.crop((0, TOP - 4, W, H)), 'table')      # the same picture from the cloth's far edge down: drawn over the customers

# ---------------- cookies: biscuit, first cream (white, the game colours it), second cream (white), sprinkles
N = 240
def on_canvas(im):
    k = 224 / max(im.size); im = im.resize((round(im.width * k), round(im.height * k)), L)
    c = Image.new('RGBA', (N, N), (0, 0, 0, 0)); c.alpha_composite(im, ((N - im.width) // 2, (N - im.height) // 2)); return c
def far(im, ref):   # per pixel: the biggest channel difference from ref (a picture or one colour)
    if not isinstance(ref, Image.Image): ref = Image.new('RGB', im.size, tuple(int(v) for v in ref))
    a, b, c = ImageChops.difference(im.convert('RGB'), ref.convert('RGB')).split(); return ImageChops.lighter(ImageChops.lighter(a, b), c)
def cut(m, t): return m.point(lambda v: 255 if v > t else 0)
def shrink(m, px): return m.filter(ImageFilter.MinFilter(2 * px + 1))
def middle(im, mask): return ImageStat.Stat(im.convert('RGB'), mask).median
def white(im, mask):  # the masked part as white paint with the painting's own shading
    g = im.convert('L'); hist = g.histogram(mask); n = sum(hist); acc = 0; p90 = 255
    for v in range(256):
        acc += hist[v]
        if acc >= n * 0.9: p90 = max(v, 1); break
    g = g.point(lambda v: max(178, min(255, round(v * 246 / p90))))
    out = Image.merge('RGBA', (g, g, g, mask.filter(ImageFilter.GaussianBlur(0.8)))); return out
def tilt(im, thick=False):   # the same cookie at the table's angle; the biscuit gets an edge
    t = Image.new('RGBA', (N, 200), (0, 0, 0, 0)); sq = im.resize((N, 186), L)
    if thick:
        dark = Image.merge('RGBA', [c.point(lambda v: round(v * 0.70)) for c in sq.split()[:3]] + [sq.split()[3]]); t.alpha_composite(dark, (0, 12))
    t.alpha_composite(sq, (0, 0)); return t

for shape in ('man', 'heart', 'star', 'round'):
    plain, coat, top, spr = [on_canvas(part(shape + '_' + s)) for s in ('plain', 'coat', 'top', 'sprinkle')]
    biscuit = plain.convert('RGB').filter(ImageFilter.GaussianBlur(4))
    def icing(im):   # where this stage is not biscuit
        m = ImageChops.darker(cut(far(im, biscuit), 40), cut(im.split()[3], 200)).filter(ImageFilter.MedianFilter(7))
        out = m.copy(); ImageDraw.floodfill(out, (0, 0), 128)            # cream as light as the biscuit left holes: fill what the outside cannot reach
        return out.point(lambda v: 0 if v == 128 else 255)
    m_flood = icing(coat); flood = white(coat, m_flood)
    inside = shrink(icing(top), 2); m_pipe = ImageChops.darker(cut(far(top, middle(top, inside)), 58), inside).filter(ImageFilter.MedianFilter(3))
    pipe = white(top, m_pipe)
    if sum(m_pipe.histogram()[255:]) < 600:
        # the heart's second cream is a row of small white dots on light pink, too faint to cut out, and a second cream
        # the player cannot see is no use: a piped line just inside the cream's edge instead, like the star's
        m_pipe = ImageChops.subtract(shrink(m_flood, 9), shrink(m_flood, 13)).filter(ImageFilter.GaussianBlur(1)).point(lambda v: 255 if v > 110 else 0)
        g = Image.new('L', (N, N), 246); pipe = Image.merge('RGBA', (g, g, g, m_pipe.filter(ImageFilter.GaussianBlur(0.8))))
    inside = shrink(icing(spr), 6); pipe_col = ImageStat.Stat(top.convert('RGB'), m_pipe).mean
    m_deco = ImageChops.darker(ImageChops.darker(cut(far(spr, middle(spr, inside)), 62), cut(far(spr, pipe_col), 62)), inside)
    deco = spr.copy(); deco.putalpha(m_deco.filter(ImageFilter.GaussianBlur(0.6)))
    # easier to tell apart (owner, 20 December 2026: creams and sprinkles "blur together. I want them to be more obvious
    # and easier to tell"): the piped line about twice as thick; the sprinkles redrawn as bold little rods at the
    # painted sprinkles' places, in five strong colours with a darker rim, so they read on white cream and on chocolate
    thick = ImageChops.darker(cut(pipe.split()[3].filter(ImageFilter.GaussianBlur(2.2)), 50), shrink(m_flood, 1))
    pr, pg, pb, _ = pipe.split(); pipe = Image.merge('RGBA', [c.filter(ImageFilter.MaxFilter(7)) for c in (pr, pg, pb)] + [thick.filter(ImageFilter.GaussianBlur(0.7))])
    da = cut(deco.split()[3], 90); px = da.load(); rgb = spr.convert('RGB').load(); inside_ok = shrink(m_flood, 7).load(); seen = set(); spots = []
    for y in range(N):
        for x in range(N):
            if not px[x, y] or (x, y) in seen: continue
            todo = [(x, y)]; seen.add((x, y)); pts = []
            while todo:
                q = todo.pop(); pts.append(q)
                for dx in (-1, 0, 1):
                    for dy in (-1, 0, 1):
                        r = (q[0] + dx, q[1] + dy)
                        if 0 <= r[0] < N and 0 <= r[1] < N and px[r] and r not in seen: seen.add(r); todo.append(r)
            if len(pts) >= 3: spots.append(pts)
    BOLD = ((238, 64, 92), (252, 196, 36), (52, 160, 236), (84, 196, 96), (168, 104, 224)); K = 4
    big = Image.new('RGBA', (N * K, N * K), (0, 0, 0, 0)); dr = ImageDraw.Draw(big); placed = []
    def rod(cx, cy, ang, ln, wd, col):
        ax, ay = math.cos(ang) * ln / 2, math.sin(ang) * ln / 2; x0, y0, x1, y1 = (cx - ax) * K, (cy - ay) * K, (cx + ax) * K, (cy + ay) * K; r = wd * K / 2
        dr.line((x0, y0, x1, y1), fill=col, width=round(wd * K))
        for ex, ey in ((x0, y0), (x1, y1)): dr.ellipse((ex - r, ey - r, ex + r, ey + r), fill=col)
    for i, pts in enumerate(sorted(spots, key=len, reverse=True)):
        n = len(pts); cx = sum(q[0] for q in pts) / n; cy = sum(q[1] for q in pts) / n
        if not inside_ok[int(cx), int(cy)] or any((cx - a) ** 2 + (cy - b) ** 2 < 17 ** 2 for a, b in placed): continue
        placed.append((cx, cy))
        sxx = sum((q[0] - cx) ** 2 for q in pts); syy = sum((q[1] - cy) ** 2 for q in pts); sxy = sum((q[0] - cx) * (q[1] - cy) for q in pts)
        ang = 0.5 * math.atan2(2 * sxy, sxx - syy) if n >= 6 else math.radians((len(placed) * 67) % 180)
        mean = [sum(rgb[q][c] for q in pts) / n for c in range(3)]; h, sat, _ = colorsys.rgb_to_hsv(*[v / 255 for v in mean])
        col = min(BOLD, key=lambda c: min(abs(colorsys.rgb_to_hsv(*[v / 255 for v in c])[0] - h), 1 - abs(colorsys.rgb_to_hsv(*[v / 255 for v in c])[0] - h))) if sat > 0.22 else BOLD[len(placed) % 5]
        rod(cx, cy, ang, 13, 8.4, tuple(int(v * 0.52) for v in col) + (255,)); rod(cx, cy, ang, 13, 5.6, col + (255,))
    deco = big.resize((N, N), L)
    for name, layer in (('base', plain), ('flood', flood), ('pipe', pipe), ('deco', deco)):
        save(layer, f'{shape}_{name}_flat'); save(tilt(layer, name == 'base'), f'{shape}_{name}_tilt')
    print(shape, 'cream', sum(m_flood.histogram()[255:]), 'piping', sum(m_pipe.histogram()[255:]), 'sprinkles', sum(m_deco.histogram()[255:]))

# ---------------- the table's things
save(part('tray'), 'tray')
save(up(part('board'), 3), 'board')                                    # the decorating board: the wooden turning board of the 14 December layout (owner, 20 December)
plate = Image.open(REPO + '/Assets/Images/cookies/k0.png').convert('RGBA'); save(plate.crop(plate.getbbox()), 'plate')
for src, dst in (('bag_white', 'bag_white'), ('bag_pink', 'bag_pink'), ('bag_choc', 'bag_choco'), ('sprinkles', 'jar'), ('milk_glass', 'cup_milk'), ('cocoa_mug', 'cup_cocoa')):
    im = part(src)
    if dst == 'bag_pink':   # the pink bag as strong as the game's pink cream (20 December 2026): only its pink pixels, the wooden stand (blue under green) stays
        im = im.convert('RGBA'); pxl = im.load()
        for y in range(im.height):
            for x in range(im.width):
                r, g, b, al = pxl[x, y]
                if al and r - g > 14 and b >= g - 6: pxl[x, y] = (r, max(0, round(g - (r - g) * 0.95)), max(0, round(b - (r - b) * 0.70)), al)
    save(im, dst)
# an icing bag at work (owner, 20 December 2026: the bag "actually shows up above the cookie and doing things on the
# cookie"): the bag lifted out of its wooden stand, with its metal nozzle whole (<bag>_use), and the stand left behind
# (<bag>_stand, same canvas). In the painted picture the stand begins at row 178 and hides most of the nozzle.
for dst in ('bag_white', 'bag_pink', 'bag_choco'):
    bag = Image.open(OUT + '/' + dst + '.png').convert('RGBA'); w, h = bag.size
    use = bag.crop((0, 0, w, 220)); ImageDraw.Draw(use).rectangle([0, 178, w, 220], fill=(0, 0, 0, 0))
    noz = Image.new('RGBA', (w * 4, 220 * 4), (0, 0, 0, 0)); nd = ImageDraw.Draw(noz)
    for i in range(120):   # a cone of brushed metal: darker edges, a light band left of the middle
        x0 = (30 + i * 35 / 120) * 4; x1 = (30 + (i + 1) * 35 / 120) * 4; k = i / 119
        g = int(118 + 92 * max(0.0, 1 - abs(k - 0.38) / 0.42) - 26 * k)
        top = 178 * 4; bot = (214 - 6 * abs(k - 0.5) * 2) * 4; cx = 47.5 * 4; narrow = 0.36
        nd.polygon([(x0, top), (x1, top), (cx + (x1 - cx) * narrow, bot), (cx + (x0 - cx) * narrow, bot)], fill=(g, g, g + 2, 255))
    nd.line([(30 * 4, 178 * 4), (65 * 4, 178 * 4)], fill=(96, 96, 98, 255), width=5)
    use.alpha_composite(noz.resize((w, 220), L)); save(use.crop((0, 0, w, 218)), dst + '_use')
    stand = bag.copy(); sd = ImageDraw.Draw(stand); sd.rectangle([0, 0, w, 177], fill=(0, 0, 0, 0)); sd.rectangle([24, 0, 72, 185], fill=(0, 0, 0, 0))
    sd.ellipse([21, 179, 75, 199], fill=(121, 76, 44, 255)); sd.rectangle([40, 199, 56, 216], fill=(96, 56, 30, 255))   # the empty hole and its notch
    save(stand, dst + '_stand')
ART = SEPT + '/Store/kitchen_decor_inventory_2026-11-29/items/'
bottle = up(Image.open(ART + 'b2_milk_bottle.png').convert('RGBA'), 2)
for k in range(5):   # serves left: the milk's surface sinks, glass above it
    b = bottle.copy(); y0, y1 = round(b.height * 0.40), round(b.height * 0.90); line = round(y0 + (4 - k) / 4 * (y1 - y0))
    if line > y0:
        glass = Image.new('RGBA', b.size, (196, 222, 238, 255)); band = Image.new('L', b.size, 0); band.paste(150, (0, y0, b.width, line))
        mixed = Image.composite(glass, b, band); mixed.putalpha(b.split()[3]); b = mixed
    save(b, f'milk_{k}')
save(up(Image.open(ART + 'b1_milk_carton.png').convert('RGBA'), 3), 'bigmilk')
pot = part('cocoa_pot')
for k in range(5): save(pot if k else ImageEnhance.Brightness(ImageEnhance.Color(pot).enhance(0.2)).enhance(0.9), f'cocoa_{k}')
save(up(pot, 2), 'bigcocoa')
save(Image.open(REPO + '/Docs/tools/report_page/ch3lay/set_front.png').convert('RGBA'), 'tableset')
# the same set's table alone, for the two ends of the window seat (20 December 2026): the chairs cut away
tb = Image.open(REPO + '/Docs/tools/report_page/ch3lay/set_front.png').convert('RGBA'); td = ImageDraw.Draw(tb)
td.rectangle([0, 0, 139, 350], fill=(0, 0, 0, 0)); td.rectangle([381, 0, 520, 350], fill=(0, 0, 0, 0))
td.rectangle([0, 158, 158, 350], fill=(0, 0, 0, 0)); td.rectangle([362, 158, 520, 350], fill=(0, 0, 0, 0))
save(tb.crop((130, 0, 390, 350)), 'smalltable')

# ---------------- the game's own: bubbles (made solid, as in the layout pictures), ovens, kitchen
for src, dst in (('1bubble', 'bubble1'), ('bubble2', 'bubble2'), ('bubble3', 'bubble3')):
    b = Image.open(f'{REPO}/Assets/Images/{src}.png').convert('RGBA'); b.putalpha(b.split()[3].point(lambda v: min(255, round(v * 1.9)))); save(b, dst)
OV = REPO + '/Assets/Images/Kitchen/ovens/'
# oven0 = the game's first oven (blue, spot 1), oven1 = its second (white, spot 2); the lit pictures are IMG_4464 and IMG_4461 2
for src, dst in (('IMG_4464 2', 'oven0'), ('IMG_4464', 'oven0_on'), ('IMG_4461 3', 'oven1'), ('IMG_4461 2', 'oven1_on')):
    save(Image.open(OV + src + '.png').convert('RGBA'), dst)
save(Image.open(REPO + '/Assets/Images/Kitchen/kitchen_bg_notree.png').convert('RGB'), 'kitchen')
for old in ('cloth', 'cabinet', 'oven', 'oven_on', 'bubble', 'btn', 'tree_base_flat'):   # the placeholder set's leftovers
    for f in os.listdir(OUT):
        if f == old + '.png' or f == old + '.png.meta' or f.startswith('tree_'): os.remove(os.path.join(OUT, f))
print('ok')
