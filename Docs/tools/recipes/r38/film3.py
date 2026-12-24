"""film.py NAME DAYINDEX FOODS MAXFRAMES : films the new-recipe card and its demo for the report.
Ungrants FOODS (comma list), opens the day, records from the card, presses Let's go, stops when the demo has ended."""
import sys, os, subprocess, time, shutil
R = '/private/tmp/claude-501/s/505996376642/scratchpad/r38/'
name, day, foods, maxf = sys.argv[1], sys.argv[2], sys.argv[3], int(sys.argv[4])
def run(*a): return subprocess.run(['python3', R + 'wt.py', *a], capture_output=True, text=True, cwd=R).stdout.strip()
d = R + 'rec37/' + name
if os.path.isdir(d): shutil.rmtree(d)
if os.path.exists(R + 'rec37/stop.txt'): os.remove(R + 'rec37/stop.txt')
for k in range(6):
    st = run('demost.cs')
    if 'card True' in st and 'demo False' in st: print(run('pressbtn.cs', 'BTN=LetsGo', 'ROOT="RecipeCard"')); time.sleep(1.5); continue
    if 'demo True' in st: time.sleep(4); continue
    break
print(run('demost.cs')[:120])
print(run('ungrant.cs', 'FOODS=' + foods)[:160])
for extra in sys.argv[5:]: print(run(extra)[:200])
print(run('goday.cs', 'DAY=' + day)[:120]); time.sleep(8)
c = run('cardst.cs'); print(c[:200])
if 'card True' not in c: sys.exit('no card')
r6 = run('rec6.cs', 'SECTION=' + name, 'FRAMES=%d' % maxf); print(r6[:100])
if not r6.startswith('recording'): sys.exit('recorder did not start: ' + r6[:200])
subprocess.run(['python3', R + 'recwait.py', name, '25'])
print(run('pressbtn.cs', 'BTN=LetsGo', 'ROOT="RecipeCard"'))
seen = False
t0 = time.time(); ended = None
while time.time() - t0 < 600:
    try: st = open(R + 'rec37/state.txt').read()
    except OSError: st = ''
    if st.strip() == '' or len(st.split()) < 3 and st.startswith('recording'): time.sleep(0.05); continue   # caught while the recorder was rewriting it
    if not st.startswith('recording'): break
    s = run('c3st.cs')
    if 'card True' in s and not seen: time.sleep(0.9); run('pressbtn.cs', 'BTN=LetsGo', 'ROOT="RecipeCard"'); time.sleep(0.4); continue
    if 'demo True' in s: seen = True
    if ended is None and seen and 'demo False' in s and 'card False' in s: ended = int(st.split()[2].split('/')[0]); print('demo ended at frame', ended, s[:160])
    if ended is not None and int(st.split()[2].split('/')[0]) >= ended + 30: open(R + 'rec37/stop.txt', 'w').write('x')
    time.sleep(0.5)
for k in range(40):
    if open(d + '/done.txt').read().startswith(('done', 'failed')): break
    time.sleep(0.25)
print(open(d + '/done.txt').read()); print(run('c3st.cs')[:260])
if os.path.exists(R + 'rec37/stop.txt'): os.remove(R + 'rec37/stop.txt')
out = R + 'films/' + name + '.mp4'
ts = [float(x) for x in open(d + '/times.txt').read().split()]
with open(d + '/list.txt', 'w') as L:
    for i, t in enumerate(ts):
        dur = (ts[i + 1] - t) if i + 1 < len(ts) else 1 / 30
        L.write("file '%s/f%05d.jpg'\nduration %.4f\n" % (d, i, dur))
    L.write("file '%s/f%05d.jpg'\n" % (d, len(ts) - 1))
print('real seconds', round(ts[-1] - ts[0], 1), 'frames', len(ts), 'fps', round(len(ts) / max(0.01, ts[-1] - ts[0]), 1))
subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-f', 'concat', '-safe', '0', '-i', d + '/list.txt', '-vf', 'fps=30,scale=540:-2', '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '24', '-movflags', '+faststart', out])
print(out, os.path.getsize(out))
