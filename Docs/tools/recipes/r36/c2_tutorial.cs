// r36 (28 Nov 2026): chapter 2 tutorial with a chapter-1-done save (tutorial 2 not seen)
Chapter.Count = 2;
var sm = SessionManager.Instance; if (sm == null) return "no SessionManager yet";
sm.StartNewSession(); sm.MarkTutorialSeen(); sm.MarkArrangeTutorialSeen(); var s = sm.GetCurrentSession();
foreach (var f in new[]{"Juice","Apple","Choux","Cake","Cookies","Coconut"}) if (!s.purchasedFoodItems.Contains(f)) s.purchasedFoodItems.Add(f);
foreach (var c in new[]{"Grandma","Chef","Yoga","Businessman"}) if (!s.purchasedCharacters.Contains(c)) s.purchasedCharacters.Add(c);
sm.UpgradeFood("Coffee"); sm.UpgradeFood("CoffeeMachine"); 
s.levelsCompleted = 12; sm.MarkChapter2GiftSeen(); sm.AddScoreImmediately(6000f); sm.SetCurrentLevel(12); sm.SetFoodEnabled("Coconut", true); sm.SetFoodEnabled("Juice", true);
sm.PurchaseDecor("PotFlowers"); sm.PurchaseDecor("PotGreen"); sm.BuyCandies(); sm.BuyCandies();
// 26.11.22 store captures (15 November 2026): the yoga lady hired, so she shows in the day pictures
s.levelStars = new System.Collections.Generic.List<int> { 3, 3, 3, 3, 3, 3 }; sm.BuyWithStars(YogaHire.ItemName, YogaHire.StarPrice);
SceneTransitionManager.Instance.TransitionToScene("GameSceneOne"); return "chapter 2 day 15, four flavours, six candies";
