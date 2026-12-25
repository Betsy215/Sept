# r38: filming and testing the demos (24 December 2026)

Copy the folder to the session's scratch folder with `../r37/wt.py`, `cc.py` and `recwait.py`, and change the paths at the
top of the scripts. They drive the window-less editor of the worktree (`Docs/tools/editor_nowindow.sh`).

| File | What it does |
| --- | --- |
| `boot.sh` | stop play, recompile, play, new game (tries up to four times), welcome notes read, on the game map. `RES=setres_ipad.cs` for iPad size |
| `goday.cs` | `DAY=` 0-based index: marks the days before it done and opens the day. A day once passed keeps its "done": start from `boot.sh` to see a first-time card or tutorial again |
| `rec6.cs` | the film recorder in REAL time (JPG frames with time stamps). Not `Time.captureFramerate`: the ovens and the mixer run on `KitchenClock`, real time, and came out too short. Overlay canvases are drawn last, by a camera of their own, as on a phone: put on the main camera they vanish behind the kitchen |
| `film.py NAME DAY FOODS MAXFRAMES` | films a recipe's card and demo in chapters 1 and 2, writes an mp4 |
| `film3.py NAME DAY None MAXFRAMES` | the same for chapter 3's cookies and cocoa |
| `c3tut.py`, `c3tap.cs`, `c3st.cs` | plays chapter 3's first-day tutorial by tapping what its hand points at, prints the state before and after `FreshDay` |
| `c3ready.cs`, `c3force.cs`, `c3orders.cs` | chapter 3: the kitchen's Ready; a counter order of `WANT` things; the counter bubble's numbers |
| `shot5.cs` | one picture, `NAME= SHOTW= SHOTH=` (2064 x 2752 for iPad) |
| `tut12.py 1` / `tut12.py 2 natural` | plays chapter 1's or 2's tutorial to its end card and prints every note (`tutgo.cs`, `tutstep.cs`, `tut2due.cs`); chapter 2 from a fresh `boot.sh`, then `goday.cs DAY=12` |
| `demolines.py NAME DAY FOODS` | plays one new-recipe demo and prints each banner line with its time and font size, a still at every line (`noteword.cs`) |
| `fullcheck.sh`, `check2.sh`, `check4.sh` | the whole round of 24 December: tutorials, demos, clock. Chapter 3's day 1 needs its own fresh game (a later day opened first marks it done) |
| `c3stars.py DAYINDEX TIPS...` | plays a chapter 3 day to its end once per amount of tips and prints the end card's words (first amount under one star). Do not edit any script meanwhile: the editor recompiles in the middle of the day |
| `setclock.cs`, `settips.cs`, `endst.cs` | chapter 3: the day's clock, its tips, the day-end card's words |
| `shopbook.cs`, `openbook.cs`, `closeopen.cs`, `jstate.cs` | the shop's journal: open a page, its state |
| `oldsave.cs` | a save from before customers came by day |
| `adst.cs`, `unlock.cs CH=`, `tapplace.cs`, `adend.cs`, `noad.cs`, `ch1done.cs`, `toworld.cs ENTER=` | the ad before a new chapter's first day map: the state in one line; unlock a chapter with stars; end the editor's test ad; no ad ready; chapter 1 finished; the map again (`ENTER=true` as from the shop's Next) |
| `poll.py VERSION BUILD` | waits until App Store Connect has processed a TestFlight build |
| `visuals_demos.py` | puts the fourteen films on the report's Visuals page (section 11). The films of chapters 1 and 2 then get a strip under the picture (`ffmpeg -vf "pad=iw:ih+170"`, posters too): the player's buttons covered the words on the floor |
| `rec7.cs`, `clip.sh SECTION FROM TO OUT` | 25 December: films WITH the game's own sound (`AudioRenderer`, 30 frames a second in game time; not for the kitchen's ovens, which run on real time); the mp4. `mapsheet.py SECTION STEP`: contact sheet and loudness, to see whether a sound really played |
| `c3film.py NAME`, `trays.cs` | plays a chapter 3 day for the film: orders, wiping, cocoa, refill |
| `ears.cs` | which objects listen and play in the open scene |
| `seepos.cs`, `kopen.cs`, `savepos.cs`, `legacy.cs` | table and kitchen places per chapter, and an old save's |

All fourteen in one go: a fresh `boot.sh`, the six of chapters 1 and 2 (days 1, 4, 7, 14, 17, 19), another fresh `boot.sh`, chapter 3's
eight (days 24 to 28, 30, 32, 34): about ten minutes. If a taped note is missing in a film, look at `TapedNote.Moved` first (24 December 2026).
