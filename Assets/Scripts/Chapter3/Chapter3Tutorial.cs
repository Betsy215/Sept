using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Chapter 3's first-day tutorial (owner, 22 December 2026: "we would need a tutorial for chapter 3 as well, so player
/// know how to make the cookies. Give a quick tutorial for each step that includes the bake in the oven for cookies and
/// also use one cookie as example to show how to make the cookie ... I want milk to be default so we can probably
/// mention extra milk in the kitchen as well during tutorial").
///
/// Shown once, on chapter 3's day 1 the first time it is played (the save's lesson list: TutorialId). It looks like the
/// other chapters' tutorial (TutorialDirector): the taped note with one line, the glowing cookie hand bobbing over the
/// thing to tap. Unlike that one it blocks nothing: the player taps the real things, and every step goes on as soon as
/// the screen shows it done, so a player who is quicker than the note is never held up. While it guides, the day's
/// clock and the walk-ins wait (tutHold), and the guided customer has all the time in the world.
///
/// The steps, with the White Christmas tree (white cream, green cream, sprinkles) as the example cookie:
///  1 to the kitchen; 2 tap an oven; 3 while it bakes: the big milk refills the table's milk bottle; 4 wait for the
///  batch; 5 back to the counter; then the first customer walks in and orders the tree; 6 a tree from its tray onto the
///  board; 7 white cream; 8 green cream; 9 the sprinkles; 10 the finished cookie to the customer; 11 seated, they order
///  milk: tap the milk bottle; then the holding plate and the trash can, each used once (a cookie from a tray, a tap
///  rests it on the plate, a tap brings it back, the trash can takes it; 23 December 2026); then the day runs as
///  usual, and 12 the first table to clean is shown once.
/// </summary>
public partial class Chapter3Proto
{
    public const string TutorialId = "c3tutorial";
    /// Test scripts (the editor bots) can switch the tutorial off.
    public static bool SkipTutorial;
    private bool tutHold;              // the tutorial holds the day: no clock, no walk-ins
    private Guest tutGuest;            // the guided customer
    private int tutDesign = -1;        // the next customer orders exactly this design
    private int bigTaps;               // taps on the kitchen's big milk or cocoa bag

    private GameObject tutCanvas;
    private RectTransform tutRect, tutHand, tutNoteRt;
    private TextMeshProUGUI tutWords;
    private TapedNote tutNote;
    private RectTransform tutTarget;   // what the hand points at now (null: no hand)
    private string tutSaid;
    private float tutBob, tutNoteY = NoteTop;

    private bool TutorialDue(int day)
    {
        if (!Real || SkipTutorial || day != 1) return false;
        var sm = SessionManager.Instance;
        return sm != null && !sm.LessonSeen(TutorialId) && !sm.IsDayDone(level.CurrentDayIndex);
    }

    private IEnumerator Tutorial()
    {
        // the first thing of the day: the "New cookie!" cards and their demo come after it (FreshDay, 26 December 2026)
        yield return null;
        yield return new WaitForSeconds(0.8f);
        TutorialUi();

        // ---- the welcome: six stickers, one by one, a tap for the next (owner, 23 December 2026) ----
        foreach (var line in Welcome) yield return Sticker(line, null);

        // ---- the first customer walks in and orders the example cookie ----
        tutDesign = TreeDesign(); spawnTimer = SpawnGap;
        Guide(null, null);
        while (tutGuest == null && running) yield return null;
        while (tutGuest != null && !tutGuest.waiting && running) yield return null;   // walked up, the bubble shows
        yield return new WaitForSeconds(0.8f);

        // ---- their snowflakes, as chapter 1 explains the flowers (28 December 2026; owner: "we will need to adjust the tutorial text") ----
        if (tutGuest != null && tutGuest.flakes != null)
        {
            var flakes = tutGuest.flakes; flakes.flaunt = true;
            yield return Sticker("These snowflakes show\ncustomer's patience level", () => flakes.root);
            yield return Sticker("They melt slowly.\nServe before they are gone!", () => flakes.root);
            flakes.flaunt = false;
        }

        // ---- the kitchen, shown by itself: the ovens and the big milk; then back to the counter ----
        var ksm = KitchenSceneManager.Instance;
        if (ksm != null && !ksm.IsKitchenOpen) ksm.OpenKitchen();
        for (var t = 0f; t < 3f && KitchenOven(out _) == null; t += Time.deltaTime) yield return null;
        if (ksm != null && ksm.IsKitchenOpen)
        {
            yield return Sticker("Cookies can be baked in any oven", () => KitchenOven(out _));
            yield return Sticker("Drinks get refilled here", KitchenMilk);
            ksm.CloseKitchen();
        }
        for (var t = 0f; t < 2f && ksm != null && ksm.IsKitchenOpen; t += Time.deltaTime) yield return null;
        yield return new WaitForSeconds(0.5f);

        // ---- 6-10: the tree from its tray, white cream, green cream, sprinkles, serve ----
        var tree = TreeDesign(); var steps = tree >= 0 ? Designs[tree].steps : "36j";
        while (running && tutGuest != null && tutGuest.order.Exists(i => i.kind == 0 && !i.served))
        {
            var c = TutorialCookie(steps);
            var held = c == null ? System.Array.Find(plate, x => x != null && x.view != null && x.shape == 0 && steps.StartsWith(x.steps)) : null;   // the tree was set aside on the holding plate
            if (held != null && (board[0] == null || (CookieShop.BoardSlots > 1 && board[1] == null))) Guide("Tap the cookie to bring it back", held.view);
            else if (c == null)
            {
                if (board[0] != null && (CookieShop.BoardSlots < 2 || board[1] != null))
                    Guide("Board's full! Tap the trash, then a cookie", tool == ToolTrash ? board[0].view : toolRt[ToolTrash]);
                else if (tray[0] <= 0)
                {
                    // every tree went in the trash (they may since 23 December 2026): bake more, or the held day waits for ever
                    var ksm2 = KitchenSceneManager.Instance; var open = ksm2 != null && ksm2.IsKitchenOpen;
                    var oven = open ? KitchenOven(out var baking) : null;
                    if (!open) Guide("Out of trees! Swipe to the kitchen to bake", FindRect("KitchenButton"));
                    else if (oven != null && !OvenBaking()) Guide("Tap the oven to bake", oven);
                    else Guide("Cookies are baking...", null);
                }
                else Guide("Tap the tree tray to grab a cookie", trayRt[0]);
            }
            else if (c.steps.Length >= steps.Length) Guide("All done! Tap it to serve", c.view);
            else
            {
                var next = steps[c.steps.Length]; var want = next == 'j' ? ToolJar : next - '0';
                var words = next == 'j' ? "Now the deco jar, then the cookie"
                          : c.steps.Length == 0 ? "Tap the " + CreamName(want) + " cream, then the cookie"
                          : "Now the " + CreamName(want) + " cream, then the cookie";
                Guide(words, tool == want ? c.view : toolRt[want]);
            }
            yield return null;
        }

        // ---- 11: seated, they order milk ----
        var g = tutGuest;
        if (g != null && g.visit == 0 && running)
        {
            Guide("Yay! Now they'll sit and want a drink", null);
            var waitUntil = Time.time + 2.5f; while (Time.time < waitUntil) yield return null;
            Guide(null, null);
            for (var t = 0f; t < 30f && g.rt != null && !(g.seat >= 0 && g.waiting && g.order.Exists(i => i.kind == 1 && !i.served)); t += Time.deltaTime) yield return null;
            while (running && g.rt != null && g.waiting && g.order.Exists(i => i.kind == 1 && !i.served))
            {
                var inKitchen = KitchenSceneManager.Instance != null && KitchenSceneManager.Instance.IsKitchenOpen;
                var close = inKitchen ? FindObjectOfType<CloseKitchenButton>() : null;
                if (milk > 0 && !inKitchen && !milkHeld) Guide("Tap the milk...", milkImg != null ? milkImg.rectTransform : null);   // two taps since 22 December 2026 evening
                else if (milk > 0 && !inKitchen) Guide("...then their bubble!", g.bubble);
                else if (milk > 0) Guide("Swipe back to serve the milk", close != null ? close.GetComponent<RectTransform>() : null);
                else if (!inKitchen) Guide("Out of milk! Get more in the kitchen", FindRect("KitchenButton"));
                else Guide("Tap the big milk to fill up", KitchenMilk());
                yield return null;
            }
        }

        // Since 23 December 2026 night the cookie gets a cream first, so what the plate and the trash can are for shows
        // (owner: "show it with a cookie that put a cream on it, so it's more clear what it is used for"; "make a cookie,
        // put it in serve plate, take it back to deco plate then trash it, the tutorial should be this way").
        // ---- the holding plate and the trash can, each used once (owner, 23 December 2026: "The tutorial needs to
        // mention trashcan and serve plate as well, direct player to use both in the tutorial"): a cookie from a tray, a
        // tap rests it on the plate, a tap brings it back, the trash can takes it ----
        if (running && CookieShop.PlateOn)
        {
            var phase = 0; var thrown = trashed;
            while (running)
            {
                Cookie onBoard = null, onPlate = null;
                foreach (var b in board) if (b != null && b.view != null) { onBoard = b; break; }
                foreach (var b in plate) if (b != null && b.view != null) { onPlate = b; break; }
                var full = board[0] != null && (CookieShop.BoardSlots < 2 || board[1] != null);
                if (phase == 0) thrown = trashed; else if (trashed > thrown) break;   // the trash can used after the plate: done
                if (phase == 0 && onPlate != null) phase = 1;
                if (phase == 1 && (onPlate == null || full)) phase = 2;                // it is back (or cannot come back)
                if (phase == 0)
                {
                    var from = tray[0] > 0 ? 0 : shapesOpen > 1 && tray[1] > 0 ? 1 : -1;   // a tree, the cookie the player knows: the other one has its card after the tutorial
                    var cream = onBoard != null && onBoard.steps.Length == 0 ? FirstCream(onBoard.shape) : -1;
                    if (cream >= 0) Guide("Tap the " + CreamName(cream) + " cream, then the cookie", tool == cream ? onBoard.view : toolRt[cream]);
                    else if (onBoard != null) Guide("Tap the holding plate: the cookie waits there", plateRt);
                    else if (from >= 0) Guide("One more thing! Tap a tray to grab a cookie", trayRt[from]);
                    else break;                                                        // no cookie left to show it with
                }
                else if (phase == 1) Guide("You can hold cookies here to use later", onPlate.view);   // the owner's words, 23 December 2026 night; the hand points at the cookie to tap
                else
                {
                    var bad = onBoard ?? onPlate; if (bad == null) break;
                    Guide("Don't need it? Tap the trash can, then the cookie", tool == ToolTrash ? bad.view : toolRt[ToolTrash]);
                }
                yield return null;
            }
        }

        var sm = SessionManager.Instance; if (sm != null) sm.MarkLessonSeen(TutorialId);
        Guide(null, null);   // no "keep everyone happy" note (owner, 22 December 2026 evening: "we don't need that")

        // ---- 12: the first table to clean, once. The day is still held: nobody else walks in before the tutorial ends
        // (owner, 23 December 2026 night: "just use one customer in tutorial, don't let another comes in during tutorial");
        // it waits for the seated customer to leave (at most 60 s), not for a table nobody sits at ----
        for (var t = 0f; t < 60f && running && !dirty[0] && !dirty[1] && (seats[0] != null || seats[1] != null); t += Time.deltaTime) yield return null;
        var s = dirty[0] ? 0 : dirty[1] ? 1 : -1;
        if (s >= 0)
            for (var t = 0f; t < 20f && running && dirty[s]; t += Time.deltaTime)
            {
                var sign = seatTop[s] != null ? seatTop[s].Find("CleanMe") as RectTransform : null;
                Guide("Tap to clean the table", sign);
                yield return null;
            }
        // the tutorial used cookies and milk and was paid: the real day starts from the beginning (FreshDay)
        FreshDay();
    }

    /// The day as it starts, after the first-day tutorial (owner, 24 December 2026: "the tutorial is consuming the
    /// cookie in the game, so when the game starts, there's like no cookies left. After the tutorial in chapter 3, I
    /// want to level starts, so tutorial will not affect gameplay, basically reset the game after tutorial finished").
    /// The trays have their first batch again, the milk is full, the board, the plate and the tables are clear, the
    /// clock and the day's money start at zero (what the tutorial's customer paid leaves the wallet again), the kitchen
    /// bakes nothing; then "We're open!". Not a coroutine: BeginDay stops every routine of this screen, the tutorial's too.
    private void FreshDay()
    {
        TutorialEnd();
        var sc = level != null ? level.scoreManager : null;
        if (sc != null)
        {
            var got = sc.PaidSaleToday + sc.PaidTipsToday;
            if (got > 0f && SessionManager.Instance != null) SessionManager.Instance.AddScoreImmediately(-got);
            sc.ResetScore();
        }
        var ksm = KitchenSceneManager.Instance; if (ksm != null && ksm.IsKitchenOpen) ksm.CloseKitchen();
        KitchenDay.End();
        liveStars = -1; trashed = 0;
        BeginDay(shapesOpen, creamsOpen);
        var cards = cardsAfterTutorial; cardsAfterTutorial = null;   // the day's "New cookie!" cards and demo, then "We're open!"
        if (cards != null && cards.Count > 0) StartCoroutine(ShapeCard(cards)); else DayBoard.Show(false);
    }

    // The welcome, word for word (owner, 23 December 2026)
    private static readonly string[] Welcome =
    {
        "We arrived in our cabin in the woods!",
        "Here things are little different.",
        "Customers are more patient in the warm and cozy cabin",   // "have patience forever" until the snowflakes of 28 December 2026
        "However, people wait outside to get in,",
        "Serve fast so we serve more customers!",
        "Are you ready to make crispy cookies?",
    };
    private bool tutTapped;
    /// A tutorial note is up: a swipe must not open or close the kitchen under it (KitchenSwipe reads the finger itself).
    public static bool NoteUp => Instance != null && Instance.noteUp;
    private bool noteUp;

    /// One sticker: the note with its words (and the hand over a thing, when given) until a tap anywhere. A see-through
    /// sheet under the note takes that tap, so nothing behind it is tapped by mistake; a tap in the first half second
    /// does not count (the last sticker's tap).
    private IEnumerator Sticker(string words, System.Func<RectTransform> target)
    {
        var sheet = new GameObject("TutorialTap", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var sc = sheet.GetComponent<Canvas>(); sc.renderMode = RenderMode.ScreenSpaceOverlay; sc.sortingOrder = 59;
        var img = new GameObject("Sheet", typeof(RectTransform), typeof(Image)).GetComponent<Image>(); img.transform.SetParent(sheet.transform, false);
        img.rectTransform.anchorMin = Vector2.zero; img.rectTransform.anchorMax = Vector2.one; img.rectTransform.offsetMin = img.rectTransform.offsetMax = Vector2.zero;
        img.color = new Color(0f, 0f, 0f, 0f);
        Tap(img, () => tutTapped = true, true);
        var shown = 0f; tutTapped = false; noteUp = true;
        while (running)
        {
            Guide(words, target != null ? target() : null);
            var up = Time.timeScale > 0f && !RecipeCard.Running && !DayBoard.Showing;
            if (up) shown += Time.unscaledDeltaTime;
            if (tutTapped) { if (up && shown > 0.5f) break; tutTapped = false; }
            yield return null;
        }
        noteUp = false;
        Destroy(sheet);
        Guide(null, null);
        yield return new WaitForSeconds(0.15f);
    }

    /// The design the tutorial uses: the green tree (shape 0, open on day 1).
    private static int TreeDesign() { for (var d = 0; d < Designs.Length; d++) if (Designs[d].shape == 0 && Designs[d].day == 1) return d; return 0; }
    /// The tree on the board that is furthest along the example's steps (null: none on the board).
    private Cookie TutorialCookie(string steps)
    {
        Cookie best = null;
        foreach (var c in board) if (c != null && c.view != null && c.shape == 0 && steps.StartsWith(c.steps) && (best == null || c.steps.Length > best.steps.Length)) best = c;
        return best;
    }
    /// The cream an open design of this shape starts with (the tutorial's day lets a cookie follow an open design only), or -1.
    private int FirstCream(int shape)
    {
        for (var d = 0; d < Designs.Length; d++) if (DesignOpen(d) && Designs[d].shape == shape && Designs[d].steps.Length > 0 && Designs[d].steps[0] != 'j') { var b = Designs[d].steps[0] - '0'; if (b >= 0 && b < Creams && toolRt[b] != null) return b; }
        return -1;
    }
    private static string CreamName(int b) => b switch { 0 => "white", 1 => "chocolate", 2 => "red", 3 => "green", 4 => "blue", 5 => "pink", 6 => "yellow", _ => "" };

    // ---- the kitchen's pieces ----
    private static RectTransform KitchenOven(out bool baking)
    {
        baking = false; OvenKitchenBase pick = null;
        foreach (var o in FindObjectsOfType<OvenKitchenBase>())
        {
            if (o == null || !o.owned || !o.gameObject.activeInHierarchy || o.gameObject.scene.name != "KitchenScene") continue;
            if (o.IsBaking) { baking = true; return o.GetComponent<RectTransform>(); }
            if (pick == null) pick = o;
        }
        return pick != null ? pick.GetComponent<RectTransform>() : null;
    }
    private static bool OvenBaking() { KitchenOven(out var baking); return baking; }
    private static RectTransform KitchenMilk()
    {
        foreach (var k in FindObjectsOfType<Chapter3Kitchen>()) if (k != null && k.kind == 1 && k.gameObject.activeInHierarchy) return k.GetComponent<RectTransform>();
        return null;
    }
    private static RectTransform FindRect(string name) { var o = GameObject.Find(name); return o != null ? o.GetComponent<RectTransform>() : null; }

    // ---- the note and the hand ----
    private const float NoteW = 940f, NoteH1 = 210f, NoteLine = 70f, NoteTop = -330f;

    private void TutorialUi()
    {
        if (tutCanvas != null) return;
        tutCanvas = new GameObject("Chapter3Tutorial", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));   // no raycaster: it never takes a tap
        var canvas = tutCanvas.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 60;
        var scaler = tutCanvas.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f); scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        tutRect = (RectTransform)tutCanvas.transform;

        var box = new GameObject("Note", typeof(RectTransform), typeof(Image)).GetComponent<Image>(); box.transform.SetParent(tutRect, false); box.raycastTarget = false;
        tutNoteRt = box.rectTransform; tutNoteRt.anchorMin = tutNoteRt.anchorMax = tutNoteRt.pivot = new Vector2(0.5f, 1f);
        tutNoteRt.anchoredPosition = new Vector2(0f, NoteTop); tutNoteRt.sizeDelta = new Vector2(NoteW, NoteH1);
        tutWords = new GameObject("Words", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>(); tutWords.transform.SetParent(tutNoteRt, false);
        if (font != null) tutWords.font = font; tutWords.raycastTarget = false;
        tutNote = TapedNote.Dress(box, tutWords, 60f); TapedNote.FitWords(tutWords.rectTransform);
        foreach (var gr in tutNoteRt.GetComponentsInChildren<Graphic>(true)) gr.raycastTarget = false;
        box.gameObject.SetActive(false);

        var hand = new GameObject("Hand", typeof(RectTransform), typeof(Image)).GetComponent<Image>(); hand.transform.SetParent(tutRect, false);
        hand.sprite = Resources.Load<Sprite>("Tutorial/pointer_hand") ?? Resources.Load<Sprite>("Tutorial/arrow"); hand.preserveAspect = true; hand.raycastTarget = false;
        tutHand = hand.rectTransform; tutHand.anchorMin = tutHand.anchorMax = new Vector2(0.5f, 0.5f); tutHand.pivot = new Vector2(0.5f, 0f); tutHand.sizeDelta = new Vector2(170f, 170f);
        var cg = hand.gameObject.AddComponent<CanvasGroup>(); cg.blocksRaycasts = false; cg.interactable = false;
        GlowFx.Shine(hand);
        hand.gameObject.SetActive(false);
    }

    /// One line on the note (null: no note) and the hand over target (null: no hand). Called every frame of a step.
    private void Guide(string words, RectTransform target)
    {
        if (tutCanvas == null) return;
        var hidden = Time.timeScale == 0f || RecipeCard.Running || DayBoard.Showing || DemoRunning;   // paused, a card is up, or the demo plays
        tutTarget = target;
        var noteOn = !hidden && !string.IsNullOrEmpty(words);
        if (noteOn && words != tutSaid)
        {
            tutWords.text = words; tutNoteRt.sizeDelta = new Vector2(NoteW, NoteH1); tutWords.ForceMeshUpdate();
            tutNoteRt.sizeDelta = new Vector2(NoteW, NoteH1 + (Mathf.Max(1, tutWords.textInfo.lineCount) - 1) * NoteLine);
        }
        var wasOn = tutNoteRt.gameObject.activeSelf;
        if (noteOn != wasOn) tutNoteRt.gameObject.SetActive(noteOn);
        if (noteOn && (!wasOn || words != tutSaid) && tutNote != null && !wasOn) tutNote.Appear();   // slides in when it newly shows, as TutorialDirector's
        if (noteOn) tutSaid = words; else if (string.IsNullOrEmpty(words)) tutSaid = null;

        var handOn = !hidden && target != null && target.gameObject.activeInHierarchy;
        if (tutHand.gameObject.activeSelf != handOn) tutHand.gameObject.SetActive(handOn);
        if (!handOn) return;
        // the fingertip just over the target's top edge, bobbing up and down (TutorialDirector.Pulse)
        var corners = new Vector3[4]; target.GetWorldCorners(corners);
        var top = (corners[1] + corners[2]) * 0.5f;
        var canvas = target.GetComponentInParent<Canvas>(); var cam = canvas != null && canvas.rootCanvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.rootCanvas.worldCamera : null;
        var screen = RectTransformUtility.WorldToScreenPoint(cam, top);
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(tutRect, screen, null, out var local)) return;
        tutBob += Time.unscaledDeltaTime * 6.5f;
        tutHand.anchoredPosition = local + new Vector2(0f, 6f + 26f + 26f * Mathf.Sin(tutBob));
        // the note goes down to the middle when the hand works in its band at the top
        var fromTop = tutRect.rect.height * 0.5f - local.y;
        var y = fromTop < -NoteTop + NoteH1 + 230f ? -tutRect.rect.height * 0.46f : NoteTop;
        if (!Mathf.Approximately(tutNoteY, y)) { tutNoteY = y; tutNoteRt.anchoredPosition = new Vector2(0f, y); }   // only on a change: the note's own slide and sway move it too
    }

    private void TutorialEnd()
    {
        if (tutCanvas != null) Destroy(tutCanvas);
        tutCanvas = null; tutRect = tutHand = tutNoteRt = null; tutWords = null; tutNote = null; tutSaid = null; tutTarget = null;
        tutHold = false; tutGuest = null; tutDesign = -1; tutNoteY = NoteTop; noteUp = false;
    }
}
