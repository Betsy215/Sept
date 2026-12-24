"""Contact sheet of recorded frames: recsheet.py PART FIRST LAST STEP out.jpg [height]"""
import sys
from PIL import Image, ImageDraw
T = '/private/tmp/claude-501/s/505996376642/scratchpad/r38/'
part, a, b, st, out = sys.argv[1], int(sys.argv[2]), int(sys.argv[3]), int(sys.argv[4]), sys.argv[5]
h = int(sys.argv[6]) if len(sys.argv) > 6 else 520
ims = []
for n in range(a, b + 1, st):
    im = None
    for ext in ('jpg', 'png'):
        try: im = Image.open(T + 'rec37/%s/f%05d.%s' % (part, n, ext)).convert('RGB'); break
        except OSError: pass
    if im is None: continue
    im = im.resize((round(im.width * h / im.height), h)); ImageDraw.Draw(im).text((6, 4), str(n), fill=(255, 0, 0)); ims.append(im)
sheet = Image.new('RGB', (sum(i.width + 4 for i in ims), h), (255, 255, 255)); x = 0
for im in ims: sheet.paste(im, (x, 0)); x += im.width + 4
sheet.save(T + out, quality=85); print(len(ims), sheet.size)
