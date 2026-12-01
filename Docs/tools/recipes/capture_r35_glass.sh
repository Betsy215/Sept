#!/bin/bash
# r35: retake of the beach picture (scene 2) alone, at a moment with no receipt on screen: the first iPad take had a receipt
# cut by the caption band. SIZES as in capture_r35.sh (default iPad). Log: Captures/r35_glass_log.txt
cd /Users/betzthebest/Desktop/Sept/FoodTruckCafe
M="python3 Docs/tools/unity_mcp.py"; AP=Docs/tools/recipes/ap; RC=Docs/tools/recipes; R=Docs/tools/recipes/r26
LOG=Captures/r35_glass_log.txt; : > $LOG
READY() { local r i; for i in $(seq 1 40); do r=$($M exec $RC/r35/ready.cs 2>&1); case "$r" in *'"success":true'*) return 0;; esac; rm -f Docs/tools/.mcp_session; sleep 5; done; echo "NOT READY" >> $LOG; return 1; }
S() { READY; $M shot "$1" > /dev/null; sleep 1.5; echo "shot $1" >> $LOG; }
X() { local r; READY; r=$($M exec "$1" | grep -o '"result":"[^"]*"' | head -c 200); echo "$(basename $1): $r" >> $LOG; }
STEP() { READY; for i in $(seq 1 $1); do $M exec $R/step_dish.cs > /dev/null; sleep 0.8; done; }
QUIET() { local r i; for i in $(seq 1 60); do r=$($M exec $RC/r35/no_receipt.cs | grep -o '"result":"[^"]*"'); case "$r" in *'"ok '*) echo "good moment: $r" >> $LOG; return 0;; esac; sleep 0.6; done; echo "no good moment: $r" >> $LOG; }
rm -f Docs/tools/.mcp_session
for SIZE in ${SIZES:-iPad}; do
  P=r35; [ $SIZE = iPad ] && P=ipad35
  X $AP/stop.cs; sleep 3
  X $RC/gv_$SIZE.cs; sleep 1
  X $AP/play.cs; sleep 12
  X $RC/r35/c2_session.cs; sleep 12
  X $R/menu_close.cs; sleep 1
  X $RC/r29/done.cs; sleep 5
  STEP 10; QUIET; X $R/glass_show.cs; sleep 0.8; QUIET; rm -f Assets/Screenshots/${P}_2_c2_glass.png; S ${P}_2_c2_glass
done
X $AP/stop.cs; sleep 3
X $RC/gv_Store1320.cs
echo DONE >> $LOG
