# Chapter 3 preview recipes (1-2 December 2026)

Runtime-only mocks of chapter 3 in the editor (nothing in Assets changes). Chain them after play + `r29/c2_session.cs` + `r26/menu_close.cs`:
`ch3_table.cs` (table 1/4 shorter, cloth top y -1.25), `s_17.cs` / `s_B.cs` (room picture + P5b cloth swap; paths point into
`Store/cchapter_2026-12-01_cabin`), `ch3b_shrink.cs` + `r3_shelf.cs` (wall cubby items), `one.cs` (one customer at a time),
`center_down.cs` (that customer centred and 1.25 lower, bubble follows), `ch3_custdown.cs` (two-slot version).
Layer shots: `only_room.cs` / `only_table.cs` / `only_cust.cs` (magenta) and `only_custK.cs` / `only_custW.cs` (black / white
background for a true-alpha difference matte), `restore.cs` after each, `freeze.cs` / `unfreeze.cs` (timeScale) around a pair.
`run19.sh` / `run20.sh` are the chains used (they still point at the old scratchpad folder: change D= and the lay/ paths to
this folder before reuse). The layout board and drafts are built from these shots by
`Store/cchapter_2026-12-01_cabin/layout/build_board.py` and `proportions.py`.
The game stretches the room picture to the whole screen (1320 x 2868), not aspect-fit.
