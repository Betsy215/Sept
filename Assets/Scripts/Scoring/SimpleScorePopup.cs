using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class SimpleScorePopup : MonoBehaviour
{
    [Header("Animation Settings")] public float initialAnimationDuration = 1f;
    public float moveUpDistance = 100f;
    public float startScale = 0.8f;
    public float endScale = 1.2f;

    [Header("Display Duration")] public float stayDuration = 4f; // How long popup stays visible after animation
    public bool autoDisappear = true; // Whether popup should disappear automatically
    public float fadeOutDuration = 0.5f; // How long fade out takes

    [Header("Colors")] public Color itemPointsColor = Color.green;
    public Color bonusPointsColor = Color.yellow;
    public Color combinedColor = Color.yellow; // Color when showing both base + bonus

    [Header("Popup Positioning")] public Vector2 defaultSpawnPosition = new(0, 520); // centre, between the two order bubbles (two customers, 13 October); was (-100, 350), on the left customer
    public float randomRange = 150f; // Random horizontal spread

    [Header("Font Settings")] public TMP_FontAsset popupFont; // Custom font (leave null for default)
    public float fontSize = 50f;
    public FontStyles fontStyle = FontStyles.Normal;


    private TextMeshProUGUI textComponent;
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Vector3 startPosition;
    private bool isAnimationComplete = false;
    private bool isDestroying = false;

    // Static reference to track current popup
    private static SimpleScorePopup currentPopup;

    /// Where the next receipt goes, on screen: the served customer's bubble (set by OrderSystem.CompleteOrder just before
    /// the points are awarded; used once). Unset: the old place in the middle.
    public static Vector2? NextAtScreen;
    /// The next receipt rises from NextAtScreen itself, not from the mirrored place at the old height (chapter 3's
    /// cleaned table, owner 23 December 2026: "show the receipt card above that table"); used once.
    public static bool NextExact;
    /// With NextExact: after a short stay the receipt flies to this place on screen and shrinks into it (chapter 3: the
    /// hen; owner, 23 December 2026 night: "make the receipt card show up, stay for just a bit and fly to chicken"); used once.
    public static Vector2? NextFlyToScreen;
    private Vector2? flyTo; private const float StayBeforeFlight = 0.35f, FlightSeconds = 0.45f;
    /// The tutorial's tip lesson (30 November 2026): the next receipt stays this many seconds longer (used once), and where
    /// the receipt on screen is now, so the hand can point at its tips line and the note can sit right under it.
    public static float HoldNext;
    private float hold;
    public static bool CurrentScreenRect(out Vector2 min, out Vector2 max)
    {
        min = max = Vector2.zero;
        if (currentPopup == null || currentPopup.rectTransform == null) return false;
        var canvas = currentPopup.GetComponentInParent<Canvas>();
        var cam = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.rootCanvas.worldCamera : null;
        var first = true; var corners = new Vector3[4];
        foreach (var g in currentPopup.GetComponentsInChildren<UnityEngine.UI.Graphic>())
        {
            if (g.name == "TipTag" || g.name == "Sparkle" || g.transform.parent != null && g.transform.parent.name == "TipTag") continue;
            g.rectTransform.GetWorldCorners(corners);
            foreach (var c in corners)
            {
                var sp = RectTransformUtility.WorldToScreenPoint(cam, c);
                if (first) { min = max = sp; first = false; } else { min = Vector2.Min(min, sp); max = Vector2.Max(max, sp); }
            }
        }
        return !first;
    }
    // Over the served customer it rises further and leaves sooner, so it is gone before the next customer orders there
    private const float RiseOverCustomer = 140f, StayOverCustomer = 1.1f;

    public static Vector2 ScreenPointOf(Transform t)
    {
        var canvas = t.GetComponentInParent<Canvas>();
        Camera cam = null;
        if (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay) cam = canvas.rootCanvas.worldCamera;
        else if (canvas == null) cam = Camera.main;
        return RectTransformUtility.WorldToScreenPoint(cam, t.position);
    }

    // ---- the cookie pill (owner, 23 December 2026: "use B with 3, i want different color for different tip speed, we have
    // three levels right? also apply this to all tips receipt, not just sitting down"; before: "the current receipt card
    // looks too big ... cuter smaller cleaner"). Every receipt is design 3, an iced cookie pill with a coin and what the
    // order paid, its icing in the tip's colour (Just OK or no tip: plain cream; Nice: butter; Perfect: mint), and it
    // comes with animation B, a pop with sparkles, then shrinks away. Pictures: Resources/UI/tip_pill_<level>
    // (Store/tip_designs_2026-12-23/pill_game.py). The paper receipt stays as the fallback when they are missing.
    // Since 24 December 2026 the pill is a ticket (the owner picked style C of six: a paper ticket with a stub, the
    // coin on the stub, the tip on the ticket; cream, butter or mint by the tip). Pictures: Resources/UI/tip_ticket_<level>
    // with the coin painted in (Store/receipt_styles_2026-12-24, styles.py); same code, animation and colours' meaning.
    // The cookie pill stays as the fallback when the tickets are missing.
    private bool pillMode; private Image pillImage;
    private static int ticket = -1;
    private static bool Ticket { get { if (ticket < 0) ticket = Resources.Load<Sprite>("UI/tip_ticket_0") != null ? 1 : 0; return ticket == 1; } }
    private static float PillW => Ticket ? 275f : 280f;
    private static float PillH => Ticket ? 125f : 128f;
    private static Sprite PillSprite(TipLevel level) => Resources.Load<Sprite>((Ticket ? "UI/tip_ticket_" : "UI/tip_pill_") + (level == TipLevel.Perfect ? 2 : level == TipLevel.Nice ? 1 : 0));
    private static readonly Color PillInk = new Color32(92, 54, 32, 255);
    private static Sprite sparkSprite;
    private static Sprite SparkSprite()
    {
        if (sparkSprite != null) return sparkSprite;
        const int S = 40; var tex = new Texture2D(S, S, TextureFormat.RGBA32, false); var px = new Color[S * S];
        for (var y = 0; y < S; y++)
            for (var x = 0; x < S; x++)
            {
                var dx = Mathf.Abs(x - (S - 1) / 2f) / (S / 2f); var dy = Mathf.Abs(y - (S - 1) / 2f) / (S / 2f);
                var d = Mathf.Pow(dx, 0.5f) + Mathf.Pow(dy, 0.5f);   // a four-point star
                px[y * S + x] = new Color(1f, 1f, 1f, Mathf.Clamp01((1f - d) * 6f));
            }
        tex.SetPixels(px); tex.Apply();
        return sparkSprite = Sprite.Create(tex, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), 100f);
    }

    private void Awake()
    {
        // Don't try to find text component here - it will be assigned manually
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    // ---- tip levels (owner, 23 November 2026: "for tips, i want different colors to mean different things so we have
    // three levels - perfect, fast, just ok"; then "use nice instead of fast", green for Perfect and yellow for Nice,
    // each with a filled stamp). The level is the customer's patience when the order is finished, as the flowers show
    // it: every served item fills the meter up to the next whole flower, so an order always ends on whole flowers.
    // Chapter 1 (three flowers): all three = Perfect, two = Nice, one = Just OK. Chapter 2 (four): three or four =
    // Perfect, two = Nice, one = Just OK. As shares of the full time: Perfect from 0.7, Nice from 0.4 (the lines lie
    // between the flower steps, so they hold for three and for four flowers). The money is not changed; the receipt names it:
    // the tips line takes the level's colour and a small tag sits on the paper's corner (none for Just OK).
    // Proposal and colours: Store/ui/tip_levels_2026-11-23.
    public enum TipLevel { None = -1, Ok = 0, Nice = 1, Perfect = 2 }
    public const float PerfectShare = 0.7f, NiceShare = 0.4f;
    /// Set by the order that was just finished (OrderSystem); ScoreManager hands it to the receipt it opens.
    public static TipLevel PendingTip = TipLevel.None, NextTip = TipLevel.None;
    public static TipLevel LevelFor(float timeLeft, float fullTime)
    {
        if (fullTime <= 0f) return TipLevel.Ok;
        var share = timeLeft / fullTime;
        return share >= PerfectShare ? TipLevel.Perfect : share >= NiceShare ? TipLevel.Nice : TipLevel.Ok;
    }
    private static readonly Color TipGreen = new Color32(38, 150, 84, 255), TipGreenDark = new Color32(20, 104, 56, 255),
        TipYellow = new Color32(236, 172, 18, 255), TipYellowDark = new Color32(150, 96, 8, 255), TipGrey = new Color32(120, 100, 88, 255);

    /// The tips line in its level's colour, as a second text laid exactly over the first (same words, the other line
    /// see-through in each), so the yellow can carry its own brown rim: plain yellow does not read on the white paper.
    private void ColourTips(float basePoints, float bonusPoints, TipLevel level)
    {
        // one line, "Tip: $ 5", when the food itself paid nothing (Pay.TipsOnly, 20 December 2026)
        var one = basePoints <= 0f; var total = one ? "" : " " + Money.Format(basePoints) + "\n"; var tips = (one ? " Tip: " : " Tips: ") + Money.Format(bonusPoints);
        textComponent.text = total + "<alpha=#00>" + tips;
        var go = new GameObject("TipsLine", typeof(RectTransform)); go.transform.SetParent(textComponent.transform.parent, false);
        var rt = (RectTransform)go.transform; var from = textComponent.rectTransform;
        rt.anchorMin = from.anchorMin; rt.anchorMax = from.anchorMax; rt.offsetMin = from.offsetMin; rt.offsetMax = from.offsetMax; rt.anchoredPosition = from.anchoredPosition;
        var line = go.AddComponent<TextMeshProUGUI>();
        line.font = textComponent.font; line.fontSize = textComponent.fontSize; line.fontStyle = textComponent.fontStyle; line.alignment = textComponent.alignment; line.raycastTarget = false;
        line.text = "<alpha=#00>" + total + "<alpha=#FF>" + tips;
        line.color = level == TipLevel.Perfect ? TipGreen : level == TipLevel.Nice ? TipYellow : TipGrey;
        if (level == TipLevel.Nice) line.fontMaterial.SetColor(ShaderUtilities.ID_OutlineColor, TipYellowDark);   // its own copy of the material
    }

    /// The level's tag on the paper's top right corner: a filled rounded label, a little turned.
    private void AddTipTag(TipLevel level)
    {
        if (level != TipLevel.Perfect && level != TipLevel.Nice) return;
        var perfect = level == TipLevel.Perfect;
        var go = new GameObject("TipTag", typeof(RectTransform), typeof(Image)); go.transform.SetParent(transform, false);
        var rt = (RectTransform)go.transform; rt.anchorMin = rt.anchorMax = new Vector2(1f, 1f); rt.pivot = new Vector2(1f, 1f);
        rt.sizeDelta = new Vector2(perfect ? 122f : 88f, 46f); rt.anchoredPosition = new Vector2(12f, 4f); rt.localRotation = Quaternion.Euler(0f, 0f, -8f);
        var img = go.GetComponent<Image>(); img.sprite = TagSprite(); img.type = Image.Type.Sliced; img.color = perfect ? TipGreen : TipYellow; img.raycastTarget = false;
        var edge = go.AddComponent<Outline>(); edge.effectColor = perfect ? TipGreenDark : TipYellowDark; edge.effectDistance = new Vector2(2f, -2f);
        var word = new GameObject("Word", typeof(RectTransform)); word.transform.SetParent(rt, false);
        var wrt = (RectTransform)word.transform; wrt.anchorMin = Vector2.zero; wrt.anchorMax = Vector2.one; wrt.offsetMin = wrt.offsetMax = Vector2.zero;
        var t = word.AddComponent<TextMeshProUGUI>(); t.font = textComponent != null ? textComponent.font : null;
        var plain = Resources.Load<Material>("Fonts & Materials/beachday SDF - Plain"); if (plain != null && t.font != null && t.font.name.StartsWith("beachday")) t.fontSharedMaterial = plain;
        t.text = perfect ? "PERFECT!" : "NICE!"; t.fontSize = 25f; t.alignment = TextAlignmentOptions.Center; t.enableWordWrapping = false; t.raycastTarget = false;
        t.color = perfect ? new Color32(255, 250, 235, 255) : new Color32(110, 66, 6, 255);
    }

    private static Sprite tagSprite;
    private static Sprite TagSprite()
    {
        if (tagSprite != null) return tagSprite;
        const int S = 48, R = 14;
        var tex = new Texture2D(S, S, TextureFormat.RGBA32, false); var px = new Color[S * S];
        for (var y = 0; y < S; y++)
            for (var x = 0; x < S; x++)
            {
                var cx = Mathf.Clamp(x, R, S - 1 - R); var cy = Mathf.Clamp(y, R, S - 1 - R);
                px[y * S + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(R - Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy)) + 0.5f));
            }
        tex.SetPixels(px); tex.Apply();
        tagSprite = Sprite.Create(tex, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(R, R, R, R));
        return tagSprite;
    }

    public void ShowCombinedPopup(float basePoints, float bonusPoints = 0)
    {
        // Destroy previous popup if it exists
        // a receipt on its way to the hen is not cut off by the next one: it leaves at once
        if (currentPopup != null && currentPopup != this) { if (currentPopup.flyTo.HasValue) currentPopup.DestroyPopup(); else Destroy(currentPopup.gameObject); }

        currentPopup = this;

        // FIND TEXT COMPONENT IF NULL
        if (textComponent == null)
        {
            textComponent = GetComponent<TextMeshProUGUI>();
            Debug.Log($"Found text component: {textComponent != null}");
        }

        // Check if text component exists
        if (textComponent == null)
        {
            Debug.LogError("TextMeshProUGUI component not found!");
            return;
        }

        // Create combined text
        var popupText = "";
        var textColor = itemPointsColor;

        if (bonusPoints > 0)
        {
            // Whole dollars in the one money look (26 November 2026); the amounts come rounded from ScoreManager
            popupText = basePoints > 0f ? " " + Money.Format(basePoints) + "\n Tips: " + Money.Format(bonusPoints) : " Tip: " + Money.Format(bonusPoints);
            textColor = new Color(0.09f, 0.06f, 0.04f);   // money: black letters, cream rim from the font material (owner, 16 October)
        }
        else
        {
            popupText = Money.Format(basePoints);
            textColor = new Color(0.09f, 0.06f, 0.04f);   // money: black letters, cream rim from the font material (owner, 16 October)
        }

        // Set text content and color
        textComponent.text = popupText;
        textComponent.color = textColor;
        var level = NextTip; NextTip = TipLevel.None;
        if (pillMode)
        {
            // what the order paid, food and tip together, beside the coin; the icing says how fast it was
            textComponent.text = "+" + Mathf.RoundToInt(basePoints + bonusPoints); textComponent.color = PillInk;
            var art = PillSprite(bonusPoints > 0 ? level : TipLevel.Ok); if (art != null && pillImage != null) pillImage.sprite = art;
        }
        else if (bonusPoints > 0 && level != TipLevel.None) { ColourTips(basePoints, bonusPoints, level); AddTipTag(level); }

        hold = HoldNext; HoldNext = 0f;

        // Store starting position
        startPosition = rectTransform.anchoredPosition;

        // Start initial animation
        StartCoroutine(pillMode ? PopAnimation(bonusPoints > 0 ? level : TipLevel.Ok) : InitialAnimation());
    }


    /// Animation B: the pill pops up a little above its place (to 1.25, back to 1), sparkles burst round it, it breathes,
    /// then the usual timer; it shrinks away at the end (FadeOutAndDestroy).
    private IEnumerator PopAnimation(TipLevel level)
    {
        var target = startPosition + Vector3.up * (moveUpDistance * 0.35f);
        rectTransform.anchoredPosition = target; rectTransform.localScale = Vector3.zero; canvasGroup.alpha = 0f;
        var spark = level == TipLevel.Perfect ? new Color(0.92f, 1f, 0.86f) : level == TipLevel.Nice ? new Color(1f, 0.92f, 0.55f) : new Color(1f, 0.97f, 0.86f);
        var sparks = new List<RectTransform>(); var dirs = new List<Vector2>();
        for (var i = 0; i < 8; i++)
        {
            var go = new GameObject("Sparkle", typeof(RectTransform), typeof(Image)); go.transform.SetParent(transform, false);
            var img = go.GetComponent<Image>(); img.sprite = SparkSprite(); img.color = new Color(spark.r, spark.g, spark.b, 0f); img.raycastTarget = false;
            var rt = (RectTransform)go.transform; rt.sizeDelta = Vector2.one * (i % 2 == 0 ? 34f : 24f);
            var a = (i / 8f + 0.06f) * Mathf.PI * 2f; dirs.Add(new Vector2(Mathf.Cos(a) * PillW * 0.62f, Mathf.Sin(a) * PillH * 0.95f)); sparks.Add(rt);
        }
        const float total = 0.9f;
        for (var t = 0f; t < total; t += Time.deltaTime)
        {
            var s = t < 0.35f ? 1.25f * EaseOutCubic(t / 0.35f) : t < 0.5f ? 1.25f - 0.25f * (t - 0.35f) / 0.15f : 1f + 0.03f * Mathf.Sin((t - 0.5f) * 9f);
            rectTransform.localScale = Vector3.one * (endScale * s); canvasGroup.alpha = Mathf.Clamp01(t / 0.12f);
            if (t > 0.2f)
            {
                var k = Mathf.Clamp01((t - 0.2f) / 0.7f);
                for (var i = 0; i < sparks.Count; i++)
                {
                    if (sparks[i] == null) continue;
                    sparks[i].anchoredPosition = dirs[i] * (0.55f + 0.45f * EaseOutCubic(k));
                    var im = sparks[i].GetComponent<Image>(); im.color = new Color(spark.r, spark.g, spark.b, Mathf.Sin(k * Mathf.PI));
                    sparks[i].localRotation = Quaternion.Euler(0f, 0f, 90f * k);
                }
            }
            yield return null;
        }
        foreach (var sp in sparks) if (sp != null) Destroy(sp.gameObject);
        rectTransform.localScale = Vector3.one * endScale; canvasGroup.alpha = 1f; isAnimationComplete = true;
        if (autoDisappear && stayDuration > 0) StartCoroutine(AutoDisappearTimer());
    }

    /// <summary>
    /// Initial popup animation - ends in visible state
    /// </summary>
    private IEnumerator InitialAnimation()
    {
        var elapsedTime = 0f;
        var targetPosition = startPosition + Vector3.up * moveUpDistance;

        // Set initial state
        rectTransform.localScale = Vector3.one * startScale;
        canvasGroup.alpha = 0f;

        while (elapsedTime < initialAnimationDuration)
        {
            var t = elapsedTime / initialAnimationDuration;

            // Move upward with easing
            var easedT = EaseOutCubic(t);
            rectTransform.anchoredPosition = Vector3.Lerp(startPosition, targetPosition, easedT);

            // Scale animation (grow to final size)
            var scale = Mathf.Lerp(startScale, endScale, easedT);
            rectTransform.localScale = Vector3.one * scale;

            // Fade in
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, easedT);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ensure final state
        rectTransform.anchoredPosition = targetPosition;
        rectTransform.localScale = Vector3.one * endScale;
        canvasGroup.alpha = 1f;
        isAnimationComplete = true;

        Debug.Log($"Score popup animation complete. Staying visible until next popup.");

        // Start auto-disappear timer if enabled
        if (autoDisappear && stayDuration > 0) StartCoroutine(AutoDisappearTimer());
    }

    /// <summary>
    /// Timer to automatically destroy popup after stay duration
    /// </summary>
    private IEnumerator AutoDisappearTimer()
    {
        yield return new WaitForSeconds(stayDuration + hold);

        // Only disappear if we're still the current popup
        if (currentPopup == this)
        {
            Debug.Log($"Popup auto-disappearing after {stayDuration} seconds");
            DestroyPopup();
        }
    }

    /// <summary>
    /// Manually destroy this popup (called when a new one is created)
    /// </summary>
    public void DestroyPopup()
    {
        // ClearCurrentPopup() and the auto-disappear timer can both land on the same popup;
        // only one fade-out should run.
        if (isDestroying) return;
        isDestroying = true;

        if (!gameObject.activeInHierarchy)
        {
            // Can't run a coroutine on an inactive object (e.g. canvas hidden at level end)
            if (currentPopup == this) currentPopup = null;
            Destroy(gameObject);
            return;
        }

        // Quick fade out before destroying (or the flight to the hen)
        if (flyTo.HasValue) { StopAllCoroutines(); StartCoroutine(FlyAndDestroy()); return; }
        StartCoroutine(FadeOutAndDestroy());
    }

    /// The receipt flies to flyTo (the hen) in a low arc, shrinking, and is gone there.
    private IEnumerator FlyAndDestroy()
    {
        if (currentPopup == this) currentPopup = null;
        foreach (Transform child in transform) if (child.name == "Sparkle") Destroy(child.gameObject);
        var from = rectTransform.anchoredPosition; var to = flyTo.Value; var s0 = rectTransform.localScale.x; canvasGroup.alpha = 1f;
        for (var t = 0f; t < FlightSeconds; t += Time.deltaTime)
        {
            var k = t / FlightSeconds; var e = k * k;   // slow away, fast in
            rectTransform.anchoredPosition = Vector2.Lerp(from, to, e) + new Vector2(0f, 50f * Mathf.Sin(k * Mathf.PI));
            rectTransform.localScale = Vector3.one * Mathf.Lerp(s0, s0 * 0.28f, e);
            canvasGroup.alpha = k < 0.85f ? 1f : 1f - (k - 0.85f) / 0.15f;
            yield return null;
        }
        Destroy(gameObject);
    }

    /// <summary>
    /// Quick fade out animation before destruction
    /// </summary>
    private IEnumerator FadeOutAndDestroy()
    {
        var startAlpha = canvasGroup.alpha;
        var elapsedTime = 0f;

        while (elapsedTime < fadeOutDuration)
        {
            var t = elapsedTime / fadeOutDuration;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, t);
            if (pillMode) rectTransform.localScale = Vector3.one * (endScale * (1f - 0.6f * t));   // the pill shrinks away (animation B)
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Clear reference if this was the current popup
        if (currentPopup == this) currentPopup = null;

        Destroy(gameObject);
    }

    /// <summary>
    /// Smooth easing function
    /// </summary>
    private float EaseOutCubic(float t)
    {
        return 1f - Mathf.Pow(1f - t, 3f);
    }

    public static SimpleScorePopup CreateCombinedPopupWithFont(Transform parent, float basePoints,
        float bonusPoints = 0, TMP_FontAsset customFont = null, Sprite backgroundSprite = null)
    {
        // Create PARENT container (no graphic components)
        var popupObj = new GameObject("ScorePopup");
        popupObj.transform.SetParent(parent, false);

        var rectTransform = popupObj.AddComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(300, 300);

        // Add popup script to parent
        // Add popup script to parent
        var popup = popupObj.AddComponent<SimpleScorePopup>();

        // Set position
        rectTransform.anchoredPosition = popup.defaultSpawnPosition + new Vector2(
            Random.Range(-popup.randomRange / 2f, popup.randomRange / 2f),
            Random.Range(-50f, 50f)
        );
        if (NextAtScreen.HasValue && parent is RectTransform parentRect)
        {
            var canvas = parentRect.GetComponentInParent<Canvas>();
            var cam = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.rootCanvas.worldCamera : null;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, NextAtScreen.Value, cam, out var local))
            {
                // the parent's pivot to its centre, where a new RectTransform's anchors are
                var r = parentRect.rect; local -= new Vector2(r.center.x, r.center.y);
                if (NextExact)
                {
                    // (this branch returned here until 23 December 2026 night, before the receipt was built: nothing showed)
                    rectTransform.anchoredPosition = local; popup.moveUpDistance = RiseOverCustomer; popup.stayDuration = StayOverCustomer;
                    if (NextFlyToScreen.HasValue && RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, NextFlyToScreen.Value, cam, out var goal))
                    { popup.flyTo = goal - new Vector2(r.center.x, r.center.y); popup.stayDuration = StayBeforeFlight; }
                }
                else
                {
                // the two places mirror each other about the screen's middle (owner, 18 November 2026: "position them
                // symmetrically on the left and right. don't go too much towards the edge"): the served side picks the
                // place; the receipt (300 wide at its full 1.2 size) stays 60 inside the edge
                var half = r.width / 2f; var receiptHalf = 150f * popup.endScale;
                var side = Mathf.Min(half * 0.36f, half - receiptHalf - 60f);
                local.x = Mathf.Sign(local.x == 0f ? 1f : local.x) * Mathf.Max(0f, side);
                // the height it always had (owner, 18 November 2026, after a test run: "the receipt is too low, use the
                // previous height"): it ends where the old receipt ended (620), starting a little under it so the rise shows.
                // At the bubble's own height it began 150 to 300 lower than that.
                local.y = popup.defaultSpawnPosition.y - 40f;
                rectTransform.anchoredPosition = local;
                popup.moveUpDistance = RiseOverCustomer; popup.stayDuration = StayOverCustomer;
                // chapters 1 and 2: the same short stay, then the flight to the hen (23 December 2026 night)
                if (NextFlyToScreen.HasValue && RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, NextFlyToScreen.Value, cam, out var goal2))
                { popup.flyTo = goal2 - new Vector2(r.center.x, r.center.y); popup.stayDuration = StayBeforeFlight; }
                }
            }
        }
        NextAtScreen = null; NextExact = false; NextFlyToScreen = null;

        // The receipt restyled as a till receipt (owner, 19 November 2026: "restyle the receipt card too ... improve our
        // receipt using that style"; "don't put title text on receipt"): zigzag ends, dashed lines, no title (Resources/UI/receipt_paper, the same
        // shape and paper place as the white receipt it replaces; Store/ui/receipt_2026-11-19/build.py)
        var restyled = backgroundSprite != null ? Resources.Load<Sprite>("UI/receipt_paper") : null;
        if (restyled != null) backgroundSprite = restyled;
        var pillArt = backgroundSprite != null ? PillSprite(TipLevel.Ok) : null;   // the cookie pill (23 December 2026)
        if (pillArt != null)
        {
            popup.pillMode = true; backgroundSprite = null; rectTransform.sizeDelta = new Vector2(PillW, PillH);
            var bg = new GameObject("Background", typeof(RectTransform), typeof(Image)); bg.transform.SetParent(popupObj.transform, false);
            var bgr = (RectTransform)bg.transform; bgr.anchorMin = Vector2.zero; bgr.anchorMax = Vector2.one; bgr.offsetMin = bgr.offsetMax = Vector2.zero;
            popup.pillImage = bg.GetComponent<Image>(); popup.pillImage.sprite = pillArt; popup.pillImage.raycastTarget = false;
            var sh = bg.AddComponent<Shadow>(); sh.effectColor = new Color(0.24f, 0.15f, 0.08f, Ticket ? 0.22f : 0.3f); sh.effectDistance = new Vector2(0f, Ticket ? -4f : -6f);
            var coinArt = Ticket ? null : Resources.Load<Sprite>("UI/tab_coin");   // the ticket has its coin painted on the stub
            if (coinArt != null)
            {
                var cgo = new GameObject("Coin", typeof(RectTransform), typeof(Image)); cgo.transform.SetParent(popupObj.transform, false);
                var crt = (RectTransform)cgo.transform; crt.sizeDelta = Vector2.one * (PillH * 0.64f); crt.anchoredPosition = new Vector2(-PillW * 0.23f, PillH * 0.03f);
                var ci = cgo.GetComponent<Image>(); ci.sprite = coinArt; ci.preserveAspect = true; ci.raycastTarget = false;
            }
        }

        // Create BACKGROUND child (separate GameObject)
        if (backgroundSprite != null)
        {
            var bgObj = new GameObject("Background");
            bgObj.transform.SetParent(popupObj.transform, false);

            var bgRect = bgObj.AddComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;

            var bgImage = bgObj.AddComponent<Image>();
            bgImage.sprite = backgroundSprite;

            // ADD SHADOW COMPONENT
            var shadow = bgObj.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.5f); // Semi-transparent black
            shadow.effectDistance = new Vector2(15f, -15f); // Offset: right 5, down 5
            shadow.useGraphicAlpha = true; // Respect the image's alpha

            Debug.Log($"Added background image: {backgroundSprite.name}");
        }

        // Create TEXT child (separate GameObject)
        var textObj = new GameObject("Text");
        textObj.transform.SetParent(popupObj.transform, false);

        var textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        // Above the white receipt's barcode (paper 4.png; the owner went back to the white receipt on 16 October
        // after the gingham note of 14 October, which had the text at (0, -24))
        textRect.anchoredPosition = new Vector2(-5f, 20f);
        if (popup.pillMode) { textRect.offsetMin = new Vector2(PillW * 0.40f, 0f); textRect.offsetMax = new Vector2(-PillW * 0.06f, 0f); textRect.anchoredPosition = new Vector2(PillW * 0.17f, PillH * 0.03f); }
        if (popup.pillMode && Ticket) { textRect.offsetMin = new Vector2(PillW * 0.36f, 0f); textRect.offsetMax = new Vector2(-PillW * 0.06f, 0f); textRect.anchoredPosition = new Vector2(41f, 1f); }   // the middle of the ticket's long part

        var textComponent = textObj.AddComponent<TextMeshProUGUI>();
        textComponent.fontSize = popup.pillMode ? (Ticket ? 54f : 64f) : popup.fontSize;
        textComponent.fontStyle = popup.fontStyle;
        textComponent.alignment = TextAlignmentOptions.Center;

        if (customFont != null)
            textComponent.font = customFont;
        else if (popup.popupFont != null) textComponent.font = popup.popupFont;

        // MANUALLY ASSIGN the text component to the popup script
        popup.textComponent = textComponent;
        Debug.Log($"Manually assigned text component: {textComponent != null}");

        // Show the popup
        popup.ShowCombinedPopup(basePoints, bonusPoints);

        return popup;
    }


    /// <summary>
    /// Static method to manually clear current popup
    /// </summary>
    public static void ClearCurrentPopup()
    {
        if (currentPopup != null) currentPopup.DestroyPopup();
    }

    /// <summary>
    /// Check if there's currently a popup visible
    /// </summary>
    public static bool HasActivePopup()
    {
        return currentPopup != null;
    }

    private void OnDestroy()
    {
        // Clear reference if this was the current popup
        if (currentPopup == this) currentPopup = null;
    }
}