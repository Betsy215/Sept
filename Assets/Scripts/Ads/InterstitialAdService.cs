using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Advertisements;

/// <summary>
/// Full-screen interstitial shown between a finished level and the Shop.
/// Lives on a persistent GameObject created on first use, so no scene wiring is needed.
///
/// Rules:
/// - The game never waits on an ad that is not ready: if nothing is loaded, the caller's
///   continuation runs at once and the player goes straight to the Shop.
/// - The continuation runs exactly once, whether the ad completed, was skipped, failed, or
///   never reported back (a watchdog fires after <see cref="ShowTimeoutSeconds"/>).
/// - The next ad is loaded right after one is shown, so it is ready by the next level.
/// - Ads are only counted when the ad unit exists on the Unity Ads dashboard; if it does not,
///   loads fail quietly and the game behaves as if ads were off.
/// </summary>
public class InterstitialAdService : MonoBehaviour, IUnityAdsLoadListener, IUnityAdsShowListener
{
    public const string AdUnitId = "Interstitial_iOS";

    /// The one switch for the between-days ad. false = no between-days ad is loaded or shown, and the shop does not
    /// sell Remove Ads (RemoveAds.Available). The treat and coin ads (rewarded) do not look at this.
    /// 29 November 2026: added switched off (owner's test note: "remove intermediate day ads completely for now ...
    /// only temporarily"), then on again the same day with a later start (owner: "since we have the remove ads in
    /// shop, let's add ads some where, let's do every day after day 5 is finished": MapScreen.FirstAdDay).
    public static readonly bool BetweenDayAdsOn = true;
    /// The ad between days (when a new day starts, and after a finished day before the shop): off since 23 December 2026
    /// (owner: "for this release, i want no between level ads but we will have ads on replay everytime"). Replays keep
    /// theirs: a day played again from the map and Restart in a day (the `replay` chances of ShowAfterLevelThen).
    /// On again since 24 December 2026, every third day only (owner: "Let's still have between level ads because we
    /// have the remove ads shop item, but I don't want it to be too frequent ... every three levels"): which days have
    /// one is MapScreen.AdDueBefore (before days 4, 7, 10, 13 of a chapter).
    public static readonly bool NewDayAdsOn = true;

    /// Show an ad after every N completed levels. 1 = after every level.
    public static int ShowEveryNLevels = 1;

    /// Never show two interstitials closer together than this, in real seconds.
    public static float MinSecondsBetweenAds = 45f;

    /// A day has started since the app was opened (set by GamePhaseManager.StartPlayPhase). Until then no between-days
    /// ad: the first day played after opening the app starts at once (owner, 5 December 2026, after a returning player
    /// closed the app four times during the ad that met them on Play: "no ad on the first day played after opening the
    /// app"). Static, so it is false again only when the app is opened fresh.
    public static bool DayPlayedThisLaunch;

    private const float ShowTimeoutSeconds = 12f;
    /// An ad that started but never reported its end (review R6 / C2: the day stayed frozen, Restart too, until the app
    /// was closed): after this long the game goes on under it. Longer than any interstitial with its end card.
    private const float ShownTimeoutSeconds = 90f;
    private const float RetryDelaySeconds = 10f;      // after the first failed load; doubles up to MaxRetryDelaySeconds
    private const float MaxRetryDelaySeconds = 120f;
    private const float LoadTimeoutSeconds = 30f;     // a load that never answers counts as failed

    private static InterstitialAdService instance;

    public static InterstitialAdService Instance
    {
        get
        {
            if (instance == null)
            {
                var go = new GameObject("[InterstitialAdService]");
                DontDestroyOnLoad(go);
                instance = go.AddComponent<InterstitialAdService>();
            }

            return instance;
        }
    }

    private bool adReady;
    private bool loading;
    private int loadFailures;             // in a row: stretches the wait before the next load
    private int loadId;                   // the load that is out (an answer to an older one is not waited for any more)
    private int levelsSinceLastAd;
    private float lastAdShownAt = -999f;
    private Action pendingContinuation;
    private Coroutine watchdog;
    private string lastLoadError = "", lastLoadMessage = "";   // why the last load failed, in Unity Ads' words; empty after a good load
    private bool slotOpen; private string slotPlace = ""; private int slotDay;   // an ad was asked to show and its chance is not logged yet

    #region Loading

    /// Start loading an ad. Safe to call repeatedly; it waits for initialization.
    public void Preload()
    {
        if (!BetweenDayAdsOn) return;     // switched off: nothing to load
        if (adReady || loading) return;
        StartCoroutine(LoadWhenInitialized());
    }

    private IEnumerator LoadWhenInitialized()
    {
        loading = true;
        AdsInitializer.Ensure();          // Unity Ads not started yet (or its start failed): have it tried again now

        var waited = 0f;
        while (!Advertisement.isInitialized && waited < 20f)
        {
            yield return new WaitForSecondsRealtime(0.5f);
            waited += 0.5f;
        }

        if (!Advertisement.isInitialized)
        {
            // Not for the whole visit any more (23 November 2026): AdsInitializer keeps trying, and calls Preload
            // itself when Unity Ads starts; every day's end asks again too.
            loading = false;
            Debug.LogWarning("[Interstitial] Unity Ads not started yet; the ad loads when it is.");
            yield break;
        }

        var id = ++loadId;
        Advertisement.Load(AdUnitId, this);

        // a load that never answers must not leave `loading` set for good (no further load would ever start)
        yield return new WaitForSecondsRealtime(LoadTimeoutSeconds);
        if (loading && id == loadId)
        {
            loading = false;
            lastLoadError = "NO_ANSWER"; lastLoadMessage = "";
            AnalyticsLog.AdProblem("interstitial", "load", lastLoadError);
            Debug.LogWarning("[Interstitial] Load did not answer in time.");
            StartCoroutine(RetryLoad());
        }
    }

    public void OnUnityAdsAdLoaded(string adUnitId)
    {
        if (adUnitId != AdUnitId) return;
        loading = false;
        adReady = true;
        loadFailures = 0;
        lastLoadError = lastLoadMessage = "";
        Debug.Log("[Interstitial] Ad ready.");
    }

    public void OnUnityAdsFailedToLoad(string adUnitId, UnityAdsLoadError error, string message)
    {
        if (adUnitId != AdUnitId) return;
        loading = false;
        adReady = false;
        loadId++;                         // this load is answered: its timeout has nothing to do
        lastLoadError = error.ToString(); lastLoadMessage = message ?? "";
        AnalyticsLog.AdProblem("interstitial", "load", lastLoadError, lastLoadMessage);
        Debug.LogWarning($"[Interstitial] Load failed: {error} - {message}.");
        StartCoroutine(RetryLoad());
    }

    /// The next load after a failed one: 10 s, then 20, 40, 80, and every 120 s from there (it was every 10 s without
    /// end, which asks Unity for nothing useful while there is no ad or no network).
    private IEnumerator RetryLoad()
    {
        var wait = Mathf.Min(RetryDelaySeconds * Mathf.Pow(2f, Mathf.Min(loadFailures, 6)), MaxRetryDelaySeconds);
        loadFailures++;
        yield return new WaitForSecondsRealtime(wait);
        Preload();
    }

    /// Back in the game after a while in the background: Unity Ads is looked after again, and a missing ad is loaded.
    private void OnApplicationPause(bool paused)
    {
        if (paused) return;
        AdsInitializer.Ensure();
        if (Advertisement.isInitialized) Preload();
    }

    #endregion

    #region Showing

    /// <summary>
    /// Called when a level is completed and the player moves on. Shows an ad if one is due and
    /// ready, then runs <paramref name="continuation"/>. Otherwise runs it immediately.
    ///
    /// Every call is one ad chance and logs exactly one "adSlot" event with its result (11 December 2026), so the data
    /// says why a play brought no ad:
    ///   shown                     the ad came on screen (Unity Ads counts an impression)
    ///   testBuild, removeAds, firstDay, earlyDay, tooSoon, busy     no ad by the game's own rules
    ///   offline                   no ad loaded and the phone has no network
    ///   notStarted                Unity Ads has not started (reason: its start error, AD_BLOCKER_DETECTED among them)
    ///   loading                   an ad was asked for and has not arrived yet
    ///   loadFailed                Unity Ads gave no ad (reason: NO_FILL, TIMEOUT, ...)
    ///   showFailed, noCallback    an ad was ready and did not come up
    /// `place` says where the chance was (dayStart, restart, afterDay, chapterOpen, chapterSwitch), `levelIndex` the day it belongs to.
    /// `always` (a new chapter opened for the first time, 24 December 2026, and every switch to another chapter, 25
    /// December 2026): also on the first screen after opening the app, and in TestFlight builds as Unity's test ad, so
    /// the owner can see it there.
    /// </summary>
    public void ShowAfterLevelThen(Action continuation, string place = "dayStart", int levelIndex = -1, bool replay = false, bool always = false)
    {
        if (!BetweenDayAdsOn) { continuation?.Invoke(); return; }   // the switch above
        if (levelIndex < 0 && SessionManager.Instance != null) levelIndex = SessionManager.Instance.GetCurrentLevelIndex();
        // TestFlight builds show only test ads, which never count (sandbox receipt), so the between-level ad is
        // skipped there altogether (owner, 25 October 2026: "bypass the intermediate every level ads in TestFlight").
        // The rewarded coin ad is untouched. Store builds are unchanged.
        if (AdsInitializer.IsTestFlightBuild() && !always)
        {
            Debug.Log("[Interstitial] TestFlight build: between-level ad skipped.");
            AnalyticsLog.AdSlot(place, levelIndex, "testBuild");
            continuation?.Invoke();
            return;
        }
        if (RemoveAds.Owned) { AnalyticsLog.AdSlot(place, levelIndex, "removeAds"); continuation?.Invoke(); return; }   // Remove Ads bought (9 November 2026)
        if (!DayPlayedThisLaunch && !replay && !always)                           // the first day after opening the app: no ad (a replay has its ad every time, 23 December 2026)
        {
            Debug.Log("[Interstitial] first day since the app opened: ad skipped.");
            AnalyticsLog.AdSlot(place, levelIndex, "firstDay");
            continuation?.Invoke();
            return;
        }
        levelsSinceLastAd++;

        var due = levelsSinceLastAd >= Mathf.Max(1, ShowEveryNLevels);
        var spaced = Time.realtimeSinceStartup - lastAdShownAt >= MinSecondsBetweenAds;

        if (!due || !spaced || !adReady || pendingContinuation != null)
        {
            if (due && !adReady) Preload();
            LogNoAd(place, levelIndex, due && spaced);
            continuation?.Invoke();
            return;
        }

        pendingContinuation = continuation;
        adReady = false;
        levelsSinceLastAd = 0;
        lastAdShownAt = Time.realtimeSinceStartup;
        slotOpen = true; slotPlace = place; slotDay = levelIndex;

        watchdog = StartCoroutine(Watchdog());
        Advertisement.Show(AdUnitId, this);
    }

    /// A chance with no ad at the game's own choice, decided outside this class (the map: days before the first ad day).
    public static void LogSkipped(string place, int levelIndex, string result)
    {
        if (!BetweenDayAdsOn) return;
        AnalyticsLog.AdSlot(place, levelIndex, result);
    }

    /// The chance passed without an ad: the game's own pacing first (no ad was wanted), then why none was ready.
    private void LogNoAd(string place, int levelIndex, bool wanted)
    {
        if (!wanted) { AnalyticsLog.AdSlot(place, levelIndex, "tooSoon"); return; }
        if (pendingContinuation != null) { AnalyticsLog.AdSlot(place, levelIndex, "busy"); return; }
        if (!AnalyticsLog.Online) AnalyticsLog.AdSlot(place, levelIndex, "offline", lastLoadError);
        else if (!Advertisement.isInitialized) AnalyticsLog.AdSlot(place, levelIndex, "notStarted", AdsInitializer.LastStartError);
        else if (string.IsNullOrEmpty(lastLoadError)) AnalyticsLog.AdSlot(place, levelIndex, "loading");
        else AnalyticsLog.AdSlot(place, levelIndex, "loadFailed", lastLoadError, lastLoadMessage);
    }

    /// The open chance (an ad was asked to show) gets its one result.
    private void CloseSlot(string result, string reason = "", string detail = "")
    {
        if (!slotOpen) return;
        slotOpen = false;
        AnalyticsLog.AdSlot(slotPlace, slotDay, result, reason, detail);
    }

    private IEnumerator Watchdog()
    {
        yield return new WaitForSecondsRealtime(ShowTimeoutSeconds);
        Debug.LogWarning("[Interstitial] No show callback in time; continuing without the ad.");
        CloseSlot("noCallback");
        Finish();
    }

    public void OnUnityAdsShowStart(string adUnitId)
    {
        if (adUnitId == AdUnitId) CloseSlot("shown");
        // The ad is on screen; the start watchdog is no longer needed. Completion or failure should follow; if neither
        // ever comes, the long watchdog lets the game go on (10 December 2026).
        if (watchdog != null)
        {
            StopCoroutine(watchdog);
            watchdog = null;
        }
        if (pendingContinuation != null) watchdog = StartCoroutine(ShownWatchdog());
    }

    private IEnumerator ShownWatchdog()
    {
        yield return new WaitForSecondsRealtime(ShownTimeoutSeconds);
        watchdog = null;
        Debug.LogWarning("[Interstitial] The ad never reported its end; continuing.");
        // no Preload here: the ad may still be up; the next due day loads one (ShowAfterLevelThen)
        var continuation = pendingContinuation;
        pendingContinuation = null;
        continuation?.Invoke();
    }

    public void OnUnityAdsShowClick(string adUnitId)
    {
    }

    public void OnUnityAdsShowComplete(string adUnitId, UnityAdsShowCompletionState state)
    {
        if (adUnitId != AdUnitId) return;
        CloseSlot("shown");   // an ad that ended without its start being reported was still shown
        AnalyticsLog.AdWatched("interstitial", state == UnityAdsShowCompletionState.COMPLETED);
        Finish();
    }

    public void OnUnityAdsShowFailure(string adUnitId, UnityAdsShowError error, string message)
    {
        if (adUnitId != AdUnitId) return;
        Debug.LogWarning($"[Interstitial] Show failed: {error} - {message}");
        CloseSlot("showFailed", error.ToString(), message);
        Finish();
    }

    /// Runs the pending continuation exactly once and queues the next load.
    private void Finish()
    {
        if (watchdog != null)
        {
            StopCoroutine(watchdog);
            watchdog = null;
        }

        var continuation = pendingContinuation;
        pendingContinuation = null;

        Preload();

        continuation?.Invoke();
    }

    #endregion
}
