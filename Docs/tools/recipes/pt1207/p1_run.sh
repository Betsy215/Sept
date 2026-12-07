#!/bin/bash
# pt1207 P1 re-test (7 Dec 2026): chapter 2 day 4 with the Cake right of the ice cream station, before and after Two more
# flavours; then a beach day and a chapter 1 day are started; console errors read at the end
cd /Users/betzthebest/Desktop/Sept/FoodTruckCafe
M="python3 Docs/tools/unity_mcp.py"; D=Docs/tools/recipes/pt1207; T=$(mktemp -d)
R() { for t in 1 2 3 4 5 6; do r=$($M exec "$1" 2>&1 | grep -o '"result":"[^"]*"'); [ -n "$r" ] && break; rm -f Docs/tools/.mcp_session; sleep 4; done; echo "$(date +%T) $r"; }
$M call read_console '{"action":"clear"}' >/dev/null
R Docs/tools/recipes/ap/play.cs; sleep 25
for f in p1_before p1_after; do sed "s/FILE/$f/g" $D/p1_load.cs > $T/l.cs; R $T/l.cs; sleep 9; R $D/p1_look.cs; done
$M shot pt1207_p1_after >/dev/null
R Docs/tools/autoplay/startday.cs; sleep 12; R Docs/tools/autoplay/state.cs
R Docs/tools/recipes/ap/ch1_session.cs; sleep 9; R Docs/tools/autoplay/startday.cs; sleep 12; R Docs/tools/autoplay/state.cs
$M call read_console '{"action":"get","types":["error","warning"],"count":100,"include_stacktrace":false,"format":"plain"}' > $T/console.txt; python3 -c "
import json,sys; d=json.load(open('$T/console.txt')); e=d.get('data') or []
print('console entries', len(e)); [print('  ', (x if isinstance(x,str) else json.dumps(x))[:200]) for x in e if 'rror' in json.dumps(x) or 'xception' in json.dumps(x) or 'arn' in json.dumps(x)]" 2>&1 | head -30
