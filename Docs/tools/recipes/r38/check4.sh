#!/bin/bash
# chapter 3's day 1 and chapter 2's tutorial, each from a fresh game (24 December 2026, the last round before the store build)
cd /private/tmp/claude-501/s/505996376642/scratchpad/r38
./boot.sh 2>&1 | tail -1
echo "##### CH3 DAY 1"; python3 demolines.py c3d1 24 None; python3 c3tut.py
echo "##### CH2 TUTORIAL"
./boot.sh 2>&1 | tail -1; python3 wt.py grantcust.cs | cut -c1-60; python3 wt.py goday.cs DAY=12 | cut -c1-60; sleep 5; python3 tut12.py 2 natural
python3 wt.py call read_console '{"action":"get","types":["error"],"count":10,"include_stacktrace":false}' | cut -c1-600
echo DONE
