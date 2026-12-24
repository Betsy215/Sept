// A picture without a Game view (window-less editor): overlay canvases are put on the camera for one render.
var cam = UnityEngine.Camera.main; if (cam == null) cam = UnityEngine.Object.FindObjectOfType<UnityEngine.Camera>();
if (cam == null) return "no camera";
int W = SHOTW, H = SHOTH;
var rt = new UnityEngine.RenderTexture(W, H, 24);
var old = cam.targetTexture; cam.targetTexture = rt; cam.Render();
var others = new System.Collections.Generic.List<UnityEngine.Camera>(UnityEngine.Camera.allCameras); others.Sort((x, y) => x.depth.CompareTo(y.depth));
foreach (var oc in others) { if (oc == cam || !oc.enabled) continue; var ot = oc.targetTexture; oc.targetTexture = rt; oc.Render(); oc.targetTexture = ot; }
var capGo = new UnityEngine.GameObject("CapCam"); var capCam = capGo.AddComponent<UnityEngine.Camera>(); capCam.CopyFrom(cam); capCam.clearFlags = UnityEngine.CameraClearFlags.Depth; capCam.cullingMask = 1 << 31; capCam.enabled = false;
var moved = new System.Collections.Generic.List<UnityEngine.Canvas>(); var subs = new System.Collections.Generic.List<UnityEngine.GameObject>(); var lay = new System.Collections.Generic.List<int>();
foreach (var c in UnityEngine.Object.FindObjectsOfType<UnityEngine.Canvas>()) if (c.isRootCanvas && c.renderMode == UnityEngine.RenderMode.ScreenSpaceOverlay)
{
    foreach (var cc in c.GetComponentsInChildren<UnityEngine.Canvas>(true)) { subs.Add(cc.gameObject); lay.Add(cc.gameObject.layer); cc.gameObject.layer = 31; }
    c.renderMode = UnityEngine.RenderMode.ScreenSpaceCamera; c.worldCamera = capCam; c.planeDistance = capCam.nearClipPlane + 0.5f; moved.Add(c);
}
UnityEngine.Canvas.ForceUpdateCanvases(); capCam.targetTexture = rt; capCam.Render(); capCam.targetTexture = null;
UnityEngine.RenderTexture.active = rt;
var tex = new UnityEngine.Texture2D(W, H, UnityEngine.TextureFormat.RGB24, false); tex.ReadPixels(new UnityEngine.Rect(0, 0, W, H), 0, 0); tex.Apply();
UnityEngine.RenderTexture.active = null; cam.targetTexture = old;
foreach (var c3 in moved) { c3.renderMode = UnityEngine.RenderMode.ScreenSpaceOverlay; }
for (int i2 = 0; i2 < subs.Count; i2++) if (subs[i2] != null) subs[i2].layer = lay[i2];
UnityEngine.Object.DestroyImmediate(capGo);
System.IO.File.WriteAllBytes("/private/tmp/claude-501/s/505996376642/scratchpad/r38/NAME.png", UnityEngine.ImageConversion.EncodeToPNG(tex));
UnityEngine.Object.Destroy(tex); rt.Release();
return "shot NAME canvases " + moved.Count + " scene " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name + " screen " + UnityEngine.Screen.width + "x" + UnityEngine.Screen.height;
