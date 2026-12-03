// handle lesson test (3 Dec 2026): a fresh game at chapter 1 day 3 reached for the first time (candy gift due, lesson due)
Chapter.Count = 2;
var sm = SessionManager.Instance; if (sm == null) return "no SessionManager yet";
sm.StartNewSession(); sm.MarkTutorialSeen(); sm.MarkArrangeTutorialSeen(); sm.MarkMenuTutorialSeen(); var s = sm.GetCurrentSession();
s.levelsCompleted = 2; sm.AddScoreImmediately(600f); sm.SetCurrentLevel(2);
CandyGift.PreviewMode = true;   // the gift card's Let's go presses itself
SceneTransitionManager.Instance.TransitionToScene("GameSceneOne");
return "chapter 1 day 3, candy due " + CandyGift.Due + ", lesson seen " + sm.LessonSeen("handle_anytime") + ", days done " + sm.DaysDoneIn(1);
