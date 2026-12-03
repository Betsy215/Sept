var canvas = GameObject.Find("Canvas"); var bg = canvas != null ? canvas.transform.Find("bg") : null; var img = bg != null ? bg.GetComponent<UnityEngine.UI.Image>() : null;
if (img != null) img.enabled = true;
var n = 0; foreach (var t in Resources.FindObjectsOfTypeAll<Transform>()) { if (t.gameObject.scene.name == null || t.gameObject.activeSelf) continue;
  if (t.name.StartsWith("Pot") && t.parent != null && t.parent.name == "TableDecor" || t.GetComponent<MoneyFlipClock>() != null || t.GetComponent<CandyJar>() != null) { t.gameObject.SetActive(true); n++; } }
return "key off, shown " + n;
