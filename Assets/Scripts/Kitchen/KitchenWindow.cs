using UnityEngine;
using UnityEngine.UI;

/// The kitchen window's view as its own object (owner, 16 October): in chapter 2 the glass shows the beach, simpler
/// and smaller than the table scene, with the coconut palm where the apple tree stands in chapter 1. Built at
/// kitchen load, anchored to the background Image's rectangle (the same glass anchors DayNightTint uses), inside a
/// RectMask2D, so on a wider or narrower phone the view is cropped at the glass instead of stretched. Chapter 1 is
/// untouched (the painted window and the apple tree stay).
public static class KitchenWindow
{
    static readonly Vector2 GlassMin = new Vector2(0.502f, 0.556f), GlassMax = new Vector2(0.922f, 0.803f);
    const float ClusterX = 0.4035f, ClusterY = 0.6275f, ClusterW = 0.2953f, ClusterH = 0.1538f;   // the cluster's box on the palm picture (measured on palm.png)

    /// Chapter 3 (21 December 2026): snowy hills through the glass, covering it, no tree (owner: "for kitchen in chapter 3,
    /// we don't need any tree, but we need some kind of snow view day and night"): Resources/Chapter3/kitchen_snow_day,
    /// with kitchen_snow_night fading in over it by the chapter 3 day's evening (Chapter3Night.Stage); painted by
    /// Store/cchapter_2026-12-21_night/kitchen_snow.py. No apple tree.
    private static Sprite Whole(string name)
    {
        var t = Resources.Load<Texture2D>("Chapter3/" + name);   // whole: new PNGs import as sliced sprites
        return t != null ? Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), 100f) : null;
    }
    private static void Winter()
    {
        var snow = Whole("kitchen_snow_day") ?? Chapter.Art<Sprite>(3, "window_view"); if (snow == null) return;
        Transform bg = null;
        foreach (var canvas in Object.FindObjectsOfType<Canvas>())
            if (canvas.gameObject.scene.name == "KitchenScene") { bg = canvas.transform.Find("bg"); if (bg != null) break; }
        if (bg == null || bg.Find("WindowView") != null) return;
        var go = new GameObject("WindowView", typeof(RectTransform), typeof(RectMask2D));
        go.transform.SetParent(bg, false); go.transform.SetSiblingIndex(0);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = GlassMin; rt.anchorMax = GlassMax; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        var view = new GameObject("Snow", typeof(RectTransform), typeof(Image)); view.transform.SetParent(rt, false);
        var vrt = (RectTransform)view.transform; vrt.anchorMin = vrt.anchorMax = new Vector2(0.5f, 0.5f);
        // Fill the glass whatever its size when the kitchen lays out: a size read here once came out small when the
        // kitchen canvas was not laid out yet (22 December 2026: a small snow square in the summer window).
        var aspect = snow.rect.width / snow.rect.height;
        var fit = view.AddComponent<AspectRatioFitter>(); fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent; fit.aspectRatio = aspect;
        vrt.localScale = new Vector3(1.04f, 1.04f, 1f); vrt.anchoredPosition = Vector2.zero;
        var vi = view.GetComponent<Image>(); vi.sprite = snow; vi.preserveAspect = true; vi.raycastTarget = false;
        var nightPic = Whole("kitchen_snow_night");
        if (nightPic != null)
        {
            var nv = new GameObject("SnowNight", typeof(RectTransform), typeof(Image)); nv.transform.SetParent(rt, false);
            var nrt = (RectTransform)nv.transform; nrt.anchorMin = nrt.anchorMax = vrt.anchorMin; nrt.anchoredPosition = vrt.anchoredPosition; nrt.localScale = vrt.localScale;
            var nfit = nv.AddComponent<AspectRatioFitter>(); nfit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent; nfit.aspectRatio = nightPic.rect.width / nightPic.rect.height;
            var ni = nv.GetComponent<Image>(); ni.sprite = nightPic; ni.preserveAspect = true; ni.raycastTarget = false; ni.color = new Color(1f, 1f, 1f, 0f);
            var fade = go.AddComponent<KitchenWindowNight>(); fade.night = ni; fade.chapter3 = true;
        }
        var tree = bg.Find("tree"); if (tree != null) tree.gameObject.SetActive(false);
    }

    public static void Apply()
    {
        if (SessionManager.CurrentChapter < 2) return;
        if (SessionManager.CurrentChapter >= 3) { Winter(); return; }
        var beach = Chapter.Art<Sprite>(2, "bg_day"); if (beach == null) return;
        Transform bg = null;
        foreach (var canvas in Object.FindObjectsOfType<Canvas>())
            if (canvas.gameObject.scene.name == "KitchenScene") { bg = canvas.transform.Find("bg"); if (bg != null) break; }
        if (bg == null || bg.Find("WindowView") != null) return;

        var go = new GameObject("WindowView", typeof(RectTransform), typeof(RectMask2D));
        go.transform.SetParent(bg, false); go.transform.SetSiblingIndex(0);          // over the painted window, under the shelf and ovens
        var rt = (RectTransform)go.transform;
        rt.anchorMin = GlassMin; rt.anchorMax = GlassMax; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;

        // the beach: the picture's sky and sea band through the glass, cropped by the mask, never stretched
        var view = new GameObject("Beach", typeof(RectTransform), typeof(Image)); view.transform.SetParent(rt, false);
        var vrt = (RectTransform)view.transform; vrt.anchorMin = new Vector2(0.5f, 0.5f); vrt.anchorMax = new Vector2(0.5f, 0.5f);
        var glassW = rt.rect.width; var glassH = rt.rect.height;
        var aspect = beach.rect.width / beach.rect.height;
        var h = glassH * 2.6f; var w = h * aspect; if (w < glassW * 1.1f) { w = glassW * 1.1f; h = w / aspect; }
        vrt.sizeDelta = new Vector2(w, h); vrt.anchoredPosition = new Vector2(0f, -h * 0.18f);   // the horizon a little above the glass's middle
        var vi = view.GetComponent<Image>(); vi.sprite = beach; vi.preserveAspect = true; vi.raycastTarget = false;

        // the palm, on the right of the glass, its crown in view (the coconut cluster is its own pick object later)
        var palm = Chapter.Art<Sprite>(2, "palm");
        if (palm != null)
        {
            var p = new GameObject("Palm", typeof(RectTransform), typeof(Image)); p.transform.SetParent(rt, false);
            // along the left side of the window (owner, 16 October), its crown in the glass
            var prt = (RectTransform)p.transform; prt.anchorMin = new Vector2(0f, 0f); prt.anchorMax = new Vector2(0f, 0f); prt.pivot = new Vector2(0f, 0f);
            var ph = glassH * 1.45f; prt.sizeDelta = new Vector2(ph * palm.rect.width / palm.rect.height, ph); prt.anchoredPosition = new Vector2(-glassW * 0.16f, -glassH * 0.25f);
            var pi = p.GetComponent<Image>(); pi.sprite = palm; pi.preserveAspect = true; pi.raycastTarget = false;
            // night (21 October): a navy copy of the palm laid over it, the same colours DayNightTint lays over the
            // chapter 1 window and its apple tree, so the palm turns into a silhouette with the sky; the coconuts are
            // added after it and stay bright, like the apples
            var pn = new GameObject("PalmNight", typeof(RectTransform), typeof(Image)); pn.transform.SetParent(prt, false);
            var pnrt = (RectTransform)pn.transform; pnrt.anchorMin = Vector2.zero; pnrt.anchorMax = Vector2.one; pnrt.offsetMin = Vector2.zero; pnrt.offsetMax = Vector2.zero;
            var pni = pn.GetComponent<Image>(); pni.sprite = palm; pni.preserveAspect = true; pni.raycastTarget = false; pni.color = new Color(0f, 0f, 0f, 0f);
            // the coconut cluster as its own picture with the apples' halo baked in (Resources/Chapter2/coconuts, cut
            // from the palm at its own spot), so it reads as something to pick; later the Coconut pick object
            // four coconuts, one per tap (owner, 17 October), only when Coconut is on the menu; otherwise the palm's own
            var four = Chapter.Art<Sprite>(2, "coconuts_4");
            var coconutOn = SessionManager.Instance != null && SessionManager.Instance.IsFoodItemActive("Coconut");
            if (four != null && coconutOn)
            {
                var c = new GameObject("Coconuts", typeof(RectTransform), typeof(Image), typeof(CoconutInKitchen)); c.transform.SetParent(prt, false);
                var crt = (RectTransform)c.transform; crt.anchorMin = crt.anchorMax = new Vector2(ClusterX, ClusterY); crt.pivot = new Vector2(0.5f, 0.5f);
                // the old three-coconut box was 254 x 228 px; the four-coconut pictures share one canvas, so the box scales with it
                crt.sizeDelta = new Vector2(prt.sizeDelta.x * ClusterW * four.rect.width / 254f, prt.sizeDelta.y * ClusterH * four.rect.height / 228f); crt.anchoredPosition = new Vector2(0f, -prt.sizeDelta.y * 0.01f);
                var ci = c.GetComponent<Image>(); ci.sprite = four; ci.preserveAspect = true; ci.raycastTarget = true;
                var pick = c.GetComponent<CoconutInKitchen>();
                for (var i = 1; i <= CoconutInKitchen.Full; i++) pick.states[i - 1] = Chapter.Art<Sprite>(2, "coconuts_" + i);
                pick.Show();   // the count survives a kitchen reload; show that many, not always four (21 October)
            }
        }

        // night through the glass (owner, 16 October): the painted beach night fades in over the day picture as the
        // day's clock reaches dusk and night, and the palm darkens with it
        var night = Chapter.Art<Sprite>(2, "bg_night");
        if (night != null)
        {
            var nv = new GameObject("BeachNight", typeof(RectTransform), typeof(Image)); nv.transform.SetParent(rt, false); nv.transform.SetSiblingIndex(1);
            var nrt = (RectTransform)nv.transform; nrt.anchorMin = vrt.anchorMin; nrt.anchorMax = vrt.anchorMax; nrt.sizeDelta = vrt.sizeDelta; nrt.anchoredPosition = vrt.anchoredPosition;
            var ni = nv.GetComponent<Image>(); ni.sprite = night; ni.preserveAspect = true; ni.raycastTarget = false; ni.color = new Color(1f, 1f, 1f, 0f);
            var fade = go.AddComponent<KitchenWindowNight>(); fade.night = ni;
            var palmNight = rt.Find("Palm/PalmNight"); fade.palmNight = palmNight != null ? palmNight.GetComponent<Image>() : null;
        }

        // the apple tree is chapter 1's
        var tree = bg.Find("tree"); if (tree != null) tree.gameObject.SetActive(false);
    }
}

/// Fades the night picture in the chapter 2 kitchen window with the day's clock and darkens the palm under its navy
/// copy, the way the chapter 1 window and apple tree darken under DayNightTint's overlay (same colours and alphas)
public class KitchenWindowNight : MonoBehaviour
{
    public Image night, palmNight;
    public bool chapter3;   // the chapter 3 snow view: its day's own evening (Chapter3Night; no DayNightTint runs on those days)
    static readonly Color Dusk = new Color(0.30f, 0.34f, 0.72f, 0.40f), Night = new Color(0.07f, 0.09f, 0.36f, 0.78f);   // DayNightTint.WindowDusk / WindowNight
    private void Update()
    {
        var st = chapter3 ? Chapter3Night.Stage : DayNightTint.CurrentStage;
        var a = st <= 1f ? 0.5f * st : 0.5f + 0.5f * (st - 1f);
        if (night != null) night.color = new Color(1f, 1f, 1f, a);
        if (palmNight != null) palmNight.color = st <= 1f ? new Color(Dusk.r, Dusk.g, Dusk.b, Dusk.a * st) : Color.Lerp(Dusk, Night, st - 1f);
    }
}
