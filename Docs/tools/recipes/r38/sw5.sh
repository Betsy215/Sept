. ./swfn.sh
timeout 80 bash boot_fast.sh 2>&1 | tail -1
ready; step "setup"; tap 1 5; world; python3 wt.py unlock.cs CH=2 | cut -c1-40; sleep 9; ready; tap 2 7; endad; ready; python3 wt.py gap0.cs | cut -c1-20; world; tap 1 6; endad
step "13 shop's Next inside chapter 1 (day 4): no ad"; ready; python3 wt.py gap0.cs | cut -c1-20; python3 wt.py setlvl.cs | cut -c1-20; python3 wt.py toworld.cs ENTER=true | cut -c1-30; sleep 5; st
