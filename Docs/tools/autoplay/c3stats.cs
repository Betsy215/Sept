// 24 Dec 2026 robot run: a chapter 3 day's numbers at its end
var sm = SessionManager.Instance; var s = sm.GetCurrentSession(); var lm = UnityEngine.Object.FindObjectOfType<LevelManager>(); var sc = lm != null ? lm.scoreManager : null;
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static;
var p = Chapter3Proto.Instance; var T = typeof(Chapter3Proto);
System.Func<string, object> F = n => p != null ? T.GetField(n, BF).GetValue(p) : null;
object bonus = lm != null ? typeof(LevelManager).GetField("threeStarBonusPaid", BF)?.GetValue(lm) : null;
object noStar = lm != null ? typeof(LevelManager).GetField("noStarDay", BF)?.GetValue(lm) : null;
var day = DAYINDEX; var c3 = new System.Collections.Generic.List<string>(); if (s.kitchenDecor != null) foreach (var d in s.kitchenDecor) if (d.StartsWith("C3Shop")) c3.Add(d);
return "D3|idx " + day + "|ch " + Chapter.Of(day) + "|day " + Chapter.DayInChapter(day) + "|target " + Chapter3Proto.MoneyForStars
  + "|counter " + (p != null ? F("servedAtCounter") : "-") + "|spawned " + (p != null ? F("spawned") : "-") + "|gone " + (p != null ? F("customersGone") : "-") + "|trashed " + (p != null ? F("trashed") : "-") + "|bakes " + (p != null ? F("bakes") : "-") + "|bigTaps " + (p != null ? F("bigTaps") : "-")
  + "|tips " + (sc != null ? sc.PaidTipsToday.ToString("F0") : "-") + "|sale " + (sc != null ? sc.PaidSaleToday.ToString("F0") : "-") + "|bonus " + (bonus ?? "-") + "|noStarDay " + (noStar ?? "-")
  + "|wallet " + sm.GetTotalScore().ToString("F0") + "|daystars " + sm.GetLevelStars(day) + "|done " + sm.IsDayDone(day) + "|earned " + sm.GetTotalStars() + "|avail " + sm.StarsAvailable + "|granted " + s.starsGranted + "|spent " + s.starsSpent
  + "|tables " + (sm.OwnsStarItem(SessionManager.StarTableName) ? 2 : 1) + "|ovens " + sm.OvensOwned + "|c3 " + string.Join(",", c3) + "|chars " + string.Join(",", s.purchasedCharacters);
