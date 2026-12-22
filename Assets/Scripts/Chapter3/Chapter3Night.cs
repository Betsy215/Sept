using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Evening and night on a chapter 3 day (owner, 21 December 2026: "we need to work on the night view of the scene and
/// the night view of the kitchen as well, but for kitchen in chapter 3, we don't need any tree, but we need some kind
/// of snow view day and night"). The rule of the other chapters (DayNightTint.WantedStage): on a timed day dusk at 65 %
/// of the day's time and night at 85 %; on a day of so many customers (the waiting-bar mode) dusk with two to go and
/// night with the last; each step fades over 3 s. The painted night room (Resources/Chapter3/proto/room_night, made from
/// room.png: Store/cchapter_2026-12-21_night) fades in over the day room, half way at dusk and fully at night, as
/// chapter 2's painted beach night does; the kitchen window's snow view reads Stage (KitchenWindowNight).
/// Sits on the night room image, which Chapter3Proto.BeginDay lays over the day room.
/// </summary>
public class Chapter3Night : MonoBehaviour
{
    /// 0 day, 1 dusk, 2 night (fractional while fading); 0 when no chapter 3 day runs
    public static float Stage { get; private set; }
    /// Editor captures only: a stage forced from outside (-1 = off)
    public static float ForceStage = -1f;
    private const float FadeSeconds = 3f;   // DayNightTint's
    private Image night;
    private Chapter3Proto day;

    /// Lays the night picture over the day room (the picture is the RoomNight image, made by Chapter3Proto's Full)
    public static void Begin(Image img, Chapter3Proto proto)
    {
        Stage = 0f;
        if (img == null) return;
        var t = Resources.Load<Texture2D>("Chapter3/proto/room_night");
        if (t == null) { Destroy(img.gameObject); return; }
        img.sprite = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), 100f);   // whole: new PNGs import as sliced sprites
        img.color = new Color(1f, 1f, 1f, 0f); img.raycastTarget = false;
        var n = img.gameObject.AddComponent<Chapter3Night>(); n.night = img; n.day = proto;
    }

    private void Update()
    {
        if (day == null) return;
        Stage = Mathf.MoveTowards(Stage, Wanted(), Time.deltaTime / FadeSeconds);
        night.color = new Color(1f, 1f, 1f, Stage <= 1f ? 0.5f * Stage : 0.5f + 0.5f * (Stage - 1f));
    }

    private int Wanted()
    {
        if (ForceStage >= 0f) return Mathf.RoundToInt(ForceStage);
        if (Chapter3Proto.NoPatience)
        {
            var elapsed = day.DayClock / Mathf.Max(1f, Chapter3Proto.DaySeconds);
            return elapsed >= 0.85f ? 2 : elapsed >= 0.65f ? 1 : 0;
        }
        if (Chapter3Proto.GuestsPerDay < 4) return 0;
        var remaining = Chapter3Proto.GuestsPerDay - day.GuestsGone;
        return remaining <= 1 ? 2 : remaining == 2 ? 1 : 0;
    }

    private void OnDestroy() { if (night != null) Stage = 0f; }
}
