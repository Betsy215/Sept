. /private/tmp/claude-501/s/505996376642/scratchpad/st38/lib.sh
REC() { rm -rf $N/rec38/$1; rm -f $N/rec38/stop.txt; X rec38.cs SECTION=$1 FRAMES=$2; }
AT() { python3 recwait.py $1 $2 > /dev/null; }
END() { python3 recwait.py $1; }
STOPREC() { touch $N/rec38/stop.txt; python3 recwait.py $1; rm -f $N/rec38/stop.txt; }
PLAYSTEPS() { F=$2; while [ $F -lt $3 ]; do AT $1 $F || break; r=$(python3 wt.py $RC/r26/step_dish.cs | tail -1 | cut -c1-50); echo "  f$F $r"; F=$((F + $4)); done; }
