using UnityEngine;

/// What makes a later day of a chapter harder (27 December 2026, chapters of 20 days). Owner: "the difficulty grows up
/// gradually. It's fine, it stays the same for several days and goes up"; "The items in order is supposed to be random.
/// We're not supposed to fix it to a certain amount in certain days"; never a day of only four-item orders; and "don't
/// increase level time later in chapter, this does not count as difficulty increase". So a day's clock, pace and patience
/// stay the level's own (Chapter.LevelSlotOf), and the plan only says how often an order of each size comes: an order's
/// size is still drawn at random, bigger ones more often on later days. The tips a day asks for its stars are in
/// StarRule.DayMoney (chapters 1 and 2) and Chapter3Proto.DayMoney. Every round of the numbers: Docs/balance-20-days.md.
public static class DayPlan
{
    /// The chances of an order of 1, 2, 3 and 4 things, by the day in its chapter (from 1). Null: the level's own range,
    /// every size alike (the days as they were before 27 December 2026).
    private static readonly float[] Even234 = null;
    // Orders of four start on day 4 of chapter 1. Until 30 December 2026 every third order had four things from that day on: tips fell by a fifth
    // overnight, days 4 to 7 were harder than days 8 to 12, and three of the eight store players who reached day 4 stopped there. Now they come in slowly.
    private static readonly float[] Few4 = { 0f, 5f, 4f, 1f };     // one order in ten has four things
    private static readonly float[] Some4 = { 0f, 4f, 4f, 2f };    // two in ten
    private static readonly float[] Two3 = { 0f, 1f, 1f, 0f };     // two or three things, as on chapter 1's days 2 and 3
    private static readonly float[] More3 = { 0f, 3f, 4f, 3f };    // 3.0 things an order as before, fewer twos and fours apart
    private static readonly float[] Bigger = { 0f, 2f, 4f, 4f };   // 3.2 things an order
    private static readonly float[] Big = { 0f, 1f, 4f, 4f };      // 3.3 things an order
    private static readonly float[][] Chapter1 =
    {
        Even234, Even234, Even234, Few4, Few4, Some4, Some4, Even234, Even234, Even234,   // days 1 to 3 (orders up to three) and 8 to 12: the levels' own
        Even234, Even234, Bigger, Bigger, Bigger, Big, Big, Big, Big, Big
    };
    private static readonly float[][] Chapter2 =
    {
        // Day 1 has orders of one or two things. Until 1 January 2027 day 2 went straight to two, three or four, every size alike: both store players who
        // got there had no star on day 2 and half a star on days 3 and 4, and two stars again from day 9. Now they grow as in chapter 1.
        Even234, Two3, Two3, Few4, Few4, Some4, Some4, Even234, Even234, Even234,
        Even234, Even234, Even234, Even234, Bigger, Bigger, Bigger, Bigger, Big, Big
    };
    public static float[] SizesOf(int dayIndex)
    {
        var c = Chapter.Of(dayIndex); var rows = c == 1 ? Chapter1 : c == 2 ? Chapter2 : null; if (rows == null) return null;
        return rows[Mathf.Clamp(Chapter.DayInChapter(dayIndex) - 1, 0, rows.Length - 1)];
    }
    /// An order's size between the two (both included), by the day's chances; every size alike on a day without them.
    public static int OrderSize(int min, int max, int dayIndex)
    {
        var w = SizesOf(dayIndex); var sum = 0f;
        if (w != null) for (var n = min; n <= max; n++) sum += n >= 1 && n <= w.Length ? w[n - 1] : 0f;
        if (w == null || sum <= 0f) return Random.Range(min, max + 1);
        var r = Random.value * sum;
        for (var n = min; n <= max; n++) { r -= n >= 1 && n <= w.Length ? w[n - 1] : 0f; if (r <= 0f) return n; }
        return max;
    }

    /// Chapter 3: the share of counter orders with two cookies, by the day (0.4 on every day before 27 December 2026).
    public static readonly float[] TwoCookies = { 0.4f, 0.4f, 0.4f, 0.4f, 0.4f, 0.4f, 0.4f, 0.4f, 0.4f, 0.4f, 0.4f, 0.4f, 0.4f, 0.4f, 0.4f, 0.5f, 0.5f, 0.5f, 0.55f, 0.55f };
    public static float TwoCookieShare(int dayInChapter) => TwoCookies[Mathf.Clamp(dayInChapter - 1, 0, TwoCookies.Length - 1)];
}
