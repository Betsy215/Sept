"""The level maps with 20 places (27 December 2026): checks that no day sits on another day's stars and draws a
preview of each page on its own background.   python map20.py [out.jpg]   prints the C# arrays for MapScreen.cs.
Points are in the page's shown space (1080 x 1920, origin top left); chapter 1 is printed in its own design space
(MapScreen.P scales that page by 1.15 around 565, 982)."""
import sys, math, os
from PIL import Image, ImageDraw, ImageFont
R = os.path.join(os.path.dirname(__file__), '..', '..', '..', 'Assets', 'Resources', 'Map')
DOT, STAR = 84, 124
PAGES = {
 1: [(651,692),(762,562),(852,442),(945,350),(1018,478),(935,588),(838,688),(748,796),(662,905),(580,1024),(530,1152),(492,1282),(460,1412),(372,1510),(280,1580),(180,1606),(92,1494),(108,1356),(205,1258),(330,1210)],
 2: [(240,1560),(335,1465),(430,1370),(505,1250),(545,1120),(585,990),(645,862),(735,760),(835,685),(945,620),(850,520),(735,455),(615,415),(505,480),(415,575),(330,680),(245,790),(160,895),(125,1045),(250,1150)],
 3: [(955,470),(925,606),(885,741),(830,877),(775,1013),(725,1149),(676,1284),(630,1420),(545,1311),(460,1202),(375,1093),(290,984),(205,875),(120,765),(238,740),(340,770),(440,790),(545,795),(655,765),(775,700)],
}
def size(i): return STAR if i >= 18 else DOT
def row(p, i):   # the three stars under a played day
    s = size(i); return (p[0] - 47, p[1] + s / 2 + 11, p[0] + 47, p[1] + s / 2 + 47)
def clash(P):
    out = []
    for i, a in enumerate(P):
        for j, b in enumerate(P):
            if i == j: continue
            if i < j and math.dist(a, b) < (size(i) + size(j)) / 2 + 6: out.append('days %d and %d touch (%.0f)' % (i + 1, j + 1, math.dist(a, b)))
            x0, y0, x1, y1 = row(a, i); nx = min(max(b[0], x0), x1); ny = min(max(b[1], y0), y1)
            r = size(j) / 2 * (0.8 if j >= 18 else 1)   # a star's corners are empty
            if math.dist((nx, ny), b) < r - 4: out.append("day %d sits on day %d's stars (%.0f)" % (j + 1, i + 1, r - math.dist((nx, ny), b)))
        if not (60 <= a[0] <= 1020 and 330 <= a[1] <= 1610): out.append('day %d off the safe page %s' % (i + 1, a))
    return out
def cs(page):
    P = PAGES[page]
    if page == 1: P = [(565 + (x - 565) / 1.15, 982 + (y - 982) / 1.15) for x, y in P]
    return ', '.join('new Vector2(%d, %d)' % (round(x), round(y)) for x, y in P)
if __name__ == '__main__':
    for k in PAGES: print('chapter', k, clash(PAGES[k]) or 'clear', '\n   ', cs(k))
    if len(sys.argv) > 1:
        W, H = 1080, 2347; off = (H - 1920) // 2; sheet = Image.new('RGB', (3 * W + 80, H), (40, 40, 60))
        try: F = ImageFont.truetype('/System/Library/Fonts/Supplemental/Arial Bold.ttf', 34)
        except Exception: F = ImageFont.load_default()
        res = lambda n: Image.open(os.path.join(R, n + '.png')).convert('RGBA')
        for k in PAGES:
            bg = res('bg_ch%d' % k); s = max(W / bg.width, H / bg.height); bg = bg.resize((round(bg.width * s), round(bg.height * s)))
            page = bg.crop(((bg.width - W) // 2, (bg.height - H) // 2, (bg.width - W) // 2 + W, (bg.height - H) // 2 + H)); d = ImageDraw.Draw(page)
            P = [(x, y + off) for x, y in PAGES[k]]
            d.line(P + ([P[1]] if k == 3 else []), fill=(255, 240, 200), width=5)
            star = res('star') if os.path.exists(os.path.join(R, 'star.png')) else None
            for i, (x, y) in enumerate(P):
                s = size(i)
                if i >= 18 and star is not None: st = star.resize((s, s)); page.paste(st, (int(x - s / 2), int(y - s / 2)), st)
                else: d.ellipse((x - s / 2, y - s / 2, x + s / 2, y + s / 2), fill=(245, 236, 215), outline=(150, 110, 70), width=3)
                d.text((x, y), str(i + 1), fill=(110, 60, 20), font=F, anchor='mm')
                x0, y0, x1, y1 = row(PAGES[k][i], i); d.rectangle((x0, y0 + off, x1, y1 + off), outline=(255, 210, 60), width=3)
            d.rectangle((0, off, W - 1, off + 1919), outline=(255, 80, 80), width=2)   # the iPad's page
            sheet.paste(page, ((k - 1) * (W + 40), 0))
        sheet.thumbnail((2400, 2400)); sheet.save(sys.argv[1], quality=88)
