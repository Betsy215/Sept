#!/bin/bash
# chapter 3 day 1 (demos, tutorial, clock) and chapter 2's tutorial, each from a fresh game
cd /private/tmp/claude-501/s/505996376642/scratchpad/r38
export PYTHONUNBUFFERED=1
./boot.sh 2>&1 | tail -1; python3 wt.py grantcust.cs | cut -c1-60; python3 wt.py maxsec.cs | cut -c1-60
echo "##### CH3 DAY 1"; python3 demolines.py c3d1 24 None; python3 c3tut.py
for t in 8 75 140; do python3 wt.py setclock.cs TOf=${t}f; sleep 1.6; python3 wt.py shot4.cs NAME=clockE_$t | cut -c1-40; done
echo "##### CH2 TUTORIAL"
./boot.sh 2>&1 | tail -1; python3 wt.py grantcust.cs | cut -c1-60; python3 wt.py goday.cs DAY=12 | cut -c1-60; sleep 5; python3 tut12.py 2 natural
echo "##### WORDS AGAIN"; python3 wt.py maxsec.cs | cut -c1-60
python3 demolines.py choux 4 Choux,Cake,Coconut,Cookies,IceCreamUpgrade; sleep 3; python3 demolines.py c3d4 27 None; sleep 2; python3 demolines.py c3d5 28 None
python3 wt.py call read_console '{"action":"get","types":["error"],"count":10,"include_stacktrace":false}' | cut -c1-600
python3 wt.py call manage_editor '{"action":"stop"}' | cut -c1-60
echo DONE
