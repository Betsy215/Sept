// 2 Dec 2026 play test: the day's numbers at its end (customers served/lost, sale, tips, 3-star bonus, wallet, stars)
var sm = SessionManager.Instance; var s = sm.GetCurrentSession();
var os = UnityEngine.Object.FindObjectOfType<OrderSystem>(); var sc = UnityEngine.Object.FindObjectOfType<ScoreManager>(); var lm = UnityEngine.Object.FindObjectOfType<LevelManager>();
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
object bonus = lm != null ? typeof(LevelManager).GetField("threeStarBonusPaid", BF)?.GetValue(lm) : null;
var lvl = sm.GetCurrentLevelIndex();
return "D|lvl " + lvl + "|served " + (os != null ? os.CustomersServed : -1) + "|lost " + (os != null ? os.CustomersLost : -1) + "|lostPart " + (os != null ? os.CustomersLostPartly : -1)
  + "|sale " + (sc != null ? sc.PaidSaleToday.ToString("F0") : "-") + "|tips " + (sc != null ? sc.PaidTipsToday.ToString("F0") : "-") + "|bonus " + (bonus ?? "-")
  + "|score " + (sc != null ? sc.GetCurrentScore().ToString("F0") : "-") + "|wallet " + sm.GetTotalScore().ToString("F0")
  + "|daystars " + sm.GetLevelStars(lvl) + "|prevstars " + (lvl > 0 ? sm.GetLevelStars(lvl - 1) : -1) + "|earned " + sm.GetTotalStars() + "|avail " + sm.StarsAvailable + "|granted " + s.starsGranted + "|spent " + s.starsSpent
  + "|candies " + sm.Candies + "|ovens " + sm.OvensOwned + "|patienceX " + sm.PatienceMultiplier.ToString("F2")
  + "|foods " + string.Join(",", s.purchasedFoodItems) + "|chars " + string.Join(",", s.purchasedCharacters);
