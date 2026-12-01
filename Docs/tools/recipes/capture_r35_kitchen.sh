#!/bin/bash
# r35: the kitchen picture (scene 4) as the owner asked on 30 November: arranging time, the kitchen open, only the rug and the
# rail set owned, both NEW. Both sizes unless SIZES names one. Log: Captures/r35_kitchen_log.txt
cd /Users/betzthebest/Desktop/Sept/FoodTruckCafe
M="python3 Docs/tools/unity_mcp.py"; AP=Docs/tools/recipes/ap; RC=Docs/tools/recipes; R=Docs/tools/recipes/r26
LOG=Captures/r35_kitchen_log.txt; : > $LOG
READY() { local r i; for i in $(seq 1 40); do r=$($M exec $RC/r35/ready.cs 2>&1); case "$r" in *'"success":true'*) return 0;; esac; rm -f Docs/tools/.mcp_session; sleep 5; done; echo "NOT READY" >> $LOG; return 1; }
S() { READY; $M shot "$1" > /dev/null; sleep 1.5; echo "shot $1" >> $LOG; }
X() { local r; READY; r=$($M exec "$1" | grep -o '"result":"[^"]*"' | head -c 240); echo "$(basename $1): $r" >> $LOG; }
rm -f Docs/tools/.mcp_session
for SIZE in ${SIZES:-Store1320 iPad}; do
  P=r35; [ $SIZE = iPad ] && P=ipad35
  X $AP/stop.cs; sleep 3
  X $RC/gv_$SIZE.cs; sleep 1
  X $AP/play.cs; sleep 12
  X $RC/r35/c2_session_newdecor.cs; sleep 12
  X $R/menu_close.cs; sleep 1.5
  X $AP/openkitchen.cs; sleep 5
  X $RC/r35/kitchen_state.cs
  rm -f Assets/Screenshots/${P}_4_c2_kitchen.png; S ${P}_4_c2_kitchen
done
X $AP/stop.cs; sleep 3
X $RC/gv_Store1320.cs
echo DONE >> $LOG
