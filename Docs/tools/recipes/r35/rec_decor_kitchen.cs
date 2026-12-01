// r35 (30 Nov 2026): the preview's kitchen decoration moment, part 2: the next morning (arranging time) the kitchen is
// opened and the set just bought stands there with its NEW label and glow. 30 fps fixed game time, PNG frames into
// Captures/rec_decor/kitchen/fNNNNN.png. Run in GameSceneOne during the arrangement phase, menu book closed.
var lm = UnityEngine.Object.FindObjectOfType<LevelManager>(); if (lm == null) return "no LevelManager";
var dir = System.IO.Path.Combine(Application.dataPath, "../Captures/rec_decor/kitchen"); System.IO.Directory.CreateDirectory(dir);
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
    recording = true; yield return new WaitForSeconds(0.5f);
    KitchenSceneManager.Instance.OpenKitchen(); yield return new WaitForSeconds(4.0f);
    recording = false; yield return null; yield return null;
    Time.captureFramerate = 0;
    System.IO.File.WriteAllText(System.IO.Path.Combine(Application.dataPath, "../Captures/rec_decor/kitchen_done.txt"), "done " + frame);
}
lm.StartCoroutine(Run()); return "recording the kitchen with the new decoration";
