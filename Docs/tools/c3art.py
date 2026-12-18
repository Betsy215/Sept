"""Placeholder art for the chapter 3 play prototype (18 Dec 2026). Everything is simple flat shapes: the owner tests the
play, not the look. Usage: python3 c3art.py OUTDIR  (the game reads them from Resources/Chapter3/proto)."""
import sys, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops
OUT = sys.argv[1]
random.seed(3)
S = 3   # supersample

def canvas(w, h): return Image.new('RGBA', (w * S, h * S), (0, 0, 0, 0))
def save(im, name, size=None):
    w, h = im.size
    im = im.resize(size or (w // S, h // S), Image.LANCZOS); im.save(OUT + '/' + name + '.png'); return im
def sc(*v): return [x * S for x in v]
INK = (110, 66, 40, 255)

# ---------------- cookies
N = 240
def mask_star():
    m = Image.new('L', (N * S, N * S), 0); d = ImageDraw.Draw(m); c = N * S / 2; pts = []
    for i in range(10):
        a = -math.pi / 2 + i * math.pi / 5; r = (104 if i % 2 == 0 else 52) * S
        pts.append((c + r * math.cos(a), c + 6 * S + r * math.sin(a)))
    d.polygon(pts, fill=255); return m
def mask_heart():
    m = Image.new('L', (N * S, N * S), 0); d = ImageDraw.Draw(m)
    d.ellipse(sc(22, 30, 128, 136), fill=255); d.ellipse(sc(112, 30, 218, 136), fill=255)
    d.polygon([(x * S, y * S) for x, y in ((30, 108), (210, 108), (120, 222))], fill=255); return m
def mask_tree():
    m = Image.new('L', (N * S, N * S), 0); d = ImageDraw.Draw(m)
    for top, bot, half in ((14, 92, 62), (56, 146, 82), (104, 196, 100)):
        d.polygon([(120 * S, top * S), ((120 - half) * S, bot * S), ((120 + half) * S, bot * S)], fill=255)
    d.rectangle(sc(100, 190, 140, 228), fill=255); return m
def mask_man():
    m = Image.new('L', (N * S, N * S), 0); d = ImageDraw.Draw(m)
    d.ellipse(sc(82, 10, 158, 86), fill=255)                                   # head
    d.rounded_rectangle(sc(84, 76, 156, 170), radius=26 * S, fill=255)         # body
    d.line(sc(92, 100, 34, 124), fill=255, width=34 * S); d.line(sc(148, 100, 206, 124), fill=255, width=34 * S)   # arms
    d.ellipse(sc(18, 108, 52, 142), fill=255); d.ellipse(sc(188, 108, 222, 142), fill=255)
    d.line(sc(104, 160, 82, 214), fill=255, width=36 * S); d.line(sc(136, 160, 158, 214), fill=255, width=36 * S)  # legs
    d.ellipse(sc(64, 196, 100, 232), fill=255); d.ellipse(sc(140, 196, 176, 232), fill=255); return m
def soft(m, r): return m.filter(ImageFilter.GaussianBlur(r * S)).point(lambda v: 255 if v > 128 else 0)
def erode(m, r): return m.filter(ImageFilter.MinFilter(2 * int(r * S // 2) + 1)) if r > 0 else m
def smooth(m): return m.filter(ImageFilter.GaussianBlur(1.2 * S))
def fill(m, col):
    im = Image.new('RGBA', m.size, col); im.putalpha(ImageChops.multiply(smooth(m), Image.new('L', m.size, col[3]))); return im

def cookie(name, m):
    m = soft(m, 5)
    base = fill(m, (150, 96, 54, 255)); base.alpha_composite(fill(erode(m, 5), (214, 160, 98, 255)))       # darker rim, biscuit inside
    hi = fill(erode(m, 12), (226, 176, 114, 255)); base.alpha_composite(hi)
    flood = fill(erode(m, 13), (255, 255, 255, 255))
    # a little shine on the icing
    sh = Image.new('L', m.size, 0); ImageDraw.Draw(sh).ellipse(sc(70, 40, 130, 70), fill=90); sh = ImageChops.multiply(sh.filter(ImageFilter.GaussianBlur(8 * S)), erode(m, 16))
    shade = Image.new('RGBA', m.size, (225, 225, 225, 255)); shade.putalpha(ImageChops.multiply(smooth(erode(m, 13)), Image.new('L', m.size, 255)))
    flood = Image.composite(flood, shade, erode(m, 17).filter(ImageFilter.GaussianBlur(2 * S)))
    # piped line: a ring well inside, plus a wavy row of dots across the middle
    ring = ImageChops.subtract(erode(m, 22), erode(m, 30))
    dots = Image.new('L', m.size, 0); dd = ImageDraw.Draw(dots)
    inner = erode(m, 38); px = inner.load(); placed = []
    for _ in range(4000):
        x, y = random.randint(20, N - 20), random.randint(20, N - 20)
        if px[x * S, y * S] and all((x - a) ** 2 + (y - b) ** 2 > 34 ** 2 for a, b in placed):
            placed.append((x, y)); dd.ellipse(sc(x - 8, y - 8, x + 8, y + 8), fill=255)
        if len(placed) >= 5: break
    pipe = fill(ImageChops.lighter(ring, dots), (255, 255, 255, 255))
    # sprinkles
    deco = Image.new('RGBA', m.size, (0, 0, 0, 0)); dc = ImageDraw.Draw(deco); inner2 = erode(m, 20).load(); n = 0
    cols = ((236, 88, 96), (92, 170, 232), (250, 204, 70), (120, 200, 120), (255, 255, 255))
    for _ in range(6000):
        x, y = random.randint(16, N - 16), random.randint(16, N - 16)
        if inner2[x * S, y * S]:
            a = random.random() * math.pi; l = 9
            dc.line(sc(x - l * math.cos(a), y - l * math.sin(a), x + l * math.cos(a), y + l * math.sin(a)), fill=(90, 50, 30, 255), width=8 * S)
            dc.line(sc(x - l * math.cos(a), y - l * math.sin(a), x + l * math.cos(a), y + l * math.sin(a)), fill=cols[n % len(cols)] + (255,), width=5 * S)
            n += 1
        if n >= 16: break
    for part, im in (('base', base), ('flood', flood), ('pipe', pipe), ('deco', deco)):
        flat = save(im, f'{name}_{part}_flat')
        tilt = Image.new('RGBA', (N, 200), (0, 0, 0, 0)); sq = flat.resize((N, 185), Image.LANCZOS)
        if part == 'base':
            edge = Image.new('RGBA', sq.size, (120, 74, 40, 255)); edge.putalpha(sq.getchannel('A'))
            for k in range(1, 13): tilt.alpha_composite(edge, (0, k))
        tilt.alpha_composite(sq, (0, 0)); tilt.save(OUT + f'/{name}_{part}_tilt.png')
for n, m in (('star', mask_star()), ('heart', mask_heart()), ('tree', mask_tree()), ('man', mask_man())): cookie(n, m)

# ---------------- table things
def rr(d, box, r, fillc, outline=INK, w=5): d.rounded_rectangle(sc(*box), radius=r * S, fill=fillc, outline=outline, width=w * S)

im = canvas(170, 120); d = ImageDraw.Draw(im)                       # small angled tray
rr(d, (4, 14, 166, 116), 22, (150, 156, 166, 255)); rr(d, (14, 20, 156, 102), 16, (206, 212, 220, 255), (128, 134, 146, 255), 3); save(im, 'tray')

im = canvas(660, 400); d = ImageDraw.Draw(im)                       # the decorating board, seen flat
rr(d, (4, 4, 656, 396), 34, (136, 142, 154, 255), (84, 88, 100, 255), 6); rr(d, (26, 26, 634, 374), 18, (250, 244, 228, 255), (214, 204, 180, 255), 3)
for cx in (180, 480): d.ellipse(sc(cx - 130, 70, cx + 130, 330), outline=(226, 214, 190, 255), width=4 * S)
save(im, 'board')

im = canvas(470, 190); d = ImageDraw.Draw(im)                       # the serve plate (angled oval)
d.ellipse(sc(6, 26, 464, 186), fill=(170, 150, 150, 120)); d.ellipse(sc(4, 6, 466, 170), fill=(255, 252, 246, 255), outline=INK, width=5 * S)
d.ellipse(sc(40, 26, 430, 146), outline=(232, 222, 210, 255), width=4 * S); save(im, 'plate')

for name, col in (('white', (252, 248, 238)), ('pink', (244, 150, 172)), ('choco', (122, 76, 50))):   # piping bags
    im = canvas(140, 260); d = ImageDraw.Draw(im)
    d.polygon([(x * S, y * S) for x, y in ((18, 20), (122, 20), (84, 214), (56, 214))], fill=col + (255,), outline=INK); d.line(sc(18, 20, 122, 20, 84, 214, 56, 214, 18, 20), fill=INK, width=5 * S, joint='curve')
    d.polygon([(x * S, y * S) for x, y in ((56, 210), (84, 210), (74, 252), (66, 252))], fill=(196, 200, 208, 255), outline=INK)
    d.ellipse(sc(14, 4, 126, 40), fill=tuple(min(255, c + 14) for c in col) + (255,), outline=INK, width=5 * S)
    d.line(sc(40, 60, 54, 180), fill=(255, 255, 255, 110), width=8 * S); save(im, 'bag_' + name)

im = canvas(170, 220); d = ImageDraw.Draw(im)                       # the sprinkles jar
rr(d, (18, 44, 152, 214), 26, (226, 240, 246, 235)); rr(d, (30, 8, 140, 52), 12, (226, 96, 96, 255))
for k in range(46):
    x, y = random.randint(34, 136), random.randint(96, 200); a = random.random() * math.pi
    d.line(sc(x - 7 * math.cos(a), y - 7 * math.sin(a), x + 7 * math.cos(a), y + 7 * math.sin(a)), fill=random.choice(((236, 88, 96), (92, 170, 232), (250, 204, 70), (120, 200, 120))) + (255,), width=5 * S)
save(im, 'jar')

def bottle(level, big=False):                                       # milk bottle, 0..4 serves
    im = canvas(120, 240); d = ImageDraw.Draw(im)
    body = Image.new('L', im.size, 0); bd = ImageDraw.Draw(body)
    bd.rounded_rectangle(sc(16, 84, 104, 232), radius=20 * S, fill=255); bd.polygon([(x * S, y * S) for x, y in ((16, 104), (104, 104), (82, 40), (38, 40))], fill=255); bd.rectangle(sc(38, 22, 82, 60), fill=255)
    glass = Image.new('RGBA', im.size, (222, 238, 246, 220)); glass.putalpha(ImageChops.multiply(body, Image.new('L', im.size, 220))); im.alpha_composite(glass)
    top = 232 - (232 - 70) * level / 4.0
    milk = Image.new('L', im.size, 0); ImageDraw.Draw(milk).rectangle(sc(0, top, 120, 240), fill=255)
    mk = Image.new('RGBA', im.size, (255, 253, 246, 255)); mk.putalpha(ImageChops.multiply(milk, erode(body, 5))); im.alpha_composite(mk)
    edge = ImageChops.subtract(body, erode(body, 5)); ol = Image.new('RGBA', im.size, INK); ol.putalpha(edge); im.alpha_composite(ol)
    rr(d, (32, 6, 88, 28), 8, (92, 150, 220, 255)); rr(d, (30, 120, 90, 176), 8, (255, 255, 255, 255), (92, 150, 220, 255), 3)
    return im
for k in range(5): save(bottle(k), f'milk_{k}')
save(bottle(4), 'bigmilk', (240, 480))

def pot(level):                                                     # cocoa jug, 0..4 serves
    im = canvas(190, 200); d = ImageDraw.Draw(im)
    d.arc(sc(120, 60, 186, 150), -90, 90, fill=INK, width=14 * S); d.arc(sc(120, 60, 186, 150), -90, 90, fill=(214, 84, 76, 255), width=8 * S)
    rr(d, (14, 36, 146, 194), 26, (214, 84, 76, 255)); d.ellipse(sc(14, 18, 146, 62), fill=(246, 232, 222, 255), outline=INK, width=5 * S)
    if level > 0: d.ellipse(sc(24, 24, 136, 56), fill=(104, 62, 40, 255))
    for k in range(4):
        x = 32 + k * 26; d.ellipse(sc(x, 104, x + 20, 124), fill=(104, 62, 40, 255) if k < level else (246, 232, 222, 255), outline=INK, width=3 * S)
    return im
for k in range(5): save(pot(k), f'cocoa_{k}')
save(pot(4), 'bigcocoa', (380, 400))

def cup(col, name):
    im = canvas(120, 110); d = ImageDraw.Draw(im)
    d.arc(sc(74, 34, 116, 84), -90, 90, fill=INK, width=8 * S)
    rr(d, (10, 22, 90, 104), 16, (255, 252, 246, 255)); d.ellipse(sc(10, 10, 90, 38), fill=col, outline=INK, width=5 * S); save(im, name)
cup((255, 255, 250, 255), 'cup_milk'); cup((110, 66, 42, 255), 'cup_cocoa')

for name, glow in (('oven', (70, 60, 62, 255)), ('oven_on', (255, 176, 72, 255)), ('oven_done', (150, 214, 130, 255))):
    im = canvas(380, 340); d = ImageDraw.Draw(im)
    rr(d, (6, 6, 374, 334), 26, (230, 222, 212, 255)); rr(d, (40, 86, 340, 300), 18, glow, INK, 6)
    for k in range(3): d.ellipse(sc(60 + k * 60, 28, 96 + k * 60, 64), fill=(196, 96, 86, 255), outline=INK, width=4 * S)
    d.line(sc(70, 110, 310, 110), fill=(200, 200, 200, 255), width=8 * S); save(im, name)

im = canvas(440, 220); d = ImageDraw.Draw(im)                       # speech bubble
rr(d, (6, 6, 434, 184), 40, (255, 255, 255, 255)); d.polygon([(x * S, y * S) for x, y in ((190, 180), (250, 180), (220, 216))], fill=(255, 255, 255, 255), outline=INK)
d.line(sc(194, 182, 246, 182), fill=(255, 255, 255, 255), width=8 * S); save(im, 'bubble')

im = canvas(300, 110); d = ImageDraw.Draw(im); rr(d, (5, 5, 295, 105), 30, (250, 232, 196, 255), INK, 6); save(im, 'btn')

# a café table with two chairs, seen from the front
im = canvas(420, 330); d = ImageDraw.Draw(im)
for x in (30, 300):
    rr(d, (x, 60, x + 90, 200), 14, (176, 120, 84, 255)); rr(d, (x + 6, 190, x + 84, 220), 8, (196, 138, 98, 255))
    d.line(sc(x + 12, 220, x + 12, 320), fill=INK, width=10 * S); d.line(sc(x + 78, 220, x + 78, 320), fill=INK, width=10 * S)
d.line(sc(210, 190, 210, 320), fill=INK, width=18 * S); d.ellipse(sc(150, 300, 270, 328), fill=(120, 80, 56, 255))
d.ellipse(sc(70, 130, 350, 220), fill=(246, 198, 206, 255), outline=INK, width=6 * S); d.ellipse(sc(100, 142, 320, 200), outline=(255, 236, 240, 255), width=5 * S)
save(im, 'tableset')

# the room: wall, window with snow, floor; and the serve table's cloth (pink gingham)
W, H = 1080, 1920
room = Image.new('RGB', (W, H), (244, 226, 204)); d = ImageDraw.Draw(room)
d.rectangle([0, 0, W, 520], fill=(250, 236, 218)); d.rectangle([0, 520, W, 560], fill=(214, 170, 136)); d.rectangle([0, 560, W, 1000], fill=(232, 196, 164))
for x in range(0, W, 120): d.line([x, 560, x, 1000], fill=(214, 176, 146), width=4)
d.rounded_rectangle([340, 150, 740, 480], radius=24, fill=(176, 212, 236), outline=(150, 100, 70), width=14)
d.ellipse([300, 400, 620, 560], fill=(244, 248, 252)); d.ellipse([520, 420, 800, 560], fill=(232, 240, 248)); d.rectangle([340, 480, 740, 500], fill=(150, 100, 70))
d.line([540, 150, 540, 480], fill=(150, 100, 70), width=10); d.line([340, 310, 740, 310], fill=(150, 100, 70), width=10)
for _ in range(40):
    x, y = random.randint(350, 730), random.randint(160, 400); d.ellipse([x, y, x + 6, y + 6], fill=(255, 255, 255))
d.rectangle([0, 1000, W, H], fill=(196, 150, 112))
for y in range(1000, H, 70): d.line([0, y, W, y], fill=(176, 132, 98), width=4)
room.save(OUT + '/room.png')
cloth = Image.new('RGB', (W, 1240), (252, 240, 240)); d = ImageDraw.Draw(cloth, 'RGBA')
for x in range(0, W, 120): d.rectangle([x, 0, x + 60, 1240], fill=(240, 130, 150, 110))
for y in range(0, 1240, 120): d.rectangle([0, y, W, y + 60], fill=(240, 130, 150, 110))
d.rectangle([0, 0, W, 16], fill=(214, 96, 120, 255))
cloth.save(OUT + '/cloth.png')
kit = Image.new('RGB', (W, H), (236, 226, 210)); d = ImageDraw.Draw(kit)
d.rectangle([0, 1100, W, H], fill=(206, 190, 170)); d.rectangle([0, 1060, W, 1100], fill=(160, 120, 92))
for x in range(0, W, 135):
    for y in range(120, 1060, 135): d.rectangle([x + 4, y + 4, x + 131, y + 131], outline=(222, 210, 192), width=3)
kit.save(OUT + '/kitchen.png')
print('ok')
