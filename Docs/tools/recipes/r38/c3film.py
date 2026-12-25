"""c3film.py NAME : records a chapter 3 day with the game's own sound (rec7.cs) and plays it by the public taps."""
import sys, os, subprocess, time, re, shutil
R='/private/tmp/claude-501/s/505996376642/scratchpad/r38/'; name=sys.argv[1]; stopafter=sys.argv[2] if len(sys.argv)>2 else 'clean'
def run(*a): return subprocess.run(['python3',R+'wt.py',*a],capture_output=True,text=True,cwd=R).stdout.strip()
def do(m,*a): r=run('c3do.cs','METHOD='+m,'ARGS='+','.join(map(str,a))); print(frame(),r)
def frame():
    try: return int(open(R+'rec37/state.txt').read().split()[2].split('/')[0])
    except Exception: return -1
def wait(n):
    f0=frame(); t=time.time()
    while frame()<f0+n and time.time()-t<90: time.sleep(0.03)
d=R+'rec37/'+name; shutil.rmtree(d,ignore_errors=True)
if os.path.exists(R+'rec37/stop.txt'): os.remove(R+'rec37/stop.txt')
print(run('rec7.cs','SECTION='+name,'FRAMES=4500')); time.sleep(1)
tools={'j':7}
t0=time.time(); served=0; cocoa=False; held=-1; print(run('trays.cs'))
while time.time()-t0<900 and frame()<4300:
    s=run('c3want.cs')
    m=re.search(r'STAND (\S+) waiting True(.*?) \|',s)
    if 'dirty True' in s or ',True mug' in s:
        k=0 if 'dirty True' in s else 1; wait(20); do('TapSeat',k); wait(75)
        if stopafter=='clean' and served>=1 and cocoa: break
        continue
    if not cocoa: do('TapCocoa',-1); cocoa=True; wait(20); continue
    if m:
        un=[x for x in re.findall(r'\[(\d)(?: (\d):(\w+))? served False\]',m.group(2))]
        if not un: wait(10); continue
        k,sh,st=un[0]
        if k=='0':
            do('TapTray',sh); wait(12)
            for c in st:
                t=tools.get(c, None); t=int(c) if t is None else t
                (do('TapTool',t) if held!=t else None); held=t; wait(8); do('TapBoard',0); wait(40)
            wait(8); do('TapBoard',0); served+=1; print('SERVE cookie at',frame()); wait(30)
        else: print(frame(),run('c3milk.cs','WHO=-1')); held=-1; wait(25)
        continue
    m=re.search(r'\| S([01]) (\S+) waiting True(.*?) \|',s)
    if m and time.time():
        print(frame(),run('c3milk.cs','WHO='+m.group(1))); held=-1; wait(25); continue
    wait(12)
open(R+'rec37/stop.txt','w').write('x')
for k in range(60):
    if open(d+'/done.txt').read().startswith(('done','failed')): break
    time.sleep(0.25)
print(open(d+'/done.txt').read(), open(d+'/sound.txt').read(), os.path.getsize(d+'/sound.f32')); os.remove(R+'rec37/stop.txt')
