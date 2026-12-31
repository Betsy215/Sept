var m = UnityEngine.Object.FindObjectOfType<MapScreen>(); if (m == null) return "no map";
typeof(MapScreen).GetMethod("PlayDay", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(m, new object[] { 0 }); return "day 1 opened";
