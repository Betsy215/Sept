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
///  - a tap on a finished cookie sends it to the customer who ordered exactly that cookie; any other cookie (plain, part
///    made, or finished with nobody asking) goes to the holding plate (three places) on a tap and back to the decorating
///    tray on the next (23 December 2026); from the plate a finished, ordered cookie is served; the trash can throws one away;
///  - milk: a bottle on the table with four serves, refilled from the carton in the kitchen; hot cocoa: a jar of cocoa
///    powder (four serves, refilled from the cocoa bag in the kitchen) stirred into a red mug, the full mug serves.
/// Everything a tester may want to change is in the numbers below. The art is placeholder (Docs/tools/c3art.py).
/// </summary>
public partial class Chapter3Proto : MonoBehaviour   // the first-day tutorial: Chapter3Tutorial.cs
{
    // ---- the numbers ----
    public static int GuestsPerDay = 8;
    public static float SpawnGap = 10f;               // seconds between customers walking in (when the spot is free)
    /// A second way to play, switched on the start card (owner, 20 December 2026: "I am thinking we would remove the
    /// patient system for this chapter, and since we have a fixed amount of time per day ..."; since 28 December 2026 the
    /// counter customer has four snowflakes and walks off without them, Chapter3Flakes): nobody has a waiting
    /// bar and nobody leaves unserved; the day lasts DaySeconds; customers keep walking in SpawnGap after the last
    /// one, whenever the counter is free; the stars go by the day's money (DayMoney, 23 December 2026; they counted
    /// the customers served at the counter against GuestsPerDay before).
    public static bool NoPatience = true; public static float DaySeconds = 110f;   // 110 s since 27 December 2026 (owner: "let's do 110 seconds for chapter 3"); 150 before
    private int servedAtCounter;
    /// The simpler flow (owner, 20 December 2026: "The place the cookies goes on serve plate and then go to serve. It's a
    /// little bit confusing ... people will only order drinks when they sit down, when they stand in front of their serve
    /// table they only order cookies"): no serve plate, a tap on a finished cookie sends it from the board straight to
    /// the customer who ordered it, like the food of the other chapters; at the counter cookies only, at the window seat
    /// one drink. true brings the plate and the mixed orders back.
    public static bool UsePlate;
    private const float SeatLine = 0.43f;    // 22 Dec 2026 round 4: the knee row on the cushion's front edge (cushion top 0.41, front edge 0.425 in the room picture; was 0.408, the knees fell below the seat)   // the window seat's cushion top in the room picture (room of 22 December 2026 evening), from the top
    public static float StandPatience = 55f, PatiencePerExtraItem = 12f, SeatPatience = 45f, EatSeconds = 10f, BakeSeconds = 8f, DrinkAfter = 2.5f;
    public static int BatchSize = 4, TrayCap = 6, PlateCap = 3, DrinkServes = 4;
    public static float CookiePrice = 14f, DrinkPrice = 8f, TipShare = 0.3f;

    public static Chapter3Proto Instance;
    /// The four cookie shapes since 21 December 2026 (owner: tree, mitten, gingerbread person, cabin), in the trays' order.
    private static readonly string[] Shapes = { "tree", "mitten", "man", "cabin" };
    /// One new cookie a day (owner, 21 December 2026: "release a new cookie every day, not just a shape, design as well"):
    /// each design is a shape and its creams in order, digits for the creams (0 white, 1 chocolate, 2 red, 3 green,
    /// 4 blue, 5 pink, 6 yellow) and j for the jar. A cream that is not next in some open design does not go on. Every
    /// stage is one picture, Resources/Chapter3/cookies/<shape>_<steps so far> (<shape>_bare before any), cut by
    /// Store/cchapter_2026-12-21_tree/cut_stages.py; designs that start alike share their first pictures.
    /// after: which creams must go on after which ("30": the 3 lies over the 0, so it comes after it); creams not named
    /// may go on in either order and still make this design (owner, 23 December 2026: "the order of creams not always have
    /// to be strict ... for the ginger bread, the cream for the clothes and the cream for the white cream, we can put either
    /// on first"), judged by which creams lie over others in the pictures; the sprinkles always last.
    private class Design { public int shape, day; public string steps, name, after = "", tag = ""; }   // tag: its own pictures of part-made stages, where another design of the shape has the same creams ("mitten_s5")
    private static readonly Design[] Designs =
    {
        // day 1 opens with the green tree and the pink snowflake mitten: four creams (green, yellow, pink, white) and the jar
        // (owner, 23 December 2026 late afternoon: "I think your easier pick is better, because we don't want to unlock too
        // many cream colors at the beginning, gradually is better ... I do like the green tree though. Pick the other one
        // for me"; the striped mitten of four creams, day 1 since that morning, took the pink mitten's day 7 and brings blue)
        new Design { shape = 0, steps = "03j",  day = 3, name = "White Christmas tree", after = "30" },   // green frills since 22 December 2026 (owner: the yellow hid on the order icon)
        new Design { shape = 1, steps = "50j",  day = 1, name = "Pink snowflake mitten" },   // the snowflakes from the jar since 23 December 2026 (owner: "the surface should be smooth and flat ... those little snows is decoration, not white cream")
        new Design { shape = 2, steps = "02j",  day = 2, name = "Gingerbread in a red dress" },
        new Design { shape = 0, steps = "36j",  day = 1, name = "Green tree with ornaments", after = "63" },   // yellow cream zig-zag, then colourful jar pieces (owner, 23 December 2026 afternoon: "the green tree should have yellow cream and the lines on it"; red that evening before)
        new Design { shape = 2, steps = "03j",  day = 4, name = "Gingerbread in overalls" },
        new Design { shape = 3, steps = "16",   day = 5, name = "Cabin with round windows", after = "61" },   // the owner's two cookie-style cabins since 23 December 2026 evening ("we had two cabin cookies with cookie style, not draft, use those two ... the ones without decos"; Store/cchapter_2026-12-23_cabins); the pink-hearts and heart-windows cabins went
        new Design { shape = 1, steps = "6450", day = 7, name = "Striped mitten", tag = "s" },   // yellow, blue and pink in any order, each as stripes (owner, 23 December 2026 afternoon: "the yellow, pink and blue colors can be put on in any order. Right now there is a rule of which one first, these colors should be all stripes"; pink went on only after blue before, as pink alone was the pink mitten's whole coat). From the pink mitten's day on, pink alone on a mitten is that coat again, and turns to stripes when yellow or blue joins it (Canon).   // the white cuff like the pink mitten's since 23 December 2026 (owner: "the mitten with multi color should also have a white section on the bottom same as the other one")
        new Design { shape = 2, steps = "102",  day = 9, name = "Chocolate gingerbread", after = "01 21" },   // no jar since 23 December 2026 (owner: "for chcolate gingerman, no blush, so we dont need deco, scarf is from red cream")
        new Design { shape = 3, steps = "106",  day = 10, name = "Snowy cabin", after = "01 61" },   // days 7, 9 and 10: day 10 since 27 December 2026 (twenty days; owner: new recipes "around half of the chapter"); day 11 of fifteen before
    };
    private static int openDay = 1;   // the chapter day whose designs are open (all from day 9 on); static since 23 December 2026: the pictures of part-made cookies follow it (Canon)
    /// Milk is the only drink at first; hot cocoa comes on its day as a new recipe (owner, 21 December 2026: "for chapter
    /// 3, we can only have milk as a drink and hot cocoa gets added as a new recipe later")
    public const int CocoaDay = 4;
    private bool CocoaOn => openDay >= CocoaDay;
    public static bool CocoaOpen => Instance == null || Instance.CocoaOn;
    private int RandomDrink() => CocoaOn ? Random.Range(1, 3) : 1;
    /// The "New recipe!" card's key for hot cocoa ("C3:" + this), and where a chapter 3 card's picture is
    public const string CocoaCard = "cocoa";
    public static string CardPicture(string key) => key == CocoaCard ? "Chapter3/proto/mug_full" : "Chapter3/cookies/" + key;
    private bool DesignOpen(int d) => Designs[d].day <= DesignDay;
    /// Test builds and the editor only: every design (and so every shape and cream) open on any day, switched on the
    /// chapter's level map (MapScreen, "COOKIES: ALL"; owner, 23 December 2026: "in the test build, give me a button to
    /// enable all the cookies in chapter 3"). Kept in PlayerPrefs; a store build never reads it. Read once a day (allCookies).
    public static bool TestAllCookies
    {
        get => (Chapter.TestBuild || Application.isEditor) && PlayerPrefs.GetInt("TestAllCookies", 0) == 1;
        set { PlayerPrefs.SetInt("TestAllCookies", value ? 1 : 0); PlayerPrefs.Save(); }
    }
    private static bool allCookies;
    private static int DesignDay => allCookies ? 99 : openDay;
    private bool CreamOn(int b) { var ch = (char)('0' + b); for (var d = 0; d < Designs.Length; d++) if (DesignOpen(d) && Designs[d].steps.IndexOf(ch) >= 0) return true; return false; }
    private static char StepOf(int t) => t < Creams ? (char)('0' + t) : 'j';
    /// The open design this cookie is, finished (-1: not finished)
    private int Finished(Cookie c) { for (var d = 0; d < Designs.Length; d++) if (DesignOpen(d) && Designs[d].shape == c.shape && Designs[d].steps.Length == c.steps.Length && Fits(Designs[d], c.steps)) return d; return -1; }
    /// Any cream (and the sprinkles) on any cookie, once each, in any order (owner, 23 December 2026: "I don't think we
    /// should limit what kind of cookie player is making ... Let's allow that because we have a trash can"); only the
    /// first-day tutorial keeps to its example's next step.
    private bool CanAdd(Cookie c, int t)
    {
        var step = StepOf(t); if (c.steps.IndexOf(step) >= 0 || c.steps.Length >= 6) return false;
        if (!tutHold) return true;
        var next = c.steps + step; for (var d = 0; d < Designs.Length; d++) if (DesignOpen(d) && Designs[d].shape == c.shape && Designs[d].steps.StartsWith(next)) return true; return false;
    }
    /// With this step the cookie is still on its way to an open design.
    private bool Leads(Cookie c, int t) { for (var d = 0; d < Designs.Length; d++) if (DesignOpen(d) && Designs[d].shape == c.shape && Fits(Designs[d], c.steps + StepOf(t))) return true; return false; }
    /// These steps, in this order, are (part of) the design: each is one of its steps, no step lies under one put on
    /// before it (after), and the sprinkles come last.
    private static bool Fits(Design d, string steps)
    {
        for (var i = 0; i < steps.Length; i++)
        {
            if (d.steps.IndexOf(steps[i]) < 0) return false;
            if (steps[i] == 'j' && i != steps.Length - 1) return false;
        }
        foreach (var pair in d.after.Split(' '))
            if (pair.Length == 2) { int a = steps.IndexOf(pair[0]), b = steps.IndexOf(pair[1]); if (a >= 0 && (b < 0 || b > a)) return false; }
        return true;
    }
    /// The painted stage these steps look like: the design's own order for the same steps (any design of the shape), or
    /// null when no design has them in an order that looks the same.
    private static string Canon(int shape, string steps) => Canon(shape, steps, out _);
    /// Two designs of a shape can share their first creams (pink on a mitten: the pink mitten's coat, or the striped
    /// mitten's pink stripes). The design the cookie is being made as comes first (prefer, Prefer), then the designs open
    /// today, then the others (23 December 2026).
    private static string Canon(int shape, string steps, out Design from, int prefer = -1)
    {
        from = null; if (string.IsNullOrEmpty(steps)) return "";
        for (var pass = prefer >= 0 && prefer < Designs.Length ? -1 : 0; pass < 2; pass++)
            foreach (var d in Designs)
            {
                if (pass < 0 && d != Designs[prefer]) continue;
                if (d.shape != shape || (pass == 0 && d.day > DesignDay) || !Fits(d, steps)) continue;
                var sb = new System.Text.StringBuilder(); foreach (var ch in d.steps) if (steps.IndexOf(ch) >= 0) sb.Append(ch);
                from = d; return sb.ToString();
            }
        return null;
    }
    /// The picture file of the painted stage these steps look like (null: none): the design's own picture of it where it
    /// has one (its tag), the shape's otherwise.
    private static string StageFile(int shape, string steps, int prefer = -1)
    {
        var canon = Canon(shape, steps, out var from, prefer); if (canon == null) return null;
        if (from != null && from.tag.Length > 0 && canon.Length > 0) { var own = Shapes[shape] + "_" + from.tag + canon; if (PC(own) != null) return own; }
        return StageName(shape, canon);
    }
    /// Which open design a part-made cookie is shown as, asked each time a cream goes on: the one it was already, while
    /// its creams still fit it; where several fit, the one the customer at the counter is waiting for (owner, 23 December
    /// 2026: "For multi colors mittens, the yellow, pink and blue colors can be put on in any order ... these colors
    /// should be all stripes": pink first is pink stripes when a striped mitten is ordered, the pink mitten's coat when
    /// that one is); with no such order, or both ordered, the first in the list, and the next cream settles it.
    private int Prefer(Cookie c)
    {
        var fit = new List<int>();
        for (var d = 0; d < Designs.Length; d++) if (DesignOpen(d) && Designs[d].shape == c.shape && Fits(Designs[d], c.steps)) fit.Add(d);
        if (fit.Count == 0) return -1;
        if (fit.Contains(c.prefer) || fit.Count == 1) return fit.Contains(c.prefer) ? c.prefer : fit[0];
        var asked = -1; var many = false;
        if (standing != null) foreach (var it in standing.order) if (it.kind == 0 && !it.served && fit.Contains(it.design)) { if (asked >= 0 && asked != it.design) many = true; asked = it.design; }
        return asked >= 0 && !many ? asked : fit[0];
    }
    private static string StageName(int shape, string steps) => Shapes[shape] + "_" + (string.IsNullOrEmpty(steps) ? "bare" : steps);
    private static Sprite Stage(int shape, string steps, int prefer = -1)
    {
        var file = StageFile(shape, steps, prefer);
        if (file != null) { var s = PC(file); if (s != null) return s; }
        return Mixed(shape, steps, prefer);
    }
    /// A cookie no painted stage shows (creams in an order or a mix of no design): the nearest painted stage with each
    /// further cream's own layer (Resources/Chapter3/cookies/layers, Store/cchapter_2026-12-23_land/cream_layers.py) laid
    /// over it in the order they went on, put together once on the GPU (the pictures are compressed on the phone).
    private static Sprite Mixed(int shape, string steps, int prefer = -1)
    {
        Texture2D under = null; var k = steps.Length - 1; string underFile = null;
        for (; k >= 0; k--) { underFile = StageFile(shape, steps.Substring(0, k), prefer); if (underFile == null) continue; under = Resources.Load<Texture2D>("Chapter3/cookies/" + underFile); if (under != null) break; }
        if (under == null) return PC(StageName(shape, ""));
        var key = "mix/" + underFile + "/" + steps.Substring(k); if (cache.TryGetValue(key, out var done) && done != null) return done;   // by the stage under it: the same creams can stand on another picture on a later day
        var rt = RenderTexture.GetTemporary(under.width, under.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        Graphics.Blit(under, rt);
        if (blend == null) { var sh = Shader.Find("Sprites/Default"); if (sh != null) blend = new Material(sh); }
        if (blend != null)
            for (var i = k; i < steps.Length; i++) { var lay = Resources.Load<Texture2D>("Chapter3/cookies/layers/" + Shapes[shape] + "_" + steps[i]); if (lay != null) Graphics.Blit(lay, rt, blend); }
        var old = RenderTexture.active; RenderTexture.active = rt;
        var tex = new Texture2D(under.width, under.height, TextureFormat.RGBA32, false); tex.ReadPixels(new Rect(0, 0, under.width, under.height), 0, 0); tex.Apply();
        RenderTexture.active = old; RenderTexture.ReleaseTemporary(rt);
        var sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
        cache[key] = sp; return sp;
    }
    private static Material blend;
    /// A design's name by its finished picture's name ("tree_06j"), for the "New cookie!" card
    public static string DesignName(string picture) { if (picture == CocoaCard) return "Hot cocoa"; foreach (var d in Designs) if (StageName(d.shape, d.steps) == picture) return d.name; return picture; }
    /// The seven creams, in the rack's order (owner, 21 December 2026: "white cream, chocolate cream, red, green ... Let's
    /// also do blue, pink and yellow"); stronger since 20 December 2026 (the creams "blur together"). The four new bags
    /// are the pink bag recoloured (Store/cchapter_2026-12-21_cream, cream_art.py).
    private static readonly Color[] CreamColor = { new Color(1f, 0.988f, 0.957f), new Color(0.36f, 0.204f, 0.118f), new Color(0.80f, 0.16f, 0.18f), new Color(0.30f, 0.62f, 0.36f),
                                                   new Color(0.38f, 0.58f, 0.90f), new Color(0.94f, 0.345f, 0.50f), new Color(0.98f, 0.80f, 0.25f) };
    private static readonly string[] BagNames = { "bag_white", "bag_choco", "bag_red", "bag_green", "bag_blue", "bag_pink", "bag_yellow" };
    private const int Creams = 7;
    /// Creams open along the days, like the shapes (owner: "in the initial game we would not have all of this"); the rack
    /// shows every slot, the ones not open yet as empty stands, "to show potentials". Provisional numbers.
    public static readonly int[] DayCreams = { 3, 4, 4, 5, 5, 6, 6, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7 };
    private const float BigBoardW = 365f, BinShows = 0.78f;   // (350 and the paper tray until 23 December 2026 night; bin 3 fills 0.78 of its picture)
    private float cocoaScale = 1f; private SpriteRenderer henBody;
    // was:   // the big board's width on the table; the part of the bin picture's width its bin fills
    private const float RackX = -396f, RackPitch = 132f, TrayW = 250f;   // the seven creams across the whole cabinet since 23 December 2026 (the trash can went on the table)
    private const float BagW = 108f, BagH = 249f, BagUp = 138f;   // the bags of 20-22 December back, 1.07 times the last size (owner, 23 December 2026 evening: "for cream pipe, use the previous design, just slightly bigger"; Store/cchapter_2026-12-23_round9); before:           // 1.15 times the bags of 22 December, standing a little higher (owner: "make them bigger in general, move them up a little")
    private static readonly string[] Who = { "Girl", "Boy", "Grandma", "Kid", "Chef", "Businessman", "Yoga" };
    private const int ToolJar = Creams, ToolTrash = Creams + 1;

    private class Cookie { public int shape, c1 = -1, c2 = -1, prefer = -1, prevPrefer = -1; public bool deco; public string steps = "", prev = ""; public RectTransform view; public Coroutine anim; public GameObject animFx; public int animTool = -1; }
    private class Item { public int kind, shape, c1, c2, design = -1; public bool deco, served; public RectTransform view; }   // kind 0 cookie, 1 milk, 2 cocoa
    private class Guest
    {
        public string who; public RectTransform rt; public Image img; public List<Item> order = new List<Item>();
        public float patience, patienceMax, since, back; public FlakeRow flakes; public int seat = -1, visit; public RectTransform bubble, bar; public bool waiting, whole = true;
        public bool sitting, eating; public Vector2 sitAt;   // sitting: shown in its seated picture (Customers/Winter/Sit), sitAt its place
    }

    private TMP_FontAsset font;
    private RectTransform root, cafe, kitchen, seatLayer, standLayer, tableLayer, bubbleLayer, fxLayer;
    private int shapesOpen = 2, creamsOpen = 3, tool = -1, milk, cocoa, bakes, spawned, gone, wholeServed;
    private readonly int[] tray = new int[4]; private readonly RectTransform[] trayRt = new RectTransform[4];
    private readonly Cookie[] board = new Cookie[2]; private readonly Cookie[] plate = new Cookie[2];   // two since 23 December 2026 night (owner: "it should fit two cookies")
    private int trashed;   // cookies thrown in the trash can today (the tutorial watches it)
    private RectTransform boardRt, plateRt; private readonly RectTransform[] toolRt = new RectTransform[Creams + 2]; private readonly Vector2[] toolHome = new Vector2[Creams + 2];
    private readonly bool[] seatEaten = new bool[2]; private Image cartonImg;
    // the line outside the window (owner, 23 December 2026: "show the line of customer ... the real line ... give them
    // some space between each customer. We don't have to show all of them ... but the line keeps moving forward")
    private RectTransform lineMask; private readonly List<string> lineWho = new List<string>(); private readonly List<Image> lineImg = new List<Image>();
    private Image roomNightImg, barsNight, barsDay; private float lineW; private bool lineGone;
    private bool milkHeld; private Image milkImg, milk2Img, cocoaImg; private readonly Image[] mugImg = new Image[2]; private readonly bool[] mugFull = new bool[2], mugStir = new bool[2]; private TextMeshProUGUI milkTxt, cocoaTxt; private readonly float[] oven = new float[2]; private readonly Image[] ovenImg = new Image[2]; private readonly TextMeshProUGUI[] ovenTxt = new TextMeshProUGUI[2];
    private Guest standing; private readonly Guest[] seats = new Guest[2];
    private float spawnTimer, money, clock; private bool running; private TextMeshProUGUI moneyTxt, guestsTxt, kitchenNote;
    // The owner's layout sketch of 14 December 2026 (Store/cchapter_2026-12-14_cookie/owner_layout_sketch.png; owner,
    // 20 December: "chapter 3 serve table should use some of our previous plan - it has under the table cabin", "use
    // elements we were working on in the chapter 3 section"): the wall to 34.5 % of the screen, the floor to 58.5 %, the
    // pink tabletop to 81 %, and below it the open cabinet with the icing bags, the sprinkles and the drinks. The room,
    // table and cabinet are one painting (Docs/tools/c3art_parts.py); sizes are the layout pictures' (report card
    // c3cookie, 720 px wide) times 1.5.
    private const float ShelfLine = 0.81f, TableFrontTop = 0.59f, CabinetFloor = 0.12f;   // 22 Dec 2026 evening relayout: the counter's top at 59 % of the screen (the 720 x 546 painting a little taller); the cabinet's shelf 12 % of the counter up from the bottom
    /// The table picture's flat top: from its far edge to where the cloth folds over the front (292 of its 653 rows).
    private const float TableSurface = 232f / 546f;   // 22 Dec 2026 cloth (cream, snow blue lines, lace edge): its fold is lower
    // the small tables (owner, 22 December 2026 evening: "the customer to sit directly on the cushion ... the table should be
    // close to it and somehow the height should be making sense"): a bistro table (smalltable_tall: the painted table, its
    // leg longer) beside each seat, its top at the sitter's elbow, its foot on the floor before the seat
    // round 5 (owner, 22 December 2026 evening: "the two tables ... should be in front of the customer, not on their side";
    // "the table surface is very tilted ... the plate should be very visible"): each table stands before its customer, the
    // repainted table (Store/cchapter_2026-12-22_room2/table5.py: top oval 0.48 of its width, 250 wide on screen, food flattened to match) with
    // its top-oval centre at 44.5 % of the screen (the lap, just over the knee row 0.43), the feet on the floor at ~56 %. SmallTableTopAt = the oval's centre
    // from the picture's top. (Round 4: x 430 beside them, top 0.40, 280 x 373, the thin-topped recolour.)
    // round 6 (owner, 23 December 2026: "I want the table perspective like the previous one ... the plates and the things on
    // it should be barely visible because of the angle of the table"): round 4's table picture again (thin top, oval about
    // 0.21 of its width, its centre 26 px from the top of the 346 px picture), still before each customer; the plate and
    // crumbs flattened to 0.38 of their height (Store/cchapter_2026-12-22_room2/tableback.py).
    private const float SeatX = 235f, SmallTableX = SeatX, SmallTableTopLine = 0.41f, SmallTableW = 363f, SmallTableH = 458f, SmallTableTopAt = 42f / 328f;   // 0.41 since 23 December 2026 night: the surface at the seated customer's waist (owner: "move the table up so the surface is at the waist of the sitting customer"): the knee row is 0.43, the waist about 0.40, the top's far edge 43 units above this line, so the table hides the lap and the chest shows; 0.385 put the far edge at the neck, 0.445 the whole top under the knees // round 2, 23 December 2026 evening (owner: "move the table a bit higher so that the surface is a little above the plum seat"; thinner foot, bigger top: was 0.445, 330 x 456)   // table 13 since 23 December 2026 (owner: "use 13 Scalloped terracotta, fluted for table, make it bigger", a round foot; Store/options_2026-12-23_tables/t13_game.py)
    private Vector2 StandPos, StandHead; private readonly Vector2[] SeatPos = new Vector2[2];   // set by BeginDay from the screen's height
    private const float SeatScale = 0.66f;   // round 4: a little farther back than the counter customer (was 0.72)   // bigger since 22 December 2026 evening: whole on the cushion, the feet down to the floor (was 0.533)   // a seated customer against the one at the counter (900 high there)
    private static readonly Vector2[] BoardSlot = { new Vector2(-78f, 15f), new Vector2(78f, 15f) };   // on the wide wooden board's face, cookies 150 (23 December 2026 night)   // on the big tray's paper (147 x 76 half), cookies 160 wide (23 December 2026 afternoon; -104/104, 44 and 164 on the stretched small board before)   // on the big board's top face (its centre 0.165 of the board's height above the middle; 23 December 2026 evening)   // on the wooden board's top face
    private static readonly Vector2[] PlateSlot = { new Vector2(-52f, -5f), new Vector2(36f, -5f) };   // side by side in the flattened plate's well (23 December 2026 night)
    // before:   // inside the scalloped plate's well (23 December 2026 evening; were +-64, 34 and 0, -44 at 116)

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
    private void OnDestroy() { TutorialEnd(); ArrangeEnd(); if (Instance == this) { Instance = null; DayOn = false; } }

    // ---- as a day of the game (owner, 21 December 2026: "the current game play overall looks good, i want you to start
    // building this for real, so chapter 3 should have everything our regular chapter has, pause button, setting button,
    // and for the chichen, put it on the shelf on the wall" and "do same for kitchen, make things align with our regular
    // game play"). A day of chapter 3 on the map loads GameSceneOne; LevelManager.Chapter3Start hides the truck's
    // table and customers and calls OpenInGame: this screen is then a canvas under the scene's own (settings, pause,
    // the pull handle to the kitchen), the hen stands on the room's wall shelf, the tips go through ScoreManager into
    // the wallet, the kitchen is the game's KitchenScene (its ovens bake the cookies, the big milk and cocoa stand in it:
    // Chapter3Kitchen), and the day ends on the game's day-end card (LevelManager.Chapter3DayDone), saved with its
    // stars like any day (owner, 21 December 2026: "build it").
    /// A chapter 3 day is running in the game scene (the only food "on the menu" is then the cookies: SessionManager.IsFoodItemActive).
    public static bool DayOn;
    private static LevelManager openFor; private LevelManager level;
    private bool Real => level != null;
    /// Tips (the snowflakes show this time, Chapter3Flakes): $ 1 to $ 5 by how fast the counter order was served, against this many
    /// seconds (and more per further cookie); the drink at the seat: $ 2 within SeatTipFast seconds, else $ 1.
    public static float TipSeconds = 45f, TipSecondsPerExtra = 25f, SeatTipFast = 10f;
    /// The chapter's ten days (owner, 18 December 2026: "we unlock shapes along the days"): the cookie shapes open
    /// (the first DayShapes of Shapes: day 3 brings the star, day 5 the round one, each with a "New cookie!" card the
    /// first time) and the customers to serve for three stars. Provisional numbers.
    public static readonly int[] DayShapes = { 2, 3, 3, 3, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4 };   // the shapes of the designs open that day (Designs)
    /// The customers to serve at the counter for three stars, by the chapter's day: fifteen days since 23 December 2026
    /// (12 main, 3 bonus; owner: "try to calculate how many cusotmer we need for each day"). From a model of the 150 s day
    /// (Docs/tools/c3_day_model.py: a walk-in every 10 s at most, 1.4 cookies an order, baking, a drink and a wipe for
    /// whoever sits): a slow player serves 5, an average one 7, a quick one 9, and one table or two changes that by less
    /// than half a customer, so the stars count the counter only. 6 on the first days (the average player gets three
    /// stars), 7 in the middle, 8 on the last main days, 9 on the bonus days. Two stars at 80 %, one at more than half
    /// (EndDay). Was 6,6,7,7,7,7,8,8,8,8,9,9 over twelve days (timing test of 21 December 2026).
    public static readonly int[] DayGuests = { 6, 6, 6, 7, 7, 7, 7, 7, 8, 8, 8, 8, 9, 9, 9, 9, 9, 9, 9, 9 };   // twenty days since 27 December 2026
    /// The stars go by the day's money, not by counted customers (owner, 23 December 2026 night: "use money to measure
    /// stars for chapter 3 so we don't have to count customers, for money, choose balance ... consider that most of
    /// customers sit on the table in a level"). The money = the day's tips: the counter's by speed ($ 1 to 5) and $ 5
    /// for each table cleaned. Three stars at this many dollars, two at 70 %, one at 40 % (StarRule.MoneyLine;
    /// one star asked 55 %, as in chapters 1 and 2, from 24 to 28 December 2026).
    /// Raised on 24 December 2026 (owner: "we need the game to be moderate challenging ... to upgrade, to replay, to get
    /// stuck occasionally"; it was 30 to 40, bonus days 50, and an average player had three stars every day). From the day
    /// model (Docs/tools/c3_star_lines.py) and a robot's days: an average player has 30 of the 45 stars with one table and
    /// 41 with every card; a slow one is held up on the later days until they buy some; a careful one has 43 to 45.
    /// Day 7 asks less (a new recipe). Docs/economy-2026-12-23.md section 10.
    /// The day of 110 s (27 December 2026): every line about 0.7 of the 150 s day's (50, 55, 55, 60, 70, 70, 65, 70, 75 x 4,
    /// 80 x 3), so that the model's average and slow players keep the stars they had (Docs/tools/c3_110s.py).
    /// Twenty days since 27 December 2026: days 16 to 20 have more orders of two cookies (DayPlan.TwoCookies).
    /// Raised on 28 December 2026 (owner's tick "Make chapter 3 harder before the release"; it was 35, 40, 40, 42, 50, 50, 45,
    /// 50, 52 x 4, 55 x 3, 58, 58, 60, 60, 62): the store's average player had never three stars in chapters 1 and 2 and had them
    /// here on days 2, 3 and 4 at once. Every round: Docs/balance-20-days.md.
    public static readonly int[] DayMoney = { 45, 50, 55, 60, 66, 68, 66, 72, 74, 74, 76, 76, 78, 78, 80, 80, 80, 80, 80, 80 };
    public static int MoneyForStars = 35;
    public static int MoneyStars(float earned, int target) => StarRule.MoneyStars(earned, target, true);
    /// The stars the day's money stands for now (the real game: the tips the score manager paid today).
    private int StarsNow() => MoneyStars(Real ? (level.scoreManager != null ? level.scoreManager.PaidTipsToday : 0f) : money, MoneyForStars);
    private int liveStars = -1;
    public static string ShapeName(string picture) => DesignName(picture);
    private int DayInChapter => level != null ? Mathf.Clamp(Chapter.DayInChapter(level.CurrentDayIndex), 1, DayShapes.Length) : 1;
    private const float ShelfUnder = 232f / 1564f;   // the wall shelf's underside in the room picture (its board: rows 183 to 230 of 1564)
    private float bubbleCeiling = 9999f;             // the counter bubble's top stays under it (set with the day's layout)
    private const float ShelfX = 0.407f, ShelfTop = 194f / 1564f;   // 27 Dec 2026: globe, hen, clock, dolls, the four centred on the shelf (owner: "keep the chicken in the middle and the all the four together be center of shelf"); before: 0.37   // 22 Dec 2026 room: the shelf at 12.4 % (as high as the hen can stand clear of the notch: the island band ends at 7.1 % of an iPhone 16 Pro, the hen stands about 4.4 %)
    // the wall shelf in the room picture: where the hen stands, shares from the left and the top

    public static void OpenInGame(LevelManager lm)
    {
        if (Instance != null || lm == null) return;
        var go = new GameObject("Chapter3Day", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var src = GameObject.Find("Canvas"); var srcCanvas = src != null ? src.GetComponent<Canvas>() : null;
        var canvas = go.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = srcCanvas != null && srcCanvas.worldCamera != null ? srcCanvas.worldCamera : Camera.main;
        canvas.planeDistance = srcCanvas != null ? srcCanvas.planeDistance : 10f;
        canvas.sortingLayerName = "Default"; canvas.sortingOrder = -5;                    // under the scene's canvas (its buttons) and every sprite
        var scaler = go.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f); scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        openFor = lm; go.AddComponent<Chapter3Proto>();
    }

    /// "New cookie!" for the shape that opens today (the day waits under the card), then the day's board.
    private System.Collections.Generic.List<string> cardsAfterTutorial;
    private IEnumerator ShapeCard(System.Collections.Generic.List<string> pictures)
    {
        RecipeCard.Pending.Clear(); foreach (var p in pictures) RecipeCard.Pending.Add("C3:" + p);
        yield return RecipeCard.Run();
        // each new cookie made once by a hand (Chapter3Demo.cs); not the tree the player has just made in the first-day tutorial
        var made = StageName(Designs[TreeDesign()].shape, Designs[TreeDesign()].steps); var sm = SessionManager.Instance;
        yield return NewDemo(sm != null && sm.LessonSeen(TutorialId) ? pictures.FindAll(p => p != made) : pictures);
        DayBoard.Show(false);
    }

    private IEnumerator BeginInGame()
    {
        DemoRunning = false;                                                             // a demo cut off by a scene change must not hold this day's tutorial
        yield return null;                                                               // the canvas has its size from the second frame
        var day = DayInChapter; GuestsPerDay = DayGuests[day - 1]; MoneyForStars = DayMoney[day - 1]; liveStars = -1;
        openDay = day; allCookies = TestAllCookies; arrangeNext = day >= 2; BeginDay(allCookies ? 4 : DayShapes[day - 1], DayCreams[day - 1]);   // from day 2 the kitchen is arranged first (Chapter3Kitchen.cs)
        // a shape that opens today has its card, the first time the day is played (below, in its own routine: BeginDay
        // stops every routine of this screen, so nothing may wait in this one after it)
        var sm = SessionManager.Instance;
        // today's new designs: their "New cookie!" cards, the first time the day is played
        var newOnes = new System.Collections.Generic.List<string>();
        var showNew = sm != null && !sm.IsDayDone(level.CurrentDayIndex) && (!sm.LessonSeen(NewSeenId(day)) || TutorialDue(day));   // once (day 1: until its tutorial is done)
        if (showNew) foreach (var d in Designs) if (d.day == day) newOnes.Add(StageName(d.shape, d.steps));
        if (showNew && day == 11 && !sm.LessonSeen(NewSeenId(10))) foreach (var d in Designs) if (d.day == 10) newOnes.Add(StageName(d.shape, d.steps));   // the Snowy cabin came on day 11 up to 2026.12.25: whoever had finished day 10 there meets it now
        if (showNew && day == CocoaDay) newOnes.Add(CocoaCard);   // hot cocoa: a new recipe
        // the truck table's last pieces, made by the table's own code before the day starts: the coffee station's board, the cloth's front edge
        foreach (var n in new[] { "FixedStation", "ClothFront" }) { var o = GameObject.Find(n); if (o != null) o.SetActive(false); }
        // the hen (the wallet) on the wall shelf
        var hen = GameObject.Find("MoneyFlipClock");
        if (hen != null)
        {
            SpriteRenderer body = null; foreach (var r in hen.GetComponentsInChildren<SpriteRenderer>()) if (r.name == "Hen") body = r;
            henBody = body;
            var at = root.TransformPoint(new Vector3((ShelfX - 0.5f) * root.rect.width, (0.5f - ShelfTop) * root.rect.height, 0f));
            if (body != null) hen.transform.position += new Vector3(at.x - body.bounds.center.x, at.y - (body.bounds.min.y + body.bounds.size.y * HenFoot), 0f);
            // on the shelf she stands where the receipts and the counter bubble pass: under them (owner, 23 December 2026:
            // "the receipt card shows under the chicken ... the order bubble is also below the chicken"). The room's canvas is
            // at -5, the bubbles at -1 (their own canvas, below), the game's canvas with the receipts at 0.
            foreach (var r in hen.GetComponentsInChildren<Renderer>(true)) { r.sortingLayerName = "Default"; r.sortingOrder = -2; }
        }
        // a cream that opens today shines in its slot the first time the day is played
        if (day >= 2 && sm != null && !sm.IsDayDone(level.CurrentDayIndex))
        {
            openDay = day - 1; var before = new bool[Creams]; for (var b = 0; b < Creams; b++) before[b] = CreamOn(b); openDay = day;
            for (var b = 0; b < Creams; b++) if (CreamOn(b) && !before[b] && toolRt[b] != null) GlowFx.Shine(toolRt[b].GetComponent<Image>());
        }
        // chapter 3 day 1, the first time: the tutorial, then the new cookies' cards and demo (FreshDay; owner, 26 December 2026:
        // "in chapter 3, we first finished all the other tutorial and then we show the new recipe cards")
        cardsAfterTutorial = newOnes;
        if (TutorialDue(day)) { tutHold = true; StartCoroutine(Tutorial()); }
        else if (arrangeNext) StartCoroutine(ArrangeFirst(newOnes)); else if (newOnes.Count > 0) StartCoroutine(ShapeCard(newOnes)); else DayBoard.Show(false);   // "We're open!", as on every day
    }
    public static float HenFoot = 0.18f;   // the hen picture's soft shadow under her: this share of her height sinks into the shelf

    /// One batch from a kitchen oven (OvenKitchenBase, when the Cookies bake ends on a chapter 3 day).
    public void OvenBatch() { if (!running) return; Deliver(); Sfx("Chapter3/sfx/oven_done", "IceCream/waffle_ding"); }

    private void Awake()
    {
        Instance = this; root = (RectTransform)transform; Time.timeScale = 1f;
        font = Resources.Load<TMP_FontAsset>("Fonts & Materials/beachday SDF");
        level = openFor; openFor = null;
        if (Real) { DayOn = true; StartCoroutine(BeginInGame()); } else StartCard();
    }

    private void Clear() { StopAllCoroutines(); shaking.Clear(); TutorialEnd(); kitchen = null; kitchenNote = null; moneyTxt = guestsTxt = null; for (var i = root.childCount - 1; i >= 0; i--) Destroy(root.GetChild(i).gameObject); running = false; standing = null; seats[0] = seats[1] = null; }

    private void StartCard()
    {
        Clear();
        var bg = Full("Room", root, P("room")); bg.color = new Color(0.6f, 0.6f, 0.6f);
        var paper = Img("Paper", root, Resources.Load<Sprite>("Map/day_paper"), new Vector2(0f, 40f), new Vector2(860f, 1040f)); paper.preserveAspect = false;
        var ink = new Color(0.36f, 0.20f, 0.09f);
        Txt("Title", paper.rectTransform, "CHAPTER 3 TEST", 84f, ink, new Vector2(0f, 390f), new Vector2(760f, 120f));
        Txt("Sub", paper.rectTransform, "How many cookie shapes today?", 46f, ink, new Vector2(0f, 290f), new Vector2(760f, 70f));
        for (var n = 2; n <= 4; n++)
        {
            var shapes = n; var row = Img("Pick" + n, paper.rectTransform, null, new Vector2(0f, 130f - (n - 2) * 190f), new Vector2(680f, 170f)); Tap(row, () => { openDay = shapes == 2 ? 1 : shapes == 3 ? 4 : 12; BeginDay(shapes); }, true);
            for (var k = 0; k < n; k++) CookieView(row.rectTransform, new Cookie { shape = k }, true, 150f, new Vector2((k - (n - 1) * 0.5f) * 160f, 0f));
        }
        var close = Img("Close", paper.rectTransform, Resources.Load<Sprite>("UI/cross"), new Vector2(350f, 440f), new Vector2(96f, 96f)); Tap(close, Close);
        // the two ways to play: a tap switches
        var mode = Img("Mode", paper.rectTransform, null, new Vector2(0f, -420f), new Vector2(720f, 110f)); mode.color = new Color(0.36f, 0.20f, 0.09f, 0.12f);
        var modeTxt = Txt("ModeText", mode.rectTransform, "", 40f, ink, Vector2.zero, new Vector2(700f, 100f));
        void Label() { modeTxt.text = NoPatience ? "No waiting bars, day of " + Mathf.RoundToInt(DaySeconds / 60f * 10f) / 10f + " min  (tap to change)" : "Waiting bars, 8 customers  (tap to change)"; }
        Label(); Tap(mode, () => { NoPatience = !NoPatience; Label(); Sfx("UI/button_crunch_tap"); });
    }

    // ---- the day ----
    public void BeginDay(int shapes) => BeginDay(shapes, creamsOpen);
    public void BeginDay(int shapes, int creams)
    {
        customersGone = 0;
        Clear();
        shapesOpen = Mathf.Clamp(shapes, 2, 4); creamsOpen = Mathf.Clamp(creams, 2, Creams); tool = -1; milk = CookieShop.MilkServes; cocoa = CookieShop.Serves; mugFull[0] = mugFull[1] = mugStir[0] = mugStir[1] = false; mugImg[0] = mugImg[1] = null; bakes = 0; spawned = gone = wholeServed = servedAtCounter = 0; money = 0f; clock = 0f; spawnTimer = SpawnGap - 2f;
        for (var i = 0; i < 4; i++) tray[i] = 0; board[0] = board[1] = null; plate[0] = plate[1] = null; oven[0] = oven[1] = 0f;

        // the canvas's own height; in its very first frame the scaler has not run yet, so ask for the layout first
        Canvas.ForceUpdateCanvases(); var hh = root.rect.height; if (hh < 1900f) hh = Mathf.Max(1920f, 1080f * Screen.height / Mathf.Max(1, Screen.width));
        if (Application.isEditor && Screen.width > Screen.height) hh = 2346f;   // the window-less editor's 640 x 480 view: lay out for an iPhone, as the 1320 x 2868 test shots show it
        var yShelf = hh * (0.5f - ShelfLine); var yBottom = -hh * 0.5f;
        bubbleCeiling = hh * (0.5f - ShelfUnder) - 10f;
        var yTop = hh * (0.5f - TableFrontTop); var yFront = yTop - hh * (1f - TableFrontTop) * TableSurface;
        // the counter customer: 900 high, 64 % of them above the counter (owner, 22 December 2026: "still only half body";
        // it was 47 %); the bubble's foot at the top of their picture
        StandPos = new Vector2(0f, yTop + 0.58f * 900f - 450f);   // 58 % since 23 December 2026 evening (owner: "for the standing customer make them go down a little bit so their body shows a little less")
        StandHead = StandPos + new Vector2(0f, 320f);   // this line had slipped into the comment above (23 December 2026, builds 5 and 6): the head stood at the screen's middle, the bubble with it
        // the two ends of the window seat (room 7, "plum evening"), a small table before each; a seated customer sits in
        // its seated picture (SitAndEat; the standing one where there is none), the legs cut off at the table top
        var ySeat = hh * (0.5f - SeatLine); SeatPos[0] = new Vector2(-SeatX, ySeat); SeatPos[1] = new Vector2(SeatX, ySeat);

        cafe = Layer("Cafe", root);
        Full("Room", cafe, P("room"));
        roomNightImg = Full("RoomNight", cafe, null); Chapter3Night.Begin(roomNightImg, this);   // the painted night fades in over the room at dusk and night
        // the string lights on the shelf, lit all day and all night: their own layer over the night picture, so the night
        // never dims them (owner, 23 December 2026: "we had some string light in game scene on the shelf before, put those
        // back and keep them light up all the time"; Store/cchapter_2026-12-23_round10/lights/lights.py)
        var lights = P("shelf_lights"); if (lights != null) Full("ShelfLights", cafe, lights);
        ShelfClock(hh);
        MakeLine(hh);
        CabinDecor.Build(cafe, root.rect.width, hh, false);   // the bought decorations (24 December 2026)
        seatLayer = Layer("SeatGuests", cafe);   // whole, sitting on the cushion (no longer cut off at a table top)
        for (var s = 0; s < 2; s++)
        {
            var side = s == 0 ? -1f : 1f; var topY = hh * (0.5f - SmallTableTopLine);
            var st = Img("SeatTable" + s, cafe, P("smalltable_tall") ?? P("smalltable"), new Vector2(side * SmallTableX, topY - SmallTableH * (0.5f - SmallTableTopAt)), new Vector2(SmallTableW, SmallTableH)); st.raycastTarget = false; st.preserveAspect = false;
            var hold = new GameObject("OnTable" + s, typeof(RectTransform)); seatTop[s] = (RectTransform)hold.transform; seatTop[s].SetParent(cafe, false);
            seatTop[s].anchorMin = seatTop[s].anchorMax = new Vector2(0.5f, 0.5f); seatTop[s].sizeDelta = new Vector2(230f, 52f);   // the top oval
            seatTop[s].anchoredPosition = new Vector2(side * SmallTableX, topY);
            // a small candle at the front of the table, always there, before the plate (owner, 26 December 2026: "Put a small
            // candle on the bottom center of the table, move the plate towards the top")
            var candle = P("table_candle"); if (candle != null && s < Tables) { var ca = Img("Candle" + s, cafe, candle, new Vector2(side * SmallTableX, topY - 16f), new Vector2(32f, 46f)); ca.raycastTarget = false; }
            dirty[s] = cleaning[s] = false; seatFood[s].Clear();
            // the whole seat is one big tap (owner, 23 December 2026: "when serving a drink to table ... the clickbox to be much
            // bigger, clicking on the customer or the table or the bubble, that entire section"): from the table's foot to
            // above the head; a drink in hand or a full mug serves the seated customer, a dirty table is cleaned
            var zone = Img("SeatTap" + s, cafe, null, new Vector2(side * SmallTableX, (topY - SmallTableH * 0.6f + SeatPos[s].y + 250f) * 0.5f), new Vector2(SmallTableW + 60f, SeatPos[s].y + 250f - (topY - SmallTableH * 0.6f)));
            zone.color = new Color(1f, 1f, 1f, 0f); var zs = s; Tap(zone, () => TapSeat(zs));
            if (s >= Tables) { st.gameObject.SetActive(false); zone.gameObject.SetActive(false); }   // not bought yet: no second table
        }
        CabinDecor.Build(cafe, root.rect.width, hh, true);    // the ones that stand before the tables' feet
        standLayer = Layer("StandGuest", cafe);
        tableLayer = Layer("Table", cafe);
        // the table and its cabinet again, over the customers: the same painting from the cloth's far edge down
        var front = Full("TableFront", tableLayer, P("table")); front.rectTransform.anchorMax = new Vector2(1f, 1f - TableFrontTop);

        // Everything on the table stands on its flat top only, never on the cloth that falls over its front (owner, 21
        // December 2026: "make sure you get the bound correctly. do not include ... the table cloth. It should only be
        // the surface"): the top runs from the far edge down to where the checks fold, TableSurface of the table picture.
        // the tabletop, back row: the trays, one per shape open today (two at the left, the third and fourth at the
        // right), a little larger since 21 December 2026 so the cookies lie side by side (TrayPlace); the serve plate
        // between them, nearest to the customer
        for (var i = 0; i < shapesOpen; i++)
        {
            // bigger since 22 December 2026 evening ("Make the cookie trays on the serve table bigger"); with the shop's serve
            // plate in the middle they stand a little closer together, as before
            var tx = CookieShop.PlateOn ? (i < 2 ? -432f + i * 210f : 222f + (i - 2) * 210f) : (i < 2 ? -403f + i * 262f : 141f + (i - 2) * 262f);   // room for the plate in the middle (the bought plate was covered by the trays before 23 December 2026)
            // the trays bigger, their cookies not (owner, 23 December 2026 afternoon: "Make the cookie trays bigger, not the cookie
            // inside but just the tray"): four trays and the plate fill the table's width, so they grow in depth (113 to 146)
            // and a little in width (214 to 220); the cookies keep their size and lie on the tray's floor (TrayPlace)
            var shape = i; var t = Img("Tray" + i, tableLayer, P("tray"), new Vector2(tx, yTop - 80f), CookieShop.PlateOn ? new Vector2(208f, 146f) : new Vector2(TrayW, TrayW * 146f / 220f));   // 208 since 23 December 2026 night: the bigger plate's room (220 before)
            t.preserveAspect = false;   // the picture drawn deeper than it is painted (134 of 254): a little more from above, as the plate is
            trayRt[i] = t.rectTransform; Tap(t, () => TapTray(shape));
        }
        // the holding plate lies at the table's angle and is bigger, for two cookies side by side (owner, 23 December 2026
        // night: "use 2 the plate flattened to the table's angle for serve plate, but change the size, make it bigger, it
        // should fit two cookies"): the picture (569 x 489, the plate 515 wide in it, 24 left of its middle) drawn 254 wide
        // and 0.654 of its own depth (report Q1, picture 2), so the plate shows 230 wide, its middle on the table's middle
        var pl = Img("Plate", tableLayer, P("plate"), new Vector2(11f, yTop - 80f), new Vector2(254f, 143f)); pl.preserveAspect = false; plateRt = pl.rectTransform; Tap(pl, TapPlateSpot); pl.gameObject.SetActive(CookieShop.PlateOn);
        // front row: the decorating board (the wooden turning board of the 14 December layout; owner, 20 December 2026:
        // "use the wooden plate that we had in one of the designs") and the way to the kitchen
        // the board a little in from the table's front edge (owner: "a bit above the bound, so it's not on the very edge")
        // a small board for one cookie at first; the shop's big decorating tray (CookieShop.Board) holds two (owner, 23 December 2026)
        // The front row, every piece in its own fixed place (owner, 23 December 2026 afternoon: "for this chapter, we will put
        // everything in game scene in a fixed spot, but kitchen allows arrangment. move the trashcan to the far right bottom
        // of the serve table. for the other things on table, spread them out so it looks proportional"): from the left the
        // milk on its cloth, the deco jar, the decorating board, the cocoa on its tray, the trash can; the gaps between
        // them and to the screen's edges are equal, worked out from the pieces' own widths (what shows of each picture),
        // the cocoa's place kept free before its day. The shop's bigger board and second mug take their room from the gaps.
        var twoMugs = Mugs > 1;
        var bin = P("trashbin"); var binSize = bin != null ? new Vector2(146f * bin.rect.width / bin.rect.height, 146f) : new Vector2(100f, 126f);   // 146 since 27 December 2026 (owner: "make trashcan slightly larger"; 127 before): about an eighth larger once it is fitted in below
        var bigBoard = CookieShop.BoardSlots > 1; var boardPic = (bigBoard ? P("board_big") : null) ?? P("board");
        // the default board a little bigger since 23 December 2026 night (290 x 182 before; owner: "make the default one
        // slightly larger, right now the cookie does fit in it, the top of cookie sticks out"); the shop's big one is the
        // same wooden board made wider ("use the same style for both plate just slightly bigger", "use a wood board";
        // Store/cchapter_2026-12-23_round11/board)
        var boardSize = !bigBoard ? new Vector2(336f, 211f) : boardPic != P("board") ? new Vector2(BigBoardW, BigBoardW * boardPic.rect.height / boardPic.rect.width) : new Vector2(430f, 269f);
        float milkW = 194f, jarW = 109f, boardW = boardSize.x * 0.976f, cocoaW = twoMugs ? 310f : 265f, binW = binSize.x * BinShows;
        // the board stands on the table's middle, whatever its size (owner, 23 December 2026 night: "position the deco tray
        // in the middle of the table horizontally ... make sure both size deco tray are placed in the horizontal middle").
        // At its left the milk and the jar, three equal gaps; at its right the cocoa station and the bin, three equal gaps:
        // that side is the tighter one, so the station and the bin are drawn a little smaller there when they must
        // (cocoaScale: the second mug, the wider board)
        var boardX = 0f; var room = 540f - boardW / 2f;
        var gapL = Mathf.Max(2f, (room - milkW - jarW) / 3f);
        var milkX = -540f + gapL + milkW / 2f; var jarX = milkX + milkW / 2f + gapL + jarW / 2f + 2f;
        cocoaScale = Mathf.Clamp((room - 24f) / (cocoaW + binW), 0.75f, 1f); cocoaW *= cocoaScale; binW *= cocoaScale; binSize *= cocoaScale;
        var gap = Mathf.Max(2f, (room - cocoaW - binW) / 3f); var rowX = boardW / 2f + gap;
        var bagX = rowX + (twoMugs ? 73f : 83.5f) * cocoaScale; rowX += cocoaW + gap;
        var binX = Mathf.Min(rowX + binW / 2f, 538f - binW / 2f);
        // the shop's big tray has its own picture since 23 December 2026 afternoon (owner: "the default smaller deco tray and
        // the bigger tray should look different"): a honey-wood board lined with baking paper, 350 wide (the row has no room
        // for more), its foot 14 above the picture's bottom (Store/cchapter_2026-12-23_round10/bigboard)
        var bd = Img("Board", tableLayer, boardPic, new Vector2(boardX, yFront + 22f + 24f + boardSize.y * 0.5f), boardSize); boardRt = bd.rectTransform;   // both boards' feet on the same line (the paper tray stood 14 lower)
        if (!Real) { var toKitchen = Img("ToKitchen", tableLayer, Resources.Load<Sprite>("UI/handle_knob_kitchen"), new Vector2(425f, yShelf + 125f), new Vector2(160f, 160f)); Tap(toKitchen, () => ShowKitchen(true)); }   // in the game: its own pull handle and the swipe
        // the cabinet under the table is the cream rack (owner, 21 December 2026: "under the table I want everything mostly
        // to be the cream rack"; its middle post is gone, cream_art.py): every cream's slot in one row, the ones not open
        // yet as empty stands; then the trash can (20 December: not on the table), milk and cocoa. The decorating jar
        // stands on the table ("put it on the table directly").
        var shelfBase = yBottom + hh * (1f - TableFrontTop) * CabinetFloor;   // the cabinet's own shelf (22 December 2026 evening counter)
        // Under the table only the creams and the trash (owner, 21 December 2026: "low under the table is only the cream
        // and a trash can ... Make it a cute, cute container"); the milk and the cocoa stand on the table's front, the
        // milk and the jar at the left of the board, the cocoa at its right ("Move the milk and cocoa on the table").
        // the creams stand on the cabinet's shelf itself (22 December 2026 evening: the cabinet has its own shelf, no rack)
        for (var b = 0; b < Creams; b++) MakeTool(b, P(CreamOn(b) ? BagNames[b] : "bag_white_stand"), new Vector2(RackX + b * RackPitch, shelfBase + BagUp), new Vector2(BagW, BagH));
        // the trash can on the table, right of the board (owner, 23 December 2026: "we will put the trash can on table";
        // shorter and chubbier), its picture's own shape
        // between the board and the cocoa jar, the same place every day (the jar and the mugs stand at 290 and on from day 4)
        MakeTool(ToolTrash, bin ?? Resources.Load<Sprite>("IceCream/trash") ?? P("tray"), new Vector2(binX, yFront + 22f + binSize.y / 2f), binSize);
        // the deco jar is the candy jar without its lid, shorter, big decorations inside (owner, 23 December 2026: "just use
        // the candy jar but remove lid, and make it shorter"), sized from its picture's own shape, standing where it stood
        var jarPic = P("jar"); var jarSize = jarPic != null ? new Vector2(120f, 120f * jarPic.rect.height / jarPic.rect.width) : new Vector2(100f, 154f);
        MakeTool(ToolJar, jarPic, new Vector2(jarX, yFront + 22f + jarSize.y / 2f), jarSize);   // clear of the milk's cloth since 23 December 2026 afternoon
        // the paper milk carton stands a little behind the glass bottle, the two overlapping (owner, 21 December 2026: "put
        // the paper packaging milk on the serve table as well ... a little behind the glass bottle"); the bottle serves,
        // the kitchen's carton fills it up again
        // only the paper carton since 22 December 2026 evening (owner: "remove the glass bottle, only use the paper bottle");
        // a tap picks it up, a tap on a customer's bubble pours their milk (TapDrink, TapBubble); the shop's bigger milk
        // (CookieShop.Milk) gives the carton more serves
        // the glass bottle back in front of the carton (owner, 23 December 2026: "use that glass bottle that we had before. Put it
        // together with the paper bottle, just like before ... the milk will go down in each click, similar to our juice
        // bottle"; "the one on the serve table is too small"): both bigger, no painted shadows (the jars have none,
        // Store/cchapter_2026-12-23_land/milk_bottle.py); a tap on either picks the milk up
        milk2Img = null; milkHeld = false;
        // a blue cloth lies under the carton and the bottle (owner, 23 December 2026 evening: "put a blue cloth under milk and
        // milk bottle on serve table, use the blue cloth deisng in kitchen"): the kitchen table's blue gingham under the cake
        // stand, not the floor mat ("the one on the table under the cake not the one on the ground"), and it is the milk's
        // bound as the tray is the cocoa's ("make sure it doesn't overlap with the deco jar. The cloth is the bound for milk
        // objects just like the board is for cocoa"; "The angle of cloth under milk and cocoa tray should be similar"): drawn
        // for this spot with the tray's geometry (70 deep, its sides running to the table's vanishing point), the carton
        // and the bottle standing inside it, the jar clear of it at its right (Store/cchapter_2026-12-23_round10/cloth)
        var milkCloth = P("milk_cloth"); if (milkCloth != null) { var mc = Img("MilkCloth", tableLayer, milkCloth, new Vector2(milkX - 9f, yFront + 22f + 14f), new Vector2(226f, 92f)); mc.raycastTarget = false; }   // 9 to the left since 23 December 2026 night (owner: "position milk bottles in the middle of its cloth, right now cloth is too towards the right")
        cartonImg = Img("Carton", tableLayer, P("table_carton") ?? P("bigmilk"), new Vector2(milkX - 27f, yFront + 22f + 118f), new Vector2(128f, 236f)); Tap(cartonImg, () => TapDrink(1));
        // the shop's second milk bottle stands beside the first, a little behind (23 December 2026: it was bought but never
        // shown); it empties first (DrawDrinks), and the jar moves right to make room
        if (CookieShop.MilkServes > CookieShop.Serves)   // never since 23 December 2026: the second milk bottle is no longer sold
        {
            milk2Img = Img("Milk2", tableLayer, P("milk_4"), new Vector2(milkX + 123f, yFront + 22f + 104f), new Vector2(106f, 172f)); Tap(milk2Img, () => TapDrink(1));
            if (toolRt[ToolJar] != null) { toolRt[ToolJar].anchoredPosition += new Vector2(72f, 0f); toolHome[ToolJar] = toolRt[ToolJar].anchoredPosition; }
        }
        milkImg = Img("Milk", tableLayer, P("milk_4"), new Vector2(milkX + 41f, yFront + 22f + 96f), new Vector2(118f, 191f)); Tap(milkImg, () => TapDrink(1));
        // hot cocoa (owner, 23 December 2026 evening): the cocoa powder bag and an empty red mug stand together on a small
        // tray, one object ("the powder and the mug is together. They are one object ... we can put this cocoa bag and the
        // mug on the tray that's the same way the coffee machine is doing it"). A tap makes a cocoa: the bag pours its
        // powder, the mug is stirred, and the player waits for it like the coffee machine's cup (MakeCocoa); a tap on the
        // full mug, or on the station while somebody wants one, serves it. The shop's extra mug (CookieShop.Mug) puts a
        // second mug on the tray. Before: a jar of powder with the mug beside it (21 December 2026).
        var cocoaY = yFront + 22f; pouring = false;
        var trayPic = P(twoMugs ? "cocoa_tray2" : "cocoa_tray") ?? P("cocoa_tray");
        // the tray pictures are 600 x 200 and 780 x 200, their floor's row for the feet a little under the middle; the long one is
        // drawn smaller and its mugs stand closer, so it stays on the screen and off the trash bin
        cocoaTray = Img("CocoaTray", tableLayer, trayPic, new Vector2(bagX + (twoMugs ? 82f : 49f) * cocoaScale, cocoaY + (twoMugs ? 34f : 35f) * cocoaScale), (twoMugs ? new Vector2(320f, 82f) : new Vector2(276f, 92f)) * cocoaScale);
        cocoaTray.raycastTarget = false;   // the bag and the mugs cover its floor and take the taps; its left end lies over the trash bin
        if (trayPic == null) cocoaTray.color = new Color(1f, 1f, 1f, 0f);
        cocoaTray.gameObject.SetActive(CocoaOn);
        cocoaImg = Img("Cocoa", tableLayer, P("cocoabag"), Vector2.zero, new Vector2(CocoaBagW, CocoaBagH) * cocoaScale); Tap(cocoaImg, () => TapCocoa(-1));
        cocoaImg.rectTransform.pivot = new Vector2(0.5f, 0f); cocoaImg.rectTransform.anchoredPosition = new Vector2(bagX, cocoaY + 30f * cocoaScale);   // standing on its bottom edge: it tips from there
        cocoaImg.gameObject.SetActive(CocoaOn);   // the cocoa station from its day on
        for (var m = 0; m < 2; m++)
        {
            var mi = m; mugImg[m] = Img("Mug" + m, tableLayer, P("mug_empty"), new Vector2(bagX + (twoMugs ? 112f + 70f * m : 116f) * cocoaScale, cocoaY + (30f + 41f) * cocoaScale), new Vector2(96f, 82f) * cocoaScale); Tap(mugImg[m], () => TapCocoa(mi));
            mugImg[m].gameObject.SetActive(CocoaOn && m < Mugs);
        }
        milkTxt = Txt("Left", milkImg.rectTransform, "", 44f, Color.white, new Vector2(44f, -80f), new Vector2(80f, 56f)); Outline(milkTxt);
        cocoaTxt = Txt("Left", cocoaImg.rectTransform, "", 44f, Color.white, new Vector2(40f, -58f), new Vector2(80f, 56f)); Outline(cocoaTxt);
        // no numbers: the bottle's and the jar's pictures show what is left (owner, 23 December 2026: "remove the number in milk")
        milkTxt.gameObject.SetActive(false); cocoaTxt.gameObject.SetActive(false);
        DrawDrinks();
        ShadeTable();
        bubbleLayer = Layer("Bubbles", cafe);
        if (Real)
        {
            // over the hen on her shelf (round 6), under the game's canvas (pause, settings, receipts)
            var bubCanvas = bubbleLayer.gameObject.AddComponent<Canvas>(); bubCanvas.overrideSorting = true; bubCanvas.sortingLayerName = "Default"; bubCanvas.sortingOrder = -1;
            bubbleLayer.gameObject.AddComponent<GraphicRaycaster>();
        }
        fxLayer = Layer("Working", cafe);   // the icing bag or the jar at work over a cookie

        // top line: money, customers, quit (the test screen only; in the game the hen, the pause and the settings buttons)
        if (Real) { PullHandle.PlaceTableHandle(hh * (0.5f - 0.35f)); Deliver(); Hud(); FillLine(); running = !arrangeNext; return; }   // the kitchen handle on the wall beside the window, off the left eating table (22 Dec 2026)
        moneyTxt = Txt("Money", cafe, "$ 0", 60f, Color.white, Vector2.zero, new Vector2(320f, 80f)); Outline(moneyTxt); Corner(moneyTxt.rectTransform, new Vector2(0f, 1f), new Vector2(200f, -150f)); moneyTxt.alignment = TextAlignmentOptions.Left;
        guestsTxt = Txt("Guests", cafe, "", 50f, Color.white, Vector2.zero, new Vector2(400f, 80f)); Outline(guestsTxt); Corner(guestsTxt.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -150f));
        var quit = Img("Quit", cafe, Resources.Load<Sprite>("UI/cross"), Vector2.zero, new Vector2(96f, 96f)); Tap(quit, StartCard); Corner(quit.rectTransform, new Vector2(1f, 1f), new Vector2(-100f, -150f));

        // the kitchen: the game's own kitchen picture with two of its ovens in their places, the artist's milk carton and
        // the big cocoa pot on the counter (places are shares of the picture, measured on kitchen_bg_notree.png)
        kitchen = Layer("Kitchen", root);
        Full("KitchenBg", kitchen, P("kitchen")).raycastTarget = true;
        for (var o = 0; o < 2; o++)
        {
            var index = o; ovenImg[o] = Img("Oven" + o, kitchen, P("oven" + o), Vector2.zero, Vector2.zero); Tap(ovenImg[o], () => TapOven(index));
            // the game's own oven spots (KitchenScene, Canvas/bg/ovens/spot1 and spot2: the right-hand column, the blue oven
            // on top, the white one under it; owner, 20 December 2026: "the oven should be in the oven spot")
            var ort = ovenImg[o].rectTransform; ort.anchorMin = o == 0 ? new Vector2(0.56f, 0.332f) : new Vector2(0.56f, 0.2315f); ort.anchorMax = o == 0 ? new Vector2(0.955f, 0.4f) : new Vector2(0.955f, 0.3245f); ort.offsetMin = ort.offsetMax = Vector2.zero;
            ovenTxt[o] = Txt("OvenText", ort, "Tap to bake", 40f, Color.white, Vector2.zero, new Vector2(400f, 80f)); Outline(ovenTxt[o]);
        }
        var bm = Img("BigMilk", kitchen, P("bigmilk"), Vector2.zero, new Vector2(150f, 272f)); Tap(bm, () => TapBig(1)); bm.rectTransform.pivot = new Vector2(0.5f, 0f); Corner(bm.rectTransform, new Vector2(0.60f, 0.455f), Vector2.zero);
        var bc = Img("BigCocoa", kitchen, P("cocoabag"), Vector2.zero, new Vector2(196f, 212f)); bc.gameObject.SetActive(CocoaOn); Tap(bc, () => TapBig(2)); bc.rectTransform.pivot = new Vector2(0.5f, 0f); Corner(bc.rectTransform, new Vector2(0.83f, 0.455f), Vector2.zero);
        kitchenNote = Txt("Note", kitchen, "", 46f, Color.white, Vector2.zero, new Vector2(1000f, 70f)); Outline(kitchenNote); Corner(kitchenNote.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -150f));
        var hint = Txt("Hint", kitchen, "Tap an oven to bake. Tap the milk or the cocoa to refill.", 36f, Color.white, Vector2.zero, new Vector2(1040f, 60f)); Outline(hint); Corner(hint.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -230f));
        var back = Img("ToCafe", kitchen, Resources.Load<Sprite>("UI/handle_knob_table"), Vector2.zero, new Vector2(180f, 180f)); Tap(back, () => ShowKitchen(false)); Corner(back.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 190f));
        kitchen.gameObject.SetActive(false);

        Deliver();   // the day starts with one batch on the trays
        Hud(); FillLine(); running = true;
    }

    public bool InKitchen => kitchen != null && kitchen.gameObject.activeSelf;
    /// The day's clock and the customers gone, for its evening and night (Chapter3Night)
    public float DayClock => clock; public int GuestsGone => gone;
    public void ShowKitchen(bool show) { if (kitchen != null) kitchen.gameObject.SetActive(show); Sfx("UI/button_crunch_tap"); }

    private void Update()
    {
        if (!running) return;
        var dt = Time.deltaTime; if (!tutHold) { clock += dt; spawnTimer += dt; }   // the first-day tutorial holds the day (Chapter3Tutorial)
        LineTick();
        for (var o = 0; o < 2; o++)
        {
            if (oven[o] <= 0f) continue;
            oven[o] -= dt;
            if (oven[o] <= 0f) { oven[o] = 0f; ovenImg[o].sprite = P("oven" + o); ovenTxt[o].text = "Tap to bake"; Deliver(); Sfx("Chapter3/sfx/oven_done", "IceCream/waffle_ding"); }
            else ovenTxt[o].text = Mathf.CeilToInt(oven[o]) + " s";
        }
        if (standing == null && (NoPatience ? clock < DaySeconds : spawned < GuestsPerDay) && spawnTimer >= SpawnGap) Spawn();
        Tick(standing); Tick(seats[0]); Tick(seats[1]); FlakeTick(standing);
        if (kitchenNote != null) kitchenNote.text = standing != null && standing.waiting ? (NoPatience ? "A customer is waiting" : "Customer waiting: " + Mathf.CeilToInt(standing.patience) + " s") : "";
        ClockTurn();
        if (NoPatience) { Hud(); if (clock >= DaySeconds) EndDay(); }
        else if (spawned >= GuestsPerDay && gone >= GuestsPerDay && !dirty[0] && !dirty[1]) EndDay();
    }

    // ---- the shelf clock ----
    /// A clock on the shelf, right of the hen (owner, 24 December 2026: "I want to add a clock object. We can put it on the
    /// shelf ... it doesn't have to have number, but it has the needles, the full circle means a day, so it kind of tracks
    /// the progress of how much time is left"): the hand goes round once a day, the part of the day that is gone is
    /// tinted. Design E, the snowy cabin (owner, the same day: "for clock, use the house shape one"). No taps. The pictures are drawn at twice their size on a 1320 wide phone; their numbers and the five
    /// other designs are in Store/clock_ch3_2026-12-24 (specs.txt). Over the night picture, as the string lights.
    private const float ClockX = 0.575f, ClockY = 0.1248f, ClockPx = 0.409f;   // its foot on the shelf; canvas units per picture px
    private static readonly Vector2 ClockPivot = new Vector2(173f, 237f), ClockFoot = new Vector2(173f, 367f);   // in the body picture, px from the top left
    private RectTransform clockHand; private Image clockGone;

    private void ShelfClock(float hh)
    {
        clockHand = null; clockGone = null;
        var body = P("shelfclock_body"); var handPic = P("shelfclock_hand"); var gone = P("shelfclock_passed"); if (body == null || handPic == null) return;
        var foot = new Vector2((ClockX - 0.5f) * root.rect.width, hh * (0.5f - ClockY));
        var size = body.rect.size * ClockPx; var middle = body.rect.size * 0.5f;
        var at = foot + new Vector2(middle.x - ClockFoot.x, ClockFoot.y - middle.y) * ClockPx;
        var dial = foot + new Vector2(ClockPivot.x - ClockFoot.x, ClockFoot.y - ClockPivot.y) * ClockPx;
        Img("ShelfClock", cafe, body, at, size).raycastTarget = false;
        if (gone != null)
        {
            clockGone = Img("ShelfClockGone", cafe, gone, dial, gone.rect.size * ClockPx); clockGone.raycastTarget = false;
            clockGone.type = Image.Type.Filled; clockGone.fillMethod = Image.FillMethod.Radial360; clockGone.fillOrigin = (int)Image.Origin360.Top; clockGone.fillClockwise = true; clockGone.fillAmount = 0f;
        }
        var hand = Img("ShelfClockHand", cafe, handPic, dial, handPic.rect.size * ClockPx); hand.raycastTarget = false; clockHand = hand.rectTransform;
        ClockTurn();
    }

    private void ClockTurn()
    {
        if (clockHand == null) return;
        var share = Mathf.Clamp01(clock / Mathf.Max(1f, DaySeconds));
        clockHand.localRotation = Quaternion.Euler(0f, 0f, -360f * share);
        if (clockGone != null) clockGone.fillAmount = share;
    }

    private void Hud()
    {
        if (moneyTxt != null) moneyTxt.text = Money.Format(money);
        // the hen's stars light up as the day's money grows (the stars go by money since 23 December 2026)
        if (Real && running && level.scoreManager != null && level.scoreManager.starProgressBar != null) { var now = StarsNow(); if (now != liveStars) { liveStars = now; level.scoreManager.starProgressBar.Live(now); } }
        if (guestsTxt == null) return;
        var left = Mathf.Max(0, Mathf.CeilToInt(DaySeconds - clock));
        guestsTxt.text = NoPatience ? (left / 60) + ":" + (left % 60).ToString("00") + "   served " + servedAtCounter + (Real ? " / " + GuestsPerDay : "") : "Customer " + Mathf.Min(spawned, GuestsPerDay) + " / " + GuestsPerDay;
    }

    // ---- the table's shadows ----
    /// Every thing on the serve table has its shadow in the style of chapters 1 and 2 (owner, 23 December 2026: "put
    /// shadows under serve table items in chapter 3 ... use that same style for chapter 3 items. everything on table"):
    /// one shadow per thing in its own shape, (20,16,24) at 60 %, cast to the lower left, a crisp edge
    /// (Docs/art-style.md). A shadow picture is its thing's own canvas, grown by a pad at the left or the bottom
    /// (Store/cchapter_2026-12-23_round10/shadows: notes.md, out/pads.json). The plate and the deco jar carry theirs
    /// painted in. Made once when the table is built; a thing that is lifted or tips leaves its shadow on the table.
    /// The next receipt shows over this place (the cafe's own units, as the customers and their bubbles are placed) and,
    /// after a short stay, flies to the hen (owner, 23 December 2026 night: "the receipt card should be on top of the
    /// person, if table then show it above the table person, right now all the receipt cards are kind of in the middle,
    /// also make the receipt card show up, stay for just a bit and fly to chicken").
    private const float SeatReceipt = 345f;   // over a seat's place: the receipt's foot, just over a seated grown-up's head
    private void ReceiptOver(Vector2 at)
    {
        if (bubbleLayer == null) return;
        var canvas = bubbleLayer.GetComponentInParent<Canvas>(); var top = canvas != null ? canvas.rootCanvas : null;
        var cam = top != null && top.renderMode != RenderMode.ScreenSpaceOverlay ? top.worldCamera : null;
        at.x = Mathf.Clamp(at.x, -330f, 330f);   // the whole receipt on the screen
        SimpleScorePopup.NextAtScreen = RectTransformUtility.WorldToScreenPoint(cam, bubbleLayer.TransformPoint(at)); SimpleScorePopup.NextExact = true;
        var main = Camera.main; SimpleScorePopup.NextFlyToScreen = henBody != null && main != null ? (Vector2)main.WorldToScreenPoint(henBody.bounds.center) : (Vector2?)null;
    }

    private void ShadeTable()
    {
        Image first = null;
        for (var i = 0; i < trayRt.Length; i++)   // all the trays' shadows under all the trays
        {
            var t = trayRt[i] != null ? trayRt[i].GetComponent<Image>() : null; if (t == null) continue;
            first = first ?? t; Shade(t, "tray_sh", 8f, 0f, first);
        }
        var bd = boardRt != null ? boardRt.GetComponent<Image>() : null;
        if (bd != null) Shade(bd, bd.sprite == P("board_big") ? "board_big_sh" : "board_sh", 0f, 0f, bd);
        Shade(cartonImg, "table_carton_sh", 17f, 0f, cartonImg); Shade(milkImg, "milk_sh", 0f, 0f, cartonImg);   // both on the cloth, under the carton and the bottle
        if (cocoaTray != null && cocoaTray.sprite != null) { var two = cocoaTray.sprite == P("cocoa_tray2"); Shade(cocoaTray, two ? "cocoa_tray2_sh" : "cocoa_tray_sh", two ? 7f : 4f, 0f, cocoaTray); }
        Shade(cocoaImg, "cocoabag_sh", 8f, 0f, cocoaImg);
        for (var m = 0; m < 2; m++) Shade(mugImg[m], "mug_sh", 0f, 11f, cocoaImg);   // on the tray, under the bag and the mugs
        var bin = toolRt[ToolTrash] != null ? toolRt[ToolTrash].GetComponent<Image>() : null;
        if (bin != null && bin.sprite == P("trashbin")) Shade(bin, "trashbin_sh", 0f, 0f, bin);
    }
    /// One shadow: `picture` drawn at its thing's own scale, the thing's canvas inside it lying on the thing's drawn
    /// picture (the fitted one where the Image keeps its aspect), just under `under` in the drawing order.
    private void Shade(Image item, string picture, float padLeft, float padBottom, Image under)
    {
        var sp = P(picture); if (sp == null || item == null || item.sprite == null || under == null || !item.gameObject.activeSelf) return;
        var rt = item.rectTransform; var box = rt.rect; var size = box.size; var pic = item.sprite.rect;
        if (item.preserveAspect) { var k = Mathf.Min(size.x / pic.width, size.y / pic.height); size = new Vector2(pic.width * k, pic.height * k); }
        var corner = new Vector2(box.x + (box.width - size.x) * rt.pivot.x, box.y + (box.height - size.y) * rt.pivot.y);   // the fitted picture sits at the pivot's side
        var ux = size.x / pic.width; var uy = size.y / pic.height;                                                       // screen units per picture pixel (the trays are drawn stretched)
        var sh = Img(item.name + "Shadow", (RectTransform)rt.parent, sp, Vector2.zero, new Vector2(size.x + padLeft * ux, size.y + padBottom * uy));
        sh.preserveAspect = false; sh.raycastTarget = false;
        sh.rectTransform.localPosition = (Vector3)((Vector2)rt.localPosition + corner + size * 0.5f + new Vector2(-padLeft * ux * 0.5f, -padBottom * uy * 0.5f));
        sh.rectTransform.SetSiblingIndex(under.rectTransform.GetSiblingIndex());
    }

    // ---- cookies: trays, the decorating board, the plate ----
    /// One batch out of an oven: BatchSize cookies shared over the open shapes (2 shapes 2+2, 3 shapes 2+1+1 with the
    /// double turning, 4 shapes one each); a tray stacks up to TrayCap.
    private void Deliver()
    {
        var batch = CookieShop.Batch; var each = batch / shapesOpen; var rest = batch % shapesOpen;   // the big baking sheet: six
        for (var k = 0; k < shapesOpen; k++) tray[k] = Mathf.Min(TrayCap, tray[k] + each + ((k + shapesOpen - bakes % shapesOpen) % shapesOpen < rest ? 1 : 0));
        bakes++;
        for (var k = 0; k < shapesOpen; k++) DrawTray(k);
    }

    /// Where the cookies lie on a tray (owner, 21 December 2026: "the tray can be slightly larger so that the cookie is
    /// not stacked on each other ... two cookie on a bottom and a few on top of it, kind of like how we lay out the
    /// ... cookies on a plate"): two side by side, one in front over them, then a second layer of three on top.
    /// On the tray's floor only (owner, 23 December 2026 afternoon: "the cookie tray has a depth and a bottom, make sure the
    /// cookie only sit on the bottom"): the floor of the 220 x 146 tray is 134 units wide at the far wall, 161 at the near
    /// one and 72 deep, its middle 1 above the picture's; a cookie shows 70 x 70, so two lie side by side and the others on them
    private static readonly Vector2[] TrayPlace = { new Vector2(-38f, 1f), new Vector2(38f, 1f), new Vector2(0f, -1f), new Vector2(-22f, 4f), new Vector2(22f, 4f), new Vector2(0f, 5f) };

    private void DrawTray(int i)
    {
        var t = trayRt[i]; if (t == null) return;
        for (var c = t.childCount - 1; c >= 0; c--) Destroy(t.GetChild(c).gameObject);
        var big = CookieShop.PlateOn ? 1f : t.sizeDelta.x / 220f;   // the cookies of the 214 wide tray, whatever the tray's size (23 December 2026 afternoon)
        if (tray[i] == 0) { var ghost = CookieView(t, new Cookie { shape = i }, false, 92f * big, new Vector2(0f, 1f) * big); ghost.gameObject.AddComponent<CanvasGroup>().alpha = 0.25f; }
        for (var k = 0; k < tray[i]; k++) CookieView(t, new Cookie { shape = i }, false, 92f * big, TrayPlace[Mathf.Min(k, TrayPlace.Length - 1)] * big);
        // no count on the tray: the cookies on it show it (owner, 22 December 2026)
    }

    public void TapTray(int i)
    {
        if (!running || i >= shapesOpen) return;
        var slot = board[0] == null ? 0 : CookieShop.BoardSlots > 1 && board[1] == null ? 1 : -1;
        if (slot < 0 || tray[i] <= 0) { Nope(trayRt[i]); return; }
        tray[i]--; DrawTray(i);
        var c = new Cookie { shape = i }; board[slot] = c; var s = slot;
        c.view = CookieView(boardRt, c, false, CookieShop.BoardSlots > 1 ? 150f : 184f, CookieShop.BoardSlots > 1 ? BoardSlot[slot] : new Vector2(0f, 24f)); Tap(c.view.gameObject.AddComponent<Image>(), () => TapBoard(s), true);
        StartCoroutine(Pop(c.view)); Sfx("Chapter3/sfx/cookie_down", "Audio/pop");
    }

    private void MakeTool(int t, Sprite sprite, Vector2 pos, Vector2 size)
    {
        var img = Img("Tool" + t, tableLayer, sprite, pos, size); toolRt[t] = img.rectTransform; toolHome[t] = pos; Tap(img, () => TapTool(t));
    }
    public void TapTool(int t) { if (!running || (t < Creams && !CreamOn(t))) return; if (milkHeld) { milkHeld = false; ShowMilk(); } tool = tool == t ? -1 : t; ShowTool(); Sfx("UI/button_crunch_tap"); }
    private void ShowTool()
    {
        for (var t = 0; t < toolRt.Length; t++) if (toolRt[t] != null) { toolRt[t].anchoredPosition = toolHome[t] + (t == tool ? new Vector2(0f, 46f) : Vector2.zero); toolRt[t].localScale = Vector3.one * (t == tool ? 1.18f : 1f); }
    }

    public void TapBoard(int s)
    {
        if (!running) return; var c = board[s]; if (c == null) return;
        if (tool == ToolTrash) { FinishAnim(c); board[s] = null; Destroy(c.view.gameObject); tool = -1; trashed++; ShowTool(); Sfx("Chapter3/sfx/trash", "Audio/paper_flip"); return; }
        var done = Finished(c);
        // a finished cookie somebody waits for is served, also with a cream still in hand (it stays in hand after its last cookie,
        // and went onto the finished one, which then fitted no order); unless that cream leads to another open cookie (29 December 2026)
        var serve = done >= 0 && !tutHold && !UsePlate && tool >= 0 && !Leads(c, tool) && Wanted(i => i.kind == 0 && i.design == done, out _) != null;
        if (tool < 0 || serve || !CanAdd(c, tool))
        {
            // nothing in hand that this cookie can take
            if (done >= 0 && !UsePlate)
            {
                // a finished design goes straight to the customer who ordered exactly this one
                Guest g; var item = Wanted(i => i.kind == 0 && i.design == done, out g);
                if (item != null) { FinishAnim(c); board[s] = null; StartCoroutine(FlyAway(c.view, g)); Serve(g, item); return; }
            }
            if (done < 0 && tool >= 0) { Nope(c.view); return; }   // a cream this cookie cannot take
            // otherwise it rests on the holding plate, at any stage: plain, part made, or finished with nobody asking
            // for it (owner, 23 December 2026: "i want the cookie can be put in serve plate at any state and bring back
            // to deco plate"); a tap on the plate brings it back (TapPlate)
            ToPlate(s); return;
        }
        // any cream or the sprinkles, once each, in any order (23 December 2026: a wrong cookie goes in the trash can)
        if (tool < 0 || tool == ToolTrash || !CanAdd(c, tool)) { Nope(c.view); return; }
        var step = tool == ToolJar ? 2 : c.steps.Length == 0 ? 0 : 1;
        c.prev = c.steps; c.prevPrefer = c.prefer; c.steps += StepOf(tool); c.prefer = Prefer(c);
        // the cookie has its cream or sprinkles from this moment (the play never waits); what the player sees is the bag
        // or the jar doing it. A step still showing is finished at once.
        FinishAnim(c); Paint(c.view, c, false); c.anim = StartCoroutine(Decorate(c, step, tool));
    }

    /// How long the bag (first cream, second cream) or the jar works on a cookie, in seconds.
    public static float FloodSeconds = 0.75f, PipeSeconds = 0.6f, SprinkleSeconds = 0.75f, ToolFlySeconds = 0.2f;
    private static readonly Color[] SprinkleColor = { new Color(0.96f, 0.45f, 0.55f), new Color(0.99f, 0.82f, 0.30f), new Color(0.45f, 0.78f, 0.90f), new Color(0.55f, 0.82f, 0.52f), new Color(1f, 1f, 1f), new Color(0.75f, 0.55f, 0.85f) };

    /// The decorating, live (owner, 20 December 2026: "I want the cream tube or the deco jar actually shows up above the
    /// cookie and doing things on the cookie, so it looks like we are actually making the cookie real time"). The icing
    /// bag leaves its stand, comes over the cookie and works across it from left to right while the cream appears under
    /// its tip (first cream: wide waves; second cream: a quicker, flatter line); the jar turns over above the cookie and
    /// shakes while sprinkles fall and settle. Then the tool goes home. step: 0 first cream, 1 second cream, 2 sprinkles.
    private IEnumerator Decorate(Cookie c, int step, int t)
    {
        var view = c.view; view.Find("base").GetComponent<Image>().sprite = Stage(c.shape, c.prev, c.prevPrefer);
        var part = view.Find("top").GetComponent<Image>(); part.enabled = true; part.sprite = Stage(c.shape, c.steps, c.prefer);
        if (step < 2) { part.type = Image.Type.Filled; part.fillMethod = Image.FillMethod.Horizontal; part.fillOrigin = (int)Image.OriginHorizontal.Left; part.fillAmount = 0f; }
        else part.color = new Color(1f, 1f, 1f, 0f);
        Vector2 At(Transform tr) => fxLayer.InverseTransformPoint(tr.position);
        var home = toolRt[t]; var homeImg = home.GetComponent<Image>(); var bag = t < Creams;
        var from = At(home) + (bag ? new Vector2(0f, -0.40f * home.sizeDelta.y * home.localScale.y) : Vector2.zero);
        var box = new GameObject("Decorating", typeof(RectTransform)); var boxRt = (RectTransform)box.transform; boxRt.SetParent(fxLayer, false);
        boxRt.anchorMin = Vector2.zero; boxRt.anchorMax = Vector2.one; boxRt.offsetMin = boxRt.offsetMax = Vector2.zero; c.animFx = box; c.animTool = t;
        var fly = Img("Tool", boxRt, bag ? P(BagNames[t] + "_use") : homeImg.sprite, from, bag ? new Vector2(104f, 236f) : home.sizeDelta); fly.raycastTarget = false;
        var rt = fly.rectTransform; rt.pivot = bag ? new Vector2(0.5f, 0.02f) : new Vector2(0.5f, 0.5f);   // a bag is held by its tip's place
        // the stand stays in the cabinet; the jar's place is empty while it is away
        if (bag) homeImg.sprite = P("bag_white_stand"); else homeImg.color = new Color(1f, 1f, 1f, 0f);
        home.anchoredPosition = toolHome[t]; home.localScale = Vector3.one;

        var ctr = At(view); var w = view.rect.width; var h = view.rect.height;
        var lean = bag ? -16f : 150f; var seconds = step == 0 ? FloodSeconds : step == 1 ? PipeSeconds : SprinkleSeconds;
        Vector2 Spot(float k)
        {
            if (step == 0) return ctr + new Vector2(Mathf.Lerp(-0.42f, 0.42f, k) * w, (0.06f + 0.20f * Mathf.Sin(k * Mathf.PI * 7f)) * h);
            if (step == 1) return ctr + new Vector2(Mathf.Lerp(-0.40f, 0.40f, k) * w, (0.06f + 0.10f * Mathf.Sin(k * Mathf.PI * 4f)) * h);
            return ctr + new Vector2(0.16f * w * Mathf.Sin(k * Mathf.PI * 2f), 0.95f * h + 16f * Mathf.Sin(k * Mathf.PI * 9f));
        }
        // over to the cookie
        var start = Spot(0f);
        for (var x = 0f; x < ToolFlySeconds; x += Time.deltaTime)
        {
            var k = Mathf.SmoothStep(0f, 1f, x / ToolFlySeconds); rt.anchoredPosition = Vector2.Lerp(from, start, k) + new Vector2(0f, 60f * Mathf.Sin(k * Mathf.PI)); rt.localEulerAngles = new Vector3(0f, 0f, lean * k); yield return null;
        }
        rt.localEulerAngles = new Vector3(0f, 0f, lean);
        Sfx(step < 2 ? "Chapter3/sfx/squeeze" : "Chapter3/sfx/sprinkle", step < 2 ? "Audio/pop" : "Cookies/crunch_1");
        // at work
        var next = 0f;
        for (var x = 0f; x < seconds; x += Time.deltaTime)
        {
            var k = x / seconds; rt.anchoredPosition = Spot(k);
            if (step < 2)
            {
                var squeeze = 0.05f * Mathf.Sin(x * 34f); rt.localScale = new Vector3(1f + squeeze, 1f - squeeze, 1f);
                part.fillAmount = Mathf.Clamp01(0.5f + (rt.anchoredPosition.x - ctr.x) / w + 0.03f);
            }
            else
            {
                part.color = new Color(1f, 1f, 1f, Mathf.Clamp01(k * 1.15f));
                if (x >= next)
                {
                    next = x + 0.028f;
                    var bit = Img("Bit", boxRt, null, Vector2.zero, new Vector2(11f, 5f)); bit.raycastTarget = false; bit.color = SprinkleColor[Random.Range(0, SprinkleColor.Length)];
                    bit.rectTransform.localEulerAngles = new Vector3(0f, 0f, Random.Range(0f, 180f));
                    var mouth = rt.anchoredPosition + new Vector2(Random.Range(-18f, 18f), -0.36f * rt.sizeDelta.y);
                    var land = ctr + new Vector2(Random.Range(-0.30f, 0.30f) * w, Random.Range(-0.12f, 0.24f) * h);
                    StartCoroutine(Fall(bit.rectTransform, mouth, land, 0.24f));
                }
            }
            yield return null;
        }
        part.type = Image.Type.Simple; part.fillAmount = 1f; if (step == 2) part.color = Color.white; rt.localScale = Vector3.one;
        StartCoroutine(Pop(view));
        // home again
        var last = rt.anchoredPosition;
        for (var x = 0f; x < ToolFlySeconds; x += Time.deltaTime)
        {
            var k = Mathf.SmoothStep(0f, 1f, x / ToolFlySeconds); rt.anchoredPosition = Vector2.Lerp(last, from, k) + new Vector2(0f, 60f * Mathf.Sin(k * Mathf.PI)); rt.localEulerAngles = new Vector3(0f, 0f, lean * (1f - k)); yield return null;
        }
        c.anim = null; FinishAnim(c);
    }
    private static IEnumerator Fall(RectTransform rt, Vector2 from, Vector2 to, float seconds)
    {
        for (var x = 0f; x < seconds; x += Time.deltaTime) { if (rt == null) yield break; var k = x / seconds; rt.anchoredPosition = Vector2.Lerp(from, to, k * k); yield return null; }
        if (rt != null) Destroy(rt.gameObject);
    }
    /// Ends a cookie's decorating show at once: the tool is back in the cabinet and the cookie shows what it has.
    private void FinishAnim(Cookie c)
    {
        if (c.anim != null) StopCoroutine(c.anim); c.anim = null;
        if (c.animFx != null) Destroy(c.animFx); c.animFx = null;
        if (c.animTool >= 0 && toolRt[c.animTool] != null)
        {
            var img = toolRt[c.animTool].GetComponent<Image>(); img.color = Color.white; if (c.animTool < Creams) img.sprite = P(BagNames[c.animTool]);
            c.animTool = -1; ShowTool();
        }
        if (c.view != null) { Paint(c.view, c, false); c.view.localScale = Vector3.one; }
    }

    /// The board's cookie in place s goes to a free place on the holding plate (a shake when the plate is full).
    private void ToPlate(int s)
    {
        var c = board[s]; if (c == null) return;
        var p = CookieShop.PlateOn ? System.Array.IndexOf(plate, null) : -1; if (p < 0) { Nope(c.view); return; }
        FinishAnim(c); board[s] = null; plate[p] = c; Destroy(c.view.gameObject); var at = p;
        c.view = CookieView(plateRt, c, false, 100f, PlateSlot[p]); Tap(c.view.gameObject.AddComponent<Image>(), () => TapPlate(at), true);
        StartCoroutine(Pop(c.view)); Sfx("IceCream/serve_clink");
    }
    /// A tap on the holding plate itself: the cookie on the decorating tray goes there, whatever is in the hand (the
    /// first one, when the big tray holds two). So a cookie can be set aside while a cream is still held.
    public void TapPlateSpot()
    {
        if (!running || tool == ToolTrash) return;
        var s = board[0] != null ? 0 : board[1] != null ? 1 : -1; if (s >= 0) ToPlate(s);
    }

    public void TapPlate(int p)
    {
        if (!running) return; var c = plate[p]; if (c == null) return;
        if (tool == ToolTrash) { plate[p] = null; Destroy(c.view.gameObject); tool = -1; trashed++; ShowTool(); Sfx("Chapter3/sfx/trash", "Audio/paper_flip"); return; }
        var dn = Finished(c); Guest g; var item = dn >= 0 ? Wanted(i => i.kind == 0 && i.design == dn, out g) : null; g = item != null ? GuestOf(item) : null;
        if (item != null) { plate[p] = null; StartCoroutine(FlyAway(c.view, g)); Serve(g, item); return; }
        // nobody ordered this one, or it is not finished: back to the decorating tray, when a place is free there
        // (owner, 23 December 2026; it only waited on the plate before)
        var slot = board[0] == null ? 0 : CookieShop.BoardSlots > 1 && board[1] == null ? 1 : -1;
        if (slot < 0) { Nope(c.view); return; }
        plate[p] = null; board[slot] = c; Destroy(c.view.gameObject); var s = slot;
        c.view = CookieView(boardRt, c, false, CookieShop.BoardSlots > 1 ? 150f : 184f, CookieShop.BoardSlots > 1 ? BoardSlot[slot] : new Vector2(0f, 24f)); Tap(c.view.gameObject.AddComponent<Image>(), () => TapBoard(s), true);
        StartCoroutine(Pop(c.view)); Sfx("Chapter3/sfx/cookie_down", "Audio/pop");
    }

    // ---- drinks ----
    public void TapDrink(int kind)
    {
        if (kind == 2) { if (!running) return; for (var m = 0; m < Mugs; m++) if (mugFull[m]) { TapMug(m); return; } if (cocoaImg != null) Nope(cocoaImg.rectTransform); return; }   // cocoa: the full mug serves (TapMug)
        if (kind == 1)
        {
            // the milk carton (22 December 2026 evening): a tap picks it up (or puts it down), then a tap on the bubble serves
            if (!running) return;
            if (milk <= 0 || !Wanting(1)) { milkHeld = false; ShowMilk(); Nope(milkImg.rectTransform); return; }   // empty (refill it in the kitchen) or nobody wants one
            milkHeld = !milkHeld; if (milkHeld && tool >= 0) { tool = -1; ShowTool(); }
            ShowMilk(); Sfx("UI/button_crunch_tap"); return;
        }
        if (!running) return; var img = kind == 1 ? milkImg : cocoaImg; var left = kind == 1 ? milk : cocoa;
        Guest g; var item = left > 0 ? Wanted(i => i.kind == kind, out g) : null; g = item != null ? GuestOf(item) : null;
        if (item == null) { Nope(img.rectTransform); return; }   // empty (refill it in the kitchen) or nobody wants one
        if (kind == 1) milk--; else cocoa--;
        DrawDrinks(); Serve(g, item);
    }
    /// A tap anywhere on a seat (the customer, the table, the space round them): their drink, or the table cleaned.
    private void TapSeat(int s)
    {
        if (!running) return;
        var g = seats[s];
        if (g != null && g.waiting) { TapBubble(g); return; }
        if (dirty[s] && !cleaning[s]) StartCoroutine(CleanTable(s));
    }

    // ---- the line outside the window ----
    /// The window of the room picture (720 x 1564), a half circle since 23 December 2026 afternoon (owner: "make the shape
    /// of the window to be a arch ... the left and right edge of the window can be directly against the screen"): the glass
    /// is a circle of radius 327 about (360, 656); the middle row of panes from y 424 (glass x 130 to 590 there) to the
    /// bar at 511 (x 67 to 653), upright bars at 214, 353.5 and 495.5, 10.5 to 13 wide. The frame picture laid over the
    /// line hides what stands outside the glass.
    private static readonly float[] BarX = { 214f, 354f, 495.5f }; private const float BarW = 11f, PaneTop = 424f, PaneBottom = 511f, GlassL = 67f, GlassR = 653f;
    private void MakeLine(float hh)
    {
        // anchored on the room picture itself (it is stretched over the screen), so the line and the bars stay on the
        // window whatever the screen; sizes come from the pane's own rect (LineSizes)
        Vector2 N(float x, float y) => new Vector2(x / 720f, 1f - y / 1564f);
        var go = new GameObject("Line", typeof(RectTransform), typeof(RectMask2D)); lineMask = (RectTransform)go.transform; lineMask.SetParent(cafe, false);
        lineMask.anchorMin = N(GlassL, PaneBottom); lineMask.anchorMax = N(GlassR, PaneTop); lineMask.offsetMin = lineMask.offsetMax = Vector2.zero;
        // the whole window frame laid over the line, the day's and the night's (owner, 23 December 2026: "make sure customer
        // outside shows behind the window frames"): window_frame(_night).png, the room's frame and bars alone, stretched over
        // the screen like the room; the night's fades with the night (LineTick, by its name). Without them: the three bars.
        var frameDay = P("window_frame"); var frameNight = P("window_frame_night");
        if (frameDay != null)
        {
            barsDay = Full("Frame", cafe, frameDay);
            if (frameNight != null) { barsNight = Full("BarNight", cafe, frameNight); barsNight.color = new Color(1f, 1f, 1f, 0f); }
            return;
        }
        // the three upright bars painted again over the line, the day's and the night's (the night's fades with the night)
        foreach (var night in new[] { false, true })
        {
            var tex = Resources.Load<Texture2D>(night ? "Chapter3/proto/room_night" : "Chapter3/proto/room"); if (tex == null) continue;
            var fx = tex.width / 720f; var fy = tex.height / 1564f;
            foreach (var bx in BarX)
            {
                var sp = Sprite.Create(tex, new Rect((bx - 1f) * fx, tex.height - PaneBottom * fy, (BarW + 2f) * fx, (PaneBottom - PaneTop) * fy), new Vector2(0.5f, 0.5f), 100f);
                var bar = Img(night ? "BarNight" : "Bar", cafe, sp, Vector2.zero, Vector2.zero); bar.preserveAspect = false; bar.raycastTarget = false;
                var rt = bar.rectTransform; rt.anchorMin = N(bx - 1f, PaneBottom); rt.anchorMax = N(bx + BarW + 1f, PaneTop); rt.offsetMin = rt.offsetMax = Vector2.zero;
                if (night) { bar.color = new Color(1f, 1f, 1f, 0f); barsNight = barsNight ?? bar; }
            }
        }
    }
    /// The line's measures from the pane's live rect (room pixels to the line's own units).
    private void LineSizes()
    {
        Canvas.ForceUpdateCanvases(); var r = lineMask.rect; lineW = r.width;
        lineSx = r.width / (GlassR - GlassL); lineSy = r.height / (PaneBottom - PaneTop);
    }
    private float lineSx = 1f, lineSy = 1f;
    /// Whole figures on the snow, the line slanting up and away from the door at the right, the nearer ones bigger (owner,
    /// 23 December 2026: "I wanted to show their full body and let the line to be a little tilted ... getting closer towards
    /// the door, so it looks like they are forming a line outside of the cabin. The closer customer looks slightly bigger"):
    /// the front one's feet just above the window bar (room 585, 505; 78 room pixels tall), the last one shown up the
    /// slope on the left (190, 468; 46 tall). The front one stands at 574 (was 585) so the head clears the arch.
    private const float LineFrontX = 574f, LineBackX = 190f, LineFrontFoot = 505f, LineBackFoot = 468f, LineFrontH = 78f, LineBackH = 46f;   // the tallest whole figure the lower pane holds (87 room pixels; the mask cuts at the pane top)
    private Vector2 LineRoom(float x, float y) => new Vector2((x - (GlassL + GlassR) * 0.5f) * lineSx, ((PaneTop + PaneBottom) * 0.5f - y) * lineSy);
    private float LineT(int k) => k / (float)(LineShown - 1);
    private Vector2 LineSize(Image img, int k)
    {
        var h = Mathf.Min(Mathf.LerpUnclamped(LineFrontH, LineBackH, LineT(k)), 84f) * lineSy; var f = img != null ? img.sprite : null;
        return new Vector2(f != null ? h * f.rect.width / f.rect.height : h * 0.45f, h);
    }
    /// The day's line: about as many customers as a day can bring (the three-star count and a few more in a no-waiting
    /// day), each a little apart; the first one walks in next (Spawn).
    private void FillLine()
    {
        if (lineMask == null) return;
        foreach (var i in lineImg) if (i != null) Destroy(i.gameObject); lineImg.Clear(); lineWho.Clear(); lineGone = false;
        LineSizes();
        var n = NoPatience ? GuestsPerDay + 3 : GuestsPerDay;
        for (var k = 0; k < n; k++) { var w = Who[Random.Range(0, Who.Length)]; if (k > 0 && w == lineWho[k - 1]) w = Who[(System.Array.IndexOf(Who, w) + 1) % Who.Length]; lineWho.Add(w); }
        for (var k = 0; k < Mathf.Min(LineShown, lineWho.Count); k++) lineImg.Add(LineFigure(lineWho[k], k));
    }
    private const int LineShown = 5;
    private Vector2 LinePlace(int k) => LineRoom(Mathf.LerpUnclamped(LineFrontX, LineBackX, LineT(k)), Mathf.LerpUnclamped(LineFrontFoot, LineBackFoot, LineT(k)));
    private Image LineFigure(string who, int k)
    {
        var img = Img("InLine", lineMask, Face(who, false), LinePlace(k), Vector2.one); img.raycastTarget = false; img.preserveAspect = true;
        img.rectTransform.pivot = new Vector2(0.5f, 0f); img.rectTransform.sizeDelta = LineSize(img, k); img.rectTransform.anchoredPosition = LinePlace(k);
        img.rectTransform.SetAsFirstSibling();   // the further back, the further behind
        return img;
    }
    /// The first in line goes in (to the door at the right); everyone steps forward; one more comes into view at the back.
    private string NextInLine()
    {
        if (lineWho.Count == 0) return null;
        var who = lineWho[0]; lineWho.RemoveAt(0);
        if (lineImg.Count > 0) { var front = lineImg[0]; lineImg.RemoveAt(0); if (front != null) StartCoroutine(LineWalk(front.rectTransform, LinePlace(-2), LineSize(front, -2), true)); }
        if (lineWho.Count > lineImg.Count) { var back = LineFigure(lineWho[lineImg.Count], LineShown); lineImg.Add(back); }
        for (var k = 0; k < lineImg.Count; k++) if (lineImg[k] != null) StartCoroutine(LineWalk(lineImg[k].rectTransform, LinePlace(k), LineSize(lineImg[k], k), false));
        return who;
    }
    private IEnumerator LineWalk(RectTransform rt, Vector2 to, Vector2 toSize, bool gone)
    {
        yield return new WaitForSeconds(Random.Range(0f, 0.25f));
        var from = rt != null ? rt.anchoredPosition : to; var fromSize = rt != null ? rt.sizeDelta : toSize; const float sec = 1.4f;
        for (var t = 0f; t < sec; t += Time.deltaTime)
        {
            if (rt == null) yield break;
            var k = t / sec; var e = k * k * (3f - 2f * k); rt.sizeDelta = Vector2.Lerp(fromSize, toSize, e);   // a step nearer is a little bigger
            rt.anchoredPosition = Vector2.Lerp(from, to, e) + new Vector2(0f, 2.5f * lineSy * Mathf.Abs(Mathf.Sin(t * 9f)));   // a little bob as they walk
            yield return null;
        }
        if (rt == null) yield break;
        rt.anchoredPosition = to; rt.sizeDelta = toSize; if (gone) Destroy(rt.gameObject);
    }
    /// Each frame: the line darkens with the night, and leaves when the day's time is up.
    private void LineTick()
    {
        var na = roomNightImg != null ? roomNightImg.color.a : 0f;
        if (lineMask != null && Mathf.Abs(lineMask.rect.width - lineW) > 1f)   // the screen changed size: measure again, everyone to their place
        {
            LineSizes();
            for (var k = 0; k < lineImg.Count; k++)
            {
                if (lineImg[k] == null) continue; var rt = lineImg[k].rectTransform;
                rt.sizeDelta = LineSize(lineImg[k], k); rt.anchoredPosition = LinePlace(k);
            }
        }
        if (barsNight != null) foreach (Transform c in cafe) if (c.name == "BarNight") c.GetComponent<Image>().color = new Color(1f, 1f, 1f, na);
        if (barsDay != null && barsNight != null) barsDay.enabled = na < 0.995f;   // in the full night the night's frame alone: the day's soft edge under it showed as a light line (26 December 2026)
        var tint = Color.Lerp(Color.white, new Color(0.55f, 0.6f, 0.8f), na);
        var over = !lineGone && NoPatience && clock >= DaySeconds - 1f;
        foreach (var i in lineImg) if (i != null) i.color = new Color(tint.r, tint.g, tint.b, over ? 0f : i.color.a);
        if (over) { lineGone = true; foreach (var i in lineImg) if (i != null) Destroy(i.gameObject); lineImg.Clear(); lineWho.Clear(); }
    }

    /// Somebody waits for a drink of this kind.
    private bool Wanting(int kind) { foreach (var g in new[] { standing, seats[0], seats[1] }) if (g != null && g.waiting && g.order.Exists(i => i.kind == kind && !i.served)) return true; return false; }
    /// The carton lifted while it is in hand.
    private void ShowMilk()
    {
        if (milkImg == null) return; var rt = milkImg.rectTransform;
        rt.localScale = Vector3.one * (milkHeld ? 1.15f : 1f); rt.localRotation = Quaternion.Euler(0f, 0f, milkHeld ? -12f : 0f);
    }
    /// A tap on a customer's bubble: with the milk in hand, their milk is poured; with a full mug, their cocoa.
    private void TapBubble(Guest g)
    {
        if (!running || g == null || !g.waiting) return;
        if (milkHeld)
        {
            var it = g.order.Find(i => i.kind == 1 && !i.served);
            milkHeld = false; ShowMilk();
            if (it == null || milk <= 0) { Nope(g.bubble); return; }
            milk--; DrawDrinks();
            var cup = Img("MilkServed", bubbleLayer, P("table_milk") ?? P("cup_milk"), milkImg.rectTransform.anchoredPosition, new Vector2(64f, 84f)); cup.raycastTarget = false;
            StartCoroutine(FlyAway(cup.rectTransform, g));
            Serve(g, it); return;
        }
        if (g.order.Exists(i => i.kind == 2 && !i.served)) for (var m = 0; m < Mugs; m++) if (mugFull[m]) { TapMug(m); return; }
        if (g.order.Exists(i => i.kind == 1 && !i.served) && milkImg != null) StartCoroutine(Shake(milkImg.rectTransform));   // the carton first
    }
    public void TapBig(int kind) { if (!running) return; bigTaps++; if (kind == 1) milk = CookieShop.MilkServes; else cocoa = CookieShop.Serves; DrawDrinks(); if (kind == 1 || !BeansSound()) Sfx("Chapter3/sfx/pour", "Audio/pop"); }
    /// The kitchen's cocoa bag sounds as its coffee bags do (owner, 25 December 2026: "just use the same sound effect when we
    /// click on the coffee bag"): the clip set on the coffee bags in the kitchen, which are hidden on a chapter 3 day
    private static bool BeansSound()
    {
        var bags = FindObjectOfType<CoffeeInKitchen>(true); if (bags == null || bags.refillSound == null || AudioManager.Instance == null) return false;
        AudioManager.Instance.PlaySFX(bags.refillSound); return true;
    }
    private static int Level4(int left, int full) => left <= 0 ? 0 : Mathf.Clamp(Mathf.CeilToInt(left * 4f / Mathf.Max(1, full)), 1, 4);
    private void DrawDrinks()
    {
        var per = CookieShop.Serves;   // with two bottles the back one empties first
        // each bottle's level, a share of a full bottle (23 December 2026: with the second bottle, the front one showed a share of both)
        var front = milk2Img != null ? Mathf.Min(milk, per) : milk; var full = milk2Img != null ? per : CookieShop.MilkServes;
        milkImg.sprite = P("milk_" + Level4(front, full)); milkImg.color = Color.white;
        if (milk2Img != null) milk2Img.sprite = P("milk_" + Level4(milk - per, per)); milkTxt.text = milk.ToString(); cocoaTxt.text = cocoa.ToString();
        // the bag slumps as it empties and greys when nothing is left (the jar's powder level before 23 December 2026)
        cocoaImg.rectTransform.localScale = new Vector3(1f, cocoa <= 0 ? 0.74f : 0.86f + 0.14f * cocoa / Mathf.Max(1, CookieShop.Serves), 1f); cocoaImg.color = cocoa <= 0 ? new Color(0.78f, 0.78f, 0.78f) : Color.white;
        for (var m = 0; m < 2; m++) if (mugImg[m] != null) mugImg[m].sprite = P(mugFull[m] ? "mug_full" : mugStir[m] ? "mug_mix" : "mug_empty");
    }

    // ---- hot cocoa: the powder jar and the red mugs ----
    /// Making a cocoa takes about three seconds, like the coffee machine's cup: the bag tips over the mug and pours its
    /// powder (CocoaPourSeconds), then the spoon stirs (CocoaStirSeconds)
    public static float CocoaPourSeconds = 1.1f, CocoaStirSeconds = 1.9f;
    private const float CocoaBagW = 140f, CocoaBagH = 152f;   // a little smaller than the kitchen's bag (196 x 212)
    private bool pouring; private Image cocoaTray;
    private int Mugs => CookieShop.Owned(CookieShop.Mug) ? 2 : 1;
    /// The cocoa station: the bag, the mugs and their tray are one object. A full mug that somebody ordered is served;
    /// else a cocoa is made in an empty mug (m: the mug tapped, -1 the bag or the tray).
    public void TapCocoa(int m)
    {
        if (!running || !CocoaOn) return;
        if (m >= 0 && m < Mugs && mugFull[m]) { TapMug(m); return; }
        if (m < 0 && Wanting(2)) for (var i = 0; i < Mugs; i++) if (mugFull[i]) { TapMug(i); return; }
        var to = m >= 0 && m < Mugs && !mugFull[m] && !mugStir[m] ? m : -1;
        if (to < 0 && m < 0) for (var i = 0; i < Mugs; i++) if (mugImg[i] != null && !mugFull[i] && !mugStir[i]) { to = i; break; }
        if (to < 0)
        {
            for (var i = 0; i < Mugs; i++) if (mugStir[i]) return;   // being made: wait for it
            for (var i = 0; i < Mugs; i++) if (mugFull[i]) { TapMug(i); return; }   // made, and nobody wants one: the mug says no
            return;
        }
        if (pouring) return;   // the bag is over the other mug
        if (cocoa <= 0) { Nope(cocoaImg.rectTransform); return; }   // the bag is empty: the big bag in the kitchen fills it
        cocoa--; mugStir[to] = true; DrawDrinks(); StartCoroutine(MakeCocoa(to));
    }
    public void TapCocoaJar() => TapCocoa(-1);   // the name the test scripts know
    private IEnumerator MakeCocoa(int m)
    {
        var bag = cocoaImg != null ? cocoaImg.rectTransform : null; var mug = mugImg[m] != null ? mugImg[m].rectTransform : null;
        if (bag != null && mug != null)
        {
            // the bag lifts, tips over the mug and the powder falls in
            pouring = true; var home = bag.anchoredPosition; var over = new Vector2(mug.anchoredPosition.x - 124f * cocoaScale, home.y + 44f * cocoaScale); var next = 0f;
            // its shadow on the board while it is in the air (owner, 25 December 2026: "the cocoa bag is lifted, so the shadow
            // under it is shown and that shadow isn't even complete. It's just a small block"): the standing bag's shadow is
            // only the piece that shows beside it, so it fades as the bag lifts, and the whole shadow of the tipped bag
            // comes, a little lighter and further from the bag the higher it is
            var stood = bag.parent.Find(cocoaImg.name + "Shadow"); var stoodImg = stood != null ? stood.GetComponent<Image>() : null; Image air = null;
            if (stoodImg != null && P("cocoabag_air_sh") != null)
            {
                air = Img("CocoaAirShadow", (RectTransform)bag.parent, P("cocoabag_air_sh"), home, new Vector2(172f, 40f) * cocoaScale); air.raycastTarget = false;
                air.preserveAspect = false; air.transform.SetSiblingIndex(stood.GetSiblingIndex() + 1);
            }
            bag.SetAsLastSibling(); Sfx("Chapter3/sfx/sprinkle");
            for (var t = 0f; t < CocoaPourSeconds; t += Time.deltaTime)
            {
                if (bag == null || mug == null) break;
                var k = t / CocoaPourSeconds; var lift = Mathf.SmoothStep(0f, 1f, k < 0.25f ? k / 0.25f : k > 0.8f ? (1f - k) / 0.2f : 1f);
                bag.anchoredPosition = Vector2.Lerp(home, over, lift); bag.localEulerAngles = new Vector3(0f, 0f, -60f * lift);
                if (air != null)
                {
                    stoodImg.color = new Color(1f, 1f, 1f, 1f - Mathf.Clamp01(lift * 2.5f));
                    air.color = new Color(1f, 1f, 1f, Mathf.Clamp01(lift * 2.5f) * Mathf.Lerp(1f, 0.7f, lift));
                    air.rectTransform.anchoredPosition = home + new Vector2(Mathf.Lerp(-6f, 34f, lift), Mathf.Lerp(13f, 7f, lift)) * cocoaScale;
                    air.rectTransform.localScale = new Vector3(Mathf.Lerp(0.82f, 1f, lift), 1f, 1f);
                }
                if (lift > 0.9f && t >= next)
                {
                    next = t + 0.045f;
                    var d = Img("Powder", tableLayer, null, mug.anchoredPosition + new Vector2(Random.Range(-14f, 6f), 74f), new Vector2(9f, 9f)); d.color = new Color(0.42f, 0.25f, 0.14f); d.raycastTarget = false;
                    StartCoroutine(PowderFall(d.rectTransform, mug.anchoredPosition.y + 24f));
                }
                yield return null;
            }
            if (bag != null) { bag.anchoredPosition = home; bag.localEulerAngles = Vector3.zero; }
            if (stoodImg != null) stoodImg.color = Color.white;
            if (air != null) Destroy(air.gameObject);
            pouring = false;
        }
        Sfx("Chapter3/sfx/stir", "Chapter3/sfx/pour");
        yield return Stir(m);
    }
    private static IEnumerator PowderFall(RectTransform rt, float toY)
    {
        var y0 = rt.anchoredPosition.y; rt.localEulerAngles = new Vector3(0f, 0f, 45f);
        for (var t = 0f; t < 0.22f; t += Time.deltaTime) { if (rt == null) yield break; var k = t / 0.22f; rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, Mathf.Lerp(y0, toY, k * k)); yield return null; }
        if (rt != null) Destroy(rt.gameObject);
    }
    private IEnumerator Stir(int m)
    {
        var mug = mugImg[m] != null ? mugImg[m].rectTransform : null; RectTransform rt = null;
        if (mug != null) { var sp = Img("Spoon", mug, P("spoon"), Vector2.zero, new Vector2(22f, 85f)); sp.raycastTarget = false; rt = sp.rectTransform; rt.pivot = new Vector2(0.5f, 0.12f); }
        for (var t = 0f; t < CocoaStirSeconds; t += Time.deltaTime)
        {
            var a = t / CocoaStirSeconds * Mathf.PI * 12f;   // six turns round the cocoa's middle (the mug picture's cocoa: 40 % across, a quarter down)
            if (rt != null) { rt.anchoredPosition = new Vector2(-10f + 12f * Mathf.Cos(a), 20f + 4f * Mathf.Sin(a)); rt.localEulerAngles = new Vector3(0f, 0f, 10f * Mathf.Cos(a)); }
            yield return null;
        }
        if (rt != null) Destroy(rt.gameObject);
        mugStir[m] = false; mugFull[m] = true; DrawDrinks();
        if (mug != null) { StartCoroutine(Pop(mug)); Sfx("Audio/pop"); }   // ready: the mug hops
    }
    /// A full mug: to the customer who wants a cocoa (it waits when nobody does); an empty mug stands there again at once.
    public void TapMug(int m)
    {
        if (!running || m < 0 || m >= 2 || mugImg[m] == null) return;
        Guest g; var item = mugFull[m] ? Wanted(i => i.kind == 2, out g) : null; g = item != null ? GuestOf(item) : null;
        if (item == null) { Nope(mugImg[m].rectTransform); return; }   // empty, stirring, or nobody ordered a cocoa
        mugFull[m] = false;
        var mrt = mugImg[m].rectTransform; var cup = Img("CocoaServed", tableLayer, P("mug_full"), mrt.anchoredPosition, mrt.sizeDelta); cup.raycastTarget = false;
        StartCoroutine(FlyAway(cup.rectTransform, g));
        DrawDrinks(); Serve(g, item);
        if (Real && SessionManager.Instance != null) SessionManager.Instance.EarnJournal(SessionManager.JournalCocoa);   // the journal: the first hot cocoa served (23 December 2026)
    }
    private IEnumerator TestBake() { yield return new WaitForSeconds(3f); OvenBatch(); }   // test scripts in the game scene: a bake without opening the kitchen
    public void TapOven(int o) { if (Real) { if (running) StartCoroutine(TestBake()); return; } if (!running || oven[o] > 0f) return; oven[o] = BakeSeconds; ovenImg[o].sprite = P("oven" + o + "_on"); Sfx("UI/button_crunch_go"); }

    // ---- customers ----
    private void Spawn()
    {
        spawned++; spawnTimer = 0f; Hud();
        if (AudioManager.Instance != null) AudioManager.Instance.PlayCustomerWalkIn();   // the game's own walk-in sound
        var who = NextInLine();   // the first one in the line outside (MakeLine), else someone new
        if (who == null) who = Who[Random.Range(0, Who.Length)];   // not someone who is sitting here already
        else if ((seats[0] != null && seats[0].who == who) || (seats[1] != null && seats[1].who == who)) { }   // they wear the same coat as someone sitting: fine
        for (var tries = 0; who == null && tries < 8 && ((seats[0] != null && seats[0].who == who) || (seats[1] != null && seats[1].who == who)); tries++) who = Who[Random.Range(0, Who.Length)];
        var g = new Guest { who = who }; standing = g;
        g.img = Img("Guest", standLayer, Face(g.who, false), new Vector2(900f, StandPos.y), new Vector2(630f, 900f)); g.img.raycastTarget = false;
        var face = g.img.sprite; if (face != null) g.img.rectTransform.sizeDelta = new Vector2(900f * face.rect.width / face.rect.height, 900f);   // every head at the same height, whatever the picture's width
        g.rt = g.img.rectTransform;
        StartCoroutine(Arrive(g));
    }
    private static Sprite Face(string who, bool happy) => Resources.Load<Sprite>("Customers/Winter/" + who + (happy ? "_happy" : "_neutral")) ?? Resources.Load<Sprite>("Customers/" + who + (happy ? "_happy" : "_neutral"));
    /// The seated pictures of 21 December 2026 (Store/characters/seated_2026-12-21): "rest" (hands on the lap) and "bite"
    /// (a hand at the mouth), the original heads at the standing pictures' pixel size; null for someone without one.
    private static Sprite Sit(string who, string pose)
    {
        var key = "sit/" + who + "_" + pose; if (cache.TryGetValue(key, out var s) && s != null) return s;
        var t = Resources.Load<Texture2D>("Customers/Winter/Sit/" + who + "_" + pose); if (t != null) s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), 100f);
        cache[key] = s; return s;
    }
    /// The row of each seated picture where the thighs rest on the seat (seat.json there), counted from the picture's top.
    private static readonly Dictionary<string, float> SitRow = new Dictionary<string, float> { { "Girl", 328f }, { "Boy", 321f }, { "Kid", 311f }, { "Grandma", 320f }, { "Businessman", 342f }, { "Chef", 390f }, { "Yoga", 351f } };
    /// While eating at the seat the hand goes to the mouth at each crunch (the hand is empty: no cookie drawn in it yet).
    public static bool SitBite = true;

    private IEnumerator Arrive(Guest g)
    {
        yield return Move(g.rt, StandPos, 0.8f);
        // the bubble stands on the customer's own head, whoever they are (owner, 23 December 2026 afternoon: "The bubble on
        // standing customers are a little too low, move it up slightly, the bubble height should be relative to customer
        // height"): its foot at the top of what is painted in their picture (the hat's top for the chef)
        Order(g, true, new Vector2(StandPos.x, StandPos.y + g.rt.sizeDelta.y * (0.5f - HeadTop(g.img.sprite)) + BubbleOverHead), CounterBubble);
    }
    /// How far the bubble's foot stands over the top of the standing customer's head, in canvas units.
    public const float BubbleOverHead = 4f;
    /// The empty part at the top of a customer picture, as a share of its height (0.06 to 0.09 in the winter set): from
    /// the sprite's own outline, so it follows whatever picture is shown.
    private static float HeadTop(Sprite s)
    {
        if (s == null) return 0.07f;
        var v = s.vertices; if (v == null || v.Length == 0) return 0.07f;
        var top = float.MinValue; foreach (var p in v) top = Mathf.Max(top, p.y);
        var h = s.rect.height / s.pixelsPerUnit; var picTop = h - s.pivot.y / s.pixelsPerUnit;
        return Mathf.Clamp((picTop - top) / h, 0f, 0.3f);
    }

    // The game's own bubbles (made solid, as in the layout pictures): one thing, two in a column, three in a square.
    // { picture width, height, the inside's left, top, right, bottom }, in the picture's pixels from its top left.
    /// The counter customer's bubble: bigger since 22 December 2026 (owner: the cookies have a lot of detail; only the
    /// middle bubble is big, the seated customers order drinks in small ones). It was 0.9.
    public const float CounterBubble = 1.25f;
    /// The white inside of each bubble picture { left, top, right, bottom } (measured 23 December 2026), for HugBox use.
    private static readonly float[][] HugBox = { new[] { 48f, 46f, 234f, 236f }, new[] { 48f, 46f, 234f, 402f }, new[] { 48f, 46f, 398f, 402f } };
    private static readonly float[][] BubbleBox = { new[] { 282f, 320f, 44f, 40f, 238f, 215f }, new[] { 282f, 484f, 44f, 42f, 238f, 372f }, new[] { 446f, 484f, 48f, 42f, 398f, 372f } };
    private void Order(Guest g, bool first, Vector2 bubbleFoot, float size)
    {
        g.order.Clear();
        if (first && tutDesign >= 0) { g.order.Add(new Item { kind = 0, design = tutDesign, shape = Designs[tutDesign].shape }); tutDesign = -1; tutGuest = g; }   // the tutorial's cookie
        else if (first)
        {
            var cookies = Random.value < DayPlan.TwoCookieShare(DayInChapter) ? 2 : 1;   // two cookies in four orders of ten; more on the chapter's last days (27 December 2026)
            for (var k = 0; k < cookies; k++)
            {
                var it = RandomCookie();   // two cookies of one order are never the same
                for (var tries = 0; tries < 8 && k > 0 && Same(it, g.order[0]); tries++) it = RandomCookie();
                g.order.Add(it);
            }
            if (UsePlate && Random.value < 0.5f) g.order.Add(new Item { kind = RandomDrink() });
        }
        else g.order.Add(new Item { kind = RandomDrink() });   // at the table only drinks (owner, 22 December 2026)
        g.patienceMax = g.patience = first ? StandPatience + PatiencePerExtraItem * (g.order.Count - 1) : SeatPatience; g.since = clock;
        var n = g.order.Count; var box = BubbleBox[n - 1];
        var cols = n == 3 ? 2 : 1; var rows = n == 1 ? 1 : 2;
        // the bubble hugs what is in it (owner, 23 December 2026: "too many empty spaces ... make the bubble hug the content
        // more"): without the waiting bar the items fill the white inside (HugBox) and the bubble shrinks round them, the
        // cookies keeping the size on screen they had
        var oldSide = Mathf.Min((box[4] - box[2]) / cols, (box[5] - box[3] - 18f) / rows) * 0.84f;
        float inL = box[2], inT = box[3], inR = box[4], inB = box[5] - 18f, fill = 0.84f;
        if (NoPatience) { var hb = HugBox[n - 1]; inL = hb[0]; inT = hb[1]; inR = hb[2]; inB = hb[3]; fill = 0.95f; }
        var cw = (inR - inL) / cols; var ch = (inB - inT) / rows; var newSide = Mathf.Min(cw, ch) * fill;
        size *= oldSide / newSide;
        var bw = box[0] * size; var bh = box[1] * size;
        // the counter bubble stays under the wall shelf: an iPad's room is shorter (1920 against an iPhone's 2346) and a
        // two-thing bubble reached over the shelf to the hen (the iPad check of 24 December 2026)
        var ceiling = bubbleCeiling - (first && NoPatience && Snowflakes ? FlakeRoom : 0f);   // room for the snowflakes over it
        if (first && ceiling > bubbleFoot.y + 100f && bubbleFoot.y + bh > ceiling) { var fit = Mathf.Max(0.68f, (ceiling - bubbleFoot.y) / bh); size *= fit; bw *= fit; bh *= fit; }
        var b = Img("Bubble", bubbleLayer, P("bubble" + n), bubbleFoot + new Vector2(0f, bh * 0.5f), new Vector2(bw, bh)); b.preserveAspect = false; b.raycastTarget = false; g.bubble = b.rectTransform;
        if (g.order.Exists(i => i.kind != 0)) Tap(b, () => TapBubble(g));   // drinks are served on the bubble (TapBubble)
        var side = newSide * size;
        for (var k = 0; k < n; k++)
        {
            var it = g.order[k]; var at = new Vector2((inL + (k % cols + 0.5f) * cw - box[0] * 0.5f) * size, (box[1] * 0.5f - inT - (k / cols + 0.5f) * ch) * size);
            if (it.kind == 0) it.view = CookieView(g.bubble, new Cookie { shape = it.shape, steps = Designs[it.design].steps }, true, side, at);
            else { var cup = Img("Cup", g.bubble, P(it.kind == 1 ? "cup_milk" : "mug_full"), at, new Vector2(side, side * 0.9f)); cup.raycastTarget = false; it.view = cup.rectTransform; }
        }
        var back = Img("BarBack", g.bubble, null, new Vector2((box[2] + box[4] - box[0]) * 0.5f * size, (box[1] * 0.5f - box[5] + 6f) * size), new Vector2((box[4] - box[2] - 30f) * size, 12f)); back.color = new Color(0.82f, 0.78f, 0.74f); back.raycastTarget = false;
        var bar = Img("Bar", back.rectTransform, null, Vector2.zero, Vector2.zero); bar.raycastTarget = false; g.bar = bar.rectTransform;
        g.bar.anchorMin = Vector2.zero; g.bar.anchorMax = Vector2.one; g.bar.offsetMin = g.bar.offsetMax = Vector2.zero; g.bar.pivot = new Vector2(0f, 0.5f);
        if (NoPatience) back.gameObject.SetActive(false);   // no waiting bar
        g.back = 0f; g.flakes = null; if (first && NoPatience && Snowflakes) MakeFlakes(g, bh, size);
        StartCoroutine(first ? Pop(g.bubble) : Beat(g.bubble)); g.waiting = true; Sfx("Audio/pop");
    }
    /// Every cookie has two creams; the sprinkles are optional (owner, 20 December 2026: "Every cookie has two steps ...
    /// but the deco is optional. A cookie might or might not have a deco").
    public static float SprinkleChance = 0.5f;
    /// An open design; today's new ones are asked for more often (NewDesignShare of the orders)
    public static float NewDesignShare = 0.4f;
    private Item RandomCookie()
    {
        var open = new List<int>(); var fresh = new List<int>();
        for (var d = 0; d < Designs.Length; d++) if (DesignOpen(d)) { open.Add(d); if (Designs[d].day == openDay) fresh.Add(d); }
        var pick = fresh.Count > 0 && open.Count > fresh.Count && Random.value < NewDesignShare ? fresh[Random.Range(0, fresh.Count)] : open[Random.Range(0, open.Count)];
        return new Item { kind = 0, design = pick, shape = Designs[pick].shape };
    }
    private static bool Same(Item a, Item b) => a.kind == b.kind && a.design == b.design;

    private void Tick(Guest g)
    {
        if (g == null || !g.waiting || NoPatience || (tutHold && g == tutGuest)) return;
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
    // The small tables (owner, 22 December 2026): a seated customer's plate and drink stand on their table; when they leave
    // the table is left with an empty plate and crumbs and a cleaning sign; a tap wipes it clean and brings a $ 5 tip.
    // The seat is not free again until it is clean, and the day ends only when both tables are clean.
    private readonly RectTransform[] seatTop = new RectTransform[2];
    private readonly bool[] dirty = new bool[2], cleaning = new bool[2];
    private readonly List<Item>[] seatFood = { new List<Item>(), new List<Item>() };
    public const float SeatTip = 5f, SeatStay = 3f, CleanSeconds = 1.6f;
    private int FreeSeat() { for (var i = 0; i < Tables; i++) if (seats[i] == null && !dirty[i]) return i; return -1; }
    /// One table in the cabin until the star shop's dining table is bought (owner, 23 December 2026: "by default chapter 3 has
    /// only one set of table, and this after they purchase this one, the second table will appear"); the test screen has two.
    private int Tables => !Real || (SessionManager.Instance != null && SessionManager.Instance.OwnsStarItem(SessionManager.StarTableName)) ? 2 : 1;

    private void ShowTable(int s, List<Item> items, bool empty)
    {
        var t = seatTop[s]; if (t == null) return;
        for (var c = t.childCount - 1; c >= 0; c--) Destroy(t.GetChild(c).gameObject);
        if (items == null || items.Count == 0) return;
        // painted at the small table's angle (owner, 22 December 2026 evening: "it needs to be some kind of food and cookie on
        // it and make sure it is correct from the perspective of the table"): a plate of cookies, the empty plate with
        // crumbs, a glass of milk, a mug of cocoa (Store/cchapter_2026-12-22_room2/food); the drinks stand behind the plate
        var cookies = items.FindAll(i => i.kind == 0); var drinks = items.FindAll(i => i.kind != 0);
        var plateOn = cookies.Count > 0 || empty; var px = plateOn && drinks.Count > 0 ? -28f : 0f;
        for (var k = 0; k < drinks.Count; k++)
            {
                var milk = drinks[k].kind == 1; var size = milk ? new Vector2(50f, 66f) : new Vector2(74f, 65f);
                var x = plateOn ? 64f + k * 30f : -26f + k * 56f; var y = (plateOn ? 10f : -2f) + size.y * 0.5f;   // standing on the back half of the top
                var cup = Img("Drink", t, P(milk ? "table_milk" : "table_cocoa") ?? P(milk ? "cup_milk" : "cup_cocoa"), new Vector2(x, y), size); cup.raycastTarget = false;
            }
        if (plateOn)
        {
            var clean = empty ? null : P("table_plate_clean");
            var pl = Img(empty ? "Crumbs" : "Plate", t, empty ? P("table_plate") : clean ?? P("table_cookies"), new Vector2(px, empty ? 19f : 20f), empty ? new Vector2(150f, 36f) : new Vector2(150f, 38f)); pl.raycastTarget = false;   // flattened to the table top's oval (round 5)
            if (clean != null) for (var k = 0; k < cookies.Count && k < 2; k++) OnGuestPlate(pl.rectTransform, cookies[k], k, cookies.Count);
        }
    }
    /// The cookies this guest ordered, on their own plate (owner, 26 December 2026: "show the cookies customer orders to be on
    /// the plate on table instead of a fixed sprite"; until then one painted picture of a tree, a man and a mitten): the
    /// order bubble's pictures, turned a little and then flattened to the plate's angle, each on a soft shadow. An order has
    /// one or two cookies. Smaller since the same day ("Make the cookies smaller in plate"; 88 and 74 before). The plate was
    /// yellow for a few hours; it is white again with a yellow band on its rim, like the counter's holding plate ("the yellow
    /// one looks weird, change it back to white, but add yellow decorations on plate"; Store/cchapter_2026-12-26_table/plate_white.py).
    private void OnGuestPlate(RectTransform plateRect, Item it, int k, int count)
    {
        var two = count > 1; var at = !two ? new Vector2(0f, 2f) : k == 0 ? new Vector2(-24f, 3f) : new Vector2(24f, 1f);
        var turn = !two ? 12f : k == 0 ? 14f : -12f;
        for (var shade = 1; shade >= 0; shade--)
        {
            var go = new GameObject(shade == 1 ? "CookieShade" : "GuestCookie", typeof(RectTransform)); var lie = (RectTransform)go.transform; lie.SetParent(plateRect, false);
            lie.anchorMin = lie.anchorMax = new Vector2(0.5f, 0.5f); lie.anchoredPosition = at + shade * new Vector2(-1.5f, -1.7f); lie.sizeDelta = Vector2.zero; lie.localScale = new Vector3(1f, 0.48f, 1f);
            var v = CookieView(lie, new Cookie { shape = it.shape, steps = Designs[it.design].steps }, true, two ? 54f : 64f, Vector2.zero);
            v.localRotation = Quaternion.Euler(0f, 0f, turn);
            if (shade == 1) v.Find("base").GetComponent<Image>().color = new Color(0.12f, 0.07f, 0.04f, 0.3f);
        }
    }

    private void MakeDirty(int s)
    {
        if (s < 0 || seatTop[s] == null) return;
        // the glass or the mug goes with the customer: only the empty plate waits for the wipe (owner, 23 December 2026:
        // "right now the glass are full, or just remove the glass/mug off the table")
        dirty[s] = true; seatFood[s].RemoveAll(i => i.kind != 0); ShowTable(s, seatFood[s], true);
        var sign = Img("CleanMe", seatTop[s], P("clean_sign") ?? Resources.Load<Sprite>("DailyTreats/sparkles"), new Vector2(0f, 150f), new Vector2(120f, 120f));
        Tap(sign, () => { if (running && !cleaning[s]) StartCoroutine(CleanTable(s)); });   // no tip after the day has ended (review, 22 December 2026)
        StartCoroutine(Pop(sign.rectTransform)); StartCoroutine(Bob(sign.rectTransform)); Sfx("Audio/pop");
    }
    private static IEnumerator Bob(RectTransform rt)
    {
        var y0 = rt.anchoredPosition.y;
        for (var t = 0f; rt != null; t += Time.deltaTime) { rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, y0 + 10f * Mathf.Sin(t * 4f)); rt.localRotation = Quaternion.Euler(0f, 0f, 6f * Mathf.Sin(t * 2.3f)); yield return null; }
    }
    private IEnumerator CleanTable(int s)
    {
        cleaning[s] = true; var t = seatTop[s];
        var sign = t.Find("CleanMe"); if (sign != null) Destroy(sign.gameObject);
        // the cloth wipes (taken out and put back the same afternoon, 23 December 2026; owner: "Let's keep the cleaning cloth,
        // don't remove it")
        var cloth = Img("Cloth", t, P("clean_cloth") ?? P("clean_sign"), new Vector2(0f, 30f), new Vector2(120f, 96f)); cloth.raycastTarget = false;
        var sparkle = Resources.Load<Sprite>("DailyTreats/sparkles"); var nextSpark = 0f;
        // a cloth on wood, as long as the wipe (owner, 25 December 2026: "table cleaning sound sounds a little weird"; it was
        // the page flip again and again); the other samples are in Store/audio/clean_drive_2026-12-25
        Sfx("Chapter3/sfx/clean", "Audio/paper_flip");
        for (var x = 0f; x < CleanSeconds; x += Time.deltaTime)
        {
            if (cloth == null) yield break;
            cloth.rectTransform.anchoredPosition = new Vector2(70f * Mathf.Sin(x * 11f), 24f + 8f * Mathf.Sin(x * 22f));
            cloth.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 12f * Mathf.Sin(x * 11f));
            if (x > CleanSeconds * 0.45f) { var pl = t.Find("Plate"); if (pl != null) Destroy(pl.gameObject); var cr = t.Find("Crumbs"); if (cr != null) Destroy(cr.gameObject); }
            if (x >= nextSpark && sparkle != null)
            {
                nextSpark += 0.18f; var sp = Img("Spark", t, sparkle, new Vector2(Random.Range(-90f, 90f), Random.Range(0f, 90f)), new Vector2(54f, 54f)); sp.raycastTarget = false;
                StartCoroutine(FadeAway(sp, 0.6f));
            }
            yield return null;
        }
        if (cloth != null) Destroy(cloth.gameObject);
        ShowTable(s, null, false); seatFood[s].Clear(); dirty[s] = false; cleaning[s] = false;
        // the seated customer's tip: $ 5 each (owner, 22 December 2026), with the game's receipt and sound
        if (Real && !running) yield break;   // the day ended during the wipe: EndDay has paid it
        if (Real)
        {
            // the receipt shows over the place of the person who sat here, then flies to the hen (ReceiptOver)
            ReceiptOver(SeatPos[s] + new Vector2(0f, SeatReceipt));
            // $ 5 from every guest: the Extra mug's $ 1 for a cocoa (2026.12.24 and 2026.12.25) is out again (owner, 26 December 2026)
            SeatPay();
        }
        else money += SeatTip;
        Hud(); Cashier();   // the tip's receipt: the cashier (owner, 26 December 2026: "whenever we make money in the game, it should use the cashier sound"; it was a chime)
    }
    /// The game's cashier sound: what chapters 1 and 2 play for a served order (CustomerController.OnOrderServed).
    private static void Cashier() { var a = AudioManager.Instance; if (a != null && a.defaultOrderDoneSound != null) a.PlaySFX(a.defaultOrderDoneSound); else Sfx("Audio/Stars/chime_2"); }
    /// Served at the counter: the happy picture and two jumps, as the customers of chapters 1 and 2 (their clip
    /// Perfect_Order_Toad: two jumps in 0.83 s), before the seat or the way out (owner, 26 December 2026: "after an order
    /// is fully served, there should be a reaction ... we can use the same jump and then change the happy sprite").
    public const float HopHeight = 80f, HopSeconds = 0.6f;
    private static IEnumerator HappyHop(Guest g)
    {
        if (g.rt == null) yield break; var home = g.rt.anchoredPosition;
        for (var t = 0f; t < HopSeconds; t += Time.deltaTime)
        {
            if (g.rt == null) yield break;
            g.rt.anchoredPosition = home + new Vector2(0f, HopHeight * Mathf.Abs(Mathf.Sin(t / HopSeconds * Mathf.PI * 2f)));
            yield return null;
        }
        if (g.rt != null) g.rt.anchoredPosition = home;
    }
    /// The seat has no happy picture of the customer: when the seat order is served, three hearts float up from their head
    /// and fade (the owner's pick of four ideas on the report, 26 December 2026; Store/cchapter_2026-12-26_table/heart.py).
    private IEnumerator SeatHearts(Guest g)
    {
        var heart = P("seat_heart"); if (heart == null || g.rt == null || bubbleLayer == null) yield break;
        var head = g.rt.anchoredPosition + new Vector2(0f, g.rt.sizeDelta.y * g.rt.localScale.y * (0.5f - HeadTop(g.img.sprite)) - 10f);
        var size = new[] { 70f, 54f, 44f }; var dx = new[] { -16f, 30f, 2f }; var tilt = new[] { -12f, 10f, -6f };
        for (var k = 0; k < 3; k++)
        {
            var img = Img("Heart", bubbleLayer, heart, head + new Vector2(dx[k], 0f), new Vector2(size[k], size[k])); img.raycastTarget = false;
            StartCoroutine(HeartUp(img, tilt[k], dx[k] >= 0f ? 1f : -1f));
            yield return new WaitForSeconds(0.2f);
        }
    }
    private static IEnumerator HeartUp(Image img, float tilt, float side)
    {
        const float seconds = 1.2f, rise = 170f;
        var rt = img.rectTransform; var from = rt.anchoredPosition;
        for (var t = 0f; t < seconds; t += Time.deltaTime)
        {
            if (img == null) yield break;
            var u = t / seconds;
            rt.anchoredPosition = from + new Vector2(side * 16f * Mathf.Sin(u * Mathf.PI * 1.5f), rise * (1f - (1f - u) * (1f - u)));
            rt.localScale = Vector3.one * Mathf.Min(1f, 0.3f + u / 0.12f * 0.7f);
            rt.localRotation = Quaternion.Euler(0f, 0f, tilt * (1f - u * 0.5f));
            img.color = new Color(1f, 1f, 1f, u < 0.6f ? 1f : 1f - (u - 0.6f) / 0.4f);
            yield return null;
        }
        if (img != null) Destroy(img.gameObject);
    }
    private static IEnumerator FadeAway(Image img, float seconds)
    {
        var rt = img.rectTransform; var c = img.color;
        for (var t = 0f; t < seconds && img != null; t += Time.deltaTime) { img.color = new Color(c.r, c.g, c.b, 1f - t / seconds); rt.localScale = Vector3.one * (0.6f + 0.8f * t / seconds); rt.anchoredPosition += new Vector2(0f, 60f * Time.deltaTime); yield return null; }
        if (img != null) Destroy(img.gameObject);
    }

    private Guest GuestOf(Item item) { foreach (var g in new[] { standing, seats[0], seats[1] }) if (g != null && g.order.Contains(item)) return g; return null; }

    private void Serve(Guest g, Item item)
    {
        // a cookie served is a cookie bitten: the shop's first bite (owner, 25 December 2026: "change it to the cookie eaten
        // sound we already have, like in the shop", then of two bites: "just use one bite"); it was a glass clink
        // the cookie that completes a counter order has no bite: the cashier rings instead (owner, 26 December 2026: "for
        // each cookie we still play the sound, but if order is completed, let's just play the order complete sound")
        var paidNow = g.visit == 0 && !g.order.Exists(i => i != item && !i.served);
        item.served = true; if (paidNow) { } else if (item.kind == 0) Sfx("UI/button_crunch_go"); else Sfx("Chapter3/sfx/drink", "IceCream/serve_clink");
        // a tick in its place (owner, 22 December 2026 evening: a faded picture in the bubble was confusing)
        if (item.view != null)
        {
            var tick = Resources.Load<Sprite>("DailyTreats/tick"); var cg = item.view.gameObject.AddComponent<CanvasGroup>(); cg.alpha = tick != null ? 0f : 0.28f;
            if (tick != null && item.view.parent is RectTransform par) { var tk = Img("Done", par, tick, item.view.anchoredPosition, item.view.sizeDelta * 0.8f); tk.raycastTarget = false; StartCoroutine(Pop(tk.rectTransform)); }
        }
        if (g.order.Exists(i => !i.served)) { RefillFlake(g); return; }
        // the whole order: paid, with a tip for the patience left
        var bill = 0f; foreach (var i in g.order) bill += i.kind == 0 ? CookiePrice : DrinkPrice;
        if (Real)
        {
            // the game's money rule (20 December 2026): the food pays nothing, the customer leaves a tip; here by speed
            var took = clock - g.since - g.back; var sc = level.scoreManager;
            // over the person: on the seat they go to now (they are there before the receipt shows), or over their head
            // at the counter when no seat is free and they leave (and in the first-day tutorial, whose note lies over the seats)
            // (26 December 2026: always over their head at the counter, where they now jump for joy before the seat)
            if (sc != null && g.visit == 0 && g.rt != null) ReceiptOver(new Vector2(StandPos.x, StandPos.y + g.rt.sizeDelta.y * (0.5f - HeadTop(g.img.sprite)) + 45f + HopHeight));
            if (sc != null && g.visit == 0) { var full = WaitTime(g); sc.AwardOrderCompletionBonus(Mathf.Max(0f, full - took), full, 0f, 1f); }
            // a seated customer tips $ 5 when their table is cleaned (CleanTable), not for the seat order (22 December 2026)
        }
        else money += Money.Whole(bill * (1f + TipShare * Mathf.Clamp01(g.patience / g.patienceMax)));
        Hud();
        g.waiting = false; if (g.bubble != null) Destroy(g.bubble.gameObject); g.img.sprite = g.sitting ? Sit(g.who, "rest") : Face(g.who, true);
        // the game's own "paid" sound; a counter order's tip bonus (ScoreManager) already plays it: once only (23 December 2026)
        if (AudioManager.Instance != null && !(Real && level.scoreManager != null && g.visit == 0)) AudioManager.Instance.PlayOrderComplete();
        // and the cashier of chapters 1 and 2 when the order pays (owner, 26 December 2026: "in chapter 3, I don't hear any
        // cashier sound"; the "paid" sound alone is 8 dB softer and was lost under the bite). A seat order pays when the
        // table is cleaned (CleanTable): it keeps the soft sound alone.
        if (g.visit == 0) Cashier();
        if (g.visit == 1 && g.rt != null) StartCoroutine(SeatHearts(g));
        if (g.visit == 0) servedAtCounter++;
        var seat = g.visit == 0 ? FreeSeat() : -1;
        if (g.seat >= 0) { seatFood[g.seat].AddRange(g.order.FindAll(i => i.kind != 0)); ShowTable(g.seat, seatFood[g.seat], seatEaten[g.seat]); }   // the drink joins the plate on their table (23 December 2026)
        if (seat >= 0) StartCoroutine(SitAndEat(g, seat)); else StartCoroutine(Leave(g, true));
    }

    private IEnumerator SitAndEat(Guest g, int seat)
    {
        seats[seat] = g; g.seat = seat; if (standing == g) standing = null;
        yield return HappyHop(g);   // still at the counter, in front
        if (g.rt != null) g.rt.SetParent(seatLayer, true);   // behind the small tables from the first step (round 5: the table stands before the seat)
        // no walk to the seat (owner, 23 December 2026: "the animation looks weird. Just make them disappear and shows up on
        // that seat directly"): gone from the counter, then there on the seat
        for (var f = 0f; f < 0.18f; f += Time.deltaTime) { if (g.img == null) yield break; g.img.color = new Color(1f, 1f, 1f, 1f - f / 0.18f); yield return null; }
        if (g.rt == null) yield break;
        g.img.color = new Color(1f, 1f, 1f, 0f); g.rt.localScale = Vector3.one * SeatScale; g.rt.anchoredPosition = SeatPos[seat];
        // the seated picture where there is one (else the standing one, cut off): its head as big as the standing head
        // (same pixels, so the standing picture's scale), the thighs on the cushion line
        seatEaten[seat] = false; seatFood[seat] = new List<Item>(g.order); ShowTable(seat, seatFood[seat], false);   // what they were served, on their table
        g.sitAt = SeatPos[seat]; var rest = Sit(g.who, "rest"); var stand = Face(g.who, true);
        if (rest != null && stand != null && SitRow.TryGetValue(g.who, out var row))
        {
            var k = 900f / stand.rect.height; g.sitting = true; g.img.sprite = rest;
            g.rt.sizeDelta = new Vector2(rest.rect.width * k, rest.rect.height * k);
            g.sitAt = SeatPos[seat] + new Vector2(0f, (row - rest.rect.height * 0.5f) * k * SeatScale);   // row counts from the picture's top: the centre sits above the knee row
        }
        g.rt.anchoredPosition = g.sitAt;
        for (var f = 0f; f < 0.22f; f += Time.deltaTime) { if (g.img == null) yield break; g.img.color = new Color(1f, 1f, 1f, f / 0.22f); yield return null; }
        if (g.img != null) g.img.color = Color.white;
        var bitePic = g.sitting && SitBite ? Sit(g.who, "bite") : null;
        var bite = 0.6f;   // enjoying it: a crunch now and then
        // the drink is ordered a moment after sitting, while they eat (owner, 23 December 2026: "they can order a drink after
        // just a little bit instead of waiting for they finish their cookie so they have drink and cookie on the table at
        // the same time"); they leave once both are done (Leave waits for the eating)
        g.eating = true; var asked = false;
        for (var t = 0f; t < EatSeconds; t += Time.deltaTime)
        {
            if (g.rt == null) yield break;
            if (!asked && t >= DrinkAfter) { asked = true; g.visit = 1; Order(g, false, SeatPos[seat] + new Vector2(seat == 0 ? -55f : 55f, 350f), 0.75f); }
            g.rt.anchoredPosition = g.sitAt + new Vector2(0f, 6f * Mathf.Abs(Mathf.Sin(t * 5f)));
            if (t >= bite && bite < 6f) { bite += 2.6f; Sfx("Cookies/crunch_" + Random.Range(1, 4)); }
            if (bitePic != null) g.img.sprite = (bite < 6f && t > bite - 0.3f) || (t > bite - 2.9f && t < bite - 1.9f) ? bitePic : rest;   // hand at the mouth from 0.3 s before each crunch to 0.7 s after
            yield return null;
        }
        if (g.rt == null) yield break;
        g.rt.anchoredPosition = g.sitAt; g.img.sprite = g.sitting ? rest : Face(g.who, false);
        seatEaten[seat] = true; ShowTable(seat, seatFood[seat], true);   // eaten: the empty plate (and the drink, if served)
        if (!asked) { g.visit = 1; Order(g, false, SeatPos[seat] + new Vector2(seat == 0 ? -55f : 55f, 350f), 0.75f); }   // over their head, clear of the counter customer's bubble
        g.eating = false;
    }

    private IEnumerator Leave(Guest g, bool happy)
    {
        if (standing == g) standing = null;
        while (g.eating && g.rt != null) yield return null;   // a drink served before the cookie is eaten: they finish it first
        if (happy && g.seat < 0) yield return HappyHop(g);   // no seat free: the same jump, then off (it was a 0.5 s wait)
        else yield return new WaitForSeconds(happy ? SeatStay : 0.2f);   // a seated customer enjoys the seat order a moment
        if (g.seat >= 0 && seats[g.seat] == g) { seats[g.seat] = null; MakeDirty(g.seat); }
        // up from the seat they walk off behind the tables (round 5: the tables stand before the seats), so they stay in seatLayer
        if (g.rt != null && g.sitting)   // standing up: the standing picture again, where it was before sitting down
        {
            g.sitting = false; var stand = Face(g.who, happy); g.img.sprite = stand;
            if (stand != null) g.rt.sizeDelta = new Vector2(900f * stand.rect.width / stand.rect.height, 900f);
            g.rt.anchoredPosition = SeatPos[g.seat];
        }
        yield return Move(g.rt, new Vector2(g.rt.anchoredPosition.x < 0f ? -800f : 800f, g.rt.anchoredPosition.y), 0.9f);
        if (g.rt != null) Destroy(g.rt.gameObject);
        gone++; if (g.whole) wholeServed++;
    }

    /// $ 5 of a guest at the table, into the day's money.
    private void SeatPay() { if (level.Restarting) return; var sc = level.scoreManager; if (sc != null) sc.AwardOrderCompletionBonus(10f, 10f, 0f, 1f); }

    private void EndDay()
    {
        // a table being wiped as the time runs out is paid before the stars are counted (its $ 5 was lost; 29 December 2026)
        if (Real) for (var s = 0; s < cleaning.Length; s++) if (cleaning[s]) SeatPay();
        running = false;
        if (NoPatience) wholeServed = servedAtCounter;
        var stars = StarsNow();   // by the day's money (it counted wholeServed against GuestsPerDay until 23 December 2026)
        if (Real) { level.Chapter3DayDone(stars); return; }   // the game's own day-end card
        var dim = Full("Dim", root, null); dim.color = new Color(0f, 0f, 0f, 0.6f); dim.raycastTarget = true;
        var paper = Img("Paper", dim.rectTransform, Resources.Load<Sprite>("Map/day_paper"), new Vector2(0f, 40f), new Vector2(800f, 860f)); paper.preserveAspect = false;
        var ink = new Color(0.36f, 0.20f, 0.09f);
        Txt("Title", paper.rectTransform, "DAY DONE", 90f, ink, new Vector2(0f, 270f), new Vector2(700f, 120f));
        var star = Resources.Load<Sprite>("UI/star_icon");
        for (var k = 0; k < 3; k++) { var st = Img("Star", paper.rectTransform, star, new Vector2(-150f + k * 150f, 130f), new Vector2(120f, 120f)); st.color = k < stars ? Color.white : new Color(0.3f, 0.3f, 0.3f, 0.5f); }
        Txt("Line1", paper.rectTransform, NoPatience ? "Served: " + wholeServed + "  (" + Money.Format(MoneyForStars) + " for three stars)" : "Served in full: " + wholeServed + " of " + GuestsPerDay, 50f, ink, new Vector2(0f, 0f), new Vector2(700f, 70f));
        Txt("Line2", paper.rectTransform, "Earned: " + Money.Format(money), 50f, ink, new Vector2(0f, -80f), new Vector2(700f, 70f));
        var again = Img("Again", paper.rectTransform, Resources.Load<Sprite>("UI/cookie_replay"), new Vector2(0f, -250f), new Vector2(190f, 186f)); Tap(again, () => BeginDay(shapesOpen));
        var menu = Img("Menu", paper.rectTransform, Resources.Load<Sprite>("UI/cross"), new Vector2(340f, 360f), new Vector2(96f, 96f)); Tap(menu, StartCard);
        Sfx(stars >= 3 ? "Audio/Stars/chime_fin3" : "Audio/Stars/chime_fin2");
    }

    /// For test scripts: the whole state on one line.
    public string State()
    {
        string C(Cookie c) => c == null ? "-" : Shapes[c.shape] + ":" + c.steps;
        string G(Guest g) { if (g == null) return "-"; var s = g.who + (g.waiting ? " waits " + Mathf.CeilToInt(g.patience) + "s [" : " ["); foreach (var i in g.order) s += (i.served ? "+" : "") + (i.kind == 0 ? Shapes[i.shape] + ":" + (i.design >= 0 ? Designs[i.design].steps : "?") : i.kind == 1 ? "milk" : "cocoa") + " "; return s.TrimEnd() + "]"; }
        return $"run {running} kitchen {InKitchen} shapes {shapesOpen} trays {tray[0]},{tray[1]},{tray[2]},{tray[3]} board {C(board[0])} {C(board[1])} plate {C(plate[0])} {C(plate[1])} tool {tool} milk {milk} cocoa {cocoa} mugs {(mugFull[0] ? "F" : mugStir[0] ? "S" : "E")}{(Mugs > 1 ? (mugFull[1] ? "F" : mugStir[1] ? "S" : "E") : "")} ovens {oven[0]:0.0},{oven[1]:0.0} | stand {G(standing)} | seat0 {G(seats[0])} | seat1 {G(seats[1])} | spawned {spawned} gone {gone} whole {wholeServed} money {money}";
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
    /// A cookie stage's picture (Resources/Chapter3/cookies), whole
    private static Sprite PC(string n)
    {
        var key = "cookies/" + n; if (cache.TryGetValue(key, out var s) && s != null) return s;
        var t = Resources.Load<Texture2D>("Chapter3/cookies/" + n); if (t != null) s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), 100f);
        cache[key] = s; return s;
    }

    /// A cookie drawn in layers: biscuit, first cream, second cream, sprinkles; flat (the decorating view) or tilted
    /// (the table's angle).
    private RectTransform CookieView(RectTransform parent, Cookie c, bool flat, float size, Vector2 pos)
    {
        var go = new GameObject("Cookie", typeof(RectTransform)); var rt = (RectTransform)go.transform; rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f); rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(size, flat ? size : size * 200f / 240f);
        foreach (var part in new[] { "base", "top" }) { var img = Full(part, rt, null); img.raycastTarget = false; }
        Paint(rt, c, flat); return rt;
    }
    private void Paint(RectTransform view, Cookie c, bool flat)
    {
        // one picture per stage (the table's angle: the square picture drawn a little flatter, CookieView's size)
        var b = view.Find("base").GetComponent<Image>(); b.sprite = Stage(c.shape, c.steps, c.prefer); b.color = Color.white; b.type = Image.Type.Simple;
        var t = view.Find("top").GetComponent<Image>(); t.enabled = false; t.type = Image.Type.Simple; t.color = Color.white;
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
        var b = img.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None;
        b.onClick.AddListener(() => { if (Time.timeScale == 0f) return; act(); });   // paused: the pause panel leaves the rest of the screen tappable (review, 22 December 2026), as Chapter3Kitchen
    }
    private static void Sfx(string path, string standIn = null)
    {
        var clip = Resources.Load<AudioClip>(path); if (clip == null && standIn != null) clip = Resources.Load<AudioClip>(standIn);
        if (clip != null && AudioManager.Instance != null) AudioManager.Instance.PlaySFX(clip);
    }
    /// "Not now": the piece shakes and the game's wrong-item sound plays.
    private void Nope(RectTransform rt) { StartCoroutine(Shake(rt)); if (AudioManager.Instance != null) AudioManager.Instance.PlayWrongItemSFX(); }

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
    /// A seated customer's bubble beats and sparkles: tap me (owner, 22 December 2026 evening: "make their bubble look a little
    /// different too, like make the bubble kind of blinking or shiny or popping").
    private static IEnumerator Beat(RectTransform rt)
    {
        var spark = Resources.Load<Sprite>("DailyTreats/sparkles"); Image sp = null;
        if (spark != null && rt != null)
        {
            var go = new GameObject("Shine", typeof(RectTransform), typeof(Image)); var srt = (RectTransform)go.transform; srt.SetParent(rt, false);
            srt.anchorMin = srt.anchorMax = new Vector2(1f, 1f); srt.anchoredPosition = new Vector2(-20f, -18f); srt.sizeDelta = new Vector2(100f, 100f);
            sp = go.GetComponent<Image>(); sp.sprite = spark; sp.preserveAspect = true; sp.raycastTarget = false;
        }
        // a warm glow behind the bubble, the bubble's own shape a little larger, brightening with each beat
        Image halo = null; var bub = rt != null ? rt.GetComponent<Image>() : null;
        if (bub != null && rt.parent != null)
        {
            var go = new GameObject("Glow", typeof(RectTransform), typeof(Image)); var hrt = (RectTransform)go.transform; hrt.SetParent(rt.parent, false);
            hrt.SetSiblingIndex(rt.GetSiblingIndex()); hrt.anchorMin = rt.anchorMin; hrt.anchorMax = rt.anchorMax; hrt.anchoredPosition = rt.anchoredPosition; hrt.sizeDelta = rt.sizeDelta * 1.16f;
            halo = go.GetComponent<Image>(); halo.sprite = bub.sprite; halo.preserveAspect = false; halo.raycastTarget = false;
        }
        for (var t = 0f; rt != null; t += Time.deltaTime)
        {
            var k = Mathf.Pow(Mathf.Abs(Mathf.Sin(t * 3.4f)), 8f);   // a quick beat, then rest
            if (halo != null) { halo.color = new Color(1f, 0.82f, 0.35f, 0.35f + 0.5f * k); halo.rectTransform.localScale = Vector3.one * (1f + 0.12f * k); halo.rectTransform.anchoredPosition = rt.anchoredPosition; }
            rt.localScale = Vector3.one * (1f + 0.09f * k + (t < 0.18f ? 0.16f * Mathf.Sin(t / 0.18f * Mathf.PI) : 0f));
            if (sp != null) { sp.color = new Color(1f, 1f, 1f, 0.6f + 0.4f * Mathf.Abs(Mathf.Sin(t * 2.2f))); sp.rectTransform.localRotation = Quaternion.Euler(0f, 0f, t * 40f); }
            yield return null;
        }
        if (halo != null) Destroy(halo.gameObject);
    }
    private static IEnumerator Shake(RectTransform rt)
    {
        if (rt == null || !shaking.Add(rt)) yield break;   // already shaking: a second one would take the shifted place for the thing's own (29 December 2026)
        var home = rt.anchoredPosition;
        for (var t = 0f; t < 0.25f; t += Time.deltaTime) { if (rt == null) { shaking.Remove(rt); yield break; } rt.anchoredPosition = home + new Vector2(10f * Mathf.Sin(t * 60f), 0f); yield return null; }
        if (rt != null) rt.anchoredPosition = home; shaking.Remove(rt);
    }
    private static readonly HashSet<RectTransform> shaking = new HashSet<RectTransform>();
    /// A served cookie flies from the plate up to its customer and is gone.
    private IEnumerator FlyAway(RectTransform view, Guest g)
    {
        view.SetParent(bubbleLayer, true); var from = view.anchoredPosition; var to = g != null && g.rt != null ? (g.seat >= 0 ? SeatPos[g.seat] + new Vector2(0f, 120f) : StandHead) : from + new Vector2(0f, 400f);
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
    private static bool Allowed => false;   // off since 21 December 2026 (owner: "remove the chapter 2, chapter 3 test button on the main screen")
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

/// Chapter 3's shop (owner, 21 December 2026: "for chapter three ... there's not gonna be a lot. This chapter is mainly
/// about making the cookies, so we don't really need many upgrades"): three coin cards, on the coins tab only after a
/// chapter 3 day, where the other chapters' coin cards are not (ShopManager.IsHeldBackCard). Bought once; the save keeps
/// them in the looks-only list (SessionData.kitchenDecor), so they add no patience.
public static class CookieShop
{
    public struct Def { public string name, shownName, words, icon; public int price; }
    public const string Board = "C3ShopBoard", Oven = "C3ShopOven", Sheet = "C3ShopSheet", Pot = "C3ShopPot", Mug = "C3ShopMug", Plate = "C3ShopPlate", Milk = "C3ShopMilk";
    public static readonly Def[] Defs =
    {
        // owner, 23 December 2026: "let's make a shop item, a bigger decorating tray" (the day starts with a one-cookie board)
        new Def { name = Board, price = 150, shownName = "Big decorating tray", words = "Decorate two\ncookies at once", icon = "Cookies/C3ShopBoard" },
        new Def { name = Pot,   price = 180, shownName = "Big cocoa jar",    words = "Milk and cocoa\nserve eight",      icon = "Cookies/C3ShopPot" },
        new Def { name = Oven,  price = 240, shownName = "Third oven",       words = "One more oven\nin the kitchen",   icon = "Cookies/C3ShopOven" },   // the third oven since 23 December 2026 evening (owner: "This one should just be the third oven ... use the name and description similar to the second oven"); the old card sells the second only; was the warm oven, $120, ovens a third faster
        new Def { name = Sheet, price = 150, shownName = "Big baking sheet", words = "Six cookies\nin every batch",       icon = "Cookies/C3ShopSheet" },   // $ 300 until 24 December 2026: it adds about $ 1 a day
        new Def { name = Mug,   price = 100, shownName = "Extra mug",        words = "Two hot cocoas\nat once",           icon = "Cookies/C3ShopMug" },   // a second red mug by the cocoa jar (owner, 21 December 2026)
        // owner, 22 December 2026 (qa.shop1221, my pick A and B): the serving plate (decorate ahead: a finished cookie nobody
        // ordered waits on it) and a second milk bottle (twice the milk before a kitchen trip)
        new Def { name = Plate, price = 260, shownName = "Serving plate",    words = "Two cookies wait\nfor their orders", icon = "Cookies/C3ShopPlate" },
        new Def { name = Milk,  price = 160, shownName = "Second milk bottle", words = "Twice the milk\nbefore a refill",  icon = "Cookies/C3ShopMilk" },
    };
    public static bool Is(string name) => name != null && name.StartsWith("C3Shop");
    /// A card's picture, whole (the project slices new PNGs into parts; Chapter3Proto.P does the same)
    public static Sprite Icon(Def d) { var t = Resources.Load<Texture2D>(d.icon); return t != null ? Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), 100f) : null; }
    public static bool Owned(string name) => SessionManager.Instance != null && SessionManager.Instance.IsDecorPurchased(name);
    /// The kitchen's bake time in a chapter 3 day (KitchenSpeed.Factor): a third shorter with the warm oven
    public static float OvenFactor => 1f;   // no faster ovens since 23 December 2026 evening: the card is the third oven (SessionManager.PurchaseDecor)   // every chapter's ovens since 23 December 2026 (owner: "open for any chapter")
    public static int Batch => Owned(Sheet) ? 6 : Chapter3Proto.BatchSize;
    /// Cookies on the decorating board at once: one, two with the big decorating tray
    public static int BoardSlots => Owned(Board) ? 2 : 1;
    public static int Serves => Chapter3Proto.DrinkServes;   // the big cocoa jar is gone (owner, 23 December 2026: "in shop, remove big coca jar item, remove second milk bottle item")
    /// Milk on the table: one bottle of Serves, two with the second bottle
    public static int MilkServes => Serves;   // the second milk bottle is gone (23 December 2026)
    /// The serve plate is on the table: always since 23 December 2026 (owner: "where is the serve plate?" ... "add one, bright
    /// yellow color"); it was a shop card (Plate, kept in Defs for old saves, no longer sold: ShopManager skips it)
    public static bool PlateOn => true;
    public static bool Sold(string name) => name != Plate && name != Pot && name != Milk;   // Pot and Milk stay in Defs for old saves only
    /// The big decorating tray is sold from chapter 3's first shop visit (owner, 24 December 2026: "the bigger deco plate
    /// is locked. I don't think there is any reason to lock from level one ... It can be unlocked as soon as chapter 3
    /// started"). From 23 December it waited for the chapter's day 2 to be done ("After day 2" on its card).
    public static bool BoardOpen => true;
    /// The cocoa jar and the extra mug: once hot cocoa has come (its day done), or bought already (23 December 2026)
    public static bool CocoaShopOpen { get { var sm = SessionManager.Instance; return sm == null || sm.DaysDoneIn(3) >= Chapter3Proto.CocoaDay || Owned(Mug) || Owned(Pot); } }
}
