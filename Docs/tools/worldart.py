"""Placeholder art for the game map (18 Dec 2026): a cream paper map and three chapter 'islands' cut from the chapters'
own backgrounds (chapter 3: a small painted snow scene). Output: OUT/world_bg.png, world_ch1.png, world_ch2.png, world_ch3.png."""
import sys, random, math
from PIL import Image, ImageDraw, ImageFilter, ImageChops
WT = '/Users/betzthebest/Desktop/Sept/FoodTruckCafe/.claude/worktrees/recipe-flow/'
OUT = sys.argv[1]
random.seed(7)

def paper(w, h):
    im = Image.new('RGB', (w, h), (247, 236, 208))
    px = im.load()
    noise = Image.effect_noise((w // 4, h // 4), 22).resize((w, h), Image.BICUBIC)
    blot = Image.effect_noise((w // 40, h // 40), 60).resize((w, h), Image.BICUBIC).filter(ImageFilter.GaussianBlur(30))
    im = Image.composite(im, Image.new('RGB', (w, h), (236, 221, 186)), blot.point(lambda v: 255 if v > 128 else int(v * 1.6)))
    im = ImageChops.multiply(im, Image.merge('RGB', [noise.point(lambda v: 232 + (v - 128) // 6)] * 3))
    d = ImageDraw.Draw(im, 'RGBA')
    # faint wave lines and grass tufts, like a hand-drawn map
    for _ in range(46):
        x, y = random.randint(40, w - 120), random.randint(60, h - 60)
        if random.random() < 0.5:
            for k in range(3): d.arc([x + k * 26, y, x + k * 26 + 26, y + 16], 200, 340, fill=(120, 160, 190, 70), width=3)
        else:
            for k in (-1, 0, 1): d.line([x, y, x + k * 9, y - 18], fill=(130, 160, 90, 80), width=3)
    # darker edge
    edge = Image.new('L', (w, h), 0); ImageDraw.Draw(edge).rectangle([30, 30, w - 30, h - 30], fill=255)
    edge = edge.filter(ImageFilter.GaussianBlur(40))
    im = Image.composite(im, Image.new('RGB', (w, h), (214, 190, 146)), edge)
    return im

def island(src, box, size=(640, 470), tint=None):
    """An ellipse cut from a background, cream border, soft shadow, on transparent."""
    w, h = size; pad = 34
    pic = src.crop(box).resize((w, h), Image.LANCZOS).convert('RGB')
    if tint: pic = Image.blend(pic, Image.new('RGB', pic.size, tint), 0.35)
    # a wobbly ellipse
    m = Image.new('L', (w * 2, h * 2), 0); md = ImageDraw.Draw(m)
    pts = []
    for i in range(72):
        a = i / 72 * math.tau; r = 1 + 0.035 * math.sin(a * 5 + 1.3) + 0.02 * math.sin(a * 9)
        pts.append((w + (w - 6) * r * math.cos(a), h + (h - 6) * r * math.sin(a)))
    md.polygon(pts, fill=255); m = m.resize((w, h), Image.LANCZOS)
    out = Image.new('RGBA', (w + pad * 2, h + pad * 2 + 12), (0, 0, 0, 0))
    big = m.filter(ImageFilter.MaxFilter(21))                       # the cream border
    sh = Image.new('L', out.size, 0); sh.paste(big, (pad, pad + 14)); sh = sh.filter(ImageFilter.GaussianBlur(10))
    out.paste(Image.new('RGBA', out.size, (90, 60, 30, 110)), (0, 0), sh)
    out.paste(Image.new('RGBA', (w, h), (255, 250, 236, 255)), (pad, pad), big)
    out.paste(pic.convert('RGBA'), (pad, pad), m)
    return out

def snow_scene(w, h):
    im = Image.new('RGB', (w, h), (196, 222, 240)); d = ImageDraw.Draw(im)
    for y in range(h):
        k = y / h; d.line([0, y, w, y], fill=(int(186 + 40 * k), int(214 + 26 * k), int(238 + 10 * k)))
    d.ellipse([-200, h * 0.52, w * 0.7, h * 1.6], fill=(244, 248, 252)); d.ellipse([w * 0.3, h * 0.6, w + 260, h * 1.7], fill=(232, 240, 248))
    def pine(x, y, s):
        for k in range(3): d.polygon([(x, y - s * (1.0 + k * 0.55)), (x - s * (0.75 - k * 0.15), y - s * k * 0.5), (x + s * (0.75 - k * 0.15), y - s * k * 0.5)], fill=(66, 110, 96))
        d.polygon([(x, y - s * 2.15), (x - s * 0.22, y - s * 1.75), (x + s * 0.22, y - s * 1.75)], fill=(246, 250, 252))
        d.rectangle([x - s * 0.1, y, x + s * 0.1, y + s * 0.3], fill=(110, 78, 56))
    for x, y, s in ((w * 0.12, h * 0.66, 60), (w * 0.24, h * 0.72, 44), (w * 0.86, h * 0.7, 64), (w * 0.74, h * 0.64, 40)): pine(x, y, s)
    cx, cy = w * 0.5, h * 0.7                                        # the cabin
    d.rectangle([cx - 110, cy - 90, cx + 110, cy + 20], fill=(150, 98, 66))
    for k in range(5): d.line([cx - 110, cy - 90 + k * 22, cx + 110, cy - 90 + k * 22], fill=(120, 76, 50), width=4)
    d.polygon([(cx - 140, cy - 86), (cx, cy - 190), (cx + 140, cy - 86)], fill=(244, 248, 252))
    d.polygon([(cx - 120, cy - 84), (cx, cy - 168), (cx + 120, cy - 84)], fill=(196, 84, 70))
    d.polygon([(cx - 140, cy - 86), (cx, cy - 190), (cx + 140, cy - 86), (cx + 118, cy - 86), (cx, cy - 172), (cx - 118, cy - 86)], fill=(246, 250, 252))
    d.rectangle([cx - 24, cy - 44, cx + 24, cy + 20], fill=(96, 62, 44)); d.rectangle([cx + 46, cy - 60, cx + 90, cy - 20], fill=(255, 226, 140)); d.rectangle([cx - 90, cy - 60, cx - 46, cy - 20], fill=(255, 226, 140))
    d.rectangle([cx + 60, cy - 200, cx + 84, cy - 140], fill=(150, 98, 66)); d.ellipse([cx + 54, cy - 212, cx + 90, cy - 194], fill=(246, 250, 252))
    for _ in range(70):
        x, y = random.randint(0, w), random.randint(0, h); r = random.choice((3, 4, 5)); d.ellipse([x, y, x + r, y + r], fill=(255, 255, 255))
    return im.filter(ImageFilter.GaussianBlur(0.8))

paper(1080, 1920).save(OUT + '/world_bg.png')
park = Image.open(WT + 'Assets/Images/truckbg.png').convert('RGB')          # 816 x 1488: the park in daylight
island(park, (0, 330, 816, 930)).save(OUT + '/world_ch1.png')
beach = Image.open(WT + 'Assets/Resources/Chapter2/bg_day.png').convert('RGB')   # 1080 x 1920
island(beach, (0, 250, 1080, 1043)).save(OUT + '/world_ch2.png')
island(snow_scene(1088, 800), (0, 0, 1088, 800)).save(OUT + '/world_ch3.png')
sheet = Image.open(OUT + '/world_bg.png').convert('RGBA')
for name, at in (('world_ch3', (40, 250)), ('world_ch2', (350, 760)), ('world_ch1', (40, 1270))):
    im = Image.open(OUT + '/' + name + '.png'); sheet.alpha_composite(im, at)
sheet.convert('RGB').resize((540, 960)).save(OUT + '/preview.jpg', quality=85)
print('ok')
