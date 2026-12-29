DEV=iphone; . /private/tmp/claude-501/s/505996376642/scratchpad/st38/filmlib.sh
X rec38.cs SECTION=none FRAMES=0
BOOT
echo "== chapter 1"
until python3 wt.py st_c1.cs DONE=9 DECOR=1 2>/dev/null | grep -q "chapter 1"; do S 4; done; S 10; START
STEP 6; REC c1day 300; PLAYSTEPS c1day 8 300 14; END c1day
X night12.cs STAGE=2; S 7; STEP 2; REC c1night 360; PLAYSTEPS c1night 6 360 12; END c1night
X night12.cs STAGE=-1; X $RC/ap/clock_end.cs; STEP 16; S 3
X $RC/r31/journal_quiet.cs; X $RC/ap/toshop.cs; S 7; X $RC/r31/journal_quiet.cs; S 1
echo "== journal"
REC book 200; AT book 14; X $RC/r31/book_open.cs; AT book 60; X booktab.cs TAB=0; AT book 105; X bookbtn.cs BTN=PrevPage; AT book 150; X bookbtn.cs BTN=PrevPage; END book
echo "== chapter 2"
until python3 wt.py st_c2.cs DONE2=8 2>/dev/null | grep -q "chapter 2"; do S 4; done; S 10; START
STEP 8; X $RC/r26/glass_show.cs; S 1; REC c2serve 420; PLAYSTEPS c2serve 6 420 12; END c2serve
X rec38.cs SECTION=none FRAMES=0
echo FILM12 DONE
