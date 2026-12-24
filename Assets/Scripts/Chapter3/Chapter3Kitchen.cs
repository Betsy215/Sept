using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// The kitchen on a chapter 3 day (owner, 21 December 2026: "do same for kitchen, make things align with our regular
/// game play"): the game's own KitchenScene. Its ovens bake the cookies (the only recipe on a chapter 3 day, so a tap
/// starts the bake at once; the batch goes to the table's trays: OvenKitchenBase.OnRefill), the truck's foods are not
/// shown (SessionManager.IsFoodItemActive), and this adds the big milk bottle and the cocoa pot, which refill the
/// table's bottle and jug at a tap, like the juice. Places are shares of the kitchen picture.
/// </summary>
public class Chapter3Kitchen : MonoBehaviour, IPointerClickHandler
{
    public int kind;   // 1 milk, 2 cocoa
    private Coroutine pop;

    public static void Apply()
    {
        if (!Chapter3Proto.DayOn) return;
        Transform bg = null;
        foreach (var c in FindObjectsOfType<Canvas>()) if (c.gameObject.scene.name == "KitchenScene") bg = c.transform.Find("bg");
        if (bg == null || bg.GetComponentInChildren<Chapter3Kitchen>(true) != null) return;   // once per kitchen: every oven calls this, and KitchenArrange moves the pieces under its "Arrange"
        Make(bg, "c3milk", "bigmilk", 1, new Vector2(0.49f, 0.455f), new Vector2(150f, 272f));   // smaller since 23 December 2026 (owner: "the milk bottle in the kitchen is too big")   // on the counter, clear of the pull handle at the right edge
        if (Chapter3Proto.CocoaOpen) Make(bg, "c3cocoa", "cocoabag", 2, new Vector2(0.735f, 0.455f), new Vector2(196f, 212f));   // a little larger than the bag on the table (140 x 152; owner, 23 December 2026 evening); was 230 x 250   // from hot cocoa's day on: the cocoa bag (21 December 2026), a tap fills the table's jar
    }

    private static void Make(Transform bg, string name, string picture, int kind, Vector2 at, Vector2 size)
    {
        var tex = Resources.Load<Texture2D>("Chapter3/proto/" + picture); if (tex == null) return;
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Chapter3Kitchen));
        var rt = (RectTransform)go.transform; rt.SetParent(bg, false);
        rt.anchorMin = rt.anchorMax = at; rt.pivot = new Vector2(0.5f, 0f); rt.anchoredPosition = Vector2.zero; rt.sizeDelta = size;
        var img = go.GetComponent<Image>(); img.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f); img.preserveAspect = true;
        go.GetComponent<Chapter3Kitchen>().kind = kind;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (Time.timeScale == 0f || Chapter3Proto.Instance == null) return;   // paused: UI taps still arrive, gameplay must not
        Chapter3Proto.Instance.TapBig(kind);
        if (pop != null) StopCoroutine(pop);
        pop = StartCoroutine(Pop());
    }

    private IEnumerator Pop()
    {
        for (var t = 0f; t < 0.25f; t += Time.unscaledDeltaTime) { transform.localScale = Vector3.one * (1f + 0.3f * Mathf.Sin(Mathf.PI * t / 0.25f)); yield return null; }
        transform.localScale = Vector3.one;
    }
}

/// The kitchen arranged before a chapter 3 day (owner, 23 December 2026: "We should still allow arrangements in the
/// kitchen, even though for chapter 3 it means just the milk bottle and cocoa, but we should use the same logic as
/// before"). From the chapter's second day on (its first day goes straight to play, as the game's day 1), after the day's
/// "New cookie!" cards the kitchen opens by itself with its two pieces movable: KitchenArrange's own drag, snap and red
/// overlap, saved with the other kitchen places. The game's Ready, on the rug, starts the day ("We're open!"); it is
/// grey while a piece is red. The player may swipe back to the counter meanwhile; Ready shows there too.
public partial class Chapter3Proto
{
    public static bool KitchenArranging;
    private bool arrangeNext;            // set for the day being laid out: hold the day for the kitchen's arrange
    private GameObject readyCanvas;
    private Button readyButton;

    private IEnumerator ArrangeFirst(System.Collections.Generic.List<string> pictures)
    {
        if (pictures.Count > 0) { RecipeCard.Pending.Clear(); foreach (var p in pictures) RecipeCard.Pending.Add("C3:" + p); yield return RecipeCard.Run(); yield return NewDemo(pictures); }   // then each new cookie made once by a hand (Chapter3Demo.cs)
        KitchenArranging = true;
        var ksm = KitchenSceneManager.Instance;
        for (var t = 0f; t < 1f && ksm != null && !ksm.IsKitchenOpen; t += Time.unscaledDeltaTime) { if (Time.timeScale > 0f) ksm.OpenKitchen(); yield return null; }
        MakeReady();
        yield return null;
        PlaceReady();
        while (KitchenArranging)
        {
            if (readyButton != null)
            {
                var ok = !KitchenArrange.AnyRed; readyButton.interactable = ok;
                var img = readyButton.GetComponent<Image>(); if (img != null) img.color = ok ? Color.white : new Color(0.62f, 0.62f, 0.62f, 1f);
            }
            yield return null;
        }
    }

    private void ArrangeDone()
    {
        if (!KitchenArranging || KitchenArrange.AnyRed || Time.timeScale == 0f) return;
        KitchenArrange.Commit();
        // arranged: the NEW labels are done, as the truck days clear them when their play phase starts (GamePhaseManager.
        // StartPlayPhase, which a chapter 3 day never reaches; before 23 December 2026 night a decoration bought between
        // chapter 3 days kept its NEW label and glow on every later day)
        if (SessionManager.Instance != null) SessionManager.Instance.ClearNewToArrange();
        KitchenArranging = false;
        if (readyCanvas != null) Destroy(readyCanvas);
        readyCanvas = null; readyButton = null;
        var ksm = KitchenSceneManager.Instance; if (ksm != null && ksm.IsKitchenOpen) ksm.CloseKitchen();
        Sfx("UI/button_crunch_tap");
        running = true;
        DayBoard.Show(false);   // "We're open!"
    }

    private void ArrangeEnd()
    {
        KitchenArranging = false;
        if (readyCanvas != null) Destroy(readyCanvas);
        readyCanvas = null; readyButton = null;
    }

    /// The game's Ready button (GamePhaseManager.doneButton) copied onto its own canvas over both screens; only its
    /// pictures and words come along.
    private void MakeReady()
    {
        var gpm = FindObjectOfType<GamePhaseManager>(); var src = gpm != null ? gpm.doneButton : null;
        readyCanvas = new GameObject("Chapter3Ready", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var c = readyCanvas.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 30;
        var sc = readyCanvas.GetComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        var srcScaler = src != null ? src.GetComponentInParent<CanvasScaler>(true) : null;
        sc.referenceResolution = srcScaler != null ? srcScaler.referenceResolution : new Vector2(1080f, 1920f);
        sc.screenMatchMode = srcScaler != null ? srcScaler.screenMatchMode : CanvasScaler.ScreenMatchMode.Expand;
        sc.matchWidthOrHeight = srcScaler != null ? srcScaler.matchWidthOrHeight : 0f;
        if (src != null)
        {
            var go = Instantiate(src.gameObject, readyCanvas.transform, false); go.name = "Ready"; go.SetActive(true);
            foreach (var mb in go.GetComponentsInChildren<MonoBehaviour>(true))
            {
                var ns = mb.GetType().Namespace ?? "";
                if (!(ns.StartsWith("UnityEngine") || ns.StartsWith("TMPro"))) Destroy(mb);
            }
            readyButton = go.GetComponent<Button>();
            if (readyButton != null) { readyButton.onClick = new Button.ButtonClickedEvent(); readyButton.onClick.AddListener(ArrangeDone); }
        }
        if (readyButton == null)
        {
            var img = new GameObject("ReadyPlain", typeof(RectTransform), typeof(Image), typeof(Button)).GetComponent<Image>(); img.transform.SetParent(readyCanvas.transform, false);
            img.rectTransform.sizeDelta = new Vector2(360f, 150f); img.color = new Color(0.55f, 0.78f, 0.45f);
            Txt("Words", img.rectTransform, "Ready", 64f, Color.white, Vector2.zero, new Vector2(340f, 140f));
            readyButton = img.GetComponent<Button>(); readyButton.onClick.AddListener(ArrangeDone);
        }
    }

    /// On the rug: as GamePhaseManager.KitchenShown, its own height and the phone's home-bar strip above the bottom edge.
    private void PlaceReady()
    {
        if (readyButton == null || readyCanvas == null) return;
        var rt = (RectTransform)readyButton.transform; var canvas = (RectTransform)readyCanvas.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        var safeBottom = Screen.height > 0 ? Screen.safeArea.yMin / Screen.height * canvas.rect.height : 0f;
        rt.anchoredPosition = new Vector2(0f, -canvas.rect.height / 2f + safeBottom + rt.rect.height * Mathf.Abs(rt.localScale.y) / 2f + 60f);
        GlowFx.Shine(readyButton.GetComponent<Image>());
    }
}
