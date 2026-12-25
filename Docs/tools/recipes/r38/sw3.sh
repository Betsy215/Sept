. ./swfn.sh
step "9 to chapter 1 within 45 s of the last ad: no ad"; ready; world; tap 1 6
step "10 app opened again, last played chapter 1 (level 1), last opened 2: chapter 1 no ad, chapter 2 no ad"; python3 wt.py gap0.cs | cut -c1-20; world; tap 2 6; endad; ready; python3 wt.py gap0.cs | cut -c1-20; python3 wt.py relaunch.cs | cut -c1-30; sleep 4; st; tap 2 6
step "11 opened again, truck's own chapter 1: no ad"; python3 wt.py relaunch.cs | cut -c1-30; sleep 4; tap 1 4
step "12 no ad loaded, switch to 2: straight in"; python3 wt.py noad.cs | cut -c1-20; world; tap 2 6
