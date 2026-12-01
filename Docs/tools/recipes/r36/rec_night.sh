#!/bin/bash
# r36 (1 Dec 2026): only the chapter 1 night for the preview, Night Light owned (r36/c1_session_night.cs, r36/rec_c1_night.cs).
# Frames in Captures/rec_c1n/night; log Captures/rec_r36_log.txt. BEFORE / NIGHT = seconds served before / while recording.
cd /Users/betzthebest/Desktop/Sept/FoodTruckCafe
M="python3 Docs/tools/unity_mcp.py"; R=Docs/tools/recipes/r26; AP=Docs/tools/recipes/ap; RC=Docs/tools/recipes; P=$RC/r35; N=$RC/r36
BEFORE=${BEFORE:-9}; NIGHT=${NIGHT:-7}
LOG=Captures/rec_r36_log.txt; : > $LOG
READY() { local r i; for i in $(seq 1 40); do r=$($M exec $P/ready.cs 2>&1); case "$r" in *'"success":true'*) return 0;; esac; rm -f Docs/tools/.mcp_session; sleep 5; done; echo "NOT READY" >> $LOG; return 1; }
X() { local r; READY; r=$($M exec "$1" | grep -o '"result":"[^"]*"' | head -c 260); echo "$(basename $1): $r" >> $LOG; }
rm -f Docs/tools/.mcp_session
X $AP/stop.cs; sleep 3
X $RC/gv_Preview886.cs; sleep 1
X $AP/play.cs; sleep 12
rm -rf Captures/rec_c1n
X $N/c1_session_night.cs; sleep 12
X $R/menu_close.cs; sleep 1.5
sed -e "s/SECONDS_BEFORE/${BEFORE}f/" -e "s/SECONDS_NIGHT/${NIGHT}f/" $N/rec_c1_night.cs > /tmp/ftc-check/rec_c1_night_now.cs
X /tmp/ftc-check/rec_c1_night_now.cs
for i in $(seq 1 60); do [ -f Captures/rec_c1n/done.txt ] && break; sleep 5; done
echo "night $(ls Captures/rec_c1n/night 2>/dev/null | wc -l) | $(cat Captures/rec_c1n/done.txt 2>/dev/null)" >> $LOG
X $AP/errs_dump.cs
X $AP/stop.cs; sleep 3
X $RC/gv_Store1320.cs
echo DONE >> $LOG
