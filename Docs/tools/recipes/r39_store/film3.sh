DEV=iphone; . /private/tmp/claude-501/s/505996376642/scratchpad/st38/filmlib.sh
W() { python3 wt.py gp2.cs ACTION=10 SEAT=$1 | tail -1 | cut -c1-60; }
X rec38.cs SECTION=none FRAMES=0
[ "$1" = boot ] && BOOT
CLEARSEATS() { for r in $(seq 1 25); do ST=$(python3 wt.py gp2.cs ACTION=15 SEAT=0 | tail -1 | cut -c1-80); case "$ST" in *taken*) ;; *dirty*) ;; *) echo "  seats clear:$ST"; return 0;; esac
  X fresh.cs WAIT=3 >/dev/null; CLOCK 20
  for s in 0 1; do case "$ST" in *"seat$s free dirty"*) X gp2.cs ACTION=13 SEAT=$s >/dev/null;; esac
    case "$(W $s)" in "want cocoa"*) X gp2.cs ACTION=11 SEAT=$s >/dev/null; S 4; X gp2.cs ACTION=11 SEAT=$s >/dev/null;; "want milk"*) X gp2.cs ACTION=12 SEAT=$s >/dev/null; S 0.6; X gp2.cs ACTION=13 SEAT=$s >/dev/null;; esac; done; S 1.5; done; echo "  seats not clear"; }
until python3 wt.py st_c3d.cs DONE3=${DAY3:-12} 2>/dev/null | grep -q "chapter 3 day"; do S 4; done; S 8
for i in $(seq 1 60); do r=$(python3 wt.py $WT/Docs/tools/autoplay/c3pre.cs 2>&1 | tail -1); case "$r" in "P|go"*) break;; esac; S 0.7; done; echo "$r" | cut -c1-80
OK=0
for TRY in $(seq 1 8); do
  CLOCK 20; for w in $(seq 1 30); do O=$(python3 wt.py gp.cs ACTION=0 | tail -1 | cut -c1-200); case "$O" in nobody*) S 1;; *) break;; esac; done
  X fill.cs COUNT=3 >/dev/null; X fresh.cs WAIT=4 >/dev/null
  NC=$(echo "$O" | cut -d'|' -f1 | grep -o "cookie" | wc -l | tr -d ' '); echo "try $TRY: $NC cookie(s) $O"
  REC c3 820; F=12; SV=0
  for i in $(seq 1 16); do AT c3 $F || break; o=$(python3 wt.py gp.cs ACTION=1 | tail -1 | cut -c1-90); echo "  f$F $o"
    case "$o" in tray*) F=$((F+26));; cream*) F=$((F+44));; oven*) F=$((F+40));; serve*) F=$((F+50)); SV=$((SV+1)); [ $SV -ge $NC ] && break;; *) break;; esac; done
  echo "  served by $F"; WANT=none; SEAT=0
  for w in $(seq 1 60); do for s in 0 1; do Z=$(W $s); case "$Z" in "want milk"*|"want cocoa"*) WANT="$Z"; SEAT=$s;; esac; done; [ "$WANT" = none ] || break; grep -q "^recording c3" $N/rec38/state.txt 2>/dev/null || break; done
  NOW=$(cut -d' ' -f3 $N/rec38/state.txt | cut -d/ -f1); echo "  seat $SEAT: $WANT at frame $NOW"
  case "$WANT" in
    "want cocoa"*) AT c3 $((NOW+22)); X gp2.cs ACTION=11 SEAT=$SEAT >/dev/null; AT c3 $((NOW+122)); X gp2.cs ACTION=11 SEAT=$SEAT >/dev/null; AT c3 $((NOW+200)); STOPREC c3; OK=1; echo "c3 good: served by $F, bubble $NOW, given $((NOW+122))"; break;;
    *) STOPREC c3; echo "  not cocoa: dropped"; CLEARSEATS;;
  esac
done
X rec38.cs SECTION=none FRAMES=0; echo "FILM3 DONE ok $OK"
