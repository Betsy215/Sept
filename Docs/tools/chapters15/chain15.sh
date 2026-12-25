#!/bin/bash
# chain15.sh <A|B> <instance> <tag> <step> <trip> <think> <spoil> <bakemode>
cd /private/tmp/claude-501/s/505996376642/scratchpad/r15; X=$1; export UNITY_INSTANCE=$2; T=$3
until grep -q 'RUN COMPLETE' ${T}_c12.log || ! pgrep -f "driver_15.py $T " >/dev/null; do sleep 10; done
grep -q 'RUN COMPLETE' ${T}_c12.log || { echo "$T ch1-2 stopped early"; exit 1; }
sleep 8; python3 patch_c3.py $PWD/ftc15$X
python3 ftc15$X/Docs/tools/unity_mcp.py call execute_code '{"action":"execute","code":"UnityEditor.AssetDatabase.Refresh(); return \"refresh\";"}' > /dev/null 2>&1
sleep 100; rm -f ftc15$X/Docs/tools/.mcp_session
python3 ftc15$X/Docs/tools/unity_mcp.py call execute_code '{"action":"execute","code":"return \"line day 1: \" + Chapter3Proto.DayMoney[0] + \" compiling \" + UnityEditor.EditorApplication.isCompiling;"}' | cut -c1-200
python3 ftc15$X/Docs/tools/autoplay/driver_15c3.py $T 1.5 $4 $5 $6 $7 $8 1 15 > ${T}_c3.log 2>&1
tail -1 ${T}_c3.log
