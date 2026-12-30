using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// The shop as a white glass case (owner's pick of 26 December 2026: "Build B2 with 2, paper label"; before it the
/// rounded glass pane of ShopGlass): cream posts, a mint top board and base board, a square pane of glass between
/// them, a mint shelf under every row of cookies, each price on a paper label with a dotted mint line. Three columns
/// across the whole case, no arrow buttons (a finger drags the rows, which fade at the window's edges), the journal
/// book standing on the case. Pieces: Resources/UI/case_* (Store/ui/shop_window_2026-12-26/round3/case_sprites.py,
/// the recipes of the picked drawing). Every size here is the drawing's pixels (a phone 1320 wide) times U, the canvas
/// units one of its pixels takes. The case has its true shape: its group is not squashed (the glass pane's group is
/// 1 x 0.8, which drew the cookies a fifth too flat). Without the pieces the shop keeps its glass pane.
public static class ShopCase
{
    public const float U = 0.74f;                              // canvas units per pixel of the drawing
    private const float Width = 1200f * U;                     // the case, post to post
    private const float WindowWidth = 1140f * U;               // the glass, and the cards' window in it
    private const float WindowTop = 196f * U, WindowBottom = 60f * U;   // the window's top and bottom edge inside the case's
    private const float WantHeight = 1750f * U;                // the case's height where the screen has the room
    private const float BookRise = 222f * U, ScoreAir = 30f, ButtonAir = 62f;   // the book above the case's top edge; air under the EARNED line and over the buttons' rectangles
    public const float BarHeight = 84f;                        // the tabs' touch row above the window (their pills' middle is 39 above it)
    public const float TabRowHalf = 500f * U;                  // the three pills together, from the middle
    private const float PillHeight = 86f * U, PillGap = 18f * U;
    public const float FirstRow = 300f * U, RowPitch = 432f * U, ColumnPitch = 360f * U;   // the first shelf line under the window's top; rows; columns
    public const float BelowLastRow = 150f * U;                // under the last shelf line: its label and some air
    public const float CardScale = 0.56f;                      // a card's picture box of 400 x 340 becomes the drawing's 296 x 262 pixels
    private const float PriceScale = 0.66f;                    // the price's 100 pt letters become the drawing's 50 pixels
    public const float PriceUnderLine = 51f * U;               // the price's middle under its row's shelf line
    private const float Haze = 0.6f, Veil = 0.36f;             // the glass: the blurred background over the sharp one, and white
    private static readonly int[] LabelWidths = { 130, 152, 174, 196, 218, 240, 262 };   // the paper labels' pictures, by their paper's width in pixels
    public static readonly Color Ink = new Color(92f / 255f, 51f / 255f, 24f / 255f);   // a price the wallet can pay (the others are red, ShopItemController)

    private static Sprite Piece(string name) => Resources.Load<Sprite>("UI/" + name);
    public static bool Ready => Piece("case_post") != null && Piece("case_top") != null && Piece("case_base") != null && Piece("case_shelf") != null && Piece("case_pill") != null && Piece("case_label_130") != null;

    /// The cards' window (the group, and the masked panel inside it) between the EARNED line and the buttons: as tall
    /// as the drawing where the screen allows, shorter on a squarer screen (iPad), where the EARNED line also moves up
    /// as far as it can to make room for the book.
    public static void Frame(RectTransform group, RectTransform viewport, TMP_Text score)
    {
        var canvas = group.parent as RectTransform; if (canvas == null) return;
        group.localScale = Vector3.one;
        Canvas.ForceUpdateCanvases();
        var corners = new Vector3[4];
        var buttonsTop = canvas.rect.yMin + 292f; var found = false;
        foreach (var n in new[] { "NextLevelButton", "Get5Coins" })
        {
            var t = canvas.Find(n) as RectTransform; if (t == null || !t.gameObject.activeInHierarchy) continue;
            t.GetWorldCorners(corners); var y = canvas.InverseTransformPoint(corners[1]).y;
            buttonsTop = found ? Mathf.Max(buttonsTop, y) : y; found = true;
        }
        var caseBot = buttonsTop + ButtonAir;
        float scoreBottom = canvas.rect.yMax - 250f, scoreTop = canvas.rect.yMax - 130f;
        if (score != null)
        {
            score.ForceMeshUpdate(); var b = score.textBounds;
            if (b.size.y > 0f)
            {
                scoreBottom = canvas.InverseTransformPoint(score.rectTransform.TransformPoint(new Vector3(0f, b.min.y, 0f))).y;
                scoreTop = canvas.InverseTransformPoint(score.rectTransform.TransformPoint(new Vector3(0f, b.max.y, 0f))).y;
            }
        }
        var caseTop = scoreBottom - ScoreAir - BookRise; var wantTop = caseBot + WantHeight;
        if (caseTop < wantTop && score != null)
        {
            var room = Mathf.Max(0f, canvas.rect.yMax - (scoreTop - scoreBottom) * 0.25f - scoreTop);
            var up = Mathf.Min(room, wantTop - caseTop);
            if (up > 0f) { score.rectTransform.anchoredPosition += new Vector2(0f, up); caseTop += up; }
        }
        caseTop = Mathf.Min(caseTop, wantTop);
        var top = caseTop - WindowTop; var bottom = caseBot + WindowBottom;
        group.anchorMin = group.anchorMax = new Vector2(0.5f, 0.5f); group.pivot = new Vector2(0.5f, 0.5f);
        group.anchoredPosition = new Vector2(0f, (top + bottom) * 0.5f); group.sizeDelta = new Vector2(WindowWidth, Mathf.Max(400f, top - bottom));
        viewport.sizeDelta = group.sizeDelta;
    }

    /// Builds the case round the cards' window and lays the tabs' pills in its top. Returns the tabs' parts in the glass
    /// pane's own form, so the shop paints them the same way.
    public static ShopGlass.Parts Build(RectTransform group, RectTransform viewport, Image panelImage)
    {
        var w = group.rect.width; var h = group.rect.height;
        var caseTop = h * 0.5f + WindowTop; var caseBot = -h * 0.5f - WindowBottom; var caseH = caseTop - caseBot; var mid = (caseTop + caseBot) * 0.5f;

        // the cards' window: straight edges, the rows fade out at its top and bottom
        var oldMask = viewport.GetComponent<Mask>(); if (oldMask != null) oldMask.enabled = false;
        if (panelImage != null) panelImage.enabled = false;
        var window = viewport.GetComponent<RectMask2D>(); if (window == null) window = viewport.gameObject.AddComponent<RectMask2D>();
        window.softness = new Vector2Int(0, Mathf.RoundToInt(30f * U));

        // the glass: the shop's background blurred, a veil of white, light streaks
        var bg = ShopGlass.Background(group);
        var blurred = bg != null && bg.sprite != null ? ShopGlass.Blur(bg.sprite.texture) : null;
        if (blurred != null) group.gameObject.AddComponent<GlassOwner>().texture = blurred;
        var pane = ShopGlass.NewImage("CasePane", group, null, new Color(1f, 1f, 1f, 0f));
        ShopGlass.Box(pane.rectTransform, 0f, mid, w, caseH - 80f * U);
        pane.gameObject.AddComponent<RectMask2D>();
        if (blurred != null) { var back = ShopGlass.Backdrop(pane.rectTransform, bg, blurred).GetComponent<RawImage>(); var c = back.color; c.a = Haze; back.color = c; }
        var veil = ShopGlass.NewImage("Veil", pane.rectTransform, null, new Color(1f, 1f, 1f, Veil)); ShopGlass.Stretch(veil.rectTransform);
        var streaks = Piece("case_streaks");
        if (streaks != null) { var st = ShopGlass.NewImage("Streaks", pane.rectTransform, streaks, Color.white); ShopGlass.Stretch(st.rectTransform); }

        // a pill behind each tab
        var parts = new ShopGlass.Parts { barBottom = h * 0.5f };
        var pill = Piece("case_pill"); var rim = Piece("case_pill_rim"); var pillShadow = Piece("case_pill_shadow");
        for (var i = 0; i < parts.pills.Length; i++)
        {
            if (pillShadow != null) { var ps = ShopGlass.NewImage("CaseTabShadow" + i, group, pillShadow, Color.white); ps.type = Image.Type.Sliced; ps.pixelsPerUnitMultiplier = 1f / U; parts.shadows[i] = ps; }
            var p = ShopGlass.NewImage("CaseTab" + i, group, pill, Color.white); p.type = Image.Type.Sliced; p.pixelsPerUnitMultiplier = 1f / U;
            ShopGlass.Box(p.rectTransform, 0f, parts.barBottom + BarHeight * 0.5f - 3f, 200f, PillHeight);
            if (rim != null) { var pr = ShopGlass.NewImage("Rim", p.rectTransform, rim, Color.white); pr.type = Image.Type.Sliced; pr.pixelsPerUnitMultiplier = 1f / U; ShopGlass.Stretch(pr.rectTransform); }
            parts.pills[i] = p;
        }
        // back to front: the case's shadow, the glass, the pills, then the cards' window and the tabs (already there)
        for (var i = parts.pills.Length - 1; i >= 0; i--) { parts.pills[i].transform.SetAsFirstSibling(); if (parts.shadows[i] != null) parts.shadows[i].transform.SetAsFirstSibling(); }
        pane.transform.SetAsFirstSibling();
        var shadow = Piece("glass_shadow");
        if (shadow != null)
        {
            var cs = ShopGlass.NewImage("CaseShadow", group, shadow, new Color(1f, 1f, 1f, 0.8f)); cs.type = Image.Type.Sliced;
            ShopGlass.Box(cs.rectTransform, 8f * U, mid - 14f * U, Width + 60f, caseH + 80f); cs.transform.SetAsFirstSibling();
        }

        // in front of the window: the posts, then the boards (the book goes between them, PlaceBook)
        var post = Piece("case_post"); var postX = Width * 0.5f - 16f * U - 37f * U;
        for (var side = -1; side <= 1; side += 2)
        {
            var img = ShopGlass.NewImage(side < 0 ? "CasePostL" : "CasePostR", group, post, Color.white);
            ShopGlass.Box(img.rectTransform, side * postX, mid - 10f * U, 74f * U, caseH - 60f * U);
            if (side > 0) img.rectTransform.localScale = new Vector3(-1f, 1f, 1f);
        }
        var topBoard = ShopGlass.NewImage("CaseTop", group, Piece("case_top"), Color.white);
        ShopGlass.Box(topBoard.rectTransform, 0f, caseTop - 32f * U, 1284f * U, 168f * U);
        var baseBoard = ShopGlass.NewImage("CaseBase", group, Piece("case_base"), Color.white);
        ShopGlass.Box(baseBoard.rectTransform, 0f, caseBot + 18f * U, 1260f * U, 96f * U);
        return parts;
    }

    /// One tab's pill: white when its tab is open, a trace of white with a white ring when not.
    public static void PaintTab(ShopGlass.Parts parts, int index, float x, float width, bool open, bool visible)
    {
        if (parts == null || index < 0 || index >= parts.pills.Length || parts.pills[index] == null) return;
        var pill = parts.pills[index]; var sh = parts.shadows[index];
        pill.gameObject.SetActive(visible); if (!visible) { if (sh != null) sh.gameObject.SetActive(false); return; }
        var rt = pill.rectTransform; rt.anchoredPosition = new Vector2(x, rt.anchoredPosition.y); rt.sizeDelta = new Vector2(width - PillGap, PillHeight);
        pill.color = new Color(1f, 1f, 1f, open ? 0.925f : 0.275f);
        if (sh != null) { sh.gameObject.SetActive(open); sh.rectTransform.anchoredPosition = rt.anchoredPosition; sh.rectTransform.sizeDelta = new Vector2(rt.sizeDelta.x + 40f * U, 126f * U); }
    }

    /// One card on its shelf: the price smaller, on a paper label as wide as its words need; the cookie fitted into
    /// its box and standing on the label's top edge. The card's own scale must be CardScale.
    public static void DressCard(RectTransform card)
    {
        var icon = card.Find("ItemIcon") as RectTransform; var price = card.Find("PriceText") as RectTransform;
        if (icon == null || price == null) return;
        var img = icon.GetComponent<Image>(); var tm = price.GetComponent<TMP_Text>();
        if (img == null || img.sprite == null || tm == null) return;
        price.localScale = Vector3.one * PriceScale;
        // every card's the same: the chef's text carries 100 at its top from the old card and hung off the label. A star price keeps the
        // room on its left for the star (ShopManager.EnsureStarCard); without it the star lay on the number (29 December 2026)
        tm.margin = new Vector4(price.Find("StarIcon") != null ? Mathf.Max(0f, tm.margin.x) : 0f, 0f, 0f, -4.94f);
        var need = tm.GetPreferredValues(tm.text).x * PriceScale * CardScale / U + 64f;   // in the drawing's pixels: the words and 32 a side
        var pick = LabelWidths[LabelWidths.Length - 1];
        foreach (var lw in LabelWidths) if (lw >= need) { pick = lw; break; }
        var paper = Piece("case_label_" + pick);
        var label = card.Find("PriceLabel") as RectTransform;
        if (label == null && paper != null)
        {
            var go = new GameObject("PriceLabel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(card, false); go.transform.SetSiblingIndex(price.GetSiblingIndex());   // behind the price
            go.GetComponent<Image>().raycastTarget = false;
            label = (RectTransform)go.transform;
        }
        if (label != null)
        {
            label.GetComponent<Image>().sprite = paper;
            label.anchorMin = label.anchorMax = price.anchorMin; label.pivot = new Vector2(0.5f, 0.5f);
            label.sizeDelta = new Vector2((pick + 24f) * U, 110f * U) / CardScale;            // the picture carries 12 pixels of shadow a side
            label.anchoredPosition = price.anchoredPosition + new Vector2(0f, -2f * U / CardScale);
        }
        var sw = img.sprite.rect.width; var sh = img.sprite.rect.height; var k = Mathf.Min(360f / sw, 340f / sh);   // 360: a wide cookie (an oven, a tray) in an outer column touched the case's post at 400 (29 December 2026)
        img.preserveAspect = true;
        icon.anchorMin = icon.anchorMax = price.anchorMin; icon.pivot = new Vector2(0.5f, 0.5f);
        icon.sizeDelta = new Vector2(sw * k, sh * k);
        icon.anchoredPosition = price.anchoredPosition + new Vector2(0f, 43f * U / CardScale + sh * k / 2f);   // its foot 2 pixels over the label's top edge, on the shelf
    }

    /// The shelves, one under every row and on down the window, behind the cards in the scrolled content.
    public static void Shelves(RectTransform content, int rows, float contentHeight)
    {
        var sprite = Piece("case_shelf"); if (sprite == null) return;
        var fill = Mathf.CeilToInt((contentHeight - FirstRow) / RowPitch) + 1;   // empty shelves where no cards stand
        var count = Mathf.Max(rows, fill);
        for (var r = 0; ; r++)
        {
            var t = content.Find("Shelf" + r) as RectTransform;
            if (r >= count) { if (t == null) break; t.gameObject.SetActive(false); continue; }
            if (t == null)
            {
                var img = ShopGlass.NewImage("Shelf" + r, content, sprite, Color.white); t = img.rectTransform;
                t.SetSiblingIndex(r);
            }
            t.gameObject.SetActive(true);
            ShopGlass.Box(t, 0f, contentHeight * 0.5f - FirstRow - r * RowPitch - 41f * U, 1174f * U, 134f * U);
        }
    }

    /// The journal book stands on the case's top board, behind it (in the glass pane's shop it sat in the arrows' column).
    public static void PlaceBook(RectTransform group)
    {
        var top = group != null ? group.Find("CaseTop") : null; if (top == null) return;
        var caseTop = group.rect.height * 0.5f + WindowTop;
        ShopCookies.StandBookOn(group, top.GetSiblingIndex(), new Vector2(0f, caseTop + 118f * U), 280f * U);
    }
}
