// r35 play test: the kitchen as a player meets it each morning (it must be open: the game asks for a Ready there too).
// Reports the pieces that are red on arrival; when FIX is true, drags each red piece to a free counter place with the
// real drag calls, as a player would, and reports what is left red.
var t = typeof(KitchenArrange); var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static;
var areaGo = GameObject.Find("Arrange"); if (areaGo == null) return "K|no kitchen";
var pieces = t.GetField("pieces", BF).GetValue(null) as System.Collections.IList; var working = t.GetField("working", BF).GetValue(null) as System.Collections.Generic.Dictionary<string, Vector2>;
var red = new System.Collections.Generic.List<string>(); var byName = new System.Collections.Generic.Dictionary<string, object>();
foreach (var p in pieces) { var def = p.GetType().GetField("def").GetValue(p); var name = (string)def.GetType().GetField("name").GetValue(def); byName[name] = p; if ((bool)p.GetType().GetField("red").GetValue(p)) red.Add(name + "@" + working[name].ToString("F3")); }
var tags = new System.Collections.Generic.List<string>();
foreach (var r in Resources.FindObjectsOfTypeAll<RectTransform>()) if (r.name == "NewTag" && r.gameObject.scene.name == "KitchenScene" && r.gameObject.activeInHierarchy) tags.Add(r.parent.name);
var outp = "K|anyRed " + KitchenArrange.AnyRed + "|red " + (red.Count == 0 ? "-" : string.Join(",", red.ToArray())) + "|new " + (tags.Count == 0 ? "-" : string.Join(",", tags.ToArray()));
if (!FIX || red.Count == 0) return outp;
var area = areaGo.GetComponent<RectTransform>(); var cam = area.GetComponentInParent<Canvas>().rootCanvas.worldCamera;
System.Func<Vector2, Vector2> scr = share => { var rr = area.rect; var w = area.TransformPoint(new Vector3(rr.xMin + share.x * rr.width, rr.yMin + share.y * rr.height, 0f)); return RectTransformUtility.WorldToScreenPoint(cam, w); };
var free = t.GetMethod("FreeTableSpot", BF); var moved = "";
foreach (var name in new[] { "chouxplate", "mixer", "cutboard", "basket", "cake", "whisk", "Blender", "coffee", "juice" })
{
    if (!KitchenArrange.AnyRed) break;
    if (!byName.ContainsKey(name) || !(bool)byName[name].GetType().GetField("red").GetValue(byName[name])) continue;
    var args = new object[] { byName[name], null }; var ok = (bool)free.Invoke(null, args); if (!ok) { moved += " " + name + ":no free spot"; continue; }
    var to = (Vector2)args[1]; var e = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current);
    e.position = scr(working[name]); KitchenArrange.BeginDrag(name, e); e.position = scr(Vector2.Lerp(working[name], to, 0.5f)); KitchenArrange.Drag(name, e); e.position = scr(to); KitchenArrange.Drag(name, e); KitchenArrange.EndDrag(name);
    moved += " " + name + "->" + working[name].ToString("F3");
}
return outp + "|moved" + moved + "|anyRed after " + KitchenArrange.AnyRed;
