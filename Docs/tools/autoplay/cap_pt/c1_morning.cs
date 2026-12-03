// 2 Dec 2026 art review: a chapter 1 day 1 with only the starting foods, arrangement skipped (day 1 has none); the
// tutorial counted as seen. Starts the day at once so the morning picture is the real day 1.
Chapter.Count = 2;
var sm = SessionManager.Instance; if (sm == null) return "no SessionManager yet";
sm.StartNewSession(); sm.MarkTutorialSeen(); sm.SetCurrentLevel(0);
SceneTransitionManager.Instance.TransitionToScene("GameSceneOne"); return "chapter 1 day 1";
