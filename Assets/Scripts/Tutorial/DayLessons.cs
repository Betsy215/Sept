using System.Collections;
using UnityEngine;

/// One-time lessons met on a given day (owner, 3 December 2026: "since we have tutorial during several days across the
/// game, I want the code to be implemented with a best practice ... something disposable, since tutorial is shown just
/// once").
///
/// How it works:
///  - <see cref="Table"/> lists every lesson once: its id, the chapter and day it belongs to, and the component that runs
///    it. Adding a lesson = one line here and one small <see cref="DayLesson"/> class. No new save field: the id goes into
///    <c>SessionData.lessonsSeen</c> when the lesson ends.
///  - The game asks once, when a day's play starts (<see cref="OnPlayStart"/>, from GamePhaseManager.StartPlayPhase): a
///    short scan of the table for that day. A day with no lesson costs nothing more.
///  - A due lesson is a fresh GameObject that holds the day (no customer comes, the clock and patience wait), runs, marks
///    itself seen and destroys itself. Whatever stops it (a scene change, the app closing), its OnDestroy lets the day go;
///    a lesson that did not finish is not marked, so it shows again the next time that day is played for the first time.
///  - Only the first time a day is reached (not a replay of an earlier day), never while a Day 0 tutorial runs.
///
/// The older one-time lessons (day 0 tutorial, the first arrangement, the menu book) keep their own flags; new ones go here.
public static class DayLessons
{
    private struct Entry
    {
        public string Id; public int Chapter, Day; public System.Type Lesson;
        public Entry(string id, int chapter, int day, System.Type lesson) { Id = id; Chapter = chapter; Day = day; Lesson = lesson; }
    }

    private static readonly Entry[] Table =
    {
        // chapter 1 day 3: the table's handle and the kitchen's can be moved any time (owner, 3 December 2026)
        new Entry(HandleLesson.Id, 1, 3, typeof(HandleLesson)),
    };

    /// A lesson is running (holding the day).
    public static bool Running => DayLesson.Current != null;

    /// TestFlight and editor only (TestTutorialSkip): every lesson of today marked seen, the running one ended
    /// (the kitchen it may have opened is closed again).
    public static void SkipTodayForTest()
    {
        var sm = SessionManager.Instance; if (sm == null) return;
        var dayIndex = sm.GetCurrentLevelIndex();
        foreach (var e in Table) if (Chapter.FirstDay(e.Chapter) + e.Day - 1 == dayIndex) sm.MarkLessonSeen(e.Id);
        var running = DayLesson.Current;
        if (running != null)
        {
            if (KitchenSceneManager.Instance != null && KitchenSceneManager.Instance.IsKitchenOpen) KitchenSceneManager.Instance.CloseKitchen();
            Object.Destroy(running.gameObject);
        }
    }

    /// Today has a one-time lesson still to come or running (for TestTutorialSkip).
    public static bool DueToday()
    {
        var sm = SessionManager.Instance; if (sm == null) return false;
        if (DayLesson.Current != null) return true;
        var dayIndex = sm.GetCurrentLevelIndex();
        foreach (var e in Table)
            if (Chapter.FirstDay(e.Chapter) + e.Day - 1 == dayIndex && !sm.LessonSeen(e.Id) && sm.DaysDoneIn(e.Chapter) == e.Day - 1) return true;
        return false;
    }

    /// Called once when a day's play starts. Starts the day's lesson if one is due; otherwise does nothing.
    public static void OnPlayStart()
    {
        var sm = SessionManager.Instance;
        if (sm == null || DayLesson.Current != null || Object.FindObjectOfType<TutorialDirector>() != null) return;
        var dayIndex = sm.GetCurrentLevelIndex();
        foreach (var e in Table)
        {
            var index = Chapter.FirstDay(e.Chapter) + e.Day - 1;
            if (index != dayIndex || sm.LessonSeen(e.Id)) continue;
            if (sm.DaysDoneIn(e.Chapter) != e.Day - 1) continue;        // first time this day is reached, not a replay
            var go = new GameObject("DayLesson " + e.Id);
            var lesson = (DayLesson)go.AddComponent(e.Lesson);
            lesson.Begin(e.Id);
            return;                                                      // one lesson a day
        }
    }
}

/// The base of a one-time lesson: holds the day while it runs, marks itself seen when its <see cref="Run"/> finishes,
/// and always lets the day go when it is destroyed.
public abstract class DayLesson : MonoBehaviour
{
    public static DayLesson Current { get; private set; }

    private string id; private bool holding; private OrderSystem orders; private bool froze;

    public void Begin(string lessonId)
    {
        id = lessonId; Current = this;
        Hold(true);                                                      // at once: the first customer must not set off
        StartCoroutine(Main());
    }

    /// The lesson itself. The day is held for its whole length.
    protected abstract IEnumerator Run();

    private IEnumerator Main()
    {
        yield return null;
        // after the day's own opening shows (day 3's candy gift card, the start-of-day board)
        var waited = 0f;
        while (waited < 120f && (CandyGift.Running || DayBoard.Showing || RecipeCard.Running)) { waited += Time.unscaledDeltaTime; yield return null; }
        runStartedAt = Time.unscaledTime;
        yield return Run();
        if (SessionManager.Instance != null) SessionManager.Instance.MarkLessonSeen(id);
        Destroy(gameObject);
    }

    // A safety limit (review, 5 December 2026): if Run ever stops without finishing (an error), the lesson must not hold
    // the day forever. Lessons last about ten seconds; after MaxRunSeconds it is marked seen and let go.
    private const float MaxRunSeconds = 45f;
    private float runStartedAt = -1f;

    private void Update()
    {
        if (runStartedAt < 0f || Time.unscaledTime - runStartedAt < MaxRunSeconds) return;
        Debug.LogWarning("[DayLesson] " + id + " ran too long: ended and the day let go.");
        runStartedAt = -1f;
        if (SessionManager.Instance != null) SessionManager.Instance.MarkLessonSeen(id);
        Destroy(gameObject);
    }

    private void Hold(bool on)
    {
        if (on == holding) return;
        holding = on;
        CustomerManager.HoldArrivals = on;
        if (orders == null) orders = FindObjectOfType<OrderSystem>();
        if (on) { if (orders != null && !orders.freezeTimer) { orders.freezeTimer = true; froze = true; } KitchenClock.Pause(); }
        else { if (orders != null && froze) orders.freezeTimer = false; froze = false; KitchenClock.Resume(); }
    }

    protected virtual void OnDestroy()
    {
        Hold(false);
        if (Current == this) Current = null;
    }
}
