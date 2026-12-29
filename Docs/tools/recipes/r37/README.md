# r37: recipes of the chapter 3 release (23 December 2026)

Copies of the scratch scripts that made the store pictures, the iPad set and the preview video of 2026.12.23 (11),
all run against the WINDOW-LESS editor of the worktree (`bash Docs/tools/editor_nowindow.sh <log>`, MANUAL section 7).
**Paths inside name the scratch folder of that session** (`~/.claude/jobs/fbb0e258/tmp`): change `T=` / `root37` /
the PNG path to your own scratch folder before use. The `tNNN.sh` files call `wt.py` and other one-off recipes from
that folder; read them as the order of steps, not as ready-to-run scripts.

| File | What |
| --- | --- |
| `wt.py` | Runs a C# recipe in the worktree's editor through the bridge: `python3 wt.py file.cs [KEY=VALUE ...]`, `wt.py shot NAME`, `wt.py call TOOL JSON`. Retries after a lost session. `UNITY_INSTANCE` inside is the worktree editor's name@hash: read the current one from the bridge's instances list if it changed |
| `chk.cs` | Editor ready check: prints the saved game ("level 6 done 6 money 1200" on the test save) |
| `cc.py` | Compile check of the worktree's scripts without Unity ("ERRORS 0 rc 0") |
| `setres.cs`, `setres_ipad.cs` | Play-mode size BEFORE Play: 1320 x 2868 (phone) or 2064 x 2752 (iPad), `PlayModeWindow.SetCustomRenderingResolution`. The window-less editor's own screen is 640 x 480 |
| `rtshot2.cs`, `rtshot_ipad.cs` | A still at that size: renders the cameras and the canvases into a RenderTexture and writes NAME.png (a Game view capture does not work without a window) |
| `rec37c.cs` | The film recorder: hooks `EditorApplication.update`, `Time.captureFramerate = 30`, writes one picture per game frame (`SECTION`, `FRAMES` replaced by `wt.py`; `FRAMES=0` resets). No local functions and no lambda parameter named like an outer local: the snippet compiler rejects both. `WaitForEndOfFrame` and `ScreenCapture` need a Game view and do not work here |
| `recwait.py` | Waits for the recorder by reading its files: `recwait.py PART` (done) or `recwait.py PART FRAME` (to time a tap by the film's own clock) |
| `recsheet.py` | Contact sheet of a recorded part |
| `mkv.py`, `mkv2.py` | Wrote the filming scripts of each part (chapter 3 day, kitchen, map, chapters 1 and 2) |
| `mapwatch.cs` | Reads the map screen's state during the map take |
| `mk_ipad.py` | Made the iPad variants of the take scripts |
| `t111.sh`, `t112.sh`, `t113.sh` | The store takes: day 1 tutorial, day 5, day 7 with the shop cards bought, day and night |
| `t114.sh`, `t115.sh` | Play checks of 23 December night: chapter 3 stars by money (day 4), the receipt's flight in chapter 1 |

Outside git: raw takes `Store/screenshots/raw_r37/iphone|ipad`, composed set `Store/screenshots/final_r37`
(`final_r37.py`), footage `FoodTruckCafe/Captures/rec37`, cut `Store/video/cut_r37.py` ->
`FoodTruckCafe_preview_r37.mp4`. Upload: `Docs/tools/asc_media_r38.py` (r37's own script is in git history).
