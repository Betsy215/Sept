// r35 (30 Nov 2026): the preview's kitchen part: arranging time, the kitchen opened, the new decorations wearing NEW and
// glowing, then a piece (NAME) picked up and moved to (TOU, TOV) of the kitchen picture as a finger would (the real drag
// calls, one small step a frame), and set down. 30 fps fixed game time, PNG frames into Captures/rec_karr/kitchen.
// Run in GameSceneOne during the arrangement phase, menu book closed.
var lm = UnityEngine.Object.FindObjectOfType<LevelManager>(); if (lm == null) return "no LevelManager";
var dir = System.IO.Path.Combine(Application.dataPath, "../Captures/rec_karr/kitchen"); System.IO.Directory.CreateDirectory(dir);
int frame = 0; bool recording = false;
System.Collections.IEnumerator Rec()
{
    while (lm != null)
    {
        yield return new WaitForEndOfFrame();
        if (!recording) continue;
        ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(dir, "f" + (frame++).ToString("D5") + ".png"));
    }
}
System.Collections.IEnumerator Run()
{
    Time.captureFramerate = 30;
    lm.StartCoroutine(Rec());
    recording = true; yield return new WaitForSeconds(0.4f);
    KitchenSceneManager.Instance.OpenKitchen(); yield return new WaitForSeconds(2.6f);
    var areaGo = GameObject.Find("Arrange"); var note = "no Arrange";
    if (areaGo != null)
    {
        var area = areaGo.GetComponent<RectTransform>(); var cam = area.GetComponentInParent<Canvas>().rootCanvas.worldCamera;
        System.Func<Vector2, Vector2> scr = share => { var r = area.rect; var w = area.TransformPoint(new Vector3(r.xMin + share.x * r.width, r.yMin + share.y * r.height, 0f)); return RectTransformUtility.WorldToScreenPoint(cam, w); };
        var working = (System.Collections.Generic.Dictionary<string, Vector2>)typeof(KitchenArrange).GetField("working", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).GetValue(null);
        if (working.ContainsKey("NAME"))
        {
            var from = working["NAME"]; var to = new Vector2(TOU, TOV); var e = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current);
            e.position = scr(from); KitchenArrange.BeginDrag("NAME", e); yield return new WaitForSeconds(0.2f);
            // straight down into the cabinet first (quick: over the counter's front edge the piece shows red, the game's "not
            // here"), then along inside it: the first take went diagonally over the mixer and both stayed red for half a second
            var mid = new Vector2(from.x, to.y);
            for (var t = 0f; t < 1f; t += Time.deltaTime / 0.45f) { e.position = scr(Vector2.Lerp(from, mid, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t)))); KitchenArrange.Drag("NAME", e); yield return null; }
            for (var t = 0f; t < 1f; t += Time.deltaTime / 0.75f) { e.position = scr(Vector2.Lerp(mid, to, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t)))); KitchenArrange.Drag("NAME", e); yield return null; }
            e.position = scr(to); KitchenArrange.Drag("NAME", e); yield return new WaitForSeconds(0.25f);
            KitchenArrange.EndDrag("NAME");
            note = "NAME " + from + " -> " + working["NAME"] + " anyRed " + KitchenArrange.AnyRed;
        }
        else note = "no piece NAME; pieces: " + string.Join(",", new System.Collections.Generic.List<string>(working.Keys).ToArray());
    }
    yield return new WaitForSeconds(1.3f);
    recording = false; yield return null; yield return null;
    Time.captureFramerate = 0;
    System.IO.File.WriteAllText(System.IO.Path.Combine(Application.dataPath, "../Captures/rec_karr/done.txt"), "done " + frame + " | " + note);
}
lm.StartCoroutine(Run()); return "recording the kitchen arranging";
