// r36 (1 Dec 2026): r35/c1_session.cs with the Night Light owned (star item StarLight), so the chapter 1 night in the preview
// has the mushroom lamp lit (owner: "in the video i don't see a night view"). From r35: The four kitchen decorations are NOT bought here, so the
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
if (s.starItems == null) s.starItems = new System.Collections.Generic.List<string>(); if (!s.starItems.Contains(NightLight.ItemName)) s.starItems.Add(NightLight.ItemName);
SceneTransitionManager.Instance.TransitionToScene("GameSceneOne"); return "chapter 1 day 7, night light " + NightLight.Owned;
