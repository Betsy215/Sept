"""The game map as one landscape (20 Dec 2026): my own draft painting, PIL only.

Owner, 20 December 2026: "game map design is not good, it should first look like a map, a landscape, then the chapters
are small areas inside the map, and the map should be bigger than the three chapters". So: one tall, wide country
(1500 x 3200, the screen shows about half of it and scrolls) with a west coast, snow and mountains in the north, hills,
a river, a lake, a village, fields and woods; one road runs through it. The three chapters are small places on that
road: the picnic orchard (1), the beach cove (2), the pink cabin in the snow (3).

Usage: python3 worldmap.py OUTDIR [WHOLE.png]  ->  OUTDIR/world_map_a.png (top half) and world_map_b.png (bottom half). It also prints the road as C# for MapScreen (WorldRoad,
WorldStops): keep the two in step."""
import sys, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops
OUT = sys.argv[1]
random.seed(11)
W, H = 1500, 3200
BIC = Image.BICUBIC

def spline(pts, n=20):
    out = []; p = [pts[0]] + list(pts) + [pts[-1]]
    for i in range(1, len(p) - 2):
        p0, p1, p2, p3 = p[i - 1], p[i], p[i + 1], p[i + 2]
        for k in range(n):
            t = k / n; t2 = t * t; t3 = t2 * t
            out.append(tuple(0.5 * ((2 * p1[j]) + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t2 + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t3) for j in (0, 1)))
    out.append(tuple(pts[-1])); return out
def noise(scale, sigma=45): return Image.effect_noise((W // scale + 2, H // scale + 2), sigma).resize((W, H), BIC)
def shade(col, k): return tuple(max(0, min(255, round(c * k))) for c in col)
def wash(canvas, mask, col, soft=7, mottle=0.10, rim=0.16, grain=28):
    """Watercolour: the colour through a soft-edged mask, lighter and darker in blotches, a little darker at the edge."""
    m = mask.filter(ImageFilter.GaussianBlur(soft))
    paint = Image.composite(Image.new('RGB', (W, H), shade(col, 1 + mottle)), Image.new('RGB', (W, H), shade(col, 1 - mottle)), noise(grain))
    if rim:
        inner = mask.filter(ImageFilter.GaussianBlur(soft * 4)); edge = ImageChops.multiply(m, ImageChops.invert(inner)).point(lambda v: min(255, int(v * 2.2 * rim / 0.16)))
        paint = Image.composite(Image.new('RGB', (W, H), shade(col, 0.80)), paint, edge.point(lambda v: v // 2))
    canvas.paste(paint, (0, 0), m)
def poly_mask(pts): m = Image.new('L', (W, H), 0); ImageDraw.Draw(m).polygon(pts, fill=255); return m
def blob(cx, cy, rx, ry, wob=0.18, n=14):
    pts = []
    for i in range(n):
        a = 2 * math.pi * i / n; k = 1 + random.uniform(-wob, wob); pts.append((cx + rx * k * math.cos(a), cy + ry * k * math.sin(a)))
    return spline(pts + pts[:1], 8)
def line_mask(pts, width):
    m = Image.new('L', (W, H), 0); d = ImageDraw.Draw(m); d.line(pts, fill=255, width=width, joint='curve')
    for x, y in (pts[0], pts[-1]): d.ellipse([x - width / 2, y - width / 2, x + width / 2, y + width / 2], fill=255)
    return m.filter(ImageFilter.GaussianBlur(1.2))

# ---------------- the country
ROAD = [(1010, 3230), (965, 2960), (850, 2720), (868, 2530), (985, 2310), (905, 2060), (765, 1860), (650, 1705), (632, 1590), (770, 1425), (905, 1250), (868, 1085), (955, 885), (905, 690), (1005, 490), (1160, 385), (1530, 290)]
STOPS = [3, 8, 13]                                   # the road points where chapters 1, 2 and 3 are
BRANCH = [(985, 2310), (1150, 2255), (1320, 2270), (1530, 2200)]
CH = [ROAD[i] for i in STOPS]
coast = spline([(250, -40), (330, 300), (250, 600), (372, 900), (462, 1180), (585, 1420), (600, 1600), (470, 1790), (345, 2080), (372, 2400), (520, 2700), (640, 2950), (600, 3240)], 24)
land = poly_mask(coast + [(W + 40, H + 40), (W + 40, -40)])
sea = Image.new('RGB', (W, H), (112, 190, 204)); canvas = Image.composite(Image.new('RGB', (W, H), (128, 204, 214)), Image.new('RGB', (W, H), (98, 178, 198)), noise(40))
near = land.filter(ImageFilter.GaussianBlur(46)); canvas.paste(Image.new('RGB', (W, H), (176, 228, 226)), (0, 0), near.point(lambda v: min(255, v * 2) * 3 // 5))   # shallows
d = ImageDraw.Draw(canvas)
for _ in range(150):                                                       # little waves
    x, y = random.randint(10, 640), random.randint(10, H - 10)
    if land.getpixel((x, y)) < 10 and near.getpixel((x, y)) < 110: d.arc([x, y, x + 34, y + 14], 200, 340, fill=(236, 248, 248), width=3)
sand = land.filter(ImageFilter.GaussianBlur(3)).filter(ImageFilter.MaxFilter(31))
cove = poly_mask(blob(CH[1][0] - 20, CH[1][1] - 10, 190, 150, 0.14)); sand = ImageChops.lighter(sand, cove)
wash(canvas, sand, (246, 226, 176), soft=5, rim=0.10)
green = ImageChops.subtract(land.filter(ImageFilter.MinFilter(25)), cove.filter(ImageFilter.MaxFilter(9)))
wash(canvas, green, (158, 204, 120), soft=8, mottle=0.08)
def snow_line(x): return 965 + 55 * math.sin(x / 170) + 35 * math.sin(x / 61 + 1.3)
snow = ImageChops.darker(poly_mask([(0, -40)] + [(x, snow_line(x)) for x in range(0, W + 40, 20)] + [(W + 40, -40)]), green)
wash(canvas, snow, (243, 248, 250), soft=22, mottle=0.03, rim=0.0)
for _ in range(26):                                                        # blue shadows in the snow, patches of snow below the line
    x, y = random.randint(300, W), random.randint(40, 900)
    wash(canvas, ImageChops.darker(poly_mask(blob(x, y, random.randint(50, 130), random.randint(20, 50), 0.3)), snow), (222, 234, 244), soft=12, mottle=0.02, rim=0)
for _ in range(14):
    x = random.randint(420, W); y = snow_line(x) + random.randint(30, 150)
    wash(canvas, ImageChops.darker(poly_mask(blob(x, y, random.randint(30, 80), random.randint(14, 34), 0.3)), green), (243, 248, 250), soft=8, mottle=0.02, rim=0)
for _ in range(60):                                                        # hills and hollows in the green
    x, y = random.randint(380, W), random.randint(1080, H)
    wash(canvas, ImageChops.darker(poly_mask(blob(x, y, random.randint(70, 190), random.randint(40, 100), 0.3)), ImageChops.subtract(green, snow)), random.choice(((142, 192, 108), (174, 214, 128), (168, 208, 116), (150, 198, 126))), soft=22, mottle=0.05, rim=0)
for cx, cy, ang, cols in ((1180, 2150, -12, ((238, 214, 120), (190, 216, 120))), (1040, 2890, 8, ((232, 200, 110), (170, 206, 110), (214, 222, 140))), (1330, 1250, 20, ((226, 206, 120), (182, 210, 116)))):   # fields
    for k in range(len(cols) * 2):
        fx, fy = cx + (k % 2) * 120 - 60, cy + (k // 2) * 84 - 60; col = cols[k % len(cols)]
        f = Image.new('L', (W, H), 0); ImageDraw.Draw(f).polygon([(fx + dx * math.cos(math.radians(ang)) - dy * math.sin(math.radians(ang)), fy + dx * math.sin(math.radians(ang)) + dy * math.cos(math.radians(ang))) for dx, dy in ((-54, -36), (54, -36), (54, 36), (-54, 36))], fill=255)
        wash(canvas, f, col, soft=2, mottle=0.05, rim=0.12); d = ImageDraw.Draw(canvas)
        for s in range(-30, 31, 12):
            a = math.radians(ang); d.line([(fx - 50 * math.cos(a) - s * math.sin(a), fy - 50 * math.sin(a) + s * math.cos(a)), (fx + 50 * math.cos(a) - s * math.sin(a), fy + 50 * math.sin(a) + s * math.cos(a))], fill=shade(col, 0.88), width=2)
river = spline([(1120, 250), (1060, 480), (1090, 700), (960, 860), (840, 1010), (700, 1150), (585, 1262), (480, 1290)], 20)
wash(canvas, line_mask(river, 30), (120, 190, 214), soft=2, mottle=0.04, rim=0.2)
wash(canvas, poly_mask(blob(1210, 1760, 170, 96, 0.16)), (120, 190, 214), soft=3, mottle=0.04, rim=0.2)
wash(canvas, ImageChops.darker(poly_mask(blob(760, 330, 120, 60, 0.2)), snow), (196, 226, 240), soft=3, mottle=0.02, rim=0.2)   # the frozen pond
for cx, cy, rx, ry, col in ((CH[0][0] + 30, CH[0][1] - 20, 200, 140, (184, 222, 132)), (CH[2][0] - 10, CH[2][1] - 30, 180, 120, (250, 252, 253))):   # the clearings of chapters 1 and 3
    wash(canvas, poly_mask(blob(cx, cy, rx, ry, 0.12)), col, soft=14, mottle=0.03, rim=0)
AREAS = ((898, 2500, 222, 164), (612, 1575, 205, 162), (880, 655, 200, 146))          # each chapter's small area: a dashed line round it, as on a map
d = ImageDraw.Draw(canvas)
for cx, cy, rx, ry in AREAS:
    ring = blob(cx, cy, rx, ry, 0.05, 18)
    for i in range(0, len(ring) - 3, 5): d.line(ring[i:i + 4], fill=(255, 250, 236) if cy > 1000 else (142, 170, 204), width=6, joint='curve')   # blue-grey on the snow
for _ in range(110):                                                       # flowers in the picnic meadow
    a = random.uniform(0, 2 * math.pi); k = math.sqrt(random.random()); x, y = AREAS[0][0] + 200 * k * math.cos(a), AREAS[0][1] + 145 * k * math.sin(a)
    col = random.choice(((255, 255, 250), (255, 214, 226), (255, 236, 150))); d.ellipse([x - 3, y - 3, x + 3, y + 3], fill=col)
road = spline(ROAD, 16); branch = spline(BRANCH, 16)
for path in (road, branch):
    wash(canvas, line_mask(path, 34), (196, 160, 112), soft=1.5, mottle=0.04, rim=0)
for path in (road, branch):
    wash(canvas, line_mask(path, 24), (240, 220, 178), soft=1.5, mottle=0.04, rim=0)
d = ImageDraw.Draw(canvas)
for path in (road, branch):
    for i in range(4, len(path) - 4, 5): d.line([path[i], path[i + 2]], fill=(214, 188, 142), width=3)

# ---------------- things on it: small pictures drawn big and shrunk, pasted from the far side to the near side
S = 3
def sprite(w, h, draw):
    im = Image.new('RGBA', (w * S, h * S), (0, 0, 0, 0)); draw(ImageDraw.Draw(im), lambda *v: [x * S for x in v]); return im.resize((w, h), Image.LANCZOS)
INK = (104, 74, 52, 255)
def tree(col, apples=False):
    def f(d, s):
        d.ellipse(s(8, 44, 48, 58), fill=(60, 90, 50, 70)); d.rectangle(s(25, 36, 31, 52), fill=(134, 96, 64, 255))
        d.ellipse(s(4, 4, 52, 44), fill=shade(col, 0.82) + (255,)); d.ellipse(s(6, 2, 48, 38), fill=col + (255,)); d.ellipse(s(12, 6, 30, 20), fill=shade(col, 1.12) + (255,))
        if apples:
            for x, y in ((16, 24), (34, 14), (38, 30), (24, 34)): d.ellipse(s(x, y, x + 7, y + 7), fill=(222, 70, 60, 255))
    return sprite(56, 60, f)
def pine(snowy):
    def f(d, s):
        d.ellipse(s(8, 62, 44, 72), fill=(60, 80, 90, 60)); d.rectangle(s(23, 54, 29, 68), fill=(120, 86, 60, 255))
        for i, (y0, y1, hw) in enumerate(((30, 60, 22), (16, 44, 17), (2, 28, 12))):
            d.polygon(s(26, y0, 26 - hw, y1, 26 + hw, y1), fill=(70, 128, 96, 255) if i % 2 == 0 else (84, 142, 106, 255))
            if snowy: d.polygon(s(26, y0, 26 - hw * 0.55, y0 + (y1 - y0) * 0.5, 26 + hw * 0.55, y0 + (y1 - y0) * 0.5), fill=(246, 250, 252, 255))
    return sprite(52, 74, f)
def mountain(w, h):
    def f(d, s):
        d.polygon(s(w / 2, 4, 4, h - 4, w - 4, h - 4), fill=(150, 162, 184, 255)); d.polygon(s(w / 2, 4, w * 0.56, h - 4, w - 4, h - 4), fill=(126, 140, 166, 255))
        d.polygon(s(w / 2, 4, w * 0.36, h * 0.36, w * 0.44, h * 0.30, w * 0.5, h * 0.40, w * 0.57, h * 0.30, w * 0.65, h * 0.38), fill=(250, 252, 254, 255))
    return sprite(w, h, f)
def house(roof):
    def f(d, s):
        d.ellipse(s(4, 40, 46, 50), fill=(60, 80, 50, 60)); d.rectangle(s(8, 22, 42, 46), fill=(250, 240, 220, 255), outline=INK, width=S)
        d.polygon(s(4, 24, 25, 6, 46, 24), fill=roof + (255,), outline=INK); d.rectangle(s(21, 32, 29, 46), fill=(150, 104, 70, 255)); d.rectangle(s(12, 28, 18, 34), fill=(250, 214, 120, 255))
    return sprite(50, 52, f)
def palm():
    def f(d, s):
        d.ellipse(s(14, 76, 50, 86), fill=(120, 100, 60, 60)); d.line(s(30, 82, 34, 56, 40, 30), fill=(150, 110, 70, 255), width=6 * S, joint='curve')
        for a in range(0, 360, 51):
            x, y = 40 + 26 * math.cos(math.radians(a)), 28 + 16 * math.sin(math.radians(a)); d.line(s(40, 30, x, y), fill=(70, 150, 90, 255), width=7 * S); d.ellipse(s(x - 6, y - 4, x + 6, y + 4), fill=(92, 170, 104, 255))
    return sprite(72, 90, f)
def umbrella(col):
    def f(d, s):
        d.line(s(24, 20, 24, 50), fill=INK, width=2 * S)
        for i in range(6): d.pieslice(s(2, 4, 46, 44), 180 + i * 30, 210 + i * 30, fill=(col if i % 2 == 0 else (252, 248, 240)) + (255,))
        d.ellipse(s(10, 46, 38, 54), fill=(120, 100, 60, 60))
    return sprite(48, 56, f)
def cabin():
    def f(d, s):
        d.ellipse(s(6, 108, 134, 126), fill=(90, 110, 140, 70)); d.rectangle(s(104, 14, 116, 40), fill=(170, 110, 100, 255), outline=INK, width=S)
        for i, (x, y, r) in enumerate(((112, 6, 7), (120, -4, 9), (130, -12, 6))): d.ellipse(s(x - r, y - r + 10, x + r, y + r + 10), fill=(250, 250, 252, 220))
        d.rectangle(s(18, 58, 122, 116), fill=(246, 176, 188, 255), outline=INK, width=S)
        for y in range(70, 116, 12): d.line(s(20, y, 120, y), fill=(232, 150, 166, 255), width=S)
        d.polygon(s(8, 62, 70, 12, 132, 62), fill=(252, 252, 254, 255), outline=INK)
        for x in range(14, 126, 14): d.pieslice(s(x, 54, x + 14, 70), 0, 180, fill=(255, 246, 232, 255), outline=INK)
        d.rounded_rectangle(s(58, 78, 82, 116), radius=10 * S, fill=(150, 96, 70, 255), outline=INK, width=S)
        for x in (28, 94): d.rectangle(s(x, 78, x + 20, 98), fill=(254, 222, 130, 255), outline=INK, width=S); d.line(s(x + 10, 78, x + 10, 98), fill=INK, width=S)
        d.ellipse(s(62, 32, 78, 48), fill=(254, 222, 130, 255), outline=INK, width=S)
    return sprite(140, 128, f)
def blanket():
    def f(d, s):
        for i in range(6):
            for j in range(6): d.polygon(s(*sum(([36 + (i - j) * 9 + dx, 6 + (i + j) * 5 + dy] for dx, dy in ((0, 0), (9, 5), (0, 10), (-9, 5))), [])), fill=(226, 70, 64, 255) if (i + j) % 2 == 0 else (252, 248, 240, 255))
        d.ellipse(s(26, 24, 44, 38), fill=(190, 140, 90, 255), outline=INK, width=S); d.ellipse(s(31, 22, 39, 30), fill=(222, 70, 60, 255))
    return sprite(74, 72, f)
def small(kind):
    def f(d, s):
        if kind == 'snowman':
            d.ellipse(s(6, 22, 34, 46), fill=(252, 252, 254, 255), outline=(170, 186, 204, 255), width=S); d.ellipse(s(11, 6, 29, 24), fill=(252, 252, 254, 255), outline=(170, 186, 204, 255), width=S); d.polygon(s(20, 14, 30, 16, 20, 18), fill=(240, 140, 60, 255)); d.line(s(10, 22, 30, 22), fill=(222, 70, 60, 255), width=3 * S)
        if kind == 'boat':
            d.polygon(s(4, 30, 44, 30, 36, 40, 10, 40), fill=(214, 96, 80, 255), outline=INK); d.line(s(24, 30, 24, 4), fill=INK, width=S); d.polygon(s(26, 6, 26, 26, 42, 26), fill=(252, 250, 244, 255), outline=INK); d.polygon(s(22, 10, 22, 26, 10, 26), fill=(250, 226, 150, 255), outline=INK)
        if kind == 'light':
            d.ellipse(s(4, 60, 40, 72), fill=(120, 110, 80, 70)); d.polygon(s(14, 66, 30, 66, 27, 18, 17, 18), fill=(252, 250, 244, 255), outline=INK)
            for y in (30, 46): d.rectangle(s(15, y, 29, y + 8), fill=(222, 70, 60, 255))
            d.rectangle(s(15, 10, 29, 18), fill=(254, 222, 130, 255), outline=INK, width=S); d.polygon(s(13, 10, 22, 2, 31, 10), fill=(222, 70, 60, 255), outline=INK)
        if kind == 'mill':
            d.polygon(s(16, 60, 36, 60, 32, 26, 20, 26), fill=(250, 240, 220, 255), outline=INK); d.polygon(s(18, 26, 26, 16, 34, 26), fill=(150, 104, 70, 255), outline=INK)
            for a in (20, 110, 200, 290): d.line(s(26, 24, 26 + 22 * math.cos(math.radians(a)), 24 + 22 * math.sin(math.radians(a))), fill=INK, width=3 * S)
        if kind == 'bridge':
            d.rounded_rectangle(s(2, 8, 62, 30), radius=6 * S, fill=(176, 130, 92, 255), outline=INK, width=S)
            for x in range(8, 60, 9): d.line(s(x, 9, x, 29), fill=(140, 100, 70, 255), width=S)
        if kind == 'table':
            d.ellipse(s(4, 44, 62, 60), fill=(70, 100, 60, 60)); d.rectangle(s(8, 22, 58, 32), fill=(196, 150, 104, 255), outline=INK, width=S)
            for x in (14, 48): d.line(s(x, 32, x, 52), fill=INK, width=2 * S)
            d.rectangle(s(2, 38, 64, 44), fill=(176, 130, 92, 255), outline=INK, width=S); d.ellipse(s(26, 12, 40, 24), fill=(222, 70, 60, 255)); d.rectangle(s(42, 14, 50, 22), fill=(250, 226, 150, 255), outline=INK, width=S)
        if kind == 'basket':
            d.ellipse(s(8, 40, 50, 52), fill=(70, 100, 60, 60)); d.arc(s(14, 8, 46, 44), 180, 360, fill=INK, width=2 * S); d.rounded_rectangle(s(10, 24, 50, 48), radius=6 * S, fill=(206, 160, 104, 255), outline=INK, width=S)
            for x in (22, 32, 40): d.ellipse(s(x - 6, 16, x + 6, 28), fill=(222, 70, 60, 255))
        if kind == 'rock':
            d.polygon(s(4, 24, 12, 8, 26, 4, 36, 14, 40, 26), fill=(170, 176, 184, 255), outline=(120, 128, 140, 255)); d.polygon(s(12, 8, 26, 4, 22, 16), fill=(206, 212, 218, 255))
    return sprite(66, 74, f)
things = []   # (y of the foot, x, picture)
def put(pic, x, y): things.append((y, x, pic))
GREENS = ((96, 160, 96), (112, 172, 100), (84, 150, 104), (126, 180, 96))
TREES = [tree(c) for c in GREENS]; APPLE = tree((104, 168, 92), True); PINE = [pine(False), pine(True)]
near_road = line_mask(road, 110).filter(ImageFilter.MaxFilter(15)); water = ImageChops.lighter(line_mask(river, 60), poly_mask(blob(1210, 1760, 190, 116, 0.05)))
keep_clear = [(CH[0][0] + 30, CH[0][1] - 20, 200), (CH[1][0], CH[1][1], 210), (CH[2][0] - 10, CH[2][1] - 30, 190)]
def free(x, y):
    if not (0 < x < W and 0 < y < H) or green.getpixel((x, y)) < 200 or near_road.getpixel((x, y)) > 40 or water.getpixel((x, y)) > 40: return False
    return all((x - cx) ** 2 + (y - cy) ** 2 > r * r for cx, cy, r in keep_clear)
def wood(cx, cy, rx, ry, n, kinds):
    for _ in range(n):
        a = random.uniform(0, 2 * math.pi); k = math.sqrt(random.random()); x, y = round(cx + rx * k * math.cos(a)), round(cy + ry * k * math.sin(a))
        if free(x, y): put(random.choice(kinds), x, y)
for cx, cy, rx, ry, n in ((600, 470, 170, 120, 26), (1280, 640, 180, 150, 30), (1040, 900, 120, 70, 14), (1380, 930, 110, 90, 16), (520, 760, 110, 110, 16), (700, 120, 90, 60, 8)):
    wood(cx, cy, rx, ry, n, [PINE[1]])
for cx, cy, rx, ry, n in ((1120, 1260, 150, 110, 26), (1340, 1490, 130, 110, 24), (700, 2060, 140, 110, 24), (1260, 2760, 190, 140, 36), (700, 2960, 150, 120, 26), (560, 2330, 110, 130, 18), (1380, 1960, 100, 120, 16), (960, 1560, 110, 80, 14), (1100, 3080, 120, 70, 12)):
    wood(cx, cy, rx, ry, n, TREES)
for cx, cy, w, h in ((640, 250, 250, 210), (900, 190, 290, 250), (1180, 260, 270, 230), (1400, 200, 230, 200), (1050, 150, 200, 170), (480, 180, 190, 160), (1340, 470, 200, 170)):
    put(mountain(w, h), cx, cy + h // 2)
for x, y, roof in ((1150, 1990, (214, 96, 80)), (1215, 1975, (96, 140, 190)), (1185, 2040, (232, 170, 80)), (1255, 2035, (214, 96, 80)), (1120, 2060, (120, 160, 110))): put(house(roof), x, y)
put(small('mill'), 1330, 2390); put(small('light'), 452, 2640); put(small('rock'), 300, 2260); put(small('rock'), 250, 1180)
# chapter 1: the picnic orchard
for dx, dy in ((-150, -90), (-60, -120), (40, -125), (140, -95), (190, -20), (-170, 10), (150, 60), (-110, 80)): put(APPLE, CH[0][0] + 30 + dx, CH[0][1] - 20 + dy)
put(blanket(), CH[0][0] + 150, CH[0][1] + 40); put(small('table'), CH[0][0] - 96, CH[0][1] + 30); put(small('basket'), CH[0][0] + 120, CH[0][1] - 44)
# chapter 2: the beach cove
for dx, dy in ((-10, -120), (70, -100), (120, -40), (-110, 70)): put(palm(), CH[1][0] + dx, CH[1][1] + dy)
put(umbrella((226, 70, 64)), CH[1][0] - 110, CH[1][1] - 20); put(umbrella((70, 150, 200)), CH[1][0] - 70, CH[1][1] + 40); put(umbrella((240, 180, 70)), CH[1][0] - 150, CH[1][1] + 30)
# chapter 3: the pink cabin
put(cabin(), CH[2][0] - 70, CH[2][1] - 6); put(small('snowman'), CH[2][0] + 60, CH[2][1] + 14)
for dx, dy in ((-190, -60), (-150, 30), (20, -110), (110, -90), (150, -10), (-30, -140), (-110, -120)): put(PINE[1], CH[2][0] + dx, CH[2][1] + dy)
for y, x, pic in sorted(things, key=lambda t: t[0]):
    canvas.paste(pic, (round(x - pic.width / 2), round(y - pic.height + 6)), pic)
# the bridge where the road meets the river, boats and an island in the sea
bx, by = min(road, key=lambda p: min((p[0] - r[0]) ** 2 + (p[1] - r[1]) ** 2 for r in river)); b = small('bridge').rotate(-62, expand=True, resample=BIC); canvas.paste(b, (round(bx - b.width / 2), round(by - b.height / 2)), b)
for x, y in ((170, 1700), (120, 480), (240, 2900)): p = small('boat'); canvas.paste(p, (x, y), p)
wash(canvas, poly_mask(blob(150, 930, 70, 46, 0.2)), (246, 226, 176), soft=3, rim=0.1); wash(canvas, poly_mask(blob(150, 924, 44, 26, 0.2)), (150, 198, 120), soft=3, rim=0.1); p = palm(); canvas.paste(p, (120, 850), p)

# ---------------- paper: a little grain, a warm tint, darker corners
grain = Image.effect_noise((W, H), 9).convert('RGB'); canvas = ImageChops.multiply(canvas, Image.blend(Image.new('RGB', (W, H), (255, 255, 255)), grain, 0.10).point(lambda v: min(255, v + 14)))
canvas = Image.blend(canvas, Image.new('RGB', (W, H), (250, 236, 206)), 0.07)
canvas.crop((0, 0, W, H // 2)).save(OUT + '/world_map_a.png'); canvas.crop((0, H // 2, W, H)).save(OUT + '/world_map_b.png')   # two tiles: the project imports pictures at 2048 at most
if len(sys.argv) > 2: canvas.save(sys.argv[2])
def cs(pts): return ', '.join(f'new Vector2({round(x)}f, {round(y)}f)' for x, y in pts)
print('WorldRoad = { ' + cs(ROAD) + ' };'); print('WorldStops = { ' + ', '.join(str(i) for i in STOPS) + ' };'); print('size', W, H)
