# 23 Dec 2026 night, round 11 play check: day 1's tutorial with the new plate and trash lesson (cream first, one customer to
# the end), the receipts over the person and their flight to the hen, then day 5 (default board, one mug) and day 7 with the
# extra mug and the big board bought (two cookies on the board, two on the plate, cocoa poured), day and night.
W=/Users/betzthebest/.claude/jobs/fbb0e258/tmp/wt.py; T=/Users/betzthebest/.claude/jobs/fbb0e258/tmp
cd /Users/betzthebest/Desktop/Sept/FoodTruckCafe/.claude/worktrees/recipe-flow
S() { python3 -c "import time; time.sleep($1)"; }
X() { python3 $W "$@" | tail -1 | cut -c1-420; }
SHOT() { python3 $W $T/rtshot2.cs NAME=${P}_$1 > /dev/null; echo "shot ${P}_$1"; }
PL() { X $T/pl.cs ACTION=$1 SLOT=$2; }
CLOCK() { X $T/c3go.cs ACTION=3 DIR=0 ARG=$1 > /dev/null; }
TS() { X $T/c3go.cs ACTION=6 DIR=0 ARG=$1 > /dev/null; }
BURST() { TS 0.2; S $2; for n in 1 2 3 4 5 6 7; do SHOT ${1}_$n; done; TS 1; }
EXC() { grep -c "Exception:" $T/unity_wt.log; }
SERVE_ONE() {
  X $T/gp.cs ACTION=0
  for i in 1 2 3 4 5 6 7 8 9 10 11 12 13 14 15 16 17 18; do
    OUT=$(python3 $W $T/gp.cs ACTION=1 | tail -1 | cut -c1-200); echo "  $OUT"
    case "$OUT" in
      tray*) S 0.8;;
      cream*) S 1.5;;
      oven*) S 1;;
      serve*) [ -n "$1" ] && BURST $1 6.2; S 1.6; python3 $W $T/gp.cs ACTION=0 | tail -1 | grep -q "(served)" || break;;
      *) break;;
    esac
  done
}
SEAT_FLOW() {
  for w in 1 2 3 4 5 6; do WANT=$(python3 $W $T/gp2.cs ACTION=10 SEAT=0 | tail -1 | cut -c1-80); case "$WANT" in "want milk"*|"want cocoa"*) break;; esac; S 1; done
  echo "  seat: $WANT"
  case "$WANT" in
    "want cocoa"*) X $T/gp2.cs ACTION=11 SEAT=0 > /dev/null; S 0.9; [ -n "$1" ] && SHOT ${1}_pour; S 5.5; X $T/gp2.cs ACTION=11 SEAT=0 > /dev/null; S 1.5;;
    "want milk"*) X $T/gp2.cs ACTION=12 SEAT=0 > /dev/null; S 0.6; X $T/gp2.cs ACTION=13 SEAT=0 > /dev/null; S 1.5;;
  esac
  for w in 1 2 3 4 5 6 7 8 9 10 11 12 13 14 15 16; do ST=$(python3 $W $T/gp2.cs ACTION=15 SEAT=0 | tail -1 | cut -c1-80); case "$ST" in *"seat0 free dirty"*) break;; esac; S 1; done
  X $T/gp2.cs ACTION=13 SEAT=0 > /dev/null
  [ -n "$1" ] && { S 2.2; BURST ${1}_tip 5.5; }
  S 1.8
}
DAY() {   # $1 = days done before it
  X $T/c3set.cs ACTION=1 DAYS=$1 ARG=0; S 7
  for w in 1 2 3 4 5 6; do R=$(python3 $W $T/c3set.cs ACTION=2 DAYS=0 ARG=0 | tail -1 | cut -c1-60); echo "  $R"; case "$R" in "play pressed"*) break;; esac; S 3; done
  S 7
  for c in 1 2 3; do R=$(python3 $W $T/letsgo.cs | tail -1 | cut -c1-40); echo "  card: $R"; case "$R" in "no card"*) break;; esac; S 6; done
  X $T/tut.cs ACTION=2; S 4
  X $T/c3go.cs ACTION=0 DIR=0 ARG=0
}
P=${P:-st}
rm -f Docs/tools/.mcp_session
X call manage_editor '{"action":"stop"}'; S 5
X Docs/tools/autoplay/restore_pt.cs FILE=before_recipeflow_1218
X $T/setres.cs
until python3 $W $T/openmenu.cs 2>/dev/null | grep -q "open scene"; do S 5; done
X call manage_editor '{"action":"play"}'; S 20
X $T/dt.cs ACTION=2 DAY=4 LAST= STREAK=0 PEND=0
until python3 $W $T/gm.cs ACTION=0 DONE=12 STARS=3 ENTER=0 CHAPTER=1 2>/dev/null | grep -q "fresh game"; do S 4; done
S 8
X $T/c3set.cs ACTION=0 DAYS=0 ARG=0; S 2
X $T/gp2.cs ACTION=16 SEAT=0
X $T/gp2.cs ACTION=18 SEAT=0
X $T/buytable.cs
echo "== maps (exceptions so far $(EXC))"
X $T/c3set.cs ACTION=1 DAYS=8 ARG=0; S 8
X $T/gm.cs ACTION=4 DONE=0 STARS=0 ENTER=0 CHAPTER=3; S 2; X $T/hidetest.cs; S 1; SHOT levelmap_c3
X $T/gm.cs ACTION=5 DONE=0 STARS=0 ENTER=0 CHAPTER=3; S 5; X $T/hidetest.cs; S 1; SHOT gamemap_a
S 3; SHOT gamemap_b
echo "== chapter 3 day 9: kitchen first (exceptions so far $(EXC))"
DAY 8
X $T/buytable.cs
CLOCK 14; S 3
X $T/c3go.cs ACTION=2 DIR=1 ARG=0; S 3; SHOT c3kitchen_1
X $T/c3go.cs ACTION=4 DIR=0 ARG=0; S 1.5; SHOT c3kitchen_2
S 2.5; SHOT c3kitchen_3
X $T/c3go.cs ACTION=5 DIR=0 ARG=0; S 1; SHOT c3kitchen_4
X $T/c3go.cs ACTION=2 DIR=-1 ARG=0; S 3
X $T/fill.cs COUNT=2
CLOCK 16
echo "== both tables, colourful cookies (exceptions so far $(EXC))"
SERVE_ONE; S 3; CLOCK 20
for w in 1 2 3 4 5 6 7 8; do python3 $W $T/gp.cs ACTION=0 | tail -1 | grep -q "nobody" || break; S 2; done
SERVE_ONE; S 3; CLOCK 24
for w in 1 2 3 4 5 6 7 8; do python3 $W $T/gp.cs ACTION=0 | tail -1 | grep -q "nobody" || break; S 2; done
X $T/gp.cs ACTION=0
# the counter customer's cookie half made, a tree beside it on the big board
X $T/gp.cs ACTION=1; S 1; X $T/gp.cs ACTION=1; S 1.6
PL 4 0; S 1; PL 3 3; PL 0 1; S 1.4; PL 3 3; S 0.5; CLOCK 26; SHOT c3day_7
X $T/gp.cs ACTION=1; S 1.6; SHOT c3day_8
echo "== night, cocoa (exceptions so far $(EXC))"
CLOCK 60
X $T/night.cs; S 4; SHOT c3night_a
for n in 1 2; do
  for s in 0 1; do
    WANT=$(python3 $W $T/gp2.cs ACTION=10 SEAT=$s | tail -1 | cut -c1-80); echo "  seat$s: $WANT"
    case "$WANT" in "want cocoa"*) X $T/gp2.cs ACTION=11 SEAT=$s > /dev/null; S 1.2; SHOT c3night_pour$n$s; S 5; X $T/gp2.cs ACTION=11 SEAT=$s > /dev/null; S 1.6; SHOT c3night_cocoa$n$s;;
      "want milk"*) X $T/gp2.cs ACTION=12 SEAT=$s > /dev/null; S 0.6; X $T/gp2.cs ACTION=13 SEAT=$s > /dev/null; S 1.5; SHOT c3night_milk$n$s;; esac
  done
  S 2
done
SHOT c3night_z
echo "exceptions: $(EXC)"
X call manage_editor '{"action":"stop"}'; S 4
X Docs/tools/autoplay/restore_pt.cs FILE=before_recipeflow_1218
X $T/chk.cs
