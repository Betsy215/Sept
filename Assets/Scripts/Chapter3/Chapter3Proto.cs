using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Chapter 3 PLAY PROTOTYPE (owner, 18 December 2026: "let's prototype and build out chapter 3 in a test build so we can
/// first test out the game play flow ... we don't have to worry about the design for this test build. I just want to test
/// the play"). One self-contained test screen, opened by the "Chapter 3 test" button on the main menu (editor and
/// TestFlight only, Chapter3TestButton). It touches nothing of the real game: no save, no wallet, no level data.
///
/// The play, in the owner's words and answers (report boxes qa.c3p.*):
///  - one standing customer in the middle of the serve table; when the order is served in full and a table is free, they
///    sit down, enjoy it, order once more after a while, then leave; two table sets;
///  - customers arrive at a fixed interval, as in the other chapters;
///  - cookies: every oven bakes the same batch of 4, shared over the shapes open that day (2, 3 or 4 shapes); baked
///    cookies appear on small stacked trays on the serve table, one tray per shape;
///  - the decorating tray (seen flat) holds two cookies; every cookie takes the same three steps: a first cream, a second
///    cream of another colour, then sprinkles; one piping bag per cream colour; only a finished cookie can move;
///  - a tap on a finished cookie sends it to the serve plate (three places); a tap on the plate sends it to the customer
///    who ordered exactly that cookie; a cookie nobody ordered waits on the plate; the trash can throws one away;
///  - milk and hot cocoa: a bottle on the table with four serves each, refilled from the big one in the kitchen.
/// Everything a tester may want to change is in the numbers below. The art is placeholder (Docs/tools/c3art.py).
/// </summary>
public class Chapter3Proto : MonoBehaviour
{
    // ---- the numbers ----
    public static int GuestsPerDay = 8;
    public static float SpawnGap = 10f;               // seconds between customers walking in (when the spot is free)
    public static float StandPatience = 55f, PatiencePerExtraItem = 12f, SeatPatience = 45f, EatSeconds = 10f, BakeSeconds = 8f;
    public static int BatchSize = 4, TrayCap = 6, PlateCap = 3, DrinkServes = 4;
    public static float CookiePrice = 14f, DrinkPrice = 8f, TipShare = 0.3f;

    public static Chapter3Proto Instance;
    private static readonly string[] Shapes = { "star", "heart", "tree", "man" };
    private static readonly Color[] CreamColor = { new Color(0.99f, 0.97f, 0.93f), new Color(0.96f, 0.59f, 0.67f), new Color(0.48f, 0.30f, 0.20f) };
    private static readonly string[] BagNames = { "bag_white", "bag_pink", "bag_choco" };
    private static readonly string[] Who = { "Girl", "Boy", "Grandma", "Kid", "Chef", "Businessman", "Yoga" };
    private const int ToolJar = 3, ToolTrash = 4;

    private class Cookie { public int shape, c1 = -1, c2 = -1; public bool deco; public RectTransform view; }
    private class Item { public int kind, shape, c1, c2; public bool served; public RectTransform view; }   // kind 0 cookie, 1 milk, 2 cocoa
    private class Guest
    {
        public string who; public RectTransform rt; public Image img; public List<Item> order = new List<Item>();
        public float patience, patienceMax, since; public int seat = -1, visit; public RectTransform bubble, bar; public bool waiting, whole = true;
    }

    private TMP_FontAsset font;
    private RectTransform root, cafe, kitchen, seatLayer, standLayer, tableLayer, bubbleLayer;
    private int shapesOpen = 2, tool = -1, milk, cocoa, bakes, spawned, gone, wholeServed;
    private readonly int[] tray = new int[4]; private readonly RectTransform[] trayRt = new RectTransform[4];
    private readonly Cookie[] board = new Cookie[2]; private readonly Cookie[] plate = new Cookie[3];
    private RectTransform boardRt, plateRt; private readonly RectTransform[] toolRt = new RectTransform[5]; private readonly Vector2[] toolHome = new Vector2[5];
    private Image milkImg, cocoaImg; private readonly float[] oven = new float[2]; private readonly Image[] ovenImg = new Image[2]; private readonly TextMeshProUGUI[] ovenTxt = new TextMeshProUGUI[2];
    private Guest standing; private readonly Guest[] seats = new Guest[2];
    private float spawnTimer, money, clock; private bool running; private TextMeshProUGUI moneyTxt, guestsTxt, kitchenNote;
    private static readonly Vector2 StandPos = new Vector2(0f, 250f);   // the serve table hides the legs, as in the other chapters
    private static readonly Vector2[] SeatPos = { new Vector2(-350f, 430f), new Vector2(350f, 430f) };
    private static readonly Vector2[] BoardSlot = { new Vector2(-150f, 0f), new Vector2(150f, 0f) };
    private static readonly Vector2[] PlateSlot = { new Vector2(-135f, 14f), new Vector2(0f, 14f), new Vector2(135f, 14f) };

    // ---- opening and closing ----
    public static void Open()
    {
        if (Instance != null) return;
        var go = new GameObject("Chapter3Proto", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = go.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 950;
        var scaler = go.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f); scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        go.AddComponent<Chapter3Proto>();
    }
    public void Close() { Instance = null; Destroy(gameObject); }
    private void OnDestroy() { if (Instance == this) Instance = null; }

    private void Awake()
    {
        Instance = this; root = (RectTransform)transform; Time.timeScale = 1f;
        font = Resources.Load<TMP_FontAsset>("Fonts & Materials/beachday SDF");
        StartCard();
    }

    private void Clear() { StopAllCoroutines(); for (var i = root.childCount - 1; i >= 0; i--) Destroy(root.GetChild(i).gameObject); running = false; standing = null; seats[0] = seats[1] = null; }

    private void StartCard()
    {
        Clear();
        var bg = Full("Room", root, P("room")); bg.color = new Color(0.75f, 0.75f, 0.75f);
        var title = Txt("Title", root, "CHAPTER 3 TEST", 96f, Color.white, new Vector2(0f, 520f), new Vector2(1000f, 130f)); Outline(title);
        var sub = Txt("Sub", root, "How many cookie shapes today?", 50f, Color.white, new Vector2(0f, 380f), new Vector2(1000f, 80f)); Outline(sub);
        for (var n = 2; n <= 4; n++) { var shapes = n; TextButton(root, n + " shapes", new Vector2(0f, 200f - (n - 2) * 150f), new Vector2(420f, 120f), () => BeginDay(shapes)); }
        TextButton(root, "Close", new Vector2(0f, -360f), new Vector2(300f, 100f), Close);
    }

    // ---- the day ----
    public void BeginDay(int shapes)
    {
        Clear();
        shapesOpen = Mathf.Clamp(shapes, 2, 4); tool = -1; milk = cocoa = DrinkServes; bakes = 0; spawned = gone = wholeServed = 0; money = 0f; clock = 0f; spawnTimer = SpawnGap - 2f;
        for (var i = 0; i < 4; i++) tray[i] = 0; board[0] = board[1] = null; plate[0] = plate[1] = plate[2] = null; oven[0] = oven[1] = 0f;

        cafe = Layer("Cafe", root);
        Full("Room", cafe, P("room"));
        seatLayer = Layer("SeatGuests", cafe);
        for (var s = 0; s < 2; s++) Img("TableSet" + s, cafe, P("tableset"), new Vector2(SeatPos[s].x, 300f), new Vector2(360f, 283f));
        standLayer = Layer("StandGuest", cafe);
        tableLayer = Layer("Table", cafe);
        var cloth = Img("Cloth", tableLayer, P("cloth"), new Vector2(0f, 60f - 750f), new Vector2(1400f, 1500f)); cloth.preserveAspect = false;

        // the trays, one per shape open today (two by two at the table's left)
        for (var i = 0; i < shapesOpen; i++)
        {
            var shape = i; var t = Img("Tray" + i, tableLayer, P("tray"), new Vector2(-440f + (i % 2) * 150f, -70f - (i / 2) * 135f), new Vector2(150f, 106f));
            trayRt[i] = t.rectTransform; Tap(t, () => TapTray(shape));
        }
        var pl = Img("Plate", tableLayer, P("plate"), new Vector2(10f, -110f), new Vector2(440f, 178f)); plateRt = pl.rectTransform;
        milkImg = Img("Milk", tableLayer, P("milk_4"), new Vector2(300f, -90f), new Vector2(100f, 200f)); Tap(milkImg, () => TapDrink(1));
        cocoaImg = Img("Cocoa", tableLayer, P("cocoa_4"), new Vector2(440f, -110f), new Vector2(170f, 179f)); Tap(cocoaImg, () => TapDrink(2));
        var bd = Img("Board", tableLayer, P("board"), new Vector2(-70f, -450f), new Vector2(660f, 400f)); boardRt = bd.rectTransform;
        TextButton(tableLayer, "Kitchen", new Vector2(420f, -450f), new Vector2(210f, 100f), () => ShowKitchen(true));
        for (var b = 0; b < 3; b++) MakeTool(b, P(BagNames[b]), new Vector2(-400f + b * 130f, -790f), new Vector2(120f, 223f));
        MakeTool(ToolJar, P("jar"), new Vector2(30f, -800f), new Vector2(150f, 194f));
        MakeTool(ToolTrash, Resources.Load<Sprite>("IceCream/trash") ?? P("tray"), new Vector2(400f, -810f), new Vector2(130f, 150f));
        bubbleLayer = Layer("Bubbles", cafe);

        // top line: money, customers, quit
        moneyTxt = Txt("Money", cafe, "$ 0", 60f, Color.white, Vector2.zero, new Vector2(320f, 80f)); Outline(moneyTxt); Corner(moneyTxt.rectTransform, new Vector2(0f, 1f), new Vector2(200f, -150f)); moneyTxt.alignment = TextAlignmentOptions.Left;
        guestsTxt = Txt("Guests", cafe, "", 50f, Color.white, Vector2.zero, new Vector2(400f, 80f)); Outline(guestsTxt); Corner(guestsTxt.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -150f));
        var quit = TextButton(cafe, "Quit", Vector2.zero, new Vector2(170f, 84f), StartCard); Corner(quit, new Vector2(1f, 1f), new Vector2(-110f, -150f));

        // the kitchen: two ovens, the big milk bottle, the big cocoa jug
        kitchen = Layer("Kitchen", root);
        Full("KitchenBg", kitchen, P("kitchen")).raycastTarget = true;
        for (var o = 0; o < 2; o++)
        {
            var index = o; ovenImg[o] = Img("Oven" + o, kitchen, P("oven"), new Vector2(-250f + o * 500f, 330f), new Vector2(380f, 340f)); Tap(ovenImg[o], () => TapOven(index));
            ovenTxt[o] = Txt("OvenText", ovenImg[o].rectTransform, "Tap to bake", 44f, Color.white, new Vector2(0f, -22f), new Vector2(300f, 120f)); Outline(ovenTxt[o]);
        }
        var bm = Img("BigMilk", kitchen, P("bigmilk"), new Vector2(-260f, -300f), new Vector2(220f, 440f)); Tap(bm, () => TapBig(1));
        var bc = Img("BigCocoa", kitchen, P("bigcocoa"), new Vector2(230f, -330f), new Vector2(340f, 358f)); Tap(bc, () => TapBig(2));
        Outline(Txt("Hint", kitchen, "Tap a bottle to refill the one on the table", 40f, Color.white, new Vector2(0f, -30f), new Vector2(1000f, 60f)));
        kitchenNote = Txt("Note", kitchen, "", 46f, Color.white, new Vector2(0f, 700f), new Vector2(1000f, 70f)); Outline(kitchenNote);
        TextButton(kitchen, "Back to the cafe", new Vector2(0f, -760f), new Vector2(460f, 110f), () => ShowKitchen(false));
        kitchen.gameObject.SetActive(false);

        Deliver();   // the day starts with one batch on the trays
        Hud(); running = true;
    }

    public bool InKitchen => kitchen != null && kitchen.gameObject.activeSelf;
    public void ShowKitchen(bool show) { if (kitchen != null) kitchen.gameObject.SetActive(show); Sfx("UI/button_crunch_tap"); }

    private void Update()
    {
        if (!running) return;
        var dt = Time.deltaTime; clock += dt; spawnTimer += dt;
        for (var o = 0; o < 2; o++)
        {
            if (oven[o] <= 0f) continue;
            oven[o] -= dt;
            if (oven[o] <= 0f) { oven[o] = 0f; ovenImg[o].sprite = P("oven"); ovenTxt[o].text = "Tap to bake"; Deliver(); Sfx("IceCream/waffle_ding"); }
            else ovenTxt[o].text = Mathf.CeilToInt(oven[o]) + " s";
        }
        if (standing == null && spawned < GuestsPerDay && spawnTimer >= SpawnGap) Spawn();
        Tick(standing); Tick(seats[0]); Tick(seats[1]);
        if (kitchenNote != null) kitchenNote.text = standing != null && standing.waiting ? "Customer waiting: " + Mathf.CeilToInt(standing.patience) + " s" : "";
        if (spawned >= GuestsPerDay && gone >= GuestsPerDay) EndDay();
    }

    private void Hud()
    {
        if (moneyTxt != null) moneyTxt.text = Money.Format(money);
        if (guestsTxt != null) guestsTxt.text = "Customer " + Mathf.Min(spawned, GuestsPerDay) + " / " + GuestsPerDay;
    }

    // ---- cookies: trays, the decorating board, the plate ----
    /// One batch out of an oven: BatchSize cookies shared over the open shapes (2 shapes 2+2, 3 shapes 2+1+1 with the
    /// double turning, 4 shapes one each); a tray stacks up to TrayCap.
    private void Deliver()
    {
        var each = BatchSize / shapesOpen; var rest = BatchSize % shapesOpen;
        for (var k = 0; k < shapesOpen; k++) tray[k] = Mathf.Min(TrayCap, tray[k] + each + ((k + shapesOpen - bakes % shapesOpen) % shapesOpen < rest ? 1 : 0));
        bakes++;
        for (var k = 0; k < shapesOpen; k++) DrawTray(k);
    }

    private void DrawTray(int i)
    {
        var t = trayRt[i]; if (t == null) return;
        for (var c = t.childCount - 1; c >= 0; c--) Destroy(t.GetChild(c).gameObject);
        if (tray[i] == 0) { var ghost = CookieView(t, new Cookie { shape = i }, false, 96f, new Vector2(0f, 6f)); ghost.gameObject.AddComponent<CanvasGroup>().alpha = 0.25f; }
        for (var k = 0; k < tray[i]; k++) CookieView(t, new Cookie { shape = i }, false, 96f, new Vector2(0f, 2f + k * 9f));
        var n = Txt("Count", t, tray[i].ToString(), 40f, Color.white, new Vector2(58f, -34f), new Vector2(70f, 50f)); Outline(n);
    }

    public void TapTray(int i)
    {
        if (!running || i >= shapesOpen) return;
        var slot = board[0] == null ? 0 : board[1] == null ? 1 : -1;
        if (slot < 0 || tray[i] <= 0) { StartCoroutine(Shake(trayRt[i])); return; }
        tray[i]--; DrawTray(i);
        var c = new Cookie { shape = i }; board[slot] = c; var s = slot;
        c.view = CookieView(boardRt, c, true, 236f, BoardSlot[slot]); Tap(c.view.gameObject.AddComponent<Image>(), () => TapBoard(s), true);
        StartCoroutine(Pop(c.view)); Sfx("Audio/pop");
    }

    private void MakeTool(int t, Sprite sprite, Vector2 pos, Vector2 size)
    {
        var img = Img("Tool" + t, tableLayer, sprite, pos, size); toolRt[t] = img.rectTransform; toolHome[t] = pos; Tap(img, () => TapTool(t));
    }
    public void TapTool(int t) { if (!running) return; tool = tool == t ? -1 : t; ShowTool(); Sfx("UI/button_crunch_tap"); }
    private void ShowTool()
    {
        for (var t = 0; t < toolRt.Length; t++) if (toolRt[t] != null) { toolRt[t].anchoredPosition = toolHome[t] + (t == tool ? new Vector2(0f, 46f) : Vector2.zero); toolRt[t].localScale = Vector3.one * (t == tool ? 1.18f : 1f); }
    }

    public void TapBoard(int s)
    {
        if (!running) return; var c = board[s]; if (c == null) return;
        if (tool == ToolTrash) { board[s] = null; Destroy(c.view.gameObject); tool = -1; ShowTool(); Sfx("Audio/paper_flip"); return; }
        if (c.deco)
        {
            // finished: on to the serve plate
            var p = System.Array.IndexOf(plate, null); if (p < 0) { StartCoroutine(Shake(c.view)); return; }
            board[s] = null; plate[p] = c; Destroy(c.view.gameObject); var at = p;
            c.view = CookieView(plateRt, c, false, 150f, PlateSlot[p]); Tap(c.view.gameObject.AddComponent<Image>(), () => TapPlate(at), true);
            StartCoroutine(Pop(c.view)); Sfx("IceCream/serve_clink"); return;
        }
        var ok = false;
        if (tool >= 0 && tool <= 2)
        {
            if (c.c1 < 0) { c.c1 = tool; ok = true; }
            else if (c.c2 < 0 && tool != c.c1) { c.c2 = tool; ok = true; }   // the second cream is always another colour
        }
        else if (tool == ToolJar && c.c1 >= 0 && c.c2 >= 0) { c.deco = true; ok = true; }
        if (!ok) { StartCoroutine(Shake(c.view)); return; }
        Paint(c.view, c, true); StartCoroutine(Pop(c.view)); Sfx(c.deco ? "Cookies/crunch_1" : "Audio/pop");
    }

    public void TapPlate(int p)
    {
        if (!running) return; var c = plate[p]; if (c == null) return;
        if (tool == ToolTrash) { plate[p] = null; Destroy(c.view.gameObject); tool = -1; ShowTool(); Sfx("Audio/paper_flip"); return; }
        Guest g; var item = Wanted(i => i.kind == 0 && i.shape == c.shape && i.c1 == c.c1 && i.c2 == c.c2, out g);
        if (item == null) { StartCoroutine(Shake(c.view)); return; }   // nobody ordered this one: it waits on the plate
        plate[p] = null; StartCoroutine(FlyAway(c.view, g)); Serve(g, item);
    }

    // ---- drinks ----
    public void TapDrink(int kind)
    {
        if (!running) return; var img = kind == 1 ? milkImg : cocoaImg; var left = kind == 1 ? milk : cocoa;
        Guest g; var item = left > 0 ? Wanted(i => i.kind == kind, out g) : null; g = item != null ? GuestOf(item) : null;
        if (item == null) { StartCoroutine(Shake(img.rectTransform)); return; }   // empty (refill it in the kitchen) or nobody wants one
        if (kind == 1) milk--; else cocoa--;
        DrawDrinks(); Serve(g, item);
    }
    public void TapBig(int kind) { if (!running) return; if (kind == 1) milk = DrinkServes; else cocoa = DrinkServes; DrawDrinks(); Sfx("Audio/pop"); }
    private void DrawDrinks() { milkImg.sprite = P("milk_" + Mathf.Clamp(milk, 0, 4)); cocoaImg.sprite = P("cocoa_" + Mathf.Clamp(cocoa, 0, 4)); }
    public void TapOven(int o) { if (!running || oven[o] > 0f) return; oven[o] = BakeSeconds; ovenImg[o].sprite = P("oven_on"); Sfx("UI/button_crunch_go"); }

    // ---- customers ----
    private void Spawn()
    {
        spawned++; spawnTimer = 0f; Hud();
        var who = Who[Random.Range(0, Who.Length)];   // not someone who is sitting here already
        for (var tries = 0; tries < 8 && ((seats[0] != null && seats[0].who == who) || (seats[1] != null && seats[1].who == who)); tries++) who = Who[Random.Range(0, Who.Length)];
        var g = new Guest { who = who }; standing = g;
        g.img = Img("Guest", standLayer, Face(g.who, false), new Vector2(760f, StandPos.y), new Vector2(420f, 600f)); g.img.raycastTarget = false; g.rt = g.img.rectTransform;
        StartCoroutine(Arrive(g));
    }
    private static Sprite Face(string who, bool happy) => Resources.Load<Sprite>("Customers/Winter/" + who + (happy ? "_happy" : "_neutral")) ?? Resources.Load<Sprite>("Customers/" + who + (happy ? "_happy" : "_neutral"));

    private IEnumerator Arrive(Guest g)
    {
        yield return Move(g.rt, StandPos, 0.8f);
        Order(g, true, StandPos + new Vector2(0f, 420f));
    }

    private void Order(Guest g, bool first, Vector2 bubbleAt)
    {
        g.order.Clear();
        if (first)
        {
            var cookies = Random.value < 0.6f ? 1 : 2; for (var k = 0; k < cookies; k++) g.order.Add(RandomCookie());
            if (Random.value < 0.5f) g.order.Add(new Item { kind = Random.Range(1, 3) });
        }
        else g.order.Add(Random.value < 0.6f ? new Item { kind = Random.Range(1, 3) } : RandomCookie());
        g.patienceMax = g.patience = first ? StandPatience + PatiencePerExtraItem * (g.order.Count - 1) : SeatPatience; g.since = clock;
        var n = g.order.Count; var w = 130f + 125f * n;
        var b = Img("Bubble", bubbleLayer, P("bubble"), bubbleAt, new Vector2(w, 200f)); b.preserveAspect = false; b.raycastTarget = false; g.bubble = b.rectTransform;
        for (var k = 0; k < n; k++)
        {
            var it = g.order[k]; var at = new Vector2((k - (n - 1) * 0.5f) * 125f, 22f);
            if (it.kind == 0) it.view = CookieView(g.bubble, new Cookie { shape = it.shape, c1 = it.c1, c2 = it.c2, deco = true }, true, 112f, at);
            else { var cup = Img("Cup", g.bubble, P(it.kind == 1 ? "cup_milk" : "cup_cocoa"), at, new Vector2(96f, 88f)); cup.raycastTarget = false; it.view = cup.rectTransform; }
        }
        var back = Img("BarBack", g.bubble, null, new Vector2(0f, -52f), new Vector2(w - 90f, 14f)); back.color = new Color(0.82f, 0.78f, 0.74f); back.raycastTarget = false;
        var bar = Img("Bar", back.rectTransform, null, Vector2.zero, Vector2.zero); bar.raycastTarget = false; g.bar = bar.rectTransform;
        g.bar.anchorMin = Vector2.zero; g.bar.anchorMax = Vector2.one; g.bar.offsetMin = g.bar.offsetMax = Vector2.zero; g.bar.pivot = new Vector2(0f, 0.5f);
        StartCoroutine(Pop(g.bubble)); g.waiting = true; Sfx("Audio/pop");
    }
    private Item RandomCookie() { var c1 = Random.Range(0, 3); return new Item { kind = 0, shape = Random.Range(0, shapesOpen), c1 = c1, c2 = (c1 + Random.Range(1, 3)) % 3 }; }

    private void Tick(Guest g)
    {
        if (g == null || !g.waiting) return;
        g.patience -= Time.deltaTime; var k = Mathf.Clamp01(g.patience / g.patienceMax);
        if (g.bar != null) { g.bar.anchorMax = new Vector2(k, 1f); g.bar.GetComponent<Image>().color = Color.Lerp(new Color(0.9f, 0.3f, 0.25f), new Color(0.4f, 0.78f, 0.4f), k); }
        if (g.patience <= 0f) { g.waiting = false; g.whole = false; if (g.bubble != null) Destroy(g.bubble.gameObject); StartCoroutine(Leave(g, false)); }
    }

    /// The oldest waiting order with an unserved item that fits.
    private Item Wanted(System.Predicate<Item> fits, out Guest who)
    {
        who = null; Item best = null;
        foreach (var g in new[] { standing, seats[0], seats[1] })
        {
            if (g == null || !g.waiting || (who != null && g.since >= who.since)) continue;
            var it = g.order.Find(i => !i.served && fits(i)); if (it != null) { best = it; who = g; }
        }
        return best;
    }
    private Guest GuestOf(Item item) { foreach (var g in new[] { standing, seats[0], seats[1] }) if (g != null && g.order.Contains(item)) return g; return null; }

    private void Serve(Guest g, Item item)
    {
        item.served = true; Sfx("IceCream/serve_clink");
        if (item.view != null) { var cg = item.view.gameObject.AddComponent<CanvasGroup>(); cg.alpha = 0.28f; }
        if (g.order.Exists(i => !i.served)) return;
        // the whole order: paid, with a tip for the patience left
        var bill = 0f; foreach (var i in g.order) bill += i.kind == 0 ? CookiePrice : DrinkPrice;
        money += Money.Whole(bill * (1f + TipShare * Mathf.Clamp01(g.patience / g.patienceMax))); Hud();
        g.waiting = false; if (g.bubble != null) Destroy(g.bubble.gameObject); g.img.sprite = Face(g.who, true);
        var seat = g.visit == 0 ? System.Array.IndexOf(seats, null) : -1;
        if (seat >= 0) StartCoroutine(SitAndEat(g, seat)); else StartCoroutine(Leave(g, true));
    }

    private IEnumerator SitAndEat(Guest g, int seat)
    {
        seats[seat] = g; g.seat = seat; if (standing == g) standing = null;
        g.rt.SetParent(seatLayer, true);
        var grow = StartCoroutine(Scale(g.rt, 0.8f, 0.9f)); yield return Move(g.rt, SeatPos[seat], 0.9f);
        for (var t = 0f; t < EatSeconds; t += Time.deltaTime) { g.rt.anchoredPosition = SeatPos[seat] + new Vector2(0f, 6f * Mathf.Abs(Mathf.Sin(t * 5f))); yield return null; }   // enjoying it
        g.rt.anchoredPosition = SeatPos[seat]; g.visit = 1; g.img.sprite = Face(g.who, false);
        Order(g, false, SeatPos[seat] + new Vector2(seat == 0 ? -10f : 10f, 290f));
    }

    private IEnumerator Leave(Guest g, bool happy)
    {
        if (standing == g) standing = null;
        yield return new WaitForSeconds(happy ? 0.5f : 0.2f);
        if (g.seat >= 0 && seats[g.seat] == g) seats[g.seat] = null;
        yield return Move(g.rt, new Vector2(g.rt.anchoredPosition.x < 0f ? -800f : 800f, g.rt.anchoredPosition.y), 0.9f);
        if (g.rt != null) Destroy(g.rt.gameObject);
        gone++; if (g.whole) wholeServed++;
    }

    private void EndDay()
    {
        running = false;
        var stars = wholeServed >= GuestsPerDay ? 3 : wholeServed >= Mathf.RoundToInt(GuestsPerDay * 0.8f) ? 2 : wholeServed * 2 > GuestsPerDay ? 1 : 0;
        var dim = Full("Dim", root, null); dim.color = new Color(0f, 0f, 0f, 0.6f); dim.raycastTarget = true;
        var paper = Img("Paper", dim.rectTransform, Resources.Load<Sprite>("Map/day_paper"), new Vector2(0f, 40f), new Vector2(800f, 860f)); paper.preserveAspect = false;
        var ink = new Color(0.36f, 0.20f, 0.09f);
        Txt("Title", paper.rectTransform, "DAY DONE", 90f, ink, new Vector2(0f, 270f), new Vector2(700f, 120f));
        var star = Resources.Load<Sprite>("UI/star_icon");
        for (var k = 0; k < 3; k++) { var st = Img("Star", paper.rectTransform, star, new Vector2(-150f + k * 150f, 130f), new Vector2(120f, 120f)); st.color = k < stars ? Color.white : new Color(0.3f, 0.3f, 0.3f, 0.5f); }
        Txt("Line1", paper.rectTransform, "Served in full: " + wholeServed + " of " + GuestsPerDay, 50f, ink, new Vector2(0f, 0f), new Vector2(700f, 70f));
        Txt("Line2", paper.rectTransform, "Earned: " + Money.Format(money), 50f, ink, new Vector2(0f, -80f), new Vector2(700f, 70f));
        TextButton(paper.rectTransform, "Again", new Vector2(-170f, -260f), new Vector2(280f, 100f), () => BeginDay(shapesOpen));
        TextButton(paper.rectTransform, "Menu", new Vector2(170f, -260f), new Vector2(280f, 100f), StartCard);
        Sfx("Audio/Stars/chime_fin2");
    }

    /// For test scripts: the whole state on one line.
    public string State()
    {
        string C(Cookie c) => c == null ? "-" : Shapes[c.shape] + ":" + c.c1 + c.c2 + (c.deco ? "d" : "");
        string G(Guest g) { if (g == null) return "-"; var s = g.who + (g.waiting ? " waits " + Mathf.CeilToInt(g.patience) + "s [" : " ["); foreach (var i in g.order) s += (i.served ? "+" : "") + (i.kind == 0 ? Shapes[i.shape] + ":" + i.c1 + i.c2 : i.kind == 1 ? "milk" : "cocoa") + " "; return s.TrimEnd() + "]"; }
        return $"run {running} kitchen {InKitchen} shapes {shapesOpen} trays {tray[0]},{tray[1]},{tray[2]},{tray[3]} board {C(board[0])} {C(board[1])} plate {C(plate[0])} {C(plate[1])} {C(plate[2])} tool {tool} milk {milk} cocoa {cocoa} ovens {oven[0]:0.0},{oven[1]:0.0} | stand {G(standing)} | seat0 {G(seats[0])} | seat1 {G(seats[1])} | spawned {spawned} gone {gone} whole {wholeServed} money {money}";
    }

    // ---- drawing helpers ----
    private static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();
    private static Sprite P(string n)
    {
        if (cache.TryGetValue(n, out var s) && s != null) return s;
        // always the whole picture: the project imports new PNGs as sliced sprites (a sprinkles layer came back as one
        // sprinkle, the other layers trimmed to their own outline and so out of register)
        var t = Resources.Load<Texture2D>("Chapter3/proto/" + n); if (t != null) s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), 100f);
        cache[n] = s; return s;
    }

    /// A cookie drawn in layers: biscuit, first cream, second cream, sprinkles; flat (the decorating view) or tilted
    /// (the table's angle).
    private RectTransform CookieView(RectTransform parent, Cookie c, bool flat, float size, Vector2 pos)
    {
        var go = new GameObject("Cookie", typeof(RectTransform)); var rt = (RectTransform)go.transform; rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f); rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(size, flat ? size : size * 200f / 240f);
        foreach (var part in new[] { "base", "flood", "pipe", "deco" }) { var img = Full(part, rt, null); img.raycastTarget = false; }
        Paint(rt, c, flat); return rt;
    }
    private void Paint(RectTransform view, Cookie c, bool flat)
    {
        var v = flat ? "_flat" : "_tilt"; var shape = Shapes[c.shape];
        void Part(string part, bool on, Color col) { var img = view.Find(part).GetComponent<Image>(); img.enabled = on; if (on) { img.sprite = P(shape + "_" + part + v); img.color = col; } }
        Part("base", true, Color.white); Part("flood", c.c1 >= 0, c.c1 >= 0 ? CreamColor[c.c1] : Color.white);
        Part("pipe", c.c2 >= 0, c.c2 >= 0 ? CreamColor[c.c2] : Color.white); Part("deco", c.deco, Color.white);
    }

    private RectTransform Layer(string name, RectTransform parent)
    {
        var go = new GameObject(name, typeof(RectTransform)); var rt = (RectTransform)go.transform; rt.SetParent(parent, false);
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero; return rt;
    }
    private Image Img(string name, RectTransform parent, Sprite sprite, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image)); var rt = (RectTransform)go.transform; rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f); rt.anchoredPosition = pos; rt.sizeDelta = size;
        var img = go.GetComponent<Image>(); img.sprite = sprite; img.preserveAspect = sprite != null; return img;
    }
    private Image Full(string name, RectTransform parent, Sprite sprite)
    {
        var img = Img(name, parent, sprite, Vector2.zero, Vector2.zero); var rt = img.rectTransform; img.preserveAspect = false; img.raycastTarget = false;
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero; return img;
    }
    private TextMeshProUGUI Txt(string name, RectTransform parent, string text, float size, Color color, Vector2 pos, Vector2 box)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI)); var rt = (RectTransform)go.transform; rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f); rt.anchoredPosition = pos; rt.sizeDelta = box;
        var t = go.GetComponent<TextMeshProUGUI>(); if (font != null) t.font = font; t.text = text; t.fontSize = size; t.color = color;
        t.alignment = TextAlignmentOptions.Center; t.enableWordWrapping = false; t.raycastTarget = false; return t;
    }
    private static void Outline(TextMeshProUGUI t) { t.outlineWidth = 0.3f; t.outlineColor = new Color32(96, 54, 24, 255); }
    private static void Corner(RectTransform rt, Vector2 anchor, Vector2 pos) { rt.anchorMin = rt.anchorMax = anchor; rt.anchoredPosition = pos; }
    private static void Tap(Image img, UnityEngine.Events.UnityAction act, bool invisible = false)
    {
        img.raycastTarget = true; if (invisible) img.color = new Color(1f, 1f, 1f, 0f);
        var b = img.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None; b.onClick.AddListener(act);
    }
    private RectTransform TextButton(RectTransform parent, string label, Vector2 pos, Vector2 size, UnityEngine.Events.UnityAction act)
    {
        var img = Img("Button " + label, parent, P("btn"), pos, size); img.preserveAspect = false; Tap(img, act);
        Txt("Label", img.rectTransform, label, size.y * 0.42f, new Color(0.36f, 0.20f, 0.09f), new Vector2(0f, 2f), size);
        return img.rectTransform;
    }
    private static void Sfx(string path) { var clip = Resources.Load<AudioClip>(path); if (clip != null && AudioManager.Instance != null) AudioManager.Instance.PlaySFX(clip); }

    private static IEnumerator Move(RectTransform rt, Vector2 to, float seconds)
    {
        if (rt == null) yield break; var from = rt.anchoredPosition;
        for (var t = 0f; t < seconds; t += Time.deltaTime) { if (rt == null) yield break; var k = Mathf.SmoothStep(0f, 1f, t / seconds); rt.anchoredPosition = Vector2.Lerp(from, to, k) + new Vector2(0f, 10f * Mathf.Abs(Mathf.Sin(t * 12f))); yield return null; }
        if (rt != null) rt.anchoredPosition = to;
    }
    private static IEnumerator Scale(RectTransform rt, float to, float seconds)
    {
        var from = rt.localScale.x;
        for (var t = 0f; t < seconds; t += Time.deltaTime) { if (rt == null) yield break; rt.localScale = Vector3.one * Mathf.Lerp(from, to, t / seconds); yield return null; }
        if (rt != null) rt.localScale = Vector3.one * to;
    }
    private static IEnumerator Pop(RectTransform rt)
    {
        for (var t = 0f; t < 0.18f; t += Time.deltaTime) { if (rt == null) yield break; rt.localScale = Vector3.one * (1f + 0.16f * Mathf.Sin(t / 0.18f * Mathf.PI)); yield return null; }
        if (rt != null) rt.localScale = Vector3.one;
    }
    private static IEnumerator Shake(RectTransform rt)
    {
        if (rt == null) yield break; var home = rt.anchoredPosition;
        for (var t = 0f; t < 0.25f; t += Time.deltaTime) { if (rt == null) yield break; rt.anchoredPosition = home + new Vector2(10f * Mathf.Sin(t * 60f), 0f); yield return null; }
        if (rt != null) rt.anchoredPosition = home;
    }
    /// A served cookie flies from the plate up to its customer and is gone.
    private IEnumerator FlyAway(RectTransform view, Guest g)
    {
        view.SetParent(bubbleLayer, true); var from = view.anchoredPosition; var to = g != null && g.rt != null ? (Vector2)g.rt.anchoredPosition + new Vector2(0f, 60f) : from + new Vector2(0f, 400f);
        var button = view.GetComponent<Button>(); if (button != null) button.enabled = false;
        for (var t = 0f; t < 0.3f; t += Time.deltaTime) { if (view == null) yield break; view.anchoredPosition = Vector2.Lerp(from, to, t / 0.3f); view.localScale = Vector3.one * Mathf.Lerp(1f, 0.5f, t / 0.3f); yield return null; }
        if (view != null) Destroy(view.gameObject);
    }
}

/// The "Chapter 3 test" button on the main menu: editor and TestFlight builds only, like the chapter 2 test button.
public static class Chapter3TestButton
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Hook()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += (scene, mode) => { if (scene.name == "MainMenu") Build(); };
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "MainMenu") Build();
    }
    private static bool Allowed => Application.isEditor || Debug.isDebugBuild || AdsInitializer.IsTestFlightBuild();
    private static void Build()
    {
        if (!Allowed || GameObject.Find("Chapter3TestCanvas") != null) return;
        var root = new GameObject("Chapter3TestCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = root.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 900;
        var scaler = root.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1080f, 1920f); scaler.matchWidthOrHeight = 0.5f;
        var go = new GameObject("Chapter3Test", typeof(RectTransform), typeof(Image), typeof(Button)); go.transform.SetParent(root.transform, false);
        var rt = (RectTransform)go.transform; rt.anchorMin = rt.anchorMax = new Vector2(1f, 0f); rt.pivot = new Vector2(1f, 0f);
        rt.anchoredPosition = new Vector2(-24f, 216f); rt.sizeDelta = new Vector2(300f, 84f);
        go.GetComponent<Image>().color = new Color(0.17f, 0.17f, 0.26f, 0.82f);
        var label = new GameObject("Label", typeof(RectTransform), typeof(Text)); label.transform.SetParent(go.transform, false);
        var lrt = (RectTransform)label.transform; lrt.anchorMin = Vector2.zero; lrt.anchorMax = Vector2.one; lrt.offsetMin = lrt.offsetMax = Vector2.zero;
        var text = label.GetComponent<Text>(); text.text = "Chapter 3 test"; text.alignment = TextAnchor.MiddleCenter; text.fontSize = 34; text.color = Color.white;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        go.GetComponent<Button>().onClick.AddListener(Chapter3Proto.Open);
    }
}
