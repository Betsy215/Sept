using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;
using TMPro;

public enum GamePhase
{
    ARRANGEMENT, // Player can drag items around
    PLAYING // Normal gameplay - serving customers
}

public class GamePhaseManager : MonoBehaviour
{
    [Header("UI References")] public GameObject arrangmentUI;
    public Button doneButton;

    [Header("Game References")] public LevelManager levelManager;
    public OrderSystem orderSystem;
    public CustomerManager customerManager;
    public TableLayer tableLayer;
    public RefillSystem refillSystem;

    [Header("Tutorial")] public GameObject tutorialPanel;

    [Header("Level-Specific Tutorial Text")] [Tooltip("Text component inside tutorial panel to display messages")]
    public TextMeshProUGUI tutorialText;

    [Tooltip("Tutorial messages that rotate based on level (flexible array length)")]
    public string[] levelTutorialMessages = new string[]
    {
        "Drag to arrange table",
        "Hold on item to refill",
        "The fast you serve, the more tips you earn!"
    };

    [Header("Debug")] public bool enableDebugLogs = true;

    // Private variables
    private GamePhase currentPhase = GamePhase.ARRANGEMENT;
    private bool firstDaySkipped;   // day 1 goes straight into play once per scene load (owner, 31 October 2026)

    // Two Ready buttons (owner, 18 November 2026: "have a ready button in both kitchen and game scene, after one
    // button is clicked, go to the other scene, only start game when both ready is clicked"). One button, shown on
    // both: on the table it answers for the table, in the kitchen (moved down onto the rug) for the kitchen.
    private bool tableReady, kitchenReady, inKitchen;
    private Vector2 doneButtonHome; private bool doneButtonHomeKept;
    private ArrangeHintAnim kitchenHint;
    private const string TableHint = "Drag to arrange your table", KitchenHint = "Drag to arrange your kitchen";   // the short, one-line words (owner, 19 November late: the two-line banner was too much)
    private bool tableDemoPlayed, kitchenDemoPlayed, lessonInKitchen;   // the lesson's moving hand plays once in each place
    // The handle's lesson is day 3's alone (HandleLesson) since 26 December 2026 (owner: "the day two tutorial is a little
    // messy", "the handle tutorial is a little weird"): day 2 showed it twice more, on the table and in the kitchen.

    /// The arrangement's hint (the card and the hand moving an item): on the first arrangement a player meets, which is
    /// day 2, on the table and in the kitchen, and on no later day (owner, 19 November 2026: "let's show drag to
    /// arrangement banner the first time player needs to do this, that is level 2. for the other levels we won't show").
    /// In the kitchen the card sits low, over the opening under the counter, clear of the coffee bags and the table.
    /// The day's "New recipe!" card comes after it (26 December 2026, RecipeCard.WaitsForLessons).
    public bool HintDue => FirstArrangement && !RecipeCard.Running;
    /// The first arrangement a player meets, whatever is on the screen now.
    public bool FirstArrangement => SessionManager.Instance != null && SessionManager.Instance.ArrangeTutorialDue && !SkipsArrangement
                           && currentPhase == GamePhase.ARRANGEMENT && FindObjectOfType<TutorialDirector>() == null
                           // never in the chapter 2 tutorial: our Start can run before LevelManager adds the director
                           // (owner, 22 November 2026: "just don't show it in chapter2 tutorial")
                           && !TutorialDirector.IsDue2(SessionManager.Instance);

    /// Day 1 comes pre-arranged: no drag, no Ready; the arrangement is taught on day 2 (owner, 31 October 2026).
    /// The tutorial day (level 0 while the tutorial is due) keeps its own flow.
    public bool SkipsArrangement => SessionManager.Instance != null && SessionManager.Instance.GetCurrentLevelIndex() == 0
                                    && !TutorialDirector.IsDue(SessionManager.Instance);
    private ServeableItem[] allFoodItems;

    // Draggable objects in the scene (ServeableItem + CoffeeMachine). Rebuilt on each phase change
    // instead of scanning every MonoBehaviour in the scene on every drag/overlap callback.
    private readonly List<IDraggable> draggableItems = new();

    private void Awake()
    {
        // Fill the item list before any Start runs. LevelManager.Start also calls StartArrangementPhase,
        // and Unity does not guarantee which Start runs first; with an empty list, loading saved
        // positions would throw and abort LevelManager.Start (popup canvas left up, every tap refused).
        EnsureFoodItems();
    }

    private void Start()
    {
        InitializeGamePhase();
    }

    private void EnsureFoodItems()
    {
        if (allFoodItems != null && allFoodItems.Length > 0) return;
        allFoodItems = levelManager != null && levelManager.serveableItems != null && levelManager.serveableItems.Length > 0
            ? levelManager.serveableItems
            : FindObjectsOfType<ServeableItem>();
    }

    private void InitializeGamePhase()
    {
        // Get all food items from LevelManager
        if (levelManager != null)
            allFoodItems = levelManager.serveableItems;
        else
            allFoodItems = FindObjectsOfType<ServeableItem>();

        if (refillSystem == null)
            refillSystem = FindObjectOfType<RefillSystem>();

        doneButton.onClick.AddListener(OnDoneButtonClicked);
        // Ready's place on the table, kept before any tap (a press moves it down for a moment)
        doneButtonHome = ((RectTransform)doneButton.transform).anchoredPosition; doneButtonHomeKept = true;
        // a little smaller (owner, 26 November 2026: "resize the button to be slightly smaller")
        doneButton.transform.localScale *= ReadyScale;

        // Start in arrangement phase
        StartArrangementPhase();
        StartCoroutine(ReadyAboveBackRow());

        DebugLog("GamePhaseManager initialized");
    }

    public void StartArrangementPhase()
    {
        // LevelManager.Start and our own Start both call this on a load; the second call must not undo the day 1 skip
        if (firstDaySkipped) return;
        currentPhase = GamePhase.ARRANGEMENT;
        DebugLog("=== ARRANGEMENT PHASE STARTED ===");

        RefreshDraggableCache();
        KitchenArrange.BeginDay();   // the kitchen is arranged in the same phase (16 November 2026)
        tableReady = false; kitchenReady = false;

        LoadSavedFoodPositions();
        // every other food starts with its whole box inside the drag area, as a drag keeps it; saved and scene places
        // were checked by the centre only, so a box could start in the phone's home bar gap (owner, 23 November 2026).
        // Done before the push-off too, so the push-off clears what this nudge makes: a newly bought Cake in its default
        // corner was nudged up onto the Bread at its default place, red with Ready grey (play test, 10 December 2026)
        KeepBoxesOnTable();
        FixedStation.Place(tableLayer, allFoodItems);   // the chapter's fixed food on its station, bottom left (owner, 16 October)
        FixedStation.PushOthersOff(tableLayer, allFoodItems);   // nothing may sit on the station (owner, 18 October)
        KeepBoxesOnTable();
        EnableArrangementMode();
        DisableGameplaySystems();
        arrangmentUI.gameObject.SetActive(true);
        ShowHint(false); if (hintSoon != null) StopCoroutine(hintSoon); hintSoon = StartCoroutine(HintSoon());

        // Initial button state check
        StartCoroutine(DelayedButtonStateUpdate());
        if (doneButton != null) GlowFx.Shine(doneButton.GetComponent<Image>());   // C on Ready, table and kitchen (owner, 18 November 2026); off while Ready is off
        StartCoroutine(TagNewThings());

        if (refillSystem != null)
            refillSystem.NotifyPhaseChange(currentPhase);

        if (SkipsArrangement) { firstDaySkipped = true; StartCoroutine(SkipArrangement()); }
    }

    /// The first arrangement's hint comes a moment after the day is laid out: its lesson moves one of the things, and this
    /// phase is started twice on a load (26 December 2026; until then the day's card stood over the table meanwhile).
    private Coroutine hintSoon;
    private IEnumerator HintSoon() { yield return new WaitForSecondsRealtime(0.6f); hintSoon = null; if (currentPhase == GamePhase.ARRANGEMENT) ShowHint(true); }

    /// Day 1: the table as laid out (saved positions or the scene's), then play, as if Ready were tapped.
    /// One frame later, so every Start of the load has run (LevelManager adds the menu book and the tint in its Start).
    private IEnumerator SkipArrangement()
    {
        yield return null;
        if (currentPhase != GamePhase.ARRANGEMENT) yield break;
        OnDoneButtonClicked();
    }

    /// TestFlight and editor only (TestTutorialSkip): the arrangement lessons (hint, item and handle demos) marked seen and put away.
    public void SkipLessonsForTest()
    {
        if (SessionManager.Instance != null) SessionManager.Instance.MarkArrangeTutorialSeen();
        tableDemoPlayed = kitchenDemoPlayed = true; RecipeCard.Pending.Clear();
        ShowHint(false);
    }

    /// The hint's card, words and moving hand: on while the tutorial's arrangement wants them (and `show`: the menu
    /// book hides them while it is open). In the kitchen the words name the kitchen and the hand moves a kitchen thing.
    public void ShowHint(bool show)
    {
        var on = show && HintDue;
        // a running lesson belongs to the place and moment it began in; cut short by the menu book or by the other place
        // opening (not by the player's own touch), it plays again when its place is shown again
        if (ArrangeLesson.Cancel())
        {
            if (lessonInKitchen) kitchenDemoPlayed = false; else tableDemoPlayed = false;
        }
        // every place a kitchen piece may stand is lit while the kitchen's lesson is up (owner, 29 November 2026)
        KitchenArrange.ShowPlaces(on && inKitchen);
        if (kitchenHint != null && !(on && inKitchen)) { Destroy(kitchenHint.gameObject); kitchenHint = null; }
        if (tutorialPanel != null) tutorialPanel.SetActive(on);
        // the old lesson picture (a hand moving a bread basket) is gone; the banner stays, and the hand moves a real
        // thing once (owner, 19 November 2026)
        var oldAnim = tutorialPanel != null ? tutorialPanel.transform.Find("AnimationContainer") : null;
        if (oldAnim != null) oldAnim.gameObject.SetActive(false);
        var card = arrangmentUI != null ? arrangmentUI.transform.Find("HintCard") : null;
        var note = DressHintNote(card);
        var wasShown = card != null && card.gameObject.activeSelf;
        if (tutorialText != null) tutorialText.gameObject.SetActive(on);
        if (card != null) card.gameObject.SetActive(on);
        if (!on) return;
        PlaceHint(card as RectTransform);
        if (tutorialText != null) tutorialText.text = inKitchen ? KitchenHint : TableHint;
        // the taped note slides in when it newly shows (the menu book closing, the first arrangement); the kitchen's
        // words on a note already up just change
        if (!wasShown && note != null) note.Appear();
        // The lesson on a real thing, once in each place: a food on the table, the coffee bags in the kitchen
        var demoCanvas = arrangmentUI != null ? arrangmentUI.transform as RectTransform : null;
        if (!inKitchen && !tableDemoPlayed)
        {
            var cam = Camera.main;
            if (cam != null && LessonMove(out var thing, out var to))
            {
                tableDemoPlayed = true; lessonInKitchen = false;
                ArrangeLesson.Play(thing, to, cam, demoCanvas);
            }
        }
        else if (inKitchen && !kitchenDemoPlayed)
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByName("KitchenScene"); Transform bags = null, bg = null;
            if (scene.isLoaded) foreach (var rootGo in scene.GetRootGameObjects()) foreach (var t in rootGo.GetComponentsInChildren<Transform>(true)) { if (t.name == "coffee" && bags == null) bags = t; if (t.name == "bg" && bg == null) bg = t; }
            if (bags != null && bg != null && bags.gameObject.activeInHierarchy)
            {
                kitchenDemoPlayed = true; lessonInKitchen = true;
                var brt = (RectTransform)bags; var bgrt = (RectTransform)bg; var c = new Vector3[4]; brt.GetWorldCorners(c);
                var foot = (c[0] + c[3]) / 2f; var r = bgrt.rect;                // down onto the counter and back (the banner lies over the opening below)
                var dest = bgrt.TransformPoint(new Vector3(r.xMin + 0.30f * r.width, r.yMin + 0.47f * r.height, 0f));
                var kc = bags.GetComponentInParent<Canvas>(); var kcam = kc != null && kc.renderMode != RenderMode.ScreenSpaceOverlay ? kc.rootCanvas.worldCamera : null;
                ArrangeLesson.Play(bags, bags.position + (dest - foot), kcam, demoCanvas);
            }
        }
    }

    /// What the table's lesson moves and where to: a food the player knows first (the new one has its card after this
    /// lesson), over free table to a free place, so nothing turns red on the way (until 26 December 2026 the coffee station
    /// was carried over the juice and the apples). False when the table is too full: then the words alone.
    private bool LessonMove(out Transform thing, out Vector3 to)
    {
        thing = null; to = Vector3.zero;
        if (allFoodItems == null || tableLayer == null) return false;
        var sm = SessionManager.Instance; var tb = tableLayer.InteractiveBounds;
        foreach (var fresh in new[] { false, true })
            foreach (var item in allFoodItems)
            {
                if (item == null || !item.gameObject.activeInHierarchy || FixedStation.IsFixed(item)) continue;
                if (sm.IsNewToArrange("Food:" + item.GetFoodType()) != fresh) continue;
                var drag = item.GetComponent<DraggableFood>(); if (drag == null) continue;
                var from = drag.RestPosition; var best = 0f;
                for (var x = tb.min.x; x <= tb.max.x; x += 0.2f)
                    for (var y = tb.min.y; y <= tb.max.y; y += 0.2f)
                    {
                        var p = new Vector3(x, y, from.z); var far = Vector2.Distance(p, from);
                        if (far < 0.9f || far > 2.2f || far <= best || !drag.PathFree(from, p)) continue;
                        best = far; to = p;
                    }
                if (best <= 0f) continue;
                thing = item.transform; return true;
            }
        return false;
    }

    private TapedNote hintNote;

    /// The hint card becomes the taped note every tutorial banner is (owner, 27 November 2026), once: torn paper with the
    /// tape in the middle, its words (a sibling in the scene) moved inside it in Delius bold, so they travel with it.
    private TapedNote DressHintNote(Transform card)
    {
        if (hintNote != null || card == null) return hintNote;
        var image = card.GetComponent<Image>(); if (image == null) return null;
        var crt = (RectTransform)card;
        crt.sizeDelta = new Vector2(940f, 210f);
        hintNote = TapedNote.Dress(image, tutorialText, 64f);
        if (tutorialText != null) { tutorialText.rectTransform.SetParent(crt, false); TapedNote.FitWords(tutorialText.rectTransform); }
        return hintNote;
    }

    private Vector3 hintCardHome, hintTextHome, hintCardScale = Vector3.one, hintTextScale = Vector3.one; private bool hintHomeKept;
    // over the big opening under the counter (owner, 22 November 2026: back here from the kitchen floor, "put the drag to
    // arrange your kitchen banner in the previous location")
    private const float KitchenHintFromTop = 0.653f, KitchenHintScale = 1f;

    /// The card and its words at their own place on the table; in the kitchen lower, over the opening under the
    /// counter, so the coffee bags' shelf and the kitchen table stay clear (owner, 19 November 2026).
    private void PlaceHint(RectTransform card)
    {
        var words = tutorialText != null ? tutorialText.rectTransform : null;
        if (card == null) return;
        if (!hintHomeKept) { hintCardHome = card.localPosition; hintCardScale = card.localScale; if (words != null) { hintTextHome = words.localPosition; hintTextScale = words.localScale; } hintHomeKept = true; }
        card.localPosition = hintCardHome; if (words != null) words.localPosition = hintTextHome;
        card.localScale = hintCardScale; if (words != null) words.localScale = hintTextScale;
        var canvas = arrangmentUI != null ? arrangmentUI.transform as RectTransform : null;
        if (!inKitchen || canvas == null) return;
        var want = canvas.TransformPoint(new Vector3(0f, canvas.rect.yMax - KitchenHintFromTop * canvas.rect.height, 0f)).y;
        var move = new Vector3(0f, want - card.position.y, 0f);
        card.position += move; if (words != null && words.parent != card) words.position += move;   // inside the note since 27 November 2026
        card.localScale = hintCardScale * KitchenHintScale; if (words != null) words.localScale = hintTextScale * KitchenHintScale;
    }

    /// Ready sits just above the table's back row (owner, 26 November 2026: "during arrangement, move ready button around
    /// so it doesn't cover up candy jar"): it stood on the row itself, over the hen and half the jar. The row's top
    /// is measured on the real things (the hen, the jar, the pots), so every screen size gets its own place.
    /// Where Ready stands (owner, 26 November 2026: "keep them same position in kitchen and in game scene, find a spot
    /// that works for both"): 0 = table above the back row, kitchen on the rug; 1 = the table's spot in both; 2 = the
    /// kitchen's rug spot (bottom middle) in both. Set to the owner's pick once seen.
    public static int ReadySpot = 1;   // 3 = right of the middle and a little above the table's spot, over the kitchen window
    /// The owner's pick (26 November 2026): "put ready button in option 1, make it slightly higher, resize the button to be
    /// slightly smaller": spot 1, ReadyLift canvas units above the back row's clearance, ReadyScale of its old size.
    public const float ReadyLift = 40f, ReadyScale = 0.88f;
    private Vector2 RightSpot(RectTransform canvas)
    {
        var w = canvas != null ? canvas.rect.width : 1080f;
        return new Vector2(w * 0.22f, doneButtonHome.y + 60f);
    }
    private const float ReadyVisibleShare = 0.56f, ReadyGap = 18f;   // the cookie fills about this share of the button's height; canvas units of air above the row
    private System.Collections.IEnumerator ReadyAboveBackRow()
    {
        yield return null; yield return null;   // the back row is laid out in the first frames (CandyJar.Ensure, TableBackRowAlign)
        if (doneButton == null) yield break;
        var cam = Camera.main; var rt = (RectTransform)doneButton.transform; var parent = rt.parent as RectTransform;
        if (cam == null || parent == null) yield break;
        var top = float.MinValue; var any = false;
        var decor = GameObject.Find("TableDecor");
        if (decor != null) foreach (var r in decor.GetComponentsInChildren<SpriteRenderer>()) { if (!r.enabled) continue; top = Mathf.Max(top, r.bounds.max.y); any = true; }
        var hen = FindObjectOfType<MoneyFlipClock>();
        if (hen != null) foreach (var r in hen.GetComponentsInChildren<Renderer>()) { if (!r.enabled) continue; top = Mathf.Max(top, r.bounds.max.y); any = true; }
        if (!any) yield break;
        var canvas = rt.GetComponentInParent<Canvas>();
        var uiCam = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
        var screen = cam.WorldToScreenPoint(new Vector3(rt.position.x, top, 0f));
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screen, uiCam, out var local)) yield break;
        var half = rt.rect.height * Mathf.Abs(rt.localScale.y) * ReadyVisibleShare / 2f;
        var y = local.y + ReadyGap + half;
        if (ReadySpot == 2) { KitchenShown(inKitchen); yield break; }   // the rug spot on the table too
        // anchoredPosition and the parent's local space share the origin here (the button is anchored at the canvas's middle)
        if (y > doneButtonHome.y) doneButtonHome = new Vector2(doneButtonHome.x, doneButtonHome.y + (y - rt.localPosition.y));   // else already clear of the row
        if (ReadySpot == 1) { doneButtonHome += new Vector2(0f, ReadyLift); rt.anchoredPosition = doneButtonHome; yield break; }   // the same spot in the kitchen
        if (ReadySpot == 3) { KitchenShown(inKitchen); yield break; }
        if (!inKitchen) rt.anchoredPosition = doneButtonHome;
    }

    /// The kitchen opened or closed while arranging (KitchenArrangeRunner): the Ready button goes down onto the
    /// kitchen's rug, clear of the counter, and answers for the kitchen; the hint names the kitchen.
    public void KitchenShown(bool open)
    {
        if (this == null) return;
        inKitchen = open;
        if (doneButton != null)
        {
            var rt = (RectTransform)doneButton.transform;
            if (!doneButtonHomeKept) { doneButtonHome = rt.anchoredPosition; doneButtonHomeKept = true; }
            var canvas = arrangmentUI != null ? arrangmentUI.transform as RectTransform : null;
            if (ReadySpot == 1) rt.anchoredPosition = doneButtonHome;   // one place for both: the table's spot above the back row
            else if (ReadySpot == 3) rt.anchoredPosition = RightSpot(canvas);   // one place for both: right of the middle, a little higher
            else if (canvas != null && (open || ReadySpot == 2))
            {
                // on the rug: its own height (the button is drawn at scale 2) and the phone's home-bar strip above the bottom edge
                var safeBottom = Screen.height > 0 ? Screen.safeArea.yMin / Screen.height * canvas.rect.height : 0f;
                rt.anchoredPosition = new Vector2(0f, -canvas.rect.height / 2f + safeBottom + rt.rect.height * Mathf.Abs(rt.localScale.y) / 2f + 60f);
            }
            else rt.anchoredPosition = doneButtonHome;
        }
        if (currentPhase == GamePhase.ARRANGEMENT) { ShowHint(true); UpdateDoneButtonState(); }
    }

    /// "NEW" on what was bought since the last day (owner, 18 November 2026), a moment after the load, when every
    /// thing on the table has been switched on or off.
    private IEnumerator TagNewThings()
    {
        yield return new WaitForSeconds(0.25f);
        NewTag.ClearWorld(); GlowFx.ClearWorld();
        var sm = SessionManager.Instance;
        if (sm == null || currentPhase != GamePhase.ARRANGEMENT || SkipsArrangement) yield break;
        if (allFoodItems != null)
            foreach (var item in allFoodItems)
                if (item != null && item.gameObject.activeInHierarchy && (sm.IsNewToArrange("Food:" + item.GetFoodType()) || sm.IsNewToArrange("Upgrade:" + item.GetFoodType())))
                { NewTag.OnWorld(item.transform); GlowFx.NewWorld(item.transform); }   // B: the white glow and stars (owner, 18 November 2026)
        foreach (var decor in FindObjectsOfType<DecorGate>())
            if (decor != null && sm.IsNewToArrange("Decor:" + decor.decorName)) { NewTag.OnWorld(decor.transform); GlowFx.NewWorld(decor.transform); }
        // only its own upgrade: the cups' upgrade (Upgrade:Coffee) marks the cups, not the machine (owner, 19 November 2026)
        if (sm.IsNewToArrange("Upgrade:CoffeeMachine"))
            foreach (var machine in FindObjectsOfType<CoffeeMachine>())
                if (machine != null && machine.gameObject.activeInHierarchy) { NewTag.OnWorld(machine.transform); GlowFx.NewWorld(machine.transform); }
    }

    /// <summary>
    /// Gets the current level number from SessionManager or defaults to 1
    /// </summary>
    private int GetCurrentLevel()
    {
        if (SessionManager.Instance != null)
            return SessionManager.Instance.GetCurrentLevelIndex() + 1; // +1 because SessionManager is 0-based

        DebugLog("Could not determine current level, defaulting to Level 1");
        return 1;
    }

    private IEnumerator DelayedButtonStateUpdate()
    {
        // Wait for draggable components to fully initialize
        yield return new WaitForSeconds(0.2f);
        UpdateDoneButtonState();
        DebugLog("Initial done button state updated");
    }

    /// A day without the truck's table (chapter 3, 21 December 2026): straight to play, nothing to arrange, none of
    /// the table's systems started.
    public void PlayWithoutTable()
    {
        currentPhase = GamePhase.PLAYING;
        if (arrangmentUI != null) arrangmentUI.gameObject.SetActive(false);
    }

    public void StartPlayPhase()
    {
        currentPhase = GamePhase.PLAYING;
        DebugLog("=== PLAY PHASE STARTED ===");
        InterstitialAdService.DayPlayedThisLaunch = true;   // from now on the between-days ad may come (none before the first day of a launch)
        if (SessionManager.Instance != null && !TutorialDirector.DemoRunning)
            AnalyticsLog.DayStarted(SessionManager.Instance.GetCurrentLevelIndex());

        if (refillSystem != null)
            refillSystem.NotifyPhaseChange(currentPhase);

        // Disable dragging
        DisableArrangementMode();

        // a one-time lesson for this day holds the first customer before the day's systems start (DayLessons)
        if (!TutorialDirector.DemoRunning) DayLessons.OnPlayStart();

        // Enable gameplay systems
        EnableGameplaySystems();

        arrangmentUI.gameObject.SetActive(false);
        ShowHint(false);
        NewTag.ClearWorld(); GlowFx.ClearWorld();
        // seen: not new tomorrow. The demos (both tutorials) skip the arrangement, so what is new waits for the next one.
        if (SessionManager.Instance != null && !TutorialDirector.DemoRunning) SessionManager.Instance.ClearNewToArrange();
        if (CandyGift.Due && FindObjectOfType<TutorialDirector>() == null) StartCoroutine(CandyGift.Run());   // day 3: the candy jar arrives with two candies
    }

    /// <summary>
    /// Collect the draggable components (the concrete IDraggable implementers) once per phase change.
    /// </summary>
    private void RefreshDraggableCache()
    {
        draggableItems.Clear();

        var serveables = allFoodItems != null && allFoodItems.Length > 0
            ? allFoodItems
            : FindObjectsOfType<ServeableItem>();
        foreach (var item in serveables)
            if (item != null) draggableItems.Add(item);

        foreach (var machine in FindObjectsOfType<CoffeeMachine>())
            if (machine != null) draggableItems.Add(machine);

        DebugLog($"Cached {draggableItems.Count} draggable items");
    }

    private static bool IsLive(IDraggable item)
    {
        var behaviour = item as MonoBehaviour;
        return behaviour != null && behaviour.gameObject.activeInHierarchy;
    }

    private void EnableArrangementMode()
    {
        foreach (var item in draggableItems)
        {
            if (!IsLive(item)) continue;

            item.InitializeDragging(tableLayer, this, allFoodItems);
            item.SetDraggingEnabled(true);
            if (FixedStation.IsFixed(item as Component) && !FixedStation.IsHandle(item as Component))
            {
                // the cups cannot be dragged on their own: the machine is the station's handle and the cups follow it
                var d = ((Component)item).GetComponent<DraggableFood>(); if (d != null) d.SetDraggingEnabled(false);
            }

            DebugLog($"Enabled arrangement mode for {((MonoBehaviour)item).gameObject.name}");
        }
    }

    private void DisableArrangementMode()
    {
        foreach (var item in draggableItems)
            if (item is MonoBehaviour behaviour && behaviour != null) // skip destroyed objects
                item.SetDraggingEnabled(false);
    }

    private bool AnyItemsOverlapping()
    {
        foreach (var item in draggableItems)
            if (IsLive(item) && item.HasOverlap())
                return true;

        return false;
    }

    public void OnItemOverlapChanged()
    {
        UpdateDoneButtonState();
    }

    /// <summary>
    /// Update done button state - disable if overlaps exist
    /// </summary>
    private void UpdateDoneButtonState()
    {
        if (doneButton == null) return;

        var hasOverlaps = AnyItemsOverlapping();
        // each Ready answers for what is on screen: the table's for overlaps on the table, the kitchen's for a red
        // piece there (a red kitchen still keeps the day from starting: the table's Ready then leads into the kitchen)
        doneButton.interactable = inKitchen ? !KitchenArrange.AnyRed : !hasOverlaps;

        if (hasOverlaps) DebugLog("Done button disabled - overlaps detected");
    }

    private void DisableGameplaySystems()
    {
        if (orderSystem != null) orderSystem.enabled = false;
        if (customerManager != null) customerManager.enabled = false;
    }

    private void EnableGameplaySystems()
    {
        orderSystem.enabled = true;
        customerManager.enabled = true;
        levelManager.StartGamePlay();
    }

    private int readyFrame = -100;   // the frame of the last Ready tap that counted, while both Readys are asked for
    public void OnDoneButtonClicked()
    {
        // A second tap in the same frame (or a double-wired button) must not start play twice
        if (currentPhase == GamePhase.PLAYING || demoFirst) return;
        ArrangeLesson.Cancel();   // the lesson's thing goes back to its place before anything is saved
        // Day 1 has no arranging: the default places go on here, when every food of the day is on the table (the phase's
        // first start runs before they are, and its second start is skipped on day 1), and before the places are kept.
        // (30 November 2026: with the Day 0 tutorial back, day 1 already has saved places, the tutorial's; they were never
        // put on the foods here, so day 1 showed the scene's old places and saved those. The saved places go on first, the
        // defaults only where the save has none.)
        if (SkipsArrangement) LoadSavedFoodPositions();

        // Day 1 and the demos go straight into play. Otherwise both Ready buttons are needed: the first one tapped
        // leads to the other place, the second starts the day.
        var direct = SkipsArrangement || FindObjectOfType<TutorialDirector>() != null;
        var kitchen = KitchenSceneManager.Instance;
        if (!direct && kitchen != null)
        {
            // One tap, one step: two fingers on Ready in one frame opened the kitchen and started the day behind it, and a
            // quick double tap landed on the kitchen's Ready, which comes up in the same place (29 December 2026). Counted in
            // frames: the kitchen's loading makes one frame long, and a tap made during it arrives right after.
            if (Time.frameCount < readyFrame + 20) return;
            readyFrame = Time.frameCount;
            if (kitchen.IsKitchenOpen)
            {
                if (KitchenArrange.AnyRed) return;
                kitchenReady = true;
                var stay = RecipeCard.Due && tableReady && !AnyItemsOverlapping();   // the new recipe's card and demo come next, in this kitchen
                if (!stay) kitchen.CloseKitchen();
                if (!tableReady || AnyItemsOverlapping()) { tableReady = false; return; }
            }
            else
            {
                if (AnyItemsOverlapping()) return;
                tableReady = true;
                if (!kitchenReady || KitchenArrange.AnyRed) { kitchen.OpenKitchen(); return; }
            }
        }

        if (!direct && SessionManager.Instance != null && SessionManager.Instance.ArrangeTutorialDue) SessionManager.Instance.MarkArrangeTutorialSeen();
        if (tutorialPanel != null) tutorialPanel.SetActive(false);
        if (KitchenArrange.AnyRed && !SkipsArrangement) return;   // covers a tap that slipped through
        if (SessionManager.Instance != null) SessionManager.Instance.UpdateFoodPositions(allFoodItems);
        KitchenArrange.Commit();
        if (RecipeCard.Due && !direct) { StartCoroutine(RecipeThenPlay()); return; }
        StartPlayPhase();
    }

    /// Day 2 (owner, 26 December 2026: "Let's do the recipe tutorial after the other tutorials"): the first arrangement is
    /// taught first; the juice's card and its demo wait for both Readys and come together, just before the customers who
    /// order it. (That morning only the demo waited; the card still opened the day.)
    private bool demoFirst;
    private IEnumerator RecipeThenPlay()
    {
        demoFirst = true; ShowHint(false);
        yield return RecipeCard.Run(true);
        var kitchen = KitchenSceneManager.Instance; if (kitchen != null && kitchen.IsKitchenOpen) kitchen.CloseKitchen();   // a card without a demo
        demoFirst = false;
        if (currentPhase == GamePhase.ARRANGEMENT) StartPlayPhase();
    }

    public GamePhase GetCurrentPhase()
    {
        return currentPhase;
    }

    /// <summary>
    /// Load saved food positions from SessionManager when entering arrangement phase
    /// </summary>
    // New default places (owner, 29 November 2026: "for default items, apple, bread and coffee machine, put the items closer
    // together on the table"): the scene had the apple basket alone in the far right corner. Now the bread stands close to
    // the coffee station and the apple basket just above the bread; the cake, bought much later, takes the far corner
    // its old place would now share with the apples. World places, used only for a food the save has no place for, and
    // only where no other food stands (a game in progress may still have its apples in the corner).
    // Same day, later ("move the three default items up on table, around the center"): the two baskets and the coffee
    // station (FixedStation.DefaultLift) all went up by 0.9, so the group sits around the middle of the table; the cake
    // now takes the free bottom right corner under the bread.
    private static readonly Dictionary<string, Vector2> DefaultPlaces = new Dictionary<string, Vector2>
    {
        // the apples a touch higher and to the right: the nearest place whose circle is clear of the lifted coffee cups
        // (FixedStation.PushOthersOff would move them there anyway)
        { "Bread", new Vector2(1.25f, -3.99f + FixedStation.DefaultLift) }, { "Apple", new Vector2(1.30f, -1.74f) },
        { "Cake", new Vector2(1.50f, -4.05f) },
    };
    // Chapter 2 (owner, 25 December 2026: "move this up so it's on the top center of the table for the ice cream station. The
    // other things needs to move around to make space for it"): the station stands under the hen (FixedStation.Place), the
    // tall things in a row under it, the plates that come later (coconut on day 3, cookies on day 6) in front.
    private static readonly Dictionary<string, Vector2> DefaultPlaces2 = new Dictionary<string, Vector2>
    {
        { "Choux", new Vector2(-1.15f, -2.66f) }, { "Juice", new Vector2(0.20f, -3.02f) }, { "Cake", new Vector2(1.50f, -3.20f) },
        { "Cookies", new Vector2(-1.15f, -3.95f) }, { "Coconut", new Vector2(0.55f, -4.08f) },
    };

    private void ApplyDefaultPlaces()
    {
        EnsureFoodItems(); if (allFoodItems == null) return;
        var beach = SessionManager.CurrentChapter == 2; var places = beach ? DefaultPlaces2 : DefaultPlaces;
        var saved = SessionManager.Instance != null && SessionManager.Instance.HasSavedPositions() ? SessionManager.Instance.GetCurrentSession().savedFoodPositions : null;
        foreach (var item in allFoodItems)
        {
            if (item == null || !item.gameObject.activeInHierarchy || FixedStation.IsFixed(item)) continue;
            if (!places.TryGetValue(item.GetFoodType(), out var place)) continue;
            if (saved != null && saved.Find(p => p.foodType == item.GetFoodType()) != null) continue;   // the player's own place
            // a game that has arranged its table keeps the scene places for foods it has none for (apples after a
            // chapter 2 day): only the cake, bought later, still takes its new corner (review, 30 November 2026)
            if (saved != null && !beach && item.GetFoodType() != "Cake") continue;
            var drag = item.GetComponent<DraggableFood>(); if (drag == null) continue;
            var taken = false;
            foreach (var other in allFoodItems)
            {
                if (other == null || other == item || !other.gameObject.activeInHierarchy) continue;
                if (beach && (saved == null || FixedStation.IsFixed(other))) continue;   // a new table: every food gets its own place, and the station is placed after them
                var od = other.GetComponent<DraggableFood>(); if (od == null) continue;
                var om = (Vector2)other.transform.position + od.CentreOffset; var mine = place + drag.CentreOffset;
                if (Mathf.Abs(om.x - mine.x) < od.HalfSize.x + drag.HalfSize.x && Mathf.Abs(om.y - mine.y) < od.HalfSize.y + drag.HalfSize.y) { taken = true; break; }
            }
            if (taken) continue;
            var to = new Vector3(place.x, place.y, item.transform.position.z);
            if (tableLayer != null) to = tableLayer.ClampToTableBounds(to);
            drag.SetRestPosition(to);
        }
    }

    private void KeepBoxesOnTable()
    {
        if (allFoodItems == null) return;
        foreach (var item in allFoodItems)
        {
            if (item == null || !item.gameObject.activeInHierarchy || FixedStation.IsFixed(item)) continue;
            var drag = item.GetComponent<DraggableFood>(); if (drag != null) drag.KeepRectOnTable();
        }
    }

    private void LoadSavedFoodPositions()
    {
        if (SessionManager.Instance != null) SessionManager.Instance.TakeTableOf(SessionManager.CurrentChapter);   // every chapter its own table
        if (SessionManager.Instance == null || !SessionManager.Instance.HasSavedPositions())
        {
            DebugLog("No saved positions found - using scene default positions");
            ApplyDefaultPlaces();
            return;
        }

        var sessionData = SessionManager.Instance.GetCurrentSession();
        var savedPositions = sessionData.savedFoodPositions;

        EnsureFoodItems();

        foreach (var item in allFoodItems)
            if (item != null && item.gameObject.activeInHierarchy)
            {
                // Find saved position for this food type
                var savedPos = savedPositions.Find(p => p.foodType == item.GetFoodType());

                if (savedPos != null && !FixedStation.IsFixed(item))
                {
                    // Preserve the original Z position for layering
                    var originalZ = item.transform.position.z;
                    var position = savedPos.ToVector3(originalZ);

                    // Positions were saved on whatever device/safe area the player had then;
                    // keep them inside the current table's drag bounds.
                    if (tableLayer != null)
                        position = tableLayer.ClampToTableBounds(position);

                    var savedDrag = item.GetComponent<DraggableFood>();
                    if (savedDrag != null) savedDrag.SetRestPosition(position); else item.transform.position = position;   // the rest position too, or the wiggle pulls it back (18 October)

                    DebugLog($"Loaded saved position for {item.GetFoodType()}: ({savedPos.x:F2}, {savedPos.y:F2})");
                }
            }
        ApplyDefaultPlaces();   // a food bought since the places were kept
    }

    private void DebugLog(string message)
    {
        if (enableDebugLogs) Debug.Log($"GamePhaseManager: {message}");
    }

    #region Debug Methods

    [ContextMenu("Test Tutorial Message Rotation")]
    public void TestTutorialMessageRotation()
    {
        DebugLog("=== TESTING TUTORIAL MESSAGE ROTATION ===");

        for (var testLevel = 1; testLevel <= levelTutorialMessages.Length + 3; testLevel++)
        {
            var messageIndex = (testLevel - 1) % levelTutorialMessages.Length;
            var message = string.Format(levelTutorialMessages[messageIndex], testLevel);
            DebugLog($"Level {testLevel} → Message Index {messageIndex}: {message}");
        }
    }

    #endregion
}