"""The foods' pictures alone, cut out of the menu stickers (20 Dec 2026). PIL only.

Owner, 20 December 2026: "On the new recipe cards, let's not show the sticker. let's just show the icon of the item, and
we don't need to show the price anymore." The stickers (Assets/Resources/UI/stickers/<Food>.png, 500 x 500) carry the
picture with its white edge on coloured paper, the name and the price. This cuts the picture with its white edge:
everything far from the paper colour, minus the tape and the navy writing, the piece in the middle, holes filled.

Usage: python3 Docs/tools/food_icons.py   ->  Assets/Resources/UI/icons/<Food>.png and a check sheet path printed."""
import os, sys
from PIL import Image, ImageChops, ImageDraw, ImageFilter
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SRC = REPO + '/Assets/Resources/UI/stickers/'; OUT = REPO + '/Assets/Resources/UI/icons/'; os.makedirs(OUT, exist_ok=True)
NAVY = (38, 52, 98)
def dist(im, col):
    r, g, b = im.split()[:3]
    d = [ImageChops.difference(c, Image.new('L', im.size, v)) for c, v in zip((r, g, b), col)]
    return ImageChops.lighter(ImageChops.lighter(d[0], d[1]), d[2])
made = []
for f in sorted(os.listdir(SRC)):
    if not f.endswith('.png'): continue
    im = Image.open(SRC + f).convert('RGBA'); rgb = im.convert('RGB'); W, H = im.size
    paper = rgb.crop((70, 300, 110, 340)).resize((1, 1), Image.BOX).getpixel((0, 0))          # a clean patch, lower left
    far = dist(rgb, paper).point(lambda v: 255 if v > 34 else 0)
    far = ImageChops.multiply(far, im.split()[3].point(lambda v: 255 if v > 200 else 0))
    # the writing: navy pixels in the name's and the price's bands
    navy = dist(rgb, NAVY).point(lambda v: 255 if v < 80 else 0).filter(ImageFilter.MaxFilter(5))
    band = Image.new('L', (W, H), 0); d = ImageDraw.Draw(band); d.rectangle([40, 70, 420, 150], fill=255); d.rectangle([270, 345, 460, 460], fill=255)
    text = ImageChops.multiply(navy, band)
    cand = ImageChops.subtract(far, text); ImageDraw.Draw(cand).rectangle([0, 0, W, 104], fill=0)   # the tape and the paper's top edge
    # the piece in the middle
    seed = None
    for r in range(0, 120, 4):
        for dx, dy in ((0, 0), (r, 0), (-r, 0), (0, r), (0, -r)):
            if cand.getpixel((250 + dx, 235 + dy)) == 255: seed = (250 + dx, 235 + dy); break
        if seed: break
    ImageDraw.floodfill(cand, seed, 128); piece = cand.point(lambda v: 255 if v == 128 else 0)
    piece = piece.filter(ImageFilter.MaxFilter(9)).filter(ImageFilter.MinFilter(9))            # close the bites the writing left
    hole = ImageChops.invert(piece); ImageDraw.floodfill(hole, (0, 0), 128); piece = ImageChops.lighter(piece, hole.point(lambda v: 255 if v == 255 else 0))
    piece = piece.filter(ImageFilter.MinFilter(3)).filter(ImageFilter.GaussianBlur(0.8))        # off the paper's fringe, a soft edge
    # where the writing crossed the picture: the colour around it
    clean = Image.composite(rgb.filter(ImageFilter.MedianFilter(13)), rgb, text)
    out = clean.convert('RGBA'); out.putalpha(piece); box = piece.point(lambda v: 255 if v > 8 else 0).getbbox()
    out = out.crop((box[0] - 6, box[1] - 6, box[2] + 6, box[3] + 6)); out.save(OUT + f); made.append((f[:-4], out)); print(f[:-4], out.size)
sheet = Image.new('RGB', (len(made) * 300 + 20, 320), (120, 150, 120))
for i, (n, im) in enumerate(made):
    t = im.copy(); t.thumbnail((280, 280)); sheet.paste(t, (20 + i * 300 + (280 - t.width) // 2, 20 + (280 - t.height) // 2), t)
if len(sys.argv) > 1: sheet.save(sys.argv[1]); print('sheet', sys.argv[1])
