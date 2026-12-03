// layer shot helper: MODE (cust | table | room) hides the other renderers; their ids go to a file for restore.cs
var MODE = "__MODE__";
var keep = new System.Collections.Generic.HashSet<string> { "CustomerSpots", "OrderSlot0", "OrderSlot1", "PatienceMeter0", "PatienceMeter1" };
var canvas = GameObject.Find("Canvas"); var bg = canvas != null ? canvas.transform.Find("bg") : null; var img = bg != null ? bg.GetComponent<UnityEngine.UI.Image>() : null;
var cam = Camera.main; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(1, 0, 1, 1);
var ids = new System.Collections.Generic.List<string>();
foreach (var r in UnityEngine.Object.FindObjectsOfType<Renderer>()) { if (!r.enabled) continue; var isCust = keep.Contains(r.transform.root.name);
  var isShelf = r.GetComponentInParent<MoneyFlipClock>() != null || r.GetComponentInParent<CandyJar>() != null || r.name.StartsWith("Pot") || (r.transform.parent != null && r.transform.parent.name.StartsWith("Pot"));
  bool hide = MODE == "cust" ? !isCust : MODE == "table" ? (isCust || isShelf) : isCust;
  if (hide) { r.enabled = false; ids.Add(r.GetInstanceID().ToString()); } }
var uiOff = new System.Collections.Generic.List<string>();
if (MODE != "room" && canvas != null) foreach (var g in canvas.GetComponentsInChildren<UnityEngine.UI.Graphic>()) if (g.enabled && (MODE == "cust" || g.transform == bg)) { g.enabled = false; uiOff.Add(g.GetInstanceID().ToString()); }
System.IO.File.WriteAllText("/private/tmp/claude-501/-Users-betzthebest-Desktop-Sept/c05bd4d2-0273-4302-9b33-b11067dce214/scratchpad/cabin/lay/off_ids.txt", string.Join(",", ids) + "|" + string.Join(",", uiOff));
return MODE + " hidden " + ids.Count + " ui " + uiOff.Count;
