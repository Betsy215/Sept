// r35 play test: one look at the map. Reports what is pending, presses Let's go on a star gift card when PRESS is true.
var m = UnityEngine.Object.FindObjectOfType<MapScreen>(); if (m == null) return "M|nomap|" + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
var FL = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance; var T = typeof(MapScreen);
System.Func<string, bool> b = n => { var f = T.GetField(n, FL); return f != null && (bool)f.GetValue(m); };
var popup = T.GetField("popup", FL).GetValue(m) as GameObject; var page = (int)T.GetField("page", FL).GetValue(m);
var gift = GameObject.Find("StarGift"); var pressed = "";
if (gift != null && PRESS) foreach (var bt in gift.GetComponentsInChildren<UnityEngine.UI.Button>()) if (bt.name == "LetsGo" && bt.transform.localScale.x > 0.9f) { bt.onClick.Invoke(); pressed = "|pressed"; }
var sm = SessionManager.Instance; var s = sm.GetCurrentSession();
var busy = b("pendingDay9Gift") || b("pendingChapter2") || b("pendingStar2") || b("ceremonyRunning") || b("truckDriving");
return "M|page " + page + "|busy " + busy + "|gift9 " + b("pendingDay9Gift") + "|ch2open " + b("pendingChapter2") + "|star2 " + b("pendingStar2") + "|cer " + b("ceremonyRunning") + "|truck " + b("truckDriving")
  + "|giftcard " + (gift != null) + "|banner " + (GameObject.Find("BonusBanner") != null) + "|daycard " + (popup != null)
  + "|granted " + s.starsGranted + "|stars " + sm.StarsAvailable + "|d9 " + s.day9StarGiven + "|ch2claimed " + s.chapter2Claimed + "|ch2star " + s.chapter2StarGiven
  + "|bonus " + (s.bonusShown != null ? string.Join(",", s.bonusShown.ToArray()) : "-") + "|done1 " + sm.DaysDoneIn(1) + "|done2 " + sm.DaysDoneIn(2) + pressed;
