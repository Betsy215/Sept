"""NEW GAME cookie, style 2 (owner 5 Dec 2026: "the text style should be same as the other button").
Lettering from Gemini (gemini1.png: new.png + continue.png given, asked for NEW GAME in CONTINUE's icing),
put onto the ORIGINAL new.png cookie: Gemini's picture is aligned to new.png (scale from the cookie bounds,
refined with ECC on the cookie outside the text), the old NEW is painted out (OpenCV inpaint), and only the
new letters + their cream rim are cut from Gemini's picture and blended in with a 1-2 px soft edge.
Everything outside the letters keeps new.png's own pixels and alpha.
run: /Users/betzthebest/Desktop/Sept/Store/artkit/venv/bin/python make_newgame2.py  ->  newgame.png, compare.png, check.png"""
import os, numpy as np, cv2
from PIL import Image
HERE = os.path.dirname(os.path.abspath(__file__))
IMG = '/Users/betzthebest/Desktop/Sept/FoodTruckCafe/Assets/Images/'
new = np.array(Image.open(IMG + 'new.png').convert('RGBA')).astype(np.float32)
gem = np.array(Image.open(os.path.join(HERE, 'gemini1.png')).convert('RGB')).astype(np.float32)
H, W = new.shape[:2]
rgb, al = new[..., :3], new[..., 3]

def bounds(m):
    c, r = np.where(m.sum(0) > 20)[0], np.where(m.sum(1) > 20)[0]
    return c[0], r[0], c[-1], r[-1]

# 1. align Gemini -> new.png
nx0, ny0, nx1, ny1 = bounds(al > 128)
gx0, gy0, gx1, gy1 = bounds(gem.min(2) < 235)
sx, sy = (nx1 - nx0) / (gx1 - gx0), (ny1 - ny0) / (gy1 - gy0)
# ECC on grey, on the cookie but away from the text band
grey_n = cv2.cvtColor((rgb * (al[..., None] / 255) + 255 * (1 - al[..., None] / 255)).astype(np.uint8), cv2.COLOR_RGB2GRAY)
grey_g = cv2.cvtColor(gem.astype(np.uint8), cv2.COLOR_RGB2GRAY)
emask = np.ones((H, W), np.uint8); emask[115:240, 100:610] = 0
# ECC refines the inverse map (new.png pixel -> Gemini pixel)
Minv0 = cv2.invertAffineTransform(np.array([[sx, 0, nx0 - gx0 * sx], [0, sy, ny0 - gy0 * sy]], np.float32))
gb = cv2.warpAffine(grey_g, Minv0, (W, H), flags=cv2.INTER_LINEAR | cv2.WARP_INVERSE_MAP, borderValue=255)
E = np.eye(2, 3, dtype=np.float32)
try:
    _, E = cv2.findTransformECC(grey_n.astype(np.float32), gb.astype(np.float32), E, cv2.MOTION_AFFINE,
                                (cv2.TERM_CRITERIA_EPS | cv2.TERM_CRITERIA_COUNT, 300, 1e-7), emask, 5)
except cv2.error as e:
    print('ECC failed, using bounds fit', e)
Minv = (np.vstack([Minv0, [0, 0, 1]]) @ np.vstack([E, [0, 0, 1]]))[:2].astype(np.float32)
print('bounds-fit inverse', Minv0.round(4).tolist()); print('ECC inverse', Minv.round(4).tolist())
# resample Gemini at 2x the target size, then halve with INTER_AREA (clean downscale)
G2 = cv2.warpAffine(gem, Minv @ np.diag([0.5, 0.5, 1]).astype(np.float32),
                    (W * 2, H * 2), flags=cv2.INTER_CUBIC | cv2.WARP_INVERSE_MAP, borderValue=(255, 255, 255))
G = cv2.resize(G2, (W, H), interpolation=cv2.INTER_AREA)

def letter_masks(img, box):
    r, g, b = img[..., 0], img[..., 1], img[..., 2]
    bx = np.zeros((H, W), bool); bx[box[1]:box[3], box[0]:box[2]] = True
    fill = bx & ((r - b) > 90) & (g < 175)
    near = cv2.dilate(fill.astype(np.uint8), np.ones((15, 15), np.uint8)) > 0
    rim = bx & near & (b > 140) & (r > 200)          # cream rim (glaze is yellow: blue low)
    return fill, rim

# 2. new letters from Gemini
gfill, grim = letter_masks(G, (95, 110, 615, 245))
letters = (gfill | grim).astype(np.uint8)
letters = cv2.morphologyEx(letters, cv2.MORPH_CLOSE, np.ones((3, 3), np.uint8))
# fill small holes only (keep counters of A and the glaze inside G open: they are big)
n, lab, st, _ = cv2.connectedComponentsWithStats(1 - letters, connectivity=4)
for i in range(1, n):
    if st[i, 4] < 25: letters[lab == i] = 1
lm = cv2.dilate(letters, np.ones((3, 3), np.uint8), iterations=1).astype(np.float32)   # + the rim's soft outer edge
lm = cv2.GaussianBlur(lm, (0, 0), 1.0)
lm = np.clip(lm * 1.4, 0, 1)

# 3. paint the old NEW out of new.png
ofill, orim = letter_masks(rgb, (200, 120, 500, 240))
old = cv2.dilate((ofill | orim).astype(np.uint8), np.ones((5, 5), np.uint8), iterations=2) * 255
clean = cv2.inpaint(rgb.astype(np.uint8), old, 7, cv2.INPAINT_TELEA).astype(np.float32)
# inpaint leaves flat streaks: smooth only inside the painted area
blur = cv2.GaussianBlur(clean, (0, 0), 6)
om = cv2.GaussianBlur((old > 0).astype(np.float32), (0, 0), 3)[..., None]
clean = clean * (1 - om) + blur * om

# 4. colour: match Gemini's icing to the original icing colour
gf = np.median(G[gfill], 0); of = np.median(rgb[ofill], 0)
print('gemini icing', gf.round(), 'original icing', of.round())
Gc = G.copy()
fm = cv2.GaussianBlur(cv2.dilate(gfill.astype(np.uint8), np.ones((3, 3), np.uint8)).astype(np.float32), (0, 0), 1)[..., None]
Gc = Gc + fm * (of - gf)

# 5. composite. Inside a soft band around the text use Gemini's own glaze (so its letter shadows come along whole),
# shifted to new.png's tone by a low-frequency correction measured on the glaze around the letters; outside the band
# every pixel is new.png's own.
glaze = (1 - cv2.dilate(letters, np.ones((7, 7), np.uint8))).astype(np.float32) * (cv2.dilate(letters, np.ones((61, 61), np.uint8)) > 0)
glaze *= (old == 0)                                  # old NEW area is inpainted, do not trust it for the tone
diff = clean - G
def tone(sig):
    num = cv2.GaussianBlur(diff * glaze[..., None], (0, 0), sig); den = cv2.GaussianBlur(glaze, (0, 0), sig)[..., None]
    return num / np.maximum(den, 1e-3)
band = cv2.dilate(np.maximum(letters, (old > 0).astype(np.uint8)), np.ones((15, 15), np.uint8)).astype(np.float32)
# keep the band inside new.png's yellow glaze (away from its edge highlight and the biscuit rim)
yel = ((rgb[..., 0] > 190) & (rgb[..., 2] < 140) & (al > 250)).astype(np.uint8)
yel = cv2.morphologyEx(yel, cv2.MORPH_CLOSE, np.ones((25, 25), np.uint8))
n, lab, st, _ = cv2.connectedComponentsWithStats(yel); yel = (lab == 1 + np.argmax(st[1:, 4])).astype(np.uint8)
inner = cv2.erode(yel, np.ones((31, 31), np.uint8)); edge = cv2.erode(yel, np.ones((9, 9), np.uint8))
band = (cv2.GaussianBlur(band * inner, (0, 0), 4) * edge)[..., None]
# broad correction in the middle (smooth over the painted-out NEW), fine one near the glaze edge (its highlight)
dist = cv2.distanceTransform(yel, cv2.DIST_L2, 5)
wedge = np.clip((35 - dist) / 15, 0, 1)[..., None]
corr = tone(14) * (1 - wedge) + tone(5) * wedge
Gt = G + corr * (1 - lm[..., None])                  # glaze tone-matched, letters untouched by the glaze shift
Gt = Gt * (1 - lm[..., None]) + Gc * lm[..., None]   # letters with the original icing colour
out = clean * (1 - band) + Gt * band
res = np.dstack([np.clip(out, 0, 255), al]).astype(np.uint8)
Image.fromarray(res).save(os.path.join(HERE, 'newgame.png'))

# checks: 2x on dark and light, and the compare sheet
def on(bg, im, scale=2):
    im = Image.fromarray(im, 'RGBA') if isinstance(im, np.ndarray) else im
    im = im.resize((im.width * scale, im.height * scale), Image.LANCZOS)
    c = Image.new('RGBA', im.size, bg); c.alpha_composite(im); return c
crop = Image.fromarray(res).crop((60, 40, 646, 330))
a1, a2 = on((40, 40, 48, 255), crop), on((245, 245, 240, 255), crop)
chk = Image.new('RGBA', (a1.width, a1.height * 2)); chk.paste(a1, (0, 0)); chk.paste(a2, (0, a1.height))
chk.save(os.path.join(HERE, 'check.png'))
pics = [Image.open(IMG + 'continue.png').convert('RGBA'), Image.open(IMG + 'new.png').convert('RGBA'),
        Image.open(os.path.join(HERE, '..', 'newgame.png')).convert('RGBA'), Image.fromarray(res)]
cw = max(p.width for p in pics); ch = sum(p.height for p in pics) + 20 * (len(pics) + 1)
sheet = Image.new('RGBA', (cw + 40, ch), (150, 150, 155, 255)); y = 20
for p in pics:
    sheet.alpha_composite(p, ((cw + 40 - p.width) // 2, y)); y += p.height + 20
sheet.convert('RGB').save(os.path.join(HERE, 'compare.png'))
print('done', res.shape)
