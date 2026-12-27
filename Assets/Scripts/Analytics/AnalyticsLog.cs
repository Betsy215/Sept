using System;
using System.Collections.Generic;
using Unity.Services.Analytics;
using Unity.Services.Core;
using Unity.Services.Core.Environments;
using UnityEngine;

/// <summary>
/// Player analytics through Unity Analytics (owner, 16 October 2026: see how long people play and where they stop).
/// Unity records sessions on its own (start, length, new player, device). The game adds a few events of its own:
/// tutorialStep, tutorialFinished, dayStarted, dayFinished, dayLeft, shopPurchase, adWatched, adsStarted, adSlot,
/// adProblem. Their schemas live in the Unity dashboard's Event Manager; an event or parameter not defined there is
/// dropped by Unity (adsStarted was dropped for three weeks that way: define the schema BEFORE the build ships).
/// Store builds report to the "production" environment; the editor and TestFlight builds to "development", so our
/// own testing never mixes with real players. Nothing here may ever break the game: every call is guarded.
/// </summary>
public static class AnalyticsLog
{
    private static bool ready;
    private static bool starting;
    private static readonly List<CustomEvent> Waiting = new List<CustomEvent>();   // recorded before Unity was ready

    private static bool IsTest => Application.isEditor || AdsInitializer.IsTestFlightBuild();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
        Application.focusChanged -= OnFocus;
        Application.focusChanged += OnFocus;
        Start();
    }

    private static void OnFocus(bool focused) { if (!focused) Send(); }

    /// Unity uploads once a minute and, when the app goes to the background, only writes to disk. So the last minute
    /// of a player who never opens the game again was never seen (13 November 2026: two players "stopped" at
    /// dayStarted 1, though they may have finished the day). Upload at the milestones and when the app loses focus.
    private static void Send()
    {
        try { if (ready) AnalyticsService.Instance.Flush(); }
        catch (Exception ex) { Debug.LogWarning("[Analytics] send: " + ex.Message); }
    }

    private static async void Start()
    {
        if (ready || starting) return;
        starting = true;
        try
        {
            var options = new InitializationOptions().SetEnvironmentName(IsTest ? "development" : "production");
            await UnityServices.InitializeAsync(options);
            AnalyticsService.Instance.StartDataCollection();
            ready = true;
            foreach (var e in Waiting) AnalyticsService.Instance.RecordEvent(e);
            Waiting.Clear();
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[Analytics] not started: " + ex.Message);
        }
        starting = false;
    }

    private static void Record(string name, params (string key, object value)[] parameters)
    {
        try
        {
            var e = new CustomEvent(name);
            foreach (var (key, value) in parameters) if (value != null) e.Add(key, value);
            if (ready) AnalyticsService.Instance.RecordEvent(e);
            else if (Waiting.Count < 50) Waiting.Add(e);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[Analytics] " + name + ": " + ex.Message);
        }
    }

    /// Day numbers as the player sees them: day 1 is level index 0.
    private static int Day(int levelIndex) => levelIndex + 1;

    /// The foods in play that day. Until 27 December 2026 this sent the save's old menu book list, which nothing keeps up
    /// since 18 December (the menu is not chosen any more): every day of every new player read "Bread,Coffee,Apple",
    /// without the recipes that come by day.
    private static string FoodsInPlay(int levelIndex)
    {
        var sm = SessionManager.Instance;
        if (sm == null || sm.GetCurrentSession() == null) return "";
        if (Chapter.Of(levelIndex) == 3) return "Cookies";   // the cabin serves cookies only
        var on = new List<string>();
        foreach (var food in SessionManager.FoodStation.Keys) if (sm.IsFoodItemActive(food)) on.Add(food);
        return string.Join(",", on);
    }

    public static void TutorialStep(int step, string text) => Record("tutorialStep", ("stepNumber", step), ("stepText", text));
    public static void TutorialFinished(int captionsShown) { Record("tutorialFinished", ("stepNumber", captionsShown)); Send(); }
    public static void DayStarted(int levelIndex) { Record("dayStarted", ("day", Day(levelIndex)), ("foodsOn", FoodsInPlay(levelIndex))); Send(); }
    public static void DayFinished(int levelIndex, int stars, float earnings)
    {
        Record("dayFinished", ("day", Day(levelIndex)), ("stars", stars), ("dayEarnings", earnings));
        // What the player holds as the day ends: coins and stars (26 December 2026, for the player record,
        // Docs/analysis.md: the wallet was not in the data, so "coins left" was worked out and missed the daily treats,
        // the gift stars and a chapter paid for). An event of its own: a slip in its schema on Unity's dashboard can
        // then never cost a dayFinished. `starsHeld` is the stars in hand (`stars` stays the day's own, 0 to 3).
        var sm = SessionManager.Instance;
        if (sm != null) Record("dayPurse", ("day", Day(levelIndex)), ("coins", Mathf.RoundToInt(sm.GetTotalScore())), ("starsHeld", sm.StarsAvailable));
        Send();
    }
    public static void DayLeft(int levelIndex, string reason) { Record("dayLeft", ("day", Day(levelIndex)), ("reason", reason)); Send(); }
    public static void ShopPurchase(string item, int price) { Record("shopPurchase", ("itemName", item ?? ""), ("price", price)); Send(); }
    public static void AdWatched(string adType, bool completed) => Record("adWatched", ("adType", adType), ("completed", completed));
    /// Unity Ads has started: how many tries it took and how many seconds after the first try (23 November 2026, to see
    /// in the data how often the start needs a retry). Needs the event "adsStarted" (tries: integer, seconds: integer)
    /// in the dashboard's Event Manager; until it is defined there Unity drops it, which harms nothing.
    public static void AdsStarted(int tries, float seconds) => Record("adsStarted", ("tries", tries), ("seconds", Mathf.RoundToInt(seconds)));

    // ---- why a play brought no ad (owner, 11 December 2026: "handle the logging more properly so we can know the
    // reasons, when we see plays but no ads income"; a player had finished all 28 days without one ad and the data
    // could not say why) ----

    /// The phone reports a network (Wi-Fi or mobile data). False = offline: no ad can load, and events upload later.
    public static bool Online => Application.internetReachability != NetworkReachability.NotReachable;

    /// One between-days ad chance and what became of it; exactly one per chance (see InterstitialAdService for the
    /// results). `place`: dayStart, restart, afterDay, chapterOpen, chapterSwitch. `reason`: Unity Ads' own error name when there is one.
    /// "shown" is uploaded at once: players close the app to get away from an ad (27 November to 11 December 2026:
    /// Unity Ads counted 109 impressions, the game logged 83 ad ends), and an event still waiting would go with it.
    public static void AdSlot(string place, int levelIndex, string result, string reason = "", string detail = "")
    {
        Record("adSlot", ("adType", "interstitial"), ("place", place ?? ""), ("day", Day(levelIndex)), ("result", result ?? ""),
            ("reason", reason ?? ""), ("detail", Short(detail)), ("online", Online));
        if (result == "shown") Send();
    }

    /// A coin ad or a treat ad came on screen (the player asked for it). Logged at the ad's START like the between-days
    /// "shown", because Unity Ads counts its impressions there; adWatched comes only when an ad ends.
    public static void AdShown(string adType, string place)
    {
        Record("adSlot", ("adType", adType ?? ""), ("place", place ?? ""), ("day", 0), ("result", "shown"),
            ("reason", ""), ("detail", ""), ("online", Online));
        Send();
    }

    private static readonly HashSet<string> ProblemsSent = new HashSet<string>();

    /// Unity Ads refused something: its start (adType "ads", stage "start"), an ad's load or an ad's show. Sent once
    /// per launch for each (adType, stage, reason), so a retry loop cannot flood the data.
    public static void AdProblem(string adType, string stage, string reason, string detail = "")
    {
        try { if (!ProblemsSent.Add(adType + "/" + stage + "/" + reason)) return; } catch (Exception) { return; }
        Record("adProblem", ("adType", adType ?? ""), ("stage", stage ?? ""), ("reason", reason ?? ""), ("detail", Short(detail)), ("online", Online));
    }

    private static string Short(string s) => string.IsNullOrEmpty(s) ? "" : s.Length <= 120 ? s : s.Substring(0, 120);
}
