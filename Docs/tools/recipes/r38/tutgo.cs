var sm = SessionManager.Instance; if (sm == null) return "no session manager";
var s = sm.GetCurrentSession(); if (s == null) return "no session";
var ch = CH;
if (ch == 1) { s.tutorialSeen = false; s.levelsCompleted = 0; sm.SetCurrentLevel(0); TutorialDirector.ReplayRequested = true; }
else { sm.SetCurrentLevel(Chapter.DaysPerChapter[0]); TutorialDirector.ReplayRequested2 = true; }
UnityEngine.SceneManagement.SceneManager.LoadScene("GameSceneOne"); return "tutorial of chapter " + ch + " asked";
