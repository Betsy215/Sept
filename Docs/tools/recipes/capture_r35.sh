#!/bin/bash
# Store captures for release 2026.11.30 (30 November 2026, owner: "let's get release screenshots and videos ready, i want to show the
# upgrades to kitchen (decorations) in them"): capture_r33.sh with r35 names and the r35 sessions (c1: decoration cards for sale in the
# shop; c2: all four decoration sets in the kitchen).
# the six store scenes of the r29 set on the iPhone 6.9-inch (1320 x 2868) and the iPad 13-inch (2064 x 2752), r29 sessions
# (yoga lady hired, no arranging hint), r31/journal_quiet.cs before each shop so no journal page covers it.
# Names r35_* and ipad35_* in Assets/Screenshots. Log: Captures/r35_log.txt
cd /Users/betzthebest/Desktop/Sept/FoodTruckCafe
M="python3 Docs/tools/unity_mcp.py"; AP=Docs/tools/recipes/ap; RC=Docs/tools/recipes; R=Docs/tools/recipes/r26; Q=Docs/tools/recipes/r31/journal_quiet.cs
LOG=Captures/r35_log.txt; mkdir -p Captures; : > $LOG
# r35: the bridge does not answer for a minute or two after Play (and sometimes after a scene change). READY waits with a
# harmless call until it answers; the real calls are then made once (a retried call could run twice).
READY() { local r i; for i in $(seq 1 40); do r=$($M exec $RC/r35/ready.cs 2>&1); case "$r" in *'"success":true'*) return 0;; esac; rm -f Docs/tools/.mcp_session; sleep 5; done; echo "NOT READY" >> $LOG; return 1; }
S() { READY; $M shot "$1" > /dev/null; sleep 1.5; echo "shot $1" >> $LOG; }
X() { local r; READY; r=$($M exec "$1" | grep -o '"result":"[^"]*"' | head -c 200); echo "$(basename $1): $r" >> $LOG; }
STEP() { READY; for i in $(seq 1 $1); do $M exec $R/step_dish.cs > /dev/null; sleep 0.8; done; }
rm -f Docs/tools/.mcp_session
[ -z "$SCENES" ] && [ -z "$SIZES" ] && rm -f Assets/Screenshots/r35_* Assets/Screenshots/ipad35_*
# GOOD: the day picture waits for a moment with no thinking bubble and two orders open (the first try caught "...")
GOOD() { local r i; for i in $(seq 1 60); do r=$($M exec $RC/r35/quiet_orders.cs | grep -o '"result":"[^"]*"'); case "$r" in *'"ok '*) echo "good moment: $r" >> $LOG; return 0;; esac; sleep 0.7; done; echo "no good moment: $r" >> $LOG; }
# SIZES="Store1320" or "iPad" runs one size; SCENES=16 retakes only the day picture (1) and the map (6); SCENES=1 only the day picture
for SIZE in ${SIZES:-Store1320 iPad}; do
  P=r35; [ $SIZE = iPad ] && P=ipad35
  X $AP/stop.cs; sleep 3
  X $RC/gv_$SIZE.cs; sleep 1
  X $AP/play.cs; sleep 12
  X $RC/r35/c1_session.cs; sleep 12
  X $RC/r31/journal_set.cs
  X $RC/r29/done.cs; sleep 5
  STEP 6; GOOD; rm -f Assets/Screenshots/${P}_1_c1_day.png; S ${P}_1_c1_day
  [ "$SCENES" = "1" ] && continue
  if [ "$SCENES" != "16" ]; then
  X $AP/clock_end.cs; STEP 16; sleep 2; S ${P}_x_c1_finish
  X $Q; X $AP/toshop.cs; sleep 6; X $Q; sleep 1; S ${P}_5_c1_shop
  X $RC/r31/book_open.cs; sleep 2.5; S ${P}_7_journal_a
  X $RC/r31/book_next.cs; sleep 2.5; S ${P}_7_journal_b
  X $RC/r31/book_next.cs; sleep 2.5; S ${P}_7_journal_c
  X $RC/r31/book_next.cs; sleep 2.5; S ${P}_7_journal_d
  fi
  X $RC/r35/c2_session.cs; sleep 12
  if [ "$SCENES" != "16" ]; then
  X $AP/menu_open.cs; sleep 2; S ${P}_3_c2_menu
  X $R/menu_close.cs; sleep 1
  fi
  X $RC/r29/done.cs; sleep 5
  if [ "$SCENES" != "16" ]; then
  STEP 12; X $R/glass_show.cs; sleep 1; S ${P}_2_c2_glass
  X $AP/openkitchen.cs; sleep 4; S ${P}_4_c2_kitchen
  X $RC/closekitchen.cs; sleep 2
  fi
  X $AP/clock_end.cs; STEP 18; sleep 2
  X $Q; X $AP/toshop.cs; sleep 6; X $Q; sleep 1
  X $AP/tomap.cs; sleep 7; X $RC/r33/map_cancel.cs; sleep 1.5; rm -f Assets/Screenshots/${P}_6_c2_map.png; S ${P}_6_c2_map   # the day card opens by itself now: closed for the store picture
done
X $AP/errs_dump.cs
X $AP/stop.cs; sleep 3
X $RC/gv_Store1320.cs
echo DONE >> $LOG
