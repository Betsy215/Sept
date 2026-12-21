"""The land around the game map that is "not showing yet", and the clouds over it (21 Dec 2026). PIL only.

Owner, 21 December 2026: "i want the map to include something more when zoom out, but those areas are covered with
cloud, meaning not showing yet". So the country (Docs/tools/worldmap.py, 1500 x 3200) gets a ring of far land around
it, RING wide (keep in step with MapScreen.WorldRing), which the game covers with clouds:

  world_far.png   the whole larger map at a quarter size: the country's own colours carried outward (mirrored at its
                  edges), blurred and hazed, so a gap between two clouds shows land that cannot be read
  world_edge.png  the haze's inner part, laid over the country's own edge (a frame, clear in the middle)
  cloud_1..4.png  four cumulus clouds seen from above, white with a blue-grey underside and a soft shadow on the land

Usage: python3 Docs/tools/worldmap_far.py Assets/Resources/Map [CHECK.jpg]   (after worldmap.py; reads world_map_a/b.png)"""
import sys, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops, ImageOps
OUT = sys.argv[1]
random.seed(21)
W, H = 1500, 3200; RING = (400, 560); Q = 4
a = Image.open(OUT + '/world_map_a.png').convert('RGB'); b = Image.open(OUT + '/world_map_b.png').convert('RGB')
land = Image.new('RGB', (W, H)); land.paste(a, (0, 0)); land.paste(b, (0, H // 2))

# ---------------- the far land: mirrored outward, blurred, hazed
w, h = W // Q, H // Q; rx, ry = RING[0] // Q, RING[1] // Q
small = land.resize((w, h), Image.LANCZOS).crop((4, 4, w - 4, h - 4)).resize((w, h), Image.BICUBIC)   # without the paper's dark rim
row = Image.new('RGB', (w + 2 * rx, h))
row.paste(ImageOps.mirror(small).crop((w - rx, 0, w, h)), (0, 0)); row.paste(small, (rx, 0)); row.paste(ImageOps.mirror(small).crop((0, 0, rx, h)), (rx + w, 0))
far = Image.new('RGB', (w + 2 * rx, h + 2 * ry))
far.paste(ImageOps.flip(row).crop((0, h - ry, w + 2 * rx, h)), (0, 0)); far.paste(row, (0, ry)); far.paste(ImageOps.flip(row).crop((0, 0, w + 2 * rx, ry)), (0, ry + h))
far = far.filter(ImageFilter.GaussianBlur(5))
# the haze begins a little outside the border and grows outward, so the border itself shows no step
hz = Image.new('L', far.size, 255); ImageDraw.Draw(hz).rectangle((rx + 6, ry + 6, rx + w - 6, ry + h - 6), fill=0)
hz = hz.filter(ImageFilter.GaussianBlur(14)).point(lambda v: v * 52 // 100)
far = Image.composite(Image.new('RGB', far.size, (226, 236, 240)), far, hz)
# the same haze where it lies over the country's own edge: a frame the game lays over the country, so the border shows no line
edge = Image.new('RGBA', (w, h), (226, 236, 240, 0)); edge.putalpha(hz.crop((rx, ry, rx + w, ry + h))); edge.save(OUT + '/world_edge.png')
far.save(OUT + '/world_far.png'); print('world_far', far.size)

# ---------------- clouds: drawn large and shrunk
def cloud(seed, cw=600, ch=380):
    random.seed(seed); S = 2; Wc, Hc = cw * S, ch * S
    m = Image.new('L', (Wc, Hc), 0); d = ImageDraw.Draw(m); puffs = []
    n = random.randint(5, 7); base = Hc * 0.60
    for i in range(n):
        t = (i + 0.5) / n; r = random.uniform(0.15, 0.22) * Wc * (0.72 + 0.5 * math.sin(math.pi * t))
        cx = Wc * (0.16 + 0.68 * t) + random.uniform(-18, 18); cy = base - r * random.uniform(0.25, 0.6)
        puffs.append((cx, cy, r))
    for i in range(n - 1):                                                    # the lower, flatter row
        t = (i + 1) / n; r = random.uniform(0.12, 0.17) * Wc
        puffs.append((Wc * (0.18 + 0.64 * t) + random.uniform(-20, 20), base + r * 0.25, r))
    # fit the puffs into the picture with room for the soft edge and the shadow (no straight cut at the picture's edge)
    x0 = min(cx - r for cx, cy, r in puffs); x1 = max(cx + r for cx, cy, r in puffs); y0 = min(cy - r for cx, cy, r in puffs); y1 = max(cy + r for cx, cy, r in puffs)
    box = (44, 40, Wc - 100, Hc - 150); k = min((box[2] - box[0]) / (x1 - x0), (box[3] - box[1]) / (y1 - y0))
    ox = (box[0] + box[2]) / 2 - k * (x0 + x1) / 2; oy = (box[1] + box[3]) / 2 - k * (y0 + y1) / 2
    puffs = [(cx * k + ox, cy * k + oy, r * k) for cx, cy, r in puffs]
    for cx, cy, r in puffs: d.ellipse((cx - r, cy - r, cx + r, cy + r), fill=255)
    m = m.filter(ImageFilter.GaussianBlur(5)).point(lambda v: 255 if v > 120 else 0).filter(ImageFilter.GaussianBlur(3.2))
    col = Image.new('RGB', (Wc, Hc), (252, 251, 247))
    # the underside: blue-grey towards the bottom, and on the lower right of every puff
    grad = Image.linear_gradient('L').resize((Wc, Hc)).point(lambda v: max(0, min(255, int((v - 105) * 2.1))))
    col = Image.composite(Image.new('RGB', (Wc, Hc), (203, 218, 233)), col, grad.point(lambda v: v * 6 // 10))
    cres = Image.new('L', (Wc, Hc), 0); dc = ImageDraw.Draw(cres)
    for cx, cy, r in puffs:
        one = Image.new('L', (Wc, Hc), 0); do = ImageDraw.Draw(one); do.ellipse((cx - r, cy - r, cx + r, cy + r), fill=255)
        do.ellipse((cx - r - 26, cy - r - 30, cx + r - 26, cy + r - 30), fill=0); cres = ImageChops.lighter(cres, one)
    cres = cres.filter(ImageFilter.GaussianBlur(14))
    col = Image.composite(Image.new('RGB', (Wc, Hc), (214, 226, 238)), col, cres.point(lambda v: v * 45 // 100))
    # a brush's unevenness
    grain = Image.effect_noise((Wc // 24 + 2, Hc // 24 + 2), 40).resize((Wc, Hc), Image.BICUBIC)
    col = Image.composite(col, Image.eval(col, lambda v: max(0, v - 9)), grain)
    out = Image.new('RGBA', (Wc, Hc), (0, 0, 0, 0))
    sh = Image.new('L', (Wc, Hc), 0); sh.paste(m, (26, 54)); sh = sh.filter(ImageFilter.GaussianBlur(26)).point(lambda v: v * 30 // 100)
    out.paste(Image.new('RGBA', (Wc, Hc), (64, 96, 116, 255)), (0, 0), sh)
    out.paste(col, (0, 0), m)
    return out.resize((cw, ch), Image.LANCZOS)
clouds = []
for i, (seed, cw, ch) in enumerate(((3, 600, 380), (8, 640, 360), (14, 560, 380), (27, 620, 400))):
    c = cloud(seed, cw, ch); c.save(OUT + f'/cloud_{i + 1}.png'); clouds.append(c); print('cloud', i + 1, c.size)

# ---------------- a check picture: the whole larger map as the game lays it out (the same rule as MapScreen.BuildClouds)
if len(sys.argv) > 2:
    AW, AH = W + 2 * RING[0], H + 2 * RING[1]; S = 3
    whole = far.resize((AW // S, AH // S), Image.BICUBIC).convert('RGBA'); whole.paste(land.resize((W // S, H // S), Image.LANCZOS), (RING[0] // S, RING[1] // S))
    rng = random.Random(7); CELL = (340, 240)
    for gy in range(-1, AH // CELL[1] + 2):
        for gx in range(-1, AW // CELL[0] + 2):
            x = (gx + 0.5) * CELL[0] + rng.uniform(-70, 70) - RING[0]; y = (gy + 0.5) * CELL[1] + rng.uniform(-45, 45) - RING[1]
            c = clouds[rng.randrange(4)]; sc = rng.uniform(0.8, 1.15); reach = rng.uniform(40, 140)
            dx = max(-x, x - W); dy = max(-y, y - H); ix = c.size[0] * sc * 0.42 - dx; iy = c.size[1] * sc * 0.36 - dy
            if (dx <= 0 and dy <= 0) or (ix if dy <= 0 else iy if dx <= 0 else min(ix, iy)) > reach: continue
            c = c.resize((int(c.size[0] * sc / S), int(c.size[1] * sc / S)), Image.LANCZOS)
            lay = Image.new('RGBA', whole.size, (0, 0, 0, 0)); lay.paste(c, (int((x + RING[0]) / S - c.size[0] / 2), int((y + RING[1]) / S - c.size[1] / 2)))
            whole = Image.alpha_composite(whole, lay)
    whole.convert('RGB').save(sys.argv[2], quality=88); print('check', whole.size)
