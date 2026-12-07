// pt1207: presses Play for day index DAY on the real Map (MapScreen.PlayDay) and reports whether the between-days ad was
// asked for (levelsSinceLastAd counts every call that passed the gates) and shown (lastAdShownAt moved). The 45 s spacing is
// cleared first so only the day rules decide.
var m = UnityEngine.Object.FindObjectOfType<MapScreen>(); if (m == null) return "A|no map, scene " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
var svc = InterstitialAdService.Instance; var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
var fLast = typeof(InterstitialAdService).GetField("lastAdShownAt", BF); var fN = typeof(InterstitialAdService).GetField("levelsSinceLastAd", BF); var fReady = typeof(InterstitialAdService).GetField("adReady", BF);
fLast.SetValue(svc, -999f); fN.SetValue(svc, 0);
var ready = (bool)fReady.GetValue(svc);
typeof(MapScreen).GetMethod("PlayDay", BF).Invoke(m, new object[] { DAY });
var asked = (int)fN.GetValue(svc) > 0 || (float)fLast.GetValue(svc) > 0f; var shown = (float)fLast.GetValue(svc) > 0f;
return "A|day " + (DAY + 1) + "|done " + SessionManager.Instance.GetLevelsCompleted() + "|launchPlayed " + InterstitialAdService.DayPlayedThisLaunch + "|adReady " + ready + "|asked " + asked + "|shown " + shown;
