#!/bin/bash
# stop play, recompile, start a new game on the map with the welcome read
cd /private/tmp/claude-501/s/505996376642/scratchpad/r38
python3 wt.py call manage_editor '{"action":"stop"}' | cut -c1-60; sleep 2
python3 wt.py call refresh_unity '{"mode":"force","scope":"all","compile":"request","wait_for_ready":true}' 2>&1 | cut -c1-60; sleep 50
python3 wt.py call read_console '{"action":"get","types":["error"],"count":5,"include_stacktrace":false}' | cut -c1-300
python3 wt.py open_menu.cs | cut -c1-40; python3 wt.py call manage_editor '{"action":"play"}' | cut -c1-60; sleep 6
python3 wt.py ${RES:-setres.cs} | cut -c1-50; sleep 4
for k in 1 2 3 4; do
  python3 wt.py newgame2.cs | cut -c1-80; sleep 3; python3 wt.py pressbtn.cs BTN=Yes 'ROOT="NewGameConfirm"' | cut -c1-60; sleep 5
  python3 wt.py mapst.cs | grep -q 'map world' && break
done
for i in 1 2 3 4; do python3 wt.py weltap.cs | cut -c1-60; sleep 1.3; done
python3 wt.py mapst.cs
