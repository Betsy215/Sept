// store pictures: the game map, chapters 1 and 2 played whole (20 days each), chapter 3 D3 days (31 December 2026)
var sm = SessionManager.Instance; if (sm == null) return "no SM";
sm.StartNewSession(); sm.MarkTutorialSeen(); var s = sm.GetCurrentSession(); s.starsGranted = 80;
foreach (var f in s.GetType().GetFields()) if (f.FieldType == typeof(bool) && (f.Name.ToLower().Contains("tutorial") || f.Name.Contains("mapWelcome") || f.Name.Contains("MapSeen") || f.Name.Contains("Claimed") || f.Name.Contains("GiftSeen"))) f.SetValue(s, true);
int n1 = Chapter.DaysIn(1), n2 = Chapter.DaysIn(2), b2 = Chapter.FirstDay(2), b3 = Chapter.FirstDay(3), n3 = Chapter.DaysIn(3);
s.chapterDone = new System.Collections.Generic.List<int> { n1, n2, D3 }; s.levelsCompleted = n1;
s.levelStars = new System.Collections.Generic.List<int>(); while (s.levelStars.Count < b3 + n3) s.levelStars.Add(0);
for (int i = 0; i < n1; i++) s.levelStars[i] = 3;
for (int i = 0; i < n2; i++) s.levelStars[b2 + i] = i % 5 == 2 ? 2 : 3;
for (int i = 0; i < D3; i++) s.levelStars[b3 + i] = i % 5 == 3 ? 2 : 3;
if (s.chaptersVisited == null) s.chaptersVisited = new System.Collections.Generic.List<int>(); foreach (var c in new[] { 1, 2, 3 }) if (!s.chaptersVisited.Contains(c)) s.chaptersVisited.Add(c); s.mapChapter = 3;
sm.SetCurrentLevel(b3 + D3); sm.AddScoreImmediately(1840f - sm.GetTotalScore());
MapScreen.ForgetTruck(); MapScreen.EnterChapter = false; SceneTransitionManager.Instance.TransitionToScene("Map");
return "map: open " + SessionManager.ChaptersOpen + " stars " + sm.StarsAvailable + " wallet " + sm.GetTotalScore() + " days " + n1 + " " + n2 + " " + n3;
