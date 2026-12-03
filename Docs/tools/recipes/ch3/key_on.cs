// layer shot: room picture and wall-shelf items hidden, camera clears to magenta
var canvas = GameObject.Find("Canvas"); var bg = canvas != null ? canvas.transform.Find("bg") : null; var img = bg != null ? bg.GetComponent<UnityEngine.UI.Image>() : null;
if (img != null) img.enabled = false;
var cam = Camera.main; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(1, 0, 1, 1);
var n = 0; var decor = GameObject.Find("TableDecor"); if (decor != null) foreach (Transform t in decor.transform) { if (t.name.StartsWith("Pot")) { t.gameObject.SetActive(false); n++; } }
var clock = UnityEngine.Object.FindObjectOfType<MoneyFlipClock>(); if (clock != null) { clock.gameObject.SetActive(false); n++; }
var jar = UnityEngine.Object.FindObjectOfType<CandyJar>(); if (jar != null) { jar.gameObject.SetActive(false); n++; }
return "key on, hidden " + n + " bg " + (img != null);
