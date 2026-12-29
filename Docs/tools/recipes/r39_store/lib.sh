# store takes of the 2026.12.28 release: DEV = iphone or ipad
N=/private/tmp/claude-501/s/505996376642/scratchpad/st38; WT=/Users/betzthebest/Desktop/Sept/FoodTruckCafe/.claude/worktrees/recipe-flow; RC=$WT/Docs/tools/recipes; cd $N
S() { python3 -c "import time; time.sleep($1)"; }
X() { python3 wt.py "$@" 2>&1 | tail -1 | cut -c1-260; }
SHOT() { python3 wt.py shot_$DEV.cs NAME=$1 > /dev/null; echo "shot $1"; }
STEP() { for i in $(seq 1 $1); do python3 wt.py $RC/r26/step_dish.cs | tail -1 | cut -c1-60; S 0.8; done; }
GOOD() { for i in $(seq 1 50); do r=$(python3 wt.py $RC/r35/quiet_orders.cs | tail -1); case "$r" in ok*) echo "good moment"; return 0;; esac; S 0.7; done; echo "no good moment: $r"; }
START() { for c in 1 2 3; do r=$(python3 wt.py letsgo.cs | tail -1 | cut -c1-40); case "$r" in "no card"*) break;; esac; S 5; done; X $RC/r29/done.cs; S 5; }
BOOT() { X call manage_editor '{"action":"stop"}'; S 4; X setres_$DEV.cs; X open_menu.cs; X call manage_editor '{"action":"play"}'; S 12; X setres_$DEV.cs; X dt.cs ACTION=2 DAY=4 LAST= STREAK=0 PEND=0; }
CLOCK() { X c3go.cs ACTION=3 DIR=0 ARG=$1 > /dev/null; }
PL() { X pl.cs ACTION=$1 SLOT=$2 | cut -c1-120; }
MOMENT() { # MIN WANT MAXS LEFT name [prep.cs]
  for i in $(seq 1 60); do r=$(python3 wt.py moment.cs MIN=$1 WANT=$2 MAXS=$3 LEFT=$4 | tail -1); case "$r" in ok*) echo "$5: $r"; [ -n "$6" ] && { X go.cs >/dev/null; X $6; S 0.9; X call execute_code '{"action":"execute","code":"UnityEngine.Time.timeScale = 0f; return 1;"}' >/dev/null; }; SHOT $5; X go.cs >/dev/null; return 0;; esac; case "$r" in *"open 2 think 0"*|*"served 2"*|*"served 3"*) f=1;; *) f=0;; esac; [ $f = 1 ] && [ $((i%2)) = 0 ] && python3 wt.py $RC/r26/step_dish.cs >/dev/null; S 0.5; done; echo "$5: none ($r)"; X go.cs >/dev/null; }
