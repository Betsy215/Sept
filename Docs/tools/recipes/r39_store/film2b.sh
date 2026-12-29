. /private/tmp/claude-501/s/505996376642/scratchpad/st38/filmlib.sh
PLAYFULL() { F=$2; k=0; while [ $F -lt $3 ]; do AT $1 $F || break; r=$(python3 wt.py $RC/r26/step_dish.cs | tail -1 | cut -c1-50); echo "  f$F $r"; k=$((k+1)); [ $((k%3)) = 0 ] && X refill.cs >/dev/null; F=$((F + $4)); done; }
READY() { for i in $(seq 1 220); do r=$(python3 wt.py moment.cs MIN=$1 WANT=$2 MAXS=1 LEFT=$3 | tail -1); case "$r" in ok*) echo "ready: $r"; return 0;; esac; case "$r" in *"open 2 think 0"*|*"open 1 think 0"*) python3 wt.py $RC/r26/step_dish.cs >/dev/null;; esac; S 0.4; done; echo "not ready: $r"; }
export DEV=iphone; BOOT
until python3 wt.py st_c2.cs DONE2=8 2>/dev/null | grep -q "chapter 2"; do S 4; done; S 10; START
STEP 3; X $RC/r26/glass_show.cs; S 1; READY 4 IceCream 45; X $RC/r26/glass_show.cs; X refill.cs; REC c2serve 260; X go.cs; PLAYFULL c2serve 4 260 12; END c2serve
X rec38.cs SECTION=none FRAMES=0; echo FILM2B DONE
