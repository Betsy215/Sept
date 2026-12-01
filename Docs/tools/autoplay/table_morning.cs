// r35 play test: the table in the arranging phase. Reports which foods overlap (the table's Ready is greyed while any does);
// with FIX true it moves each overlapping movable food to the nearest place the drag rule allows, as a player would by
// dragging it there. Token: FIX (true / false).
var sb = new System.Text.StringBuilder("TB|");
var g = UnityEngine.Object.FindObjectOfType<GamePhaseManager>(); var table = UnityEngine.Object.FindObjectOfType<TableLayer>();
if (g == null || table == null) return "TB|no table";
var m = typeof(DraggableFood).GetMethod("CheckOverlapAtPosition", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
var all = UnityEngine.Object.FindObjectsOfType<DraggableFood>(); var over = new System.Collections.Generic.List<DraggableFood>();
foreach (var d in all) if (d.gameObject.activeInHierarchy && d.HasOverlap()) over.Add(d);
sb.Append("overlap "); if (over.Count == 0) sb.Append("-"); foreach (var d in over) sb.Append(d.name + "@" + ((Vector2)d.transform.position).ToString("F2") + " ");
if (!FIX || over.Count == 0) return sb.ToString();
var b = table.InteractiveBounds; sb.Append("|moved ");
foreach (var d in over)
{
    if (FixedStation.IsFixed(d.GetComponent<ServeableItem>()) || !d.HasOverlap()) continue;   // the station stays: the other food moves
    var start = d.transform.position; Vector3? best = null; var bestD = float.MaxValue;
    for (var y = b.max.y; y >= b.min.y; y -= 0.125f)
        for (var x = b.min.x; x <= b.max.x; x += 0.125f)
        {
            var p = table.ClampToTableBounds(new Vector3(x, y, start.z));
            if (Mathf.Abs(p.x - x) > 0.01f || Mathf.Abs(p.y - y) > 0.01f) continue;
            var dd = ((Vector2)(p - start)).sqrMagnitude; if (dd >= bestD) continue;
            if (!(bool)m.Invoke(d, new object[] { p })) { best = p; bestD = dd; }
        }
    if (best == null) { sb.Append(d.name + ":no free place "); continue; }
    d.SetRestPosition(best.Value); sb.Append(d.name + "->" + ((Vector2)best.Value).ToString("F2") + " ");
}
g.OnItemOverlapChanged();
var still = 0; foreach (var d in all) if (d.gameObject.activeInHierarchy && d.HasOverlap()) still++;
sb.Append("|still overlapping " + still);
return sb.ToString();
