#!/bin/zsh
# chapter 3 room 7 with every cloth design, real editor render: Assets/Screenshots/r7_K.png (gitignored) (1320 x 2868). zsh run.sh [K ...]
cd /Users/betzthebest/Desktop/Sept/FoodTruckCafe
R=Docs/tools/recipes; D=$R/ch3/room7; T=${TMPDIR:-/tmp}/r7; mkdir -p $T
M() { local o; for i in 1 2 3 4 5 6; do o=$(python3 Docs/tools/unity_mcp.py "$@" 2>&1 | tail -c 300); case "$o" in *"HTTP Error"*|*no_unity_session*|*refused*) rm -f Docs/tools/.mcp_session; sleep 4;; *) echo "$o"; return;; esac; done; echo "FAILED $o"; }
M exec $R/gv_Store1320.cs; sleep 1
M call manage_editor '{"action":"play"}'; sleep 8
M exec $R/r29/c2_session.cs; sleep 7
M exec $R/r26/menu_close.cs; sleep 1.5
M exec $D/../ch3_table.cs; sleep 0.5
sed 's/__K__/0/g' $D/swap_K.cs > $T/swap.cs; M exec $T/swap.cs; sleep 0.5
M exec $D/r7_shelf.cs; sleep 1
if (( $# )); then KS=("$@"); else KS=(0 1 2 3 4 5 6 7 8); fi
for K in $KS; do
  sed "s/__K__/$K/g" $D/swap_K.cs > $T/swap.cs; M exec $T/swap.cs; sleep 1; M shot r7_$K; sleep 1
done
M call manage_editor '{"action":"stop"}'
