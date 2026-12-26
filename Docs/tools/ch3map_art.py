"""Chapter 3's map page art (title only with --title, as on 26 December 2026: Capricorn; it was BIG DIPPER):
bg_ch3.png  = Gemini's winter cabin at night (Store/cchapter_2026-11-25/gemini/cA_night.png), 1080 wide
title_ch3.png = the chapter banner of chapter 2 with its words replaced (same font, colours measured from it)"""
import uuid, re, collections, sys
TITLE_ONLY = '--title' in sys.argv
from PIL import Image, ImageDraw, ImageFont
R = '/Users/betzthebest/Desktop/Sept/FoodTruckCafe/.claude/worktrees/recipe-flow/'
M = R + 'Assets/Resources/Map/'
SRC = '/Users/betzthebest/Desktop/Sept/Store/cchapter_2026-11-25/gemini/cA_night.png'
T = '/Users/betzthebest/.claude/jobs/fbb0e258/tmp/'

if not TITLE_ONLY:
    bg = Image.open(SRC).convert('RGB'); w, h = bg.size
    bg = bg.resize((1080, round(h * 1080 / w)), Image.LANCZOS); bg.save(M + 'bg_ch3.png'); print('bg', bg.size)

t = Image.open(M + 'title_ch2.png').convert('RGBA'); W, H = t.size; px = t.load()
# colours: the banner's red = the most common opaque colour; text fill = the brightest common one; outline = the darkest common one
cnt = collections.Counter(px[x, y][:3] for y in range(20, H - 20) for x in range(20, W - 20) if px[x, y][3] > 250)
red = cnt.most_common(1)[0][0]
common = [c for c, n in cnt.most_common(40)]
fill = max(common, key=lambda c: sum(c)); dark = min(common, key=lambda c: sum(c))
print('red', red, 'fill', fill, 'outline', dark)
# the words' box
xs = [x for y in range(20, H - 20) for x in range(20, W - 20) if sum(abs(px[x, y][i] - red[i]) for i in range(3)) > 40]
ys = [y for y in range(20, H - 20) for x in range(20, W - 20) if sum(abs(px[x, y][i] - red[i]) for i in range(3)) > 40]
x0, x1, y0, y1 = min(xs), max(xs), min(ys), max(ys); print('words box', x0, y0, x1, y1)
d = ImageDraw.Draw(t); d.rectangle((x0 - 4, y0 - 4, x1 + 4, y1 + 4), fill=red + (255,))
words = 'CHAPTER 3   CAPRICORN'
size = 80
while True:
    f = ImageFont.truetype(R + 'Assets/TextMesh Pro/Resources/Fonts & Materials/beachday.ttf', size)
    b = d.textbbox((0, 0), words, font=f, stroke_width=round(size * 0.09))
    if b[3] - b[1] <= (y1 - y0) + 2 or size < 30: break
    size -= 1
sw = round(size * 0.09); b = d.textbbox((0, 0), words, font=f, stroke_width=sw)
at = ((W - (b[2] - b[0])) // 2 - b[0], (y0 + y1) // 2 - (b[1] + b[3]) // 2)
d.text((at[0], at[1] + 4), words, font=f, fill=dark + (255,), stroke_width=sw, stroke_fill=dark + (255,))   # the drop under the letters
d.text(at, words, font=f, fill=fill + (255,), stroke_width=sw, stroke_fill=dark + (255,))
t.save(M + 'title_ch3.png'); print('title', size, b)
for name, like in () if TITLE_ONLY else (('bg_ch3', 'bg_ch2'), ('title_ch3', 'title_ch2')):
    m = open(M + like + '.png.meta').read()
    m = re.sub(r'^guid: [0-9a-f]+', 'guid: ' + uuid.uuid4().hex, m, count=1, flags=re.M)
    open(M + name + '.png.meta', 'w').write(m)
if TITLE_ONLY: sys.exit()
sh = Image.new('RGB', (980, 300), (60, 60, 80)); sh.paste(Image.open(M + 'title_ch2.png'), (0, 5), Image.open(M + 'title_ch2.png')); sh.paste(t, (0, 155), t); sh.save(T + 'titles.jpg', quality=85)
