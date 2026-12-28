// 24 Dec 2026 robot run: ONE action of a chapter 3 day, like a player's tap (this clone only).
// BAKEMODE 0 careful (bakes ahead when a tray is down to one, keeps a cocoa ready), 1 good (bakes when a tray is empty),
// 2 average (goes to the kitchen only when the cookie or the drink needed is out). SPOILNOW true: the next first cream is a wrong one.
var lm = UnityEngine.Object.FindObjectOfType<LevelManager>(); if (lm == null) return "C|noLM";
if (lm.levelCompletePanel != null && lm.levelCompletePanel.activeSelf) return "C|done";
var p = Chapter3Proto.Instance; if (p == null) return "C|noC3";
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static;
var T = typeof(Chapter3Proto);
System.Func<string, object> F = n => T.GetField(n, BF).GetValue(p);
var st = p.State();
var parts = st.Split(new[] { " | " }, System.StringSplitOptions.None);
var h = parts[0].Split(' ');
var running = h[1] == "True"; var shapes = int.Parse(h[5]); var trayS = h[7].Split(',');
var tool = int.Parse(h[15]); var milk = int.Parse(h[17]); var cocoa = int.Parse(h[19]); var mugs = h[21];
var boardS = new[] { h[9], h[10] };
var clock = (float)F("clock"); var hold = (bool)F("tutHold"); var milkHeld = (bool)F("milkHeld");
var dirty = (bool[])F("dirty"); var cleaning = (bool[])F("cleaning");
var sc = lm.scoreManager; var tips = sc != null ? sc.PaidTipsToday : 0f;
var sg = F("standing"); var since = sg != null ? (float)sg.GetType().GetField("since").GetValue(sg) : -1f;
var gsd = parts[1].Substring(6);
var OT = "|t " + clock.ToString("F1") + "|tips " + tips.ToString("F0") + "|#O " + (gsd != "-" && gsd.Contains(" waits ") ? since.ToString("F2") + "," + gsd.Substring(gsd.IndexOf('[')) : "-");
if (!running) return "C|notrunning" + OT;
if (hold) return "C|held" + OT;
var ksm = KitchenSceneManager.Instance; var kOpen = ksm != null && ksm.IsKitchenOpen;
var baking = OvenKitchenBase.IsRecipeBaking("Cookies");
var cocoaOn = Chapter3Proto.CocoaOpen; var mode = BAKEMODE;
var names = new[] { "tree", "mitten", "man", "cabin" };
var tapSeat = T.GetMethod("TapSeat", BF);
// one kitchen visit starts each oven once (13:27 fix: a slow player's round of the ovens takes longer than a bake,
// so "any idle oven" never ran out and the robot stayed in the kitchen for the rest of the day)
var visit = (System.AppDomain.CurrentDomain.GetData("c3visit") as string) ?? "";
if (!kOpen && visit != "") { System.AppDomain.CurrentDomain.SetData("c3visit", ""); visit = ""; }
if (kOpen)
{
    var any = 0;
    foreach (var o in UnityEngine.Object.FindObjectsOfType<OvenKitchenBase>())
    {
        if (o == null || !o.gameObject.activeInHierarchy || o.gameObject.scene.name != "KitchenScene") continue;
        any++; if (!o.owned || o.IsBaking || visit.Contains("<" + o.name + ">")) continue;
        System.AppDomain.CurrentDomain.SetData("c3visit", visit + "<" + o.name + ">");
        o.StartBake("Cookies"); return "C|bake|" + o.name + OT;
    }
    if (any == 0) return "C|kwait" + OT;
    if (milk <= 2 && !visit.Contains("<bigmilk>")) { System.AppDomain.CurrentDomain.SetData("c3visit", visit + "<bigmilk>"); p.TapBig(1); return "C|bigmilk" + OT; }
    if (cocoaOn && cocoa <= 2 && !visit.Contains("<bigcocoa>")) { System.AppDomain.CurrentDomain.SetData("c3visit", visit + "<bigcocoa>"); p.TapBig(2); return "C|bigcocoa" + OT; }
    System.AppDomain.CurrentDomain.SetData("c3visit", "");
    ksm.CloseKitchen(); return "C|kclose" + OT;
}
// the window seats: their drink, then the table to clean
for (var s = 0; s < 2; s++)
{
    var gs = parts[2 + s].Substring(6);
    if (gs == "-" || !gs.Contains(" waits ")) continue;
    var items = gs.Substring(gs.IndexOf('[') + 1).TrimEnd(']').Split(' ');
    var wantsMilk = System.Array.IndexOf(items, "milk") >= 0; var wantsCocoa = System.Array.IndexOf(items, "cocoa") >= 0;
    if (wantsMilk)
    {
        if (milk <= 0) { ksm.OpenKitchen(); return "C|kopen|milk" + OT; }
        if (!milkHeld) { p.TapDrink(1); return "C|milkpick" + OT; }
        tapSeat.Invoke(p, new object[] { s }); return "C|milkserve" + OT;
    }
    if (wantsCocoa)
    {
        if (mugs.Contains("F")) { tapSeat.Invoke(p, new object[] { s }); return "C|cocoaserve" + OT; }
        if (!mugs.Contains("S"))
        {
            if (cocoa <= 0) { ksm.OpenKitchen(); return "C|kopen|cocoa" + OT; }
            p.TapCocoa(-1); return "C|cocoamake" + OT;
        }
    }
}
for (var s = 0; s < 2; s++) if (dirty[s] && !cleaning[s]) { tapSeat.Invoke(p, new object[] { s }); return "C|clean|" + s + OT; }
// the counter: the cookies of the standing customer, one at a time
if (gsd != "-" && gsd.Contains(" waits "))
{
    var items = gsd.Substring(gsd.IndexOf('[') + 1).TrimEnd(']').Split(' ');
    var open = new System.Collections.Generic.List<string>(); foreach (var it in items) if (it.Length > 0 && it[0] != '+' && it.Contains(":")) open.Add(it);
    if (open.Count > 0)
    {
        string target = null; var slot = -1;
        for (var b = 0; b < 2 && target == null; b++)
        {
            if (boardS[b] == "-") continue;
            var cs = boardS[b].Substring(0, boardS[b].IndexOf(':')); var cst = boardS[b].Substring(boardS[b].IndexOf(':') + 1);
            foreach (var it in open) { var ish = it.Substring(0, it.IndexOf(':')); var ist = it.Substring(it.IndexOf(':') + 1); if (ish == cs && ist.StartsWith(cst)) { target = it; slot = b; break; } }
        }
        if (target == null)
        {
            // a cookie nobody at the counter wants (a spoiled one): the trash can, then the cookie
            for (var b = 0; b < 2; b++) if (boardS[b] != "-") { if (tool != 8) { p.TapTool(8); return "C|trashtool" + OT; } p.TapBoard(b); return "C|trash|" + boardS[b] + OT; }
            var shape = System.Array.IndexOf(names, open[0].Substring(0, open[0].IndexOf(':')));
            if (shape >= 0 && int.Parse(trayS[shape]) > 0) { p.TapTray(shape); return "C|tray|" + names[shape] + OT; }
            if (baking) return "C|waitbake" + OT;
            ksm.OpenKitchen(); return "C|kopen|bake" + OT;
        }
        var have = boardS[slot].Substring(boardS[slot].IndexOf(':') + 1); var want = target.Substring(target.IndexOf(':') + 1);
        if (have.Length >= want.Length)
        {
            // finished: nothing in the hand that it could still take, then the tap serves it
            if (tool == 8) { p.TapTool(8); return "C|tooldown" + OT; }
            if (tool >= 0 && have.IndexOf(tool < 7 ? (char)('0' + tool) : 'j') < 0) { p.TapTool(tool); return "C|tooldown" + OT; }
            p.TapBoard(slot); return "C|serve|" + target + OT;
        }
        var next = want[have.Length]; var t = next == 'j' ? 7 : next - '0'; var spoiled = false;
        if (SPOILNOW && have.Length == 0)
        {
            var creamOn = T.GetMethod("CreamOn", BF);
            for (var b = 0; b < 7; b++) if (want.IndexOf((char)('0' + b)) < 0 && (bool)creamOn.Invoke(p, new object[] { b })) { t = b; spoiled = true; break; }
        }
        if (tool != t) { p.TapTool(t); return "C|tool|" + t + OT; }
        p.TapBoard(slot);
        var secs = 0.2f + (t == 7 ? Chapter3Proto.SprinkleSeconds : have.Length == 0 ? Chapter3Proto.FloodSeconds : Chapter3Proto.PipeSeconds);
        return "C|cream|" + secs.ToString("F2") + "|" + (spoiled ? "spoiled" : "ok") + OT;
    }
}
// nothing to serve: what a careful or a good player prepares
if (mode <= 1 && !baking)
{
    var min = 99; for (var k = 0; k < shapes; k++) min = System.Math.Min(min, int.Parse(trayS[k]));
    if (min <= (mode == 0 ? 1 : 0)) { ksm.OpenKitchen(); return "C|kopen|ahead" + OT; }
}
if (mode == 0 && milk <= 1) { ksm.OpenKitchen(); return "C|kopen|milkahead" + OT; }
if (mode == 0 && cocoaOn && !mugs.Contains("F") && !mugs.Contains("S"))
{
    if (cocoa > 0) { p.TapCocoa(-1); return "C|cocoamake|ahead" + OT; }
    ksm.OpenKitchen(); return "C|kopen|cocoaahead" + OT;
}
return "C|idle" + OT;
