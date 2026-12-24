"""Waits until App Store Connect lists a build with its state. poll.py VERSION BUILD"""
import subprocess, json, urllib.request, time, sys
T='/Users/betzthebest/Desktop/Sept/FoodTruckCafe/.claude/worktrees/recipe-flow/Docs/tools/asc_token.py'
for n in range(60):
    tok=subprocess.run([sys.executable,T],capture_output=True,text=True).stdout.strip()
    u='https://api.appstoreconnect.apple.com/v1/builds?filter[app]=6755611355&filter[version]=%s&filter[preReleaseVersion.version]=%s&fields[builds]=version,processingState,uploadedDate,expired'%(sys.argv[2],sys.argv[1])
    try:
        d=json.load(urllib.request.urlopen(urllib.request.Request(u.replace('[','%5B').replace(']','%5D'),headers={'Authorization':'Bearer '+tok}),timeout=30))['data']
        st=[b['attributes']['processingState'] for b in d]
    except Exception as e: st=['error '+type(e).__name__]
    if n%5==0 or st: print(time.strftime('%H:%M:%S'),st,flush=True)
    if 'VALID' in st or 'INVALID' in st or 'FAILED' in st: break
    time.sleep(45)
