var sm = SessionManager.Instance; foreach (var f in new[] { "Juice", "Choux", "Cake" }) { sm.GrantRecipe(f, false); sm.SetFoodEnabled(f, true); } return "ch1 recipes";
