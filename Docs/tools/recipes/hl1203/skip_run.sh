#!/bin/bash
L=/private/tmp/claude-501/-Users-betzthebest-Desktop-Sept/c05bd4d2-0273-4302-9b33-b11067dce214/scratchpad/editor.lock
for i in $(seq 1 60); do mkdir "$L" 2>/dev/null && break; sleep 5; done
cd /Users/betzthebest/Desktop/Sept/FoodTruckCafe; D=Docs/tools/recipes/hl1203; M="python3 Docs/tools/unity_mcp.py"
trap '$M exec Docs/tools/recipes/ap/stop.cs >/dev/null 2>&1; rmdir "$L"' EXIT
X() { for t in 1 2 3 4 5 6; do r=$($M exec "$1" 2>&1 | head -c 600); case "$r" in *no_unity_session*|*'"data":null'*) sleep 3;; *) break;; esac; done; echo "$(date +%T) $(basename $1): $(echo $r | grep -o '"result":"[^"]*"\|error[^}]*' | head -c 300)"; }
rm -f Docs/tools/.mcp_session
X Docs/tools/recipes/ap/stop.cs; sleep 3; X Docs/tools/recipes/ap/play.cs; sleep 12
X $D/d3_session.cs; sleep 8; X $D/skip_probe.cs
X Docs/tools/recipes/r29/done.cs; sleep 6; X $D/skip_probe.cs; X $D/state.cs
X $D/skip_press.cs; sleep 2; X $D/skip_probe.cs; X $D/state.cs
X Docs/tools/recipes/ap/stop.cs
