// chapter 3 room preview (branch worktree-ch3-room, WallShelf.Place copied here for the main editor): the fixed items on
// the wall shelf, the kitchen handle out of the right edge by the lower board, Ready above the cloth's top
var FL = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
System.Func<float, float, Vector3> Spot = (u, v) => {
    var canvas = GameObject.Find("Canvas"); var bg = canvas.transform.Find("bg") as RectTransform; var c = new Vector3[4]; bg.GetWorldCorners(c);
    return new Vector3(Mathf.Lerp(c[1].x, c[2].x, u), Mathf.Lerp(c[1].y, c[0].y, v), 0f); };
float UpperV = 222f / 1376f, LowerV = 372f / 1376f, LeftU = 462f / 768f, RightU = 742f / 768f, EndGap = 0.06f;
var sb = new System.Text.StringBuilder();
var decor = GameObject.Find("TableDecor"); var clock = UnityEngine.Object.FindObjectOfType<MoneyFlipClock>();
// Ready: the branch puts it above the cloth's top instead of above the back row
var gpm = UnityEngine.Object.FindObjectOfType<GamePhaseManager>(); var tl = UnityEngine.Object.FindObjectOfType<TableLayer>();
if (gpm != null && gpm.GetCurrentPhase() == GamePhase.ARRANGEMENT && decor != null && GameObject.Find("r3ReadyMoved") == null) { new GameObject("r3ReadyMoved");
    var top0 = float.MinValue;
    foreach (var r in decor.GetComponentsInChildren<SpriteRenderer>()) if (r.enabled) top0 = Mathf.Max(top0, r.bounds.max.y);
    if (clock != null) foreach (var r in clock.GetComponentsInChildren<Renderer>()) if (r.enabled) top0 = Mathf.Max(top0, r.bounds.max.y);
    var db = typeof(GamePhaseManager).GetField("doneButton", FL).GetValue(gpm) as Component;
    if (db != null && tl != null) { var p = db.transform.position; p.y += tl.tableClothSprite.bounds.max.y - top0; db.transform.position = p; sb.Append("ready moved " + (tl.tableClothSprite.bounds.max.y - top0).ToString("F2") + "; "); }
}
var upper = Spot(LeftU, UpperV); var lower = Spot(LeftU, LowerV); var right = Spot(RightU, 0f).x - EndGap; var left = upper.x + EndGap;
var jar = UnityEngine.Object.FindObjectOfType<CandyJar>();
System.Func<SpriteRenderer, Vector2> Painted = r => {
    var sp = r.sprite; var tex = sp.texture; var tr = sp.textureRect; var px = tex.GetPixels32(); var tw = tex.width;
    int x0 = Mathf.RoundToInt(tr.x), y0 = Mathf.RoundToInt(tr.y), w = Mathf.RoundToInt(tr.width), h = Mathf.RoundToInt(tr.height); int lo = -1, hi = -1;
    for (var xx = x0; xx < x0 + w; xx++) for (var yy = y0; yy < y0 + h; yy++) if (px[yy * tw + xx].a >= 128) { if (lo < 0) lo = xx; hi = xx; break; }
    var unit = Mathf.Abs(r.transform.lossyScale.x) / sp.pixelsPerUnit; var rectLeft = r.transform.position.x - sp.pivot.x * unit;
    return new Vector2(rectLeft + (lo - sp.rect.x) * unit, rectLeft + (hi + 1 - sp.rect.x) * unit); };
System.Action<Transform[], Transform[], float> Spread = (moves, looks, line) => {
    var ms = new System.Collections.Generic.List<Transform>(); var rs = new System.Collections.Generic.List<SpriteRenderer>();
    for (var i = 0; i < moves.Length; i++) { if (moves[i] == null || looks[i] == null) continue; var sr = looks[i].GetComponent<SpriteRenderer>(); if (sr == null || sr.sprite == null || !looks[i].gameObject.activeInHierarchy) continue; ms.Add(moves[i]); rs.Add(sr); }
    var total = 0f; foreach (var r in rs) { var pp = Painted(r); total += pp.y - pp.x; }
    var gap = Mathf.Max(0.04f, (right - left - total) / (rs.Count + 1)); var x = left + gap;
    for (var i = 0; i < rs.Count; i++) { var pp = Painted(rs[i]); var p = ms[i].position; p.x += x - pp.x; p.y += line - TableBackRowAlign.VisibleBottom(rs[i]); ms[i].position = p; x += pp.y - pp.x + gap; sb.Append(rs[i].name + " w" + (pp.y - pp.x).ToString("F2") + " gap " + gap.ToString("F2") + ", "); }
};
var pot = decor != null ? decor.transform.Find("PotFlowers") : null; var green = decor != null ? decor.transform.Find("PotGreen") : null;
var hen = clock != null ? clock.transform.Find("Hen") : null;
Spread(new[] { pot, jar != null ? jar.transform : null }, new[] { pot, jar != null ? jar.transform : null }, upper.y);
Spread(new[] { green, clock != null ? clock.transform : null }, new[] { green, hen }, lower.y);
if (jar != null) jar.Rebase();
return sb.ToString();
