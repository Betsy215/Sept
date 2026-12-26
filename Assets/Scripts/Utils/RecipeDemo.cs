using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// The new recipe's demo (owner, 24 December 2026: "first time when a new recipe is unlocked, after we show the new
/// recipe card, go to kitchen and play the animation of the entire flow for the player from picking the recipe from the
/// oven and then wait for the kitchen counter to finish all the cooking ... use a hand to click on wherever the player
/// needs to interact with ... a hand clicking on the oven and then pick a recipe, and then there's not gonna be any hand
/// during the animation because it's automatic ... for the juice refill, a hand clicking on the juice bottle ... Let's
/// do this for all new recipes, even for cookies").
///
/// Runs inside <see cref="RecipeCard.Run"/>, after the last card and before the card lets the day go, so everything
/// that waits for the card (the menu book, the lessons, the chapter 2 tutorial) waits for the demo too. The kitchen
/// slides open by itself, a hand taps what the player would tap, the kitchen does the rest with its own code (the real
/// oven, picker, mixer and board), and the kitchen slides shut. Nothing can be tapped meanwhile. The demo's bake fills
/// the table like any bake; it does not earn the journal page (KitchenFlow.Demo), the player's own first bake does.
/// Chapter 3 shows its own cookies on its own counter (Chapter3Proto), not here.
public static class RecipeDemo
{
    /// Off: the card alone, as before 24 December 2026.
    public static bool On = true;
    public static bool Running { get; private set; }
    /// How many demos were played since start-up, and what the last one did (for the play-test drivers).
    public static int Played; public static string Last = "";
    /// Whatever goes wrong, the day is let go after this many seconds on the wall clock. The demo itself counts game
    /// time (the day runs under it; a film made frame by frame keeps its pace), so recordings raise this.
    public static float MaxSeconds = 45f;
    /// How quick the hand is: 1 in the kitchen (one or two taps a demo); a chapter 3 cookie takes up to nine, so there it
    /// is quicker (Chapter3Demo.cs; two cookies on day 1 took 37 s at 1).
    public static float Pace = 1f;

    private static RectTransform canvasRect, hand; private static GameObject canvasGo;
    private static int coconutsBefore = -1;

    public static bool Has(string food) => food == "Juice" || food == "Choux" || food == "Cake" || food == "Cookies" || food == "Coconut" || food == "IceCreamUpgrade";

    /// Demos kept for after the first arrangement (day 2; GamePhaseManager.DemoThenPlay). Null: none.
    public static List<string> Waiting;

    /// `beforePlay`: after both Readys, the arrangement is over: its things do not come back, the day starts next.
    public static IEnumerator Run(List<string> foods, bool beforePlay = false)
    {
        if (!On || Running || foods == null || Chapter3Proto.DayOn || KitchenSceneManager.Instance == null) yield break;
        if (Object.FindObjectOfType<TutorialDirector>() != null) yield break;   // a guided tutorial shows its kitchen itself
        var list = new List<string>(); foreach (var f in foods) if (Has(f)) list.Add(f);
        if (list.Count == 0) yield break;

        Running = true; KitchenFlow.Demo = true; Last = "";
        var phases = Object.FindObjectOfType<GamePhaseManager>();
        var arranging = phases != null && phases.GetCurrentPhase() == GamePhase.ARRANGEMENT;
        // the table's arranging things (Ready, the day 2 hint and its moving hand) are drawn over the kitchen: away for now
        if (arranging) phases.ShowHint(false);
        var ui = arranging ? phases.arrangmentUI : null; var uiWasOn = ui != null && ui.activeSelf;
        if (ui != null) ui.SetActive(false);
        Begin();

        var steps = Safe(Steps(list), Time.unscaledTime);
        while (steps.MoveNext()) yield return steps.Current;

        // always, however the steps ended
        End();
        OvenPicker.Close();
        var ksm = KitchenSceneManager.Instance; if (ksm != null && ksm.IsKitchenOpen) ksm.CloseKitchen();
        if (coconutsBefore >= 0) { CoconutInKitchen.Count = coconutsBefore; coconutsBefore = -1; }
        KitchenFlow.Demo = false; Running = false; Played++;
        if (!beforePlay && ui != null && uiWasOn && phases != null && phases.GetCurrentPhase() == GamePhase.ARRANGEMENT) ui.SetActive(true);
    }

    /// A demo cut off by a scene change (its coroutine dies with the day) must not hold the next day or the next demo:
    /// called when a day's cards are prepared.
    public static void Reset()
    {
        Waiting = null;
        if (!Running && !KitchenFlow.Demo) return;
        End(); Running = false; KitchenFlow.Demo = false; coconutsBefore = -1;
    }

    /// Short words on a taped note while a demo plays (owner, 24 December 2026: "let's add banner tutorial during new
    /// recipe animation then", "just some short ones, for short animation, just one line is fine, for longer ones, you
    /// can do a few", "you can describe the recipe or describe the steps"). One line for a short demo; choux and cake
    /// go on with the cooking (CookWords).
    private static string Words(string food)
    {
        switch (food)
        {
            case "Juice": return "Juice low? Tap the bottle";
            case "Choux": return "Tap the oven, pick choux";
            case "Cake": return "Tap the oven, pick cake";
            case "Cookies": return "Tap the oven, pick cookies";
            case "Coconut": return "Tap the palm tree for a coconut";
            case "IceCreamUpgrade": return "Ice cream low? Tap the blender";
        }
        return "";
    }

    /// The line for what choux and cake are at: in the oven, at the mixer, at the fruit board.
    private static string CookWords(string food)
    {
        if (OvenKitchenBase.IsRecipeBaking(food)) return food == "Cake" ? "The sponge is baking" : "The choux are baking";
        if (KitchenFlow.Mixing) return "The mixer adds the cream";
        if (KitchenFlow.Cutting) return food == "Cake" ? "Fruit on top, and done!" : "A little fruit, and done!";
        return "";
    }

    private static IEnumerator Steps(List<string> foods)
    {
        yield return new WaitForSeconds(0.25f);
        if (KitchenSceneManager.Instance != null && !KitchenSceneManager.Instance.IsKitchenOpen) yield return KitchenSwipe.SlideOpen();   // day 2: already in it
        var waited = 0f;
        while (!SceneManager.GetSceneByName("KitchenScene").isLoaded && waited < 5f) { waited += Time.deltaTime; yield return null; }
        if (!SceneManager.GetSceneByName("KitchenScene").isLoaded) { Last += "noKitchen "; yield break; }
        yield return new WaitForSeconds(0.7f);
        foreach (var food in foods)
        {
            Say(Words(food), false);
            yield return new WaitForSeconds(0.6f);          // a moment to read before the hand comes
            if (food == "Juice") yield return Juice();
            else if (food == "Coconut") yield return Coconut();
            else if (food == "IceCreamUpgrade") yield return Blender();
            else yield return Oven(food);
            yield return new WaitForSeconds(0.5f);
        }
        Hush();
        yield return KitchenSwipe.SlideClose();
        yield return new WaitForSeconds(0.3f);
    }

    /// A hand taps the oven, then the recipe's note on the picker; then no hand: the oven bakes, and for choux and cake
    /// the mixer and the board follow by themselves, until the dessert has left for the table.
    private static IEnumerator Oven(string food)
    {
        var recipes = OvenAssigner.RecipesOnTheMenu();
        if (!recipes.Contains(food)) { Last += food + ":offMenu "; yield break; }
        var ovens = new List<OvenKitchenBase>(Object.FindObjectsOfType<OvenKitchenBase>());
        ovens.Sort((a, b) => string.CompareOrdinal(SpotName(a), SpotName(b)));   // the top oven first
        OvenKitchenBase oven = null;
        foreach (var o in ovens) if (o.owned && !o.IsBaking && o.gameObject.activeInHierarchy) { oven = o; break; }
        if (oven == null) { Last += food + ":noOven "; yield break; }

        if (recipes.Count == 1) yield return Tap(oven.transform, () => oven.StartBake(food));   // one recipe: the oven starts at once, as in play
        else
        {
            yield return Tap(oven.transform, () => OvenPicker.Open(oven, recipes));
            yield return new WaitForSeconds(0.35f);
            var note = GameObject.Find("Note_" + food);
            if (note == null) { OvenPicker.Close(); oven.StartBake(food); }
            else yield return Tap(note.transform, () => { var b = note != null ? note.GetComponent<Button>() : null; if (b != null) b.onClick.Invoke(); });
        }
        // the kitchen cooks by itself now
        var from = Time.time;
        yield return new WaitForSeconds(0.3f);
        while (Time.time - from < 25f && (OvenKitchenBase.IsRecipeBaking(food) || KitchenFlow.Busy(food)))
        {
            if (KitchenFlow.Handles(food)) Say(CookWords(food), false);
            yield return null;
        }
        Last += food + ":baked" + (Time.time - from).ToString("F1") + " ";
        yield return new WaitForSeconds(0.6f);
    }

    private static IEnumerator Juice()
    {
        var bottle = Object.FindObjectOfType<JuiceInKitchen>();
        if (bottle == null || !bottle.gameObject.activeInHierarchy) { Last += "Juice:noBottle "; yield break; }
        yield return Tap(bottle.transform, () => bottle.OnPointerClick(new PointerEventData(EventSystem.current)));
        Last += "Juice:refilled ";
        yield return new WaitForSeconds(0.9f);
    }

    /// A hand takes one coconut off the palm. The tray on the table is full at a day's start, so the demo only shows the
    /// take; the palm has its four again when the demo ends.
    private static IEnumerator Coconut()
    {
        var palm = Object.FindObjectOfType<CoconutInKitchen>();
        if (palm == null || !palm.gameObject.activeInHierarchy) { Last += "Coconut:noPalm "; yield break; }
        coconutsBefore = CoconutInKitchen.Count;
        yield return Tap(palm.transform, () => palm.DemoTake());
        Last += "Coconut:taken ";
        yield return new WaitForSeconds(0.9f);
    }

    /// The bigger ice cream station: a hand taps the blender, which blends every flavour.
    private static IEnumerator Blender()
    {
        var blender = Object.FindObjectOfType<BlenderAnim>();
        if (blender == null || !blender.gameObject.activeInHierarchy) { Last += "Blender:none "; yield break; }
        yield return Tap(blender.transform, () => blender.Blend());
        var from = Time.time; yield return null;
        while (blender != null && blender.IsBlending && Time.time - from < 12f) yield return null;
        Last += "Blender:blended ";
        yield return new WaitForSeconds(0.4f);
    }

    /// The banner: the tutorials' taped note (TapedNote). In the kitchen on the floor at the bottom, clear of the counter,
    /// the picker and the cabinets; at chapter 3's counter over the room's floor, above the trays (no customer is in).
    /// The same words again leave the note as it is.
    private static RectTransform note; private static TextMeshProUGUI noteWords;
    private const float NoteWide = 860f, NoteHigh = 180f, NoteFloor = 34f, NoteCounter = 0.04f;

    public static void Say(string text, bool counter)
    {
        if (canvasRect == null || string.IsNullOrEmpty(text)) return;
        if (note == null)
        {
            var paper = NewImage("DemoNote", canvasRect, Color.white); paper.raycastTarget = false; note = paper.rectTransform;
            var go = new GameObject("Words", typeof(RectTransform)); go.transform.SetParent(note, false);
            noteWords = go.AddComponent<TextMeshProUGUI>(); noteWords.raycastTarget = false;
            TapedNote.Dress(paper, noteWords, 54f); TapedNote.FitWords(noteWords.rectTransform);
            note.SetSiblingIndex(1);                         // over the sheet, under the hand
        }
        else if (note.gameObject.activeSelf && noteWords.text == text) return;
        note.anchorMin = note.anchorMax = new Vector2(0.5f, counter ? 0.5f : 0f); note.pivot = new Vector2(0.5f, counter ? 0.5f : 0f);
        note.sizeDelta = new Vector2(NoteWide, NoteHigh); note.anchoredPosition = new Vector2(0f, counter ? canvasRect.rect.height * NoteCounter : NoteFloor);
        noteWords.text = text; note.gameObject.SetActive(true);
        note.GetComponent<TapedNote>().Appear();
    }

    public static void Hush() { if (note != null) note.gameObject.SetActive(false); }

    /// The hand comes down onto the thing, presses, the thing does its job, the hand goes.
    public static IEnumerator Tap(Transform target, System.Action act)
    {
        if (hand == null || target == null) { if (act != null) act(); yield break; }
        var to = Spot(target) + new Vector2(0f, 10f);   // the fingertip (the picture's bottom middle) on it
        var from = to + new Vector2(70f, 240f);
        hand.localScale = Vector3.one; hand.gameObject.SetActive(true);
        for (var t = 0f; t < 1f; t += Time.deltaTime * Pace / 0.5f) { hand.anchoredPosition = Vector2.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t)); yield return null; }
        hand.anchoredPosition = to;
        yield return new WaitForSeconds(0.3f / Pace);
        hand.localScale = Vector3.one * 0.86f;          // pressed
        yield return new WaitForSeconds(0.14f / Pace);
        if (act != null && target != null) act();
        hand.localScale = Vector3.one;
        yield return new WaitForSeconds(0.5f / Pace);
        hand.gameObject.SetActive(false);
    }

    /// The thing's middle on the demo's canvas, whatever canvas the thing is drawn on.
    private static Vector2 Spot(Transform target)
    {
        var rt = target as RectTransform;
        var world = rt != null ? rt.TransformPoint(rt.rect.center) : target.position;
        var canvas = target.GetComponentInParent<Canvas>(); canvas = canvas != null ? canvas.rootCanvas : null;
        var cam = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
        var screen = RectTransformUtility.WorldToScreenPoint(cam, world);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screen, null, out var local);
        return local;
    }

    private static string SpotName(OvenKitchenBase o) => o.transform.parent != null ? o.transform.parent.name + "/" + o.name : o.name;

    /// Runs the steps so that an error or a hang in them cannot hold the day: nested steps are walked here, an exception
    /// ends the demo with a warning, and so does MaxSeconds.
    public static IEnumerator Safe(IEnumerator steps, float startedAt)
    {
        var stack = new Stack<IEnumerator>(); stack.Push(steps);
        while (stack.Count > 0)
        {
            if (Time.unscaledTime - startedAt > MaxSeconds) { Debug.LogWarning("[RecipeDemo] ran too long: ended."); Last += "timeout "; yield break; }
            bool moved; object current = null;
            try { moved = stack.Peek().MoveNext(); if (moved) current = stack.Peek().Current; }
            catch (System.Exception ex) { Debug.LogWarning("[RecipeDemo] ended early: " + ex.Message); Last += "error "; yield break; }
            if (!moved) { stack.Pop(); continue; }
            if (current is IEnumerator inner) { stack.Push(inner); continue; }
            yield return current;
        }
    }

    /// The demo's sheet (nothing under it takes a tap) and its hand; End takes them away. Also used by chapter 3's demos.
    public static void End() { if (canvasGo != null) Object.Destroy(canvasGo); canvasGo = null; hand = null; canvasRect = null; note = null; noteWords = null; }
    public static void Begin()
    {
        End(); Pace = 1f;
        canvasGo = new GameObject("RecipeDemoCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 60;   // above the kitchen and its picker
        var scaler = canvasGo.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920); scaler.matchWidthOrHeight = 0.5f;
        canvasRect = (RectTransform)canvasGo.transform;

        var blocker = NewImage("Blocker", canvasRect, new Color(0f, 0f, 0f, 0f)); blocker.raycastTarget = true;   // no taps reach the game meanwhile
        var brt = blocker.rectTransform; brt.anchorMin = Vector2.zero; brt.anchorMax = Vector2.one; brt.offsetMin = brt.offsetMax = Vector2.zero;

        var handImage = NewImage("Hand", canvasRect, Color.white); handImage.raycastTarget = false;
        var handSprite = Resources.Load<Sprite>("Tutorial/pointer_hand"); if (handSprite == null) handSprite = Resources.Load<Sprite>("Tutorial/arrow");
        handImage.sprite = handSprite; handImage.preserveAspect = true;
        hand = handImage.rectTransform; hand.anchorMin = hand.anchorMax = new Vector2(0.5f, 0.5f); hand.pivot = new Vector2(0.5f, 0f);
        hand.sizeDelta = new Vector2(170f, 170f);
        GlowFx.Shine(handImage);
        hand.gameObject.SetActive(false);
    }

    private static Image NewImage(string name, RectTransform parent, Color colour)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image)); go.transform.SetParent(parent, false);
        var img = go.GetComponent<Image>(); img.color = colour; return img;
    }
}
