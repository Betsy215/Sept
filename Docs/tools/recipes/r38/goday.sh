#!/bin/bash
# goday.sh DAYINDEX PICTURE : back to the map, open the day, close its cards, take the picture
cd /private/tmp/claude-501/s/505996376642/scratchpad/r38
python3 wt.py toworld.cs ENTER=true >/dev/null; sleep 5; python3 wt.py noad.cs >/dev/null; python3 wt.py goday.cs DAY=$1 | cut -c1-60; sleep 9
for k in 1 2 3 4; do python3 wt.py adhide.cs | grep -v "removed 0" | cut -c1-40; python3 wt.py cardst.cs | grep -q 'card True' || break; python3 wt.py pressbtn.cs BTN=LetsGo 'ROOT="RecipeCard"' >/dev/null; sleep 1.5; done
python3 wt.py bookclose.cs >/dev/null; [ -n "$2" ] && python3 wt.py shot5.cs NAME=$2 SHOTW=${W:-1320} SHOTH=${H:-2868} | cut -c1-50
