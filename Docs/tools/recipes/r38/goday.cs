// jump the session to a day (0-based index DAY) with the days before it done at three stars, then open that day from the map
var sm = SessionManager.Instance; if (sm == null) return "no sm";
var s = sm.GetCurrentSession(); sm.MarkTutorialSeen(); s.arrangeTutorialSeen = true; s.menuTutorialSeen = true;
int day = DAY; int ch = Chapter.Of(day); int first = Chapter.FirstDay(ch);
if (ch == 1) s.levelsCompleted = System.Math.Max(s.levelsCompleted, day);
if (s.chapterDone == null) s.chapterDone = new System.Collections.Generic.List<int>();
while (s.chapterDone.Count < 3) s.chapterDone.Add(0);
s.chapterDone[ch - 1] = System.Math.Max(s.chapterDone[ch - 1], day - first);
if (s.levelStars == null) s.levelStars = new System.Collections.Generic.List<int>();
while (s.levelStars.Count <= day) s.levelStars.Add(0);
for (int i = first; i < day; i++) s.levelStars[i] = 3;
foreach (var r in SessionManager.RecipeDays) if (r.chapter == ch && r.day < Chapter.DayInChapter(day)) sm.GrantRecipe(r.food, false);
sm.SetCurrentLevel(day);
var m = UnityEngine.Object.FindObjectOfType<MapScreen>(); if (m == null) { UnityEngine.Time.timeScale = 1f; SceneTransitionManager.Instance.TransitionToScene("GameSceneOne"); return "no map: straight to day index " + day + " chars " + string.Join(",", s.purchasedCharacters); }
var FL = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
typeof(MapScreen).GetMethod("PlayDay", FL).Invoke(m, new object[] { day });
return "playing day index " + day + " ch " + ch + " d " + Chapter.DayInChapter(day) + " chars " + string.Join(",", s.purchasedCharacters);
