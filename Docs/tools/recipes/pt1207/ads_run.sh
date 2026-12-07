#!/bin/bash
# pt1207 (7 Dec 2026): the between-days ad rules on the real Map: day 4 first visit, the first day after opening the app,
# day 3, a replay of day 1. Prints one line per case. Needs the editor open (it starts and stops Play itself).
cd /Users/betzthebest/Desktop/Sept/FoodTruckCafe
M="python3 Docs/tools/unity_mcp.py"; D=Docs/tools/recipes/pt1207; T=$(mktemp -d)
R() { for t in 1 2 3 4 5 6; do r=$($M exec "$1" 2>&1 | grep -o '"result":"[^"]*"'); [ -n "$r" ] && break; rm -f Docs/tools/.mcp_session; sleep 4; done; echo "$(date +%T) $r"; }
X() { sed -e "s/$2/$3/g" -e "s/$4/$5/g" $D/$1 > $T/$1; R $T/$1; }
R Docs/tools/recipes/ap/play.cs; sleep 20
for c in "3 true 3" "3 false 3" "2 false 2" "3 false 0"; do
  set -- $c
  X ads_setup.cs DONE $1 FRESHLAUNCH $2; sleep 6
  X ads_play.cs DAY $3 XX XX; sleep 2
  R Docs/tools/recipes/rv1205/adcomplete.cs; sleep 6
done
R Docs/tools/recipes/ap/stop.cs
