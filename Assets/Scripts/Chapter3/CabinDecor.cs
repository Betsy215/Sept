using UnityEngine;
using UnityEngine.UI;

/// The cabin's decorations as things to buy (owner, 24 December 2026: "for new deco items in chapter 3, design more , use
/// gpt/gemni"; "money and stars pile up from chapter 3 day 4: more to buy"). Eight coin cards in the shop, each with its
/// own place in the chapter 3 cafe: three on the shelf, two on the wall, three on the floor. Looks
/// only: kept in SessionData.kitchenDecor like the kitchen's (KitchenDecor), so they add no patience.
/// Art, the forty other pieces and game_art.py, which makes these files and rows: Store/cchapter_2026-12-24_deco.
/// IN THE GAME: the snow globe and the dolls, redrawn in the game's own style (owner, 27 December 2026: "looks good ... build
/// shop item for these two and show me"; Store/cchapter_2026-12-27_shelf: shelf27.py paints them, game_art27.py makes the
/// files and these two rows). They stand at the shelf's two ends: globe, hen, clock, dolls, the four centred on it
/// (Chapter3Proto.ShelfX, ClockX). The other six are NOT in the game (owner, 24 December 2026: "don't ship in game yet. I
/// still need to decide later"): their art is out of Assets/Resources, and without art no card and no piece is made.
public static class CabinDecor
{
    public class Def
    {
        public string name, shownName, art; public int price;
        public Vector2 at;       // shares of the screen from its top left (the room picture is stretched over it): where the piece stands, or hangs from
        public float high;       // the piece's height, a share of the screen's height
        public Vector2 pin;      // the same point on the piece's own picture, px from its top left
        public float tall;       // the piece's height on its picture, px (the picture has air for the shadow)
        public bool lit;         // gives light: not dimmed at night
        public bool front;       // stands before the dining tables' feet (the cat; the window seat's middle is behind the guest at the counter)
    }

    /// The card's words follow the kitchen decorations' ("Decoration", "For kitchen"; owner, 27 December 2026: "for descriptoin use same
    /// line as the kitchen deo ... then decoration for cabin"); a piece's own shownName stays for the docs and the data.
    public const string ShopName = "Decoration", ShopWords = "For cabin";

    public static readonly Def[] Defs =
    {
        new Def { name = "C3DecoVillage", shownName = "Snowy village", art = "village", price = 180, at = new Vector2(0.185f, 0.1262f), high = 0.043f, pin = new Vector2(182.5f, 245f), tall = 219f, lit = true },
        new Def { name = "C3DecoGlobe", shownName = "Snow globe", art = "globe", price = 160, at = new Vector2(0.2620f, 0.1250f), high = 0.0530f, pin = new Vector2(148.5f, 361f), tall = 335f, lit = false },
        new Def { name = "C3DecoDolls", shownName = "Winter dolls", art = "dolls", price = 140, at = new Vector2(0.7245f, 0.1250f), high = 0.0523f, pin = new Vector2(199.0f, 368f), tall = 342f, lit = false },
        new Def { name = "C3DecoWreath", shownName = "Orange wreath", art = "wreath", price = 120, at = new Vector2(0.082f, 0.2030f), high = 0.058f, pin = new Vector2(175.5f, 26f), tall = 305f, lit = false },
        new Def { name = "C3DecoStockings", shownName = "Stockings", art = "stockings", price = 120, at = new Vector2(0.915f, 0.2000f), high = 0.056f, pin = new Vector2(160.0f, 26f), tall = 320f, lit = false },
        new Def { name = "C3DecoStove", shownName = "Cabin stove", art = "stove", price = 300, at = new Vector2(0.092f, 0.5560f), high = 0.112f, pin = new Vector2(150.5f, 414f), tall = 388f, lit = true },
        new Def { name = "C3DecoTree", shownName = "Christmas tree", art = "tree", price = 260, at = new Vector2(0.900f, 0.5580f), high = 0.122f, pin = new Vector2(151.0f, 402f), tall = 376f, lit = false },
        new Def { name = "C3DecoCat", shownName = "Sleepy cat", art = "cat", price = 240, at = new Vector2(0.735f, 0.5835f), high = 0.046f, pin = new Vector2(178.5f, 291f), tall = 265f, lit = false, front = true },
    };

    public static bool Is(string name) => name != null && name.StartsWith("C3Deco");

    /// A piece's picture, whole (the project slices new PNGs into parts; Chapter3Proto.P does the same)
    public static Sprite Picture(string path) { var t = Resources.Load<Texture2D>(path); return t != null ? Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), 100f) : null; }

    /// Once per chapter 3 day, while the room is built (Chapter3Proto.BeginDay): every bought piece at its place, over the
    /// room and the window's frame, under the tables and the guests; the front ones in a second call, once the tables are
    /// there. A piece bought since the last day wears NEW. w and h: the room's size in the canvas's units (Chapter3Proto's hh).
    public static void Build(RectTransform room, float w, float h, bool front)
    {
        var sm = SessionManager.Instance; if (sm == null || room == null) return;
        foreach (var d in Defs)
        {
            if (d.front != front || !sm.IsDecorPurchased(d.name)) continue;
            var pic = Picture("Chapter3/deco/" + d.art); if (pic == null) continue;
            var o = new GameObject(d.name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image)); o.layer = room.gameObject.layer;
            var rt = (RectTransform)o.transform; rt.SetParent(room, false); rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            var px = d.high * h / d.tall; rt.sizeDelta = pic.rect.size * px;
            rt.pivot = new Vector2(d.pin.x / pic.rect.width, 1f - d.pin.y / pic.rect.height);
            rt.anchoredPosition = new Vector2((d.at.x - 0.5f) * w, (0.5f - d.at.y) * h);
            var img = o.GetComponent<Image>(); img.sprite = pic; img.raycastTarget = false;
            if (!d.lit) o.AddComponent<CabinDecorNight>();
            if (sm.IsNewToArrange("Decor:" + d.name)) o.AddComponent<CabinDecorNew>();
        }
    }
}

/// A piece without its own light gets a little darker with the evening (Chapter3Night.Stage: 0 day, 1 dusk, 2 night).
public class CabinDecorNight : MonoBehaviour
{
    private static readonly Color Night = new Color(0.80f, 0.79f, 0.90f, 1f);
    private Image img; private float shown = -1f;
    private void Update()
    {
        var s = Chapter3Night.Stage; if (Mathf.Approximately(s, shown)) return;
        if (img == null) img = GetComponent<Image>();
        shown = s; if (img != null) img.color = Color.Lerp(Color.white, Night, s * 0.5f);
    }
}

/// The NEW label and glow of a piece just bought: on for the day's first seconds, then gone, so the cabin is calm to play in.
public class CabinDecorNew : MonoBehaviour
{
    private const float Seconds = 12f;
    private void Start() { NewTag.OnUI((RectTransform)transform, true); GlowFx.New(GetComponent<Image>()); }
    private void Update()
    {
        if (Chapter3Proto.Instance == null || Chapter3Proto.Instance.DayClock < Seconds) return;
        for (var i = transform.childCount - 1; i >= 0; i--) Destroy(transform.GetChild(i).gameObject);
        Destroy(this);
    }
}
