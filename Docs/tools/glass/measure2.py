# Wall read of a glass sprite: along many rows, from the left and the right edge inward:
# soft pixels outside, the white chalk line, the grey/blue wall band behind it, then the body (clear / tinted / contents).
# usage: measure2.py  (runs the whole list below and prints one block per object; sizes in px and in % of the glass's width)
import sys, numpy as np
from PIL import Image
A = '/Users/betzthebest/Desktop/Sept/FoodTruckCafe/.claude/worktrees/recipe-flow/Assets/'
L = '/Users/betzthebest/Desktop/Sept/FoodTruckCafe/Art/kitchen_layers/'
# name, path, box of the glass part (x0,y0,x1,y1) or None, group
LIST = [
 ('kitchen juice bottle (sprite)', A + 'Images/Kitchen/IMG_4470 1.png', (0, 62, 95, 196), 'REFERENCE'),
 ('ch3 milk bottle, empty',        A + 'Resources/Chapter3/proto/milk_0.png', (0, 95, 222, 322), 'REFERENCE'),
 ('ch3 milk bottle, full',         A + 'Resources/Chapter3/proto/milk_4.png', (0, 95, 222, 322), 'REFERENCE'),
 ('table juice pitcher (15)',      A + 'Images/Juice/Untitled_Artwork 15.png', (60, 150, 300, 640), 'family'),
 ('table juice glass (20)',        A + 'Images/Juice/Untitled_Artwork 20.png', None, 'family'),
 ('ch3 milk glass on table',       A + 'Resources/Chapter3/proto/table_milk.png', None, 'family'),
 ('ch3 cup of milk',               A + 'Resources/Chapter3/proto/cup_milk.png', None, 'family'),
 ('ch2 ice cream dish (front)',    A + 'Resources/IceCream/dish_front.png', None, 'family'),
 ('kitchen blender jug',           A + 'Resources/Kitchen/blender.png', (0, 0, 290, 215), 'family'),
 ('kitchen shelf jar + press',     A + 'Resources/Kitchen/decor/set_shelf.png', None, 'family'),
 ('candy jar, empty',              A + 'Resources/Decor/candy_jar_0.png', (140, 150, 410, 372), 'OTHER'),
 ('candy jar, full',               A + 'Resources/Decor/candy_jar_9.png', (140, 150, 410, 372), 'OTHER'),
 ('ch3 sprinkle jar',              A + 'Resources/Chapter3/proto/jar.png', (0, 30, 264, 200), 'OTHER'),
 ('ch3 cocoa jar (unused)',        A + 'Resources/Chapter3/proto/cocoajar_0.png', (0, 60, 122, 175), 'OTHER'),
 ('kitchen blender 2 (unused)',    A + 'Resources/Kitchen/blender2.png', (0, 0, 260, 250), 'OTHER'),
]
def feats(px):
    r, g, b, a = [px[..., i].astype(np.float32) for i in range(4)]
    lum = 0.299 * r + 0.587 * g + 0.114 * b; mx = np.maximum(np.maximum(r, g), b); mn = np.minimum(np.minimum(r, g), b)
    return lum, (mx - mn) / np.maximum(mx, 1), a
def wall(line):
    """line: pixels from outside inward. returns dict or None"""
    lum, sat, a = feats(line); n = len(line)
    solid = np.where(a >= 128)[0]
    if len(solid) == 0: return None
    e = solid[0]; soft = int(((a[:e] > 12)).sum())
    white = (lum > 222) & (sat < 0.12) & (a >= 128)
    i = e
    while i < min(n, e + 4) and not white[i]: i += 1          # a few pixels of dark/blue edge before the white, if any
    pre = i - e if i < min(n, e + 4) and white[i] else 0
    j = i
    if j < n and white[j]:
        while j < n and white[j]: j += 1
        w = j - i
    else: w = 0; j = e
    k = j
    while k < n and a[k] >= 128 and sat[k] < 0.25 and not white[k]: k += 1
    band = k - j
    seg = slice(j, k) if band else None
    nxt = 'clear' if (k < n and a[k] < 128) else 'white' if (k < n and white[k]) else 'content' if k < n else 'end'
    d = dict(soft=soft, pre=pre, w=w, band=band, nxt=nxt, edge_lum=float(lum[e:e + 3].min()), edge_rgb=line[e:e + 3, :3].astype(np.float32).mean(0), edge_a=float(a[e:e + 3].mean()))
    if w: d['w_rgb'] = line[i:i + w, :3].astype(np.float32).mean(0); d['w_a'] = float(a[i:i + w].mean())
    if band: d['b_rgb'] = line[seg, :3].astype(np.float32).mean(0); d['b_a'] = float(a[seg].mean())
    return d
def read(name, path, box, group):
    im = np.array(Image.open(path).convert('RGBA'))
    if box: im = im[box[1]:box[3], box[0]:box[2]]
    al = im[..., 3]; ys, xs = np.where(al >= 128); x0, x1 = xs.min(), xs.max(); W = x1 - x0 + 1
    rows = np.unique(np.linspace(ys.min() + 0.12 * (ys.max() - ys.min()), ys.min() + 0.9 * (ys.max() - ys.min()), 40).astype(int))
    out = {'L': [], 'R': []}
    for y in rows:
        row = im[y]; xx = np.where(row[:, 3] > 12)[0]
        if len(xx) < 8: continue
        dl = wall(row[xx[0]:]); dr = wall(row[:xx[-1] + 1][::-1])
        if dl: out['L'].append(dl)
        if dr: out['R'].append(dr)
    lum, sat, a = feats(im)
    # the body: inside pixels well away from the walls, not contents
    from scipy import ndimage as ndi
    hull = ndi.binary_fill_holes(ndi.binary_closing(al > 12, iterations=3)); din = ndi.distance_transform_edt(hull)
    deep = din > 0.16 * W
    body = deep & (sat < 0.25) & ~((lum > 222) & (a > 200))
    res = dict(name=name, group=group, W=int(W))
    for s in 'LR':
        v = out[s]
        if not v: continue
        med = lambda key: float(np.median([d[key] for d in v]))
        ws = np.array([d['w'] for d in v], np.float32); has = ws > 0
        res[s] = dict(soft=med('soft'), pre=med('pre'), w=float(np.median(ws[has])) if has.any() else 0.0, w_lo=float(np.percentile(ws[has], 10)) if has.any() else 0, w_hi=float(np.percentile(ws[has], 90)) if has.any() else 0,
                      w_share=float(has.mean()), band=float(np.median([d['band'] for d in v])), edge_lum=med('edge_lum'), edge_a=med('edge_a'),
                      edge_rgb=np.median(np.array([d['edge_rgb'] for d in v]), 0),
                      w_rgb=np.median(np.array([d['w_rgb'] for d in v if 'w_rgb' in d]), 0) if has.any() else None, w_a=float(np.median([d['w_a'] for d in v if 'w_a' in d])) if has.any() else 0,
                      b_rgb=np.median(np.array([d['b_rgb'] for d in v if 'b_rgb' in d]), 0) if any('b_rgb' in d for d in v) else None, b_a=float(np.median([d['b_a'] for d in v if 'b_a' in d])) if any('b_a' in d for d in v) else 0,
                      nxt=max(set(d['nxt'] for d in v), key=[d['nxt'] for d in v].count))
    if body.sum() > 40:
        res['body_rgb'] = im[..., :3][body].astype(np.float32).mean(0); res['body_a'] = float(a[body].mean()); res['body_a_lo'] = float(np.percentile(a[body], 10)); res['body_a_hi'] = float(np.percentile(a[body], 90)); res['body_std'] = float(lum[body & (a > 60)].std()) if (body & (a > 60)).sum() > 10 else 0.0
    dark = hull & (lum < 130) & (a > 150) & (sat < 0.35); res['dark_share'] = float(dark.sum()) / max(1, hull.sum())
    return res
def rgb(v): return '(%d,%d,%d)' % tuple(int(round(x)) for x in v) if v is not None else '-'
if __name__ == '__main__':
    for it in LIST:
        r = read(*it); W = r['W']
        print('== [%s] %s, glass %d px wide' % (r['group'], r['name'], W))
        for s in 'LR':
            if s not in r: continue
            d = r[s]; pc = lambda v: '%.0f px = %.1f %%' % (v, 100.0 * v / W)
            print('   %s wall: outside soft %.0f px | edge pixels %s alpha %.0f (darkest lum %.0f) | white line %s (range %.0f..%.0f px, on %.0f %% of rows) colour %s alpha %.0f | band behind it %s colour %s alpha %.0f | then %s'
                  % ('left ' if s == 'L' else 'right', d['soft'], rgb(d['edge_rgb']), d['edge_a'], d['edge_lum'], pc(d['w']), d['w_lo'], d['w_hi'], 100 * d['w_share'], rgb(d['w_rgb']), d['w_a'], pc(d['band']), rgb(d['b_rgb']), d['b_a'], d['nxt']))
        if 'body_rgb' in r: print('   body away from the walls: %s alpha %.0f = %.0f %% (p10 %.0f, p90 %.0f), light/dark spread %.1f' % (rgb(r['body_rgb']), r['body_a'], r['body_a'] / 2.55, r['body_a_lo'], r['body_a_hi'], r['body_std']))
        print('   dark grey pixels (lum < 130) in the object: %.1f %%' % (100 * r['dark_share']))
