var s = SessionManager.Instance.GetCurrentSession(); foreach (var d in new[] { "PotFlowers", "PotGreen" }) if (!s.purchasedDecor.Contains(d)) s.purchasedDecor.Add(d);
return string.Join(",", s.purchasedDecor) + " candies " + SessionManager.Instance.Candies;
