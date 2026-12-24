"""Plays one new-recipe demo and prints every banner line with its time; a still at each new line. demolines.py NAME DAYINDEX FOODS|None"""
import subprocess, time, sys
R='/private/tmp/claude-501/s/505996376642/scratchpad/r38/'
def run(*a): return subprocess.run(['python3', R+'wt.py', *a], capture_output=True, text=True, cwd=R).stdout.strip()
name,day,foods=sys.argv[1:4]
if foods!='None': run('ungrant.cs','FOODS='+foods)
print('==',name,run('goday.cs','DAY='+day)[:60]); time.sleep(6)
seen=[]; started=False; t0=time.time(); n=0; first=None
while time.time()-t0<120:
    o=run('noteword.cs')
    if 'card True' in o and 'demo False' in o: run('pressbtn.cs','BTN=LetsGo','ROOT="RecipeCard"'); time.sleep(0.6); continue
    if 'demo True' in o:
        if not started: started=True; first=time.time()
        w=o.split('|')[1] if '|' in o else ''
        if w and (not seen or seen[-1]!=w):
            seen.append(w); print(' %.1f'%(time.time()-first), o.split('| last')[0][20:]); time.sleep(0.5); run('shot4.cs','NAME=L_%s_%d'%(name,n)); n+=1
    elif started: print(' ended', round(time.time()-first,1), o[-90:]); break
    time.sleep(0.15)
else: print(' TIMED OUT', o)
