"""The menu stickers without their painted price (20 Dec 2026). PIL only.

Owner, 20 December 2026 (money from tips and a day's pay; "updating the prices on the items"): food has no price any
more, so the "$ 20" on each sticker (Assets/Resources/UI/stickers/<Food>.png, 500 x 500) goes. The navy writing in the
price's corner is painted over with the sticker's own paper: each pixel takes the colour of the clean paper
around it, with the paper's own grain (a clean patch of the same sticker).

Usage: python3 Docs/tools/sticker_noprice.py [check sheet path]   (run once; the originals are in git: commit before 20 Dec 2026)"""
import os, sys
from PIL import Image, ImageChops, ImageDraw, ImageFilter
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SRC = REPO + '/Assets/Resources/UI/stickers/'
NAVY = (38, 52, 98); BOX = (245, 358, 400, 430)
def dist(im, col):
    d = [ImageChops.difference(c, Image.new('L', im.size, v)) for c, v in zip(im.split()[:3], col)]
    return ImageChops.lighter(ImageChops.lighter(d[0], d[1]), d[2])
sheet = []
for f in sorted(os.listdir(SRC)):
    if not f.endswith('.png'): continue
    im = Image.open(SRC + f).convert('RGBA'); rgb = im.convert('RGB'); W, H = im.size
    paper = rgb.crop((60, 300, 120, 360))                                   # clean paper, lower left of every sticker
    pcol = paper.resize((1, 1), Image.BOX).getpixel((0, 0))
    # the writing: far from the paper and towards navy, inside the price corner; grown a little for its soft edge
    ink = ImageChops.multiply(dist(rgb, pcol).point(lambda v: 255 if v > 26 else 0), dist(rgb, NAVY).point(lambda v: 255 if v < 150 else 0))
    box = Image.new('L', (W, H), 0); ImageDraw.Draw(box).rectangle(BOX, fill=255)
    ink = ImageChops.multiply(ink, box)
    # only the pieces that are writing: a food picture reaching into the corner has a white edge and is not navy-ish
    ink = ink.filter(ImageFilter.MaxFilter(9))
    n = sum(ink.histogram()[255:])
    if n == 0: print(f, 'no price found'); continue
    # the paper around the writing, carried into it: a blur that leaves the writing out (sum of clean pixels / their
    # weight), plus the paper's fine grain from the clean patch, so no lighter ghost of the number is left
    # clean = paper only: not the writing, and not a food picture near the corner (its colours would bleed into the fill)
    clean = ImageChops.multiply(ink.point(lambda v: 255 - v), dist(rgb, pcol).point(lambda v: 255 if v <= 26 else 0)); R = 16
    den = clean.filter(ImageFilter.GaussianBlur(R)).load()
    num = [Image.composite(c, Image.new('L', (W, H), 0), clean).filter(ImageFilter.GaussianBlur(R)).load() for c in rgb.split()]
    tile = paper.load(); out = rgb.copy(); o = out.load(); soft = ink.filter(ImageFilter.GaussianBlur(1.2)).load()
    for y in range(BOX[1] - 12, BOX[3] + 12):
        for x in range(BOX[0] - 12, BOX[2] + 12):
            a = soft[x, y]
            if not a or not den[x, y]: continue
            g = tile[x % 60, y % 60]; fill = [min(255, max(0, round(num[c][x, y] * 255 / den[x, y]) + (g[c] - pcol[c]) // 2)) for c in range(3)]
            o[x, y] = tuple((fill[c] * a + o[x, y][c] * (255 - a)) // 255 for c in range(3))
    res = out.convert('RGBA'); res.putalpha(im.split()[3]); res.save(SRC + f)
    sheet.append(res); print(f, 'price pixels', n)
if len(sys.argv) > 1 and sheet:
    sh = Image.new('RGB', (len(sheet) * 260, 260), (200, 200, 200))
    for i, s in enumerate(sheet): sh.paste(s.resize((250, 250)), (i * 260 + 5, 5), s.resize((250, 250)))
    sh.save(sys.argv[1], quality=88)
