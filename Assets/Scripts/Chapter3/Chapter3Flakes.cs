using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Patience in the cabin (owner, 28 December 2026: "i wonder if we want to add patience flower back in chapter 3 , we can give
/// it a certain speed, slower decrease", "we can use snow flake as the flower"): four snowflakes over the counter customer's
/// bubble, as the flowers of chapters 1 and 2 (PatienceMeter) but slower. They show the time the tip always went by here
/// (TipSeconds and TipSecondsPerExtra: 45 s, 25 s more for a second cookie), so a flake lasts 11 s, or 17 s with two cookies;
/// a flower lasts 5 to 7 s. The rules are the flowers': the flakes left are the tip (Pay.Tip); a served cookie of two fills
/// the melting flake up again; when all four are gone the customer walks off without paying. Seated guests have none: they
/// stay until they have their drink. The first-day tutorial holds them whole (tutHold).
/// Picture: Resources/Patience/snowflake (Store/cchapter_2026-12-28_snowflakes/flakes.py).
/// </summary>
public partial class Chapter3Proto
{
    public static bool Snowflakes = true;   // false: nobody loses patience, as in 2026.12.23 to 2026.12.25
    public const int FlakeCount = 4;
    private const float FlakeSize = 74f, FlakeStep = 72f, FlakeRoom = 70f, FlakeFall = 0.8f;   // canvas units; FlakeRoom = what the row needs over the bubble
    private int customersGone;   // walked off with no snowflake left today

    private class FlakeRow
    {
        public RectTransform root; public bool flaunt;
        public readonly RectTransform[] head = new RectTransform[FlakeCount]; public readonly Image[] pale = new Image[FlakeCount], full = new Image[FlakeCount];
        public readonly float[] shown = { 1f, 1f, 1f, 1f }, bounce = new float[FlakeCount], fall = { -1f, -1f, -1f, -1f };
    }

    /// The whole waiting time of a counter order: what its tip goes by.
    private static float WaitTime(Guest g) => TipSeconds + TipSecondsPerExtra * (g.order.Count - 1);
    /// The waiting time it has left (back = what served cookies gave back).
    private float WaitLeft(Guest g) => tutHold && g == tutGuest ? WaitTime(g) : Mathf.Clamp(WaitTime(g) - (clock - g.since - g.back), 0f, WaitTime(g));

    private void MakeFlakes(Guest g, float bubbleHeight)
    {
        var pic = Resources.Load<Sprite>("Patience/snowflake"); if (pic == null || g.bubble == null) return;
        var row = new FlakeRow(); g.flakes = row;
        row.root = new GameObject("Snowflakes", typeof(RectTransform)).GetComponent<RectTransform>(); row.root.SetParent(g.bubble, false);
        row.root.anchorMin = row.root.anchorMax = new Vector2(0.5f, 0.5f); row.root.sizeDelta = new Vector2(FlakeStep * FlakeCount, FlakeSize);
        row.root.anchoredPosition = new Vector2(0f, bubbleHeight * 0.5f + FlakeRoom * 0.5f - 4f);
        for (var i = 0; i < FlakeCount; i++)
        {
            var h = new GameObject("Flake" + i, typeof(RectTransform)).GetComponent<RectTransform>(); h.SetParent(row.root, false); h.anchoredPosition = FlakePlace(i); h.sizeDelta = Vector2.zero; row.head[i] = h;
            row.pale[i] = Img("Pale", h, pic, Vector2.zero, new Vector2(FlakeSize, FlakeSize)); row.pale[i].raycastTarget = false; row.pale[i].color = new Color(1f, 1f, 1f, 0.3f);
            var f = Img("Full", h, pic, Vector2.zero, new Vector2(FlakeSize, FlakeSize)); f.raycastTarget = false; row.full[i] = f;
            f.type = Image.Type.Filled; f.fillMethod = Image.FillMethod.Radial360; f.fillOrigin = (int)Image.Origin360.Top; f.fillClockwise = false;   // it melts away arm by arm
        }
    }
    private static Vector2 FlakePlace(int i) => new Vector2((i - (FlakeCount - 1) * 0.5f) * FlakeStep, 0f);

    /// Every frame of the day: the counter customer's flakes, and the walk-off when the last one is gone.
    private void FlakeTick(Guest g)
    {
        if (g == null || !g.waiting || g.flakes == null || g.visit != 0) return;
        var row = g.flakes; var per = WaitTime(g) / FlakeCount; var left = WaitLeft(g); var dt = Time.deltaTime;
        for (var i = 0; i < FlakeCount; i++)
        {
            if (row.head[i] == null) continue;
            var want = Mathf.Clamp01((left - i * per) / per);   // the right one melts first, as the flowers
            row.shown[i] = Mathf.MoveTowards(row.shown[i], want, dt * (want > row.shown[i] ? 3f : 1.2f));
            var s = row.shown[i]; var h = row.head[i]; var at = FlakePlace(i); var size = Mathf.Lerp(0.82f, 1f, s); var fade = 1f;
            if (s > 0.02f) row.fall[i] = -1f;
            else { if (row.fall[i] < 0f) row.fall[i] = 0f; row.fall[i] += dt / FlakeFall; fade = 1f - Mathf.Clamp01(row.fall[i]); at.y -= 40f * Mathf.Min(1f, row.fall[i]); }   // gone: it drops and fades
            if (row.bounce[i] > 0f) { row.bounce[i] -= dt; size *= 1f + 0.35f * Mathf.Sin(Mathf.Clamp01(row.bounce[i] / 0.45f) * Mathf.PI); }
            if (row.flaunt) { var hop = Mathf.Max(0f, Mathf.Sin(Time.unscaledTime * 6.5f - i * 1.15f)); size *= 1f + 0.25f * hop; at.y += 16f * hop; }   // the tutorial's hop, one after the other
            h.anchoredPosition = at; h.localScale = Vector3.one * size; h.localRotation = Quaternion.Euler(0f, 0f, 5f * Mathf.Sin(Time.time * 1.6f + i * 1.3f) * s);
            row.full[i].fillAmount = s; row.full[i].color = new Color(1f, 1f, 1f, fade); row.pale[i].color = new Color(1f, 1f, 1f, 0.3f * fade);
        }
        if (left > 0f || (tutHold && g == tutGuest)) return;
        // the last flake is gone: they walk off, nothing paid (the next one comes in)
        g.waiting = false; g.whole = false; customersGone++; spawnTimer = Mathf.Min(spawnTimer, SpawnGap - 1.2f);   // the next one waits until they are off the screen
        if (g.bubble != null) Destroy(g.bubble.gameObject);
        StartCoroutine(Leave(g, false));
    }

    /// One cookie of a two-cookie order is served: the melting flake is whole again and its time comes back.
    private void RefillFlake(Guest g)
    {
        if (g.flakes == null || g.visit != 0) return;
        var full = WaitTime(g); var per = full / FlakeCount; var left = WaitLeft(g);
        var upTo = Mathf.Min(full, (Mathf.FloorToInt(left / per + 1e-4f) + 1) * per); if (upTo <= left + 0.01f) return;
        g.back += upTo - left;
        var i = Mathf.Clamp(Mathf.CeilToInt(upTo / per - 1e-4f) - 1, 0, FlakeCount - 1);
        g.flakes.bounce[i] = 0.45f; g.flakes.shown[i] = Mathf.Max(g.flakes.shown[i], 0.6f);
        var sparkle = Resources.Load<Sprite>("DailyTreats/sparkles"); if (sparkle == null || g.flakes.head[i] == null) return;
        var sp = Img("Spark", g.flakes.root, sparkle, FlakePlace(i), new Vector2(80f, 80f)); sp.raycastTarget = false; StartCoroutine(FadeAway(sp, 0.5f));
    }
}
