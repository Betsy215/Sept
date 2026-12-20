using System;
using System.Globalization;
using UnityEngine;

/// Money as the player reads it (owner, 26 November 2026: "no cents at all"): whole dollars, one look on every screen,
/// "$ 1814" (dollar sign, a space, plain digits: no comma, owner the same day: "remove the comma in money, just use numbers"). Every money text goes through Format; every amount that
/// reaches the wallet is rounded with Whole first, so what is shown always adds up.
public static class Money
{
    /// "$ 1814". Whole amounts are shown as they are; a part of a dollar (only the count-up on the day-end card has
    /// one) is cut off, never rounded up, so a label cannot show more than the wallet holds.
    public static string Format(float amount)
    {
        return "$ " + Mathf.FloorToInt(amount + 0.0001f).ToString(CultureInfo.InvariantCulture);
    }

    /// The nearest whole dollar, a half goes up (7.50 -> 8): tips when they are earned, and each paid amount on a replayed day.
    public static float Whole(float amount)
    {
        return (float)Math.Round(amount, 0, MidpointRounding.AwayFromZero);
    }
}

/// Where the money comes from since 20 December 2026 (owner's idea, ticked on the report: "Build it this way"; then
/// "we made a big change to the game economy ... Take a look at everything that needs to be changed and just change it"):
/// served food pays nothing; a customer served whole leaves a tip of $ 1 to $ 5 by the patience flowers left on the bar
/// when the last item is served: all of them $ 5, one $ 1, evenly between (three flowers: 5 / 3 / 1; four: 5 / 4 / 2 / 1)
/// (Grandma and the Chef twice that, the Businessman three times); the day ends with a day's pay by its stars, 100 / 150 /
/// 200, of which a replayed day pays only a better result's gain. Tips are paid in full on a replay; a chapter has no
/// factor any more. TipsOnly = false brings back the food prices, the tip by seconds and the 10 / 30 / 60 star bonus.
public static class Pay
{
    public static bool TipsOnly = true;
    public static readonly int[] DayPay = { 0, 100, 150, 200 };            // by the day's stars
    /// The tip of one finished order, times the customer's own multiplier. The flowers left: the order's time left in
    /// whole flowers (a served item fills the bar up to the next whole flower, OrderSystem.RefillPatience, so a flower
    /// that has only just begun to wilt counts). An order without a known waiting time pays the full tip.
    public static float Tip(float timeLeft, float fullTime, float multiplier)
    {
        var flowers = Mathf.Max(2, PatienceMeter.Flowers);
        var left = fullTime > 0f ? Mathf.Clamp(Mathf.CeilToInt(timeLeft / fullTime * flowers - 0.02f), 1, flowers) : flowers;
        var tip = Mathf.RoundToInt(1f + 4f * (left - 1) / (flowers - 1));
        return Mathf.Round(tip * Mathf.Max(1f, multiplier));
    }
}
