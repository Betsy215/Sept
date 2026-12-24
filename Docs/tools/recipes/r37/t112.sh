# 23 Dec 2026 night: store picture takes for chapters 1 and 2 on the branch: chapter 1 by day and at night (lamp lit),
# kitchen with decorations (cake and choux ovens), shop, journal and its cookies page, chapter 2 beach. Shots st_*.
W=/Users/betzthebest/.claude/jobs/fbb0e258/tmp/wt.py; T=/Users/betzthebest/.claude/jobs/fbb0e258/tmp
cd /Users/betzthebest/Desktop/Sept/FoodTruckCafe/.claude/worktrees/recipe-flow
RC=Docs/tools/recipes
S() { python3 -c "import time; time.sleep($1)"; }
X() { python3 $W "$@" | tail -1 | cut -c1-300; }
SHOT() { python3 $W $T/rtshot2.cs NAME=st_$1 > /dev/null; echo "shot st_$1"; }
EXC() { grep -c "Exception:" $T/unity_wt.log; }
STEP() { for i in $(seq 1 $1); do python3 $W $RC/r26/step_dish.cs | tail -1 | cut -c1-60; S 0.8; done; }
GOOD() { for i in $(seq 1 50); do r=$(python3 $W $RC/r35/quiet_orders.cs | tail -1); case "$r" in ok*) echo "good moment: $r"; return 0;; esac; S 0.7; done; echo "no good moment: $r"; }
START() { for c in 1 2 3; do R=$(python3 $W $T/letsgo.cs | tail -1 | cut -c1-40); echo "  card: $R"; case "$R" in "no card"*) break;; esac; S 5; done; X $RC/r29/done.cs; S 5; }
rm -f Docs/tools/.mcp_session
X call manage_editor '{"action":"stop"}'; S 5
X Docs/tools/autoplay/restore_pt.cs FILE=before_recipeflow_1218
X $T/setres.cs
until python3 $W $T/openmenu.cs 2>/dev/null | grep -q "open scene"; do S 5; done
X call manage_editor '{"action":"play"}'; S 20
X $T/dt.cs ACTION=2 DAY=4 LAST= STREAK=0 PEND=0
echo "== chapter 1, day 10 (exceptions so far $(EXC))"
until python3 $W $T/st_c1.cs DONE=9 DECOR=1 2>/dev/null | grep -q "chapter 1"; do S 4; done
S 12
START
STEP 6; GOOD; SHOT c1day_1
STEP 3; GOOD; SHOT c1day_2
X $T/night12.cs STAGE=1; S 5; GOOD; SHOT c1dusk
X $T/night12.cs STAGE=2; S 6; STEP 2; GOOD; SHOT c1night_1
STEP 3; GOOD; SHOT c1night_2
STEP 2; GOOD; SHOT c1night_3
X $T/night12.cs STAGE=0; S 4
echo "== kitchen (exceptions so far $(EXC))"
X $RC/ap/openkitchen.cs; S 4; SHOT c1kitchen_1
X $T/c3go.cs ACTION=4 DIR=0 ARG=0; S 2; SHOT c1kitchen_2
S 4; SHOT c1kitchen_3
X $RC/closekitchen.cs; S 2
X $T/night12.cs STAGE=-1
echo "== day end, shop, journal (exceptions so far $(EXC))"
X $RC/ap/clock_end.cs; STEP 16; S 3; SHOT c1finish
X $RC/r31/journal_quiet.cs; X $RC/ap/toshop.cs; S 7; X $RC/r31/journal_quiet.cs; S 1; SHOT c1shop
X $RC/r31/book_open.cs; S 3; SHOT journal_a
X $T/booktab.cs TAB=1; S 3; SHOT journal_tab1
X $T/booktab.cs TAB=2; S 3; SHOT journal_tab2
X $T/booktab.cs TAB=0; S 3; SHOT journal_tab0
echo "== chapter 2, day 9 (exceptions so far $(EXC))"
until python3 $W $T/st_c2.cs DONE2=8 2>/dev/null | grep -q "chapter 2"; do S 4; done
S 12
START
STEP 10; X $RC/r26/glass_show.cs; S 1; GOOD; SHOT c2day_1
STEP 4; GOOD; SHOT c2day_2
X $RC/ap/openkitchen.cs; S 4; SHOT c2kitchen_1
X $RC/closekitchen.cs; S 2
X $RC/ap/clock_end.cs; STEP 18; S 3
X $RC/r31/journal_quiet.cs; X $RC/ap/toshop.cs; S 7; X $RC/r31/journal_quiet.cs; S 1; SHOT c2shop
X $RC/r31/book_open.cs; S 3; SHOT c2book_a
X $T/booktab.cs TAB=1; S 3; SHOT c2book_tab1
X $T/booktab.cs TAB=2; S 3; SHOT c2book_tab2
echo "exceptions: $(EXC)"
X call manage_editor '{"action":"stop"}'; S 4
X Docs/tools/autoplay/restore_pt.cs FILE=before_recipeflow_1218
X $T/chk.cs
