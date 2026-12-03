#!/bin/bash
# handle lesson on chapter 1 day 3: state probes and screenshots every ~1.5 s
L=/private/tmp/claude-501/-Users-betzthebest-Desktop-Sept/c05bd4d2-0273-4302-9b33-b11067dce214/scratchpad/editor.lock
for i in $(seq 1 60); do mkdir "$L" 2>/dev/null && break; sleep 5; done
[ -d "$L" ] || { echo "no lock"; exit 1; }
cd /Users/betzthebest/Desktop/Sept/FoodTruckCafe
D=Docs/tools/recipes/hl1203; O=/private/tmp/claude-501/-Users-betzthebest-Desktop-Sept/c05bd4d2-0273-4302-9b33-b11067dce214/scratchpad/hl
trap 'python3 Docs/tools/unity_mcp.py exec Docs/tools/recipes/ap/stop.cs >/dev/null 2>&1; mkdir -p $O; mv Assets/Screenshots/hl_*.png $O/ 2>/dev/null; rm -f Assets/Screenshots/hl_*.meta; rmdir "$L"' EXIT
M="python3 Docs/tools/unity_mcp.py"; LOG=$O.log; : > $LOG
X() { local r; for t in 1 2 3 4 5 6; do r=$($M exec "$1" 2>&1 | head -c 700); case "$r" in *no_unity_session*|*'"data":null'*) sleep 3;; *) break;; esac; done; echo "$(date +%T) $(basename $1): $(echo $r | grep -o '"result":"[^"]*"\|error[^}]*' | head -c 400)" >> $LOG; }
S() { $M shot "$1" > /dev/null 2>&1; echo "$(date +%T) shot $1" >> $LOG; }
rm -f Docs/tools/.mcp_session Assets/Screenshots/hl_*
X Docs/tools/recipes/ap/stop.cs; sleep 3; X Docs/tools/recipes/gv_Store1320.cs; X Docs/tools/recipes/ap/play.cs; sleep 12
X $D/d3_session.cs; sleep 8; S hl_00_arrange
X Docs/tools/recipes/r29/done.cs
for i in $(seq -w 1 16); do sleep 1.6; X $D/state.cs; S hl_$i; done
sleep 6; X $D/state.cs; S hl_99_after
X Docs/tools/recipes/ap/errs_dump.cs
X $D/to_shop.cs; sleep 6; X $D/shop_probe.cs; S hl_shop
X Docs/tools/recipes/ap/stop.cs
echo done >> $LOG
