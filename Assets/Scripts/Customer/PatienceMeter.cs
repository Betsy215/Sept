using System.Collections.Generic;
using UnityEngine;

/// Visible patience (13 October 2026, owner's design): three flowers above the customer's order bubble, one per
/// chapter kind (chapter 1 a daisy). Patience runs through them one at a time: the first flower wilts gradually
/// (petals fade and the head droops), then the second, then the third. When an item of the order is served, the
/// flower that was draining fills up again (the "hearts" mechanic), with a bounce and a sparkle; the order's timer
/// gets that time back too (OrderSystem.RefillPatience). The tip is the time left, so flowers still fresh are the tip.
/// Built from runtime sprites, no assets. Shown by OrderSystem.StartOrderForCustomer, hidden by CompleteOrder / ExpireOrder.
public class PatienceMeter : MonoBehaviour
{
    public static readonly Vector3 WorldPosition = new Vector3(-1.11f, 3.3f, 0f);    // in the bubble root's space: centred over the bubble, sitting on its top edge (owner 13 October: closer to the bubble)
    public const float Scale = 0.8f;       // the whole set; 0.65 until 15 November 2026 (owner: "make the patiences flowers slightly larger, i want them to look more obvious")
    /// Chapter 2 customers have a fourth flower (owner, 21 November 2026: "when chapter 2 starts, show a reward
    /// animation, give chapter 2 customers extra patience flower"). Each flower lasts as long as before, so the
    /// order's whole time grows with it (CustomerManager.Chapter2Patience = 4/3).
    public const int BaseFlowers = 3, Chapter2Flowers = 4;
    public static int Flowers => SessionManager.CurrentChapter >= 2 && !HoldFourth ? Chapter2Flowers : BaseFlowers;
    /// The chapter 2 tutorial's customer walks up with three flowers and is handed the fourth in front of the player
    /// (owner, 21 November 2026: "when customer comes in, still has 3 flowers, then pause, and show the reward panel,
    /// and the fourth flower flies to customer, the customer shows 4 flowers"). True from that tutorial's start until
    /// the flower lands (TutorialDirector sets and clears it).
    public static bool HoldFourth;
    const float Spacing = 0.45f;           // between flower centres, world units
    const float PetalRadius = 0.15f;
    const float FallSeconds = 0.8f;

    static readonly Dictionary<OrderSystem.ActiveOrder, PatienceMeter> meters = new Dictionary<OrderSystem.ActiveOrder, PatienceMeter>();
    static Sprite petalSprite, centreSprite, sparkSprite;
    static bool painted, triedPainted;     // the hand-painted petal and centre in Resources/Patience (Store/artkit/daisy_sprites.py); procedural fallback

    /// Chapter 2's flower (16 October): a five-petal tropical flower from Resources/Patience/<kind>_petal and _centre
    /// (Store/artkit/hibiscus_options.py). Chapter 1 keeps the daisy. PreviewKind is for editor previews only: when set,
    /// every new meter uses that kind whatever the chapter.
    public const string Chapter2Kind = "hibiscus_a";
    public static string PreviewKind;
    static readonly Dictionary<string, Sprite[]> kindSprites = new Dictionary<string, Sprite[]>();

    string kind = "daisy";
    int petalCount = 8;
    float petalRadius = PetalRadius;
    Sprite kindPetal, kindCentre;

    static string KindForNow()
    {
        if (!string.IsNullOrEmpty(PreviewKind)) return PreviewKind;
        return SessionManager.CurrentChapter >= 2 ? Chapter2Kind : "daisy";
    }

    /// Picks the sprite set for this meter; a kind whose sprites are missing falls back to the daisy
    void PickKind()
    {
        kind = KindForNow();
        if (kind == "daisy") return;
        if (!kindSprites.TryGetValue(kind, out var set))
        {
            set = new[] { Resources.Load<Sprite>("Patience/" + kind + "_petal"), Resources.Load<Sprite>("Patience/" + kind + "_centre") };
            kindSprites[kind] = set;
        }
        if (set[0] == null || set[1] == null) { kind = "daisy"; return; }
        kindPetal = set[0]; kindCentre = set[1];
        petalCount = 5;
        petalRadius = kind == "hibiscus_b" ? 0.14f : 0.115f;   // the plumeria's petals are slimmer, so they sit further out
    }

    OrderSystem.ActiveOrder order;
    Flower[] flowers;
    int slots;                             // places in the row: one more than the flowers while room is made for a new one
    float sway;

    class Flower
    {
        public Transform root, head;
        public SpriteRenderer[] petals;
        public float[] petalSize;          // each petal's own size, so no two flowers are drawn alike
        public SpriteRenderer centre;
        public float shown = 1f;           // the fill the picture shows (eases toward the real fill)
        public float bounce;               // seconds left of the refill bounce
        public bool hold;                  // waits for its turn to bloom (BloomOneByOne): the picture does not fill yet
        public float fallStart = -1f;      // Time.time the wilted head started to fall, or -1
        public bool gone;
    }

    /// One meter per open order, at the given world position (each slot's bubble root decides where)
    public static void Show(OrderSystem.ActiveOrder order, Vector3 position)
    {
        Hide(order);
        var go = new GameObject("PatienceMeter" + order.slot);
        go.transform.position = position;
        go.transform.localScale = Vector3.one * Scale;
        var m = go.AddComponent<PatienceMeter>();
        m.order = order;
        m.Build();
        meters[order] = m;
    }

    public static void Hide(OrderSystem.ActiveOrder order)
    {
        if (order != null && meters.TryGetValue(order, out var m))
        {
            if (m != null) Destroy(m.gameObject);
            meters.Remove(order);
        }
    }

    public static void HideAll()
    {
        foreach (var m in meters.Values) if (m != null) Destroy(m.gameObject);
        meters.Clear();
    }

    /// An item was served: the flower that was draining is full again (OrderSystem already gave the time back)
    public static void OnItemServed(OrderSystem.ActiveOrder order)
    {
        if (order != null && meters.TryGetValue(order, out var m) && m != null) m.Refill();
    }

    float holdUntil;

    /// A candy is on its way (CandyEffect, 11 December 2026). The order's time is given at the tap; the flowers that are
    /// not whole keep their picture for at most `seconds`, until the candy lands (BloomOneByOne or ReleaseFlowers).
    public static void HoldFlowers(OrderSystem.ActiveOrder order, float seconds)
    {
        if (order == null || !meters.TryGetValue(order, out var m) || m == null) return;
        m.holdUntil = Time.time + seconds;
        foreach (var f in m.flowers) if (f.shown < 0.98f) f.hold = true;
    }

    /// The held flowers come back one after another, left to right, each with its bounce, its sparks and a pop that climbs
    public static void BloomOneByOne(OrderSystem.ActiveOrder order)
    {
        if (order != null && meters.TryGetValue(order, out var m) && m != null) { m.holdUntil = Time.time + 1f; m.StartCoroutine(m.Bloom()); }
    }

    /// The held flowers come back together (the shipped look: one bounces)
    public static void ReleaseFlowers(OrderSystem.ActiveOrder order)
    {
        if (order == null || !meters.TryGetValue(order, out var m) || m == null) return;
        foreach (var f in m.flowers) f.hold = false;
        m.Refill();
    }

    /// Where an order's flower row is (the candy's effects aim near it when there is no customer picture)
    public static bool TryRowPosition(OrderSystem.ActiveOrder order, out Vector3 at)
    {
        at = Vector3.zero;
        if (order == null || !meters.TryGetValue(order, out var m) || m == null) return false;
        at = m.transform.position; return true;
    }

    System.Collections.IEnumerator Bloom()
    {
        var step = 0;
        for (var i = 0; i < flowers.Length; i++)
        {
            var f = flowers[i];
            if (!f.hold) continue;
            f.hold = false; f.shown = Mathf.Max(f.shown, 0.6f); f.bounce = 0.45f;
            StartCoroutine(Sparkle(f.root.position));
            CandyEffect.Pop(1f + 0.18f * step); step++;
            yield return new WaitForSeconds(CandyEffect.BloomStep);
        }
    }

    /// Patience as fills per flower, 1 = fresh, 0 = gone, from the order's time left
    static float Fill(OrderSystem.ActiveOrder o, int i, int count)
    {
        var total = Mathf.Max(o.displayTime, 0.01f);
        var per = total / count;
        return Mathf.Clamp01((o.timer - i * per) / per);
    }

    void Build()
    {
        LoadPainted(); PickKind();
        flowers = new Flower[Flowers]; slots = flowers.Length;
        for (var i = 0; i < flowers.Length; i++) flowers[i] = MakeFlower(i);
    }

    Vector3 SlotPlace(int i) => new Vector3((i - (slots - 1) / 2f) * Spacing, 0f, 0f);

    Flower MakeFlower(int i)
    {
        var hand = painted || kind != "daisy";   // painted petals get the hand-drawn turn and size
        var f = new Flower();
        f.root = new GameObject("Flower" + i).transform;
        f.root.SetParent(transform, false);
        f.root.localPosition = SlotPlace(i);
        f.head = new GameObject("Head").transform;
        f.head.SetParent(f.root, false);
        f.head.localPosition = new Vector3(0f, 0.04f, 0f);
        f.petals = new SpriteRenderer[petalCount];
        f.petalSize = new float[petalCount];
        var rng = new System.Random(order != null ? order.slot * 31 + i * 7 : i);   // a hand-drawn daisy: every petal turned and sized a little differently
        for (var k = 0; k < petalCount; k++)
        {
            var angle = 90f - 360f / petalCount * k;
            var p = new GameObject("Petal" + k);
            p.transform.SetParent(f.head, false);
            var rad = angle * Mathf.Deg2Rad;
            p.transform.localPosition = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f) * petalRadius;
            var turn = hand ? (float)(rng.NextDouble() * 14.0 - 7.0) : 0f;
            f.petalSize[k] = hand ? 0.92f + (float)rng.NextDouble() * 0.16f : 1f;
            p.transform.localRotation = Quaternion.Euler(0f, 0f, angle - 90f + turn);
            var sr = p.AddComponent<SpriteRenderer>();
            sr.sprite = kindPetal != null ? kindPetal : PetalSprite(); sr.sortingOrder = 5;
            f.petals[k] = sr;
        }
        var c = new GameObject("Centre");
        c.transform.SetParent(f.head, false);
        f.centre = c.AddComponent<SpriteRenderer>();
        f.centre.sprite = kindCentre != null ? kindCentre : CentreSprite(); f.centre.sortingOrder = 6;
        f.centre.color = hand ? Color.white : new Color(1f, 0.82f, 0.25f);
        return f;
    }

    /// Room for one more flower at the right end: the row slides over, and `world` is where the new one will stand.
    /// False when the order has no meter.
    public static bool MakeRoom(OrderSystem.ActiveOrder order, out Vector3 world)
    {
        world = Vector3.zero;
        if (order == null || !meters.TryGetValue(order, out var m) || m == null) return false;
        m.slots = m.flowers.Length + 1; m.StartCoroutine(m.Slide());
        world = m.transform.TransformPoint(m.SlotPlace(m.flowers.Length) + new Vector3(0f, 0.04f, 0f));
        return true;
    }

    System.Collections.IEnumerator Slide()
    {
        var from = new Vector3[flowers.Length]; for (var i = 0; i < flowers.Length; i++) from[i] = flowers[i].root.localPosition;
        for (var t = 0f; t < 1f; t += Time.unscaledDeltaTime / 0.3f)
        {
            var k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));
            for (var i = 0; i < from.Length && i < flowers.Length; i++) flowers[i].root.localPosition = Vector3.Lerp(from[i], SlotPlace(i), k);
            yield return null;
        }
        for (var i = 0; i < flowers.Length; i++) flowers[i].root.localPosition = SlotPlace(i);
    }

    /// One more flower on this order's meter, fresh, with the refill's bounce and sparkle (the order's time is
    /// OrderSystem.GrantExtraFlower's part)
    public static void AddFlower(OrderSystem.ActiveOrder order)
    {
        if (order == null || !meters.TryGetValue(order, out var m) || m == null) return;
        var grown = new Flower[m.flowers.Length + 1]; m.flowers.CopyTo(grown, 0);
        m.slots = grown.Length; var f = m.MakeFlower(grown.Length - 1); grown[grown.Length - 1] = f; m.flowers = grown;
        for (var i = 0; i < grown.Length; i++) grown[i].root.localPosition = m.SlotPlace(i);
        f.bounce = 0.45f; m.StartCoroutine(m.Sparkle(f.root.position));
    }

    /// The size of one flower in world units, tip to tip (for a card's flower that flies onto the meter)
    public static float FlowerWorldSize(Sprite petal) => 2f * (0.115f + (petal != null ? petal.bounds.extents.y : 0.1f)) * Scale;

    /// The day 1 lesson shows the flowers off while it explains patience (owner, 29 November 2026: "glow or highlight
    /// or bounce the flowers when explaining about patience"): while this is on they hop one after the other, each
    /// over a soft warm light. Off again: as they were.
    public bool Flaunt;
    private bool flaunting; private SpriteRenderer[] halos;
    private static Sprite haloSprite;
    private static Sprite Halo()
    {
        if (haloSprite != null) return haloSprite;
        const int n = 64; var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
        var px = new Color32[n * n];
        for (var y = 0; y < n; y++) for (var x = 0; x < n; x++)
        {
            var d = Mathf.Sqrt((x + 0.5f - n / 2f) * (x + 0.5f - n / 2f) + (y + 0.5f - n / 2f) * (y + 0.5f - n / 2f)) / (n / 2f);
            var a = Mathf.Clamp01(1f - d); px[y * n + x] = new Color(1f, 1f, 1f, a * a);   // bright in the middle, gone at the rim
        }
        tex.SetPixels32(px); tex.Apply();
        haloSprite = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
        return haloSprite;
    }

    void ShowOff()
    {
        if (Flaunt && !flaunting)
        {
            flaunting = true; halos = new SpriteRenderer[flowers.Length];
            for (var i = 0; i < flowers.Length; i++)
            {
                var h = new GameObject("Halo"); h.transform.SetParent(flowers[i].root, false); h.transform.localPosition = new Vector3(0f, 0.04f, 0f); h.transform.localScale = Vector3.one * 1.15f;
                var sr = h.AddComponent<SpriteRenderer>(); sr.sprite = Halo(); sr.sortingOrder = 4;   // under the petals (5)
                if (flowers[i].centre != null) sr.sortingLayerID = flowers[i].centre.sortingLayerID;
                halos[i] = sr;
            }
        }
        else if (!Flaunt && flaunting)
        {
            flaunting = false;
            if (halos != null) foreach (var h in halos) if (h != null) Destroy(h.gameObject);
            halos = null;
            foreach (var f in flowers) if (f != null && f.head != null && f.fallStart < 0f) f.head.localPosition = new Vector3(0f, 0.04f, 0f);
        }
    }

    void Update()
    {
        if (order == null || !order.active) return;
        ShowOff();
        sway += Time.deltaTime;
        for (var i = 0; i < flowers.Length; i++)
        {
            var f = flowers[i];
            var target = Fill(order, i, flowers.Length);
            // the picture eases toward the real fill: a slow wilt, a quick fill-up
            if (f.hold && Time.time > holdUntil) f.hold = false;   // never stuck: the picture catches up by itself
            if (!f.hold) f.shown = target > f.shown ? Mathf.MoveTowards(f.shown, target, Time.deltaTime * 3f) : Mathf.MoveTowards(f.shown, target, Time.deltaTime * 1.2f);
            var s = f.shown;
            if (s > 0.02f) { f.gone = false; f.fallStart = -1f; }

            // petals fade one after another from the top as the flower drains; the head droops and dulls
            for (var k = 0; k < f.petals.Length; k++)
            {
                var pf = Mathf.Clamp01((s - (float)k / f.petals.Length) * f.petals.Length);   // this petal's own fill
                var tint = Mathf.Lerp(0.72f, 1f, s);                   // dull as it wilts
                f.petals[k].color = new Color(tint, tint, tint * 0.98f, 0.25f + 0.75f * pf);
                f.petals[k].transform.localScale = Vector3.one * (0.75f + 0.25f * pf) * f.petalSize[k];
            }
            f.centre.color = (painted || kind != "daisy") ? Color.Lerp(new Color(0.78f, 0.68f, 0.52f), Color.white, s) : Color.Lerp(new Color(0.75f, 0.6f, 0.35f), new Color(1f, 0.82f, 0.25f), s);
            var droop = Mathf.Lerp(-42f, 0f, Mathf.SmoothStep(0f, 1f, s));             // head leans over as it wilts
            var alive = Mathf.Sin(sway * 2.2f + i * 1.3f) * 3f * s;                      // a gentle sway while fresh
            f.head.localRotation = Quaternion.Euler(0f, 0f, droop + alive);
            var scale = 1f;
            if (f.bounce > 0f)
            {
                f.bounce -= Time.deltaTime;
                scale = 1f + 0.35f * Mathf.Sin(Mathf.Clamp01(f.bounce / 0.45f) * Mathf.PI);   // pop and settle
            }
            if (flaunting && s > 0.02f)
            {
                var hop = Mathf.Max(0f, Mathf.Sin(Time.unscaledTime * 6.5f - i * 1.15f));   // one after the other
                scale *= 1f + 0.30f * hop; f.head.localPosition = new Vector3(0f, 0.04f + 0.13f * hop, 0f);
                if (halos != null && halos[i] != null) halos[i].color = new Color(1f, 0.93f, 0.55f, 0.45f + 0.45f * hop);
            }
            f.head.localScale = Vector3.one * scale * Mathf.Lerp(0.8f, 1f, s);

            // a flower that is all gone drops its head and fades out
            if (s <= 0.02f && !f.gone)
            {
                if (f.fallStart < 0f) f.fallStart = Time.time;
                var t = (Time.time - f.fallStart) / FallSeconds;
                f.head.localPosition = new Vector3(0f, 0.04f - 0.35f * t, 0f);
                var a = 1f - Mathf.Clamp01(t);
                foreach (var p in f.petals) { var c = p.color; c.a *= a; p.color = c; }
                var cc = f.centre.color; cc.a = a; f.centre.color = cc;
                if (t >= 1f) f.gone = true;
            }
            else if (s > 0.02f) f.head.localPosition = new Vector3(0f, 0.04f, 0f);
            if (f.gone)   // a flower that has dropped stays gone (owner, 28 November 2026: "don't show faded flowers"; the petal
            {             // loop above set it back to 25 % every frame after its fall, a ghost flower)
                foreach (var p in f.petals) { var c = p.color; c.a = 0f; p.color = c; }
                var gc = f.centre.color; gc.a = 0f; f.centre.color = gc;
            }
        }
    }

    /// The draining flower pops back to full with a little sparkle
    void Refill()
    {
        if (order == null) return;
        for (var i = flowers.Length - 1; i >= 0; i--)
        {
            var f = flowers[i];
            var target = Fill(order, i, flowers.Length);
            if (target >= 0.999f && f.shown < 0.98f)
            {
                f.bounce = 0.45f;
                f.shown = Mathf.Max(f.shown, 0.6f);
                StartCoroutine(Sparkle(f.root.position));
                break;
            }
        }
    }

    System.Collections.IEnumerator Sparkle(Vector3 at)
    {
        var sparks = new List<Transform>();
        for (var k = 0; k < 6; k++)
        {
            var g = new GameObject("Spark");
            g.transform.SetParent(transform, true);
            g.transform.position = at;
            var sr = g.AddComponent<SpriteRenderer>(); sr.sprite = SparkSprite(); sr.sortingOrder = 7; sr.color = new Color(1f, 0.95f, 0.6f);
            sparks.Add(g.transform);
        }
        var t = 0f;
        while (t < 0.5f)
        {
            t += Time.deltaTime;
            var k = 0;
            foreach (var s in sparks)
            {
                if (s == null) continue;
                var a = k * 60f * Mathf.Deg2Rad; k++;
                s.position = at + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * (0.18f + 0.35f * t);
                s.localScale = Vector3.one * (1f - t / 0.5f) * 0.9f;
            }
            yield return null;
        }
        foreach (var s in sparks) if (s != null) Destroy(s.gameObject);
    }

    /// The painted petal and centre from Resources/Patience when they are there (then `painted` is true)
    static void LoadPainted()
    {
        if (triedPainted) return;
        triedPainted = true;
        var p = Resources.Load<Sprite>("Patience/petal");
        var c = Resources.Load<Sprite>("Patience/centre");
        painted = p != null && c != null;
        if (painted) { petalSprite = p; centreSprite = c; }
    }

    static Sprite PetalSprite()
    {
        LoadPainted();
        if (petalSprite != null) return petalSprite;
        const int w = 20, h = 34;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
        var px = new Color[w * h];
        for (var y = 0; y < h; y++)
        for (var x = 0; x < w; x++)
        {
            var dx = (x + 0.5f - w / 2f) / (w / 2f);
            var dy = (y + 0.5f - h / 2f) / (h / 2f);
            var d = dx * dx + dy * dy;
            var a = Mathf.Clamp01((1f - d) * 6f);
            var rim = d > 0.72f ? 0.86f : 1f;                        // a slightly darker rim, like the painted petals
            px[y * w + x] = new Color(1f * rim, 0.98f * rim, 0.92f * rim, a);
        }
        tex.SetPixels(px); tex.Apply();
        petalSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
        return petalSprite;
    }

    static Sprite CentreSprite()
    {
        LoadPainted();
        if (centreSprite != null) return centreSprite;
        const int n = 18;
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
        var px = new Color[n * n];
        for (var y = 0; y < n; y++)
        for (var x = 0; x < n; x++)
        {
            var dx = (x + 0.5f - n / 2f) / (n / 2f);
            var dy = (y + 0.5f - n / 2f) / (n / 2f);
            var d = Mathf.Sqrt(dx * dx + dy * dy);
            var a = Mathf.Clamp01((1f - d) * 7f);
            var shade = d > 0.75f ? 0.8f : 1f;
            px[y * n + x] = new Color(shade, shade, shade, a);        // tinted by the renderer colour
        }
        tex.SetPixels(px); tex.Apply();
        centreSprite = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f);
        return centreSprite;
    }

    static Sprite SparkSprite()
    {
        if (sparkSprite != null) return sparkSprite;
        const int n = 10;
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
        var px = new Color[n * n];
        for (var y = 0; y < n; y++)
        for (var x = 0; x < n; x++)
        {
            var dx = Mathf.Abs(x + 0.5f - n / 2f) / (n / 2f); var dy = Mathf.Abs(y + 0.5f - n / 2f) / (n / 2f);
            var a = Mathf.Clamp01(1f - Mathf.Min(dx + dy * 3f, dy + dx * 3f));   // a little four-point star
            px[y * n + x] = new Color(1f, 1f, 1f, a);
        }
        tex.SetPixels(px); tex.Apply();
        sparkSprite = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f);
        return sparkSprite;
    }
}
