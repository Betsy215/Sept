// pt1207 P1 re-test: loads Captures/session_FILE.json as the running game (chapter 2 day 4, Cake saved right of the ice
// cream station) and starts that day
var p = System.IO.Path.Combine(Application.dataPath, "../Captures/session_FILE.json"); if (!System.IO.File.Exists(p)) return "no file";
PlayerPrefs.SetString("FoodTruckSession", System.IO.File.ReadAllText(p));
var sm = SessionManager.Instance; typeof(SessionManager).GetMethod("LoadSession", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(sm, null);
sm.SetCurrentLevel(15); SceneTransitionManager.Instance.TransitionToScene("GameSceneOne");
return "loaded FILE, icecream level " + sm.GetFoodUpgradeLevel("IceCream") + ", done " + sm.GetLevelsCompleted();
