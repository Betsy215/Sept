var sm = SessionManager.Instance; var s = sm.GetCurrentSession();
foreach (var f in new[] { "Juice", "Choux", "Cake", "Coconut", "Cookies" }) if (f != "SKIP") sm.GrantRecipe(f, false);
foreach (var f in new[] { "Juice", "Choux", "Cake", "Coconut", "Cookies" }) sm.SetFoodEnabled(f, true);
return string.Join(",", s.purchasedFoodItems);
