// store picture of the map: without the "more soon" sign (a store picture shows only what is in the game) and the counters; DXf = shift in canvas units
var ms = UnityEngine.Object.FindObjectOfType<MapScreen>(); if (ms == null) return "no map";
var F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static;
var content = (UnityEngine.RectTransform)typeof(MapScreen).GetField("worldContent", F).GetValue(ms);
var sign = content.Find("RoadSign"); if (sign != null) sign.gameObject.SetActive(false);
foreach (var n in new[] { "Coins", "StarsHave", "Home" }) { var g = UnityEngine.GameObject.Find("MapCanvas/" + n); if (g != null) g.SetActive(false); }
content.anchoredPosition += new UnityEngine.Vector2(DXf, DYf);
return "prepared, pos " + content.anchoredPosition + " scale " + content.localScale.x;
