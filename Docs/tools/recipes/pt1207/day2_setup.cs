// pt1207: chapter 1 day 2 reached for the first time, as both play-test players had it (day 1 done, Juice bought after it)
var sm = SessionManager.Instance; if (sm == null) return "no SM";
sm.StartNewSession(); sm.MarkTutorialSeen(); var s = sm.GetCurrentSession();
if (!s.purchasedFoodItems.Contains("Juice")) s.purchasedFoodItems.Add("Juice"); sm.SetFoodEnabled("Juice", true);
s.levelsCompleted = 1; sm.SetCurrentLevel(1);
SceneTransitionManager.Instance.TransitionToScene("GameSceneOne");
return "day 2 first visit, foods " + string.Join(",", s.purchasedFoodItems) + ", saved places " + (s.savedFoodPositions != null ? s.savedFoodPositions.Count : -1);
