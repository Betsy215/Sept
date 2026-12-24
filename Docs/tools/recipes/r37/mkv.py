"""Makes the recorder with a stop file (rec37c.cs from rec37b.cs) and the four filming scripts of the r37 preview:
v_c1.sh (chapter 1 night + kitchen), v_c2.sh (beach), v_map.sh (game map), v_c3.sh (chapter 3: cookie, seat, cocoa)."""
import io
T = '/Users/betzthebest/.claude/jobs/fbb0e258/tmp/'
s = io.open(T + 'rec37b.cs').read()
a = "    if (UnityEngine.Time.frameCount == last) return;\n"
assert s.count(a) == 1
s = s.replace(a, "    if (System.IO.File.Exists(root37 + \"stop.txt\")) { finish(\"\"); return; }   // stopped early: done.txt says how many frames\n" + a)
io.open(T + 'rec37c.cs', 'w').write(s)

HEAD = r'''W=/Users/betzthebest/.claude/jobs/fbb0e258/tmp/wt.py; T=/Users/betzthebest/.claude/jobs/fbb0e258/tmp
cd /Users/betzthebest/Desktop/Sept/FoodTruckCafe/.claude/worktrees/recipe-flow
RC=Docs/tools/recipes; RW=$T/recwait.py
S() { python3 -c "import time; time.sleep($1)"; }
X() { python3 $W "$@" | tail -1 | cut -c1-300; }
EXC() { grep -c "Exception:" $T/unity_wt.log; }
REC() { rm -rf $T/rec37/$1; rm -f $T/rec37/stop.txt; X $T/rec37c.cs SECTION=$1 FRAMES=$2; }
AT() { python3 $RW $1 $2 > /dev/null; }
END() { python3 $RW $1; }
STOPREC() { touch $T/rec37/stop.txt; python3 $RW $1; rm -f $T/rec37/stop.txt; }
STEP() { for i in $(seq 1 $1); do python3 $W $RC/r26/step_dish.cs | tail -1 | cut -c1-60; S 0.8; done; }
START() { for c in 1 2 3; do R=$(python3 $W $T/letsgo.cs | tail -1 | cut -c1-40); echo "  card: $R"; case "$R" in "no card"*) break;; esac; S 5; done; X $RC/r29/done.cs; S 5; }
PLAYSTEPS() {   # $1 part, $2 first frame, $3 last frame, $4 frames between taps
  F=$2
  while [ $F -lt $3 ]; do
    AT $1 $F || break
    R=$(python3 $W $RC/r26/step_dish.cs | tail -1 | cut -c1-50); echo "  f$F $R"
    F=$((F + $4))
  done
}
CLOCK() { X $T/c3go.cs ACTION=3 DIR=0 ARG=$1 > /dev/null; }
rm -f Docs/tools/.mcp_session
X call manage_editor '{"action":"stop"}'; S 5
X Docs/tools/autoplay/restore_pt.cs FILE=before_recipeflow_1218
X $T/rec37c.cs SECTION=none FRAMES=0
X $T/setres.cs
until python3 $W $T/openmenu.cs 2>/dev/null | grep -q "open scene"; do S 5; done
X call manage_editor '{"action":"play"}'; S 20
X $T/dt.cs ACTION=2 DAY=4 LAST= STREAK=0 PEND=0
'''
TAIL = r'''echo "exceptions: $(EXC)"
X $T/rec37c.cs SECTION=none FRAMES=0
X call manage_editor '{"action":"stop"}'; S 4
X Docs/tools/autoplay/restore_pt.cs FILE=before_recipeflow_1218
X $T/chk.cs
'''
C1 = r'''echo "== chapter 1 day 10: night, then the kitchen (exceptions so far $(EXC))"
until python3 $W $T/st_c1.cs DONE=9 DECOR=1 2>/dev/null | grep -q "chapter 1"; do S 4; done
S 12
START
STEP 6
X $T/night12.cs STAGE=2; S 7; STEP 2
REC c1night 360
PLAYSTEPS c1night 6 360 12
END c1night
X $T/night12.cs STAGE=0; S 5
STEP 3
REC kitchen 330
AT kitchen 24; X $RC/ap/openkitchen.cs
AT kitchen 95; X $T/c3go.cs ACTION=4 DIR=0 ARG=0
AT kitchen 150; X $T/c3go.cs ACTION=4 DIR=0 ARG=0
AT kitchen 205; X $T/c3go.cs ACTION=4 DIR=0 ARG=0
END kitchen
X $RC/closekitchen.cs; S 2
X $T/night12.cs STAGE=-1
'''
C2 = r'''echo "== chapter 2 day 9: the beach (exceptions so far $(EXC))"
until python3 $W $T/st_c2.cs DONE2=8 2>/dev/null | grep -q "chapter 2"; do S 4; done
S 12
START
STEP 8; X $RC/r26/glass_show.cs; S 1
REC c2serve 420
PLAYSTEPS c2serve 6 420 12
END c2serve
'''
C3SET = r'''until python3 $W $T/gm.cs ACTION=0 DONE=12 STARS=3 ENTER=0 CHAPTER=1 2>/dev/null | grep -q "fresh game"; do S 4; done
S 8
X $T/c3set.cs ACTION=0 DAYS=0 ARG=0; S 2
X $T/gp2.cs ACTION=16 SEAT=0
X $T/gp2.cs ACTION=18 SEAT=0
X $T/buytable.cs
'''
MAP = C3SET + r'''echo "== game map with all chapters played, a tap on chapter 1 (exceptions so far $(EXC))"
X $T/st_map.cs D3=10 ENTER=0; S 9; X $T/hidetest.cs; S 2
REC map 200
AT map 55; X $T/gm.cs ACTION=2 DONE=0 STARS=0 ENTER=0 CHAPTER=1
X $T/hidetest.cs
AT map 85; X $T/hidetest.cs
AT map 110; X $T/hidetest.cs
AT map 140; X $T/hidetest.cs
END map
'''
C3 = C3SET + r'''DAY() {   # $1 = days done before it
  X $T/c3set.cs ACTION=1 DAYS=$1 ARG=0; S 7
  for w in 1 2 3 4 5 6; do R=$(python3 $W $T/c3set.cs ACTION=2 DAYS=0 ARG=0 | tail -1 | cut -c1-60); echo "  $R"; case "$R" in "play pressed"*) break;; esac; S 3; done
  S 7
  for c in 1 2 3; do R=$(python3 $W $T/letsgo.cs | tail -1 | cut -c1-40); echo "  card: $R"; case "$R" in "no card"*) break;; esac; S 6; done
  X $T/tut.cs ACTION=2; S 4
  X $T/c3go.cs ACTION=0 DIR=0 ARG=0
}
WAITGUEST() { for w in $(seq 1 30); do O=$(python3 $W $T/gp.cs ACTION=0 | tail -1 | cut -c1-160); case "$O" in nobody*) S 1;; *) echo "  $O"; return 0;; esac; done; return 1; }
SEATWANT() { python3 $W $T/gp2.cs ACTION=10 SEAT=$1 | tail -1 | cut -c1-60; }
CLEARSEATS() {   # unfilmed: give every seated guest their drink, wait until they leave, clean the tables
  for r in 1 2 3 4 5 6 7 8 9 10 11 12 13 14 15 16 17 18 19 20 21 22 23 24 25; do
    ST=$(python3 $W $T/gp2.cs ACTION=15 SEAT=0 | tail -1 | cut -c1-80)
    case "$ST" in *taken*) ;; *dirty*) ;; *) echo "  seats clear:$ST"; return 0;; esac
    for s in 0 1; do
      case "$ST" in *"seat$s free dirty"*) X $T/gp2.cs ACTION=13 SEAT=$s > /dev/null;; esac
      WANT=$(SEATWANT $s)
      case "$WANT" in
        "want cocoa"*) X $T/gp2.cs ACTION=11 SEAT=$s > /dev/null; S 4; X $T/gp2.cs ACTION=11 SEAT=$s > /dev/null;;
        "want milk"*) X $T/gp2.cs ACTION=12 SEAT=$s > /dev/null; S 0.6; X $T/gp2.cs ACTION=13 SEAT=$s > /dev/null;;
      esac
    done
    S 1.5
  done
  echo "  seats not clear:$ST"; return 1
}
echo "== chapter 3 day 9: a cookie decorated and served, the customer sits and has a cocoa (exceptions so far $(EXC))"
DAY 8
X $T/buytable.cs
X $T/fill.cs COUNT=3
OK=0
for TRY in 1 2 3 4 5 6; do
  CLOCK 20
  WAITGUEST || { echo "no guest"; break; }
  O=$(python3 $W $T/gp.cs ACTION=0 | tail -1 | cut -c1-200)
  N=$(echo "$O" | cut -d'|' -f1 | grep -o "cookie" | wc -l | tr -d ' ')
  echo "try $TRY: $N cookie(s)"
  X $T/fill.cs COUNT=3 > /dev/null
  REC c3 600
  F=12; SERVED=0
  for i in 1 2 3 4 5 6 7 8 9 10 11 12 13 14 15 16; do
    AT c3 $F || break
    OUT=$(python3 $W $T/gp.cs ACTION=1 | tail -1 | cut -c1-90); echo "  f$F $OUT"
    case "$OUT" in
      tray*) F=$((F + 26));;
      cream*) F=$((F + 44));;
      oven*) F=$((F + 40));;
      serve*) F=$((F + 50)); SERVED=$((SERVED + 1)); [ $SERVED -ge $N ] && break;;
      *) break;;
    esac
  done
  SF=$F; echo "  served by frame $SF"
  # the guest walks to a seat, sits, and after a moment wants a drink
  WANT=none; SEAT=0
  for w in $(seq 1 60); do
    for s in 0 1; do Wn=$(SEATWANT $s); case "$Wn" in "want milk"*|"want cocoa"*) WANT="$Wn"; SEAT=$s;; esac; done
    case "$WANT" in none) ;; *) break;; esac
    grep -q "^recording c3" $T/rec37/state.txt 2>/dev/null || break
  done
  NOW=$(cut -d' ' -f3 $T/rec37/state.txt | cut -d/ -f1); echo "  seat $SEAT: $WANT at frame $NOW"
  case "$WANT" in
    "want cocoa"*)
      AT c3 $((NOW + 22)); X $T/gp2.cs ACTION=11 SEAT=$SEAT > /dev/null; echo "  station tapped at $((NOW + 22))"
      AT c3 $((NOW + 22 + 100)); X $T/gp2.cs ACTION=11 SEAT=$SEAT > /dev/null; echo "  cocoa given at $((NOW + 122))"
      AT c3 $((NOW + 122 + 75)); STOPREC c3; OK=1; echo "c3 take good: served by $SF, bubble $NOW, station $((NOW + 22)), given $((NOW + 122))"; break;;
    *) STOPREC c3; echo "  not cocoa: take dropped"; CLEARSEATS;;
  esac
done
echo "c3 ok $OK"
'''
for name, body in (('v_c1.sh', C1), ('v_c2.sh', C2), ('v_map.sh', MAP), ('v_c3.sh', C3)):
    io.open(T + name, 'w').write(HEAD + body + TAIL)
print('written')
