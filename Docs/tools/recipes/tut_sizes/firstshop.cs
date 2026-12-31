// the first shop as a new player sees it: day 1 done with three stars, MONEY dollars
var sm = SessionManager.Instance; if (sm == null) return "no sm"; var s = sm.GetCurrentSession(); sm.MarkTutorialSeen();
s.starsBought = 0; s.levelsCompleted = 1; s.totalScore = MONEYf; if (s.levelStars == null) s.levelStars = new System.Collections.Generic.List<int>(); while (s.levelStars.Count < 1) s.levelStars.Add(0); s.levelStars[0] = 3;
if (s.chapterDone == null) s.chapterDone = new System.Collections.Generic.List<int>(); while (s.chapterDone.Count < 3) s.chapterDone.Add(0); s.chapterDone[0] = 1; sm.SetCurrentLevel(1);
UnityEngine.Time.timeScale = 1f; SceneTransitionManager.Instance.TransitionToScene("Shop"); return "to shop $" + s.totalScore + " chars " + string.Join(",", s.purchasedCharacters);
