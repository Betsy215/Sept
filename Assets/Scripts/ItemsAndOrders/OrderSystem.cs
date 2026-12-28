using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using System.Linq;

[System.Serializable]
public class OrderItem
{
    public string foodType;
    public GameObject displayPrefab; // Prefab to show in the order display
}

/// Orders of the customers at the counter. Since 12 October 2026 up to two customers can wait at once, each with
/// an order of their own (slot 0 and slot 1), so a second customer may arrive while the first is being served.
/// A tap on a food serves the oldest open order that still needs that food. Every order keeps its own timer,
/// tip multiplier and points. Slot 0 uses the scene's bubble objects and OrderContainer; slot 1 uses clones of them.
/// With maxConcurrentOrders = 1 (the tutorial) everything behaves and looks as before.
public class OrderSystem : MonoBehaviour
{
    [Header("Level Settings - Updated by LevelManager")]
    public int ordersPerLevel = 3; // Configurable orders for current level

    public float orderDisplayTime = 5f; // How long each order is shown

    [Tooltip("Fraction of orderDisplayTime that must still be remaining when an order is completed for it to count as 'perfect' (plays the perfect-order sound). 0.5 = at least half the time left. Orders finished later play the normal order-done sound.")]
    [Range(0f, 1f)]
    public float perfectTimeFraction = 0.5f;

    public float timeBetweenOrders = 2f; // Time between orders
    public int minOrderItems = 1; // Minimum items in an order
    public int maxOrderItems = 4; // Maximum items in an order

    [Tooltip("Delay for deferred order system initialization")]
    public float systemInitializationDelay = 0.1f;

    private int ordersCompleted = 0;

    /// Orders finished or expired so far this day (read by DayNightTint).
    public int OrdersCompleted => ordersCompleted;
    // The day's customers by how their order closed (owner, 14 November 2026: the stars come from these, see StarRule)
    private int customersServed, customersLost;
    public int CustomersServed => customersServed;   // got the whole order
    /// Served while the clock stood still (day 1's lesson): left out of the hen's "pace so far", or its guess of the
    /// customers still to come is several times too high (review, 29 November 2026).
    public int ServedWhileFrozen { get; private set; }
    public int CustomersLost => customersLost;       // left with nothing, or with only part of it
    private int customersLostPartly;
    public int CustomersLostPartly => customersLostPartly;   // of the lost: those who got part of their order (the testers' receipt line)

    [Header("Two customers (12 October 2026)")]
    [Tooltip("How many customers can wait with an order at the same time: 2 in play, 1 in the tutorial")]
    public int maxConcurrentOrders = 2;
    [Tooltip("Where slot 0's bubbles and icons move when two customers can wait (the scene places them for one customer at the right)")]
    // The bubble's centre sits at root + scale * (-1.11, 2.14): these roots put the bubbles over the customers
    // (x 1.2 and -0.5, CustomerManager.twoSlotCustomerX + 1) with their centres at y 2.95, under the corner buttons (owner 13 October, layout D)
    public Vector2 slot0BubbleOffset = new Vector2(1.92f, 1.5f);    // y 1.5: bubbles just over the people's heads (owner, 13 October: closer to the people, people a little higher)
    public Vector2 slot1BubbleOffset = new Vector2(0.22f, 1.5f);
    [Tooltip("Scale of each bubble set when two customers can wait")]
    public float twoSlotBubbleScale = 0.65f;   // 0.7 bubbles 1.7 apart would touch; at 0.85 they reached the top buttons

    [Header("Order Display UI")] public Text orderProgressText; // "Orders: 2/3"
    public Transform orderContainer; // Parent object to hold order items
    public Text orderTitleText; // Text showing "Order:" or similar
    public Text orderTimerText; // Text showing remaining time

    [Header("Available Food Items")]
    public OrderItem[] availableFoods = new OrderItem[4]; // Burger, Fries, Drink, Dessert

    [Header("Layout Settings")] public float itemSpacing = 1.5f; // Space between order items (used for both layouts)
    public Vector3 singleColumnStartPosition = Vector3.zero; // Starting position for 1-2 item orders
    public Vector3 twoColumnStartPosition = Vector3.zero;

    [Header("References")] public ScoreManager scoreManager; // Reference to get the final score
    public LevelManager levelManager; // Reference to level manager

    [Header("Customer Integration")] public CustomerManager customerManager; // Reference to customer manager

    [Header("Audio")] public AudioSource audioSource;
    public AudioClip itemServedSound;
    /// The speed of the order being handed over right now (OK, Nice, Perfect); None outside that moment
    public static SimpleScorePopup.TipLevel ServedLevel = SimpleScorePopup.TipLevel.None;

    [Header("Debug Settings")] public bool enableDebugLogs = true;

    // ADD THESE LINES:
    [Header("Speech Bubbles - Different Sizes")] [Tooltip("Speech bubble for 1 item orders")]
    public GameObject speechBubble1;

    [Tooltip("Speech bubble for 2 item orders")]
    public GameObject speechBubble2;

    [Tooltip("Speech bubble for 3 item orders")]
    public GameObject speechBubble3;

    [Tooltip("Speech bubble for 4 item orders")]
    public GameObject speechBubble4;

    /// Patience read by PatienceMeter: an order's seconds left and full time (per order since 12 October).
    public float RemainingTime => orders.Count > 0 ? orders[0].timer : 0f;
    public float TotalTime => orders.Count > 0 ? orders[0].displayTime : orderDisplayTime;
    public bool OrderActive => orders.Count > 0;
    /// Petals on the daisy for the next customer's order (set by CustomerManager; kept for the single-customer path).
    [System.NonSerialized] public int patiencePetals;

    // NEW: Class to track individual order items (for multiple quantities)
    [System.Serializable]
    public class OrderItemInstance
    {
        public string foodType;
        public GameObject displayObject;
        public bool isServed = false;
        public string variant;      // ice cream: the scoops' letters, sorted (count and flavours; owner, 17 October)

        public OrderItemInstance(string type, GameObject display)
        {
            foodType = type;
            displayObject = display;
            isServed = false;
        }
    }

    /// One customer's open order
    public class ActiveOrder
    {
        public int slot;
        public CustomerController customer;
        public readonly List<OrderItemInstance> items = new List<OrderItemInstance>();
        public readonly List<GameObject> displayObjects = new List<GameObject>();
        public readonly List<Coroutine> serveEffects = new List<Coroutine>();
        public float timer, displayTime, tipMultiplier = 1f, basePoints, startedAt;
        public int petals;
        public bool active;
        public bool hadCustomer;                 // opened for a customer (false on the original no-customer flow)
        public bool thinking; public float thinkLeft; public GameObject thinkDots;   // the customer is still choosing (20 November 2026)
        public bool AllServed => items.TrueForAll(i => i.isServed);
        public bool Needs(string food) => items.Exists(i => !i.isServed && i.foodType == food);
        public bool Needs(string food, string variant) => items.Exists(i => !i.isServed && i.foodType == food && (variant == null || i.variant == variant));
    }

    /// The bubble objects and icon container of one slot
    private class SlotVisuals
    {
        public Transform root;
        public GameObject bubble1, bubble2, bubble4;
        public Transform container;
    }

    private readonly List<ActiveOrder> orders = new List<ActiveOrder>();   // open orders, oldest first
    private SlotVisuals[] slots;
    private bool layoutForTwo;

    private Coroutine orderCycleCoroutine;

    // Cache for active food types
    private List<string> activeFoodTypes = new();

    // Flow control variables
    private bool isUsingCustomerFlow = false;
    private bool isInitialized = false;

    // Guard so Start/OnEnable/InitializeForCustomerFlow only run initialization once per enable cycle
    private bool hasInitializedSinceEnable = false;

    private void Start()
    {
        InitializeOrderSystem();
    }

    private void OnEnable()
    {
        // Reset when re-enabled by LevelManager: no order survives a level change
        ordersCompleted = 0;
        customersServed = 0; customersLost = 0; customersLostPartly = 0; ServedWhileFrozen = 0;
        foreach (var o in orders.ToArray()) { PatienceMeter.Hide(o); ClearOrderDisplay(o); if (slots != null) SetBubble(slots[o.slot], 0); }
        orders.Clear();
        hasInitializedSinceEnable = false;
        InitializeOrderSystem();
    }

    private void OnDisable()
    {
        // Allow a fresh initialization when re-enabled (level settings may have changed)
        hasInitializedSinceEnable = false;
    }

    private void OnDestroy()
    {
        PatienceMeter.HideAll();   // no meter entry survives the scene
    }

    private void InitializeOrderSystem()
    {
        // Idempotent: Start, OnEnable and InitializeForCustomerFlow may all call this in the same enable cycle
        if (hasInitializedSinceEnable)
        {
            DebugLog("OrderSystem already initialized for this enable cycle - skipping duplicate initialization");
            return;
        }

        hasInitializedSinceEnable = true;

        // Determine which flow to use
        isUsingCustomerFlow = customerManager != null;

        // Update active food types based on current level
        UpdateActiveFoodTypes();

        BuildSlots();
        ApplyLayout();

        // Update order progress display
        UpdateOrderProgress();

        isInitialized = true;

        DebugLog(
            $"OrderSystem initialized. Flow: {(isUsingCustomerFlow ? "Customer-Integrated" : "Original")}, Orders per level: {ordersPerLevel}, slots: {maxConcurrentOrders}");
    }

    // NEW: Initialize for customer flow without starting cycle
    public void InitializeForCustomerFlow()
    {
        DebugLog("Initializing OrderSystem for customer flow");
        InitializeOrderSystem();
        ApplyLayout();   // the tutorial may have set maxConcurrentOrders after the first initialization
    }

    /// Slot 0 = the scene's bubbles and container, gathered under one root; slot 1 = clones of them under a second root.
    private void BuildSlots()
    {
        if (slots != null) return;
        var s0 = new SlotVisuals { root = new GameObject("OrderSlot0").transform };
        s0.root.SetParent(transform.parent, false);
        s0.root.position = Vector3.zero;
        if (speechBubble1 != null) speechBubble1.transform.SetParent(s0.root, true);
        if (speechBubble2 != null) speechBubble2.transform.SetParent(s0.root, true);
        if (speechBubble4 != null) speechBubble4.transform.SetParent(s0.root, true);
        if (orderContainer != null) orderContainer.SetParent(s0.root, true);
        foreach (var b in new[] { speechBubble1, speechBubble2, speechBubble4 }) PlaceGlassBubble(b);
        s0.bubble1 = speechBubble1; s0.bubble2 = speechBubble2; s0.bubble4 = speechBubble4; s0.container = orderContainer;

        var s1 = new SlotVisuals { root = new GameObject("OrderSlot1").transform };
        s1.root.SetParent(transform.parent, false);
        s1.root.position = Vector3.zero;
        s1.bubble1 = CloneUnder(speechBubble1, s1.root);
        s1.bubble2 = CloneUnder(speechBubble2, s1.root);
        s1.bubble4 = CloneUnder(speechBubble4, s1.root);
        if (orderContainer != null)
        {
            var c = new GameObject("OrderContainer1").transform;
            c.SetParent(s1.root, false);
            c.position = orderContainer.position;
            c.localScale = orderContainer.lossyScale;
            s1.container = c;
        }
        slots = new[] { s0, s1 };
    }

    /// The G1 glass bubbles (owner, 26 November 2026: "use G1 ... make it more compact, so we can resize the bubble to be
    /// smaller, but don't change the items image size"; then "the trail under each bubble ... wrap it more horizontal so it
    /// takes less height, then move bubble closer to the customer"; "order bubbles look good, ship it"). The pictures
    /// (Assets/Images/1bubble, bubble2, bubble3; painted by Store/bubble_2026-11-26/paint_compact.py ROUND=2) are 200 pixels
    /// per unit and drawn at scale 1; the body's middle is 0.095 above the picture's middle and sits on the middle of the
    /// foods (one food every 0.82, itemSpacing in the scene). In the bubble root's space.
    private static readonly Dictionary<string, Vector3> GlassBubbleSpot = new Dictionary<string, Vector3>
    {
        { "1bubble", new Vector3(-1.05f, 2.605f, 0f) }, { "bubble2", new Vector3(-1.05f, 2.195f, 0f) }, { "bubble3", new Vector3(-1.15f, 2.195f, 0f) }
    };
    private static void PlaceGlassBubble(GameObject bubble)
    {
        var sr = bubble != null ? bubble.GetComponent<SpriteRenderer>() : null;
        if (sr == null || sr.sprite == null || !GlassBubbleSpot.TryGetValue(sr.sprite.name, out var at)) return;
        var z = bubble.transform.localPosition.z;
        bubble.transform.localPosition = new Vector3(at.x, at.y, z);
        bubble.transform.localScale = Vector3.one;
        sr.color = Color.white;   // the old line art was tinted grey; the glass is painted in its own colours
        // since 27 November 2026 the pictures are K3: the glass inside a scalloped biscuit rim with a white piped icing
        // line (owner: "use K3 for bubbles, ship it"; Store/bubble_2026-11-26/paint_cookierim.py), same canvas and place
    }

    /// Each food sits in the middle of its spot by its drawn part (the pictures' empty edges are not even): the drawn
    /// part's middle measured from the picture's middle, in the order container's units
    private static readonly Dictionary<string, Vector2> FoodCentre = new Dictionary<string, Vector2>
    {
        { "Choux", new Vector2(0.01f, 0.04f) }, { "Juice", new Vector2(0.01f, -0.01f) }, { "Bread", new Vector2(0.02f, 0f) },
        { "Cake", new Vector2(0.01f, -0.01f) }, { "Coffee", new Vector2(0.04f, -0.06f) }, { "Coconut", new Vector2(0.01f, 0.02f) }
    };

    private static GameObject CloneUnder(GameObject original, Transform root)
    {
        if (original == null) return null;
        var clone = Instantiate(original, root);          // same local position under a root at the origin = same place
        clone.name = original.name + "_1";
        clone.SetActive(false);
        return clone;
    }

    /// One customer: the bubbles stay where the scene puts them. Two: each slot's set moves up beside its customer.
    private void ApplyLayout()
    {
        if (slots == null) return;
        var two = maxConcurrentOrders > 1;
        if (two == layoutForTwo && slots[0].root.position == (two ? (Vector3)slot0BubbleOffset : Vector3.zero)) return;
        layoutForTwo = two;
        slots[0].root.position = two ? (Vector3)slot0BubbleOffset : Vector3.zero;
        slots[1].root.position = two ? (Vector3)slot1BubbleOffset : Vector3.zero;
        var k = two ? twoSlotBubbleScale : 1f;
        slots[0].root.localScale = Vector3.one * k;
        slots[1].root.localScale = Vector3.one * k;
    }

    /// The bubble sits over its customer: centred on the customer, its bottom just above the head, whatever the
    /// customer's height or the bubble's size (owner, 13 October). With two slots the whole set (bubble, icons) moves.
    [Tooltip("Gap between the customer's head and the bubble's lowest point (its tail), world units; negative overlaps")]
    public float bubbleGapAboveHead = 0f;
    [Tooltip("Transparent rows above the head in every customer picture (Store/artkit/rim0.py pads 40 px), so the bubble can sit on the real head")]
    public float customerCanvasPadPx = 40f;
    private void PlaceBubbleOverCustomer(SlotVisuals s, CustomerController customer)
    {
        // with one customer too (owner, 27 November 2026: "in tutorial, show the bubble the regular way instead of far away
        // from customer"): the small glass bubble no longer reached down to the customer from the scene's fixed place
        if (customer == null) return;
        var b = s.bubble1 != null && s.bubble1.activeSelf ? s.bubble1 : s.bubble2 != null && s.bubble2.activeSelf ? s.bubble2 : s.bubble4;
        var cr = customer.GetComponentInChildren<SpriteRenderer>();
        if (b == null || cr == null) return;
        // the whole bubble: body, tail dots and icons together
        var rs = b.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return;
        if (!layoutForTwo) s.root.localScale = Vector3.one;   // one customer at a time: full size unless it would not fit (below)
        var bb = rs[0].bounds;
        foreach (var r in rs) bb.Encapsulate(r.bounds);
        var cb = cr.bounds;
        var headTop = cb.max.y - (cr.sprite != null ? customerCanvasPadPx * cb.size.y / cr.sprite.rect.height : 0f);
        // One customer at a time (day 1): a full-size customer with a full-size two-item bubble put the patience flowers
        // past the top of the screen (review, 29 November 2026; the Girl's flowers were cut in half). Shrink the set just
        // enough to keep bubble and flowers under the top safe area, never below the two-customer size.
        var cam = Camera.main;
        if (!layoutForTwo && cam != null && cam.orthographic && Screen.height > 0)
        {
            var inset = (Screen.height - Screen.safeArea.yMax) / Screen.height * 2f * cam.orthographicSize;
            var limit = cam.transform.position.y + cam.orthographicSize - inset - 0.06f;
            const float flowersAbove = 0.2f;   // the flowers stand on the bubble's top edge, about this much above it
            var room = limit - flowersAbove - (headTop + bubbleGapAboveHead);
            if (bb.size.y > room && bb.size.y > 0.01f)
            {
                s.root.localScale = Vector3.one * Mathf.Clamp(room / bb.size.y, twoSlotBubbleScale, 1f);
                bb = rs[0].bounds;
                foreach (var r in rs) bb.Encapsulate(r.bounds);
            }
        }
        var delta = new Vector3(cb.center.x - bb.center.x, headTop + bubbleGapAboveHead - bb.min.y, 0f);
        s.root.position += delta;
    }

    /// Width of the biggest bubble (four items) at the two-slot scale, world units. CustomerManager spaces the two
    /// customers from it so the margins left, between and right of two big bubbles are equal (owner, 13 October).
    public float TwoSlotBigBubbleWidth()
    {
        var b = speechBubble4 != null ? speechBubble4 : speechBubble2 != null ? speechBubble2 : speechBubble1;
        var sr = b != null ? b.GetComponentInChildren<SpriteRenderer>(true) : null;
        if (sr == null || sr.sprite == null) return 2f;
        var w = sr.sprite.bounds.size.x * sr.transform.lossyScale.x;
        if (slots != null && slots[0].root != null) w /= Mathf.Max(0.01f, slots[0].root.localScale.x);   // without the root's current scale
        return w * twoSlotBubbleScale;
    }

    /// The patience flowers sit centred over whichever bubble is showing, on its top edge, whatever its size
    /// (owner, 13 October). Falls back to the fixed offset when the bubble has no renderer.
    private Vector3 MeterPosition(SlotVisuals s)
    {
        var b = s.bubble1 != null && s.bubble1.activeSelf ? s.bubble1 : s.bubble2 != null && s.bubble2.activeSelf ? s.bubble2 : s.bubble4;
        var r = b != null ? b.GetComponentInChildren<Renderer>() : null;
        if (r == null) return s.root.TransformPoint(PatienceMeter.WorldPosition);
        var bounds = r.bounds;
        return new Vector3(bounds.center.x, bounds.max.y - 0.04f, 0f);
    }

    private void SetBubble(SlotVisuals s, int itemCount)
    {
        if (s.bubble1 != null) s.bubble1.SetActive(false);
        if (s.bubble2 != null) s.bubble2.SetActive(false);
        if (s.bubble4 != null) s.bubble4.SetActive(false);
        if (itemCount <= 0) return;
        var b = itemCount == 1 ? s.bubble1 : itemCount == 2 ? s.bubble2 : s.bubble4;
        if (b == null) b = s.bubble4;
        if (b != null) b.SetActive(true);
    }

    private void UpdateActiveFoodTypes()
    {
        activeFoodTypes.Clear();

        if (levelManager != null)
        {
            // CHANGED: Get individual serveable items instead of trays
            var activeItems = levelManager.GetActiveServeableItems();

            foreach (var item in activeItems)
                if (item != null && !string.IsNullOrEmpty(item.GetFoodType()))
                    // Only add if we have a matching OrderItem for this food type
                    if (HasOrderItemForFoodType(item.GetFoodType()))
                        activeFoodTypes.Add(item.GetFoodType());
        }

        // Fallback: if no active food types found, use all available foods
        if (activeFoodTypes.Count == 0)
        {
            DebugLog("No active food types found! Using all available foods as fallback.", true);
            foreach (var item in availableFoods)
                if (item != null && !string.IsNullOrEmpty(item.foodType))
                    activeFoodTypes.Add(item.foodType);
        }

        DebugLog($"Active food types for orders: {string.Join(", ", activeFoodTypes)}");
    }

    private bool HasOrderItemForFoodType(string foodType)
    {
        return System.Array.Exists(availableFoods, item =>
            item != null && item.foodType == foodType);
    }

    private void Update()
    {
        if (orders.Count == 0 || freezeTimer) return;
        // oldest first; expiring one may remove it from the list, so walk a copy
        foreach (var o in orders.ToArray())
        {
            if (!o.active) continue;
            if (o.thinking) { Think(o); continue; }   // patience starts when the order shows
            o.timer -= Time.deltaTime;
            if (o.timer <= 0f)
            {
                Debug.Log($"Order timer is over, expired (slot {o.slot})");
                ExpireOrder(o);
            }
        }
    }

    // ---- thinking before the order shows ----
    public static float ThinkSeconds = 2f;   // owner, 20 November 2026: "Longer: 2 seconds"
    private static Sprite dotSprite;
    private static Sprite DotSprite()
    {
        if (dotSprite != null) return dotSprite;
        const int n = 48; var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear }; var px = new Color[n * n];
        for (var y = 0; y < n; y++) for (var x = 0; x < n; x++) { var d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(n / 2f, n / 2f)); px[y * n + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(n / 2f - 1f - d)); }
        tex.SetPixels(px); tex.Apply(); dotSprite = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);   // one world unit across
        return dotSprite;
    }

    private void BeginThinking(ActiveOrder order, SlotVisuals s)
    {
        order.thinking = true; order.thinkLeft = ThinkSeconds;
        // the dots stand where the foods will: in the middle of the order's pictures, sized from one of them, and under
        // the same parent, so they move and shrink with the bubble when a second customer arrives
        var mid = Vector3.zero; var n = 0; SpriteRenderer icon = null;
        foreach (var go in order.displayObjects)
        {
            if (go == null) continue;
            mid += go.transform.localPosition; n++;
            if (icon == null) icon = go.GetComponentInChildren<SpriteRenderer>(true);
            go.SetActive(false);
        }
        if (n == 0 || s.container == null) return;
        // The dots never depend on the first food's picture (23 November 2026: the bread's order picture gets its sprite a
        // frame later, so an order that began with bread thought with no dots at all; the owner: "the thinking dots
        // doesn't show up all the time"). A picture, when there is one, only gives a fallback size.
        var hasPic = icon != null && icon.sprite != null;
        var wide = hasPic ? icon.sprite.bounds.size.x * Mathf.Abs(icon.transform.lossyScale.x) / Mathf.Max(0.0001f, Mathf.Abs(s.container.lossyScale.x)) : 0.6f / Mathf.Max(0.0001f, Mathf.Abs(s.container.lossyScale.x));   // one food picture, in the container's units
        var size = wide * 0.42f; var at = mid / n;
        // Sized and centred from the bubble itself (owner, 21 November 2026: "the dots looks fine on bigger bubble, but
        // on small bubble it looks too big. resize and center the dots in bubbles"): the middle of the bubble's inside
        // (the pictures hold a tail and a shadow too, so not the picture's middle), the three dots about half the
        // inside's width, and never bigger than they were in the widest bubble.
        var bubble = s.bubble1 != null && s.bubble1.activeSelf ? s.bubble1 : s.bubble2 != null && s.bubble2.activeSelf ? s.bubble2 : s.bubble4 != null && s.bubble4.activeSelf ? s.bubble4 : null;
        var body = bubble != null ? bubble.GetComponent<SpriteRenderer>() : null;
        if (body != null && body.sprite != null && BubbleInside(body.sprite.name, out var centre, out var inner))
        {
            // the inside's width and height on the screen: the bubble pictures are turned and stretched in the scene
            Vector3 ax = body.transform.TransformVector(new Vector3(inner.x, 0f, 0f)), ay = body.transform.TransformVector(new Vector3(0f, inner.y, 0f));
            float across = Mathf.Abs(ax.x) + Mathf.Abs(ay.x), up = Mathf.Abs(ax.y) + Mathf.Abs(ay.y);   // world units
            var world = Mathf.Min(across * 0.125f, up * 0.22f);                                       // the row of three is 4.1 dots wide: about half the inside
            size = world / Mathf.Max(0.0001f, Mathf.Abs(s.container.lossyScale.x));
            at = s.container.InverseTransformPoint(body.transform.TransformPoint(centre)) - new Vector3(0f, size * 0.25f, 0f);   // the hop goes up from here
        }
        var root = new GameObject("ThinkDots"); root.transform.SetParent(s.container, false); root.transform.localPosition = at;
        for (var i = 0; i < 3; i++)
        {
            var d = new GameObject("Dot" + i); d.transform.SetParent(root.transform, false);
            d.transform.localPosition = new Vector3((i - 1) * size * 1.55f, 0f, 0f); d.transform.localScale = Vector3.one * size;
            var sr = d.AddComponent<SpriteRenderer>(); sr.sprite = DotSprite(); sr.color = new Color(0.24f, 0.16f, 0.12f);
            if (icon != null) { sr.sortingLayerID = icon.sortingLayerID; sr.sortingOrder = icon.sortingOrder; }
            else if (body != null) { sr.sortingLayerID = body.sortingLayerID; sr.sortingOrder = body.sortingOrder + 1; }   // over the bubble at least
        }
        order.thinkDots = root;
    }

    /// The inside of each bubble picture (Assets/Images, 200 pixels per unit since the glass bubbles): its
    /// middle from the picture's middle and its size, in the sprite's own units
    private static bool BubbleInside(string sprite, out Vector3 centre, out Vector2 size)
    {
        switch (sprite)
        {
            // the glass bubbles since 26 November 2026 (inside the rim, around the foods)
            case "1bubble": centre = new Vector3(0f, 0.095f, 0f); size = new Vector2(1.05f, 1.05f); return true;
            case "bubble2": centre = new Vector3(0f, 0.095f, 0f); size = new Vector2(1.05f, 1.87f); return true;
            case "bubble3": centre = new Vector3(0f, 0.095f, 0f); size = new Vector2(1.87f, 1.87f); return true;
        }
        centre = Vector3.zero; size = Vector2.zero; return false;
    }

    private void Think(ActiveOrder o)
    {
        o.thinkLeft -= Time.deltaTime;
        if (o.thinkDots != null)
        {
            var t = ThinkSeconds - o.thinkLeft; var k = 0;
            foreach (Transform d in o.thinkDots.transform) { var hop = Mathf.Max(0f, Mathf.Sin(t * 7f - k * 0.9f)); var p = d.localPosition; p.y = hop * d.localScale.x * 0.9f; d.localPosition = p; k++; }
        }
        if (o.thinkLeft > 0f) return;
        o.thinking = false; o.startedAt = Time.time;
        if (o.thinkDots != null) { Destroy(o.thinkDots); o.thinkDots = null; }
        foreach (var go in o.displayObjects) if (go != null) go.SetActive(true);
        if (slots != null) PatienceMeter.Show(o, MeterPosition(slots[Mathf.Clamp(o.slot, 0, slots.Length - 1)]));
    }

    /// When set, the next generated order uses exactly these food types (in this order) instead of a
    /// random pick, then clears itself. Used by the Level 0 tutorial to show a coffee and a bread.
    [System.NonSerialized] public List<string> forcedNextOrder;
    /// The set order is a normal customer's (day 1's sixth, after the lesson): the thinking dots run as for any order
    [System.NonSerialized] public bool forcedNextThinks;
    [System.NonSerialized] public string forcedIceCreamVariant;   // the chapter 2 tutorial's order: its ice cream's scoops and waffle (26 October 2026)

    /// While true the order countdown does not run (the tutorial holds the order open while it
    /// explains). The tip is still computed from the remaining time, so it stays realistic.
    [System.NonSerialized] public bool freezeTimer;

    /// Opens an order for a customer in its slot. Called by CustomerManager after the customer's order delay.
    /// maxItems > 0 caps this order's size below the level's maximum (day 1's warm-up customers order one item).
    public void StartOrderForCustomer(CustomerController customer, int slot, int minItems, float displayTime, float tipMultiplier, int petals, int maxItems = 0)
    {
        if (slots == null) BuildSlots();
        slot = Mathf.Clamp(slot, 0, slots.Length - 1);
        var stale = orders.Find(o => o.slot == slot && o.active);
        if (stale != null)
        {
            // should not happen; if it ever does, the old order is closed so the new customer is never left waiting
            DebugLog($"Slot {slot} already had an open order - expiring it first", true);
            ExpireOrder(stale);
        }
        var order = new ActiveOrder
        {
            slot = slot, customer = customer, displayTime = Mathf.Max(0.1f, displayTime), timer = Mathf.Max(0.1f, displayTime),
            tipMultiplier = tipMultiplier, petals = petals, startedAt = Time.time, active = true, hadCustomer = !ReferenceEquals(customer, null)
        };
        var s = slots[slot];

        var forcedOrder = forcedNextOrder != null && forcedNextOrder.Count > 0;
        var forcedThinks = forcedNextThinks; forcedNextThinks = false;
        if (forcedNextOrder != null && forcedNextOrder.Count > 0)
        {
            var forced = forcedNextOrder;
            forcedNextOrder = null;
            for (var i = 0; i < forced.Count; i++) CreateOrderItemInstance(order, s, forced[i], i, forced.Count);
        }
        else
        {
            // Random order items (clamp so min can never exceed max, e.g. a customer-specific minimum on a small level)
            var safeMax = Mathf.Max(1, maxItems > 0 ? Mathf.Min(maxItems, maxOrderItems) : maxOrderItems);
            var safeMin = Mathf.Clamp(minItems, 1, safeMax);
            var orderSize = DayPlan.OrderSize(safeMin, safeMax, levelManager != null ? levelManager.CurrentDayIndex : SessionManager.Instance != null ? SessionManager.Instance.GetCurrentLevelIndex() : 0);   // at random; bigger ones more often on a chapter's later days (27 December 2026)
            for (var i = 0; i < orderSize; i++)
            {
                var randomFood = activeFoodTypes[Random.Range(0, activeFoodTypes.Count)];   // duplicates allowed
                CreateOrderItemInstance(order, s, randomFood, i, orderSize);
            }
        }

        orders.Add(order);
        SetBubble(s, order.items.Count);
        PlaceBubbleOverCustomer(s, customer);
        if (orderTitleText != null) orderTitleText.text = "Order:";
        // The customer thinks first (owner, 20 November 2026: "Add a think time before customer order, show something
        // indicate thinking"; their pick 1, three hopping dots): the bubble opens with the dots, then the foods show and
        // patience starts. Not for the tutorial's set orders, which keep their own timing.
        if (order.hadCustomer && (!forcedOrder || forcedThinks) && ThinkSeconds > 0f) BeginThinking(order, s);
        else PatienceMeter.Show(order, MeterPosition(s));
        Debug.Log($"New order in slot {slot} with {order.items.Count} items, timer {order.timer:F1}s, tip x{tipMultiplier}");
    }

    /// Single-customer path kept for the original flow and old callers: slot 0 with the current level values.
    public void GenerateNewOrder()
    {
        StartOrderForCustomer(null, 0, minOrderItems, orderDisplayTime, 1f, patiencePetals);
    }

    private void CreateOrderItemInstance(ActiveOrder order, SlotVisuals s, string foodType, int index, int totalOrderSize)
    {
        // Find the matching food item
        var orderItem = System.Array.Find(availableFoods, item =>
            item != null && item.foodType == foodType);

        if (orderItem != null && orderItem.displayPrefab != null && s.container != null)
        {
            // FIXED: Pass the intended total order size instead of using incremental count
            var itemPosition = CalculateOrderItemPosition(index, totalOrderSize);

            // Create the display item
            var displayItem = Instantiate(orderItem.displayPrefab, s.container);
            displayItem.transform.localPosition = itemPosition - (FoodCentre.TryGetValue(foodType, out var fc) ? (Vector3)fc : Vector3.zero);

            // ice cream: a random cone (one to three scoops, any flavours) shown as its parts
            string variant = null;
            if (foodType == "IceCream") { variant = string.IsNullOrEmpty(forcedIceCreamVariant) ? IceCreamStation.RandomVariant() : forcedIceCreamVariant; forcedIceCreamVariant = null; var icon = displayItem.GetComponent<IceCreamOrderIcon>(); if (icon != null) icon.Show(variant); }

            // Add served item visual component for pop effect
            var servedVisual = displayItem.GetComponent<ServedItemVisual>();
            if (servedVisual == null)
                servedVisual = displayItem.AddComponent<ServedItemVisual>();

            order.items.Add(new OrderItemInstance(foodType, displayItem) { variant = variant });
            order.displayObjects.Add(displayItem);
        }
    }

    private Vector3 CalculateOrderItemPosition(int index, int totalItems)
    {
        // For 1-2 items: Use single column layout
        if (totalItems <= 2)
        {
            // SINGLE COLUMN LAYOUT: Items stacked vertically
            var y = singleColumnStartPosition.y - index * itemSpacing;
            return new Vector3(singleColumnStartPosition.x, y, singleColumnStartPosition.z);
        }
        // For 3-4 items: Use 2x2 grid layout
        else
        {
            // TWO COLUMN LAYOUT: Calculate 2x2 grid positions using itemSpacing
            // Grid positions:
            // [0] [2]
            // [1] [3]

            var row = index % 2; // Row: 0 for items 0,2 and 1 for items 1,3
            var col = index / 2; // Column: 0 for items 0,1 and 1 for items 2,3

            // Calculate position using itemSpacing for both horizontal and vertical spacing
            var x = twoColumnStartPosition.x + col * itemSpacing;
            var y = twoColumnStartPosition.y - row * itemSpacing;

            return new Vector3(x, y, twoColumnStartPosition.z);
        }
    }

    /// A tap on a food: serves the oldest open order that still needs it (the customer who came first).
    public bool TryServeItem(string foodType) => TryServeItem(foodType, null);

    /// variant: for ice cream the cone's scoops (sorted letters); null matches any
    public bool TryServeItem(string foodType, string variant)
    {
        if (orders.Count == 0) return false;

        ActiveOrder target = null;
        foreach (var o in orders)
            if (o.active && !o.thinking && o.Needs(foodType, variant) && (target == null || o.startedAt < target.startedAt)) target = o;   // nothing can be served to a customer still thinking

        if (target == null)
        {
            Debug.Log($"No {foodType} needed in the open orders");
            return false;
        }

        var itemToServe = target.items.Find(item => item.foodType == foodType && !item.isServed && (variant == null || item.variant == variant));
        itemToServe.isServed = true;

        // Play served item visual effect and remove (tracked so the order's clean-up can stop it)
        Coroutine effectHandle = null;
        effectHandle = StartCoroutine(ServeItemWithEffect(itemToServe, () => target.serveEffects.Remove(effectHandle)));
        if (effectHandle != null) target.serveEffects.Add(effectHandle);

        // Award points for this item (kept on the order for its tip)
        if (scoreManager != null) target.basePoints += itemToServe.variant != null ? scoreManager.AwardItemPointsValue(foodType, IceCreamStation.ScoopCount(itemToServe.variant)) : scoreManager.AwardItemPointsValue(foodType);   // ice cream: per scoop (owner, 18 October)

        // Patience: the flower that was draining fills up again (owner, 13 October: the hearts mechanic)
        RefillPatience(target);

        // Play item served sound
        PlayItemServedSound();
        if (!target.AllServed) Haptics.Tap();   // the last item's tap comes with the order's completion (owner, 31 October 2026)

        if (target.AllServed) CompleteOrder(target);
        Debug.Log($"Served {foodType} to slot {target.slot}. Remaining items: {target.items.Count(i => !i.isServed)}");
        return true;
    }

    /// Gives the order back the time of the flower that was draining: its timer moves up to the next flower
    /// boundary (never above the full time), and the meter pops that flower back to full
    /// The candy jar's gift (owner, 26 October 2026): the open order with the least time left gets one whole flower of
    /// time back (never above full) and its meter pops; false when no order is open or every open order is full
    public bool GiveFlowerToLowest()
    {
        ActiveOrder low = null; var lowest = float.MaxValue;
        foreach (var o in orders) { if (!o.active || o.displayTime <= 0f) continue; var k = o.timer / o.displayTime; if (k < lowest) { lowest = k; low = o; } }
        if (low == null) return false;
        if (lowest >= 0.999f) return false;   // every customer is full: the jar shakes and keeps its candy (review R13, 10 December 2026)
        var before = low.timer;
        low.timer = low.displayTime;   // all flowers back (owner, 24 November 2026: "candy make the lowest customer to full"; was one flower)
        PatienceMeter.OnItemServed(low);
        if (low.timer > before + 0.01f) PlayFlowerPop();
        return true;
    }

    /// The same pick as GiveFlowerToLowest, without giving yet: the candy's new effects (CandyEffect, 11 December 2026)
    /// first fly a candy to this customer. Null when no order is open or every open order is full.
    public ActiveOrder LowestForCandy()
    {
        ActiveOrder low = null; var lowest = float.MaxValue;
        foreach (var o in orders) { if (!o.active || o.displayTime <= 0f) continue; var k = o.timer / o.displayTime; if (k < lowest) { lowest = k; low = o; } }
        return low != null && lowest < 0.999f ? low : null;
    }

    /// A candy's time, given at the tap (the pictures follow, see CandyEffect): the order's timer is full again
    public bool GiveCandyTime(ActiveOrder o)
    {
        if (o == null || !o.active || o.displayTime <= 0f) return false;
        o.timer = o.displayTime;
        return true;
    }

    public void CandyPop() { PlayFlowerPop(); }

    /// Chapter 2's gift handed to the customer who is waiting (TutorialDirector.FlowerGift, 21 November 2026): the open
    /// order gets a fourth flower as long as each of its three, full, and its meter grows by one.
    public ActiveOrder FirstOpenOrder() { foreach (var o in orders) if (o.active) return o; return null; }
    public void GrantExtraFlower(ActiveOrder o)
    {
        if (o == null || !o.active || o.displayTime <= 0f) return;
        var per = o.displayTime / PatienceMeter.BaseFlowers;
        o.displayTime += per; o.timer = Mathf.Min(o.displayTime, o.timer + per);
        PatienceMeter.AddFlower(o);
    }

    /// A pop when a flower grows back, from a candy or the yoga lady (owner, 15 November 2026). One pop per gift, also
    /// when the yoga lady gives to several customers at once. Resources/Audio/flower_pop; silent while the file is absent.
    private static void PlayFlowerPop()
    {
        var pop = Resources.Load<AudioClip>("Audio/flower_pop");
        if (pop != null && AudioManager.Instance != null) AudioManager.Instance.PlaySFX(pop);
    }

    /// The yoga lady's calm (owner, 14 November 2026): every open order gets one whole flower of time back (never above
    /// full) and its meter pops. Returns how many orders got one.
    public int GiveFlowerToAll()
    {
        var n = 0; var grew = false;
        foreach (var o in orders)
        {
            if (!o.active || o.displayTime <= 0f) continue;
            var before = o.timer;
            o.timer = o.displayTime;   // everyone to full (owner, 24 November 2026: "she sets all customers to full"; was one flower each)
            PatienceMeter.OnItemServed(o);
            if (o.timer > before + 0.01f) grew = true;
            n++;
        }
        if (grew) PlayFlowerPop();
        return n;
    }

    private void RefillPatience(ActiveOrder order)
    {
        if (!order.active || order.displayTime <= 0f) return;
        var per = order.displayTime / PatienceMeter.Flowers;
        var fullFlowers = Mathf.FloorToInt(order.timer / per + 1e-4f);
        order.timer = Mathf.Min(order.displayTime, (fullFlowers + 1) * per);
        PatienceMeter.OnItemServed(order);
    }

    private IEnumerator ServeItemWithEffect(OrderItemInstance item, System.Action onFinished = null)
    {
        try
        {
            if (item.displayObject != null)
            {
                // Get the visual component and play pop effect.
                // Yield the enumerator directly (not a nested StartCoroutine) so stopping this coroutine stops the effect too.
                var visual = item.displayObject.GetComponent<ServedItemVisual>();
                if (visual != null) yield return visual.PlayServedEffect();

                // Destroy the display object if it still exists (ClearOrderDisplay may have destroyed it mid-animation)
                if (item.displayObject != null) Destroy(item.displayObject);
            }
        }
        finally
        {
            onFinished?.Invoke();
        }
    }

    private void CompleteOrder(ActiveOrder order)
    {
        Debug.Log($"Order completed! (slot {order.slot})");
        PatienceMeter.Hide(order);
        order.active = false;

        // The receipt shows where this customer's bubble was and rises away (owner, 18 November 2026: "show it over the
        // served customer, rising away"); before, it sat in the middle and lay over the next customer's bubble
        var bubbleRoot = slots != null && order.slot >= 0 && order.slot < slots.Length ? slots[order.slot].root : null;
        if (bubbleRoot != null) { SimpleScorePopup.NextAtScreen = SimpleScorePopup.ScreenPointOf(bubbleRoot); SimpleScorePopup.NextFlyToScreen = MoneyFlipClock.HenScreenPoint(); }   // then to the hen, as in chapter 3

        // The tip's level, by the flowers left now that the last item is served (23 November 2026): all of them (three
        // or four in chapter 2) = Perfect, two = Nice, one = Just OK; the receipt shows it (SimpleScorePopup)
        var tipLevel = SimpleScorePopup.LevelFor(order.timer, order.displayTime);

        // Award completion bonus: the tip from this order's time left, points and customer
        if (scoreManager != null)
        {
            SimpleScorePopup.PendingTip = tipLevel;
            scoreManager.AwardOrderCompletionBonus(order.timer, order.displayTime, order.basePoints, order.tipMultiplier);
            SimpleScorePopup.PendingTip = SimpleScorePopup.TipLevel.None;
        }

        // Perfect: its sound and the double tap go with the receipt's PERFECT! (they came at half the patience left before;
        // perfectTimeFraction is no longer read)
        var isPerfect = tipLevel == SimpleScorePopup.TipLevel.Perfect;
        if (isPerfect) Haptics.DoubleTap(this); else Haptics.Tap();   // two taps for a fast order, one otherwise (owner, 31 October 2026)

        // Count as completed
        ordersCompleted++;
        customersServed++;
        if (freezeTimer) ServedWhileFrozen++;
        UpdateOrderProgress();

        // CUSTOMER INTEGRATION: Notify customer manager (once, null-guarded)
        // (a customer that was opened for but is gone is not swapped for the other slot's customer)
        if (isUsingCustomerFlow && customerManager != null && (order.customer != null || !order.hadCustomer))
        {
            ServedLevel = tipLevel;   // the customer's sound follows the order's speed (24 November 2026)
            customerManager.HandleOrderServed(order.customer, isPerfect);
            ServedLevel = SimpleScorePopup.TipLevel.None;
            DebugLog($"Notified CustomerManager - Order completed (perfect: {isPerfect}, time left: {order.timer:F2}s)");
        }

        SetBubble(slots[order.slot], 0);
        orders.Remove(order);
        RefreshStars();   // after the order has left the list: the stars count the orders still open as to be served
        AfterOrderClosed();
    }

    private void RefreshStars()
    {
        if (scoreManager != null && scoreManager.starProgressBar != null) scoreManager.starProgressBar.RefreshStars();
    }

    /// Customer flow: the day ends on the clock (LevelManager checks). Original flow: by the order count.
    private void AfterOrderClosed()
    {
        if (isUsingCustomerFlow && customerManager != null)
        {
            if (levelManager != null) levelManager.OnOrderClosed();
        }
        else if (ordersCompleted >= ordersPerLevel)
        {
            DebugLog("All orders processed for this level!");
            if (levelManager != null) levelManager.OnLevelComplete();
        }
        else Invoke("GenerateNewOrder", timeBetweenOrders);
    }

    private void ExpireOrder(ActiveOrder order)
    {
        Debug.Log($"Order expired! (slot {order.slot})");
        PatienceMeter.Hide(order);
        order.active = false;

        // Clear this order's display objects before telling anyone
        ClearOrderDisplay(order);
        SetBubble(slots[order.slot], 0);

        // Penalize for expired order: the points of what was served are still paid, no tip
        if (scoreManager != null) scoreManager.ApplyOrderExpiredPenalty(order.basePoints);

        // Count as completed (even if expired)
        ordersCompleted++;
        customersLost++;
        if (order.items.Exists(i => i.isServed)) customersLostPartly++;
        UpdateOrderProgress();

        // CUSTOMER INTEGRATION: Notify customer manager
        if (isUsingCustomerFlow && customerManager != null && (order.customer != null || !order.hadCustomer))
        {
            customerManager.HandleOrderExpired(order.customer);
            DebugLog("Notified CustomerManager of expired order");
        }

        orders.Remove(order);
        RefreshStars();
        AfterOrderClosed();
    }

    private void ClearOrderDisplay(ActiveOrder order)
    {
        if (order.thinkDots != null) { Destroy(order.thinkDots); order.thinkDots = null; }
        order.thinking = false;
        // Stop any in-flight serve effects first so they never touch a destroyed display object.
        // Snapshot + clear before stopping: stopping disposes the coroutine, whose finally block removes itself from the list.
        var effectsToStop = order.serveEffects.ToArray();
        order.serveEffects.Clear();
        foreach (var effect in effectsToStop)
            if (effect != null)
                StopCoroutine(effect);

        // Destroy all display objects
        foreach (var displayObj in order.displayObjects)
            if (displayObj != null)
                Destroy(displayObj);

        order.displayObjects.Clear();
        order.items.Clear();
    }

    private void UpdateOrderProgress()
    {
        if (orderProgressText != null)
            orderProgressText.text = $"{ordersCompleted}/{ordersPerLevel}";
    }

    private void PlayItemServedSound()
    {
        if (audioSource != null && itemServedSound != null)
            audioSource.PlayOneShot(itemServedSound);
        else if (AudioManager.Instance != null) AudioManager.Instance.PlayItemPickup();
    }

    private void PlayOrderCompleteSound()
    {
        AudioManager.Instance.PlayOrderComplete();
    }

    // Debug logging
    private void DebugLog(string message, bool isWarning = false)
    {
        if (enableDebugLogs)
        {
            if (isWarning)
                Debug.LogWarning($"[OrderSystem] {message}");
            else
                Debug.Log($"[OrderSystem] {message}");
        }
    }

    // For compatibility with existing code
    /// True while any customer has an open order
    /// True while a customer at the table is still choosing (the hopping dots): the day 1 lesson waits for the order,
    /// and its flowers, to show (29 November 2026).
    public bool AnyThinking() { foreach (var o in orders) if (o.active && o.thinking) return true; return false; }

    public bool IsOrderActive()
    {
        return orders.Exists(o => o.active);
    }

    /// Open orders right now (LevelManager ends the day only when this is 0)
    public int OpenOrders => orders.Count;

    /// Whether a slot has an open order (CustomerManager spawns into free slots)
    public bool IsSlotBusy(int slot) => orders.Exists(o => o.active && o.slot == slot);

    /// Unserved food types across the open orders, oldest order first (used by the editor auto-play)
    public List<string> GetCurrentOrderTypes()
    {
        var types = new List<string>();
        foreach (var o in orders.OrderBy(o => o.startedAt))
            foreach (var item in o.items)
                if (!item.isServed && !o.thinking)
                    types.Add(item.foodType);
        return types;
    }

    /// The same list with the ice cream variants ("IceCream:vsc"), for the editor auto-play
    public List<string> GetCurrentOrderTypesWithVariants()
    {
        var types = new List<string>();
        foreach (var o in orders.OrderBy(o => o.startedAt))
            foreach (var item in o.items)
                if (!item.isServed && !o.thinking)
                    types.Add(item.variant != null ? item.foodType + ":" + item.variant : item.foodType);
        return types;
    }

    public void StartOrderCycle()
    {
        if (!isInitialized)
        {
            DebugLog("OrderSystem not initialized yet, deferring start", true);
            StartCoroutine(DeferredStartOrderCycle());
            return;
        }

        if (orderCycleCoroutine != null) StopCoroutine(orderCycleCoroutine);

        DebugLog($"Starting order cycle. Flow type: {(isUsingCustomerFlow ? "Customer-Integrated" : "Original")}");

        if (isUsingCustomerFlow)
            // Customer flow: wait for customer manager to generate orders
            DebugLog("Using customer flow - waiting for CustomerManager");
        else
            // Original flow: generate orders automatically
            orderCycleCoroutine = StartCoroutine(OrderCycleCoroutine());
    }

    private IEnumerator DeferredStartOrderCycle()
    {
        yield return new WaitForSeconds(systemInitializationDelay);
        if (isInitialized)
            StartOrderCycle();
        else
            DebugLog("OrderSystem still not initialized after delay", true);
    }

    private IEnumerator OrderCycleCoroutine()
    {
        DebugLog("Order cycle started");

        for (var i = 0; i < ordersPerLevel; i++)
        {
            DebugLog($"Generating order {i + 1}/{ordersPerLevel}");
            GenerateNewOrder();

            // Wait until order is completed or expired
            yield return new WaitUntil(() => !IsOrderActive());

            // Wait between orders (except for the last one)
            if (i < ordersPerLevel - 1)
            {
                DebugLog($"Waiting {timeBetweenOrders}s before next order");
                yield return new WaitForSeconds(timeBetweenOrders);
            }
        }

        DebugLog("All orders completed! Notifying LevelManager");

        if (levelManager != null) levelManager.OnLevelComplete();
    }

    /// Old entry point (one customer, slot 0, the level's values). CustomerManager now calls StartOrderForCustomer.
    public void StartOrderCycleForCustomer()
    {
        if (!isUsingCustomerFlow)
        {
            DebugLog("StartOrderCycleForCustomer called but not using customer flow!", true);
            return;
        }
        GenerateNewOrder();
    }
}

// NEW: Add this component to order display items for visual effects
public class ServedItemVisual : MonoBehaviour
{
    [Header("Pop Effect Settings")] public float popScale = 1.3f;
    public float popDuration = 0.2f;
    public float fadeDuration = 0.3f;

    public IEnumerator PlayServedEffect()
    {
        // This coroutine may be driven by another MonoBehaviour (OrderSystem), so it keeps running
        // after this object is destroyed. Check the target each iteration and bail out safely.
        if (this == null) yield break;

        var originalScale = transform.localScale;

        // Pop effect - scale up quickly
        var elapsed = 0f;
        while (elapsed < popDuration)
        {
            if (this == null) yield break; // target destroyed mid-animation

            elapsed += Time.deltaTime;
            var progress = elapsed / popDuration;

            var currentScale = Mathf.Lerp(1f, popScale, progress);
            transform.localScale = originalScale * currentScale;

            yield return null;
        }

        if (this == null) yield break;

        // Fade out effect
        var canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            if (this == null || canvasGroup == null) yield break; // target destroyed mid-animation

            elapsed += Time.deltaTime;
            var progress = elapsed / fadeDuration;

            canvasGroup.alpha = Mathf.Lerp(1f, 0f, progress);
            transform.localScale = Vector3.Lerp(originalScale * popScale, originalScale * 0.5f, progress);

            yield return null;
        }
    }
}
