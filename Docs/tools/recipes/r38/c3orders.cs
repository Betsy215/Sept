var p = Chapter3Proto.Instance; if (p == null) return "no chapter 3 screen";
var F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public;
var T = typeof(Chapter3Proto);
var g = T.GetField("standing", F).GetValue(p);
var s = "running " + T.GetField("running", F).GetValue(p) + " clock " + T.GetField("clock", F).GetValue(p) + " ceiling " + T.GetField("bubbleCeiling", F).GetValue(p) + " | ";
if (g == null) return s + "nobody at the counter";
var gt = g.GetType(); var order = gt.GetField("order").GetValue(g) as System.Collections.ICollection; var bub = gt.GetField("bubble").GetValue(g) as UnityEngine.RectTransform;
return s + "counter items " + (order != null ? order.Count : -1) + (bub != null ? " bubble top " + (bub.anchoredPosition.y + bub.sizeDelta.y * 0.5f).ToString("F0") + " h " + bub.sizeDelta.y.ToString("F0") + " foot " + (bub.anchoredPosition.y - bub.sizeDelta.y * 0.5f).ToString("F0") : " no bubble");
