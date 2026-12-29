using UnityEngine;

/// <summary>
/// Chapters and their days (chapter 2, the beach, is on since 18 October 2026; plan in Docs/history/chapter2-plan_2026-10-14.md).
/// Both chapters have 10 days since 18 December 2026 (7 main + 3 bonus; 12 and 16 before),
/// and the days are per chapter here and every chapter sum goes through FirstDay / DaysIn / TotalDays.
/// No save field: the chapter comes from the day index and levelsCompleted the save already has.
/// Art() returns null in chapter 1 so the scenes keep their own art.
/// </summary>
public static class Chapter
{
    /// Days per chapter, chapter 1 first: 7 main days and 3 bonus days each (owner, 18 December 2026: "change chapter 1
    /// from 10 + 3 days to 7+3 days ... change chapter 2 to 7+3 days as well"; they were 12 and 16, with 9 and 13 main days).
    /// Chapter 3 (the winter cabin) has its ten days here since 21 December 2026 (owner: "build it"); it is played only
    /// where Count is 3 (test builds), and Of() never names a chapter past Count, so the store game counts as before.
    /// Twelve days each since 21 December 2026, 10 main days and 2 bonus days (owner: "let's make each cahpter longer,
    /// chapter 1 and 2 to be 10 days by default and each has 2 bonus days"); chapter 3 the same. A save of the ten-day
    /// chapters keeps its days in place (SessionManager.MigrateToTwelveDays).
    /// Chapter 3 has fifteen days since 23 December 2026, 12 main days and 3 bonus days (owner: "i want to make chapter 3
    /// longer than previous ones, maybe around 15 days total, 3 of them are bonus days"). It is the last chapter, so no
    /// day index of a save moves.
    /// Twenty days each since 27 December 2026: 18 days and 2 star days, days 19 and 20 (owner: "i kind of want to make
    /// each chapter 20 days. day 19 and day 20 is bonus day, for bonus day we alwyas show ads before these two days and we
    /// give one star on each of these two days when these days are clicked on for the first time, so we would draw the
    /// map with these two days showing as star instead of red dots"). A day keeps its place in its chapter, so a save of
    /// the chapters of 12, 12 and 15 days keeps its days, stars and pay (SessionManager.MigrateToTwentyDays). How the days
    /// were set and every round of the balance: Docs/balance-20-days.md.
    public static readonly int[] DaysPerChapter = { 20, 20, 20 };
    /// The chapters of 21 to 27 December 2026 (the store game 2026.12.23 to 2026.12.25): what such a save counts in.
    public static readonly int[] TwelveDays = { 12, 12, 15 };
    /// The lengths the sums below count in: the chapters above, or (only while SessionManager moves an older save, whose
    /// older migrations were written for them) the chapters of 12, 12 and 15 days.
    private static int[] lengths = DaysPerChapter;
    public static void CountInTwelveDays(bool on) { lengths = on ? TwelveDays : DaysPerChapter; }
    /// The chapters of 18 to 21 December 2026: 7 main days and 3 bonus days, 10 each (the migrations count in them).
    public const int MidDays = 10, MidBonus = 3, MidMain = MidDays - MidBonus;
    /// The chapters' lengths before 18 December 2026: what an older save's day indexes count in (SessionManager's migration).
    public static readonly int[] OldDaysPerChapter = { 12, 16, 10 };   // chapter 3 never had other days
    /// Bonus days at a chapter's end (the map hides them until the last main day is reached).
    public const int BonusDays = 2;
    /// A chapter's bonus days: its two star days, in every chapter since 27 December 2026 (chapter 3 had three bonus
    /// days of its fifteen); in the older chapters of 12, 12 and 15 days as they were.
    public static int BonusDaysIn(int chapter) => lengths == TwelveDays && chapter == 3 ? 3 : BonusDays;
    /// A star day: one of the chapter's last two days (19 and 20). An ad always plays before it, its first opening on
    /// the map gives one star, and the map draws it as a star.
    public static bool IsStarDay(int dayIndex) { var c = Of(dayIndex); return DayInChapter(dayIndex) > DaysIn(c) - BonusDaysIn(c); }
    public static int MainDaysIn(int chapter) => DaysIn(chapter) - BonusDaysIn(chapter);
    /// The scene's LevelManager.allLevels still holds the 28 old days (Level1-12, then Level17-32). A day plays the old
    /// day at this place in that list: chapter 1 keeps days 1-7 and takes the three hardest (old 10-12) as its bonus
    /// days; chapter 2 keeps its first ten (they differ only on day 1).
    /// Since 21 December 2026 (twelve days a chapter) chapter 1 plays the old Level1-12 in order and chapter 2 the first
    /// twelve of its sixteen (Level17-28): a day is its own place in the list.
    /// Since 27 December 2026 (twenty days a chapter): chapter 1's days 13 to 20 play the old Level12 and chapter 2's days
    /// 17 to 20 its sixteenth (Level32); days 12 to 20 of a chapter have the same clock, pace and patience, and what makes
    /// a later day harder is in DayPlan (the sizes of the orders) and StarRule.DayMoney (the tips asked).
    private const int Slots1 = 12, Slots2 = 16;
    public static int LevelSlotOf(int dayIndex)
    {
        var c = Of(dayIndex); var d = DayInChapter(dayIndex) - 1;
        return c <= 1 ? Mathf.Min(d, Slots1 - 1) : c == 2 ? Slots1 + Mathf.Min(d, Slots2 - 1) : Slots1 + 11;   // chapter 3 has no table day: its days read chapter 2's twelfth, as before
    }
    /// The share of an order's money a chapter pays (owner, 18 December 2026: "let's make chapter 2 earns less then":
    /// its days are longer and busier, and paid about twice what is left to buy). Set from the robot play test of
    /// 18 December (slower player): at 0.55 a chapter 2 day still paid more than a chapter 1 day ($ 691 against $ 575)
    /// and the whole shop was bought by chapter 2's day 7 with $ 2,887 over; 0.40 gives about $ 500 a day.
    public static readonly float[] PayFactors = { 1f, 0.40f };
    public static float PayFactor(int chapter) => Pay.TipsOnly ? 1f : PayFactors[Mathf.Clamp(chapter - 1, 0, PayFactors.Length - 1)];   // no factor with tips and a day's pay (20 December 2026)
    public static int Count = 3;                   // chapter 3 is on since 21 December 2026 (the owner: the Christmas release with chapter 3); a field so a recipe can still flip it
    /// Test builds (TestFlight and development builds, never the store's) run with chapter 3 on (21 December 2026).
    public static bool TestBuild => !StoreBuild && !Application.isEditor && (Debug.isDebugBuild || AdsInitializer.IsTestFlightBuild());
    /// Set to true for the build that goes to the store (and back to false after it): Apple's reviewer runs the store
    /// build with a sandbox receipt, which reads as a TestFlight build, so without this they would get the testers'
    /// extras: 100 stars, $ 1000, the map's SHOP and COOKIES buttons, the "Skip tutorial (test)" button, the served
    /// count line (bug scan, 23 December 2026). The ads' test mode, the interstitial skip and the analytics environment
    /// stay on the receipt check: they keep reviewer and tester runs out of the real numbers.
    public static readonly bool StoreBuild = true;    // true only in the commit a store build is made from (2026.12.23 (11) was the first)
    /// The testers' on-screen extras outside Chapter.TestBuild (the skip button, the count line).
    public static bool TestExtras => !StoreBuild && (Application.isEditor || AdsInitializer.IsTestFlightBuild());
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void TestChapters() { if (TestBuild) Count = Mathf.Max(Count, 3); }

    /// Days in a chapter (1-based).
    public static int DaysIn(int chapter) => lengths[Mathf.Clamp(chapter - 1, 0, lengths.Length - 1)];

    /// The day index (0-based) of a chapter's first day.
    public static int FirstDay(int chapter)
    {
        var first = 0;
        for (var c = 1; c < chapter && c - 1 < lengths.Length; c++) first += lengths[c - 1];
        return first;
    }

    /// Every day of every chapter that is on.
    public static int TotalDays
    {
        get { var n = 0; for (var c = 1; c <= Count; c++) n += DaysIn(c); return n; }
    }

    /// Chapter (1-based) of a day index (0-based); past the last chapter it stays the last.
    public static int Of(int dayIndex)
    {
        var d = Mathf.Max(0, dayIndex);
        var last = Mathf.Clamp(Count, 1, DaysPerChapter.Length);   // a chapter that is not on yet holds no day
        for (var c = 1; c <= last; c++) { d -= DaysIn(c); if (d < 0) return c; }
        return last;
    }

    /// The day's number inside its own chapter, from 1: what the player sees (owner, 23 November 2026: "we will have more
    /// chapters, i don't want to keep counting days ... reset this every chapter, so day 1 of chapter 2 shows day 1 in
    /// day modals. but in our storage, we can store however is the best way"). The save, the stars list and the
    /// analytics keep the one running day index (chapter 2's first day is index 10; it was 12 before 18 December 2026); only what is shown restarts.
    /// An index past the last day (the save's next day once every day is done) counts as the last day.
    public static int DayInChapter(int dayIndex) { var c = Of(dayIndex); return Mathf.Clamp(Mathf.Max(0, dayIndex) - FirstDay(c), 0, DaysIn(c) - 1) + 1; }

    /// True when the day index is the last day of its chapter.
    public static bool IsLastDay(int dayIndex) => dayIndex + 1 == FirstDay(Of(dayIndex)) + DaysIn(Of(dayIndex));

    /// Winter chapters: the customers wear their winter outfits there (owner, 26 November 2026: "we will use these only in
    /// winter chapters, chapter 3 (c chapter) is a winter chapter"). PreviewWinter puts them on anywhere, for editor captures.
    public static readonly int[] WinterChapters = { 3 };
    public static bool PreviewWinter;
    /// The holiday season (owner, 17 December 2026: "wrap up the winter customer sprites, apply ... ship it"): in December
    /// and January chapter 1 wears the winter outfits too (device date); chapter 2 keeps the beach outfits.
    public static bool HolidaySeason { get { var m = System.DateTime.Now.Month; return m == 12 || m == 1; } }
    /// Off since 21 December 2026 (owner, testing a new game: "chapter 1 customers are winter sprites, fix it"): chapter 1
    /// keeps its everyday customers all year; winter outfits are chapter 3's.
    public static bool IsWinter(int chapter) => PreviewWinter || System.Array.IndexOf(WinterChapters, chapter) >= 0;

    /// Chapter art from Resources/Chapter{n}/name, or null in chapter 1 (keep the scene's own art).
    public static T Art<T>(int chapter, string name) where T : Object
        => chapter <= 1 ? null : Resources.Load<T>($"Chapter{chapter}/{name}");
}
