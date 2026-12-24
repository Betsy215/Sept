var m = UnityEngine.Object.FindObjectOfType<MapScreen>(); if (m == null) return "no map";
var F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
var canvasRect = typeof(MapScreen).GetField("canvasRect", F).GetValue(m) as UnityEngine.RectTransform;
var worldContent = typeof(MapScreen).GetField("worldContent", F).GetValue(m) as UnityEngine.RectTransform;
var sb = new System.Text.StringBuilder();
sb.Append("has method " + (typeof(MapScreen).GetMethod("TagsClearOfWallet", F) != null) + " canvas " + canvasRect.rect.size + " zoom " + worldContent.localScale.y.ToString("F3") + " | ");
foreach (var n in new[] { "Coins", "StarsHave" }) { var pill = canvasRect.Find(n) as UnityEngine.RectTransform; var pb = UnityEngine.RectTransformUtility.CalculateRelativeRectTransformBounds(canvasRect, pill); sb.Append(n + " x " + pb.min.x.ToString("F0") + ".." + pb.max.x.ToString("F0") + " y " + pb.min.y.ToString("F0") + ".." + pb.max.y.ToString("F0") + " | "); }
foreach (var t in worldContent.GetComponentsInChildren<UnityEngine.RectTransform>()) if (t.name == "StarsPill") { var tb = UnityEngine.RectTransformUtility.CalculateRelativeRectTransformBounds(canvasRect, t); sb.Append("tag of " + t.parent.name + " pos " + t.anchoredPosition + " x " + tb.min.x.ToString("F0") + ".." + tb.max.x.ToString("F0") + " y " + tb.min.y.ToString("F0") + ".." + tb.max.y.ToString("F0") + " | "); }
return sb.ToString();
