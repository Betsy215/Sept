// rec37.cs without local functions (the window-less editor's snippet compiler has none): the recorder hangs on
// EditorApplication.update and writes one picture per game frame (Time.frameCount), 30 frames a second of game time.
// SECTION, FRAMES as rec37.cs; FRAMES=0 resets. state.txt / done.txt as rec37.cs (recwait.py reads them).
var root37 = "/private/tmp/claude-501/s/505996376642/scratchpad/r38/rec37/"; var part = "SECTION"; int total = FRAMES;
var dir = root37 + part + "/"; var mark = root37 + "state.txt";
System.IO.Directory.CreateDirectory(dir);
if (total <= 0) { UnityEngine.Time.captureFramerate = 0; System.IO.File.WriteAllText(mark, "idle"); return "reset: captureFramerate 0, idle"; }
if (System.IO.File.Exists(mark) && System.IO.File.ReadAllText(mark).StartsWith("recording") && (System.DateTime.UtcNow - System.IO.File.GetLastWriteTimeUtc(mark)).TotalSeconds < 20.0) return "busy: " + System.IO.File.ReadAllText(mark);
if (!UnityEngine.Application.isPlaying) return "not in play mode";
int W = 1320, H = 2868, w = 540, h = 1173;
var big = new UnityEngine.RenderTexture(W, H, 24); var small = new UnityEngine.RenderTexture(w, h, 0);
var tex = new UnityEngine.Texture2D(w, h, UnityEngine.TextureFormat.RGB24, false);
var stamps = new System.Text.StringBuilder();
UnityEditor.EditorUtility.audioMasterMute = false;
var wav = new System.IO.FileStream(dir + "sound.f32", System.IO.FileMode.Create); int chans = UnityEngine.AudioSettings.speakerMode == UnityEngine.AudioSpeakerMode.Mono ? 1 : 2;
System.IO.File.WriteAllText(dir + "sound.txt", UnityEngine.AudioSettings.outputSampleRate + " " + chans);
var capGo = new UnityEngine.GameObject("CapCam"); UnityEngine.Object.DontDestroyOnLoad(capGo); var capCam = capGo.AddComponent<UnityEngine.Camera>(); capCam.enabled = false;
System.Action<int> shoot = k =>
{
    var cam = UnityEngine.Camera.main; if (cam == null) cam = UnityEngine.Object.FindObjectOfType<UnityEngine.Camera>();
    if (cam != null)   // no camera (between two scenes): the frame before is written again
    {
        var old = cam.targetTexture; cam.targetTexture = big; cam.Render();
        var others = new System.Collections.Generic.List<UnityEngine.Camera>(UnityEngine.Camera.allCameras); others.Sort((x, y) => x.depth.CompareTo(y.depth));
        foreach (var oc in others) { if (oc == cam || oc == capCam || !oc.enabled) continue; var ot = oc.targetTexture; oc.targetTexture = big; oc.Render(); oc.targetTexture = ot; }
        cam.targetTexture = old;
        capCam.CopyFrom(cam); capCam.clearFlags = UnityEngine.CameraClearFlags.Depth; capCam.cullingMask = 1 << 31; capCam.enabled = false;
        var moved = new System.Collections.Generic.List<UnityEngine.Canvas>(); var subs = new System.Collections.Generic.List<UnityEngine.GameObject>(); var lay = new System.Collections.Generic.List<int>();
        // the taped notes keep their place to the last digit: a moved note takes its new place for its home (TapedNote.Pose), and slid out of the picture while filmed (24 December 2026)
        var notes = UnityEngine.Object.FindObjectsOfType<TapedNote>(); var nr = new UnityEngine.RectTransform[notes.Length]; var np = new UnityEngine.Vector2[notes.Length]; var ns = new UnityEngine.Vector3[notes.Length];
        for (int n0 = 0; n0 < notes.Length; n0++) { nr[n0] = (UnityEngine.RectTransform)notes[n0].transform; np[n0] = nr[n0].anchoredPosition; ns[n0] = nr[n0].localScale; }
        foreach (var c in UnityEngine.Object.FindObjectsOfType<UnityEngine.Canvas>()) if (c.isRootCanvas && c.renderMode == UnityEngine.RenderMode.ScreenSpaceOverlay)
        {
            foreach (var cc in c.GetComponentsInChildren<UnityEngine.Canvas>(true)) { subs.Add(cc.gameObject); lay.Add(cc.gameObject.layer); cc.gameObject.layer = 31; }
            c.renderMode = UnityEngine.RenderMode.ScreenSpaceCamera; c.worldCamera = capCam; c.planeDistance = capCam.nearClipPlane + 0.5f; moved.Add(c);
        }
        UnityEngine.Canvas.ForceUpdateCanvases();
        for (int n1 = 0; n1 < notes.Length; n1++) { nr[n1].anchoredPosition = np[n1]; nr[n1].localScale = ns[n1]; }
        UnityEngine.Canvas.ForceUpdateCanvases(); capCam.targetTexture = big; capCam.Render(); capCam.targetTexture = null;
        foreach (var c2 in moved) c2.renderMode = UnityEngine.RenderMode.ScreenSpaceOverlay;
        UnityEngine.Canvas.ForceUpdateCanvases();
        for (int n2 = 0; n2 < notes.Length; n2++) { nr[n2].anchoredPosition = np[n2]; nr[n2].localScale = ns[n2]; }
        for (int i2 = 0; i2 < subs.Count; i2++) if (subs[i2] != null) subs[i2].layer = lay[i2];
        UnityEngine.Graphics.Blit(big, small);
        UnityEngine.RenderTexture.active = small; tex.ReadPixels(new UnityEngine.Rect(0, 0, w, h), 0, 0); tex.Apply(); UnityEngine.RenderTexture.active = null;
    }
    System.IO.File.WriteAllBytes(dir + "f" + k.ToString("D5") + ".jpg", UnityEngine.ImageConversion.EncodeToJPG(tex, 90));
    stamps.Append(UnityEngine.Time.realtimeSinceStartup.ToString("F4")).Append("\n");
};
int done = 0; int last = -1; UnityEditor.EditorApplication.CallbackFunction tick = null;
System.Action<string> finish = err =>
{
    UnityEditor.EditorApplication.update -= tick; UnityEngine.AudioRenderer.Stop(); wav.Close();
    UnityEngine.Time.captureFramerate = 0;
    UnityEngine.Object.Destroy(tex); big.Release(); small.Release(); if (capGo != null) UnityEngine.Object.Destroy(capGo);
    System.IO.File.WriteAllText(dir + "times.txt", stamps.ToString());
    System.IO.File.WriteAllText(dir + "done.txt", err == "" ? "done " + done + " " + w + " " + h : "failed at " + done + ": " + err);
    System.IO.File.WriteAllText(mark, "idle");
};
tick = () =>
{
    if (!UnityEngine.Application.isPlaying) { finish("play mode ended"); return; }
    if (System.IO.File.Exists(root37 + "stop.txt")) { finish(""); return; }   // stopped early: done.txt says how many frames
    if (UnityEngine.Time.frameCount == last) return;
    last = UnityEngine.Time.frameCount;
    try
    {
        int cnt = UnityEngine.AudioRenderer.GetSampleCountForCaptureFrame();
        if (cnt > 0)
        {
            var na = new Unity.Collections.NativeArray<float>(cnt * chans, Unity.Collections.Allocator.Temp); UnityEngine.AudioRenderer.Render(na);
            var fa = na.ToArray(); na.Dispose(); var by = new byte[fa.Length * 4]; System.Buffer.BlockCopy(fa, 0, by, 0, by.Length); wav.Write(by, 0, by.Length);
        }
    }
    catch (System.Exception ax) { System.IO.File.WriteAllText(dir + "sounderr.txt", ax.ToString()); }
    try { shoot(done); } catch (System.Exception ex) { finish(ex.Message); return; }
    done++;
    System.IO.File.WriteAllText(mark, "recording " + part + " " + done + "/" + total);
    if (done >= total) finish("");
};
UnityEngine.Time.captureFramerate = 30; bool arOk = UnityEngine.AudioRenderer.Start();
System.IO.File.WriteAllText(dir + "done.txt", "running");
System.IO.File.WriteAllText(mark, "recording " + part + " 0/" + total);
UnityEditor.EditorApplication.update += tick;
return "recording " + part + ": " + total + " frames at 30 a second of game time, sound " + arOk + " into " + dir;
