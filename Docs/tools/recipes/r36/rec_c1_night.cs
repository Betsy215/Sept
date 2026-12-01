// r36 (1 Dec 2026): a real chapter 1 night for the preview (owner: "in the video i don't see a night view"; r35's night part
// was dusk: the recorder set the clock to 10 % left and the 3 s per stage fade had not reached night). Here the night is
// forced from the day's start (DayNightTint.ForceStage, editor captures only), customers are served unrecorded until the
// sky is dark and the Night Light has dropped and settled, then section "night" is recorded. From r35/rec_c1_open.cs:
// r35 (30 Nov 2026): r28/rec_c1.cs that starts the day itself and records its first seconds as section "open" (the day board).
// 26.11.22 version (15 November 2026): the kitchen part goes through the pull handle. From r26/rec_c1.cs:
// Records a chapter 1 day for the store preview (26 October 2026, owner: "for the video, we should have both chapter 1 and chapter 2"); made from rec_c2.cs: 30 fps fixed game time (Time.captureFramerate), one
// PNG per frame into Captures/rec_c2/<section>/fNNNNN.png. Sections: serve (orders served through the real taps, glasses,
// scoops, bowls), waffle (a bake with its steam), candy (a candy to a customer), kitchen (the blender), night.
// Run after c2_session.cs + done.cs at the Preview886 game view size.
var lm = UnityEngine.Object.FindObjectOfType<LevelManager>(); if (lm == null) return "no LevelManager";
var os = UnityEngine.Object.FindObjectOfType<OrderSystem>(); var st = UnityEngine.Object.FindObjectOfType<IceCreamStation>(); var jar = UnityEngine.Object.FindObjectOfType<CandyJar>();
var FL = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
var ROOT = System.IO.Path.Combine(Application.dataPath, "../Captures/rec_c1n");   // the run script clears the folder (the bridge blocks deletes)
var dishes = st != null ? (System.Collections.IList)typeof(IceCreamStation).GetField("dishes", FL).GetValue(st) : new System.Collections.ArrayList();
System.Func<object, bool> bw = d => (bool)d.GetType().GetField("waffle").GetValue(d);
System.Func<object, int> sc = d => ((System.Collections.ICollection)d.GetType().GetField("flavours").GetValue(d)).Count;
var ev = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current);
string section = "serve"; int frame = 0; bool recording = false;
System.Collections.IEnumerator Rec()
{
    while (lm != null)
    {
        yield return new WaitForEndOfFrame();
        if (!recording) continue;
        var dir = System.IO.Path.Combine(ROOT, section); System.IO.Directory.CreateDirectory(dir);
        ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(dir, "f" + (frame++).ToString("D5") + ".png"));
    }
}
System.Collections.IEnumerator Serve(string want)
{
    var bowl = want.IndexOf(IceCreamStation.WaffleLetter) >= 0; var letters = want.Replace(IceCreamStation.WaffleLetter.ToString(), "");
    foreach (var ch in letters) if (st.Left(IceCreamStation.Letters.IndexOf(ch)) <= 0) { st.RefillAll(); break; }
    var pick = -1; for (var i = 0; i < dishes.Count; i++) if (sc(dishes[i]) == 0 && bw(dishes[i]) == bowl) { pick = i; break; }
    if (pick < 0 && bowl) { if (!st.IsBakingWaffles) st.OnTap(IceCreamTap.Kind.Waffle, 0); var w = 0f; while (st.IsBakingWaffles && w < 12f) { w += Time.deltaTime; yield return null; } for (var i = 0; i < dishes.Count; i++) if (sc(dishes[i]) == 0 && bw(dishes[i])) { pick = i; break; } }
    if (pick < 0) { for (var i = 0; i < dishes.Count; i++) if (sc(dishes[i]) > 0 || bw(dishes[i]) != bowl) { st.OnTap(IceCreamTap.Kind.Dish, i); yield return new WaitForSeconds(0.3f); st.OnTap(IceCreamTap.Kind.Trash, i); yield return new WaitForSeconds(0.3f); break; } yield break; }
    st.OnTap(IceCreamTap.Kind.Dish, pick); yield return new WaitForSeconds(0.45f);
    foreach (var ch in letters) { st.OnTap(IceCreamTap.Kind.Section, IceCreamStation.Letters.IndexOf(ch)); yield return new WaitForSeconds(0.4f); }
    yield return new WaitForSeconds(0.3f); st.OnTap(IceCreamTap.Kind.Dish, pick); yield return new WaitForSeconds(0.5f);
}
System.Collections.IEnumerator Play(float seconds)
{
    var t = 0f;
    while (t < seconds)
    {
        var tv = os.GetCurrentOrderTypesWithVariants();
        if (tv.Count > 0)
        {
            var first = tv[0];
            if (st != null && first.StartsWith("IceCream:")) { var t0 = Time.time; yield return Serve(first.Substring(9)); t += Time.time - t0; continue; }
            foreach (var it in UnityEngine.Object.FindObjectsOfType<ServeableItem>())
            {
                if (it.GetFoodType() != first || !it.gameObject.activeInHierarchy) continue;
                var ri = it.GetComponent<RefillableItem>();
                if (ri != null) { var n = (int)typeof(RefillableItem).GetField("currentCount", FL).GetValue(ri); if (n <= 0) { ri.IncreaseCount(99); break; } }
                it.OnPointerDown(ev); it.OnPointerUp(ev); it.OnPointerClick(ev); break;
            }
        }
        yield return new WaitForSeconds(0.7f); t += 0.7f;
    }
}
System.Collections.IEnumerator Run()
{
    Time.captureFramerate = 30;
    lm.StartCoroutine(Rec());
    DayNightTint.ForceStage = 2f;
    var gpm = UnityEngine.Object.FindObjectOfType<GamePhaseManager>();
    typeof(GamePhaseManager).GetField("kitchenReady", FL).SetValue(gpm, true); gpm.OnDoneButtonClicked();
    yield return Play(SECONDS_BEFORE);
    var stage = DayNightTint.CurrentStage; var light = UnityEngine.Object.FindObjectOfType<NightLight>();
    section = "night"; frame = 0; recording = true; yield return Play(SECONDS_NIGHT); recording = false;
    Time.captureFramerate = 0; DayNightTint.ForceStage = -1f;
    System.IO.File.WriteAllText(System.IO.Path.Combine(ROOT, "done.txt"), "stage " + stage.ToString("F2") + " light " + (light != null && light.LightOn) + " owned " + NightLight.Owned);
}
lm.StartCoroutine(Run()); return "recording the night";
