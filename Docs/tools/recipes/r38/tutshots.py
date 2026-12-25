"""tutshots.py PREFIX : answers the running tutorial's taps and takes a picture of each new note first"""
import subprocess, time, sys
R='/private/tmp/claude-501/s/505996376642/scratchpad/r38/'
def run(*a): return subprocess.run(['python3', R+'wt.py', *a], capture_output=True, text=True, cwd=R).stdout.strip()
pre=sys.argv[1]; t0=time.time(); seen=set(); n=0; lonely=0; last=time.time(); prev=''
while time.time()-t0 < 330:
    c=run('cardst.cs')
    if 'card True' in c: run('pressbtn.cs','BTN=LetsGo','ROOT="RecipeCard"'); time.sleep(1); continue
    o=run('tutstep.cs','TAPNOW=false','PRESSEND=false')
    if o!=prev: last=time.time(); prev=o
    if o.startswith('T|none'): lonely+=1; time.sleep(.5)
    else: lonely=0
    if lonely>14: print('no tutorial running'); break
    w=o.split('|')[2] if o.count('|')>=2 else o
    if w and w not in seen:
        seen.add(w); time.sleep(.5); n+=1; run('shot5.cs','NAME=%s_%02d'%(pre,n),'SHOTW=660','SHOTH=1434'); print(round(time.time()-t0,1), '%s_%02d'%(pre,n), o[:120],flush=True)
    if 'endcard' in o: run('tutstep.cs','TAPNOW=true','PRESSEND=true'); print('END CARD'); break
    if 'pending' in o or 'ready' in o: run('tutstep.cs','TAPNOW=true','PRESSEND=false')
    if time.time()-last>40: print('STUCK', o); break
    time.sleep(.3)
