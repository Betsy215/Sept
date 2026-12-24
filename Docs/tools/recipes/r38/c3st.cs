var p = Chapter3Proto.Instance; if (p == null) return "no chapter 3 screen; scene " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name + " card " + RecipeCard.Running;
var F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public;
var T = typeof(Chapter3Proto);
System.Func<string, object> get = n => { var f = T.GetField(n, F); return f != null ? f.GetValue(f.IsStatic ? null : p) : null; };
var tray = get("tray") as int[]; var said = get("tutSaid") as string; var target = get("tutTarget") as UnityEngine.RectTransform;
var lm = UnityEngine.Object.FindObjectOfType<LevelManager>(); var sc = lm != null ? lm.scoreManager : null;
var sm = SessionManager.Instance;
return "card " + RecipeCard.Running + " board " + DayBoard.Showing + " demo " + Chapter3Proto.DemoRunning + " played " + Chapter3Proto.DemosPlayed + " last [" + Chapter3Proto.DemoLast + "] running " + get("running") + " hold " + get("tutHold") + " clock " + get("clock") + " trays " + (tray != null ? string.Join(",", tray) : "-") + " milk " + get("milk") + " said [" + said + "] target " + (target != null ? target.name : "-") + " sheet " + (UnityEngine.GameObject.Find("TutorialTap") != null) + " tipsToday " + (sc != null ? sc.PaidTipsToday.ToString() : "-") + " wallet " + sm.GetTotalScore() + " lessonSeen " + sm.LessonSeen(Chapter3Proto.TutorialId) + " ts " + UnityEngine.Time.timeScale;
