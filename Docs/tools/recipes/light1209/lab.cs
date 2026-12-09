// Night light lab (9 Dec 2026): editor preview only, run in play mode on a frozen night with the lamp lit. Hides
// NightLight's own sheet / warm pool / air glow and builds a replacement from the numbers below. __X__ are filled by run.py.
float DARK = __DARK__f, ITEMDARK = __ITEMDARK__f, RX = __RX__f, RY = __RY__f, CY = __CY__f, POW = __POW__f, WARM = __WARM__f;
float BEAM = __BEAM__f, HALO = __HALO__f, CUSTDIM = __CUSTDIM__f, CUSTWARM = __CUSTWARM__f, SHADOW = __SHADOW__f, TOPGRAD = __TOPGRAD__f, FLOOR = __FLOOR__f, RESET = __RESET__f, EDGE = __EDGE__f, KEEPLAMP = __KEEPLAMP__f, CORE = __CORE__f, WR = __WR__f, WG = __WG__f, WB = __WB__f;
var nl = UnityEngine.Object.FindObjectOfType<NightLight>(); if (nl == null) return "no NightLight";
var FL = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
var old = GameObject.Find("LightLab"); if (old != null) UnityEngine.Object.DestroyImmediate(old);
var people = new System.Collections.Generic.List<SpriteRenderer>();
foreach (var c in UnityEngine.Object.FindObjectsOfType<CustomerController>()) people.AddRange(c.GetComponentsInChildren<SpriteRenderer>());
var yoga = UnityEngine.Object.FindObjectOfType<YogaHire>(); if (yoga != null) foreach (var r in yoga.GetComponentsInChildren<SpriteRenderer>()) if (r.name == "Back" || r.name == "Front") people.Add(r);
var blk0 = new MaterialPropertyBlock(); foreach (var r in people) { r.GetPropertyBlock(blk0); blk0.SetColor("_Color", Color.white); r.SetPropertyBlock(blk0); }
nl.enabled = RESET > 0f;
foreach (var n in new[] { "sheet", "warm", "air", "halo" }) { var r = typeof(NightLight).GetField(n, FL).GetValue(nl) as SpriteRenderer; if (r != null) r.enabled = RESET > 0f || (KEEPLAMP > 0f && (n == "halo" || n == "air")); }
if (RESET > 0f) { typeof(NightLight).GetField("nextScan", FL).SetValue(nl, 0f); typeof(NightLight).GetField("lastK", FL).SetValue(nl, -1f); ((System.Collections.IDictionary)typeof(NightLight).GetField("tinted", FL).GetValue(nl)).Clear(); return "reset: the game's own light"; }
var lab = new GameObject("LightLab").transform;
var clothSr = GameObject.Find("TableCloth").GetComponent<SpriteRenderer>(); var cloth = clothSr.bounds; var clothTop = cloth.max.y;
foreach (var n in new[] { "ClothFront", "ClothBack" }) { var g = GameObject.Find(n); if (g != null && g.GetComponent<SpriteRenderer>() != null) cloth.Encapsulate(g.GetComponent<SpriteRenderer>().bounds); }
var fixture = typeof(NightLight).GetField("fixture", FL).GetValue(nl) as SpriteRenderer;
var lampX = fixture.bounds.center.x; var lampY = fixture.bounds.min.y + 0.12f;
float px0 = clothSr.bounds.center.x, py0 = clothTop - CY * clothSr.bounds.size.y;
var add = new Material(Shader.Find("Legacy Shaders/Particles/Additive"));
var navy = new Color(0.05f, 0.06f, 0.20f); var warmC = new Color(WR, WG, WB); var nightTint = new Color(0.40f, 0.44f, 0.68f);
System.Func<float, float, float> L = (x, y) =>
{
    var dx = (x - px0) / RX; var dy = (y - py0) / RY; var d = Mathf.Sqrt(dx * dx + dy * dy);
    var pool = Mathf.Exp(-Mathf.Pow(d, POW)); if (CORE > 0f) pool = (1f - CORE) * pool + CORE * Mathf.Exp(-Mathf.Pow(d / 0.5f, 2f));
    if (TOPGRAD > 0f) { var t = Mathf.Clamp01((clothTop - y) / (cloth.size.y * TOPGRAD)); pool = Mathf.Max(pool, 0f) * 0f + (1f - Mathf.SmoothStep(0f, 1f, t)) * Mathf.Exp(-Mathf.Pow(Mathf.Abs(x - px0) / (RX * 1.6f), 2f)); }
    return Mathf.Clamp01(FLOOR + (1f - FLOOR) * pool);
};
System.Func<string, Sprite, string, int, Material, SpriteRenderer> Mk = (name, s, layer, order, mat) =>
{
    var go = new GameObject(name); go.transform.SetParent(lab, false); var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = s; sr.sortingLayerName = layer; sr.sortingOrder = order; if (mat != null) sr.sharedMaterial = mat; return sr;
};
int W = 160, H = Mathf.RoundToInt(160 * cloth.size.y / cloth.size.x);
System.Func<System.Func<float, float, Color>, Sprite> Tex = f =>
{
    var tex = new Texture2D(W, H, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear }; var px = new Color[W * H];
    for (var y = 0; y < H; y++) for (var x = 0; x < W; x++) px[y * W + x] = f(cloth.min.x + (x + 0.5f) / W * cloth.size.x, cloth.min.y + (y + 0.5f) / H * cloth.size.y);
    tex.SetPixels(px); tex.Apply(); return Sprite.Create(tex, new Rect(0, 0, W, H), new Vector2(0.5f, 0.5f), W / cloth.size.x, 0, SpriteMeshType.FullRect);
};
// 1. the night on the cloth: navy, open where the light falls
var sheet = Mk("Sheet", Tex((x, y) => new Color(navy.r, navy.g, navy.b, DARK * (1f - L(x, y)))), "Table", 2, null); sheet.transform.position = cloth.center;
// 2. the warm light itself, added over the cloth and everything on it
if (WARM > 0f) { var w = Mk("Warm", Tex((x, y) => { var k = WARM * L(x, y) * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((clothTop - y) / 0.35f + (TOPGRAD > 0f ? 1f : 0f))); return new Color(warmC.r * k, warmC.g * k, warmC.b * k, 1f); }), "FoodItems", 60, add); w.transform.position = cloth.center; }
// 3. everything standing on the table gets the night, less inside the light
var foodLayer = SortingLayer.NameToID("FoodItems"); var shadows = new System.Collections.Generic.List<Vector4>(); var shadowSize = new System.Collections.Generic.List<Vector3>(); var block = new MaterialPropertyBlock(); int items = 0, custs = 0;
var all = UnityEngine.Object.FindObjectsOfType<SpriteRenderer>();
foreach (var sr in all)
{
    if (sr.transform.IsChildOf(lab) || sr.transform.IsChildOf(nl.transform) || sr.sprite == null) continue;
    var bb = sr.bounds;
    if (sr.sortingLayerID == foodLayer)
    {
        var d = ITEMDARK * (1f - L(bb.center.x, bb.min.y + 0.15f * bb.size.y));
        sr.GetPropertyBlock(block); block.SetColor("_Color", Color.Lerp(Color.white, nightTint, d)); sr.SetPropertyBlock(block); items++;
        if (SHADOW > 0f && bb.size.y > 0.25f && bb.size.y < 2.5f && sr.enabled && sr.gameObject.activeInHierarchy && sr.color.a > 0.5f)
        {
            var b = new Vector2(bb.center.x, bb.min.y + 0.10f * bb.size.y); var v = b - new Vector2(lampX, clothTop + 1.2f); var dist = v.magnitude; v /= Mathf.Max(0.001f, dist);
            var len = bb.size.y * Mathf.Clamp(0.30f + 0.10f * dist, 0.3f, 0.8f); var wid = bb.size.x * 0.85f;
            shadows.Add(new Vector4(b.x + v.x * len * 0.6f, b.y + v.y * len * 0.6f, Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg, 0f)); shadowSize.Add(new Vector3(len * 1.15f + wid * 0.35f, wid * 0.62f, SHADOW * (0.45f + 0.55f * L(b.x, b.y))));
        }
    }
}
foreach (var sr in people)
{
    if (CUSTDIM <= 0f || sr.sprite == null) continue; var bb = sr.bounds;
    var near = Mathf.Exp(-Mathf.Pow(Mathf.Abs(bb.center.x - lampX) / 1.8f, 2f));
    sr.GetPropertyBlock(block); block.SetColor("_Color", Color.Lerp(Color.white, new Color(0.52f, 0.56f, 0.80f), CUSTDIM * (1f - 0.55f * near))); sr.SetPropertyBlock(block); custs++;
}
// 4. glow: one soft round texture
var gt = new Texture2D(96, 96, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; var gp = new Color[96 * 96];
for (var y = 0; y < 96; y++) for (var x = 0; x < 96; x++) { var dx = (x + 0.5f - 48f) / 48f; var dy = (y + 0.5f - 48f) / 48f; var d2 = dx * dx + dy * dy; var a = Mathf.Exp(-3.2f * d2) * Mathf.Clamp01((1f - Mathf.Sqrt(d2)) * 3f); gp[y * 96 + x] = new Color(a, a, a, 1f); }
gt.SetPixels(gp); gt.Apply(); var glow = Sprite.Create(gt, new Rect(0, 0, 96, 96), new Vector2(0.5f, 0.5f), 48f);
if (HALO > 0f) { var h = Mk("Halo", glow, "FoodItems", 69, add); h.transform.position = new Vector3(lampX, lampY, 0f); h.transform.localScale = new Vector3(1.5f, 1.5f, 1f); h.color = new Color(1f * HALO, 0.80f * HALO, 0.48f * HALO, 1f);
    var h2 = Mk("HaloCore", glow, "FoodItems", 71, add); h2.transform.position = new Vector3(lampX, lampY - 0.02f, 0f); h2.transform.localScale = new Vector3(0.45f, 0.35f, 1f); h2.color = new Color(1f * HALO, 0.92f * HALO, 0.70f * HALO, 1f); }
var st = new Texture2D(64, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; var sp = new Color[64 * 64];
for (var y = 0; y < 64; y++) for (var x = 0; x < 64; x++) { var dx = (x + 0.5f - 32f) / 32f; var dy = (y + 0.5f - 32f) / 32f; var d2 = dx * dx + dy * dy; sp[y * 64 + x] = new Color(1f, 1f, 1f, Mathf.Exp(-2.6f * d2) * Mathf.Clamp01((1f - Mathf.Sqrt(d2)) * 3f)); }
st.SetPixels(sp); st.Apply(); var soft = Sprite.Create(st, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f), 32f);
for (var i = 0; i < shadows.Count; i++) { var sh = Mk("Shadow", soft, "Table", 3, null); sh.transform.position = new Vector3(shadows[i].x, shadows[i].y, 0f); sh.transform.rotation = Quaternion.Euler(0f, 0f, shadows[i].z); sh.transform.localScale = new Vector3(shadowSize[i].x, shadowSize[i].y, 1f); sh.color = new Color(0.03f, 0.04f, 0.14f, shadowSize[i].z); }
if (CUSTWARM > 0f) { var c = Mk("CustWarm", glow, "Default", 50, add); c.transform.position = new Vector3(lampX, clothTop + 0.9f, 0f); c.transform.localScale = new Vector3(2.6f, 1.6f, 1f); c.color = new Color(1f * CUSTWARM, 0.74f * CUSTWARM, 0.42f * CUSTWARM, 1f); }
// 5. the beam: a soft cone from the lamp down to the pool
if (BEAM > 0f)
{
    int bw = 128, bh = 192; var bt = new Texture2D(bw, bh, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; var bp = new Color[bw * bh];
    float top = lampY, bot = py0 + RY * 0.15f, wTop = 0.16f, wBot = RX * 1.05f, width = wBot * 2f;
    for (var y = 0; y < bh; y++) for (var x = 0; x < bw; x++)
    {
        var v = (y + 0.5f) / bh; var hw = Mathf.Lerp(wBot, wTop, v) / wBot; var u = Mathf.Abs((x + 0.5f) / bw * 2f - 1f) / hw;
        var a = Mathf.Exp(-Mathf.Pow(u, EDGE) * 1.6f) * Mathf.Clamp01((1.3f - u) * 3f) * Mathf.SmoothStep(0f, 1f, v / 0.3f) * (0.45f + 0.55f * v) * BEAM;
        bp[y * bw + x] = new Color(1f * a, 0.80f * a, 0.50f * a, 1f);
    }
    bt.SetPixels(bp); bt.Apply();
    var bs = Sprite.Create(bt, new Rect(0, 0, bw, bh), new Vector2(0.5f, 1f), bh / (top - bot), 0, SpriteMeshType.FullRect);
    var beam = Mk("Beam", bs, "FoodItems", 61, add); beam.transform.position = new Vector3(lampX, top, 0f); beam.transform.localScale = new Vector3(width / (bw / (bh / (top - bot))), 1f, 1f);
}
return "lab: items " + items + " customers " + custs + " cloth " + cloth.size + " lamp " + lampX.ToString("F2") + "," + lampY.ToString("F2") + " pool " + px0.ToString("F2") + "," + py0.ToString("F2");
