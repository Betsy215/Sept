#!/bin/bash
# pt1207 (7 Dec 2026): chapter 1 day 2 on arrival, untouched, then after the menu book is closed and the arranging lesson ran
cd /Users/betzthebest/Desktop/Sept/FoodTruckCafe
M="python3 Docs/tools/unity_mcp.py"; D=Docs/tools/recipes/pt1207; T=$(mktemp -d)
R() { for t in 1 2 3 4 5 6; do r=$($M exec "$1" 2>&1 | grep -o '"result":"[^"]*"'); [ -n "$r" ] && break; rm -f Docs/tools/.mcp_session; sleep 4; done; echo "$(date +%T) $r"; }
L() { sed -e "s/CLOSEBOOK/$1/g" $D/day2_look.cs > $T/l.cs; R $T/l.cs; }
R Docs/tools/recipes/ap/play.cs; sleep 20
R $D/day2_setup.cs; sleep 8
L false; $M shot pt1207_day2_arrival >/dev/null; sleep 2
L true; sleep 1; L false; sleep 4; L false; sleep 6; L false; $M shot pt1207_day2_after_lesson >/dev/null; sleep 2
