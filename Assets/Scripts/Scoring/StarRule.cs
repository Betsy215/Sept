using UnityEngine;

/// The day's stars (owner, 14 November 2026): from the customers served, no longer from money.
/// "If all customers are served with all items then we consider it three star." "For two star, let's do a ratio, for
/// example 90 percent (rounded to customer count) is served full order." "For one star, if more than 50% customers are
/// served full then give 1 star" (same day; it replaces the 70 percent gap-fill). Exactly half or less: no star.
/// A customer counts when their order closes: served whole, or lost (left with nothing, or with only part of it).
/// The share is rounded to the nearest whole customer and a half rounds down (10 customers: 8 for two stars at 80 %;
/// at 90 %, before 19 November, 9). Before any order has closed the day stands at three stars.
public static class StarRule
{
    public const int TwoStarPercent = 80;   // 80 since 19 November 2026 (owner, after 8 of 10 gave one star: "Make 2 stars 80 %"); was 90

    /// Customers that must be served whole for that share of the day's customers (whole numbers only, no float edge)
    public static int Needed(int customers, int percent) => (customers * percent + 49) / 100;

    public static int Stars(int served, int lost)
    {
        if (lost <= 0) return 3;
        var customers = served + lost;
        if (served >= Needed(customers, TwoStarPercent)) return 2;
        if (served * 2 > customers) return 1;   // more than half
        return 0;
    }

    /// While the day runs, the hen's stars show what the day will end on if everyone still to come is served whole.
    /// Counting only the customers so far was wrong early in a day: the first customer lost showed no star and one
    /// lost among the first four showed one, though such a day ends on two (owner's play test, 14 November 2026).
    public static int StarsSoFar(int served, int lost, int stillToCome) => Stars(served + (stillToCome > 0 ? stillToCome : 0), lost);

    /// Customers the day will still see: those waiting now, plus those the clock has room for at the pace so far.
    public static int StillToCome(int served, int lost, int waiting, float elapsed, float timeLeft)
    {
        var started = served + lost + waiting;
        if (started <= 0 || elapsed <= 0f || timeLeft <= 0f) return waiting;
        return waiting + (int)(timeLeft / (elapsed / started));
    }

    // ---- Chapters 1 and 2 since 24 December 2026: the day's stars go by the day's tips, as in chapter 3 ----
    // Owner, 24 December 2026: "since we don't really pay for the items but only the tips, I think we can just use money
    // amount to measure stars for chapter one and two ... three stars should be almost perfect ... I want three star to
    // be achievable but challenging", and "I want the case where player having no star and not able to progress to
    // happen, you know, occasionally ... so they will need to upgrade to progress or replay to progress, but not too
    // difficult". Three stars at the day's line (DayMoney), two at 70 % of it, one at 55 % (both rounded); under that
    // no star, and the next day stays shut (LevelManager.NoStar). The line is what a careful player's customers tip at
    // $5 each, less about two mid tips; the first three days ask less, and so do days 1 to 7 of chapter 2 (new foods).
    // Tuned the same day on a robot's whole game (80 % and 60 % before: an average player had one star a day in chapter
    // 1 and none on seven tries of 19; owner: "moderate challenging", "to upgrade, to replay, to get stuck occasionally").
    // The rule above (customers served) is kept for ByMoney = false. The numbers and what each kind of player gets:
    // Docs/economy-2026-12-23.md section 10.
    public static readonly bool ByMoney = true;
    public const int MoneyTwoStarPercent = 70, MoneyOneStarPercent = 55;
    public static readonly int[][] DayMoney =
    {
        // twenty days since 27 December 2026: days 13 to 20 have bigger orders more often (DayPlan); every round of these lines: Docs/balance-20-days.md
        new[] { 34, 36, 42, 46, 48, 48, 48, 48, 48, 48, 50, 50, 47, 47, 47, 47, 47, 47, 47, 47 },   // chapter 1 (days of 48 s and 9 customers, then 58 s and 10 to 12); days 13 to 20 47, not 50: their bigger orders cost a fast player $ 3, and that player's day comes in steps of $ 2: 47 or 49 (28 December 2026, Docs/balance-20-days.md)
        new[] { 36, 45, 46, 46, 47, 50, 52, 54, 54, 54, 56, 56, 56, 56, 56, 56, 56, 56, 56, 56 },   // chapter 2 (its first day 58 s, then 75 s and 11 to 14 customers; mid tip $4)
    };

    /// True on the days whose stars go by money here (chapter 3 has its own line, Chapter3Proto.DayMoney)
    public static bool MoneyDay(int dayIndex) => ByMoney && Chapter.Of(dayIndex) <= DayMoney.Length;

    /// The tips that give three stars on that day
    public static int MoneyTarget(int dayIndex)
    {
        var row = DayMoney[Mathf.Clamp(Chapter.Of(dayIndex) - 1, 0, DayMoney.Length - 1)];
        return row[Mathf.Clamp(Chapter.DayInChapter(dayIndex) - 1, 0, row.Length - 1)];
    }

    /// The three-star line of any day, chapter 3's too (the day-end card's hint)
    public static int LineOf(int dayIndex) => Chapter.Of(dayIndex) <= DayMoney.Length ? MoneyTarget(dayIndex)
        : Chapter3Proto.DayMoney[Mathf.Clamp(Chapter.DayInChapter(dayIndex) - 1, 0, Chapter3Proto.DayMoney.Length - 1)];

    /// Chapter 3's one star asks less of its line (28 December 2026): the cabin serves one customer at a time, so a slow player
    /// makes half of an average one's tips there (three quarters at the truck and the beach); at 55 % of the raised lines they
    /// would stand still on nearly every late day (Docs/balance-20-days.md, round 4).
    public const int CabinOneStarPercent = 40;

    /// The tips needed for that many stars (1 to 3) against a three-star line
    public static int MoneyLine(int target, int stars, bool cabin = false) =>
        stars >= 3 ? target : Mathf.RoundToInt(target * (stars == 2 ? MoneyTwoStarPercent : cabin ? CabinOneStarPercent : MoneyOneStarPercent) / 100f);

    public static int MoneyStars(float tips, int target, bool cabin = false) =>
        tips >= MoneyLine(target, 3) ? 3 : tips >= MoneyLine(target, 2) ? 2 : tips >= MoneyLine(target, 1, cabin) ? 1 : 0;
}
