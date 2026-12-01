// r35 (30 Nov 2026): r29/c2_session.cs for release 2026.11.30 (owner: "i want to show the upgrades to kitchen (decorations)"):
// a new game's kitchen is bare now, so all four decoration sets are bought here, and nothing is left flagged new (no NEW
// label or glow in the store pictures).
Chapter.Count = 2;
var sm = SessionManager.Instance; if (sm == null) return "no SessionManager yet";
sm.StartNewSession(); sm.MarkTutorialSeen(); sm.MarkArrangeTutorialSeen(); sm.MarkTutorial2Seen(); var s = sm.GetCurrentSession();
foreach (var f in new[]{"Juice","Apple","Choux","Cake","Cookies","Coconut"}) if (!s.purchasedFoodItems.Contains(f)) s.purchasedFoodItems.Add(f);
foreach (var c in new[]{"Grandma","Chef","Yoga","Businessman"}) if (!s.purchasedCharacters.Contains(c)) s.purchasedCharacters.Add(c);
sm.UpgradeFood("Coffee"); sm.UpgradeFood("CoffeeMachine"); sm.UpgradeFood("IceCream");
s.levelsCompleted = 14; sm.AddScoreImmediately(6000f); sm.SetCurrentLevel(14); sm.SetFoodEnabled("Coconut", true); sm.SetFoodEnabled("Juice", true);
sm.PurchaseDecor("PotFlowers"); sm.PurchaseDecor("PotGreen"); sm.BuyCandies(); sm.BuyCandies();
// 26.11.22 store captures (15 November 2026): the yoga lady hired, so she shows in the day pictures
s.levelStars = new System.Collections.Generic.List<int> { 3, 3, 3, 3, 3, 3 }; sm.BuyWithStars(YogaHire.ItemName, YogaHire.StarPrice);
foreach (var d in KitchenDecor.Names) sm.PurchaseDecor(d);
sm.ClearNewToArrange();
// a chapter 2 player has day 9's star and chapter 2 open, and has seen its map: without these the map opens on chapter 1
// with the day 9 gift card (the r33 pictures predate that card)
s.day9StarGiven = true; s.chapter2Claimed = true; s.chapter2MapSeen = true;
SceneTransitionManager.Instance.TransitionToScene("GameSceneOne"); return "chapter 2 day 15, four flavours, six candies, kitchen decorations " + s.kitchenDecor.Count;
