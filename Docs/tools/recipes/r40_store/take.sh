# the shop with the new prices and the game map: DEV=iphone|ipad
. /private/tmp/claude-501/s/505996376642/scratchpad/st38/lib.sh
M=/private/tmp/claude-501/s/505996376642/scratchpad/mk49
BOOT
until python3 wt.py st_c3.cs DONE3=8 2>/dev/null | grep -q "chapter 3 day"; do S 4; done; S 8
X st_c3shop.cs; S 8; X $RC/r31/journal_quiet.cs; S 1; SHOT n_shop; S 3; SHOT n_shop2
X $M/st_map.cs D3=14; S 8; SHOT n_map1; S 2; SHOT n_map2
X gm.cs ACTION=1 DONE=0 STARS=0 ENTER=0 CHAPTER=3
echo TAKEN $DEV
