. /private/tmp/claude-501/s/505996376642/scratchpad/st38/lib.sh
[ "$1" = boot ] && BOOT
until python3 wt.py st_c1.cs DONE=11 DECOR=1 2>/dev/null | grep -q "chapter 1"; do S 4; done; S 10; START; X night12.cs STAGE=2; S 5; STEP 2
for k in 1 2 3 4 5 6; do MOMENT 6 "" 0 16 night_$k; STEP 4; done
X night12.cs STAGE=-1; echo NIGHT DONE
