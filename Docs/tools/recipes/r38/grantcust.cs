var sm = SessionManager.Instance; var s = sm.GetCurrentSession();
foreach (var who in SessionManager.CustomersByDay) if (!s.purchasedCharacters.Contains(who)) s.purchasedCharacters.Add(who);
return "chars " + string.Join(",", s.purchasedCharacters);
