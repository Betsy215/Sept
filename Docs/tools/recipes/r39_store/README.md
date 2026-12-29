# r39_store: store pictures and video of release 2026.12.28 (28 December 2026)

Copies of the scratch scripts, run against the WINDOW-LESS editor of the worktree (MANUAL section 7). **Paths inside name that session's
scratch folder**: change `N=` in `lib.sh`, `root37` in `rec38.cs`, `R` in `recwait.py`. The other small recipes they call (`wt.py`, `gp.cs`,
`gp2.cs`, `c3go.cs`, `st_c1.cs`, `letsgo.cs`, ...) are in `r38`, `r37`, `r26`, `r31`, `ap` or were copied from the older sessions' scratch folders.
**Back up the owner's saved game first** (`savebk.cs` in the scratch folder: PlayerPrefs `FoodTruckSession`) and restore it at the end: the
test editor shares it with the owner's editor.

| File | What |
| --- | --- |
| `lib.sh` | `DEV=iphone` or `ipad`; BOOT (play mode at that size), SHOT, STEP (one thing served), MOMENT (waits for a good moment, refills every plate, stands the game still, takes the picture) |
| `take12.sh`, `night.sh`, `beach.sh` | Chapters 1 and 2: day, night, kitchen, day-end card, shop, journal, full trays with the yoga lady |
| `take3.sh`, `take3b.sh`, `take3c.sh` | The cabin by day and at night (`DAY3=` how many days are done); `fresh.cs WAIT=n` sets back the counter guest's waiting time, or the snowflakes melt while the script works |
| `ipad_all.sh` | All of them at iPad size (about 18 minutes) |
| `film12.sh`, `film12b.sh`, `film2b.sh`, `film3.sh` | The film parts: 12b fills the plates while filming (12's ran empty); 2b waits for an ice cream order; 3 films one guest from the cookie to the cocoa and drops the take when the guest wants milk |
| `rec38.cs`, `recwait.py`, `recsheet.py` | r37's recorder, waiter and contact sheet with the new folder |

Outside git: raw takes `Store/screenshots/raw_r38`, set `Store/screenshots/final_r38` (`final_r38.py`), footage `FoodTruckCafe/Captures/rec38`,
video `Store/video/cut_r38.py` -> `FoodTruckCafe_preview_r38.mp4`. Upload: `Docs/tools/asc_media_r38.py`.
Kept from r37: the game map (picture and film; the owner changes the map later) and the kitchen film.
