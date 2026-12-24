var sc = UnityEngine.Object.FindObjectOfType<ScoreManager>(); if (sc == null) return "no score manager";
typeof(ScoreManager).GetField("paidTipsToday", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(sc, AMTf); return "tips " + sc.PaidTipsToday;
