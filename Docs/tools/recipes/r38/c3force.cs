var p = Chapter3Proto.Instance; if (p == null) return "no chapter 3 screen";
var F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public;
var T = typeof(Chapter3Proto);
var g = T.GetField("standing", F).GetValue(p); if (g == null) return "nobody at the counter";
var gt = g.GetType(); var bubF = gt.GetField("bubble"); var order = gt.GetField("order").GetValue(g) as System.Collections.ICollection;
var first = bubF.GetValue(g) as UnityEngine.RectTransform; float foot = first != null ? first.anchoredPosition.y - first.sizeDelta.y * 0.5f : 307f;
var mth = T.GetMethod("Order", F); int tries = 0;
for (; tries < 40; tries++)
{
    var b = bubF.GetValue(g) as UnityEngine.RectTransform; if (b != null) UnityEngine.Object.DestroyImmediate(b.gameObject);
    mth.Invoke(p, new object[] { g, true, new UnityEngine.Vector2(0f, foot), 1.25f });
    if (order.Count == WANT) break;
}
var nb = bubF.GetValue(g) as UnityEngine.RectTransform;
return "tries " + tries + " items " + order.Count + " bubble top " + (nb.anchoredPosition.y + nb.sizeDelta.y * 0.5f).ToString("F0") + " h " + nb.sizeDelta.y.ToString("F0") + " w " + nb.sizeDelta.x.ToString("F0") + " foot " + foot.ToString("F0") + " ceiling " + T.GetField("bubbleCeiling", F).GetValue(p);
