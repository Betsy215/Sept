#!/bin/bash
# Art review captures of 2 December 2026 (release 2026.11.30 build 4): the screens the play test's driver does not take.
# SIZES="Store1320 iPad" (default both). Names cap_<P>_<nn>_<scene>.png in Assets/Screenshots; log Captures/cap_pt1202_log.txt
cd /Users/betzthebest/Desktop/Sept/FoodTruckCafe
M="python3 Docs/tools/unity_mcp.py"; AP=Docs/tools/recipes/ap; RC=Docs/tools/recipes; C=Docs/tools/autoplay/cap_pt
LOG=Captures/cap_pt1202_log.txt; mkdir -p Captures; : > $LOG
READY() { local r i; for i in $(seq 1 60); do r=$($M exec $RC/r35/ready.cs 2>&1); case "$r" in *'"success":true'*) return 0;; esac; rm -f Docs/tools/.mcp_session; sleep 5; done; echo "NOT READY" >> $LOG; return 1; }
S() { READY; rm -f Assets/Screenshots/$1.png; $M shot "$1" > /dev/null; sleep 1.5; echo "shot $1" >> $LOG; }
X() { local r; READY; r=$($M exec "$1" | grep -o '"result":"[^"]*"' | head -c 240); echo "$(basename $1): $r" >> $LOG; }
XS() { local f=/tmp/ap/cap_tmp.cs; sed "s/$2/$3/g" "$1" > $f; X $f; }
STEP() { READY; for i in $(seq 1 $1); do $M exec $C/step.cs > /dev/null; sleep 0.5; done; }
ENDDAY() { X $AP/clock_end.cs; for i in $(seq 1 60); do r=$($M exec $C/step.cs | grep -o '"result":"[^"]*"'); case "$r" in *S\|done*) break;; esac; sleep 0.5; done; sleep 2.5; }
rm -f Docs/tools/.mcp_session; mkdir -p /tmp/ap
for SIZE in ${SIZES:-Store1320 iPad}; do
  P=iph; [ $SIZE = iPad ] && P=ipad
  if [ -n "$KEEP_PLAY" ] && [ $SIZE = Store1320 ]; then
    X $RC/tomenu.cs; sleep 8     # already playing at 1320 x 2868 (a Play costs a long domain reload in this editor)
  else
    X $AP/stop.cs; sleep 3
    X $RC/gv_$SIZE.cs; sleep 1
    X $AP/play.cs; sleep 15
  fi
  READY; sleep 6; S cap_${P}_01_mainmenu
  X $C/settings.cs; sleep 1.5; S cap_${P}_02_settings
  # chapter 1 day 1: morning, serving, night, pause
  X $C/c1_morning.cs; sleep 10
  X $RC/r29/done.cs; sleep 4; S cap_${P}_03_c1d1_morning
  STEP 10; S cap_${P}_04_c1d1_serving
  X $RC/ff_night.cs; STEP 8; sleep 2; S cap_${P}_05_c1d1_night
  XS $C/pause.cs MODE on; sleep 1; S cap_${P}_06_pause
  XS $C/pause.cs MODE off; sleep 1
  ENDDAY; S cap_${P}_07_c1_dayend
  # chapter 1 day 7 with the bought things: arranging, menu book, kitchen (arrange and play), shop, book, map
  X $RC/r35/c1_session.cs; sleep 12
  S cap_${P}_08_c1_arrange
  X $AP/menu_open.cs; sleep 2; S cap_${P}_09_menubook
  X $RC/r26/menu_close.cs; sleep 1.5
  X $AP/openkitchen.cs; sleep 4; S cap_${P}_10_c1_kitchen_arrange
  X $RC/closekitchen.cs; sleep 2
  X $RC/r29/done.cs; sleep 4; STEP 12
  X $AP/openkitchen.cs; sleep 4; S cap_${P}_11_c1_kitchen_day
  X $RC/closekitchen.cs; sleep 2
  ENDDAY; S cap_${P}_12_c1_dayend_journal
  X $RC/r31/journal_quiet.cs; X $AP/toshop.cs; sleep 7; X $RC/r31/journal_quiet.cs; sleep 1; S cap_${P}_13_shop_coins
  XS $AP/popup_n.cs INDEX 3; sleep 2; S cap_${P}_14_shop_popup
  X $AP/popup_cancel.cs; sleep 1.5
  XS Docs/tools/autoplay/starbuy_pt.cs MODE look; sleep 2; S cap_${P}_15_shop_stars
  X $RC/r31/book_open.cs; sleep 2.5; S cap_${P}_16_book_journal
  X $RC/r31/book_next.cs; sleep 2.5; S cap_${P}_17_book_page2
  X $AP/tomap.cs; sleep 8; X $RC/r33/map_cancel.cs; sleep 1.5; S cap_${P}_18_map_c1
  # chapter 2 with everything: arranging, kitchen, ice cream, night, map
  X $RC/r35/c2_session.cs; sleep 12
  X $RC/r26/menu_close.cs; sleep 1.5
  S cap_${P}_19_c2_arrange
  X $AP/openkitchen.cs; sleep 4; S cap_${P}_20_c2_kitchen_arrange
  X $RC/closekitchen.cs; sleep 2
  X $RC/r29/done.cs; sleep 4; STEP 16; S cap_${P}_21_c2_icecream_day
  X $AP/openkitchen.cs; sleep 4; S cap_${P}_22_c2_kitchen_day
  X $RC/closekitchen.cs; sleep 2
  X $RC/ff_night.cs; STEP 10; sleep 2; S cap_${P}_23_c2_night
  ENDDAY; S cap_${P}_24_c2_dayend
  X $RC/r31/journal_quiet.cs; X $AP/toshop.cs; sleep 7; X $RC/r31/journal_quiet.cs; sleep 1; S cap_${P}_25_c2_shop
  X $AP/tomap.cs; sleep 8; X $RC/r33/map_cancel.cs; sleep 1.5; S cap_${P}_26_map_c2
done
X $AP/stop.cs; sleep 3
X $RC/gv_Store1320.cs
echo DONE >> $LOG
