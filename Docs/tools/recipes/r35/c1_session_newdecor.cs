// r35 (30 Nov 2026), for the preview's kitchen part (owner: "show kitchen arrangement with choux items there and at least one
// new deco set with new labels. and i want to see moving thing around"): c1_session.cs with the choux on the menu (mixer
// and baking tray in the kitchen) and the rug and the rail set just bought (NEW).
// r35 (30 Nov 2026): r29/c1_session.cs for release 2026.11.30. The four kitchen decorations are NOT bought here, so the
// shop picture shows their cards for sale on the coin tab (the kitchen is not shown from this session).
Chapter.Count = 2;
var sm = SessionManager.Instance; if (sm == null) return "no SessionManager yet";
sm.StartNewSession(); sm.MarkTutorialSeen(); sm.MarkArrangeTutorialSeen(); var s = sm.GetCurrentSession();
foreach (var f in new[]{"Juice","Apple","Choux","Cake"}) if (!s.purchasedFoodItems.Contains(f)) s.purchasedFoodItems.Add(f);
foreach (var c in new[]{"Grandma","Chef"}) if (!s.purchasedCharacters.Contains(c)) s.purchasedCharacters.Add(c);
sm.SetFoodEnabled("Juice", true); sm.SetFoodEnabled("Apple", true); sm.SetFoodEnabled("Cake", true);
s.levelsCompleted = 6; sm.AddScoreImmediately(1200f); sm.SetCurrentLevel(6); sm.PurchaseDecor("PotFlowers"); sm.BuyCandies();
// 26.11.22 store captures (15 November 2026): the yoga lady hired, so she shows in the day pictures
s.levelStars = new System.Collections.Generic.List<int> { 3, 3, 3, 3, 3, 3 }; sm.BuyWithStars(YogaHire.ItemName, YogaHire.StarPrice);
sm.SetFoodEnabled("Cake", false); sm.SetFoodEnabled("Choux", true);   // the menu has a cap: the cake makes room
sm.ClearNewToArrange();
sm.PurchaseDecor("KDecorRug"); sm.PurchaseDecor("KDecorRail");
SceneTransitionManager.Instance.TransitionToScene("GameSceneOne"); return "chapter 1 day 7; choux on the menu; decorations " + string.Join(",", s.kitchenDecor.ToArray()) + " new " + sm.IsNewToArrange("Decor:KDecorRail");
