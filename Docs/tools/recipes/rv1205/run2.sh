#!/bin/bash
cd /Users/betzthebest/Desktop/Sept/FoodTruckCafe
M="python3 Docs/tools/unity_mcp.py"; rm -f Docs/tools/.mcp_session
R() { for t in 1 2 3 4 5 6; do r=$($M exec "$1" 2>&1 | grep -o '"result":"[^"]*"'); [ -n "$r" ] && break; sleep 4; done; echo "$(date +%T) $(basename $1) $r"; }
R Docs/tools/recipes/ap/stop.cs; sleep 3
R Docs/tools/recipes/ap/play.cs; sleep 15
R Docs/tools/recipes/rv1205/day5.cs; sleep 10
R Docs/tools/recipes/r29/done.cs; sleep 8
R Docs/tools/recipes/rv1205/after.cs
R Docs/tools/recipes/rv1205/restart.cs
sleep 2; R Docs/tools/recipes/rv1205/after.cs
R Docs/tools/recipes/rv1205/adcomplete.cs
sleep 8; R Docs/tools/recipes/rv1205/after.cs
R Docs/tools/recipes/r29/done.cs; sleep 6; R Docs/tools/recipes/rv1205/after.cs
R Docs/tools/recipes/ap/stop.cs
