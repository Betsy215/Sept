"""The game map from a painting made outside (ChatGPT's map, owner's pick of 21 December 2026). PIL only.

Owner, 21 December 2026: "I think ChatGPT's version is slightly better. We can use that one", after these changes: the
three chapters closer together, the beach a long strip along the shore, detail only at the three chapters.

Takes the painting (any size, the map's 15:32 shape), sizes it to 1500 x 3200, writes the two tiles the game loads
(Resources/Map/world_map_a.png = top half, world_map_b.png = bottom half), traces the sandy road by its colour and
prints it as C# for MapScreen (WorldRoad, WorldStops). Run worldmap_far.py afterwards: the far land is made from the tiles.

Usage: python3 Docs/tools/worldmap_ai.py PAINTING.png Assets/Resources/Map [CHECK.jpg]"""
import sys
from PIL import Image, ImageDraw, ImageFilter
SRC, OUT = sys.argv[1], sys.argv[2]
W, H = 1500, 3200
# the middle of each chapter's place in the painting, as parts of its width and height (orchard, beach, cabin)
AREAS = ((0.478, 0.628), (0.466, 0.431), (0.583, 0.257))
START = 0.711          # where the road leaves the bottom edge, as a part of the width

src = Image.open(SRC).convert('RGB')
land = src.resize((W, H), Image.LANCZOS).filter(ImageFilter.UnsharpMask(radius=2, percent=60, threshold=2))
land.crop((0, 0, W, H // 2)).save(OUT + '/world_map_a.png'); land.crop((0, H // 2, W, H)).save(OUT + '/world_map_b.png')

# ---- the road: in each row the sandy run nearest to the row below
px = src.load(); w, h = src.size
def sandy(c):
    r, g, b = c
    return 190 < r < 250 and 160 < g < 230 and 110 < b < 195 and r - b > 40 and r - g > 10
x = round(START * w); found = []
for y in range(h - 1, 0, -1):
    runs = []; start = None
    for xx in range(max(0, x - 70), min(w, x + 70)):
        if sandy(px[xx, y]):
            if start is None: start = xx
        elif start is not None:
            if xx - start >= 14: runs.append((start, xx))
            start = None
    if runs:
        s, e = min(runs, key=lambda r: abs((r[0] + r[1]) / 2 - x)); x = (s + e) // 2; found.append((x, y))
top = min(y for _, y in found)
STEP = 52                                                # a road point every STEP rows of the source
road = []
for y0 in range(h, top - STEP, -STEP):
    near = sorted(p[0] for p in found if y0 - STEP < p[1] <= y0)
    if near: road.append((near[len(near) // 2], y0 - STEP // 2))
k = W / w
road = [(round(px_ * k), round(py * k)) for px_, py in road]
road[0] = (road[0][0], H + 30)                           # the road leaves the picture at the bottom
stops = [min(range(len(road)), key=lambda i: abs(road[i][1] - a[1] * H)) for a in AREAS]
print('WorldRoad = { ' + ', '.join(f'new Vector2({x}f, {y}f)' for x, y in road) + ' };')
print('WorldStops = { ' + ', '.join(str(i) for i in stops) + ' };')
print('WorldAreas = { ' + ', '.join(f'new Vector2({round(a[0] * W)}f, {round(a[1] * H)}f)' for a in AREAS) + ' };')
if len(sys.argv) > 3:
    chk = land.copy(); d = ImageDraw.Draw(chk)
    d.line(road, fill=(255, 0, 0), width=6)
    for i in stops: d.ellipse((road[i][0] - 22, road[i][1] - 22, road[i][0] + 22, road[i][1] + 22), outline=(0, 0, 255), width=8)
    for ax, ay in AREAS:
        cx, cy = ax * W, ay * H; d.rectangle((cx - 221, cy - 167, cx + 221, cy + 167), outline=(255, 255, 0), width=5)   # the tap area (530 x 400 on the canvas, drawn 1.2 times)
        d.rectangle((cx - 208, cy - 230, cx + 208, cy - 164), outline=(255, 0, 255), width=4); d.rectangle((cx - 104, cy + 165, cx + 104, cy + 228), outline=(255, 0, 255), width=4)   # the name, the stars
    chk.thumbnail((750, 1600)); chk.save(sys.argv[3], quality=88)
