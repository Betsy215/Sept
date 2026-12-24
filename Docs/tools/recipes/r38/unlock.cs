var sm = SessionManager.Instance; var s = sm.GetCurrentSession(); s.starsGranted = 60;
var F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance; var m = UnityEngine.Object.FindObjectOfType<MapScreen>();
m.StartCoroutine((System.Collections.IEnumerator)typeof(MapScreen).GetMethod("UnlockShow", F).Invoke(m, new object[] { CH }));
return "unlock CH, stars " + sm.StarsAvailable;
