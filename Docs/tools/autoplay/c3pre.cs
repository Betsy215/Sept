// 24 Dec 2026 robot run: what stands before a chapter 3 day runs (cards, demos, the kitchen's Ready, the first-day
// tutorial), answered like a player, one thing per call.
var lm = UnityEngine.Object.FindObjectOfType<LevelManager>(); if (lm == null) return "P|noLM|" + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
var p = Chapter3Proto.Instance; if (p == null) return "P|noC3|dayOn " + Chapter3Proto.DayOn;
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static;
var T = typeof(Chapter3Proto);
System.Func<string, object> F = n => T.GetField(n, BF).GetValue(p);
if (RecipeCard.Running)
{
    var b = UnityEngine.GameObject.Find("RecipeCard");
    if (b != null)
    {
        var words = ""; foreach (var tx in b.GetComponentsInChildren<TMPro.TextMeshProUGUI>()) if (tx.name == "Title" || tx.name == "Name") words += tx.text.Replace("\n", " ") + " / ";
        var n = 0; foreach (var x in b.GetComponentsInChildren<UnityEngine.UI.Button>()) { x.onClick.Invoke(); n++; }
        if (n > 0) return "P|card|" + words;
    }
    return "P|cardwait|recipeDemo " + RecipeDemo.Running;
}
if (Chapter3Proto.DemoRunning) return "P|demo|" + Chapter3Proto.DemoLast;
if (Chapter3Proto.KitchenArranging)
{
    var rc = UnityEngine.GameObject.Find("Chapter3Ready"); UnityEngine.UI.Button rb = null;
    if (rc != null) foreach (var x in rc.GetComponentsInChildren<UnityEngine.UI.Button>()) rb = x;
    if (rb == null) return "P|arrange|noReady";
    if (!rb.interactable) return "P|arrange|red " + KitchenArrange.AnyRed;
    rb.onClick.Invoke(); return "P|ready";
}
if (DayBoard.Showing) return "P|board";
var hold = (bool)F("tutHold"); var tutCanvas = F("tutCanvas") as UnityEngine.GameObject;
if (tutCanvas != null || hold)
{
    var said = F("tutSaid") as string;
    var sheet = UnityEngine.GameObject.Find("TutorialTap");
    if (sheet != null) { foreach (var x in sheet.GetComponentsInChildren<UnityEngine.UI.Button>()) x.onClick.Invoke(); return "P|tut|sticker|" + said; }
    var target = F("tutTarget") as UnityEngine.RectTransform;
    if (target == null) return "P|tut|wait|" + said;
    if (target.name == "CleanMe")
    {
        var dirty = (bool[])F("dirty"); var cleaning = (bool[])F("cleaning");
        for (var s = 0; s < 2; s++) if (dirty[s] && !cleaning[s]) { T.GetMethod("TapSeat", BF).Invoke(p, new object[] { s }); return "P|tut|clean|" + said; }
        return "P|tut|cleaning|" + said;
    }
    var btn = target.GetComponent<UnityEngine.UI.Button>(); if (btn == null) btn = target.GetComponentInParent<UnityEngine.UI.Button>();
    if (btn != null) { btn.onClick.Invoke(); return "P|tut|tap " + target.name + "|" + said; }
    return "P|tut|notarget " + target.name + "|" + said;
}
return (bool)F("running") ? "P|go|" + p.State() : "P|wait|notrunning demos " + Chapter3Proto.DemosPlayed + " last [" + Chapter3Proto.DemoLast + "]";
