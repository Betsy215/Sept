DEV=iphone; . /private/tmp/claude-501/s/505996376642/scratchpad/st38/filmlib.sh
PLAYFULL() { F=$2; k=0; while [ $F -lt $3 ]; do AT $1 $F || break; r=$(python3 wt.py $RC/r26/step_dish.cs | tail -1 | cut -c1-50); echo "  f$F $r"; k=$((k+1)); [ $((k%3)) = 0 ] && X refill.cs >/dev/null; F=$((F + $4)); done; }
# waits until two orders are up (nobody thinking), full plates, then lets the film start
READY() { for i in $(seq 1 60); do r=$(python3 wt.py moment.cs MIN=$1 WANT=$2 MAXS=1 LEFT=$3 | tail -1); X go.cs >/dev/null; case "$r" in ok*) echo "ready: $r"; return 0;; esac; case "$r" in *"open 2 think 0"*) [ $((i%2)) = 0 ] && python3 wt.py $RC/r26/step_dish.cs >/dev/null;; esac; S 0.5; done; echo "not ready: $r"; }
X rec38.cs SECTION=none FRAMES=0
[ "$1" = boot ] && BOOT
until python3 wt.py st_c1.cs DONE=9 DECOR=1 2>/dev/null | grep -q "chapter 1"; do S 4; done; S 10; START
STEP 3; READY 3 "" 40; REC c1day 200; PLAYFULL c1day 4 200 12; END c1day
X night12.cs STAGE=2; S 6; READY 4 "" 12; REC c1night 200; PLAYFULL c1night 4 200 12; END c1night
X night12.cs STAGE=-1
until python3 wt.py st_c2.cs DONE2=8 2>/dev/null | grep -q "chapter 2"; do S 4; done; S 10; START
STEP 3; X $RC/r26/glass_show.cs; S 1; READY 4 IceCream 45; REC c2serve 260; PLAYFULL c2serve 4 260 12; END c2serve
X rec38.cs SECTION=none FRAMES=0
echo FILM12B DONE
