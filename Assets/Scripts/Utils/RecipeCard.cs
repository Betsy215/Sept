using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// The "New recipe!" card (owner, 18 December 2026: "let's unlock item in the beginning of a day, show a new recipe
/// card - a new UI we need to build"). Recipes are not bought any more; each comes with a day of its chapter
/// (SessionManager.RecipeDays). When such a day starts, LevelManager calls Prepare before the day is set up, so the
/// food is already on the table and in the kitchen, and then Run shows one card per recipe over the arrangement; the
/// day waits (time stands still) until Let's go. Built in code like the candy gift card (CandyGift), same paper.
/// After the last card the kitchen plays the recipe's demo (RecipeDemo, 24 December 2026).
public static class RecipeCard
{
    /// Recipes given at this day's start, waiting for their card.
    public static readonly List<string> Pending = new List<string>();
    /// A card is on the screen (the menu book, the lessons and the chapter 2 demo wait for it).
    public static bool Running { get; private set; }
    /// Robot play tests and recordings: Let's go presses itself.
    public static bool AutoClose;
    /// Recordings: game time, no pause.
    public static bool PreviewMode;
    /// How many cards were shown since start-up (for the play-test drivers).
    public static int Shown;

    private static readonly Dictionary<string, string> Names = new Dictionary<string, string>
    {
        { "Juice", "Juice" }, { "Choux", "Choux" }, { "Cake", "Strawberry cake" },
        { "IceCream", "Ice cream" }, { "Coconut", "Coconut" }, { "Cookies", "Cookies" },
        { "IceCreamUpgrade", "Chocolate and mint" },   // the big ice cream station, chapter 2's day 7 (21 December 2026)
    };
    public static string NameOf(string food) => IsCustomer(food) ? food.Substring(Customer.Length) : food != null && food.StartsWith(Chapter3Shape) ? Chapter3Proto.ShapeName(food.Substring(Chapter3Shape.Length)) : food != null && Names.TryGetValue(food, out var n) ? n : food;
    /// A chapter 3 cookie shape on the card: "C3:star" (21 December 2026); its picture is the plain baked cookie.
    private const string Chapter3Shape = "C3:";
    /// A customer who comes with this day: "Who:Grandma" (24 December 2026). The card says "NEW CUSTOMER!" over the
    /// iced cookie of their head (the shop's picture of them), with the name under it.
    public const string Customer = "Who:";
    public static bool IsCustomer(string key) => key != null && key.StartsWith(Customer);

    /// Gives the recipes that come with this day and lines up their cards. Before the day's objects are set up.
    public static void Prepare(int dayIndex)
    {
        Pending.Clear();
        Running = false;   // a card or a demo cut off by a scene change must not hold the next day
        RecipeDemo.Reset();
        var sm = SessionManager.Instance; if (sm == null || !sm.HasActiveSession()) return;
        foreach (var who in sm.CustomersDueAt(dayIndex)) { sm.PurchaseCharacter(who); Pending.Add(Customer + who); }   // free: they come with the day; before the recipes, so a recipe's card is followed by its demo (26 December 2026)
        var recipes = sm.RecipesDueAt(dayIndex); foreach (var food in recipes) { sm.GrantRecipe(food); Pending.Add(food); }
        // a card that waits for the day's other lessons (below) comes again with them when the day was left before it
        if (recipes.Count == 0 && !sm.IsDayDone(dayIndex) && (dayIndex > 0 && sm.ArrangeTutorialDue || !TutorialDirector.ReplayRequested2 && TutorialDirector.IsDue2(sm)))
            foreach (var r in SessionManager.RecipeDays) if (r.chapter == Chapter.Of(dayIndex) && r.day == Chapter.DayInChapter(dayIndex)) Pending.Add(r.food);
        // the app was closed under a card or its demo: they come again until they have run to the end, or the day is done (29 December 2026)
        if (!sm.IsDayDone(dayIndex)) foreach (var c in sm.CardsWaitingAt(dayIndex)) if (!Pending.Contains(c)) Pending.Add(c);
        dayOfCards = dayIndex; sm.SetCardsWaiting(dayIndex, Pending);
    }
    private static int dayOfCards = -1;

    /// The day's other lessons come first, then the new recipe's card and its lesson (owner, 26 December 2026: "Let's do the
    /// recipe tutorial after the other tutorials"). Three days have both: chapter 1 day 2 (the first arrangement; the card
    /// comes after both Readys, GamePhaseManager.RecipeThenPlay), chapter 2 day 1 (TutorialDirector.Run2, before its ice
    /// cream steps) and chapter 3 day 1 (Chapter3Proto.FreshDay). On every other day the card opens the day.
    public static bool WaitsForLessons => Object.FindObjectOfType<TutorialDirector>() != null || (Object.FindObjectOfType<GamePhaseManager>() is GamePhaseManager p && p.FirstArrangement);

    public static bool Due => Pending.Count > 0;

    private static float Dt => PreviewMode ? Time.deltaTime : Time.unscaledDeltaTime;
    private static float Back(float k) { const float c = 1.7f; k -= 1f; return 1f + (c + 1f) * k * k * k + c * k * k; }

    /// `beforePlay`: after both Readys of the first arrangement; the day starts next, the arrangement's things do not come back.
    public static IEnumerator Run(bool beforePlay = false)
    {
        if (Pending.Count == 0 || Running) yield break;
        Running = true;
        var foods = new List<string>(Pending); Pending.Clear();
        var paused = !PreviewMode; var oldScale = Time.timeScale; if (paused) { Time.timeScale = 0f; KitchenClock.Pause(); }
        var ui = Overlay();
        var dim = Img("Dim", ui, null, new Color(0f, 0f, 0f, 0f)); Stretch(dim.rectTransform); dim.raycastTarget = true;   // nothing under the card takes a tap
        for (var i = 0; i < foods.Count; i++) yield return Card(ui, dim, foods[i], i == 0, paused);
        Object.Destroy(ui.gameObject);
        if (paused) { Time.timeScale = oldScale == 0f ? 1f : oldScale; KitchenClock.Resume(); }
        // the kitchen shows how each new recipe is made (owner, 24 December 2026); the day still waits (Running)
        yield return RecipeDemo.Run(foods, beforePlay);
        Running = false;
        if (SessionManager.Instance != null && dayOfCards >= 0) SessionManager.Instance.SetCardsWaiting(dayOfCards, null);   // shown to the end
    }

    private static IEnumerator Card(RectTransform ui, Image dim, string food, bool first, bool paused)
    {
        var panel = Img("Panel", ui, Resources.Load<Sprite>("Map/day_paper"), Color.white); panel.rectTransform.sizeDelta = new Vector2(780f, 860f);
        // a chapter 3 cookie has no name under it, its title says it (owner, 23 December 2026: "for all the cookies in chapter 3,
        // don't put name, because we already say new cookie on these cards"); its picture a little bigger in the room
        var cookie = food.StartsWith(Chapter3Shape) && food != Chapter3Shape + Chapter3Proto.CocoaCard;
        var person = IsCustomer(food);
        var title = Txt("Title", panel.rectTransform, Title(), person ? 76f : 82f, Ink, person ? "NEW CUSTOMER!" : cookie ? "NEW COOKIE!" : "NEW RECIPE!"); Place(title.rectTransform, new Vector2(0f, 290f), new Vector2(700f, 120f));
        var picY = cookie ? 40f : person ? 72f : 80f; var picSize = cookie ? 380f : person ? 330f : 310f;
        var glow = Img("Glow", panel.rectTransform, SoftGlow(), new Color(1f, 0.86f, 0.42f, 0.9f)); Place(glow.rectTransform, new Vector2(0f, picY), new Vector2(picSize * 1.68f, picSize * 1.68f));
        // the food's picture alone: no sticker paper, no price (owner, 20 December 2026: "let's not show the sticker ... just
        // show the icon of the item, and we don't need to show the price anymore"); cut by Docs/tools/food_icons.py
        var pic = Img("Food", panel.rectTransform, Icon(food), Color.white); pic.preserveAspect = true; Place(pic.rectTransform, new Vector2(0f, picY), new Vector2(picSize, picSize));
        var name = Txt("Name", panel.rectTransform, Title(), 60f, Ink, cookie ? "" : NameOf(food)); Place(name.rectTransform, new Vector2(0f, -128f), new Vector2(700f, 90f)); name.alpha = 0f;
        // no line under the name, and the button a little higher (owner, 20 December 2026: "remove now on your menu text
        // from new recipe card, move the let's go button above a little bit")
        var go = Img("LetsGo", panel.rectTransform, Resources.Load<Sprite>("UI/cookie_letsgo"), Color.white); go.preserveAspect = true; Place(go.rectTransform, new Vector2(0f, -262f), new Vector2(340f, 122f));
        var pressed = false; go.gameObject.AddComponent<Button>().onClick.AddListener(() => pressed = true); go.transform.localScale = Vector3.zero;
        pic.transform.localScale = Vector3.zero; glow.transform.localScale = Vector3.zero; panel.transform.localScale = Vector3.one * 0.6f;

        // the paper comes up
        for (var t = 0f; t < 1f; t += Dt / 0.28f)
        {
            var k = Mathf.Clamp01(t); if (first) dim.color = new Color(0f, 0f, 0f, 0.55f * k);
            panel.transform.localScale = Vector3.one * Mathf.LerpUnclamped(0.6f, 1f, Back(k)); Hold(paused); yield return null;
        }
        panel.transform.localScale = Vector3.one; dim.color = new Color(0f, 0f, 0f, 0.55f);
        Sound("Audio/flower_pop");
        // the food pops out of a glow, then its name
        for (var t = 0f; t < 1f; t += Dt / 0.42f)
        {
            var k = Mathf.Clamp01(t); pic.transform.localScale = Vector3.one * Back(k); glow.transform.localScale = Vector3.one * Mathf.SmoothStep(0f, 1f, k); Hold(paused); yield return null;
        }
        pic.transform.localScale = Vector3.one; glow.transform.localScale = Vector3.one;
        for (var t = 0f; t < 1f; t += Dt / 0.25f) { var k = Mathf.Clamp01(t); name.alpha = k; go.transform.localScale = Vector3.one * Back(k); Hold(paused); yield return null; }
        name.alpha = 1f; go.transform.localScale = Vector3.one;
        Shown++;

        // waits for Let's go: the glow breathes, the food rocks a little
        var clock = 0f;
        while (!pressed)
        {
            clock += Dt;
            glow.transform.localScale = Vector3.one * (1f + 0.06f * Mathf.Sin(clock * 2.4f));
            pic.transform.localRotation = Quaternion.Euler(0f, 0f, 4f * Mathf.Sin(clock * 1.7f));
            if (AutoClose && clock > 0.4f) pressed = true;
            Hold(paused); yield return null;
        }
        Sound("UI/button_crunch_go");
        for (var t = 0f; t < 1f; t += Dt / 0.16f) { var k = Mathf.Clamp01(t); panel.transform.localScale = Vector3.one * (1f - 0.4f * k); var c = panel.color; c.a = 1f - k; panel.color = c; Hold(paused); yield return null; }
        Object.Destroy(panel.gameObject);
    }

    /// Time stays still under the card whatever else starts up in the same frames.
    private static void Hold(bool paused) { if (paused && Time.timeScale != 0f) Time.timeScale = 0f; }

    private static void Sound(string path)
    {
        var c = Resources.Load<AudioClip>(path); if (c != null && AudioManager.Instance != null) AudioManager.Instance.PlaySFX(c);
    }

    private static readonly Color Ink = new Color(0.36f, 0.20f, 0.09f), Soft = new Color(0.47f, 0.31f, 0.20f);
    private static TMP_FontAsset Title() => Resources.Load<TMP_FontAsset>("Fonts & Materials/beachday SDF");
    private static TMP_FontAsset Hand() { var f = Resources.Load<TMP_FontAsset>("Fonts & Materials/Delius SDF"); return f != null ? f : Title(); }

    private static RectTransform Overlay()
    {
        var go = new GameObject("RecipeCard", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var c = go.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 900;
        var sc = go.GetComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(1080f, 1920f); sc.matchWidthOrHeight = 0.5f;
        return (RectTransform)go.transform;
    }

    private static readonly Dictionary<string, Sprite> icons = new Dictionary<string, Sprite>();
    /// The food's picture with its white edge (Resources/UI/icons); the sticker if that file is missing. The project
    /// slices new pictures into pieces on import, so the whole texture is made one sprite here.
    public static Sprite Icon(string food)
    {
        if (icons.TryGetValue(food, out var s) && s != null) return s;
        if (IsCustomer(food)) return icons[food] = Person(food.Substring(Customer.Length));
        var tex = food.StartsWith(Chapter3Shape) ? Resources.Load<Texture2D>(Chapter3Proto.CardPicture(food.Substring(Chapter3Shape.Length))) : Resources.Load<Texture2D>("UI/icons/" + food);
        s = tex != null ? Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f) : Resources.Load<Sprite>("UI/stickers/" + food);
        return icons[food] = s;
    }

    /// The customer's picture: the iced cookie of their head, the one the shop showed for them (Resources/Cookies).
    /// Their own standing picture was tried first (24 December 2026): a whole person is too thin and small on the card.
    private static Sprite Person(string who)
    {
        var s = Resources.Load<Sprite>("Cookies/" + who); if (s != null) return s;
        var cm = Object.FindObjectOfType<CustomerManager>();
        if (cm != null && cm.customerPrefabs != null)
            foreach (var p in cm.customerPrefabs)
                if (p != null && p.name.Replace("Customer", "").Replace("Prefab", "").Trim() == who)
                {
                    var plain = p.sadSpriteRenderer != null ? p.sadSpriteRenderer : p.GetComponent<SpriteRenderer>(); if (plain != null) s = plain.sprite;
                    break;
                }
        return s;
    }

    private static Sprite softGlow;
    private static Sprite SoftGlow()
    {
        if (softGlow != null) return softGlow;
        const int n = 64; var tex = new Texture2D(n, n, TextureFormat.RGBA32, false); var px = new Color[n * n];
        for (var y = 0; y < n; y++) for (var x = 0; x < n; x++)
        {
            float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f; var a = Mathf.Clamp01(1f - Mathf.Sqrt(u * u + v * v)); px[y * n + x] = new Color(1f, 1f, 1f, a * a);
        }
        tex.SetPixels(px); tex.Apply(); return softGlow = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
    }

    private static Image Img(string name, RectTransform parent, Sprite sprite, Color colour)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image)); go.transform.SetParent(parent, false);
        var img = go.GetComponent<Image>(); img.sprite = sprite; img.color = colour; img.raycastTarget = name == "LetsGo"; return img;
    }
    private static TextMeshProUGUI Txt(string name, RectTransform parent, TMP_FontAsset font, float size, Color colour, string words)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI)); go.transform.SetParent(parent, false);
        var t = go.GetComponent<TextMeshProUGUI>(); if (font != null) t.font = font; t.fontSize = size; t.color = colour; t.text = words;
        t.alignment = TextAlignmentOptions.Center; t.raycastTarget = false; t.enableWordWrapping = true; return t;
    }
    private static void Place(RectTransform rt, Vector2 pos, Vector2 size) { rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f); rt.anchoredPosition = pos; rt.sizeDelta = size; }
    private static void Stretch(RectTransform rt) { rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero; }
}
