. /private/tmp/claude-501/s/505996376642/scratchpad/st38/lib.sh
BOOT
until python3 wt.py st_c1.cs DONE=9 DECOR=1 2>/dev/null | grep -q "chapter 1"; do S 4; done; S 10; START
STEP 6; GOOD; SHOT c1day_1; STEP 3; GOOD; SHOT c1day_2
X night12.cs STAGE=2; S 6; STEP 2; GOOD; SHOT c1night_1; STEP 3; GOOD; SHOT c1night_2; STEP 2; GOOD; SHOT c1night_3; STEP 3; GOOD; SHOT c1night_4
X night12.cs STAGE=0; S 4
X $RC/ap/openkitchen.cs; S 4; SHOT c1kitchen_1; X c3go.cs ACTION=4 DIR=0 ARG=0; S 2; SHOT c1kitchen_2; S 4; SHOT c1kitchen_3
X $RC/closekitchen.cs; S 2; X night12.cs STAGE=-1
X $RC/ap/clock_end.cs; STEP 16; S 3; SHOT c1finish
X $RC/r31/journal_quiet.cs; X $RC/ap/toshop.cs; S 7; X $RC/r31/journal_quiet.cs; S 1; SHOT c1shop
X $RC/r31/book_open.cs; S 3; X booktab.cs TAB=0; S 3; SHOT journal_tab0
echo "== chapter 2"
until python3 wt.py st_c2.cs DONE2=8 2>/dev/null | grep -q "chapter 2"; do S 4; done; S 10; START
STEP 8; X $RC/r26/glass_show.cs; S 1; GOOD; SHOT c2day_1; STEP 4; GOOD; SHOT c2day_2; STEP 4; GOOD; SHOT c2day_3
X $RC/ap/openkitchen.cs; S 4; SHOT c2kitchen_1; X $RC/closekitchen.cs; S 2
X $RC/ap/clock_end.cs; STEP 18; S 3; SHOT c2finish
X $RC/r31/journal_quiet.cs; X $RC/ap/toshop.cs; S 7; X $RC/r31/journal_quiet.cs; S 1; SHOT c2shop
X call read_console '{"action":"get","types":["error"],"count":5,"include_stacktrace":false}' | cut -c1-300
echo TAKES DONE
