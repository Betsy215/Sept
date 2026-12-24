"""The glass style, as a painter: white chalk line + blue-grey glass wall + nearly clear body + round white dabs.
Numbers measured from the two references (measure2.py): the kitchen juice bottle (Assets/Images/Kitchen/IMG_4470 1.png)
and the chapter 3 milk bottle (Assets/Resources/Chapter3/proto/milk_0..4.png). All sizes are shares of the glass's WIDTH.

  line   white (250,252,253), 97 % solid, 5 % wide on the left, 7 % on the right and at the foot, width drifting +-15 %
         slowly along the edge; hard clean outer edge (the silhouette), chalk-grainy inner edge
  wall   blue-grey (191,208,219), solid, behind the line; line + wall together about 10 % of the width; its inner edge
         is dry-brushed and fades into the body
  body   (226,236,245) at 14 %: the surface shows through
  dabs   one or two round white dabs on the shoulders, about 13 % of the width across
  no dark pixel anywhere, no thin lines, no reflections, no base ellipse

paint(sil, ...) returns the layers at the picture's own size; compose() stacks them with the shadow, the contents
and the kept parts (lid, cork). Works at 3x and averages down, so edges are smooth.
"""
import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage as ndi

SS = 3
LINE_RGB = (250, 252, 253); LINE_A = 0.97
WALL_RGB = (191, 208, 219); WALL_A = 0.995
BODY_RGB = (226, 236, 245); BODY_A = 0.145
DAB_RGB = (253, 254, 255); DAB_A = 0.98


def up(a, order=1):
    return ndi.zoom(a.astype(np.float32), SS, order=order)


def down(a):
    H, W = a.shape[:2]
    return a.reshape(H // SS, SS, W // SS, SS).mean((1, 3))


def noise(shape, sigma, rng):
    n = ndi.gaussian_filter(rng.standard_normal(shape).astype(np.float32), sigma, mode='wrap')
    return n / (n.std() + 1e-9)


def soften(mask, sigma=0.8, gain=2.2):
    """a smooth anti-aliased silhouette from a hard mask"""
    s = ndi.gaussian_filter(mask.astype(np.float32), sigma)
    return np.clip((s - 0.5) * gain + 0.5, 0, 1)


def paint(sil, seed=3, line=0.058, right=0.010, foot=0.010, top=0.0, band=0.040, band_right=-0.018, band_foot=-0.018, band_top=0.0,
          fade=0.035, fade_right=-0.010, drift=0.15, dabs=(), arcs=(), width=None, grain=1.0):
    """sil: float 0..1 silhouette of the whole vessel (the part under a lid included).
    line: mean width of the white line; right/foot/top: added where the edge faces right / down / up.
    band: the solid blue-grey wall behind the line (band_right/band_foot change it by side); fade: the soft run where
    the wall thins into the body. All shares of the glass's size = its smaller side (pass it as width). Defaults: line
    4.8 % left, 6.8 % right and foot (milk bottle 4.9 % left, juice bottle 7-8 %, table pitcher and glass 4.6-6.5 %);
    wall 5.8 % left, 2.2 % right and foot (milk bottle 6.6 % and 1-3 %).
    dabs: [(cx, cy, rx, ry)] in pixels of the picture. arcs: [([(x, y), ...], width_px)] extra white chalk strokes (a rim).
    Returns dict of float layers (0..1) at the picture's size: line, wall, dab, arc, inner (where contents show), sil."""
    rng = np.random.default_rng(seed)
    H, W = sil.shape
    s3 = ndi.gaussian_filter(up(sil), 1.0)
    J = s3 > 0.5
    din, idx = ndi.distance_transform_edt(J, return_indices=True)
    din = din.astype(np.float32) / SS                                   # distance from the edge, in picture pixels
    yy, xx = np.mgrid[0:H * SS, 0:W * SS].astype(np.float32)
    ox = idx[1] - xx; oy = idx[0] - yy; L = np.sqrt(ox * ox + oy * oy) + 1e-6
    ox /= L; oy /= L                                                    # which way the nearest edge lies (outward)
    xs = np.where(J.any(0))[0]; Wg = width or (xs.max() - xs.min() + 1) / SS
    sg = 0.035 * Wg * SS
    ox = ndi.gaussian_filter(ox, sg); oy = ndi.gaussian_filter(oy, sg)
    n1 = noise(J.shape, 0.09 * Wg * SS, rng); n2 = noise(J.shape, 0.14 * Wg * SS, rng)
    g1 = noise(J.shape, 0.7 * SS, rng); g2 = noise(J.shape, 2.2 * SS, rng); g3 = noise(J.shape, 5.0 * SS, rng)
    w = Wg * (line + right * ox + foot * np.clip(oy, 0, 1) + top * np.clip(-oy, 0, 1)) * (1 + drift * np.clip(n1, -2, 2))
    bw = np.maximum(Wg * (band + band_right * ox + band_foot * np.clip(oy, 0, 1) + band_top * np.clip(-oy, 0, 1)) * (1 + 0.10 * np.clip(n2, -2, 2)), 0.012 * Wg)
    fd = np.maximum(Wg * (fade + fade_right * ox), 3.0)
    t = w + bw
    k = grain * Wg / 240.0                                              # grain grows with the object, like chalk on a bigger drawing
    d_line = din + (0.55 * g1 + 0.45 * g2) * k
    m_line = np.clip((w - d_line) / 0.9 + 0.5, 0, 1) * J
    d_wall = din + (0.3 * g1 + 0.5 * g2 + 0.5 * g3) * k
    u = np.clip((t + fd - d_wall) / fd, 0, 1)                           # 1 on the solid wall, falling to 0 across the fade
    m_wall = (u * u * (3 - 2 * u)) * J
    m_wall = np.clip(m_wall + 0.10 * g1 * (4 * m_wall * (1 - m_wall)), 0, 1)      # a little chalk stipple in the fade only
    line_a = np.clip(LINE_A + 0.025 * np.clip(g1, -1.5, 1.2), 0, 1)
    inner = np.clip((din - (t - 1.0)) / 2.0, 0, 1) * J
    m_dab = np.zeros(J.shape, np.float32)
    for (cx, cy, rx, ry) in dabs:
        d = np.sqrt(((xx / SS - cx) / rx) ** 2 + ((yy / SS - cy) / ry) ** 2)
        e = (1 - d) * min(rx, ry) + (0.2 * g1 + 0.45 * g2) * k
        m_dab = np.maximum(m_dab, np.clip(e / 1.3 + 0.5, 0, 1))
    m_arc = np.zeros(J.shape, np.float32)
    for pts, wd in arcs:
        im = Image.new('L', (W * SS, H * SS), 0); dr = ImageDraw.Draw(im)
        p3 = [(x * SS, y * SS) for x, y in pts]
        dr.line(p3, fill=255, width=max(1, int(round(wd * SS))), joint='curve')
        r = wd * SS / 2.0
        for (x, y) in (p3[0], p3[-1]): dr.ellipse([x - r, y - r, x + r, y + r], fill=255)
        a = np.asarray(im).astype(np.float32) / 255
        sd = (ndi.distance_transform_edt(a > 0.5) - ndi.distance_transform_edt(a <= 0.5)).astype(np.float32) / SS
        m_arc = np.maximum(m_arc, np.clip((sd + (0.5 * g1 + 0.4 * g2) * k) / 0.9 + 0.5, 0, 1) * (sd > -4))
    return dict(line=down(m_line * line_a), wall=down(m_wall * WALL_A), dab=down(m_dab * DAB_A) * 1.0, arc=down(m_arc * line_a),
                inner=down(inner), sil=sil.astype(np.float32), width=Wg, din=down(din))


def over(dst, rgb, a):
    """straight-alpha 'over': dst float HxWx4 (0..255), rgb a colour or HxWx3, a HxW 0..1"""
    a = a.astype(np.float32); da = dst[..., 3] / 255.0
    oa = a + da * (1 - a)
    src = np.broadcast_to(np.asarray(rgb, np.float32), dst[..., :3].shape)
    num = src * a[..., None] + dst[..., :3] * (da * (1 - a))[..., None]
    out = np.zeros_like(dst)
    out[..., :3] = np.where(oa[..., None] > 1e-6, num / np.maximum(oa[..., None], 1e-6), src)
    out[..., 3] = oa * 255
    return out


def over_img(dst, layer, mul=None):
    a = layer[..., 3] / 255.0
    if mul is not None: a = a * mul
    return over(dst, layer[..., :3], a)


def compose(lay, shadow=None, contents=None, keep=None, body_a=BODY_A, wall_rgb=WALL_RGB, body_rgb=BODY_RGB, veil=0.0):
    """shadow, contents, keep: float HxWx4 pictures (0..255) or None. Stack: shadow, body tint, contents (inside the
    wall only), wall, line, dabs, kept parts on top."""
    H, W = lay['sil'].shape
    out = np.zeros((H, W, 4), np.float32)
    if shadow is not None: out = over_img(out, shadow)
    sil = lay['sil']
    out = over(out, body_rgb, sil * body_a)
    if contents is not None:
        out = over_img(out, contents, lay['inner'])
        if veil > 0: out = over(out, body_rgb, sil * veil * (contents[..., 3] > 0) * lay['inner'])
    out = over(out, wall_rgb, lay['wall'] * sil)
    out = over(out, LINE_RGB, lay['line'] * sil)
    out = over(out, LINE_RGB, lay['arc'] * sil)
    out = over(out, DAB_RGB, lay['dab'] * sil)
    if keep is not None: out = over_img(out, keep)
    return out


def save(arr, path):
    import os
    os.makedirs(os.path.dirname(path), exist_ok=True)
    a = arr.copy(); a[..., :3] = np.where(a[..., 3:] < 0.5, 0, a[..., :3])
    Image.fromarray(np.clip(np.round(a), 0, 255).astype(np.uint8), 'RGBA').save(path)


def on(bg_rgb, rgba_img, scale=1.0):
    """a sprite on a flat surface colour, for looking"""
    im = rgba_img
    if scale != 1.0: im = im.resize((int(round(im.width * scale)), int(round(im.height * scale))), Image.LANCZOS)
    t = Image.new('RGB', im.size, bg_rgb); t.paste(im, (0, 0), im); return t
