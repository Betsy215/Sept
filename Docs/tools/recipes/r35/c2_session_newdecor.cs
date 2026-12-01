// r35 (30 Nov 2026, owner: "for kitchen deco, i want to see a screenshot with mat and one of the sets of deco, having new
// labels on them, i don't want to show the fully equipped kitchen in screenshot"): r29/c2_session.cs, and the kitchen owns
// only the rug and the rail set (flowers, mitt, towel), both just bought (NEW label and glow while arranging); nothing else
// is flagged new. For the kitchen picture and the preview's kitchen part.
Chapter.Count = 2;
var sm = SessionManager.Instance; if (sm == null) return "no SessionManager yet";
sm.StartNewSession(); sm.MarkTutorialSeen(); sm.MarkArrangeTutorialSeen(); sm.MarkTutorial2Seen(); var s = sm.GetCurrentSession();
foreach (var f in new[]{"Juice","Apple","Choux","Cake","Cookies","Coconut"}) if (!s.purchasedFoodItems.Contains(f)) s.purchasedFoodItems.Add(f);
foreach (var c in new[]{"Grandma","Chef","Yoga","Businessman"}) if (!s.purchasedCharacters.Contains(c)) s.purchasedCharacters.Add(c);
sm.UpgradeFood("Coffee"); sm.UpgradeFood("CoffeeMachine"); sm.UpgradeFood("IceCream");
s.levelsCompleted = 14; sm.AddScoreImmediately(6000f); sm.SetCurrentLevel(14); sm.SetFoodEnabled("Coconut", true); sm.SetFoodEnabled("Juice", true);
sm.PurchaseDecor("PotFlowers"); sm.PurchaseDecor("PotGreen"); sm.BuyCandies(); sm.BuyCandies();
s.levelStars = new System.Collections.Generic.List<int> { 3, 3, 3, 3, 3, 3 }; sm.BuyWithStars(YogaHire.ItemName, YogaHire.StarPrice);
s.day9StarGiven = true; s.chapter2Claimed = true; s.chapter2MapSeen = true;
sm.ClearNewToArrange();
sm.PurchaseDecor("KDecorRug"); sm.PurchaseDecor("KDecorRail");
SceneTransitionManager.Instance.TransitionToScene("GameSceneOne");
return "chapter 2 day 15; kitchen decorations " + string.Join(",", s.kitchenDecor.ToArray()) + "; new " + sm.IsNewToArrange("Decor:KDecorRug") + " " + sm.IsNewToArrange("Decor:KDecorRail");
