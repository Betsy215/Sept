#!/bin/bash
# all three tutorials to the end, every demo with its lines, the shelf clock
cd /private/tmp/claude-501/s/505996376642/scratchpad/r38
./boot.sh 2>&1 | tail -1
echo "##### CH1 TUTORIAL"; python3 tut12.py 1; sleep 5
./boot.sh 2>&1 | tail -1; python3 wt.py grantcust.cs | cut -c1-60; python3 wt.py maxsec.cs | cut -c1-60
echo "##### DEMOS"
python3 demolines.py juice 1 Juice,Choux,Cake,Coconut,Cookies,IceCreamUpgrade; sleep 3
python3 demolines.py choux 4 Choux,Cake,Coconut,Cookies,IceCreamUpgrade; sleep 3
python3 demolines.py cake 7 Cake,Coconut,Cookies,IceCreamUpgrade; sleep 3
python3 demolines.py coconut 14 Coconut,Cookies,IceCreamUpgrade; sleep 3
python3 demolines.py cookies 17 Cookies,IceCreamUpgrade; sleep 3
python3 demolines.py blender 19 IceCreamUpgrade; sleep 3
for d in 25:c3d2 26:c3d3 27:c3d4 28:c3d5 30:c3d7 32:c3d9 34:c3d11; do python3 demolines.py ${d#*:} ${d%%:*} None; sleep 3; done
echo "##### CH3 DAY 1"
python3 demolines.py c3d1 24 None; python3 c3tut.py
for t in 8 75 140; do python3 wt.py setclock.cs TOf=${t}f; sleep 1.6; python3 wt.py shot4.cs NAME=clockE_$t | cut -c1-40; done
echo "##### CH2 TUTORIAL"
./boot.sh 2>&1 | tail -1; python3 wt.py grantcust.cs | cut -c1-60; python3 wt.py goday.cs DAY=12 | cut -c1-60; sleep 5; python3 tut12.py 2 natural
python3 wt.py call read_console '{"action":"get","types":["error"],"count":10,"include_stacktrace":false}' | cut -c1-600
python3 wt.py call manage_editor '{"action":"stop"}' | cut -c1-60
echo DONE
