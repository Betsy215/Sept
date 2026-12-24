"""c3stars.py DAYINDEX TIPS... : plays chapter 3's day to its end once per amount of tips and prints the day-end card's words.
Start from boot.sh. The first amount should give no star (a passed day keeps its "done")."""
import subprocess, sys, time, re
def run(*a): return subprocess.run(['python3', 'wt.py', *a], capture_output=True, text=True).stdout.strip()
day, amounts = sys.argv[1], sys.argv[2:]
again = '--again' in amounts; amounts = [a for a in amounts if a != '--again']
for n, a in enumerate(amounts):
    if n or again: run('toworld.cs', 'ENTER=false'); time.sleep(4)
    if 'playing' not in run('st.cs') or True: run('goday.cs', 'DAY=' + day)
    time.sleep(6); t0 = time.time()
    while time.time() - t0 < 150:
        s = run('c3st.cs')
        if 'card True' in s: run('pressbtn.cs', 'BTN=LetsGo', 'ROOT="RecipeCard"'); time.sleep(1); continue
        if 'demo True' in s: time.sleep(2); continue
        if 'running True' in s: break
        run('c3ready.cs'); time.sleep(1.5)
    run('settips.cs', 'AMT=' + a); run('setclock.cs', 'TOf=149.5f'); time.sleep(9)
    print(run('shot4.cs', 'NAME=c3end_' + a)[:120], flush=True)
    s = run('endst.cs'); hint = re.search(r'NoStarHint=([^|]*)', s); title = re.search(r'(NO STAR YET|DAY \d+ DONE!)', s)
    print('tips', a, '->', title and title[1], '|', hint and hint[1].strip(), '|', re.sub(r'\s+', ' ', s)[:230], flush=True)
