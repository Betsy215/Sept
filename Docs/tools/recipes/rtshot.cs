// A picture without a Game view (window-less editor, Docs/tools/editor_nowindow.sh): overlay canvases are put on the
// camera for one render. Replace NAME and OUT (an absolute .png path) before running.
var cam = UnityEngine.Camera.main; if (cam == null) cam = UnityEngine.Object.FindObjectOfType<UnityEngine.Camera>();
if (cam == null) return "no camera";
int W = 1320, H = 2868;
var rt = new UnityEngine.RenderTexture(W, H, 24);
var all = UnityEngine.Object.FindObjectsOfType<UnityEngine.Canvas>();
var moved = new System.Collections.Generic.List<UnityEngine.Canvas>();
foreach (var c in all) if (c.isRootCanvas && c.renderMode == UnityEngine.RenderMode.ScreenSpaceOverlay) { c.renderMode = UnityEngine.RenderMode.ScreenSpaceCamera; c.worldCamera = cam; c.planeDistance = cam.nearClipPlane + 0.5f; moved.Add(c); }
var old = cam.targetTexture; cam.targetTexture = rt;
UnityEngine.Canvas.ForceUpdateCanvases(); cam.Render();
UnityEngine.RenderTexture.active = rt;
var tex = new UnityEngine.Texture2D(W, H, UnityEngine.TextureFormat.RGB24, false); tex.ReadPixels(new UnityEngine.Rect(0, 0, W, H), 0, 0); tex.Apply();
UnityEngine.RenderTexture.active = null; cam.targetTexture = old;
foreach (var c in moved) { c.renderMode = UnityEngine.RenderMode.ScreenSpaceOverlay; }
System.IO.File.WriteAllBytes("OUT", UnityEngine.ImageConversion.EncodeToPNG(tex));
UnityEngine.Object.Destroy(tex); rt.Release();
return "shot NAME canvases " + moved.Count + " scene " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name + " screen " + UnityEngine.Screen.width + "x" + UnityEngine.Screen.height;
