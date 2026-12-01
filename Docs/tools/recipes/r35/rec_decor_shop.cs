// r35 (30 Nov 2026): the preview's kitchen decoration moment, part 1: in the coin shop a Decoration card is bought through
// the real popup (owner: "i want to show the upgrades to kitchen (decorations) in them"). Recorded like r31/rec_book2.cs
// (raw RGBA frames by GPU readback on real time, times.txt). Run in the Shop scene after r35/c1_session.cs + a day end.
// Frames: Captures/rec_decor/shop/fNNNNN.raw. The card bought: WHICH (KDecorTop).
var shop = UnityEngine.Object.FindObjectOfType<ShopManager>(); if (shop == null) return "no shop";
ShopItemController card = null; foreach (var c in UnityEngine.Object.FindObjectsOfType<ShopItemController>()) if (c.itemName == "KDecorTop" && c.gameObject.activeInHierarchy && !c.isPurchased) card = c;
if (card == null) return "no KDecorTop card on this page";
var ROOT = System.IO.Path.Combine(Application.dataPath, "../Captures/rec_decor"); var dir = System.IO.Path.Combine(ROOT, "shop");
System.IO.Directory.CreateDirectory(dir);
int w = 0, h = 0; RenderTexture rt = null;
var times = new System.Text.StringBuilder(); int frame = 0, pending = 0; bool recording = false; float t0 = 0f;
var writes = new System.Collections.Generic.List<System.Threading.Tasks.Task>();
System.Collections.IEnumerator Rec()
{
    while (shop != null)
    {
        yield return new WaitForEndOfFrame();
        if (!recording) continue;
        ScreenCapture.CaptureScreenshotIntoRenderTexture(rt);
        var n = frame++; var tt = Time.realtimeSinceStartup - t0; times.Append(n + " " + tt.ToString("F4") + "\n"); pending++;
        UnityEngine.Rendering.AsyncGPUReadback.Request(rt, 0, TextureFormat.RGBA32, req => {
            pending--; if (req.hasError) return;
            var bytes = req.GetData<byte>().ToArray(); var path = System.IO.Path.Combine(dir, "f" + n.ToString("D5") + ".raw");
            lock (writes) writes.Add(System.Threading.Tasks.Task.Run(() => System.IO.File.WriteAllBytes(path, bytes)));
        });
    }
}
System.Collections.IEnumerator Run()
{
    Time.captureFramerate = 0;
    yield return new WaitForEndOfFrame(); w = Screen.width; h = Screen.height; rt = new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32);
    shop.StartCoroutine(Rec());
    var before = SessionManager.Instance.GetTotalScore();
    t0 = Time.realtimeSinceStartup; recording = true;
    yield return new WaitForSecondsRealtime(0.9f);
    shop.ShowPurchasePopup(card);
    yield return new WaitForSecondsRealtime(1.7f);
    shop.ConfirmPurchase();
    yield return new WaitForSecondsRealtime(2.6f);
    recording = false;
    while (pending > 0) yield return null;
    System.Threading.Tasks.Task[] all; lock (writes) all = writes.ToArray();
    System.Threading.Tasks.Task.WaitAll(all);
    System.IO.File.WriteAllText(System.IO.Path.Combine(ROOT, "times.txt"), times.ToString());
    System.IO.File.WriteAllText(System.IO.Path.Combine(ROOT, "done.txt"), "done " + frame + " " + w + " " + h + " coins " + before + " -> " + SessionManager.Instance.GetTotalScore() + " owned " + SessionManager.Instance.IsDecorPurchased("KDecorTop"));
    rt.Release();
}
shop.StartCoroutine(Run()); return "recording the decoration purchase";
