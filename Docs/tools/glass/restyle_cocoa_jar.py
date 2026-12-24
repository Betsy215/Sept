"""The chapter 3 cocoa jar (Assets/Resources/Chapter3/proto/cocoajar_0..4.png, 122x187; no script loads it today) in the
glass style: drafts only. Kept: canvas, names, silhouette, the cork's own pixels, the cocoa's own pixels at each level.
Repainted: the glass. Reads the game's files, writes only under this folder.
Run: ../artkit/venv/bin/python -I restyle_cocoa_jar.py"""
import os, shutil, sys, numpy as np
from PIL import Image
from scipy import ndimage as ndi
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import glasskit as gk
ASSETS = '/Users/betzthebest/Desktop/Sept/FoodTruckCafe/.claude/worktrees/recipe-flow/Assets/'; REL = 'Resources/Chapter3/proto/'
def load(n): return np.array(Image.open(ASSETS + REL + 'cocoajar_%d.png' % n).convert('RGBA')).astype(np.float32)
a0 = load(0); H, W = a0.shape[:2]; yy, xx = np.mgrid[0:H, 0:W]
J = ndi.binary_fill_holes(a0[..., 3] > 128); lab, n = ndi.label(J); J = lab == (1 + np.argmax(ndi.sum(J, lab, range(1, n + 1))))
sil = gk.soften(J)
r, g, b = a0[..., 0], a0[..., 1], a0[..., 2]; lum = a0[..., :3].mean(-1)
cork = J & ((r - b) > 40) & (lum > 85) & (yy < 0.42 * H); cork = ndi.binary_closing(ndi.binary_opening(cork, iterations=1), iterations=4)
lab, n = ndi.label(cork); cork = lab == (1 + np.argmax(ndi.sum(cork, lab, range(1, n + 1))))
for y in np.where(cork.any(1))[0]:                                     # row by row from its left end to its right end: the cork whole, glass streaks over it included
    xs_ = np.where(cork[y])[0]; cork[y, xs_.min():xs_.max() + 1] = True
bot = np.where(cork.any(0), H - 1 - np.argmax(cork[::-1], 0), -1); cols = np.where(bot >= 0)[0]
keep = a0.copy(); keep[..., 3] = gk.soften(cork, 0.7) * a0[..., 3]
ys, xs = np.where(J & (yy > bot[cols].max() + 3)); x0, x1 = xs.min(), xs.max(); Wg = x1 - x0 + 1; top = ys.min()
dabs = [(x0 + 0.19 * Wg, top + 0.21 * Wg, 0.050 * Wg, 0.060 * Wg), (x0 + 0.79 * Wg, top + 0.24 * Wg, 0.060 * Wg, 0.060 * Wg)]
lay = gk.paint(sil, seed=5, dabs=dabs, width=Wg)
print('cocoa jar glass', Wg, 'px wide; cork bottom row', bot[cols].max())
for nc in range(5):
    a = load(nc); r, g, b = a[..., 0], a[..., 1], a[..., 2]; lum = a[..., :3].mean(-1)
    m = J & ((r - b) > 38) & (lum < 175) & (yy > bot[cols].max() + 6)
    m = ndi.binary_opening(ndi.binary_closing(m, iterations=6), iterations=2)
    lab, n = ndi.label(m)
    if n: m = ndi.binary_fill_holes(lab == (1 + np.argmax(ndi.sum(m, lab, range(1, n + 1)))))
    if m.any():
        cont = a.copy(); cont[..., 3] = gk.soften(ndi.binary_dilation(m, iterations=2), 0.8) * 255
    else: cont = None
    rel = REL + 'cocoajar_%d.png' % nc
    os.makedirs(os.path.dirname(HERE + '/orig/' + rel), exist_ok=True); shutil.copy(ASSETS + rel, HERE + '/orig/' + rel)
    gk.save(gk.compose(lay, contents=cont, keep=keep), HERE + '/out/' + rel)
print('wrote 5 frames')
