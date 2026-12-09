#!/bin/zsh
# chapter 3 room 10b (room 10's board wall in dark blue, half-moon window, low dark red roof) in the real editor:
# Assets/Screenshots/r10_N.png (gitignored, 1320 x 2868), N = 1 slate, 2 deeper blue. zsh run.sh
cd /Users/betzthebest/Desktop/Sept/FoodTruckCafe
R=Docs/tools/recipes; D=$R/ch3/room7; E=$R/ch3/room10; T=${TMPDIR:-/tmp}/r10; mkdir -p $T
M() { local o; for i in 1 2 3 4 5 6; do o=$(python3 Docs/tools/unity_mcp.py "$@" 2>&1 | tail -c 300); case "$o" in *"HTTP Error"*|*no_unity_session*|*refused*) rm -f Docs/tools/.mcp_session; sleep 4;; *) echo "$o"; return;; esac; done; echo "FAILED $o"; }
M exec $R/gv_Store1320.cs; sleep 1
M call manage_editor '{"action":"play"}'; sleep 8
M exec $R/r29/c2_session.cs; sleep 7
M exec $R/r26/menu_close.cs; sleep 1.5
M exec $D/../ch3_table.cs; sleep 0.5
sed 's/__K__/0/g' $D/swap_K.cs > $T/swap.cs; M exec $T/swap.cs; sleep 0.5
M exec $D/r7_shelf.cs; sleep 1
for N in 1 2; do
  sed "s/__N__/$N/g" $E/swap_bg.cs > $T/bg.cs; M exec $T/bg.cs; sleep 1; M shot r10_$N; sleep 1
done
M call manage_editor '{"action":"stop"}'
