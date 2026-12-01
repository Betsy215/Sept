#!/bin/bash
# Preview footage for release 2026.11.30 (30 November 2026). The owner's asks: "show the upgrades to kitchen (decorations)",
# "in video, show kitchen arrangement with choux items there and at least one new deco set with new labels. and i want to
# see moving thing around", "in video i want to see the day banner shows up for a short period of time".
#   rec_c1   chapter 1 day, started by the recorder so the day board is in it (r35/rec_c1_open.cs: open, serve, candy, kitchen, night)
#   rec_karr the kitchen while arranging: choux things, rug and rail set NEW, a piece moved (r35/rec_karrange.cs; PIECE TOU TOV below)
#   rec_c2   chapter 2 day (r26/rec_c2.cs, r35 session)
#   rec_book2 the book in the shop (r31/rec_book2.cs)
# 886 x 1920, main editor. The r31 footage is kept as Captures/r31_rec_*. PARTS="c1 karr c2 book" (default all).
cd /Users/betzthebest/Desktop/Sept/FoodTruckCafe
M="python3 Docs/tools/unity_mcp.py"; R=Docs/tools/recipes/r26; AP=Docs/tools/recipes/ap; RC=Docs/tools/recipes; Q=$RC/r31; P=$RC/r35
PIECE=${PIECE:-mixer}; TOU=${TOU:-0.62}; TOV=${TOV:-0.2906}
PARTS=${PARTS:-c1 karr c2 book}
LOG=Captures/rec_r35_log.txt; : > $LOG
READY() { local r i; for i in $(seq 1 40); do r=$($M exec $P/ready.cs 2>&1); case "$r" in *'"success":true'*) return 0;; esac; rm -f Docs/tools/.mcp_session; sleep 5; done; echo "NOT READY" >> $LOG; return 1; }
X() { local r; READY; r=$($M exec "$1" | grep -o '"result":"[^"]*"' | head -c 260); echo "$(basename $1): $r" >> $LOG; }
has() { case " $PARTS " in *" $1 "*) return 0;; esac; return 1; }
rm -f Docs/tools/.mcp_session
for d in rec_c1 rec_c2 rec_book2; do [ -d Captures/$d ] && [ ! -d Captures/r31_$d ] && mv Captures/$d Captures/r31_$d; done
X $AP/stop.cs; sleep 3
X $RC/gv_Preview886.cs; sleep 1
X $AP/play.cs; sleep 12
if has c1; then
  rm -rf Captures/rec_c1
  X $P/c1_session.cs; sleep 12
  X $R/menu_close.cs; sleep 1.5
  X $P/rec_c1_open.cs
  for i in $(seq 1 80); do [ -f Captures/rec_c1/done.txt ] && break; sleep 5; done
  for s in open serve candy kitchen night; do echo "c1 $s $(ls Captures/rec_c1/$s 2>/dev/null | wc -l)" >> $LOG; done
fi
if has karr; then
  rm -rf Captures/rec_karr
  X $P/c1_session_newdecor.cs; sleep 12
  X $R/menu_close.cs; sleep 1.5
  sed "s/NAME/$PIECE/g; s/TOU/${TOU}f/g; s/TOV/${TOV}f/g" $P/rec_karrange.cs > Captures/rec_karrange_now.cs
  X Captures/rec_karrange_now.cs
  for i in $(seq 1 60); do [ -f Captures/rec_karr/done.txt ] && break; sleep 4; done
  echo "karr $(cat Captures/rec_karr/done.txt 2>/dev/null)" >> $LOG
fi
if has c2; then
  rm -rf Captures/rec_c2
  X $P/c2_session.cs; sleep 12
  X $RC/r29/done.cs; sleep 6
  X $R/rec_c2.cs
  for i in $(seq 1 140); do [ -f Captures/rec_c2/done.txt ] && break; sleep 5; done
  for s in serve waffle candy kitchen night; do echo "c2 $s $(ls Captures/rec_c2/$s 2>/dev/null | wc -l)" >> $LOG; done
fi
if has book; then
  rm -rf Captures/rec_book2
  X $P/c1_session.cs; sleep 12
  X $Q/journal_set.cs
  X $RC/r29/done.cs; sleep 6
  X $AP/clock_end.cs; READY; for i in $(seq 1 16); do $M exec $R/step_dish.cs > /dev/null; sleep 0.8; done; sleep 2
  X $Q/journal_quiet.cs; X $AP/toshop.cs; sleep 7; X $Q/journal_quiet.cs; sleep 2
  X $Q/rec_book2.cs
  for i in $(seq 1 40); do [ -f Captures/rec_book2/done.txt ] && break; sleep 3; done
  echo "book $(cat Captures/rec_book2/done.txt 2>/dev/null)" >> $LOG
fi
X $AP/errs_dump.cs
X $AP/stop.cs; sleep 3
X $RC/gv_Store1320.cs
echo DONE >> $LOG
