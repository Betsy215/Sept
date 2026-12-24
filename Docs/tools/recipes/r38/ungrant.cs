var sm = SessionManager.Instance; var s = sm.GetCurrentSession();
foreach (var f in "FOODS".Split(',')) { s.purchasedFoodItems.Remove(f); if (s.recipeCardsSeen != null) s.recipeCardsSeen.Remove(f); if (f == "IceCreamUpgrade" && s.foodUpgradeLevels != null) s.foodUpgradeLevels.Remove("IceCream"); }
return "foods now " + string.Join(",", s.purchasedFoodItems) + " | demo last: " + RecipeDemo.Last + " played " + RecipeDemo.Played;
