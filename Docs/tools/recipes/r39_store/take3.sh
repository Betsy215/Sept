. /private/tmp/claude-501/s/505996376642/scratchpad/st38/lib.sh
SERVE_ONE() { for i in $(seq 1 18); do X fresh.cs WAIT=4 >/dev/null; o=$(python3 wt.py gp.cs ACTION=1 | tail -1 | cut -c1-90); case "$o" in tray*) S 0.8;; cream*) S 1.5;; oven*) S 1;; serve*) S 1.6; python3 wt.py gp.cs ACTION=0 | tail -1 | grep -q "(served)" || break;; *) break;; esac; done; echo "served one: $o"; }
NEXT() { for w in $(seq 1 12); do python3 wt.py gp.cs ACTION=0 | tail -1 | grep -q nobody || break; S 1.5; done; }
[ "$1" = boot ] && BOOT
until python3 wt.py st_c3.cs DONE3=${DAY3:-8} 2>/dev/null | grep -q "chapter 3 day"; do S 4; done; S 8
for i in $(seq 1 60); do r=$(python3 wt.py $WT/Docs/tools/autoplay/c3pre.cs 2>&1 | tail -1); case "$r" in "P|go"*) break;; esac; S 0.7; done; echo "$r" | cut -c1-80
CLOCK 8; S 3; NEXT; X fill.cs COUNT=2
SERVE_ONE; S 3; CLOCK 14; NEXT; X fresh.cs WAIT=3; SERVE_ONE; S 3; CLOCK 20; NEXT; X fresh.cs WAIT=3; X fill.cs COUNT=2
X gp.cs ACTION=0
X gp.cs ACTION=1; S 1; X gp.cs ACTION=1; S 1.6; PL 4 0; S 1; PL 3 3; PL 0 1; S 1.4; PL 3 3; S 0.5; CLOCK 24; X fresh.cs WAIT=14; S 0.7; SHOT c3day_7
X gp.cs ACTION=1; S 1.6; X fresh.cs WAIT=8; S 0.7; SHOT c3day_8; X c3go.cs ACTION=2 DIR=1 ARG=0; S 3; SHOT c3kitchen_1; X c3go.cs ACTION=2 DIR=-1 ARG=0; S 2
X night.cs; S 4; X fresh.cs WAIT=6; S 0.6; SHOT c3night_a
for n in 1 2 3; do for s in 0 1; do w=$(python3 wt.py gp2.cs ACTION=10 SEAT=$s | tail -1 | cut -c1-60); echo "  seat$s: $w"; X fresh.cs WAIT=6 >/dev/null; CLOCK 30
 case "$w" in "want cocoa"*) X gp2.cs ACTION=11 SEAT=$s >/dev/null; S 1.2; X fresh.cs WAIT=6 >/dev/null; SHOT c3night_pour$n$s; S 5; X gp2.cs ACTION=11 SEAT=$s >/dev/null; S 1.6; X fresh.cs WAIT=6 >/dev/null; S 0.4; SHOT c3night_cocoa$n$s;; "want milk"*) X gp2.cs ACTION=12 SEAT=$s >/dev/null; S 0.6; X gp2.cs ACTION=13 SEAT=$s >/dev/null; S 1.5; X fresh.cs WAIT=6 >/dev/null; S 0.4; SHOT c3night_milk$n$s;; esac; done; S 2; done
SHOT c3night_z; X call execute_code '{"action":"execute","code":"Chapter3Night.ForceStage = -1f; return 1;"}' >/dev/null
X st_c3shop.cs; S 8; X $RC/r31/journal_quiet.cs; S 1; SHOT c3shop
echo TAKE3 DONE
