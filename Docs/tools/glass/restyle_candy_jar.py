"""The candy jar (Assets/Resources/Decor/candy_jar_0..9.png, 480x480) in the glass style: drafts only.
Kept: the canvas, the frame names, the jar's silhouette, the wooden lid's own pixels, the table shadow's own pixels
((20,16,24) at up to 60 %), the nine candies at their size and in their order (the heap sits 12 px higher and a
little closer together, so the thicker wall cuts none). Repainted: the glass.
The candies are cut again from ChatGPT's sheet of 14 Nov 2026 (Store/decor/jar_gpt_2026-11-14/jar_gpt_1.png) with that
build's own code and places (build_jar.py), so they are whole and clean, not lifted off the old glass.
Reads the game's frames (never writes there); writes orig/ (copies) and out/ under this folder.
Run: ../artkit/venv/bin/python -I restyle_candy_jar.py"""
import os, shutil, sys, numpy as np
from PIL import Image, ImageFilter
from scipy import ndimage as ndi
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import glasskit as gk
ASSETS = '/Users/betzthebest/Desktop/Sept/FoodTruckCafe/.claude/worktrees/recipe-flow/Assets/'
REL = 'Resources/Decor/'
GPT = '/Users/betzthebest/Desktop/Sept/Store/decor/jar_gpt_2026-11-14/jar_gpt_1.png'

def load(n): return np.array(Image.open(ASSETS + REL + 'candy_jar_%d.png' % n).convert('RGBA')).astype(np.float32)
a0 = load(0); r, g, b, al = [a0[..., i] for i in range(4)]; lum = a0[..., :3].mean(-1)
H, W = al.shape; yy, xx = np.mgrid[0:H, 0:W]
# the jar (glass + lid), without its dark table shadow
J = (al > 30) & (lum > 90); J = ndi.binary_fill_holes(ndi.binary_closing(J, iterations=3)); J = ndi.binary_opening(J, iterations=2)
lab, n = ndi.label(J); J = lab == (1 + np.argmax(ndi.sum(J, lab, range(1, n + 1))))
sil = gk.soften(J)
# the lid: everything of the jar above the lid's lower edge, column by column
lid = J & ((r - b) > 38) & (yy < 190); lid = ndi.binary_closing(ndi.binary_opening(lid, iterations=2), iterations=5)
lab, n = ndi.label(lid); lid = ndi.binary_fill_holes(lab == (1 + np.argmax(ndi.sum(lid, lab, range(1, n + 1)))))
bot = np.where(lid.any(0), H - 1 - np.argmax(lid[::-1], 0), -1)
cols = np.where(bot >= 0)[0]; bot_s = bot.astype(np.float32).copy()
bot_s[:cols[0]] = bot[cols[0]]; bot_s[cols[-1] + 1:] = bot[cols[-1]]
bot_s = ndi.gaussian_filter1d(bot_s, 2.0)
lid_a = np.clip(bot_s[None, :] + 2.0 - yy, 0, 1) * sil                    # 1 above the lid's lower edge (+1.5 px of its own shade)
keep = a0.copy(); keep[..., 3] = lid_a * al
print('jar box', np.where(J.any(1))[0][[0, -1]], np.where(J.any(0))[0][[0, -1]], 'lid bottom', bot[cols].max())
# the table shadow: the game's own pixels; under the jar's edge it is carried in a few pixels so no gap opens
shm = (np.abs(a0[..., :3] - np.array([20, 16, 24], np.float32)).max(-1) <= 8) & (al > 0) & ~ndi.binary_dilation(J, iterations=1)
sh_a = np.where(shm, al, 0).astype(np.float32)
for _ in range(6):
    grown = ndi.grey_dilation(sh_a, size=(3, 3)); sh_a = np.where(shm, sh_a, np.where(J | ndi.binary_dilation(J, iterations=1), grown, sh_a))
shadow = np.zeros((H, W, 4), np.float32); shadow[..., :3] = (20, 16, 24); shadow[..., 3] = np.where(shm, al, sh_a * (yy > 330))
# the glass
ys, xs = np.where(J & (yy > bot[cols].max() + 4)); x0, x1 = xs.min(), xs.max(); Wg = x1 - x0 + 1
sh_y = bot[cols].max()                                                 # the shoulder starts under the lid
dabs = [(x0 + 0.170 * Wg, sh_y + 0.215 * Wg, 0.055 * Wg, 0.066 * Wg), (x0 + 0.795 * Wg, sh_y + 0.245 * Wg, 0.066 * Wg, 0.066 * Wg)]
lay = gk.paint(sil, seed=7, dabs=dabs, width=Wg)
print("glass width", Wg)

# ---- the candies, as build_jar.py cut and placed them
src = np.asarray(Image.open(GPT).convert('RGB')).astype(np.float32); SH, SW, _ = src.shape
bg = np.median(src[:40, :40].reshape(-1, 3), axis=0); dist = np.abs(src - bg).max(2); slum = src.mean(2); ssat = src.max(2) - src.min(2)
half = np.zeros((SH, SW), bool); half[:, :SW // 2] = True
m = (dist > 14) & half; m = ndi.binary_closing(m, iterations=4); m = ndi.binary_fill_holes(m)
lab, n = ndi.label(m); jar = lab == (1 + np.argmax(ndi.sum(m, lab, range(1, n + 1)))); jar = ndi.binary_opening(jar, iterations=2)
ys, xs = np.nonzero(jar); jy0, jy1, jx0, jx1 = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1; jw = jx1 - jx0; jh = jy1 - jy0
c = ((ssat > 38) | (slum > 205)) & ~half; c = ndi.binary_closing(c, iterations=3); c = ndi.binary_fill_holes(c); c = ndi.binary_opening(c, iterations=2)
lab, n = ndi.label(c); sizes = ndi.sum(c, lab, range(1, n + 1)); ids = [i + 1 for i in np.argsort(sizes)[::-1][:9]]
cent = {i: ndi.center_of_mass(lab == i) for i in ids}; ids.sort(key=lambda i: (round(cent[i][0] / 200), cent[i][1]))
candies = []
for i in ids:
    mk = lab == i; ys, xs = np.nonzero(mk); y0, y1, cx0, cx1 = ys.min() - 3, ys.max() + 4, xs.min() - 3, xs.max() + 4
    a = np.asarray(Image.fromarray((mk * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(1.3))).astype(np.float32) / 255; a = np.clip((a - 0.4) / 0.45, 0, 1)
    candies.append(Image.fromarray(np.dstack([src, a * 255]).clip(0, 255).astype(np.uint8)).crop((cx0, y0, cx1, y1)))
CS = 1.18
ORDER = [(0.30, 0.825), (0.53, 0.850), (0.71, 0.815), (0.40, 0.690), (0.64, 0.700), (0.29, 0.585), (0.52, 0.575), (0.69, 0.600), (0.48, 0.480)]
SP = [0, 1, 2, 3, 4, 5, 7, 8, 6]
# The chalk wall is thicker than the old glass edge (about 22 px against 8), so the heap is drawn 20 % closer to the
# jar's middle line and 12 px higher: every candy keeps its size and order and none is cut by the wall.
ORDER = [(0.5 + (x - 0.5) * 0.80, y - 0.035) for x, y in ORDER]
CAN = 480; K = CAN / 240; scale = (195 - 76 + 1) * K / jw
def candy_layer(nc):
    layer = Image.new('RGBA', (jw, jh), (0, 0, 0, 0))
    for k in sorted(range(nc), key=lambda k: ORDER[k][1]):
        sp = candies[SP[k]]; sp = sp.resize((int(sp.width * CS), int(sp.height * CS)), Image.LANCZOS)
        layer.alpha_composite(sp, (int(ORDER[k][0] * jw - sp.width / 2), int(ORDER[k][1] * jh - sp.height / 2)))
    f = layer.resize((int(round(jw * scale)), int(round(jh * scale))), Image.LANCZOS)
    cv = Image.new('RGBA', (CAN, CAN), (0, 0, 0, 0)); cv.alpha_composite(f, (int(round(76 * K + ((195 - 76 + 1) * K - f.width) / 2)), int(round(190 * K - f.height))))
    return np.array(cv).astype(np.float32)

for nc in range(10):
    rel = REL + 'candy_jar_%d.png' % nc
    os.makedirs(os.path.dirname(HERE + '/orig/' + rel), exist_ok=True); shutil.copy(ASSETS + rel, HERE + '/orig/' + rel)
    out = gk.compose(lay, shadow=shadow, contents=candy_layer(nc) if nc else None, keep=keep)
    gk.save(out, HERE + '/out/' + rel)
print('wrote 10 frames')
