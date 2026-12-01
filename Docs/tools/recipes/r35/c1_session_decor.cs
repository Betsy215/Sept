// r35 (30 Nov 2026), for the preview video's chapter 1 part: c1_session.cs with all four kitchen decorations bought (not new).
// Was: r29/c1_session.cs for release 2026.11.30. The four kitchen decorations are NOT bought here, so the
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
foreach (var d in KitchenDecor.Names) sm.PurchaseDecor(d);
sm.ClearNewToArrange();
SceneTransitionManager.Instance.TransitionToScene("GameSceneOne"); return "chapter 1 day 7, kitchen decorations " + s.kitchenDecor.Count;
