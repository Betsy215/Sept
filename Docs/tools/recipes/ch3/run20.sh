#!/bin/bash
# one customer at a time: chapter 2 reference (as the tutorial), chapter 3 centred and 1.25 lower; customer layer on black/white
L=/private/tmp/claude-501/-Users-betzthebest-Desktop-Sept/c05bd4d2-0273-4302-9b33-b11067dce214/scratchpad/editor.lock
D=/private/tmp/claude-501/-Users-betzthebest-Desktop-Sept/c05bd4d2-0273-4302-9b33-b11067dce214/scratchpad/cabin
for i in $(seq 1 120); do mkdir "$L" 2>/dev/null && break; sleep 5; done
[ -d "$L" ] || { echo "no lock"; exit 1; }
cd /Users/betzthebest/Desktop/Sept/FoodTruckCafe
trap 'python3 Docs/tools/unity_mcp.py exec Docs/tools/recipes/ap/stop.cs >/dev/null 2>&1; mkdir -p $D/shots20; mv Assets/Screenshots/l20_*.png $D/shots20/ 2>/dev/null; rm -f Assets/Screenshots/l20_*.meta; rmdir "$L"' EXIT
M="python3 Docs/tools/unity_mcp.py"; RC=Docs/tools/recipes; AP=$RC/ap; R=$RC/r26
LOG=$D/log20.txt; : > $LOG
X() { local r; for t in 1 2 3 4 5 6; do r=$($M exec "$1" 2>&1 | head -c 900); case "$r" in *no_unity_session*|*'"data":null'*) echo "$(basename $1): retry $t" >> $LOG; sleep 3;; *) break;; esac; done; echo "$(basename $1): $r" >> $LOG; }
S() { $M shot "$1" > /dev/null 2>&1; sleep 1.5; echo "shot $1" >> $LOG; }
STEP() { for i in $(seq 1 $1); do $M exec $R/step_dish.cs > /dev/null; sleep 0.8; done; }
rm -f Docs/tools/.mcp_session; rm -f Assets/Screenshots/l20_*
X $AP/stop.cs; sleep 3; X $RC/gv_Store1320.cs; sleep 1; X $AP/play.cs; sleep 12; X $RC/r29/c2_session.cs; sleep 12; X $R/menu_close.cs; sleep 1
X $D/lay/one.cs; X $RC/r29/done.cs; sleep 9; X $D/lay/freeze.cs; X $D/lay/probe.cs; S l20_c2a; X $D/lay/unfreeze.cs
STEP 5; sleep 6; X $D/lay/freeze.cs; X $D/lay/probe.cs; S l20_c2b; X $D/lay/unfreeze.cs
X $AP/stop.cs; sleep 4; rm -f Docs/tools/.mcp_session
X $AP/play.cs; sleep 12; X $RC/r29/c2_session.cs; sleep 12; X $R/menu_close.cs; sleep 1
X $D/ch3_table.cs; sleep 0.3; X $D/s_17.cs; sleep 0.5; X $D/ch3b_shrink.cs; X $D/r3_shelf.cs; sleep 1; X $D/lay/one.cs
X $RC/r29/done.cs; sleep 9; X $D/r3_shelf.cs
for k in a b; do
  X $D/lay/freeze.cs; X $D/lay/probe.cs; S l20_${k}_up; X $D/lay/center_down.cs; sleep 0.3; S l20_${k}_full
  X $D/lay/only_custK.cs; S l20_${k}_K; X $D/lay/restore.cs; X $D/lay/only_custW.cs; S l20_${k}_W; X $D/lay/restore.cs
  X $D/lay/only_room.cs; S l20_${k}_room; X $D/lay/restore.cs; X $D/lay/unfreeze.cs
  STEP 5; sleep 6; X $D/r3_shelf.cs
done
X $AP/stop.cs; sleep 3
echo "done $(date)" >> $LOG
