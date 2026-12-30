using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Chapter map (10 October). Chapter 1 is Scorpio: 16 days on the constellation's stars, joined by thin
/// lines, on one screen over the night view of the shop. Played days and today can be tapped: the map dims
/// and the pause board shows "Day X", its stars, Play and Cancel. Home goes to the main menu. The right
/// arrow to chapter 2 is shown locked.
/// Flow: Play/Continue on the main menu, Next on the finish board and the pause menu's home all open this
/// scene. Play here starts the chosen day; after a finished day (CameFromDay) it shows the ad, then the Shop,
/// whose Next starts the chosen day.
/// Built in code on its own canvas; pictures are in Resources/Map (drawn by Store/artkit/map_assets.py).
/// </summary>
public class MapScreen : MonoBehaviour
{
    public const string SceneName = "Map";
    public static bool CameFromDay;
    /// The page shown (0 = chapter 1); chosen from today's chapter when the scene opens, moved by the arrows
    private int page;

    public Sprite truckSprite, boardSprite, starSprite, darkStarSprite, homeSprite;

    // Scorpio in the 1080x1920 design space (origin top left): claws top right, tail curling bottom left.
    // Ten days since 18 December 2026 (owner: chapters of 7 + 3 days): seven main days spaced evenly along the old
    // curve (which had nine), ending on the star day's old place, then the three bonus days where they were.
    // (Twelve days from 25 October 2026 until then: 640,730 760,570 880,435 965,530 800,710 700,830 615,950 535,1120 480,1330 + the same three.)
    private static readonly Vector2[] Stars =
    {
        // twenty days since 27 December 2026 (18 + the two star days): the same Scorpio, its claws top right, the body down the
        // page and the tail curling up at the bottom left to the sting, days 19 and 20 (Docs/tools/balance20/map20.py lays
        // the places out and checks that no day sits on another day's stars). Twelve days before: 640,730 760,570 880,435
        // 965,530 800,710 700,830 615,950 535,1120 480,1330 380,1510 230,1520 165,1400.
        new Vector2(620, 725), new Vector2(736, 617), new Vector2(815, 512), new Vector2(895, 432), new Vector2(959, 544),
        new Vector2(887, 639), new Vector2(802, 726), new Vector2(724, 820), new Vector2(649, 915), new Vector2(578, 1019),
        new Vector2(535, 1130), new Vector2(502, 1243), new Vector2(474, 1356), new Vector2(397, 1441), new Vector2(317, 1502),
        new Vector2(230, 1525), new Vector2(154, 1427), new Vector2(168, 1307), new Vector2(252, 1222), new Vector2(361, 1180)
    };

    // Chapter 2's constellation (16 October: Cancer, the crab, until the owner picks; Store/chapter2/map/map_ideas.py),
    // already in the 1080x1920 design space, drawn without the chapter 1 enlargement. Ten days since 18 December 2026:
    // every second one of the old thirteen main days (the corners stay), then the first three old bonus places.
    private static readonly Vector2[] StarsCh2 =
    {
        // twenty days since 27 December 2026: the crab's arch, up the beach to the right, over the top and down the left side
        // to the two star days (map20.py). Twelve before: 300,1480 470,1260 520,1130 560,1000 660,770 760,700 860,650 650,520
        // 560,450 480,560 420,680 360,800.
        new Vector2(240, 1560), new Vector2(335, 1465), new Vector2(430, 1370), new Vector2(505, 1250), new Vector2(545, 1120),
        new Vector2(585, 990), new Vector2(645, 862), new Vector2(735, 760), new Vector2(835, 685), new Vector2(945, 620),
        new Vector2(850, 520), new Vector2(735, 455), new Vector2(615, 415), new Vector2(505, 480), new Vector2(415, 575),
        new Vector2(330, 680), new Vector2(245, 790), new Vector2(160, 895), new Vector2(125, 1045), new Vector2(250, 1150)
    };
    // Chapter 3's constellation: Capricorn, the winter sign, a mountain goat (owner, 26 December 2026: "give chapter 3 a zodiac
    // name as well same as other chapter and make the shape of level map to match that zodiac"); it was the Big Dipper, no
    // zodiac sign. The real stars as they stand in the sky, stretched to the page's height, the steps evened out: 1 Algedi (the
    // horn), 2 Dabih, 5 psi, 6 omega (the foot), 7 star 24, 8 zeta, 9 epsilon, 10 Deneb Algedi (the tail), 11 Nashira, 12 iota,
    // 13 theta; 3, 4, 14 and 15 lie on the lines between. Capricorn is a closed shape: one more line leads from day 15 back
    // to day 2 (Build). Twelve main days, three bonus days. 1080x1920 design space.
    private static readonly Vector2[] StarsCh3 =
    {
        // twenty days since 27 December 2026: 1 the horn, 8 the foot, 14 the tail, 19 and 20 the star days; the line from
        // day 20 closes the goat back to day 2 (map20.py). Fifteen before: 955,470 925,625 850,835 775,1045 700,1255 630,1420
        // 480,1290 320,1130 220,960 120,765 255,800 400,815 535,840 665,775 795,700.
        new Vector2(955, 470), new Vector2(925, 606), new Vector2(885, 741), new Vector2(830, 877), new Vector2(775, 1013),
        new Vector2(725, 1149), new Vector2(676, 1284), new Vector2(630, 1420), new Vector2(545, 1311), new Vector2(460, 1202),
        new Vector2(375, 1093), new Vector2(290, 984), new Vector2(205, 875), new Vector2(120, 765), new Vector2(238, 740),
        new Vector2(340, 770), new Vector2(440, 790), new Vector2(545, 795), new Vector2(655, 765), new Vector2(775, 700)
    };
    private static Vector2[] StarsOf(int page) => page == 0 ? Stars : page == 1 ? StarsCh2 : StarsCh3;

    private RectTransform canvasRect;
    private TMP_FontAsset font;
    private GameObject popup;
    private bool leaving;

    private void Start()
    {
        Time.timeScale = 1f;
        font = Resources.Load<TMP_FontAsset>("Fonts & Materials/beachday SDF");
        var sm0 = SessionManager.Instance;
        // the page of the day the player is on (the next day after the one just played); the chapters run side by side
        // since chapter 2 opens after day 9 (20 November 2026)
        var on0 = sm0 != null ? Chapter.Of(sm0.GetCurrentLevelIndex()) : 1;
        page = Mathf.Clamp((SessionManager.IsChapterOpen(on0) ? on0 : 1) - 1, 0, Chapter.Count - 1);
        // The game map first (owner, 18 December 2026), unless the player was sent straight to a chapter's days (after a
        // day and the shop, after the tutorial) and that chapter still has a day to play.
        var enter = EnterChapter; EnterChapter = false;
        if (!enter || (sm0 != null && sm0.DaysDoneIn(page + 1) >= Chapter.DaysIn(page + 1))) { BuildWorld(); return; }
        // day 9's star still waits: chapter 1's page first, once per run of the game, whatever day the player is on; after
        // that the map opens on the player's own chapter again (23 November 2026)
        var star = sm0 != null && sm0.Chapter2CeremonyDue && !starPageShown;
        if (star) { starPageShown = true; page = 0; }
        if (sm0 != null && (sm0.FirstVisitDue(page + 1) || (!star && IsSwitch(page + 1)))) StartCoroutine(ChapterAdThenPage()); else OpenPage();
    }

    /// The chapter before was just finished and the shop's Next leads straight into another one: its ad first, on black.
    private System.Collections.IEnumerator ChapterAdThenPage()
    {
        var cover = new GameObject("AdCover", typeof(RectTransform), typeof(Canvas)); cover.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var black = NewImage("Black", cover.GetComponent<RectTransform>(), null); black.color = Color.black; black.raycastTarget = false; Stretch(black.rectTransform);
        yield return ChapterAd(page + 1);
        Destroy(cover);
        OpenPage();
    }

    /// The ad before a new chapter's day map, the first time it is opened and never again, whether an ad was there or not
    /// (owner, 24 December 2026: "when a new chapter is unlocked, and opened up for the first time, we show an ads before
    /// show the level map, but just for the first time always"), and since 25 December 2026 at every switch to another
    /// chapter (owner: "everytime the player swithes chapter to play, i want an ads before opening up the level map").
    /// Not with Remove Ads, nor within 45 s of another ad. The switch is saved before the ad: who closes the app during it
    /// does not meet it again on the way back in.
    private System.Collections.IEnumerator ChapterAd(int chapter)
    {
        var sm = SessionManager.Instance; if (sm == null) yield break;
        var first = sm.FirstVisitDue(chapter);
        if (!first && !IsSwitch(chapter)) yield break;
        if (first) sm.MarkVisited(chapter);
        sm.SetMapChapter(chapter);
        var ads = InterstitialAdService.Instance; if (ads == null) yield break;
        var music = AudioManager.Instance != null ? AudioManager.Instance.musicSource : null; var playing = music != null && music.isPlaying;
        if (playing) music.Pause();
        var over = false;
        ads.ShowAfterLevelThen(() => over = true, first ? "chapterOpen" : "chapterSwitch", Chapter.FirstDay(chapter), always: true);
        while (!over) yield return null;
        if (playing && music != null) music.UnPause();
    }

    /// Another chapter than the one whose days were opened last. Right after opening the app the chapter the truck stands
    /// at (the one played last) is no switch either.
    private static bool daysShown;   // some chapter's days were on screen since the app was opened
    private static bool IsSwitch(int chapter)
    {
        var sm = SessionManager.Instance;
        return sm != null && chapter != sm.MapChapter && (daysShown || chapter != Chapter.Of(sm.GetCurrentLevelIndex()));
    }

    /// The chapter's days, and what they do by themselves when they come up.
    private void OpenPage()
    {
        Build();
        // today's day card opens by itself once the map is up (owner, 20 November 2026: "Show the day start panel
        // automatically when the level map shows up"); Cancel closes it and the map is there as before
        // not at day 9: the map shows first, the player taps the big star day themselves (owner, 20 November 2026)
        if (pendingDay9Gift || pendingChapter2 || pendingStar2) StartCoroutine(Day9Moments());
        if (todayDay >= 0 && !skipAutoCard) StartCoroutine(OpenTodaySoon(todayDay));
    }

    // ---- day 9, the day that opens chapter 2 (owner, 20 November 2026) ----
    private const int SpecialDay = SessionManager.Chapter2OpensAfterDays - 1;   // the star day's place in chapter 1: its last main day (day 7 since 18 December 2026; day 9 before, and the names here still say day 9)
    private bool skipAutoCard, ceremonyRunning, pendingDay9Gift, pendingChapter2;
    private bool pendingStar2;                            // chapter 2's star day (day 6) still owes its star (29 November 2026)
    private static bool starPageShown;
    private RectTransform day9Rect, truckRect; private Image arrowImage;
    private Vector2 curveA, curveB, curveC;               // the dotted line: from day 9, to the arrow, its bend
    private readonly System.Collections.Generic.List<Image> curveDots = new System.Collections.Generic.List<Image>();
    private static readonly Color DotFaint = new Color(1f, 0.93f, 0.7f, 0.6f), DotBright = new Color(1f, 0.9f, 0.55f, 1f);
    private Vector2 Curve(float k) => (1f - k) * (1f - k) * curveA + 2f * (1f - k) * k * curveC + k * k * curveB;

    private void TapDay(int day, bool special)
    {
        if (popup != null || leaving || ceremonyRunning || truckDriving || pendingDay9Gift || pendingChapter2 || pendingStar2) return;   // nor while day 9's moments wait (review, 24 November 2026)
        var sm = SessionManager.Instance;
        if (special && sm != null && sm.Chapter2CeremonyDue) { StartCoroutine(Chapter2Ceremony()); return; }   // a fallback: it runs by itself now
        // the truck drives to the day that was picked, then its card opens (owner, 23 November 2026: "when i goes back and
        // replay, i want the truck to drive to that level first ... only after truck arrives, then we show day picker")
        var place = day - Chapter.FirstDay(page + 1);
        if (truckRect != null && truckSpot >= 0 && place != truckSpot && place >= 0 && place < StarsOf(page).Length) { StartCoroutine(DriveThenOpen(place, day)); return; }
        OpenDay(day);
    }

    /// A star pops out of day 9 and flies up (the player's reward: one star), the truck drives along the dotted line
    /// to the arrow, the arrow opens.
    private System.Collections.IEnumerator Chapter2Ceremony()
    {
        ceremonyRunning = true;
        var starAlready = SessionManager.Instance.GetCurrentSession() != null && SessionManager.Instance.GetCurrentSession().day9StarGiven;
        SessionManager.Instance.ClaimChapter2();
        // the star is taken: day 9 stops asking for a tap (owner's tick, 23 November 2026: "Stop day 9's bounce once its star is taken")
        if (day9Rect != null)
        {
            var bounce = day9Rect.GetComponent<MapTodayBounce>();
            if (bounce != null) { bounce.enabled = false; Destroy(bounce); day9Rect.anchoredPosition = P(StarsOf(0)[SpecialDay]); day9Rect.localScale = Vector3.one; }
            var d9 = day9Rect.GetComponent<Image>(); if (d9 != null) GlowFx.Remove(d9);
        }
        if (day9Rect != null && starSprite != null && !starAlready)   // the star flies only if the gift card did not give it
        {
            var star = NewImage("RewardStar", canvasRect, starSprite); star.raycastTarget = false;
            var from = day9Rect.anchoredPosition; Place(star.rectTransform, from, new Vector2(130f, 130f));
            for (var t = 0f; t < 0.4f; t += Time.deltaTime)          // it pops out
            {
                var k = t / 0.4f; var e = 1f - (1f - k) * (1f - k);
                star.rectTransform.localScale = Vector3.one * Mathf.LerpUnclamped(0f, 1f, e * (1f + 0.35f * (1f - k)));
                star.rectTransform.anchoredPosition = from + new Vector2(0f, 110f * e); yield return null;
            }
            yield return new WaitForSeconds(0.3f);
            var mid = from + new Vector2(0f, 110f); var top = new Vector2(from.x * 0.3f, canvasRect.rect.height * 0.5f - 320f);
            for (var t = 0f; t < 0.8f; t += Time.deltaTime)          // and flies up
            {
                var k = t / 0.8f; var e = k * k;
                star.rectTransform.anchoredPosition = Vector2.Lerp(mid, top, e); star.rectTransform.localScale = Vector3.one * Mathf.Lerp(1f, 0.55f, e);
                star.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 360f * e); star.color = new Color(1f, 1f, 1f, 1f - Mathf.Clamp01((k - 0.75f) / 0.25f)); yield return null;
            }
            Destroy(star.gameObject);
        }
        if (truckRect != null)
        {
            var start = truckRect.anchoredPosition; var lift = new Vector2(0f, truckRect.sizeDelta.y * 0.35f);   // its wheels on the line
            for (var t = 0f; t < 0.35f; t += Time.deltaTime) { truckRect.anchoredPosition = Vector2.Lerp(start, curveA + lift, t / 0.35f); yield return null; }
            for (var t = 0f; t < 1.7f; t += Time.deltaTime)          // along the dotted line, which lights up behind it
            {
                var k = Mathf.SmoothStep(0f, 1f, t / 1.7f);
                truckRect.anchoredPosition = Curve(k) + lift + new Vector2(0f, Mathf.Abs(Mathf.Sin(t * 22f)) * 4f);
                for (var i = 0; i < curveDots.Count; i++) if (curveDots[i] != null && (i + 1f) / curveDots.Count <= k) curveDots[i].color = DotBright;
                yield return null;
            }
            foreach (var d in curveDots) if (d != null) d.color = DotBright;
        }
        if (arrowImage != null)
        {
            arrowImage.sprite = Load("arrow_right") ?? arrowImage.sprite; arrowImage.name = "NextChapter"; arrowImage.raycastTarget = true;
            PlayChime("chime_fin3");   // chapter 2 is open (24 November 2026)
            for (var t = 0f; t < 0.35f; t += Time.deltaTime) { var k = t / 0.35f; arrowImage.rectTransform.localScale = Vector3.one * (1f + 0.3f * Mathf.Sin(k * Mathf.PI)); yield return null; }
            arrowImage.rectTransform.localScale = Vector3.one;
            var ab = arrowImage.gameObject.GetComponent<Button>();
            if (ab == null) { ab = arrowImage.gameObject.AddComponent<Button>(); ab.onClick.AddListener(() => ShowPage(page + 1)); }   // an arrow that was open already (the star taken late) has its listener
            ab.transition = Selectable.Transition.None;
            NewTag.OnUI(arrowImage.rectTransform); GlowFx.Shine(arrowImage);
        }
        truckSpot = -1;   // it stands at the arrow now: a day tapped next opens at once (the page puts it back at today's day when it is shown again)
        ceremonyRunning = false;
    }

    // ---- the truck drives to today's day ----
    private static readonly int[] truckStoodAt = { -1, -1, -1, -1 };   // per page: where the truck stood when the page last showed (kept while the game runs)
    private bool truckDriving;
    private int truckSpot = -1, truckDays; private float truckW;   // where it stands on this page now (a day's place, or `truckDays` for the spot above the last day)

    /// A new game: the truck has stood nowhere yet (it must not drive in from the old game's day).
    public static void ForgetTruck() { for (var i = 0; i < truckStoodAt.Length; i++) truckStoodAt[i] = -1; worldTruckAt = -1; daysShown = false; }

    /// The truck's resting place beside a day (or above the last day once the chapter is done), as an offset from the day's star.
    /// The truck parks on top of the day's circle, its wheels just overlapping the circle's top (owner, 24 November
    /// 2026: "Make the truck icon on level map smaller, always park the truck on top of the day icon, slightly overlap is
    /// fine"); `days` = the last day once the chapter is done.
    /// A star day's size on the map, and whether a place on this page is one (the chapter's days 19 and 20; 27 December 2026).
    private const float StarDaySize = 124f;
    private bool IsStarPlace(int spot) => spot >= Mathf.Min(Chapter.DaysIn(page + 1), StarsOf(page).Length) - Chapter.BonusDaysIn(page + 1);
    private Vector2 Rest(int spot)
    {
        var size = IsStarPlace(spot) ? StarDaySize : spot == truckToday ? 104f : 84f;   // the circle's (or star's) size, as in Build
        return new Vector2(0f, size / 2f + TruckH * 0.34f);
    }
    private const float TruckH = 84f;   // was 120
    private int truckToday = -1;

    /// The stars from one place to another, either way.
    private List<Vector2> PathBetween(int from, int to)
    {
        var stars = StarsOf(page); int a = Mathf.Clamp(from, 0, stars.Length - 1), b = Mathf.Clamp(to, 0, stars.Length - 1);
        var path = new List<Vector2>(); for (var i = a; ; i += b >= a ? 1 : -1) { path.Add(P(stars[i])); if (i == b) break; }
        if (path.Count == 1) path.Add(path[0]);
        return path;
    }

    private System.Collections.IEnumerator DriveThenOpen(int place, int day)
    {
        var shown = page; var from = truckSpot; truckDriving = true; truckSpot = place; if (page < truckStoodAt.Length) truckStoodAt[page] = place;
        yield return Drive(truckRect, PathBetween(from, place), Rest(from), Rest(place), 0f);
        if (popup == null && !leaving && page == shown) OpenDay(day);
    }

    /// Along the line from day to day, its wheels on the line, with the small bounce of the day 9 drive; it leaves its
    /// place beside the old day and settles beside the new one. Turned round while it goes left.
    private System.Collections.IEnumerator Drive(RectTransform truck, List<Vector2> path, Vector2 restFrom, Vector2 restTo, float wait)
    {
        var total = 0f; for (var i = 1; i < path.Count; i++) total += Vector2.Distance(path[i - 1], path[i]);
        var dur = Mathf.Clamp(total / 380f, 0.9f, 2.4f); var lift = new Vector2(0f, truck.sizeDelta.y * 0.35f);
        var scale = truck.localScale; truck.anchoredPosition = path[0] + restFrom;
        if (wait > 0f) yield return new WaitForSecondsRealtime(wait);   // when the map has just come up: it shows first
        Engine(true);
        for (var t = 0f; t < dur; t += Time.unscaledDeltaTime)
        {
            if (truck == null) { truckDriving = false; Engine(false); yield break; }   // the page was changed meanwhile
            if (engine != null) engine.volume = engineVolume * Mathf.Clamp01(Mathf.Min(t / 0.15f, (dur - t) / 0.35f));   // it comes and goes with the drive
            var k = Mathf.SmoothStep(0f, 1f, t / dur); var left = k * total; var p = path[path.Count - 1]; var dir = Vector2.right;
            for (var i = 1; i < path.Count; i++)
            {
                var seg = Vector2.Distance(path[i - 1], path[i]);
                if (left <= seg || i == path.Count - 1) { p = seg > 0.01f ? Vector2.Lerp(path[i - 1], path[i], Mathf.Clamp01(left / seg)) : path[i]; dir = path[i] - path[i - 1]; break; }
                left -= seg;
            }
            var mid = Mathf.Clamp01(Mathf.Min(k, 1f - k) / 0.2f);          // 0 at both ends, 1 on the road
            var off = Vector2.Lerp(k < 0.5f ? restFrom : restTo, lift, Mathf.SmoothStep(0f, 1f, mid));
            truck.anchoredPosition = p + off + new Vector2(0f, Mathf.Abs(Mathf.Sin(t * 22f)) * 4f * mid);
            truck.localScale = new Vector3((dir.x < -1f && mid > 0.5f ? -1f : 1f) * Mathf.Abs(scale.x), scale.y, scale.z);
            yield return null;
        }
        if (truck != null) { truck.anchoredPosition = path[path.Count - 1] + restTo; truck.localScale = scale; }
        truckDriving = false; Engine(false);
    }

    /// The truck's motor while it drives, on both maps (owner, 25 December 2026: "when the truck is on the road driving, I
    /// kind of want to add a driving sound effect"). The clip loops: sample 4 of
    /// Store/audio/clean_drive_2026-12-25, quiet (their pick: "use 4 but volume small").
    private const float EngineShare = 0.55f;   // of the effects' own volume: about half as loud; at 0.35 it was lost next to the chimes
    private AudioSource engine; private float engineVolume;
    private void Engine(bool on)
    {
        if (!on) { if (engine != null) engine.Stop(); return; }
        var am = AudioManager.Instance; var clip = Resources.Load<AudioClip>("Map/truck_drive");
        if (clip == null || am == null || !am.IsSFXEnabled()) return;
        if (engine == null) { engine = gameObject.AddComponent<AudioSource>(); engine.playOnAwake = false; engine.loop = true; }
        engineVolume = EngineShare * (am.sfxSource != null ? am.sfxSource.volume : am.sfxVolume);
        engine.clip = clip; engine.volume = 0f; engine.Play();
        Debug.Log("AudioManager: Playing SFX: truck_drive");
    }

    private int todayDay = -1;
    private System.Collections.IEnumerator OpenTodaySoon(int day)
    {
        var shown = page; var drove = truckDriving;
        yield return new WaitForSeconds(0.45f);   // the map shows first, then the card
        while (truckDriving || ceremonyRunning || pendingDay9Gift || pendingChapter2 || pendingStar2) yield return null;   // and the truck arrives first (owner, 23 November 2026: "once arrived, then show the day start panel automatically"); never over day 9's star scene
        if (drove) yield return new WaitForSecondsRealtime(0.3f);
        if (popup == null && !leaving && !ceremonyRunning && page == shown && !world) OpenDay(day);   // not over another chapter's page or the game map, if the arrow or the map button was tapped meanwhile
    }

    private void ShowPage(int p)
    {
        if (popup != null || leaving || ceremonyRunning || truckDriving || pendingDay9Gift || pendingChapter2 || pendingStar2) return;   // not while the truck drives: the old page's drive would end the new page's
        page = Mathf.Clamp(p, 0, Chapter.Count - 1);
        if (canvasRect != null) Destroy(canvasRect.gameObject);
        Build();
        // a page reached by the arrow owes the same moments as the page the map opens on: without this the flags set in
        // Build were never cleared and the page took no taps (review, 30 November 2026: a save with five chapter 2 days
        // done whose current day is in chapter 1 locked chapter 2's page)
        if (pendingDay9Gift || pendingChapter2 || pendingStar2) StartCoroutine(Day9Moments());
    }

    // ---- the game map (owner, 18 December 2026: "I want to add a map for the game ... each chapter is a location on
    // the map, and when click into that location, we then go inside that chapter instead of a sequential map ... each
    // chapter to have its kind of own landscape that looks like that chapter, and the truck drives between ... add the
    // unlock button on the map and use stars to unlock chapter"). One screen with a place per chapter; a tap on an open
    // place drives the truck there and shows that chapter's days (the pages above). Chapter 2 is unlocked here with
    // stars. Since 20 December 2026 the game map is one landscape, larger than the screen and dragged around with a
    // finger; the chapters are small places on its road (owner: "it should first look like a map, a landscape, then
    // the chapters are small areas inside the map, and the map should be bigger than the three chapters"). The
    // painting is ChatGPT's (owner's pick, 21 December 2026: "I think ChatGPT's version is slightly better. We can use
    // that one", with the three chapters closer together, the beach a long strip along the shore and detail only at
    // the chapters): Resources/Map/world_map_a.png + _b.png, sized and its road traced by Docs/tools/worldmap_ai.py,
    // which prints the three arrays below. My first draft was Docs/tools/worldmap.py.
    /// Set by whoever sends the player straight to a chapter's days; read once when the scene opens.
    public static bool EnterChapter;
    private const bool ChapterArrows = false;
    private bool world;
    private static int worldTruckAt = -1;                 // the chapter (from 1) whose place the truck stands at; -1: not yet
    /// The painting's size in its own pixels (two tiles, top and bottom) and how large it is drawn on the canvas.
    private static readonly Vector2 WorldSize = new Vector2(1500f, 3200f);
    private const float WorldZoom = 1.2f;
    /// The road in the painting's pixels (origin top left), south to north; the chapters stand at WorldStops; the
    /// middle of each chapter's small area. Printed by Docs/tools/worldmap_ai.py.
    private static readonly Vector2[] WorldRoad = { new Vector2(1016f, 3230f), new Vector2(1058f, 3066f), new Vector2(1072f, 2976f), new Vector2(1068f, 2885f), new Vector2(1051f, 2794f), new Vector2(998f, 2703f), new Vector2(928f, 2612f), new Vector2(857f, 2521f), new Vector2(865f, 2430f), new Vector2(897f, 2339f), new Vector2(1033f, 2248f), new Vector2(1143f, 2157f), new Vector2(1161f, 2066f), new Vector2(1157f, 1976f), new Vector2(1061f, 1885f), new Vector2(962f, 1794f), new Vector2(907f, 1703f), new Vector2(911f, 1612f), new Vector2(1002f, 1521f), new Vector2(1042f, 1430f), new Vector2(1021f, 1339f), new Vector2(949f, 1248f), new Vector2(941f, 1157f), new Vector2(1012f, 1066f), new Vector2(1166f, 976f), new Vector2(1226f, 885f), new Vector2(1184f, 794f), new Vector2(1086f, 703f), new Vector2(1005f, 612f), new Vector2(1005f, 521f), new Vector2(1082f, 430f), new Vector2(1224f, 339f), new Vector2(1288f, 248f) };
    private static readonly int[] WorldStops = { 13, 20, 26 };
    private static readonly Vector2[] WorldAreas = { new Vector2(717f, 2010f), new Vector2(699f, 1379f), new Vector2(874f, 822f) };
    private RectTransform worldContent; private ScrollRect worldScroll; private Vector2 worldView; private Image worldHand;
    /// How far the country is zoomed (1 = as built); pinched with two fingers (MapPinch), kept between visits.
    private static float worldZoomNow = 0.88f;            // as it opens, the three chapters fit one screen (they lie close together since 21 December 2026)
    private const float WorldOpenZoom = 0.88f;
    private static bool worldPinched;                     // the player has set the zoom: it is theirs from then on
    /// A short screen (an iPad, a 16:9 phone: 1920 units high against an iPhone's 2346) cannot hold the three places
    /// with their tags over the wallet at 0.88: chapter 1's "36 / 36" stood half under the stars pill (the iPad check of
    /// 24 December 2026). There the map opens a little further out, the places between the screen's top and the pills.
    /// PlaceTop / PlaceBottom: a place's NEW tag above it and its star tag below it, from the place's middle;
    /// WalletTop: the pills' top edge and a gap, from the screen's bottom; TopRoom: kept free at the top.
    private const float PlaceTop = 286f, PlaceBottom = 280f, WalletTop = 253f, TopRoom = 60f;
    private static float PlacesTop => M(WorldAreas[WorldAreas.Length - 1]).y + PlaceTop;
    private static float PlacesBottom => M(WorldAreas[0]).y - PlaceBottom;
    private float WorldFit => (worldView.y - WalletTop - TopRoom) / Mathf.Max(1f, PlacesTop - PlacesBottom);
    private Vector2 WorldOpening
    {
        get
        {
            if (WorldFit >= WorldOpenZoom || worldContent == null) return WorldMiddle;   // a tall screen: the places' middle at the screen's middle, as ever
            var free = (WalletTop - TopRoom) * 0.5f;                                      // the free part's middle, over the screen's middle
            return new Vector2(WorldMiddle.x, (PlacesTop + PlacesBottom) * 0.5f - free / Mathf.Max(0.01f, worldContent.localScale.x));
        }
    }
    /// The middle of the chapters' places: where the game map opens, so all three show at once.
    private static Vector2 WorldMiddle => M((WorldAreas[0] + WorldAreas[WorldAreas.Length - 1]) * 0.5f);
    /// Test builds (TestFlight and development builds, never the store's): every chapter is open on the game map,
    /// chapter 3 with its days too (Chapter.TestChapters) (owner, 20 December 2026: "for this test flight, unlock all of
    /// these three chapters for me ... so I will be able to directly test chapter 3"). The editor keeps the real rules
    /// unless OpenAllInEditor is set (a recipe then also sets Chapter.Count to 3).
    public static bool OpenAllInEditor;
    // TestFlight plays the chapters locked like the store game since 21 December 2026 (owner: "lock chapter 2 and three
    // just like the regular game"); its players get stars to open them instead (SessionManager.TestStars)
    private static bool TestOpen => OpenAllInEditor;
    private static readonly Sprite[] worldLand = new Sprite[2];
    /// Around the country lies land that is "not showing yet" (owner, 21 December 2026: "i want the map to include
    /// something more when zoom out, but those areas are covered with cloud, meaning not showing yet"): a ring this wide
    /// on each side, in the painting's pixels, a hazy far land under it (Map/world_far) and clouds over it
    /// (Map/cloud_1..4, both from Docs/tools/worldmap_far.py). The country stays in the middle, so M() is unchanged;
    /// pinching out now goes as far as the whole larger map.
    private static readonly Vector2 WorldRing = new Vector2(400f, 560f);
    private static Vector2 WorldAll => WorldSize + 2f * WorldRing;
    private static Sprite worldFar, worldEdge; private static readonly Sprite[] worldClouds = new Sprite[4];
    private static Sprite MapSprite(string name) { var tex = Resources.Load<Texture2D>("Map/" + name); return tex != null ? Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f) : null; }
    /// The clouds over the ring: one in every cell of a loose grid that lies outside the country (each reaches a
    /// different way in over its border, so the border is not a straight line), and small ones on the border itself,
    /// never near a chapter's place. Always the same clouds (a fixed seed). Two layers drift slowly against each other.
    private void BuildClouds()
    {
        for (var i = 0; i < worldClouds.Length; i++) if (worldClouds[i] == null) worldClouds[i] = MapSprite("cloud_" + (i + 1));
        if (worldClouds[0] == null) return;
        var rng = new System.Random(7); System.Func<float, float, float> R = (a, b) => a + (float)rng.NextDouble() * (b - a);
        var layers = new RectTransform[2];
        for (var k = 0; k < 2; k++)
        {
            layers[k] = new GameObject("Clouds" + k, typeof(RectTransform)).GetComponent<RectTransform>(); layers[k].SetParent(worldContent, false); Place(layers[k], Vector2.zero, Vector2.zero);
            var d = layers[k].gameObject.AddComponent<MapCloudDrift>(); d.amount = k == 0 ? 18f : -12f; d.seconds = k == 0 ? 13f : 19f;
        }
        var n = 0;
        System.Action<Vector2, float, Sprite> cloud = (at, size, sp) =>
        {
            var img = NewImage("Cloud", layers[n++ % 2], sp); img.raycastTarget = false; img.preserveAspect = false;
            Place(img.rectTransform, M(at), new Vector2(sp.rect.width, sp.rect.height) * size * WorldZoom);
            if (rng.Next(2) == 0) img.rectTransform.localScale = new Vector3(-1f, 1f, 1f);
        };
        const float cw = 340f, ch = 240f;
        for (var y = -WorldRing.y - ch * 0.5f; y < WorldSize.y + WorldRing.y + ch * 0.5f; y += ch)
            for (var x = -WorldRing.x - cw * 0.5f; x < WorldSize.x + WorldRing.x + cw * 0.5f; x += cw)
            {
                var at = new Vector2(x + cw * 0.5f + R(-70f, 70f), y + ch * 0.5f + R(-45f, 45f)); var sp = worldClouds[rng.Next(worldClouds.Length)] ?? worldClouds[0];
                var size = R(0.8f, 1.15f); var reach = R(40f, 140f);                               // how far its white may lie over the country
                var dx = Mathf.Max(-at.x, at.x - WorldSize.x); var dy = Mathf.Max(-at.y, at.y - WorldSize.y);          // beyond the border (inside: below zero)
                var ix = sp.rect.width * size * 0.42f - dx; var iy = sp.rect.height * size * 0.36f - dy;                 // how far its white lies over the country
                if ((dx <= 0f && dy <= 0f) || (dy <= 0f ? ix : dx <= 0f ? iy : Mathf.Min(ix, iy)) > reach) continue;     // inside the country, or too far in over its border
                cloud(at, size, sp);
            }
        for (var i = 0; i < 56; i++)
        {
            var side = rng.Next(4); var along = (float)rng.NextDouble(); var inside = R(-70f, 60f);
            var at = side == 0 ? new Vector2(inside, along * WorldSize.y) : side == 1 ? new Vector2(WorldSize.x - inside, along * WorldSize.y)
                   : side == 2 ? new Vector2(along * WorldSize.x, inside) : new Vector2(along * WorldSize.x, WorldSize.y - inside);
            var size = R(0.38f, 0.62f); var near = false;
            foreach (var a in WorldAreas) if ((a - at).magnitude < 520f) near = true;
            if (!near) cloud(at, size, worldClouds[rng.Next(worldClouds.Length)] ?? worldClouds[0]);
        }
    }
    private static readonly string[] WorldNames = { "CHAPTER 1", "CHAPTER 2", "CHAPTER 3" };
    private readonly RectTransform[] placeObj = new RectTransform[4];   // each place's raised object (Map/place_chN), when it has one
    /// A point of the painting as a position on the country (centre anchored).
    private static Vector2 M(Vector2 map) => new Vector2(map.x - WorldSize.x * 0.5f, WorldSize.y * 0.5f - map.y) * WorldZoom;
    /// Catmull-Rom from road point i to its neighbour j: the same curve the painting's road was drawn with.
    private static Vector2 RoadPoint(int i, int j, float t)
    {
        var n = WorldRoad.Length; var d = j - i;
        Vector2 p0 = WorldRoad[Mathf.Clamp(i - d, 0, n - 1)], p1 = WorldRoad[i], p2 = WorldRoad[j], p3 = WorldRoad[Mathf.Clamp(j + d, 0, n - 1)];
        var t2 = t * t; var t3 = t2 * t;
        return 0.5f * (2f * p1 + (p2 - p0) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (3f * p1 - p0 - 3f * p2 + p3) * t3);
    }
    /// The road from one chapter's stop to another's, on the country.
    private static List<Vector2> WorldPath(int from, int to)
    {
        int a = WorldStops[from - 1], b = WorldStops[to - 1], step = b > a ? 1 : -1; var path = new List<Vector2>();
        for (var i = a; i != b; i += step) for (var k = 0; k < 8; k++) path.Add(M(RoadPoint(i, i + step, k / 8f)));
        path.Add(M(WorldRoad[b])); return path;
    }
    /// Slides the country so that this point of it is in the middle of the screen (as far as its edges allow).
    private void CentreWorldOn(Vector2 point, float blend = 1f)
    {
        if (worldContent == null) return;
        var zoom = worldContent.localScale.x; var max = (worldContent.sizeDelta * zoom - worldView) * 0.5f; max = new Vector2(Mathf.Max(0f, max.x), Mathf.Max(0f, max.y));
        var want = new Vector2(Mathf.Clamp(-point.x * zoom, -max.x, max.x), Mathf.Clamp(-point.y * zoom, -max.y, max.y));
        worldContent.anchoredPosition = Vector2.Lerp(worldContent.anchoredPosition, want, blend);
        if (worldScroll != null) worldScroll.velocity = Vector2.zero;
    }
    private System.Collections.IEnumerator FollowTruck()
    {
        while (truckDriving && world && truckRect != null) { CentreWorldOn(truckRect.anchoredPosition, 1f - Mathf.Exp(-6f * Time.unscaledDeltaTime)); yield return null; }
    }
    private static bool ChapterIsOpen(int chapter) => chapter <= Chapter.Count && SessionManager.IsChapterOpen(chapter);
    public bool ShowingWorld => world;

    private RectTransform NewCanvas()
    {
        var go = new GameObject("MapCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        return go.GetComponent<RectTransform>();
    }

    /// The button on a chapter's page that leads out to the game map: left edge, half way down.
    private void BackToWorldButton()
    {
        var back = NewImage("ToGameMap", canvasRect, Load("arrow_left"));
        back.rectTransform.anchorMin = back.rectTransform.anchorMax = new Vector2(0f, 0.5f);
        back.rectTransform.pivot = new Vector2(0f, 0.5f);
        back.rectTransform.anchoredPosition = new Vector2(-10f, -260f);
        back.SetNativeSize();
        var bb = back.gameObject.AddComponent<Button>(); bb.transition = Selectable.Transition.None; bb.onClick.AddListener(ShowWorld);
        // something waits out there: chapter 2 can be unlocked, or is open and not played yet
        var sm = SessionManager.Instance;
        if (sm != null && page == 0 && Chapter.Count >= 2 && (sm.CanUnlockChapter(2) || sm.CanUnlockChapter(3) || (SessionManager.IsChapterOpen(2) && sm.DaysDoneIn(2) == 0) || (SessionManager.IsChapterOpen(3) && sm.DaysDoneIn(3) == 0))) { NewTag.OnUI(back.rectTransform); GlowFx.Shine(back); }
    }

    public void ShowWorld()
    {
        if (popup != null || leaving || ceremonyRunning || truckDriving || pendingDay9Gift || pendingChapter2 || pendingStar2) return;
        if (canvasRect != null) Destroy(canvasRect.gameObject);
        BuildWorld();
    }

    private void BuildWorld()
    {
        world = true; todayDay = -1; truckRect = null; day9Rect = null; arrowImage = null; curveDots.Clear();
        canvasRect = NewCanvas();
        // the country: one painting, larger than the screen, dragged around with a finger
        // the canvas's size once its scaler has run (it has not, in its first frame): from the canvas's own pixels
        Canvas.ForceUpdateCanvases(); var cv = canvasRect.GetComponent<Canvas>(); var px = canvasRect.rect.size * (cv != null ? cv.scaleFactor : 1f);
        if (px.x < 10f || px.y < 10f) px = new Vector2(Screen.width, Screen.height);
        var sc = Mathf.Min(px.x / 1080f, px.y / 1920f); worldView = px / sc;
        var scrollGo = new GameObject("World", typeof(RectTransform), typeof(ScrollRect)); var scrollRt = scrollGo.GetComponent<RectTransform>(); scrollRt.SetParent(canvasRect, false); Stretch(scrollRt);
        worldContent = new GameObject("Country", typeof(RectTransform)).GetComponent<RectTransform>(); worldContent.SetParent(scrollRt, false);
        Place(worldContent, Vector2.zero, WorldAll * WorldZoom);                                  // the country and the ring of far land around it
        worldScroll = scrollGo.GetComponent<ScrollRect>(); worldScroll.content = worldContent; worldScroll.viewport = scrollRt; worldScroll.horizontal = worldScroll.vertical = true;
        worldScroll.movementType = ScrollRect.MovementType.Clamped; worldScroll.inertia = true; worldScroll.decelerationRate = 0.08f; worldScroll.scrollSensitivity = 0f;
        // two fingers zoom it in and out (owner, 20 December 2026: "make sure the map has its zoom in zoom out function
        // and that's achievable by pinching the screen"); never smaller than the screen
        var least = Mathf.Max(worldView.x / (WorldAll.x * WorldZoom), worldView.y / (WorldAll.y * WorldZoom));
        if (worldFar == null) worldFar = MapSprite("world_far");
        var far = NewImage("Far", worldContent, worldFar); far.preserveAspect = false; far.raycastTarget = true; if (worldFar == null) far.color = new Color(0.86f, 0.91f, 0.93f);
        Place(far.rectTransform, Vector2.zero, WorldAll * WorldZoom);
        if (!worldPinched && WorldFit < worldZoomNow) worldZoomNow = WorldFit;                    // a short screen opens further out (WorldFit)
        worldZoomNow = Mathf.Clamp(worldZoomNow, least, MapPinch.Most); worldContent.localScale = Vector3.one * worldZoomNow;
        scrollGo.AddComponent<MapPinch>().Set(worldScroll, worldContent, scrollRt, worldView, least, z => { worldZoomNow = z; worldPinched = true; });
        for (var i = 0; i < 2; i++)
        {
            if (worldLand[i] == null) { var tex = Resources.Load<Texture2D>("Map/world_map_" + (i == 0 ? "a" : "b")); if (tex != null) worldLand[i] = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f); }
            var land = NewImage("Land" + i, worldContent, worldLand[i]); land.preserveAspect = false; if (worldLand[i] == null) land.color = new Color(0.62f, 0.80f, 0.47f);
            Place(land.rectTransform, new Vector2(0f, (i == 0 ? 0.25f : -0.25f) * WorldSize.y * WorldZoom), new Vector2(WorldSize.x * WorldZoom, WorldSize.y * WorldZoom * 0.5f + 1f));
        }
        if (worldEdge == null) worldEdge = MapSprite("world_edge"); var edge = worldEdge;                                                        // the far land's haze carried over the country's own edge
        if (edge != null) { var e = NewImage("Edge", worldContent, edge); e.raycastTarget = false; e.preserveAspect = false; Place(e.rectTransform, Vector2.zero, WorldSize * WorldZoom); }
        // a road sign where the upper side road leaves for the clouds: more places are coming (owner, 26 December 2026:
        // "add roads towards clouds, so it looks like there is more, and show a road sign indicate more is coming"; the two
        // side roads are in the painting, Store/map_roads_2026-12-26). The sign's picture is 220 x 230, drawn at 0.85.
        var signPic = Load("sign_more");
        if (signPic != null) { var sign = NewImage("RoadSign", worldContent, signPic); sign.raycastTarget = false; Place(sign.rectTransform, M(new Vector2(1187.5f, 1223f)), new Vector2(220f, 230f) * 0.85f * WorldZoom); }
        BuildClouds();
        var sm = SessionManager.Instance; var ink = new Color(0.36f, 0.20f, 0.09f);
        var places = Mathf.Min(WorldStops.Length, Mathf.Max(Chapter.Count, 2) + 1);   // every chapter that is on, and the one after it as "coming soon"
        var nowOf = sm != null ? Chapter.Of(sm.GetCurrentLevelIndex()) : 1; var nowChapter = SessionManager.IsChapterOpen(nowOf) ? nowOf : 1;
        if (worldTruckAt < 1 || !(ChapterIsOpen(worldTruckAt) || TestOpen)) worldTruckAt = nowChapter;

        // the places: each chapter is a small area of the country; its name above it, its stars (or its padlock and price) below
        var cream = new Color(1f, 0.97f, 0.9f);
        for (var c = 1; c <= places; c++)
        {
            var chapter = c; var exists = c <= Chapter.Count; var open = ChapterIsOpen(c) || (TestOpen && exists);   // test builds: open without stars
            var pic = NewImage("Place" + c, worldContent, null); pic.color = new Color(1f, 1f, 1f, 0f);   // the tap area; the place itself is in the painting
            Place(pic.rectTransform, M(WorldAreas[c - 1]), new Vector2(530f, 400f));
            var btn = pic.gameObject.AddComponent<Button>(); btn.transition = Selectable.Transition.None; btn.onClick.AddListener(() => TapPlace(chapter));
            // no "CHAPTER 1" words over the places (owner, 21 December 2026: "remove the tests, don't show the chapter 1 to
            // 3 ... the map itself should be intuitive enough"); each place has its own object to tap instead, raised
            // like the truck: a thick cream outline round a painted thing (Map/place_ch1..3: picnic mat, beach umbrella,
            // cabin; owner: "pick one iconic thing each chapter ... make that thing to be a 3-D looking thing, so it looks
            // like it is collectible"). A place whose picture is missing keeps the painting alone.
            var name = NewImage("Name", pic.rectTransform, null); name.color = new Color(1f, 1f, 1f, 0f); name.raycastTarget = false; Place(name.rectTransform, new Vector2(0f, 236f), new Vector2(10f, 10f));
            var thing = Load("place_ch" + c);
            if (thing != null)
            {
                var th = 250f; var ts = new Vector2(th * thing.rect.width / thing.rect.height, th);
                var obj = NewImage("Thing", pic.rectTransform, thing); obj.raycastTarget = false; Place(obj.rectTransform, new Vector2(0f, 20f), ts);
                if (!open && exists) obj.color = new Color(0.82f, 0.82f, 0.86f);   // locked: a little grey under its padlock
                if (!exists) obj.color = new Color(1f, 1f, 1f, 0.75f);
                placeObj[c - 1] = obj.rectTransform;
            }
            if (open)
            {
                var got = 0; var first = Chapter.FirstDay(c); for (var d = 0; d < Chapter.DaysIn(c); d++) got += sm != null ? sm.GetLevelStars(first + d) : 0;
                var tag = NewImage("StarsPill", pic.rectTransform, Load("pill")); tag.raycastTarget = false; tag.preserveAspect = false; Place(tag.rectTransform, new Vector2(0f, -236f), new Vector2(262f, 88f)); Iced(tag);
                var star = NewImage("Star", tag.rectTransform, starSprite); star.raycastTarget = false; Place(star.rectTransform, new Vector2(-72f, 2f), new Vector2(50f, 50f));
                var count = NewText("Stars", tag.rectTransform, got + " / " + Chapter.DaysIn(c) * 3, 40f, ink); count.alignment = TextAlignmentOptions.Center; Place(count.rectTransform, new Vector2(26f, 0f), new Vector2(170f, 60f)); OnIcing(tag);
                if (sm != null && sm.DaysDoneIn(c) == 0 && c > 1) { NewTag.OnUI(name.rectTransform); }   // open and not played yet
                if (c == nowChapter && sm != null && sm.DaysDoneIn(c) < Chapter.DaysIn(c)) tag.gameObject.AddComponent<MapPlacePulse>();   // where today's day is
            }
            else if (exists)
            {
                // locked: a padlock and its price in stars; the price shines once the player has the stars
                var lockPic = NewImage("Lock", pic.rectTransform, Load("lock_yellow")); lockPic.raycastTarget = false; Place(lockPic.rectTransform, new Vector2(0f, 10f), new Vector2(120f, 120f));
                // no star price under a locked place (owner, 22 December 2026: "for the locked chapters, we don't need to show
                // the star UI. We only show the star UI for the unlocked chapters"); the price is on the unlock card
                if (sm != null && sm.CanUnlockChapter(c)) { GlowFx.Shine(lockPic); lockPic.gameObject.AddComponent<MapPlacePulse>(); }
            }
            else
            {
                var soon = NewText("Soon", pic.rectTransform, "COMING SOON", 38f, cream);
                soon.outlineWidth = 0.3f; soon.outlineColor = new Color32(70, 70, 90, 255); soon.alignment = TextAlignmentOptions.Center;
                Place(soon.rectTransform, new Vector2(0f, -232f), new Vector2(500f, 60f));
            }
        }

        // the truck, on the road at the place it last stood: the chapter played last. It stands out (owner, 21 December
        // 2026: "that's where the truck is parked and I want that truck to be obvious ... maybe do some kind of outline"):
        // a thick cream outline round it, and the tutorial's cookie hand bobbing above it, so the player knows where to tap.
        worldHand = null;
        if (truckSprite != null)
        {
            var h = 120f; var size = new Vector2(h * truckSprite.rect.width / truckSprite.rect.height, h);
            var group = NewImage("Truck", worldContent, null); group.color = new Color(1f, 1f, 1f, 0f); group.raycastTarget = false; truckRect = group.rectTransform;
            Place(truckRect, M(WorldRoad[WorldStops[worldTruckAt - 1]]) + new Vector2(0f, h * 0.35f), size);
            var rim = Load("truck_outline");   // the outline: the truck's shape grown all round in cream (Map/truck_outline, 96 px more each side than Images/truck_cookie)
            if (rim != null) { var o = NewImage("Outline", truckRect, rim); o.raycastTarget = false; Place(o.rectTransform, Vector2.zero, new Vector2(size.x * 1392f / 1200f, size.y * 992f / 800f)); }
            var body = NewImage("Body", truckRect, truckSprite); body.raycastTarget = false; Stretch(body.rectTransform);
        }
        // the hand points at the chapter to play: today's chapter's object (chapter 1's on a new game), not the truck (owner,
        // 21 December 2026: "don't make the hand on the truck but put the hand icon on that thing, means we're there, and the
        // first time we show the map, like in chapter one, we point the hand in chapter one")
        var handSprite = Resources.Load<Sprite>("Tutorial/pointer_hand");
        // a finished chapter: the hand goes to the next one once its stars and coins are there (it opens only when paid for
        // since 27 December 2026); until then it stays, the finished days are there to play again
        var handAt = nowChapter;
        if (sm != null && sm.DaysDoneIn(nowChapter) >= Chapter.DaysIn(nowChapter))
        {
            for (var c = 2; c <= Chapter.Count; c++) if (sm.CanUnlockChapter(c)) { handAt = c; break; }
            // none to open: an open chapter with days left, the next one first (29 December 2026: it stayed on the finished one)
            for (var k = 1; k < Chapter.Count && handAt == nowChapter; k++)
            {
                var c = (nowChapter - 1 + k) % Chapter.Count + 1;
                if (SessionManager.IsChapterOpen(c) && sm.DaysDoneIn(c) < Chapter.DaysIn(c)) handAt = c;
            }
        }
        var handPlace = worldContent.Find("Place" + handAt) as RectTransform;
        if (handSprite != null && handPlace != null)
        {
            var obj = placeObj[handAt - 1]; var top = obj != null ? obj.anchoredPosition.y + obj.sizeDelta.y * 0.5f : 60f;
            worldHand = NewImage("Hand", worldContent, handSprite); worldHand.raycastTarget = false; worldHand.preserveAspect = true;
            var hh = 130f; Place(worldHand.rectTransform, handPlace.anchoredPosition + new Vector2(0f, top + hh * 0.5f + 6f), new Vector2(hh * handSprite.rect.width / handSprite.rect.height, hh));
            worldHand.gameObject.AddComponent<MapTodayBounce>();
        }
        CentreWorldOn(WorldOpening);
        if (!ceremonyRunning && !TestOpen) StartCoroutine(CheerOpenedChapters());
        if (sm != null && sm.MapWelcomeDue) StartCoroutine(WelcomeNote());

        // title, the player's stars and coins, home
        // no "GAME MAP" title (owner, 21 December 2026: "don't show the game map, the map itself should be intuitive enough").
        // The coins and the stars: the same height, their middles on the home button's (owner: "the UI right now isn't
        // aligned, make the UI aligned, the two boxes on the bottom"; the pills kept their picture's shape, so the
        // narrower stars pill came out lower and thinner)
        BuildWallet(sm);
        var home = NewImage("Home", canvasRect, homeSprite);
        home.rectTransform.anchorMin = home.rectTransform.anchorMax = new Vector2(1f, 0f); home.rectTransform.pivot = new Vector2(1f, 0f);
        home.rectTransform.anchoredPosition = new Vector2(-36f, 120f); home.rectTransform.sizeDelta = new Vector2(130f, 130f);
        home.gameObject.AddComponent<Button>().onClick.AddListener(GoHome);
    }

    /// A new game's first look at the game map (owner, 24 December 2026: "when the new game starts for the first time
    /// and the game map opens, let's actually show some quick notes ... a few sentences is fine, and then we just wait
    /// for the player to interact with the map. We don't have to tell them what to do next"). The owner picked these
    /// words the same day and how they show: "use the second one make sure to use one banner for each sentence instead
    /// of all at once". So: the tutorial's taped note, one sentence at a time; a tap anywhere brings the next one, and
    /// after the last the note is gone and the map is the player's. Shown once (SessionData.mapWelcomeSeen).
    public static readonly string[] WelcomeLines =
    {
        "Welcome to\nFood Truck Cafe!",
        "This little truck is yours.",
        "Take it down the road, stop where you like, and serve something sweet.",
        "New stops open as you go.",
    };
    private const float WelcomeNoteY = 110f, WelcomeNoteWidth = 940f, WelcomeNoteHeight = 240f, WelcomeMinSeconds = 0.5f;
    private System.Collections.IEnumerator WelcomeNote()
    {
        while (SceneTransitionManager.Instance != null && SceneTransitionManager.Instance.IsTransitioning()) yield return null;   // the map fully in view first
        yield return new WaitForSeconds(0.45f);
        if (popup != null || leaving || !world || canvasRect == null) yield break;
        popup = new GameObject("WelcomeNote", typeof(RectTransform)); var root = popup.GetComponent<RectTransform>(); root.SetParent(canvasRect, false); Stretch(root);
        // a see-through sheet over the whole map takes the tap, so no place is opened meanwhile
        var sheet = NewImage("Sheet", root, null); sheet.color = new Color(0f, 0f, 0f, 0f); sheet.raycastTarget = true; Stretch(sheet.rectTransform);
        var tapped = false; var tap = sheet.gameObject.AddComponent<Button>(); tap.transition = Selectable.Transition.None; tap.onClick.AddListener(() => tapped = true);
        // between the cabin and the orchard: no place and no truck under it
        var paper = NewImage("Note", root, null); paper.raycastTarget = false; paper.preserveAspect = false; paper.color = Color.white;
        Place(paper.rectTransform, new Vector2(0f, WelcomeNoteY), new Vector2(WelcomeNoteWidth, WelcomeNoteHeight));
        var words = NewText("Words", paper.rectTransform, "", 58f, TapedNote.Ink); words.raycastTarget = false;
        var taped = TapedNote.Dress(paper, words, 58f); TapedNote.FitWords(words.rectTransform);
        var note = popup;
        foreach (var line in WelcomeLines)
        {
            if (note == null) yield break;
            words.text = line; if (taped != null) taped.Appear();
            truckHops = line == WelcomeLines[1]; if (truckHops) StartCoroutine(HopTruck());
            var shown = 0f; tapped = false;
            while (note != null)
            {
                shown += Time.unscaledDeltaTime;
                if (tapped) { if (shown > WelcomeMinSeconds) break; tapped = false; }   // a tap in the note's first half second is a slip
                yield return null;
            }
        }
        truckHops = false;
        if (SessionManager.Instance != null) SessionManager.Instance.MarkMapWelcomeSeen();
        if (note != null) Destroy(note);
        if (popup == note) popup = null;
    }

    /// The truck jumps up and down while the note says it is the player's, and only then (owner, 26 December 2026: "when we
    /// first introduce our game and the truck, introducing this truck is yours, I want the truck to jump up and down ... just
    /// during that tutorial lines"). It always finishes its jump and ends where it stood, in its own size.
    private bool truckHops;
    private const float HopHeight = 0.42f, HopSeconds = 0.46f, HopRest = 0.16f;   // the height as a share of the truck's own
    private System.Collections.IEnumerator HopTruck()
    {
        var truck = truckRect; if (truck == null) yield break;
        var stand = truck.anchoredPosition; var size = truck.localScale; var h = truck.sizeDelta.y;
        yield return new WaitForSeconds(0.25f);   // the note lands first
        while (truckHops && truck != null && !truckDriving)
        {
            for (var t = 0f; t < HopSeconds; t += Time.deltaTime)
            {
                if (truck == null) yield break;
                var k = t / HopSeconds; var up = 4f * k * (1f - k);
                truck.anchoredPosition = stand + new Vector2(0f, HopHeight * h * up); truck.localScale = new Vector3(size.x * (1f - 0.05f * up), size.y * (1f + 0.07f * up), size.z);
                yield return null;
            }
            for (var t = 0f; t < HopRest; t += Time.deltaTime)   // it lands: a short squash on its wheels
            {
                if (truck == null) yield break;
                var s = Mathf.Sin(t / HopRest * Mathf.PI);
                truck.localScale = new Vector3(size.x * (1f + 0.08f * s), size.y * (1f - 0.12f * s), size.z); truck.anchoredPosition = stand - new Vector2(0f, 0.06f * h * s);
                yield return null;
            }
            if (truck != null) { truck.anchoredPosition = stand; truck.localScale = size; }
        }
        if (truck != null && !truckDriving) { truck.anchoredPosition = stand; truck.localScale = size; }
    }

    /// The player's coins and stars, bottom left: one look on the game map and on every chapter's day map (owner,
    /// 24 December 2026: "do the same thing as the game map where we show the coin as well as a star ... they are the
    /// same thing ... add that to all the level maps for each chapter"; the day maps had the coins alone). The same
    /// height, their middles on the home cookie's (owner, 22 December 2026: "make the UI aligned, the two boxes on the bottom").
    private void BuildWallet(SessionManager sm)
    {
        var pillC = NewImage("Coins", canvasRect, Load("pill")); pillC.raycastTarget = false; pillC.preserveAspect = false;
        pillC.rectTransform.anchorMin = pillC.rectTransform.anchorMax = new Vector2(0f, 0f); pillC.rectTransform.pivot = new Vector2(0f, 0.5f);
        pillC.rectTransform.anchoredPosition = new Vector2(36f, 185f); pillC.rectTransform.sizeDelta = new Vector2(300f, 108f); Iced(pillC);
        var coins = NewText("Amount", pillC.rectTransform, Money.Format(sm != null ? sm.GetTotalScore() : 0f), 52f, new Color(0.43f, 0.24f, 0.08f)); Stretch(coins.rectTransform); OnIcing(pillC);
        var pillS = NewImage("StarsHave", canvasRect, Load("pill")); pillS.raycastTarget = false; pillS.preserveAspect = false;
        pillS.rectTransform.anchorMin = pillS.rectTransform.anchorMax = new Vector2(0f, 0f); pillS.rectTransform.pivot = new Vector2(0f, 0.5f);
        pillS.rectTransform.anchoredPosition = new Vector2(352f, 185f); pillS.rectTransform.sizeDelta = new Vector2(240f, 108f); Iced(pillS);
        var sIcon = NewImage("Star", pillS.rectTransform, starSprite); sIcon.raycastTarget = false; Place(sIcon.rectTransform, new Vector2(-56f, 2f), new Vector2(60f, 60f));
        var sText = NewText("Amount", pillS.rectTransform, (sm != null ? sm.StarsAvailable : 0).ToString(), 52f, new Color(0.43f, 0.24f, 0.08f)); sText.alignment = TextAlignmentOptions.Center; starsAmount = sText; Place(sText.rectTransform, new Vector2(30f, 0f), new Vector2(120f, 70f)); OnIcing(pillS);
    }

    /// A tap on a place: an open chapter is driven to and entered; a locked one shows its unlock card; the one that is
    /// not made yet does nothing.
    public void TapPlace(int chapter)
    {
        if (!world || popup != null || leaving || truckDriving || ceremonyRunning || MapPinch.JustPinched || Chapter3Proto.Instance != null) return;
        if (chapter > Chapter.Count) return;
        if (!ChapterIsOpen(chapter))
        {
            if (!TestOpen) { OpenUnlockCard(chapter); return; }
            var sm = SessionManager.Instance; if (sm != null) { if (chapter == 2) sm.OpenChapter2ForTest(); else sm.OpenChapter3ForTest(); }   // test builds: free, the tapped chapter only (any order since 21 December 2026)
        }
        StartCoroutine(DriveToPlace(chapter));
    }

    private System.Collections.IEnumerator DriveToPlace(int chapter)
    {
        truckDriving = true;
        if (worldHand != null) worldHand.gameObject.SetActive(false);   // the hand pointed at the truck; it drives off now
        if (truckRect != null && worldTruckAt != chapter && worldTruckAt >= 1)
        {
            // along the painted road; the country slides with it
            var path = WorldPath(worldTruckAt, chapter); var lift = new Vector2(0f, truckRect.sizeDelta.y * 0.35f);
            StartCoroutine(FollowTruck());
            yield return Drive(truckRect, path, lift, lift, 0f);

            yield return new WaitForSecondsRealtime(0.15f);
        }
        truckDriving = true;                  // Drive ended it; no taps until the page is there
        yield return ChapterAd(chapter);      // another chapter than the last one: an ad before its day map
        truckDriving = false; worldTruckAt = chapter; world = false;
        page = chapter - 1;
        if (canvasRect != null) Destroy(canvasRect.gameObject);
        Build();
        if (pendingDay9Gift || pendingChapter2 || pendingStar2) StartCoroutine(Day9Moments());
        if (todayDay >= 0 && !skipAutoCard) StartCoroutine(OpenTodaySoon(todayDay));
    }

    /// The unlock card of a locked chapter: the star price, the coin price and one unlock button (greyed when
    /// either is not there yet); a tap outside closes it.
    private void OpenUnlockCard(int chapter)
    {
        if (popup != null || leaving) return;
        var sm = SessionManager.Instance; if (sm == null) return;
        popup = new GameObject("UnlockCard", typeof(RectTransform)); var root = popup.GetComponent<RectTransform>(); root.SetParent(canvasRect, false); Stretch(root);
        var dim = NewImage("Dim", root, null); dim.color = new Color(0.08f, 0.06f, 0.12f, 0.6f); Stretch(dim.rectTransform);
        var panel = NewImage("Panel", root, Load("day_paper")); panel.preserveAspect = false; Place(panel.rectTransform, new Vector2(0f, 40f), new Vector2(780f, 820f));
        // Everything stays inside the paper's red inner line with room to spare (owner, 23 December 2026: the button
        // crossed it). day_paper.png is 866 px with the line's inside at 77-789, so on this 780 x 820 card the inside is
        // x -320..320, y -337..337; the cookie's visible part (530 x 260 of its 701 x 354 picture) ends at y -294.
        var ink = new Color(0.36f, 0.20f, 0.09f); var can = sm.CanUnlockChapter(chapter); var have = sm.StarsAvailable; var price = SessionManager.StarPrice(chapter);
        // No words on the card at all (owner, 27 December 2026: "no need to show the unlock requirement texts, the icons are
        // clear enough"; no chapter name since 22 December): the two prices and one unlock button at the bottom, enabled or disabled; a tap outside the card closes it
        // Coins too since 26 December 2026 (owner: "use both coin and stars to unlock a new chapter ... Let's just put a
        // number there and put it on the UI"). Two rows, each a picture and its number: the pictures in one column, the
        // numbers starting on one line, the coin cookie in place of a dollar sign (owner, the same evening: "use the coin
        // icon instead of dollar sign, align the two lines better"). A number is red while the player is short of it, as a
        // price in the shop.
        var coins = SessionManager.CoinPrice(chapter); var shortInk = new Color(0.86f, 0.14f, 0.12f);
        dim.gameObject.AddComponent<Button>().onClick.AddListener(CloseDay);
        var left = -(157f + Mathf.Max(price, coins).ToString().Length * 57f) * 0.5f;   // a picture 130 wide, a gap of 27, a digit about 57: the longer row stands in the middle
        void Row(string name, Sprite pic, float size, float y, int n, bool enough)
        {
            var icon = NewImage(name, panel.rectTransform, pic); icon.raycastTarget = false; Place(icon.rectTransform, new Vector2(left + 65f, y), new Vector2(size, size));
            var number = NewText(name + "Price", panel.rectTransform, n.ToString(), 124f, enough ? ink : shortInk); number.alignment = TextAlignmentOptions.MidlineLeft; Place(number.rectTransform, new Vector2(left + 307f, y), new Vector2(300f, 150f));
        }
        Row("Star", starSprite, 150f, 196f, price, have >= price);
        Row("Coin", Resources.Load<Sprite>("UI/tab_coin"), 158f, 36f, coins, sm.CanAfford(coins));   // its picture has more empty edge than the star's: both show about 130 wide
        var b = NewImage("cookie_unlock", panel.rectTransform, Resources.Load<Sprite>("UI/cookie_unlock")); Place(b.rectTransform, new Vector2(0f, -200f), new Vector2(470f, 237f));   // NEW GAME's cookie and lettering since 22 December 2026 evening (owner: "the text style still doesn't look exactly the same as the existing buttons"); was 481 x 299, 1.3 times the first one
        var btn = b.gameObject.AddComponent<Button>(); btn.interactable = can;
        if (can) btn.onClick.AddListener(() => { CloseDay(); StartCoroutine(UnlockShow(chapter)); });
        else b.color = new Color(0.62f, 0.62f, 0.62f, 0.75f);   // disabled: greyed, not pressable
    }

    /// The stars are paid, the place wakes up: its padlock pops away, a chime and sparkles, then the map is drawn again
    /// with the place open (NEW on it).
    private System.Collections.IEnumerator UnlockShow(int chapter)
    {
        var sm = SessionManager.Instance; if (sm == null || !sm.UnlockChapterWithStars(chapter)) yield break;
        MarkCheered(chapter);   // its celebration is this one
        ceremonyRunning = true;
        var land = worldContent != null ? worldContent : canvasRect; var place = land.Find("Place" + chapter) as RectTransform; var lockPic = place != null ? place.Find("Lock") as RectTransform : null;
        PlayChime("chime_fin3"); Haptics.Tap();
        var sparks = new System.Collections.Generic.List<(RectTransform rt, Vector2 v)>(); var centre = place != null ? place.anchoredPosition : Vector2.zero;
        for (var i = 0; i < 20; i++)
        {
            var sp = NewImage("Spark", land, starSprite); sp.raycastTarget = false; var a = i / 20f * Mathf.PI * 2f;
            Place(sp.rectTransform, centre, new Vector2(40f, 40f)); sparks.Add((sp.rectTransform, new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Random.Range(300f, 560f)));
        }
        var pic = place != null ? place.GetComponent<Image>() : null; var from = pic != null ? pic.color : Color.white;
        // the lock shakes, then breaks away (owner, 22 December 2026: opening a chapter is a big event, more drastic, with sound)
        if (lockPic != null)
            for (var t = 0f; t < 0.45f; t += Time.deltaTime) { lockPic.localRotation = Quaternion.Euler(0f, 0f, 14f * Mathf.Sin(t * 55f)); lockPic.localScale = Vector3.one * (1f + 0.25f * t); yield return null; }
        PlayChime("unlock_fanfare");   // a celebration of its own as the lock breaks (owner, 22 December 2026 evening: "I don't hear a sound effect when unlock a chapter ... some kind of a celebration sound"; the soft chime_fin2 was lost under the music)
        for (var t = 0f; t < 0.7f; t += Time.deltaTime)
        {
            var k = t / 0.7f;
            if (lockPic != null) { lockPic.localScale = Vector3.one * (1.1f + 1.2f * k); var li = lockPic.GetComponent<Image>(); if (li != null) li.color = new Color(1f, 1f, 1f, 1f - k); lockPic.localRotation = Quaternion.Euler(0f, 0f, 60f * k); lockPic.anchoredPosition += new Vector2(0f, 600f * Time.deltaTime); }
            if (pic != null && from.a > 0.01f) pic.color = Color.Lerp(from, Color.white, k);
            if (place != null) place.localScale = Vector3.one * (1f + 0.15f * Mathf.Sin(k * Mathf.PI));
            foreach (var s in sparks) if (s.rt != null) { s.rt.anchoredPosition = centre + s.v * (1f - (1f - k) * (1f - k)); s.rt.localScale = Vector3.one * (1f - 0.6f * k); s.rt.localRotation = Quaternion.Euler(0f, 0f, 300f * k); }
            yield return null;
        }
        if (canvasRect != null) Destroy(canvasRect.gameObject);
        BuildWorld();
        // the open place celebrates on the new map: rockets, confetti, hearts and chords over it
        var land2 = worldContent != null ? worldContent : canvasRect; var place2 = land2 != null ? land2.Find("Place" + chapter) as RectTransform : null;
        yield return StarCelebration.ChapterOpened(this, place2);
        yield return new WaitForSeconds(1.6f);
        ceremonyRunning = false;
    }

    /// A chapter that is open without its unlock scene (an older save, a test build) celebrates the first time the map shows it
    /// open, with the unlock's own fanfare and fireworks (owner, 23 December 2026: "I asked for sound effect when a new
    /// chapter is unlocked": only the star unlock had one). The first map after this update counts the chapters already
    /// open as celebrated.
    private const string CheerKey = "ftc_chapter_cheered_";
    /// New Game: its chapters open again, so each gets its fanfare again (the flags are the phone's, not the save's)
    public static void ForgetCheers() { for (var c = 2; c <= Chapter.Count; c++) PlayerPrefs.DeleteKey(CheerKey + c); }
    private static void MarkCheered(int chapter) { PlayerPrefs.SetInt(CheerKey + chapter, 1); PlayerPrefs.Save(); }
    private System.Collections.IEnumerator CheerOpenedChapters()
    {
        if (PlayerPrefs.GetInt(CheerKey + "init", 0) == 0)
        {
            for (var c = 2; c <= Chapter.Count; c++) if (ChapterIsOpen(c)) PlayerPrefs.SetInt(CheerKey + c, 1);
            PlayerPrefs.SetInt(CheerKey + "init", 1); PlayerPrefs.Save(); yield break;
        }
        var due = -1;
        for (var c = 2; c <= Chapter.Count; c++) if (ChapterIsOpen(c) && PlayerPrefs.GetInt(CheerKey + c, 0) == 0) { due = c; break; }
        if (due < 0) yield break;
        ceremonyRunning = true; MarkCheered(due);
        while (SceneTransitionManager.Instance != null && SceneTransitionManager.Instance.IsTransitioning()) yield return null;   // the map fully in view first
        yield return new WaitForSeconds(0.5f);
        var land = worldContent != null ? worldContent : canvasRect; var place = land != null ? land.Find("Place" + due) as RectTransform : null;
        if (place != null && worldScroll != null) CentreWorldOn(place.anchoredPosition);
        PlayChime("unlock_fanfare"); Haptics.Tap();
        yield return StarCelebration.ChapterOpened(this, place);
        yield return new WaitForSeconds(1.2f);
        ceremonyRunning = false;
    }

    private static Sprite Load(string n) => Resources.Load<Sprite>("Map/" + n);
    /// The white iced pill of the coins, the stars and the star prices (owner, 22 December 2026: "a little bit plain ... fine
    /// for it to be white, but style it so it looks more 3-D ... a unified UI style"): white icing on a biscuit edge, like
    /// the cookie buttons (UI/pill_white, Store/map_bg_2026-12-22/make_pill.py). Sliced (90 px ends), so its round ends
    /// stay round at any width; the sprite's height is fitted to the pill's. The old flat pill stays where it is missing.
    private static Sprite pillWhite;
    private static void Iced(Image img)
    {
        if (pillWhite == null) pillWhite = Resources.Load<Sprite>("UI/pill_white");
        if (pillWhite == null || img == null) return;
        img.sprite = pillWhite; img.type = Image.Type.Sliced; img.preserveAspect = false;
        var hgt = img.rectTransform.rect.height; if (hgt < 1f) hgt = img.rectTransform.sizeDelta.y;
        img.pixelsPerUnitMultiplier = pillWhite.rect.height / Mathf.Max(1f, hgt);
    }
    /// The pill's white face is its top 80 % (a biscuit rim below), so what sits on it is centred on the face, 7 % of the
    /// pill's height above its middle, and texts are centred on their letters (owner, 22 December 2026: "the numbers and
    /// the stars right now they are on the bottom instead of in the center"). Call after the pill's contents are made.
    private static void OnIcing(Image pill)
    {
        if (pill == null || pill.sprite != pillWhite) return;
        var up = 0.072f * pill.rectTransform.sizeDelta.y;
        foreach (RectTransform ch in pill.rectTransform)
        {
            ch.anchoredPosition += new Vector2(0f, up);
            var t = ch.GetComponent<TMPro.TMP_Text>(); if (t == null) continue;
            t.alignment = t.alignment == TextAlignmentOptions.Left ? TextAlignmentOptions.MidlineLeft : t.alignment == TextAlignmentOptions.Right ? TextAlignmentOptions.MidlineRight : TextAlignmentOptions.Midline;
        }
    }
    // The constellation is drawn 15% larger and sparser around its centre (owner, 12 October); the design
    // points above are the original 10 October layout
    private const float MapScale = 1.15f;
    private static readonly Vector2 MapCentre = new Vector2(565f, 982f);
    private Vector2 P(Vector2 design)
    {
        var d = page == 0 ? MapCentre + (design - MapCentre) * MapScale : design;
        if (ShortScreen) d.y = Mathf.Lerp(shortTo.x, shortTo.y, Mathf.InverseLerp(shortFrom.x, shortFrom.y, d.y));
        return new Vector2(d.x - 540f, 960f - d.y);
    }

    /// A short screen (an iPad, a 16:9 phone) holds the 1080 x 1920 page with nothing to spare: the truck parked on chapter
    /// 1's day 4 stood under the chapter's title, and day 16's stars on the coins (iPad check of 28 December 2026). There the
    /// title goes up (no Dynamic Island on such a screen) and the days lie between it and the coins; a tall phone's page is as drawn.
    private float canvasHigh = 2347f; private Vector2 shortFrom, shortTo;
    private bool ShortScreen => canvasHigh < 2040f;
    private float TitleTop => ShortScreen ? -90f : -170f;     // -170: under the Dynamic Island (owner, 13 October: the banner was covered)
    private void FitDays()
    {
        Canvas.ForceUpdateCanvases(); var cv = canvasRect.GetComponent<Canvas>(); var px = canvasRect.rect.size * (cv != null ? cv.scaleFactor : 1f);
        if (px.x < 10f || px.y < 10f) px = new Vector2(Screen.width, Screen.height);
        canvasHigh = px.y / Mathf.Min(px.x / 1080f, px.y / 1920f);
        float a = float.MaxValue, b = float.MinValue;
        foreach (var star in StarsOf(page)) { var y = page == 0 ? MapCentre.y + (star.y - MapCentre.y) * MapScale : star.y; a = Mathf.Min(a, y); b = Mathf.Max(b, y); }
        shortFrom = new Vector2(a, b); shortTo = new Vector2(Mathf.Max(a, 356f), Mathf.Min(b, 1592f));   // 356: the parked truck clear of the title; 1592: the day's stars clear of the coins
    }

    private void Build()
    {
        daysShown = true; if (SessionManager.Instance != null) SessionManager.Instance.SetMapChapter(page + 1);   // the chapter the player is at now (IsSwitch)
        var go = new GameObject("MapCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand; // never smaller than 1080 x 1920 in either axis: on an iPad the title and the coins pill stayed clear of the days (review, 12 October)
        canvasRect = go.GetComponent<RectTransform>(); FitDays();

        // Background: the night shop (chapter 1) or the night beach (chapter 2), covering the screen
        var bg = NewImage("Background", canvasRect, Load("bg_ch" + (page + 1)) ?? Load("bg_ch1"));
        bg.rectTransform.anchorMin = bg.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        var fit = bg.gameObject.AddComponent<AspectRatioFitter>();
        fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fit.aspectRatio = bg.sprite != null ? bg.sprite.rect.width / bg.sprite.rect.height : 0.55f;

        var sm = SessionManager.Instance;
        var Stars = StarsOf(page);
        var days = Chapter.DaysIn(page + 1);                     // this chapter's days (10 each since 18 December 2026)
        var first = Chapter.FirstDay(page + 1);                   // this page's first day index
        var completed = sm != null ? sm.DaysDoneIn(page + 1) : 0;   // days done on this page
        var todayHere = sm == null || SessionManager.IsChapterOpen(page + 1);   // every open chapter has its own next day
        var today = Mathf.Min(completed, days - 1);              // the next day to play
        var allDone = completed >= days;
        // day 9 of chapter 1 is the day that opens chapter 2: bigger, a glowing star, a dotted line to the arrow
        // Not since 27 December 2026 (chapters of 20 days: the stars on the map are a chapter's two star days, 19 and 20;
        // the gift stars of chapter 1's day 10 and chapter 2's day 8 are gone with their big stars)
        var hasSpecial = false;
        var ceremonyDue = hasSpecial && sm != null && sm.Chapter2CeremonyDue;
        // No card by itself at day 9 (the player taps the big star day), nor right after day 9 is finished, when its star
        // waits. Later the card comes as on any day, star taken or not (23 November 2026).
        // day 9 used to wait for a tap (its star, then chapter 2). Since 24 November 2026 both come by themselves: the
        // star on a gift card when day 9 is reached, chapter 2's opening when day 9 is done; the day card waits for them.
        skipAutoCard = false;
        pendingDay9Gift = hasSpecial && todayHere && sm != null && sm.Day9StarDue;
        pendingChapter2 = ceremonyDue && todayHere;
        pendingStar2 = page == 1 && todayHere && sm != null && sm.Chapter2StarDue;
        day9Rect = null; truckRect = null; arrowImage = null; curveDots.Clear();
        // the chapter's last three days are bonus days: hidden until the day before them is reached, then they appear
        // once with their animation (owner, 24 November 2026)
        var bonusFrom = Mathf.Max(0, Mathf.Min(days, Stars.Length) - Chapter.BonusDaysIn(page + 1));
        // chapter 1: they appear when the day before them (day 9, the star day) is reached. Chapter 2 (owner, 29 November
        // 2026: "hide them in map but only show when player finishes day 6"): when its star day, day 6, is finished.
        // Since 27 December 2026 the last two days are the star days and are on the map from the start, drawn as stars
        // (owner: "we would draw the map with these two days showing as star instead of red dots"): nothing is hidden
        // and nothing appears in a show (RevealBonus is left for an older design)
        var bonusOpen = true;
        var revealNow = false;
        if (bonusOpen && sm != null && !revealNow && !sm.BonusShown(page + 1)) sm.MarkBonusShown(page + 1);   // past it already: no show
        bonusLines.Clear(); bonusDots.Clear(); bonusDay = null;

        // Lines between the stars: bright up to today, faint after
        for (var i = 0; i < Stars.Length - 1; i++)
        {
            var a = P(Stars[i]); var b = P(Stars[i + 1]);
            if (i + 1 >= bonusFrom && !bonusOpen) continue;   // hidden bonus days have no road yet
            var line = NewImage("Line" + (i + 1), canvasRect, null);
            line.color = i < today || allDone ? new Color(1f, 0.965f, 0.86f, 1f) : new Color(0.9f, 0.88f, 0.82f, 0.55f);
            var rt = line.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(Vector2.Distance(a, b), i < today || allDone ? 6f : 4f);
            rt.anchoredPosition = (a + b) / 2f;
            rt.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg);
            line.raycastTarget = false;
            if (revealNow && i + 1 >= bonusFrom) { bonusLines.Add(rt); rt.localScale = new Vector3(0f, 1f, 1f); }   // grows in the reveal
        }
        // Capricorn closes: from its last day back to day 2, there with the bonus days (26 December 2026)
        if (page == 2 && bonusOpen && Stars.Length > 2)
        {
            var a = P(Stars[Stars.Length - 1]); var b = P(Stars[1]);
            var line = NewImage("LineClose", canvasRect, null); line.raycastTarget = false;
            line.color = allDone ? new Color(1f, 0.965f, 0.86f, 1f) : new Color(0.9f, 0.88f, 0.82f, 0.55f);
            var rt = line.rectTransform; rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(Vector2.Distance(a, b), allDone ? 6f : 4f); rt.anchoredPosition = (a + b) / 2f;
            rt.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg);
            if (revealNow) { bonusLines.Add(rt); rt.localScale = new Vector3(0f, 1f, 1f); }   // after the last bonus day (RevealBonus)
        }

        // Days
        for (var i = 0; i < Stars.Length; i++)
        {
            if (i >= bonusFrom && !bonusOpen) continue;   // a hidden bonus day
            var played = i < completed;
            var isToday = todayHere && !allDone && i == today;   // a page ahead of today has no today (21 October)
            var pos = P(Stars[i]);
            var special = hasSpecial && i == SpecialDay;
            var star2 = i >= bonusFrom;                             // a star day (19 and 20): a star, not a circle
            var size = special ? 190f : star2 ? StarDaySize : isToday ? 104f : 84f;
            var dayStars = played && sm != null ? sm.GetLevelStars(first + i) : 0;
            if (special || star2)
            {
                var halo = NewImage("Day9Glow", canvasRect, GlowSprite());
                Place(halo.rectTransform, pos, new Vector2(size * 2.4f, size * 2.4f));
                halo.color = new Color(1f, 0.86f, 0.45f, 0.95f); halo.raycastTarget = false; halo.gameObject.AddComponent<MapGlowPulse>();
            }
            else if (played && dayStars >= 3)
            {
                // Three stars: the day lights up like a star, a warm glow pulsing behind the circle (no yellow circle)
                var glow = NewImage("Glow", canvasRect, GlowSprite());
                Place(glow.rectTransform, pos, new Vector2(size * 2.6f, size * 2.6f));
                glow.color = new Color(1f, 0.9f, 0.55f, 0.9f);
                glow.raycastTarget = false;
                glow.gameObject.AddComponent<MapGlowPulse>();
            }
            var dot = NewImage("Day" + (i + 1), canvasRect, (special || star2) && starSprite != null ? starSprite : Load(isToday ? "day_today" : played ? "day_done" : "day_locked"));
            if (special) { dot.preserveAspect = true; day9Rect = dot.rectTransform; }
            else if (star2) dot.preserveAspect = true;
            else if (played && dayStars >= 3) dot.color = new Color(1f, 0.98f, 0.9f);
            Place(dot.rectTransform, pos, new Vector2(size, size));
            if (isToday) { dot.gameObject.AddComponent<MapTodayBounce>(); GlowFx.Shine(dot); }   // today's circle bounces (owner, 13 October) and shines (C, 18 November 2026)
            var label = NewText("Number", dot.rectTransform, (i + 1).ToString(),   /* the day inside this chapter: every chapter starts at 1 (23 November 2026) */ special ? 62f : star2 ? 40f : isToday ? 38f : 30f,
                special || star2 ? new Color(0.43f, 0.24f, 0.08f) : isToday ? new Color(1f, 0.98f, 0.92f) : played ? new Color(0.43f, 0.24f, 0.08f) : new Color(0.47f, 0.43f, 0.39f));
            Stretch(label.rectTransform);
            label.rectTransform.offsetMax = new Vector2(0, 4f);

            if (played)
            {
                var stars = dayStars;
                for (var k = 0; k < 3; k++)
                {
                    var st = NewImage("Star", canvasRect, k < stars ? starSprite : darkStarSprite);
                    // under the circle, clear of its edge (circle radius 42, star 30)
                    Place(st.rectTransform, pos + new Vector2(-32f + k * 32f, -(size / 2f + 26f) + (k == 1 ? 6f : 0f)), new Vector2(30f, 30f));
                    st.raycastTarget = false;
                }
            }
            if (i >= bonusFrom)
            {
                // a star day is a star itself (27 December 2026; a bonus day wore a small gold star on its circle before)
                if (revealNow) { bonusDots.Add(dot.rectTransform); dot.rectTransform.localScale = Vector3.zero; }
            }
            if (revealNow && i == bonusFrom - 1) bonusDay = dot.rectTransform;   // the star day announces them
            if (isToday) todayDay = first + i;
            if (played || isToday)
            {
                var day = first + i;
                var btn = dot.gameObject.AddComponent<Button>();
                btn.transition = Selectable.Transition.None;
                btn.onClick.AddListener(() => TapDay(day, special));
                if (special && ceremonyDue) { dot.gameObject.AddComponent<MapTodayBounce>(); GlowFx.Shine(dot); }   // "tap me": its star waits
            }
            else dot.raycastTarget = false;
        }

        // The truck beside today's star (beside day 16 once the chapter is done); on a page ahead of today there is no truck
        if (truckSprite != null && (todayHere || allDone))
        {
            // The truck always stands at the player's next day (owner, 23 November 2026: "when the truck arrives at day 9,
            // even i played day 10, it still at day 9, truck not moving"): it used to wait at day 9 until the star was taken.
            var stand = allDone ? days - 1 : today;
            var at = P(Stars[stand]);
            var truck = NewImage("Truck", canvasRect, truckSprite); truckRect = truck.rectTransform;
            var h = TruckH; var w = h * truckSprite.rect.width / truckSprite.rect.height;
            truckToday = allDone ? -1 : today;
            var offset = Rest(stand);   // on top of the day's circle
            Place(truck.rectTransform, at + offset, new Vector2(w, h));
            truck.raycastTarget = false;
            // It drives here from where it stood the last time this page showed, when the day has moved on (owner,
            // 23 November 2026: "make it move along the path when player finishes a level, when level map shows up, first
            // show the truck moving, once arrived, then show the day start panel automatically"). Not after a new game
            // or a first look (nothing to drive from).
            var spot = allDone ? days : stand;   // "days": the place above the last day
            var was = page < truckStoodAt.Length ? truckStoodAt[page] : -1;
            if (page < truckStoodAt.Length) truckStoodAt[page] = spot;
            truckW = w; truckDays = days; truckSpot = spot;
            // from wherever it stood, forwards or back (after a replayed day it comes back to today's day)
            if (was >= 0 && was != spot && was <= days) { truckDriving = true; StartCoroutine(Drive(truck.rectTransform, PathBetween(was, spot), Rest(was), offset, 0.4f)); }
        }

        // Title, one line
        var title = NewImage("Title", canvasRect, Load("title_ch" + (page + 1)) ?? Load("title_ch1"));
        title.rectTransform.anchorMin = title.rectTransform.anchorMax = new Vector2(0.5f, 1f);
        title.rectTransform.pivot = new Vector2(0.5f, 1f);
        title.rectTransform.anchoredPosition = new Vector2(0f, TitleTop);
        title.rectTransform.sizeDelta = new Vector2(980f, 140f);
        title.raycastTarget = false;

        // The next chapter's arrow: locked while there is no next chapter to show, a button once there is
        // (21 October) and only once every day of this page is done: before that a new player could open chapter 2 and play day 17 first
        // (20 November 2026, owner: chapter 2 opens when day 9 is finished; the player chooses when to go)
        // Since 18 December 2026 the chapters are places on the game map: no arrow to the next chapter, no dotted line
        // from the star day, no arrow back; one button leads out to the game map (BackToWorld below).
        var nextOpen = page + 1 < Chapter.Count && SessionManager.IsChapterOpen(page + 2);
        // BackToWorldButton(): the map cookie bottom right does this since 22 December 2026
        if (ChapterArrows) {
        var arrow = NewImage(nextOpen ? "NextChapter" : "NextChapterLocked", canvasRect, Load(nextOpen ? "arrow_right" : "arrow_right_locked"));
        arrow.rectTransform.anchorMin = arrow.rectTransform.anchorMax = new Vector2(1f, 0.5f);
        arrow.rectTransform.pivot = new Vector2(1f, 0.5f);
        arrow.rectTransform.anchoredPosition = new Vector2(10f, hasSpecial ? P(Stars[SpecialDay]).y - 70f : -260f);   // chapter 1: a little lower than day 9, at the dotted line's end
        arrow.SetNativeSize(); arrowImage = arrow;
        if (hasSpecial)
        {
            Canvas.ForceUpdateCanvases();
            var half = canvasRect.rect.width * 0.5f; var aw = arrow.rectTransform.sizeDelta.x; var d9 = P(Stars[SpecialDay]);
            curveA = d9 + new Vector2(92f, -18f); curveB = new Vector2(half + 10f - aw - 28f, arrow.rectTransform.anchoredPosition.y);
            curveC = (curveA + curveB) * 0.5f + new Vector2(0f, -120f);
            var n = Mathf.Max(6, Mathf.RoundToInt(Vector2.Distance(curveA, curveB) / 34f));
            for (var i = 0; i <= n; i++)
            {
                var dotImg = NewImage("TrailDot", canvasRect, Load("day_done")); dotImg.raycastTarget = false;
                Place(dotImg.rectTransform, Curve(i / (float)n), new Vector2(20f, 20f));
                dotImg.color = nextOpen ? DotBright : DotFaint; dotImg.transform.SetSiblingIndex(1);   // under the days and the truck
                curveDots.Add(dotImg);
            }
        }
        arrow.raycastTarget = nextOpen;
        if (nextOpen) { var ab = arrow.gameObject.AddComponent<Button>(); ab.transition = Selectable.Transition.None; ab.onClick.AddListener(() => ShowPage(page + 1)); }
        // newly open and not played yet: the arrow wears NEW and shines until the first day there is done
        if (nextOpen && sm != null && sm.DaysDoneIn(page + 2) == 0) { NewTag.OnUI(arrow.rectTransform); GlowFx.Shine(arrow); }
        if (page > 0)
        {
            var back = NewImage("PreviousChapter", canvasRect, Load("arrow_left"));
            back.rectTransform.anchorMin = back.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            back.rectTransform.pivot = new Vector2(0f, 0.5f);
            back.rectTransform.anchoredPosition = new Vector2(-10f, -260f);
            back.SetNativeSize();
            var bb = back.gameObject.AddComponent<Button>(); bb.transition = Selectable.Transition.None; bb.onClick.AddListener(() => ShowPage(page - 1));
        }
        }

        // Coins and home, along the bottom
        BuildWallet(sm);   // coins and stars, the game map's own two pills (owner, 24 December 2026: "on the level map, do the same thing as the game map where we show the coin as well as a star ... make sure these two UI look the same")

        // a chapter's page: the map cookie leads out to the game map, and the game map's home cookie leads home
        // (owner, 22 December 2026; it replaces this page's home cookie and the arrow on the left edge)
        var home = NewImage("ToGameMap", canvasRect, Load("btn_map") ?? homeSprite);
        home.rectTransform.anchorMin = home.rectTransform.anchorMax = new Vector2(1f, 0f);
        home.rectTransform.pivot = new Vector2(1f, 0f);
        home.rectTransform.anchoredPosition = new Vector2(-36f, 120f);
        home.rectTransform.sizeDelta = new Vector2(130f, 130f);
        var hb = home.gameObject.AddComponent<Button>();
        hb.onClick.AddListener(ShowWorld);
        // TestFlight and the editor only: straight into this chapter's shop (owner, 22 December 2026: "in test flights, I
        // want to have a way to access the shop directly ... for testing purposes"); the shop's Next then starts the
        // chapter's next day, as after a day
        if (Chapter.TestBuild || Application.isEditor)
        {
            var c = page + 1;
            var tf = NewImage("TestShop", canvasRect, Load("pill")); tf.preserveAspect = false;
            tf.rectTransform.anchorMin = tf.rectTransform.anchorMax = new Vector2(0f, 1f); tf.rectTransform.pivot = new Vector2(0f, 1f);
            tf.rectTransform.anchoredPosition = new Vector2(36f, -300f); tf.rectTransform.sizeDelta = new Vector2(240f, 96f);   // under the chapter title Iced(tf);
            var tt = NewText("Label", tf.rectTransform, "SHOP", 44f, new Color(0.43f, 0.24f, 0.08f)); Stretch(tt.rectTransform); OnIcing(tf);
            tf.gameObject.AddComponent<Button>().onClick.AddListener(() =>
            {
                if (leaving || sm == null) return; leaving = true;
                sm.SetCurrentLevel(Chapter.FirstDay(c) + Mathf.Clamp(sm.DaysDoneIn(c), 0, Chapter.DaysIn(c) - 1));
                if (AudioManager.Instance != null) AudioManager.Instance.StopMusic();
                SceneTransitionManager.Instance.TransitionToScene("Shop");
            });
            if (c == 3)   // chapter 3: every cookie design open on any day (owner, 23 December 2026: "in the test build, give me a button to enable all the cookies in chapter 3"); stays as set until tapped again
            {
                var ac = NewImage("TestCookies", canvasRect, Load("pill")); ac.preserveAspect = false;
                ac.rectTransform.anchorMin = ac.rectTransform.anchorMax = new Vector2(0f, 1f); ac.rectTransform.pivot = new Vector2(0f, 1f);
                ac.rectTransform.anchoredPosition = new Vector2(36f, -410f); ac.rectTransform.sizeDelta = new Vector2(380f, 96f);   // under the SHOP button
                var at = NewText("Label", ac.rectTransform, Chapter3Proto.TestAllCookies ? "COOKIES: ALL" : "COOKIES: BY DAY", 36f, new Color(0.43f, 0.24f, 0.08f)); Stretch(at.rectTransform); OnIcing(ac);
                ac.gameObject.AddComponent<Button>().onClick.AddListener(() => { Chapter3Proto.TestAllCookies = !Chapter3Proto.TestAllCookies; at.text = Chapter3Proto.TestAllCookies ? "COOKIES: ALL" : "COOKIES: BY DAY"; });
            }
        }
        if (sm != null && page == 0 && Chapter.Count >= 2 && (sm.CanUnlockChapter(2) || sm.CanUnlockChapter(3) || (SessionManager.IsChapterOpen(2) && sm.DaysDoneIn(2) == 0) || (SessionManager.IsChapterOpen(3) && sm.DaysDoneIn(3) == 0))) { NewTag.OnUI(home.rectTransform); GlowFx.Shine(home); }
        if (revealNow && bonusDots.Count > 0) { ceremonyRunning = true; StartCoroutine(RevealBonus(page + 1)); }
        else if (page == 1 && sm != null && todayHere && sm.Chapter2WelcomeDue) { ceremonyRunning = true; StartCoroutine(Chapter2Welcome()); }
    }

    // ---- chapter 2's map, the first time (owner, 24 November 2026: "add some effects when chapter 2 level map is opened
    // up for the first time") ----
    /// The banner drops in, the road draws itself day by day from day 1 with the circles popping, a burst of sparkles and
    /// a fanfare, the truck bounces in at day 1. Then the day card, as always.
    private System.Collections.IEnumerator Chapter2Welcome()
    {
        var title = canvasRect.Find("Title") as RectTransform; var truck = truckRect;
        var dots = new System.Collections.Generic.List<RectTransform>(); var lines = new System.Collections.Generic.List<RectTransform>();
        for (var i = 1; i <= 32; i++) { var d = canvasRect.Find("Day" + i) as RectTransform; if (d != null) dots.Add(d); var l = canvasRect.Find("Line" + i) as RectTransform; if (l != null) lines.Add(l); }
        foreach (var d in dots) d.localScale = Vector3.zero;
        foreach (var l in lines) l.localScale = new Vector3(0f, 1f, 1f);
        if (truck != null) truck.localScale = Vector3.zero;
        Vector2 titleHome = Vector2.zero; if (title != null) { titleHome = title.anchoredPosition; title.anchoredPosition = titleHome + new Vector2(0f, 400f); }
        while (SceneTransitionManager.Instance != null && SceneTransitionManager.Instance.IsTransitioning()) yield return null;
        yield return new WaitForSeconds(0.25f);
        if (title != null)
        {
            PlayChime("chime_1");
            for (var t = 0f; t < 1f; t += Time.deltaTime / 0.45f) { var k = Mathf.Clamp01(t); title.anchoredPosition = Vector2.LerpUnclamped(titleHome + new Vector2(0f, 400f), titleHome, BackOut(k)); yield return null; }
            title.anchoredPosition = titleHome;
        }
        // the road draws itself, the days pop in
        for (var i = 0; i < dots.Count; i++)
        {
            if (i > 0 && i - 1 < lines.Count && lines[i - 1] != null)
            {
                var line = lines[i - 1]; var end = line.anchoredPosition; var len = line.sizeDelta.x;
                var dir = new Vector2(Mathf.Cos(line.localEulerAngles.z * Mathf.Deg2Rad), Mathf.Sin(line.localEulerAngles.z * Mathf.Deg2Rad)); var start = end - dir * len / 2f;
                for (var t = 0f; t < 1f; t += Time.deltaTime / 0.07f) { var k = Mathf.Clamp01(t); line.localScale = new Vector3(k, 1f, 1f); line.anchoredPosition = start + dir * len * k / 2f; yield return null; }
                line.localScale = Vector3.one; line.anchoredPosition = end;
            }
            var dot = dots[i];
            for (var t = 0f; t < 1f; t += Time.deltaTime / 0.12f) { dot.localScale = Vector3.one * BackOut(Mathf.Clamp01(t)); yield return null; }
            dot.localScale = Vector3.one;
            if (i % 4 == 0) PlayChime("chime_" + (1 + (i / 4) % 3));
        }
        // sparkles over the sea and a fanfare
        PlayChime("chime_fin3"); Haptics.Tap();
        var sparks = new System.Collections.Generic.List<(RectTransform rt, Vector2 v)>();
        var centre = dots.Count > 0 ? dots[dots.Count / 2].anchoredPosition : Vector2.zero;
        for (var i = 0; i < 26; i++)
        {
            var sp = NewImage("Spark", canvasRect, starSprite); sp.raycastTarget = false; var a = i / 26f * Mathf.PI * 2f;
            Place(sp.rectTransform, centre, new Vector2(40f, 40f)); sparks.Add((sp.rectTransform, new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Random.Range(380f, 760f)));
        }
        if (truck != null) StartCoroutine(PopTruck(truck));
        for (var t = 0f; t < 1.1f; t += Time.deltaTime)
        {
            var k = t / 1.1f;
            foreach (var s in sparks) if (s.rt != null) { s.rt.anchoredPosition = centre + s.v * (1f - (1f - k) * (1f - k)); s.rt.localScale = Vector3.one * (1f - 0.6f * k); s.rt.localRotation = Quaternion.Euler(0f, 0f, 300f * k); s.rt.GetComponent<Image>().color = new Color(1f, 0.95f, 0.7f, 1f - Mathf.Clamp01((k - 0.5f) / 0.5f)); }
            yield return null;
        }
        foreach (var s in sparks) if (s.rt != null) Destroy(s.rt.gameObject);
        if (SessionManager.Instance != null) SessionManager.Instance.MarkChapter2MapSeen();
        yield return new WaitForSeconds(0.2f);
        ceremonyRunning = false;
    }

    private System.Collections.IEnumerator PopTruck(RectTransform truck)
    {
        var s0 = Vector3.one;
        for (var t = 0f; t < 1f; t += Time.deltaTime / 0.4f) { if (truck == null) yield break; truck.localScale = s0 * BackOut(Mathf.Clamp01(t)); yield return null; }
        if (truck != null) truck.localScale = s0;
    }

    // ---- day 9 by itself (owner, 24 November 2026) ----
    /// After the truck (and the bonus days' show): day 9's star on a gift card when day 9 is reached; chapter 2's opening
    /// (the truck along the dotted line, the arrow) when day 9 is done. Then the day card opens as on any day.
    private System.Collections.IEnumerator Day9Moments()
    {
        while (truckDriving || ceremonyRunning) yield return null;
        yield return new WaitForSeconds(0.3f);
        if (pendingDay9Gift) { yield return StarGiftCard(); pendingDay9Gift = false; }
        if (pendingStar2) { yield return StarGiftCard(true); pendingStar2 = false; }
        if (pendingChapter2 && page == 0) { yield return Chapter2Ceremony(); }
        pendingChapter2 = false;
    }

    private System.Collections.IEnumerator StarDayGift(int day)
    {
        yield return StarGiftCard(false, day);
        ShowStarCount();
        if (popup == null && !leaving) OpenDay(day);
    }
    /// The stars pill shows the count again (after a gift star).
    private void ShowStarCount() { if (starsAmount != null && SessionManager.Instance != null) starsAmount.text = SessionManager.Instance.StarsAvailable.ToString(); }
    private TMPro.TextMeshProUGUI starsAmount;
    private System.Collections.IEnumerator StarGiftCard(bool chapter2 = false, int starDay = -1)
    {
        ceremonyRunning = true;
        var card = new GameObject("StarGift", typeof(RectTransform)); card.transform.SetParent(canvasRect, false);
        var cr = (RectTransform)card.transform; cr.anchorMin = Vector2.zero; cr.anchorMax = Vector2.one; cr.offsetMin = cr.offsetMax = Vector2.zero;
        var dim = NewImage("Dim", cr, null); dim.color = new Color(0f, 0f, 0f, 0f); Stretch(dim.rectTransform);
        // Layout (owner, 25 November 2026): no message on the card, the star says it (it flies up into the player's stars after
        // Let's go). Title, a big star, Let's go. (The old message line had lost its Place() behind a comment and wrapped over the star.)
        var panel = NewImage("Panel", cr, Load("day_paper")); panel.preserveAspect = false; Place(panel.rectTransform, Vector2.zero, new Vector2(780f, 820f));
        var ink = new Color(0.36f, 0.20f, 0.09f);
        var title = NewText("Title", panel.rectTransform, "A GIFT FOR YOU!", 78f, ink);
        Place(title.rectTransform, new Vector2(0f, 262f), new Vector2(700f, 120f));
        title.alignment = TextAlignmentOptions.Center;
        var star = NewImage("Star", panel.rectTransform, starSprite);
        Place(star.rectTransform, new Vector2(0f, 22f), new Vector2(300f, 300f));
        star.transform.localScale = Vector3.zero;
        var go = NewImage("LetsGo", panel.rectTransform, Resources.Load<Sprite>("UI/cookie_letsgo"));
        Place(go.rectTransform, new Vector2(0f, -244f), new Vector2(340f, 122f));   // clear of the paper's inner line, as on the other cards (it was 15 from it)
        go.transform.localScale = Vector3.zero;
        var pressed = false; go.gameObject.AddComponent<Button>().onClick.AddListener(() => pressed = true);
        panel.transform.localScale = Vector3.one * 0.6f;
        for (var t = 0f; t < 1f; t += Time.deltaTime / 0.28f) { var k = Mathf.Clamp01(t); dim.color = new Color(0f, 0f, 0f, 0.55f * k); panel.transform.localScale = Vector3.one * Mathf.LerpUnclamped(0.6f, 1f, BackOut(k)); yield return null; }
        PlayChime("chime_fin2"); Haptics.Tap();
        for (var t = 0f; t < 1f; t += Time.deltaTime / 0.45f) { var k = Mathf.Clamp01(t); star.transform.localScale = Vector3.one * BackOut(k); star.transform.localRotation = Quaternion.Euler(0f, 0f, -90f * (1f - k)); yield return null; }
        for (var t = 0f; t < 1f; t += Time.deltaTime / 0.25f) { go.transform.localScale = Vector3.one * BackOut(Mathf.Clamp01(t)); yield return null; }
        var w = 0f; var auto = GiftAutoSeconds > 0f ? GiftAutoSeconds : float.MaxValue;
        while (!pressed && w < auto) { w += Time.deltaTime; star.transform.localScale = Vector3.one * (1f + 0.06f * Mathf.Sin(w * 4f)); yield return null; }
        if (SessionManager.Instance != null) { if (starDay >= 0) SessionManager.Instance.GiveStarDayStar(starDay); else if (chapter2) SessionManager.Instance.GiveChapter2Star(); else SessionManager.Instance.GiveDay9Star(); }
        // the paper goes; the star flies up and away (into the player's stars)
        var group = panel.gameObject.AddComponent<CanvasGroup>();
        star.transform.SetParent(cr, true); var from = star.rectTransform.anchoredPosition; var to = new Vector2(0f, canvasRect.rect.height * 0.5f - 200f);
        PlayChime("chime_3");
        for (var t = 0f; t < 1f; t += Time.deltaTime / 0.7f)
        {
            var k = Mathf.Clamp01(t); group.alpha = 1f - Mathf.Clamp01(k / 0.3f); dim.color = new Color(0f, 0f, 0f, 0.55f * (1f - k));
            star.rectTransform.anchoredPosition = Vector2.Lerp(from, to, k * k); star.transform.localScale = Vector3.one * Mathf.Lerp(1f, 0.4f, k);
            star.transform.localRotation = Quaternion.Euler(0f, 0f, 360f * k); star.color = new Color(1f, 1f, 1f, 1f - Mathf.Clamp01((k - 0.7f) / 0.3f)); yield return null;
        }
        Destroy(card);
        if (day9Rect != null) { var bounce = day9Rect.GetComponent<MapTodayBounce>(); if (bounce != null) { bounce.enabled = false; Destroy(bounce); day9Rect.anchoredPosition = P(StarsOf(0)[SpecialDay]); day9Rect.localScale = Vector3.one; } }   // not left mid-hop (review)
        ceremonyRunning = false;
    }
    public static float GiftAutoSeconds;   // recordings: Let's go by itself after this many seconds (0 = waits for the tap)
    private static float BackOut(float k) { const float c = 1.7f; k -= 1f; return 1f + (c + 1f) * k * k * k + c * k * k; }

    // ---- bonus days (owner, 24 November 2026) ----
    private const int BonusDays = Chapter.BonusDays;
    /// The last three days of the day's chapter
    public static bool IsBonusDay(int day) { var c = Chapter.Of(day); return Chapter.DayInChapter(day) > Mathf.Min(Chapter.DaysIn(c), StarsOf(c - 1).Length) - Chapter.BonusDaysIn(c); }
    private readonly System.Collections.Generic.List<RectTransform> bonusLines = new System.Collections.Generic.List<RectTransform>();
    private readonly System.Collections.Generic.List<RectTransform> bonusDots = new System.Collections.Generic.List<RectTransform>();
    private RectTransform bonusDay;   // the day before them: it announces them

    /// After the truck has arrived: the day before the bonus days flares (a burst of light and sparkles, a "BONUS DAYS!"
    /// banner), then the road grows out day by day and each bonus day pops in with a chime.
    private System.Collections.IEnumerator RevealBonus(int chapter)
    {
        while (truckDriving || (SceneTransitionManager.Instance != null && SceneTransitionManager.Instance.IsTransitioning())) yield return null;   // the map fully in view first
        yield return new WaitForSeconds(0.35f);
        var sm = SessionManager.Instance; if (sm != null) sm.MarkBonusShown(chapter);
        var at = bonusDay != null ? bonusDay.anchoredPosition : Vector2.zero;
        PlayChime("chime_fin2");
        // the day flares: a big warm light swelling and fading, the day itself swelling once
        var flare = NewImage("BonusFlare", canvasRect, GlowSprite()); flare.raycastTarget = false; flare.color = new Color(1f, 0.88f, 0.5f, 0f);
        Place(flare.rectTransform, at, new Vector2(520f, 520f)); flare.transform.SetSiblingIndex(1);
        var sparks = new System.Collections.Generic.List<(RectTransform rt, Vector2 v)>();
        for (var i = 0; i < 14; i++)
        {
            var sp = NewImage("Spark", canvasRect, starSprite); sp.raycastTarget = false;
            var a = i / 14f * Mathf.PI * 2f + Random.Range(-0.2f, 0.2f);
            Place(sp.rectTransform, at, new Vector2(34f, 34f)); sparks.Add((sp.rectTransform, new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Random.Range(320f, 520f)));
        }
        for (var t = 0f; t < 0.9f; t += Time.deltaTime)
        {
            var k = t / 0.9f;
            flare.color = new Color(1f, 0.88f, 0.5f, 0.95f * Mathf.Sin(k * Mathf.PI)); flare.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.4f, 1.3f, k);
            if (bonusDay != null) bonusDay.localScale = Vector3.one * (1f + 0.25f * Mathf.Sin(Mathf.Clamp01(k * 1.6f) * Mathf.PI));
            foreach (var s in sparks) if (s.rt != null)
            {
                s.rt.anchoredPosition = at + s.v * (1f - (1f - k) * (1f - k)) * 0.6f; s.rt.localScale = Vector3.one * (1f - k * 0.7f);
                s.rt.localRotation = Quaternion.Euler(0f, 0f, 300f * k); s.rt.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f - Mathf.Clamp01((k - 0.5f) / 0.5f));
            }
            yield return null;
        }
        foreach (var s in sparks) if (s.rt != null) Destroy(s.rt.gameObject);
        Destroy(flare.gameObject); if (bonusDay != null) bonusDay.localScale = Vector3.one;
        // the banner, above the day
        var banner = NewImage("BonusBanner", canvasRect, Load("pill")); banner.raycastTarget = false; banner.preserveAspect = false;
        Place(banner.rectTransform, at + new Vector2(at.x > 0f ? -120f : 120f, 150f), new Vector2(430f, 110f));
        var word = NewText("Word", banner.rectTransform, "BONUS DAYS!", 54f, new Color(0.43f, 0.24f, 0.08f)); Stretch(word.rectTransform); word.alignment = TextAlignmentOptions.Center;
        for (var t = 0f; t < 0.35f; t += Time.deltaTime) { var k = t / 0.35f; banner.rectTransform.localScale = Vector3.one * (k < 0.7f ? Mathf.SmoothStep(0f, 1.15f, k / 0.7f) : Mathf.Lerp(1.15f, 1f, (k - 0.7f) / 0.3f)); yield return null; }
        banner.rectTransform.localScale = Vector3.one;
        // the road grows out and each bonus day pops in
        for (var d = 0; d < bonusDots.Count; d++)
        {
            if (d < bonusLines.Count && bonusLines[d] != null)
            {
                var line = bonusLines[d]; var end = line.anchoredPosition; var len = line.sizeDelta.x;
                var dir = new Vector2(Mathf.Cos(line.localEulerAngles.z * Mathf.Deg2Rad), Mathf.Sin(line.localEulerAngles.z * Mathf.Deg2Rad));
                var start = end - dir * len / 2f;
                for (var t = 0f; t < 0.32f; t += Time.deltaTime)
                {
                    var k = Mathf.SmoothStep(0f, 1f, t / 0.32f); line.localScale = new Vector3(k, 1f, 1f); line.anchoredPosition = start + dir * len * k / 2f; yield return null;
                }
                line.localScale = Vector3.one; line.anchoredPosition = end;
            }
            var dot = bonusDots[d]; if (dot == null) continue;
            PlayChime("chime_" + (d + 1));
            for (var t = 0f; t < 0.34f; t += Time.deltaTime)
            {
                var k = t / 0.34f; dot.localScale = Vector3.one * (k < 0.6f ? Mathf.SmoothStep(0f, 1.3f, k / 0.6f) : Mathf.Lerp(1.3f, 1f, (k - 0.6f) / 0.4f));
                dot.localRotation = Quaternion.Euler(0f, 0f, -25f * (1f - k)); yield return null;
            }
            dot.localScale = Vector3.one; dot.localRotation = Quaternion.identity;
            yield return new WaitForSeconds(0.12f);
        }
        // a line more than days: the one that closes the shape (chapter 3)
        for (var d = bonusDots.Count; d < bonusLines.Count; d++)
        {
            for (var t = 0f; t < 0.32f && bonusLines[d] != null; t += Time.deltaTime) { bonusLines[d].localScale = new Vector3(Mathf.SmoothStep(0f, 1f, t / 0.32f), 1f, 1f); yield return null; }
            if (bonusLines[d] != null) bonusLines[d].localScale = Vector3.one;
        }
        yield return new WaitForSeconds(0.9f);
        for (var t = 0f; t < 0.3f && banner != null; t += Time.deltaTime) { banner.rectTransform.localScale = Vector3.one * (1f - t / 0.3f); yield return null; }
        if (banner != null) Destroy(banner.gameObject);
        ceremonyRunning = false;
    }

    private static void PlayChime(string name)
    {
        StarCelebration.LastSound = name; StarCelebration.LastSoundAt = Time.time; StarCelebration.SoundCount++;   // for the preview recordings
        var clip = Resources.Load<AudioClip>("Audio/Stars/" + name);
        if (clip != null && clip.loadState != AudioDataLoadState.Loaded) clip.LoadAudioData();   // not preloaded: loaded now, before it plays
        // the fanfare is 5 dB louder than the other chimes (made so while the map had no listener and it "was not heard")
        if (clip != null && AudioManager.Instance != null) AudioManager.Instance.PlaySFX(clip, name == "unlock_fanfare" ? 0.7f : 1f);
    }

    // ---- day popup on the pause board ----

    private void OpenDay(int day)
    {
        if (popup != null || leaving) return;
        // a star day gives one star the first time it is opened (owner, 27 December 2026: "we give one star on each of
        // these two days when these days are clicked on for the first time"), on the gift card; then its card as on any day
        if (SessionManager.Instance != null && SessionManager.Instance.StarDayGiftDue(day)) { if (!ceremonyRunning) StartCoroutine(StarDayGift(day)); return; }
        popup = new GameObject("DayPopup", typeof(RectTransform));
        var root = popup.GetComponent<RectTransform>();
        root.SetParent(canvasRect, false);
        Stretch(root);

        var dim = NewImage("Dim", root, null);
        dim.color = new Color(0.08f, 0.06f, 0.12f, 0.6f);
        Stretch(dim.rectTransform); // swallows taps on the map

        // The day card: paper since 19 November 2026 (owner: "for panels, i want to use papers"; "use C for day card":
        // the cream doily card, Store/ui/paper_panels_2026-11-19/daycard_C.png, square, with the day, the stars and the buttons
        // spread evenly down it). Without that picture: the wood board, as before.
        var paper = Resources.Load<Sprite>("Map/day_paper");
        var board = NewImage("Board", root, paper != null ? paper : boardSprite);
        if (paper != null) Place(board.rectTransform, new Vector2(0f, 40f), new Vector2(740f, 740f * paper.rect.height / paper.rect.width));   // square (owner, 19 November)
        else Place(board.rectTransform, new Vector2(0f, 40f), new Vector2(660f, 878f)); // board.png's own shape (433 x 576)
        board.raycastTarget = false;
        var up = paper != null ? 70f : 0f;   // on the square card: the day at 180, the stars at 345, the buttons at 545 of its 740

        var title = NewText("DayTitle", board.rectTransform, "Day " + Chapter.DayInChapter(day), 110f, paper != null ? new Color(0.36f, 0.20f, 0.10f) : new Color(1f, 0.965f, 0.886f));
        if (paper == null) { title.outlineWidth = 0.3f; title.outlineColor = new Color32(110, 60, 20, 255); }
        title.rectTransform.anchorMin = title.rectTransform.anchorMax = new Vector2(0.5f, 1f);
        // a bonus day says so under its number (owner, 29 November 2026: "For Bonus day show text "Bonus day!" on day start panel")
        var bonus = IsBonusDay(day);
        title.rectTransform.anchoredPosition = new Vector2(0f, -250f + up + (bonus ? 28f : 0f));
        title.rectTransform.sizeDelta = new Vector2(560f, 140f);
        if (bonus)
        {
            var tag = NewText("BonusDay", board.rectTransform, "Bonus day!", 50f, new Color(0.83f, 0.52f, 0.08f));
            tag.rectTransform.anchorMin = tag.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            tag.rectTransform.anchoredPosition = new Vector2(0f, -322f + up); tag.rectTransform.sizeDelta = new Vector2(560f, 64f);
            tag.alignment = TextAlignmentOptions.Center; tag.raycastTarget = false;
        }

        var stars = SessionManager.Instance != null ? SessionManager.Instance.GetLevelStars(day) : 0;
        for (var k = 0; k < 3; k++)
        {
            var st = NewImage("Star", board.rectTransform, k < stars ? starSprite : darkStarSprite);
            st.rectTransform.anchorMin = st.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            st.rectTransform.anchoredPosition = new Vector2(-130f + k * 130f, -410f + up + (paper != null ? -5f : 0f) + (k == 1 ? 18f : 0f));
            st.rectTransform.sizeDelta = new Vector2(110f, 110f);
            st.raycastTarget = false;
        }

        MakeButton(board.rectTransform, Load("btn_play"), new Vector2(-150f, -640f + up + (paper != null ? 25f : 0f)), () => PlayDay(day));
        MakeButton(board.rectTransform, Load("btn_cancel"), new Vector2(150f, -640f + up + (paper != null ? 25f : 0f)), CloseDay);
    }

    private static Sprite glowSprite;
    /// A soft round glow, made once at runtime (like DayNightTint's stars)
    private static Sprite GlowSprite()
    {
        if (glowSprite != null) return glowSprite;
        const int n = 64;
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
        var px = new Color[n * n];
        for (var y = 0; y < n; y++)
        for (var x = 0; x < n; x++)
        {
            var dx = (x + 0.5f - n / 2f) / (n / 2f); var dy = (y + 0.5f - n / 2f) / (n / 2f);
            var a = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
            px[y * n + x] = new Color(1f, 1f, 1f, a * a * a);
        }
        tex.SetPixels(px); tex.Apply();
        glowSprite = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
        return glowSprite;
    }

    private void MakeButton(RectTransform parent, Sprite sprite, Vector2 pos, UnityEngine.Events.UnityAction onClick)
    {
        var img = NewImage(sprite != null ? sprite.name : "Button", parent, sprite);
        img.rectTransform.anchorMin = img.rectTransform.anchorMax = new Vector2(0.5f, 1f);
        img.rectTransform.anchoredPosition = pos;
        img.rectTransform.sizeDelta = sprite != null ? new Vector2(sprite.rect.width, sprite.rect.height) * 0.9f : new Vector2(250f, 110f);
        var b = img.gameObject.AddComponent<Button>();
        b.onClick.AddListener(onClick);
    }

    private void CloseDay()
    {
        if (popup != null) Destroy(popup);
        popup = null;
    }

    // day index of the first day that starts with an ad: day 2, then one at every day start (owner, 18 December 2026:
    // "we used to show ads every day right after day 1 ... if no impact, let's add it back": the data showed the ad
    // days did not change how far players go). Was day 4 since 7 December, day 6 since 29 November, day 3 since 24 November.
    // The first day after opening the app still has none, and ads stay at least 45 s apart (InterstitialAdService).
    // (FirstAdDay, the first day with an ad, was 1 until 23 December 2026, when the between-days ad was switched off.)
    /// Since 24 December 2026 the between-days ad is back, every third day (owner: "Let's still have between level ads
    /// because we have the remove ads shop item, but I don't want it to be too frequent ... every three levels, like
    /// after level three, level six, level nine"): a new day starts with the ad when three, six, nine (chapter 3: twelve)
    /// days of its chapter lie before it, so before days 4, 7, 10 and 13. A chapter's first day has none.
    public const int AdEveryDays = 3;
    public static bool AdDueBefore(int day) { var before = Chapter.DayInChapter(day) - 1; return before > 0 && before % AdEveryDays == 0; }

    private void PlayDay(int day)
    {
        if (leaving) return;
        leaving = true;
        var sm = SessionManager.Instance;
        if (sm != null) sm.SetCurrentLevel(day);
        if (AudioManager.Instance != null) AudioManager.Instance.StopMusic();

        if (CameFromDay)
        {
            // After a finished day: the ad, then the Shop; the Shop's Next starts the chosen day
            CameFromDay = false;
            var ch = Chapter.Of(day); var again = sm != null && day - Chapter.FirstDay(ch) < sm.DaysDoneIn(ch);   // a day already done, picked right after a day: no ad here, as since 23 December 2026
            if (((InterstitialAdService.NewDayAdsOn && !again && AdDueBefore(day)) || Chapter.IsStarDay(day)) && InterstitialAdService.Instance != null)   /* a star day always has its ad (27 December 2026) */ InterstitialAdService.Instance.ShowAfterLevelThen(() => SceneTransitionManager.Instance.TransitionToScene("Shop"), "afterDay", day, always: Chapter.IsStarDay(day));
            else { InterstitialAdService.LogSkipped("afterDay", day, !InterstitialAdService.NewDayAdsOn ? "betweenOff" : "notDue"); SceneTransitionManager.Instance.TransitionToScene("Shop"); }   // not every day: every third (24 December 2026)
        }
        else
        {
            // the between-days ad plays here, right after Play, then the day (owner, 24 November 2026: "show the ad after
            // player start on a new day, right after they click the start button on the start day panel"; every day).
            // Its own pacing still applies: Remove Ads, TestFlight, at least 45 s between ads, only when one is loaded.
            System.Action toDay = () => SceneTransitionManager.Instance.TransitionToScene("GameSceneOne");
            // a new day: every third one (AdDueBefore); a replay of a day already
            // played shows it on any day (owner, 3 December 2026: "every replay show a intermediate ad (same one for between days)")
            var chapter = Chapter.Of(day); var replay = sm != null && day - Chapter.FirstDay(chapter) < sm.DaysDoneIn(chapter);
            // 23 December 2026 (owner: "no between level ads but we will have ads on replay everytime"): a new day starts
            // with no ad (InterstitialAdService.NewDayAdsOn); a replay has one every time
            var newDayAd = InterstitialAdService.NewDayAdsOn && !replay && AdDueBefore(day);   // every third day (24 December 2026; every day from FirstAdDay before 23 December)
            // a star day always has its ad (owner, 27 December 2026: "for bonus day we alwyas show ads before these two days")
            if (Chapter.IsStarDay(day)) newDayAd = true;
            if (InterstitialAdService.Instance != null && (newDayAd || replay)) InterstitialAdService.Instance.ShowAfterLevelThen(toDay, "dayStart", day, replay, Chapter.IsStarDay(day));   // always: also as the first day after opening the app (review, 28 December 2026)
            else { InterstitialAdService.LogSkipped("dayStart", day, InterstitialAdService.NewDayAdsOn ? "notDue" : "betweenOff"); toDay(); }   // logged too, so every day start has its ad chance in the data
        }
    }

    private void GoHome()
    {
        if (leaving || truckDriving) return;   // not under the truck's drive or a new chapter's first ad
        leaving = true;
        CameFromDay = false;
        SceneTransitionManager.Instance.TransitionToScene("MainMenu");
    }

    // ---- helpers ----

    private static Image NewImage(string name, RectTransform parent, Sprite sprite)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = sprite != null;
        return img;
    }

    private TextMeshProUGUI NewText(string name, RectTransform parent, string text, float size, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var t = go.GetComponent<TextMeshProUGUI>();
        if (font != null) t.font = font;
        t.text = text;
        t.fontSize = size;
        t.color = color;
        t.alignment = TextAlignmentOptions.Capline;
        t.enableWordWrapping = false;
        t.raycastTarget = false;
        return t;
    }

    private static void Place(RectTransform rt, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
    }
}

/// Today's circle on the map bounces: a little hop every 1.4 s with a squash on landing (owner, 13 October).
/// The number inside is a child, so it bounces along.
public class MapTodayBounce : MonoBehaviour
{
    private RectTransform rt; private Vector2 rest; private float t;
    private void Awake() { rt = GetComponent<RectTransform>(); rest = rt.anchoredPosition; }
    private void Update()
    {
        if (rt == null) return;
        t += Time.unscaledDeltaTime;
        var phase = Mathf.Repeat(t, 1.4f);
        var hop = phase < 0.5f ? Mathf.Sin(phase / 0.5f * Mathf.PI) : 0f;         // up and down in half a second, then rest
        rt.anchoredPosition = rest + new Vector2(0f, 26f * hop);
        var squash = phase >= 0.5f && phase < 0.62f ? 1f - 0.12f * Mathf.Sin((phase - 0.5f) / 0.12f * Mathf.PI) : 1f;
        rt.localScale = new Vector3(2f - squash, squash, 1f);                      // wider as it lands, back to round
    }
}

/// Slow pulse of a three-star day's glow on the map (alpha 0.55 to 0.95, about once a second)
public class MapGlowPulse : MonoBehaviour
{
    private Image img; private float t;
    private void Awake() { img = GetComponent<Image>(); t = Random.value * 6f; }
    private void Update()
    {
        if (img == null) return;
        t += Time.unscaledDeltaTime;
        var c = img.color; c.a = 0.75f + 0.2f * Mathf.Sin(t * 5f); img.color = c;
        transform.localScale = Vector3.one * (1f + 0.04f * Mathf.Sin(t * 5f));
    }
}

/// A place on the game map that wants a tap (today's chapter, a chapter that can be unlocked): a slow breath.
public class MapPlacePulse : MonoBehaviour
{
    private float t;
    private void Update() { t += Time.unscaledDeltaTime; transform.localScale = Vector3.one * (1f + 0.035f * Mathf.Sin(t * 3f)); }
}

/// A layer of the game map's clouds, sliding a little to and fro (the clock runs while the game is paused too).
public class MapCloudDrift : MonoBehaviour
{
    public float amount = 16f, seconds = 13f;
    private RectTransform rt; private Vector2 home;
    private void Awake() { rt = (RectTransform)transform; home = rt.anchoredPosition; }
    private void Update() { rt.anchoredPosition = home + new Vector2(Mathf.Sin(Time.unscaledTime * 2f * Mathf.PI / Mathf.Max(1f, seconds)) * amount, 0f); }
}

/// Two fingers on the game map zoom the country in and out around the point between them; in the editor the mouse
/// wheel does the same. While two fingers are down the map's own dragging is off.
public class MapPinch : MonoBehaviour
{
    public const float Most = 1.7f;
    /// A pinch has just ended: the fingers' lifting must not count as a tap on a place.
    public static bool JustPinched => Time.unscaledTime - lastPinch < 0.25f;
    private static float lastPinch = -10f;
    private ScrollRect scroll; private RectTransform content, viewRt; private Vector2 view; private float least; private System.Action<float> keep;
    private bool pinching; private float startGap, startZoom;

    public void Set(ScrollRect scroll, RectTransform content, RectTransform viewRt, Vector2 view, float least, System.Action<float> keep)
    {
        this.scroll = scroll; this.content = content; this.viewRt = viewRt; this.view = view; this.least = least; this.keep = keep;
    }

    private void Update()
    {
        if (content == null) return;
        if (Input.touchCount >= 2)
        {
            Vector2 a = Input.GetTouch(0).position, b = Input.GetTouch(1).position; var gap = Mathf.Max(1f, Vector2.Distance(a, b));
            if (!pinching) { pinching = true; startGap = gap; startZoom = content.localScale.x; if (scroll != null) { scroll.StopMovement(); scroll.enabled = false; } }
            ZoomTo(startZoom * gap / startGap, (a + b) * 0.5f); lastPinch = Time.unscaledTime;
        }
        else if (pinching) { pinching = false; lastPinch = Time.unscaledTime; if (scroll != null) scroll.enabled = true; }
        else if (Application.isEditor && Mathf.Abs(Input.mouseScrollDelta.y) > 0.01f) ZoomTo(content.localScale.x * (1f + 0.08f * Input.mouseScrollDelta.y), Input.mousePosition);
    }

    /// Sets the zoom, keeping the country's point under this screen point where it is; the country never leaves the screen's edges.
    public void ZoomTo(float zoom, Vector2 screenPoint)
    {
        zoom = Mathf.Clamp(zoom, least, Most); var old = content.localScale.x;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(viewRt, screenPoint, null, out var at)) at = Vector2.zero;
        var pos = at - zoom * (at - content.anchoredPosition) / Mathf.Max(0.0001f, old);
        var max = (content.sizeDelta * zoom - view) * 0.5f; max = new Vector2(Mathf.Max(0f, max.x), Mathf.Max(0f, max.y));
        content.localScale = Vector3.one * zoom; content.anchoredPosition = new Vector2(Mathf.Clamp(pos.x, -max.x, max.x), Mathf.Clamp(pos.y, -max.y, max.y));
        if (scroll != null) scroll.velocity = Vector2.zero;
        keep?.Invoke(zoom);
    }
}
