// a saved game at chapter 1 day 5 (no lesson, no candy), straight into the day
Chapter.Count = 2;
var sm = SessionManager.Instance; if (sm == null) return "no SessionManager yet";
sm.StartNewSession(); sm.MarkTutorialSeen(); sm.MarkArrangeTutorialSeen(); sm.MarkMenuTutorialSeen(); sm.MarkLessonSeen("handle_anytime");
var s = sm.GetCurrentSession(); s.levelsCompleted = 4; sm.AddScoreImmediately(900f); sm.SetCurrentLevel(4);
SceneTransitionManager.Instance.TransitionToScene("GameSceneOne");
return "day 5 set";
