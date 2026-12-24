"""Compile check of the worktree's runtime scripts without Unity: python3 Docs/tools/recipes/r37/cc.py -> "ERRORS 0 rc 0".
Uses the main checkout's Library (the newest .dag response file) with the worktree's Assets."""
import glob, os, subprocess, sys
MAIN = '/Users/betzthebest/Desktop/Sept/FoodTruckCafe'
WT = MAIN + '/.claude/worktrees/recipe-flow'
OUT = '/tmp/ftc-check-wt'   # scratch output only
os.makedirs(OUT, exist_ok=True)
dags = sorted(glob.glob(MAIN + '/Library/Bee/artifacts/*.dag/Assembly-CSharp.rsp'), key=os.path.getmtime)
rsp = dags[-1]
lines = []
for l in open(rsp).read().splitlines():
    if l.startswith('"Assets/') or l.startswith('-out:') or l.startswith('-refout:'):
        continue
    l = l.replace('"Library/', '"' + MAIN + '/Library/').replace(':Library/', ':' + MAIN + '/Library/').replace('"Packages/', '"' + MAIN + '/Packages/')
    lines.append(l)
lines.append('-out:"%s/Assembly-CSharp.dll"' % OUT)
for root, d, files in os.walk(WT + '/Assets'):
    if '/Editor' in root:
        continue
    for f in files:
        if f.endswith('.cs'):
            lines.append('"%s"' % os.path.join(root, f))
open(OUT + '/main.rsp', 'w').write('\n'.join(lines))
U = '/Applications/Unity/Hub/Editor/6000.3.30f1/Unity.app/Contents/Resources/Scripting'
r = subprocess.run([U + '/NetCoreRuntime/dotnet', U + '/DotNetSdkRoslyn/csc.dll', '@' + OUT + '/main.rsp'], capture_output=True, text=True, cwd=MAIN)
errs = [l for l in (r.stdout + r.stderr).splitlines() if 'error CS' in l or 'error' in l.lower() and 'warning' not in l.lower()]
for e in errs[:40]:
    print(e.replace(WT + '/', '')[:300])
print('ERRORS', len(errs), 'rc', r.returncode)
