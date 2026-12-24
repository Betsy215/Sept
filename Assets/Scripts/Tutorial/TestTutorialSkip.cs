using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// TestFlight and editor only (owner, 3 December 2026: "add a skip tutorial in each day that has tutorial to completely
/// skip that day's tutorial, make sure this is only for test flight"). A small "Skip tutorial" button at the top of the
/// day, shown only while that day has a tutorial to come or running:
///  - the Day 0 tutorial and chapter 2's first-day demo (TutorialDirector): skipped as if its Let's go were pressed;
///  - day 2's arrangement lessons and menu book lesson: marked seen and put away;
///  - one-time day lessons (DayLessons, e.g. day 3's handle lesson): marked seen, the running one ended.
/// A store build never creates it: <see cref="Allowed"/> is false there (no sandbox receipt, not the editor).
public class TestTutorialSkip : MonoBehaviour
{
    private const string GameScene = "GameSceneOne";

    /// Only where our own testing happens: TestFlight builds (sandbox receipt) and the editor.
    public static bool Allowed => Chapter.TestExtras;   // was Application.isEditor || AdsInitializer.IsTestFlightBuild() until the store switch of 23 December 2026

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Install()
    {
        if (!Allowed) return;
        SceneManager.sceneLoaded += (scene, mode) => { if (scene.name == GameScene) Create(); };
        if (SceneManager.GetActiveScene().name == GameScene) Create();
    }

    private static void Create()
    {
        if (!Allowed || FindObjectOfType<TestTutorialSkip>() != null) return;
        new GameObject("TestTutorialSkip").AddComponent<TestTutorialSkip>();
    }

    private GameObject button; private float nextCheck;

    private void Start()
    {
        var canvasGo = new GameObject("TestSkipCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.transform.SetParent(transform, false);
        var canvas = canvasGo.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 60;   // above the tutorial's blocker (50)
        var scaler = canvasGo.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920); scaler.matchWidthOrHeight = 0.5f;

        button = new GameObject("SkipTutorial", typeof(RectTransform), typeof(Image), typeof(Button));
        button.transform.SetParent(canvasGo.transform, false);
        var rt = (RectTransform)button.transform; rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f); rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, -150f); rt.sizeDelta = new Vector2(360f, 90f);
        var img = button.GetComponent<Image>(); img.color = new Color(0.85f, 0.2f, 0.25f, 0.9f);
        button.GetComponent<Button>().onClick.AddListener(Skip);
        var label = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        label.transform.SetParent(rt, false);
        var t = label.GetComponent<TextMeshProUGUI>(); t.text = "Skip tutorial (test)"; t.fontSize = 36f; t.color = Color.white;
        t.alignment = TextAlignmentOptions.Center; t.raycastTarget = false;
        var lrt = t.rectTransform; lrt.anchorMin = Vector2.zero; lrt.anchorMax = Vector2.one; lrt.offsetMin = lrt.offsetMax = Vector2.zero;
        button.SetActive(false);
    }

    private void Update()
    {
        if (button == null || Time.unscaledTime < nextCheck) return;
        nextCheck = Time.unscaledTime + 0.5f;
        var due = TodayHasTutorial();
        if (button.activeSelf != due) button.SetActive(due);
    }

    private static bool TodayHasTutorial()
    {
        var sm = SessionManager.Instance; if (sm == null) return false;
        if (FindObjectOfType<TutorialDirector>() != null) return true;
        var gpm = FindObjectOfType<GamePhaseManager>(); if (gpm != null && gpm.HintDue) return true;
        if (sm.MenuTutorialDue && sm.GetCurrentLevelIndex() >= 1) return true;   // the menu lesson comes on day 2 (day 1 has no menu)
        return DayLessons.DueToday();
    }

    private static void Skip()
    {
        var director = FindObjectOfType<TutorialDirector>();
        if (director != null) { director.SkipForTest(); return; }       // it leaves for the map or the real day
        var gpm = FindObjectOfType<GamePhaseManager>(); if (gpm != null) gpm.SkipLessonsForTest();
        var sm = SessionManager.Instance;
        foreach (var book in FindObjectsOfType<MenuBook>(true)) book.SkipLessonForTest();
        if (sm != null && sm.MenuTutorialDue && sm.GetCurrentLevelIndex() >= 1) sm.MarkMenuTutorialSeen();
        DayLessons.SkipTodayForTest();
    }
}
