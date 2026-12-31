// A picture without a Game view (window-less editor): overlay canvases are put on the camera for one render.
var cam = UnityEngine.Camera.main; if (cam == null) cam = UnityEngine.Object.FindObjectOfType<UnityEngine.Camera>();
if (cam == null) return "no camera";
foreach (var k in UnityEngine.Camera.allCameras) if (k.enabled && k.targetTexture == null && k.depth > cam.depth) cam = k;   // notes lie on the last camera (the kitchen has its own)
int W = WIDE, H = HIGH;
var rt = new UnityEngine.RenderTexture(W, H, 24);
var all = UnityEngine.Object.FindObjectsOfType<UnityEngine.Canvas>();
var moved = new System.Collections.Generic.List<UnityEngine.Canvas>();
var ord = new System.Collections.Generic.List<int>(); var lay = new System.Collections.Generic.List<int>(); var ls = UnityEngine.SortingLayer.layers; var top = ls[ls.Length - 1].id;
var skip = UnityEngine.GameObject.Find("TestSkipCanvas"); if (skip != null) skip.SetActive(false);
foreach (var c in all) if (c.isRootCanvas && c.renderMode == UnityEngine.RenderMode.ScreenSpaceOverlay) { c.renderMode = UnityEngine.RenderMode.ScreenSpaceCamera; c.worldCamera = cam; c.planeDistance = cam.nearClipPlane + 0.5f; moved.Add(c); ord.Add(c.sortingOrder); lay.Add(c.sortingLayerID); c.sortingLayerID = top; c.sortingOrder = 20000 + System.Math.Max(-9000, System.Math.Min(12000, c.sortingOrder / 3)); }
var old = cam.targetTexture; cam.targetTexture = rt;
UnityEngine.Canvas.ForceUpdateCanvases();
var lower = new System.Collections.Generic.List<UnityEngine.Camera>(UnityEngine.Camera.allCameras); lower.Sort((x, y) => x.depth.CompareTo(y.depth)); foreach (var oc in lower) { if (oc == cam || !oc.enabled) continue; var ot = oc.targetTexture; oc.targetTexture = rt; oc.Render(); oc.targetTexture = ot; }
var cm = cam.cullingMask; foreach (var c in moved) foreach (var tr in c.GetComponentsInChildren<UnityEngine.Transform>()) cam.cullingMask |= 1 << tr.gameObject.layer;
cam.Render(); cam.cullingMask = cm;
UnityEngine.RenderTexture.active = rt;
var tex = new UnityEngine.Texture2D(W, H, UnityEngine.TextureFormat.RGB24, false); tex.ReadPixels(new UnityEngine.Rect(0, 0, W, H), 0, 0); tex.Apply();
UnityEngine.RenderTexture.active = null; cam.targetTexture = old;
for (var q = 0; q < moved.Count; q++) { moved[q].renderMode = UnityEngine.RenderMode.ScreenSpaceOverlay; moved[q].sortingLayerID = lay[q]; moved[q].sortingOrder = ord[q]; } if (skip != null) skip.SetActive(true);
System.IO.File.WriteAllBytes("OUTDIR/NAME.png", UnityEngine.ImageConversion.EncodeToPNG(tex));
UnityEngine.Object.Destroy(tex); rt.Release();
return "shot NAME canvases " + moved.Count + " scene " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name + " screen " + UnityEngine.Screen.width + "x" + UnityEngine.Screen.height;
