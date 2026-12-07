// pt1207 (7 Dec 2026 play test): a new game with DONE days of chapter 1 finished, then the real Map. FRESHLAUNCH true =
// as if the app was just opened (no day played since), false = a day was already played in this launch.
var sm = SessionManager.Instance; if (sm == null) return "no SM";
sm.StartNewSession(); sm.MarkTutorialSeen(); var s = sm.GetCurrentSession();
s.levelsCompleted = DONE; sm.SetCurrentLevel(DONE);
InterstitialAdService.DayPlayedThisLaunch = !FRESHLAUNCH;
SceneTransitionManager.Instance.TransitionToScene("Map");
return "session with " + DONE + " days done, removeAds " + RemoveAds.Owned + ", dayPlayedThisLaunch " + InterstitialAdService.DayPlayedThisLaunch;
