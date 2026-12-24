"""Plays the guided tutorial of chapter 1 or 2 by answering every tap it waits for. tut12.py 1|2"""
import subprocess, time, sys
R='/private/tmp/claude-501/s/505996376642/scratchpad/r38/'
def run(*a): return subprocess.run(['python3', R+'wt.py', *a], capture_output=True, text=True, cwd=R).stdout.strip()
print(run('tutgo.cs','CH='+sys.argv[1]) if len(sys.argv)<3 else 'as it comes'); t0=time.time(); seen=''; lonely=0; last=time.time()
while time.time()-t0 < 300:
    time.sleep(0.6); o=run('tutstep.cs','TAPNOW=true','PRESSEND=true')
    c=run('cardst.cs')
    if 'card True' in c: run('pressbtn.cs','BTN=LetsGo','ROOT="RecipeCard"')
    if o!=seen: print(round(time.time()-t0,1), o[:150]); seen=o; last=time.time()
    if 'letsgo' in o: print('END CARD REACHED'); break
    if o.startswith('T|none'): lonely+=1
    else: lonely=0
    if lonely>25: print('no tutorial running'); break
    if time.time()-last>45: print('STUCK', o[:150]); break
