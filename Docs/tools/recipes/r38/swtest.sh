st(){ python3 wt.py swst.cs | cut -c1-330; }
step(){ echo "--- $1"; }
ready(){ for i in 1 2 3 4 5 6 7 8; do python3 wt.py readyad.cs | grep -q "ready True" && return; sleep 2; done; echo "(no ad ready)"; }
tap(){ python3 wt.py tapplace.cs CH=$1 | cut -c1-40; sleep ${2:-6}; st; }
endad(){ python3 wt.py adend.cs | cut -c1-20; sleep 2.5; st; }
world(){ python3 wt.py world.cs | cut -c1-20; sleep 1; }
ready
step "1 new game, chapter 1 the first time: no ad"; tap 1
step "2 chapter 1 again: no ad"; world; tap 1 3
step "3 chapter 1 a third time: no ad"; world; tap 1 3
