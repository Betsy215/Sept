"""The chapter 3 decorating jar (Assets/Resources/Chapter3/proto/jar.png, 264x237) in the glass style: a draft only.
The game's jar was made on 23 Dec 2026 by Store/cchapter_2026-12-23_tools/candy_deco_jar.py from the candy jar (lid
off, 50 rows shorter, an open rim, decorations painted inside). This script runs that script's own steps again to get
the same decorations as a separate layer (same seed, same places; checked against the game's file), then paints the
glass new around them: white chalk line, blue-grey wall, clear body, two dabs, the rim as two chalk strokes.
Kept: canvas, name, silhouette, decorations, the table shadow's own pixels. Reads the game's files, writes only here.
Run: ../artkit/venv/bin/python -I restyle_deco_jar.py"""
import os, shutil, sys
import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import glasskit as gk
ASSETS = '/Users/betzthebest/Desktop/Sept/FoodTruckCafe/.claude/worktrees/recipe-flow/Assets/'
SRC = ASSETS + 'Resources/Decor/candy_jar_0.png'; REL = 'Resources/Chapter3/proto/jar.png'

def star(cx, cy, r, rot):
    pts = []
    for k in range(10):
        a = rot + k * np.pi / 5 - np.pi / 2; rr = r if k % 2 == 0 else r * 0.48
        pts.append((cx + rr * np.cos(a), cy + rr * np.sin(a)))
    return pts
def heart(cx, cy, r, rot):
    t = np.linspace(0, 2 * np.pi, 60)
    x = 16 * np.sin(t) ** 3; y = -(13 * np.cos(t) - 5 * np.cos(2 * t) - 2 * np.cos(3 * t) - np.cos(4 * t))
    x, y = x / 17 * r, y / 17 * r
    c, s = np.cos(rot), np.sin(rot)
    return [(cx + xi * c - yi * s, cy + xi * s + yi * c) for xi, yi in zip(x, y)]

# ------------------------------------------------------------ candy_deco_jar.py's own steps (23 Dec), unchanged
LID_BOT = 134; CUT0, CUT1 = 200, 250; S = 4
src = np.array(Image.open(SRC).convert('RGBA')).astype(np.float32)
top, bot = src[:CUT0], src[CUT1:]
seam = 6
for i in range(seam):
    t = (i + 1) / (seam + 1)
    bot[i] = bot[i] * t + top[-seam + i] * (1 - t)
jar = np.concatenate([top, bot, np.zeros((CUT1 - CUT0, 480, 4), np.float32)], 0)
H, W = jar.shape[:2]
jar[:LID_BOT + 2] = 0
row = jar[LID_BOT + 6]; xs = np.where(row[:, 3] > 40)[0]
L, R = xs[0], xs[-1]; CX = (L + R) / 2; HW = (R - L) / 2 - 1
RY = 12.0; CY = LID_BOT + 3
yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
def ell(cx, cy, rx, ry, soft=1.2):
    d = np.sqrt(((xx - cx) / rx) ** 2 + ((yy - cy) / ry) ** 2)
    return np.clip((1 - d) * min(rx, ry) / soft + 0.5, 0, 1)
outer = ell(CX, CY, HW, RY); inner = ell(CX, CY + 1.0, HW - 9, RY - 4.5)
ring = np.clip(outer - inner, 0, 1)
def over(rgb, a, m):
    global jar
    m = m[..., None]; aa = (a * m[..., 0])[..., None] / 255.0
    jar[..., :3] = jar[..., :3] * (1 - aa) + np.array(rgb, np.float32) * aa
    jar[..., 3] = jar[..., 3] * (1 - aa[..., 0]) + 255 * aa[..., 0]
jar[..., 3] = np.where(inner > 0, jar[..., 3] * (1 - inner) + 70 * inner, jar[..., 3])
jar[..., :3] = np.where(inner[..., None] > 0, jar[..., :3] * (1 - inner[..., None]) + np.array([214, 228, 238], np.float32) * inner[..., None], jar[..., :3])
over((236, 244, 250), 235, ring)
edge_o = np.clip(outer - ell(CX, CY, HW - 2.6, RY - 1.6), 0, 1)
edge_i = np.clip(ell(CX, CY + 1.0, HW - 7.5, RY - 3.6) - inner, 0, 1)
over((128, 150, 172), 200, edge_o); over((150, 172, 192), 150, edge_i)
hl = ell(CX - HW * 0.45, CY - RY * 0.55, HW * 0.32, 2.2) * (yy < CY)
over((255, 255, 255), 230, hl)
lum0 = jar[..., :3].mean(-1)
alpha = (jar[..., 3] > 30) & (lum0 > 90)
glass = ndimage.binary_fill_holes(ndimage.binary_closing(alpha, iterations=3))
glass = ndimage.binary_opening(glass, iterations=2)
GB = int(np.where(glass.any(1))[0].max())
inside = ndimage.binary_erosion(glass, iterations=13)
inside[:LID_BOT + 46] = False
inside[GB - 30:] = False
ys, xs2 = np.where(inside)
Y0, Y1 = ys.min(), ys.max(); X0, X1 = xs2.min(), xs2.max()
SURF = Y0 + 14
r = np.random.default_rng(21)
K = 3.4
kinds = (["pearl_w"] * 5 + ["pearl_s"] * 3 + ["pearl_g"] * 4 + ["ball_r"] * 4 + ["ball_g"] * 4 + ["star"] * 6 +
         ["heart"] * 5 + ["flake"] * 4 + ["sprinkle"] * 5)
items = []
for _ in range(110):
    x = r.uniform(X0 + 4, X1 - 4)
    t = SURF + 6 * np.sin((x - X0) / 23.0)
    y = r.uniform(t, Y1 + 6); items.append((x, y, kinds[r.integers(len(kinds))]))
for k in range(9):
    x = X0 + 10 + k * (X1 - X0 - 20) / 8 + r.uniform(-4, 4)
    items.append((x, SURF + 6 * np.sin((x - X0) / 23.0) + r.uniform(-2, 3), ["star", "heart", "flake", "ball_r", "pearl_g", "ball_g", "star", "heart", "flake"][k]))
items.sort(key=lambda it: it[1])
lay = Image.new('RGBA', (W * S, H * S), (0, 0, 0, 0)); d = ImageDraw.Draw(lay)
def circ(x, y, rad, fill, line):
    lw = max(1.4, rad * 0.2)
    d.ellipse([(x - rad) * S, (y - rad) * S, (x + rad) * S, (y + rad) * S], fill=line)
    d.ellipse([(x - rad + lw) * S, (y - rad + lw) * S, (x + rad - lw) * S, (y + rad - lw) * S], fill=fill)
    hr = rad * 0.3
    d.ellipse([(x - rad * 0.38 - hr) * S, (y - rad * 0.38 - hr) * S, (x - rad * 0.38 + hr) * S, (y - rad * 0.38 + hr) * S], fill=(255, 255, 255, 240))
for x, y, k in items:
    if k == "pearl_w": circ(x, y, 4.1 * K, (250, 247, 238, 255), (172, 160, 146, 255))
    elif k == "pearl_s": circ(x, y, 4.1 * K, (198, 204, 214, 255), (112, 120, 138, 255))
    elif k == "pearl_g": circ(x, y, 4.1 * K, (236, 190, 88, 255), (146, 100, 38, 255))
    elif k == "ball_r": circ(x, y, 4.9 * K, (218, 60, 54, 255), (126, 30, 26, 255))
    elif k == "ball_g": circ(x, y, 4.9 * K, (90, 160, 80, 255), (40, 90, 38, 255))
    elif k == "star":
        rad = r.uniform(7.6, 8.6) * K * 0.9; rot = r.uniform(0, np.pi)
        col = [(248, 204, 82, 255), (250, 246, 236, 255), (244, 186, 70, 255)][r.integers(3)]
        ln = (150, 104, 38, 255) if col[2] < 200 else (166, 150, 134, 255)
        d.polygon([(a * S, b * S) for a, b in star(x, y, rad + 2.6, rot)], fill=ln)
        d.polygon([(a * S, b * S) for a, b in star(x, y, rad - 0.6, rot)], fill=col)
        d.polygon([(a * S, b * S) for a, b in star(x - rad * 0.12, y - rad * 0.12, rad * 0.42, rot)], fill=(255, 250, 230, 150))
    elif k == "heart":
        rad = r.uniform(7.0, 8.0) * K * 0.9; rot = r.uniform(-0.6, 0.6)
        col = [(232, 92, 104, 255), (242, 156, 176, 255), (246, 180, 196, 255)][r.integers(3)]
        ln = tuple(int(v * 0.58) for v in col[:3]) + (255,)
        d.polygon([(a * S, b * S) for a, b in heart(x, y, rad + 2.4, rot)], fill=ln)
        d.polygon([(a * S, b * S) for a, b in heart(x, y, rad - 0.4, rot)], fill=col)
        d.ellipse([(x - rad * 0.48) * S, (y - rad * 0.38) * S, (x - rad * 0.12) * S, (y - rad * 0.04) * S], fill=(255, 240, 240, 210))
    elif k == "flake":
        rad = r.uniform(6.8, 7.8) * K * 0.9; rot = r.uniform(0, np.pi)
        for col, wd in (((108, 142, 184, 255), 7.0), ((252, 252, 255, 255), 3.6)):
            for a in range(3):
                ang = rot + a * np.pi / 3; dx, dy = np.cos(ang) * rad, np.sin(ang) * rad
                d.line([((x - dx) * S, (y - dy) * S), ((x + dx) * S, (y + dy) * S)], fill=col, width=int(wd * S))
                for sgn in (-1, 1):
                    bx, by = x + sgn * dx * 0.55, y + sgn * dy * 0.55
                    for tw in (-0.7, 0.7):
                        ta = ang + tw; tx, ty = np.cos(ta) * rad * 0.3 * sgn, np.sin(ta) * rad * 0.3 * sgn
                        d.line([(bx * S, by * S), ((bx + tx) * S, (by + ty) * S)], fill=col, width=int(wd * 0.8 * S))
            d.ellipse([(x - wd) * S, (y - wd) * S, (x + wd) * S, (y + wd) * S], fill=col)
    elif k == "sprinkle":
        ang = r.uniform(0, np.pi); Lh = 4.6 * K * 0.9; dx, dy = np.cos(ang) * Lh, np.sin(ang) * Lh
        col = [(244, 160, 186, 255), (140, 190, 232, 255), (248, 214, 96, 255), (150, 206, 150, 255), (250, 246, 236, 255)][r.integers(5)]
        ln = tuple(int(v * 0.62) for v in col[:3]) + (255,)
        d.line([((x - dx) * S, (y - dy) * S), ((x + dx) * S, (y + dy) * S)], fill=ln, width=int(9.5 * S))
        d.line([((x - dx) * S, (y - dy) * S), ((x + dx) * S, (y + dy) * S)], fill=col, width=int(6.0 * S))
lay = lay.resize((W, H), Image.LANCZOS)
dl = np.array(lay).astype(np.float32)
cm = ndimage.binary_erosion(glass, iterations=10); cm[GB - 22:] = False
clip = ndimage.gaussian_filter(cm.astype(np.float32), 1.2)
clip[:SURF - 40] = 0
da = dl[..., 3:] / 255 * clip[..., None]
drgb = dl[..., :3] * 0.9 + np.array([214, 230, 240], np.float32) * 0.1
front = jar.copy()
out = jar.copy()
out[..., :3] = out[..., :3] * (1 - da) + drgb * da
out[..., 3:] = np.maximum(out[..., 3:], 255 * da)
lum = front[..., :3].mean(-1)
hi = np.clip((lum - 228) / 20, 0, 1) * (front[..., 3] / 255) * 0.85
side = (~ndimage.binary_erosion(glass, iterations=9)) & glass
fa = np.maximum(hi, side * 0.55)[..., None]
out[..., :3] = out[..., :3] * (1 - fa) + front[..., :3] * fa
old = Image.fromarray(out.clip(0, 255).astype(np.uint8)); bb = old.getbbox()
game = np.array(Image.open(ASSETS + REL).convert('RGBA')).astype(int)
same = np.abs(np.array(old.crop(bb)).astype(int) - game).max() if old.crop(bb).size == (game.shape[1], game.shape[0]) else -1
print('the old steps give the game\'s jar again: largest pixel difference', same, 'crop box', bb)
# ------------------------------------------------------------ the new glass
glass = glass | (ell(CX, CY, HW, RY) > 0.5)                              # the rim's own ellipse as the top edge (the mask's opening had nicked it)
glass = ndimage.binary_fill_holes(glass)
sil = gk.soften(glass)
ys, xs = np.where(glass); x0, x1 = xs.min(), xs.max(); Wg = x1 - x0 + 1
shm = (np.abs(jar[..., :3] - np.array([20, 16, 24], np.float32)).max(-1) <= 8) & (jar[..., 3] > 0) & ~ndimage.binary_dilation(glass, iterations=1)
sh_a = np.where(shm, jar[..., 3], 0).astype(np.float32)
near = ndimage.binary_dilation(glass, iterations=1)
for _ in range(6):
    grown = ndimage.grey_dilation(sh_a, size=(3, 3)); sh_a = np.where(shm, sh_a, np.where(near, grown, sh_a))
shadow = np.zeros((H, W, 4), np.float32); shadow[..., :3] = (20, 16, 24); shadow[..., 3] = np.where(shm, jar[..., 3], sh_a * (yy > GB - 45))
# the rim: its far edge is the silhouette's top (a thin line there), its near edge one chalk stroke along the ellipse's lower half
th = np.linspace(np.pi * 0.04, np.pi * 0.96, 60)
arc = [(CX + (HW - 5.0) * np.cos(a), CY + 0.5 + (RY - 2.0) * np.sin(a)) for a in th][::-1]
Hg = GB - int(CY - RY) + 1; SZ = min(Wg, Hg)                         # the glass's size = its smaller side
dabs = [(x0 + 0.150 * Wg, CY + 0.150 * Wg, 0.042 * Wg, 0.050 * Wg), (x0 + 0.835 * Wg, CY + 0.170 * Wg, 0.050 * Wg, 0.050 * Wg)]
lay2 = gk.paint(sil, seed=11, dabs=dabs, arcs=[(arc, 0.032 * SZ)], width=SZ, top=-0.030, band_top=-0.030)
print('glass', Wg, 'x', Hg, 'size', SZ)
contents = np.dstack([dl[..., :3], dl[..., 3] * clip])
new = gk.compose(lay2, shadow=shadow, contents=contents)
os.makedirs(os.path.dirname(HERE + '/orig/' + REL), exist_ok=True); shutil.copy(ASSETS + REL, HERE + '/orig/' + REL)
gk.save(new[bb[1]:bb[3], bb[0]:bb[2]], HERE + '/out/' + REL)
print('wrote', REL, (bb[2] - bb[0], bb[3] - bb[1]), 'glass width', Wg)
