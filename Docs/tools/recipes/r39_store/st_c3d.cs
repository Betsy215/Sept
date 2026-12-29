// store pictures: chapter 3 with DONE3 of its days done, chapters 1 and 2 whole; the big board, the mug, the sheet, the oven and the second table bought
var sm = SessionManager.Instance; if (sm == null) return "no SM";
sm.StartNewSession(); sm.MarkTutorialSeen(); sm.MarkArrangeTutorialSeen(); sm.MarkTutorial2Seen(); var s = sm.GetCurrentSession();
var first = Chapter.FirstDay(3); s.levelsCompleted = 20; s.chapterDone = new System.Collections.Generic.List<int> { 20, 20, DONE3 };
s.levelStars = new System.Collections.Generic.List<int>(); for (var i = 0; i < first + DONE3; i++) s.levelStars.Add(i < first ? 2 : 3);
s.chapter2Claimed = true; s.chapter3Claimed = true; s.chapter2MapSeen = true; sm.SetCurrentLevel(first + DONE3);
typeof(SessionManager).GetMethod("GrantPassedRecipes", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(sm, null);
foreach (var c in SessionManager.CustomersByDay) if (!s.purchasedCharacters.Contains(c)) s.purchasedCharacters.Add(c); foreach (var c in new[] { "Yoga", "Chef" }) if (!s.purchasedCharacters.Contains(c)) s.purchasedCharacters.Add(c);
sm.AddScoreImmediately(4200f); foreach (var d in new[] { CookieShop.Board, CookieShop.Mug, CookieShop.Sheet }) sm.PurchaseDecor(d); sm.PurchaseDecor("C3DecoDolls"); sm.PurchaseDecor("C3DecoGlobe");
sm.BuyWithStars(SessionManager.StarTableName, SessionManager.StarTablePrice); sm.ClearNewToArrange(); s.journalFilled = true;
RecipeCard.AutoClose = true; SceneTransitionManager.Instance.TransitionToScene("GameSceneOne");
return "chapter 3 day " + Chapter.DayInChapter(sm.GetCurrentLevelIndex()) + " wallet " + sm.GetTotalScore() + " stars " + sm.StarsAvailable + " chars " + string.Join(",", s.purchasedCharacters);
