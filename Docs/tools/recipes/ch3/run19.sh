#!/bin/bash
# chapter 3 on the styled room C3a_s17: customers not moved / moved down (bubbles follow), room without customers, table alone
L=/private/tmp/claude-501/-Users-betzthebest-Desktop-Sept/c05bd4d2-0273-4302-9b33-b11067dce214/scratchpad/editor.lock
D=/private/tmp/claude-501/-Users-betzthebest-Desktop-Sept/c05bd4d2-0273-4302-9b33-b11067dce214/scratchpad/cabin
for i in $(seq 1 120); do mkdir "$L" 2>/dev/null && break; sleep 5; done
[ -d "$L" ] || { echo "no lock"; exit 1; }
cd /Users/betzthebest/Desktop/Sept/FoodTruckCafe
trap 'python3 Docs/tools/unity_mcp.py exec Docs/tools/recipes/ap/stop.cs >/dev/null 2>&1; mkdir -p $D/shots19; mv Assets/Screenshots/l19_*.png $D/shots19/ 2>/dev/null; rm -f Assets/Screenshots/l19_*.meta; rmdir "$L"' EXIT
M="python3 Docs/tools/unity_mcp.py"; RC=Docs/tools/recipes; AP=$RC/ap; R=$RC/r26
LOG=$D/log19.txt; : > $LOG
X() { local r; for t in 1 2 3 4 5 6; do r=$($M exec "$1" 2>&1 | head -c 900); case "$r" in *no_unity_session*|*'"data":null'*) echo "$(basename $1): retry $t" >> $LOG; sleep 3;; *) break;; esac; done; echo "$(basename $1): $r" >> $LOG; }
S() { $M shot "$1" > /dev/null 2>&1; sleep 1.5; echo "shot $1" >> $LOG; }
STEP() { for i in $(seq 1 $1); do $M exec $R/step_dish.cs > /dev/null; sleep 0.8; done; }
rm -f Docs/tools/.mcp_session; rm -f Assets/Screenshots/l19_*
X $AP/stop.cs; sleep 3; X $RC/gv_Store1320.cs; sleep 1; X $AP/play.cs; sleep 12; X $RC/r29/c2_session.cs; sleep 12; X $R/menu_close.cs; sleep 1
X $D/ch3_table.cs; sleep 0.3; X $D/s_17.cs; sleep 0.5; X $D/ch3b_shrink.cs; X $D/r3_shelf.cs; sleep 1
X $RC/r29/done.cs; sleep 8; X $D/r3_shelf.cs; STEP 10; sleep 4; X $D/r3_shelf.cs
X $D/lay/freeze.cs; X $D/lay/probe.cs; S l19_up
X $D/ch3_custdown.cs; X $D/lay/bubbles_follow.cs; sleep 0.3; X $D/lay/probe.cs; S l19_down
X $D/lay/only_room.cs; sleep 0.3; S l19_room; X $D/lay/restore.cs
X $D/lay/only_table.cs; sleep 0.3; S l19_table; X $D/lay/restore.cs
X $D/lay/unfreeze.cs
X $AP/stop.cs; sleep 3
echo "done $(date)" >> $LOG
