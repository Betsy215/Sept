var m = UnityEngine.Object.FindObjectOfType<MapScreen>(); if (m == null) return "no map; scene " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
var FL = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance; var T = typeof(MapScreen);
var popup = T.GetField("popup", FL).GetValue(m) as UnityEngine.GameObject;
var world = (bool)T.GetField("world", FL).GetValue(m);
var sm = SessionManager.Instance;
return "map world " + world + " popup " + (popup != null ? popup.name : "-") + " welcomeDue " + sm.MapWelcomeDue + " seen " + sm.GetCurrentSession().mapWelcomeSeen + " level " + sm.GetCurrentLevelIndex();
