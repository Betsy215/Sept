#!/bin/bash
# review 5 Dec 2026: Restart with a pending ad + a Pause tap; the reloaded day must run (timeScale 1)
cd /Users/betzthebest/Desktop/Sept/FoodTruckCafe
M="python3 Docs/tools/unity_mcp.py"; rm -f Docs/tools/.mcp_session
R() { for t in 1 2 3 4 5; do r=$($M exec "$1" 2>&1 | grep -o '"result":"[^"]*"'); [ -n "$r" ] && break; sleep 3; done; echo "$(date +%T) $(basename $1) $r"; }
R Docs/tools/recipes/ap/play.cs; sleep 14
R Docs/tools/recipes/hl1203/d3_session.cs; sleep 8
R Docs/tools/recipes/r29/done.cs; sleep 15
R Docs/tools/recipes/rv1205/restart.cs
for i in 1 2 3 4 5 6; do sleep 3; R Docs/tools/recipes/rv1205/after.cs; done
R Docs/tools/recipes/r29/done.cs; sleep 6; R Docs/tools/recipes/rv1205/after.cs
R Docs/tools/recipes/ap/stop.cs
