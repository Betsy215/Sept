// rec37.cs without local functions (the window-less editor's snippet compiler has none): the recorder hangs on
// EditorApplication.update and writes one picture per game frame (Time.frameCount), 30 frames a second of game time.
// SECTION, FRAMES as rec37.cs; FRAMES=0 resets. state.txt / done.txt as rec37.cs (recwait.py reads them).
var root37 = "/private/tmp/claude-501/s/505996376642/scratchpad/st38/rec38/"; var part = "SECTION"; int total = FRAMES;
var dir = root37 + part + "/"; var mark = root37 + "state.txt";
System.IO.Directory.CreateDirectory(dir);
if (total <= 0) { UnityEngine.Time.captureFramerate = 0; System.IO.File.WriteAllText(mark, "idle"); return "reset: captureFramerate 0, idle"; }
if (System.IO.File.Exists(mark) && System.IO.File.ReadAllText(mark).StartsWith("recording") && (System.DateTime.UtcNow - System.IO.File.GetLastWriteTimeUtc(mark)).TotalSeconds < 20.0) return "busy: " + System.IO.File.ReadAllText(mark);
if (!UnityEngine.Application.isPlaying) return "not in play mode";
int W = 1320, H = 2868, w = 886, h = 1925;
var big = new UnityEngine.RenderTexture(W, H, 24); var small = new UnityEngine.RenderTexture(w, h, 0);
var tex = new UnityEngine.Texture2D(w, h, UnityEngine.TextureFormat.RGB24, false);
System.Action<int> shoot = k =>
{
    var cam = UnityEngine.Camera.main; if (cam == null) cam = UnityEngine.Object.FindObjectOfType<UnityEngine.Camera>();
    if (cam != null)   // no camera (between two scenes): the frame before is written again
    {
        var moved = new System.Collections.Generic.List<UnityEngine.Canvas>();
        foreach (var c in UnityEngine.Object.FindObjectsOfType<UnityEngine.Canvas>()) if (c.isRootCanvas && c.renderMode == UnityEngine.RenderMode.ScreenSpaceOverlay) { c.renderMode = UnityEngine.RenderMode.ScreenSpaceCamera; c.worldCamera = cam; c.planeDistance = cam.nearClipPlane + 0.5f; moved.Add(c); }
        var old = cam.targetTexture; cam.targetTexture = big;
        UnityEngine.Canvas.ForceUpdateCanvases(); cam.Render();
        var others = new System.Collections.Generic.List<UnityEngine.Camera>(UnityEngine.Camera.allCameras); others.Sort((x, y) => x.depth.CompareTo(y.depth));
        foreach (var oc in others) { if (oc == cam || !oc.enabled) continue; var ot = oc.targetTexture; oc.targetTexture = big; oc.Render(); oc.targetTexture = ot; }
        cam.targetTexture = old;
        foreach (var c2 in moved) c2.renderMode = UnityEngine.RenderMode.ScreenSpaceOverlay;
        UnityEngine.Graphics.Blit(big, small);
        UnityEngine.RenderTexture.active = small; tex.ReadPixels(new UnityEngine.Rect(0, 0, w, h), 0, 0); tex.Apply(); UnityEngine.RenderTexture.active = null;
    }
    System.IO.File.WriteAllBytes(dir + "f" + k.ToString("D5") + ".png", UnityEngine.ImageConversion.EncodeToPNG(tex));
};
int done = 0; int last = -1; UnityEditor.EditorApplication.CallbackFunction tick = null;
System.Action<string> finish = err =>
{
    UnityEditor.EditorApplication.update -= tick;
    UnityEngine.Time.captureFramerate = 0;
    UnityEngine.Object.Destroy(tex); big.Release(); small.Release();
    System.IO.File.WriteAllText(dir + "done.txt", err == "" ? "done " + done + " " + w + " " + h : "failed at " + done + ": " + err);
    System.IO.File.WriteAllText(mark, "idle");
};
tick = () =>
{
    if (!UnityEngine.Application.isPlaying) { finish("play mode ended"); return; }
    if (System.IO.File.Exists(root37 + "stop.txt")) { finish(""); return; }   // stopped early: done.txt says how many frames
    if (UnityEngine.Time.frameCount == last) return;
    last = UnityEngine.Time.frameCount;
    try { shoot(done); } catch (System.Exception ex) { finish(ex.Message); return; }
    done++;
    System.IO.File.WriteAllText(mark, "recording " + part + " " + done + "/" + total);
    if (done >= total) finish("");
};
UnityEngine.Time.captureFramerate = 30;
System.IO.File.WriteAllText(dir + "done.txt", "running");
System.IO.File.WriteAllText(mark, "recording " + part + " 0/" + total);
UnityEditor.EditorApplication.update += tick;
return "recording " + part + ": " + total + " frames at 30 a second of game time into " + dir;
