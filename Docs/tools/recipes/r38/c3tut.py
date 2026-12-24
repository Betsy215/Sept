"""Plays chapter 3's first-day tutorial by tapping what its hand points at; prints each new note, and the state before and after FreshDay."""
import subprocess, time, sys
R='/private/tmp/claude-501/s/505996376642/scratchpad/r38/'
def run(*a): return subprocess.run(['python3', R+'wt.py', *a], capture_output=True, text=True, cwd=R).stdout.strip()
t0=time.time(); last=''; prev=''
while time.time()-t0 < 420:
    s=run('c3st.cs')
    if 'card True' in s: print('card ->', run('pressbtn.cs','BTN=LetsGo','ROOT="RecipeCard"')); time.sleep(1.5); continue
    if 'lessonSeen True' in s and 'board True' in s: print('BEFORE', prev[:420]); print('FRESH ', s[:420]); break
    prev=s
    if 'demo True' in s or 'board True' in s: time.sleep(1); continue
    o=run('c3tap.cs')
    if o!=last: print(round(time.time()-t0), o[:170]); last=o
    time.sleep(0.9)
time.sleep(4); print('LATER ', run('c3st.cs')[:420])
