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
