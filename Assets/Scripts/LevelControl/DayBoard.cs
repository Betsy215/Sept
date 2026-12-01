using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// The start-of-day board (owner, 29 November 2026: "use number 5 for now for day open board"): the white cloud cookie
/// with blue stars and star-charm ribbons drops in when a day starts, bounces on its ribbons, sways, settles, then
/// floats away (about 3.3 s). Day 1 says "Soft opening", every other day "We're open!". Art: Resources/UI/DayBoard
/// (painted by Store/ui/day_board_cloud_2026-11-28/game_board.py; the ribbons run above the screen, so the picture
/// moves as one piece). Motion = that folder's anim_cloud.py pose(), in pixels of a 1320 x 2868 screen.
/// Never blocks a tap. Not shown on the chapter 2 demo.
public class DayBoard : MonoBehaviour
{
    public static bool Showing { get; private set; }

    const float RefW = 1320f, RefH = 2868f;
    const float PivotX = 509f, PivotY = 768f, RestY = 368f, Lift = 938f;   // game_board.json
    const float TF = 0.55f, TE = 2.20f, DIP = 0.14f, RISE = 0.55f;

    public static void Show(bool softOpening) { Show(softOpening ? "soft_opening" : "were_open"); }

    /// The board by its picture's name: "soft_opening", "were_open", or "welcome" (the tutorial's start; owner, 30 November 2026)
    public static void Show(string key)
    {
        var sprite = Resources.Load<Sprite>("UI/DayBoard/board_" + key);
        if (sprite == null) return;
        var go = new GameObject("DayBoard");
        var canvas = go.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 40;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(RefW, RefH);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight; scaler.matchWidthOrHeight = 1f;   // sized to the screen height, like the backgrounds
        var img = new GameObject("Board").AddComponent<Image>(); img.transform.SetParent(go.transform, false);
        img.sprite = sprite; img.raycastTarget = false; img.SetNativeSize();
        var rt = img.rectTransform; var size = sprite.rect.size;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(PivotX / size.x, 1f - PivotY / size.y);
        go.AddComponent<DayBoard>().StartCoroutine(Run(go, rt));
    }

    static IEnumerator Run(GameObject go, RectTransform rt)
    {
        Showing = true;
        float t = 0f, dur = TE + DIP + RISE;
        while (t <= dur)
        {
            Pose(t, out float x, out float y, out float rot);
            rt.anchoredPosition = new Vector2(x, -(RestY + y));
            rt.localEulerAngles = new Vector3(0f, 0f, -rot);
            t += Mathf.Min(Time.unscaledDeltaTime, 0.05f);   // a long frame (the scene's first, on day 1) must not skip the drop
            yield return null;
        }
        Showing = false;
        Destroy(go);
    }

    void OnDestroy() { Showing = false; }

    /// anim_cloud.py pose(): screen pixels, y down, rot in degrees clockwise.
    static void Pose(float t, out float x, out float y, out float rot)
    {
        if (t < TF)
        {
            float u = t / TF;
            y = -Lift * (1f - Mathf.Pow(u, 1.6f)); x = -18f * (1f - u); rot = -2f * (1f - u); return;
        }
        float s = t - TF;
        y = 26f * Mathf.Exp(-3.2f * s) * Mathf.Sin(2f * Mathf.PI * 1.4f * s);
        rot = 2.2f * Mathf.Exp(-2f * s) * Mathf.Sin(2f * Mathf.PI * 1.05f * s);
        x = 14f * Mathf.Exp(-2.2f * s) * Mathf.Sin(2f * Mathf.PI * 1.05f * s);
        if (t >= TE)
        {
            float e = t - TE;
            if (e < DIP) y += 10f * Mathf.Sin(Mathf.PI * e / (2f * DIP));
            else
            {
                float u = Mathf.Min(1f, (e - DIP) / RISE);
                y = y + 10f - (Lift + 70f) * u * u * u; rot += 1.5f * Mathf.Sin(Mathf.PI * u); x += 20f * u;
            }
        }
    }
}
