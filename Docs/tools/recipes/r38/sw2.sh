. ./swfn.sh
step "4 unlock chapter 2, open it the first time: ad"; world; python3 wt.py unlock.cs CH=2 | cut -c1-40; sleep 9; ready; tap 2 7; echo end; endad
step "5 chapter 2 again: no ad"; ready; python3 wt.py gap0.cs | cut -c1-20; world; tap 2 3
step "6 back to chapter 1: ad"; world; tap 1 6; echo end; endad
step "7 chapter 1 again: no ad"; ready; python3 wt.py gap0.cs | cut -c1-20; world; tap 1 3
step "8 to chapter 2, seen before: ad"; world; tap 2 6; echo end; endad
