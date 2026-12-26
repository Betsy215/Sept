using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// Chapter 1 day 3, before the first customer (owner, 3 December 2026: "add a tutorial to mention you can move the handle
/// anytime ... highlight the handle and show an animation of moving the handle up and down. And then go to kitchen,
/// highlight and move the handle up and down, no banner needed here. Then go back to game play."):
///  1. the table's handle glows, the note says so, a hand slides the knob up, down past where it was, and back;
///  2. the kitchen slides open by itself; its handle glows and the hand slides it the same way, no note;
///  3. the kitchen slides shut and the day goes on.
/// Taps are held for its ten seconds or so. Started and ended by <see cref="DayLessons"/>.
public class HandleLesson : DayLesson
{
    public const string Id = "handle_anytime";
    private const string Words = "You can move the handle anytime";
    // in the sky, where day 2's note was, on one line (26 December 2026: it lay over the juice and the clock, on two)
    private const float NoteFromTop = 0.155f, NoteWidth = 940f, NoteHeight = 170f, NoteFont = 52f;

    private RectTransform canvasRect, hand; private TapedNote note; private GameObject canvasGo;
    private PullHandle moving; private Image glowing;

    protected override IEnumerator Run()
    {
        BuildUi();
        yield return new WaitForSecondsRealtime(0.3f);

        // 1. the table
        note.gameObject.SetActive(true); note.Appear();
        yield return Slide(PullHandle.For(false));
        yield return new WaitForSecondsRealtime(0.4f);
        note.gameObject.SetActive(false);

        // 2. the kitchen, no note
        if (KitchenSceneManager.Instance != null)
        {
            yield return KitchenSwipe.SlideOpen();
            var waited = 0f;
            while (!SceneManager.GetSceneByName("KitchenScene").isLoaded && waited < 5f) { waited += Time.unscaledDeltaTime; yield return null; }
            yield return new WaitForSecondsRealtime(0.6f);
            yield return Slide(PullHandle.For(true));
            yield return new WaitForSecondsRealtime(0.3f);
            // 3. back to the table
            yield return KitchenSwipe.SlideClose();
            yield return new WaitForSecondsRealtime(0.4f);
        }
    }

    /// The knob glows; the hand takes it, slides it up its edge and back down (PullHandle's lesson moves), lets go.
    private IEnumerator Slide(PullHandle handle)
    {
        if (handle == null || handle.KnobRect == null) yield break;
        moving = handle;
        glowing = handle.KnobRect.GetComponent<Image>(); if (glowing != null) GlowFx.Gold(glowing);
        yield return new WaitForSecondsRealtime(0.7f);                   // the glow is seen first
        handle.LessonBegin();
        hand.gameObject.SetActive(true); Follow(handle);
        yield return new WaitForSecondsRealtime(0.4f);
        hand.localScale = Vector3.one * 0.92f;                           // pressed: one drag, up, down, back
        foreach (var leg in PullHandle.LessonPath)
        {
            for (var t = 0f; t < 1f; t += Time.unscaledDeltaTime / leg[2])
            {
                handle.LessonAt(Mathf.Lerp(leg[0], leg[1], Mathf.SmoothStep(0f, 1f, t))); Follow(handle); yield return null;
            }
            handle.LessonAt(leg[1]); Follow(handle);   // no stop at the turns: it is one drag (26 December 2026)
        }
        hand.localScale = Vector3.one;                                   // let go
        yield return new WaitForSecondsRealtime(0.3f);
        hand.gameObject.SetActive(false);
        LetGo();
    }

    /// The hand's fingertip on the knob, on whatever canvas the knob is drawn (the table's or the kitchen's).
    private void Follow(PullHandle handle)
    {
        if (hand == null || handle == null || handle.KnobRect == null) return;
        var knobCanvas = handle.KnobRect.GetComponentInParent<Canvas>(); knobCanvas = knobCanvas != null ? knobCanvas.rootCanvas : null;
        var cam = knobCanvas != null && knobCanvas.renderMode != RenderMode.ScreenSpaceOverlay ? knobCanvas.worldCamera : null;
        var screen = RectTransformUtility.WorldToScreenPoint(cam, handle.KnobRect.position);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screen, null, out var local);
        hand.anchoredPosition = local + new Vector2(0f, 12f);   // the fingertip (the picture's bottom middle) on the knob
    }

    private void LetGo()
    {
        if (moving != null) moving.LessonEnd();
        if (glowing != null) GlowFx.Remove(glowing);
        moving = null; glowing = null;
    }

    private void BuildUi()
    {
        canvasGo = new GameObject("HandleLessonCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 50;   // above the kitchen, as the tutorial
        var scaler = canvasGo.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920); scaler.matchWidthOrHeight = 0.5f;
        canvasRect = (RectTransform)canvasGo.transform;

        var blocker = NewImage("Blocker", canvasRect, new Color(0f, 0f, 0f, 0f)); blocker.raycastTarget = true;   // no taps reach the game meanwhile
        var brt = blocker.rectTransform; brt.anchorMin = Vector2.zero; brt.anchorMax = Vector2.one; brt.offsetMin = brt.offsetMax = Vector2.zero;

        var paper = NewImage("Note", canvasRect, Color.white); paper.raycastTarget = false;
        var prt = paper.rectTransform; prt.anchorMin = prt.anchorMax = new Vector2(0.5f, 1f - NoteFromTop); prt.pivot = new Vector2(0.5f, 1f);
        prt.anchoredPosition = Vector2.zero; prt.sizeDelta = new Vector2(NoteWidth, NoteHeight);
        var wordsGo = new GameObject("Words", typeof(RectTransform), typeof(TextMeshProUGUI)); wordsGo.transform.SetParent(prt, false);
        var words = wordsGo.GetComponent<TextMeshProUGUI>(); words.text = Words; words.raycastTarget = false;
        var wrt = words.rectTransform; wrt.anchorMin = Vector2.zero; wrt.anchorMax = Vector2.one; wrt.offsetMin = wrt.offsetMax = Vector2.zero;
        note = TapedNote.Dress(paper, words, NoteFont); TapedNote.FitWords(wrt);
        paper.gameObject.SetActive(false);

        var handImage = NewImage("Hand", canvasRect, Color.white); handImage.raycastTarget = false;
        var handSprite = Resources.Load<Sprite>("Tutorial/pointer_hand"); if (handSprite == null) handSprite = Resources.Load<Sprite>("Tutorial/arrow");
        handImage.sprite = handSprite; handImage.preserveAspect = true;
        hand = handImage.rectTransform; hand.anchorMin = hand.anchorMax = new Vector2(0.5f, 0.5f); hand.pivot = new Vector2(0.5f, 0f);
        hand.sizeDelta = new Vector2(170f, 170f);
        GlowFx.Shine(handImage);
        hand.gameObject.SetActive(false);
    }

    private static Image NewImage(string name, RectTransform parent, Color colour)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image)); go.transform.SetParent(parent, false);
        var img = go.GetComponent<Image>(); img.color = colour; return img;
    }

    protected override void OnDestroy()
    {
        LetGo();
        if (canvasGo != null) Destroy(canvasGo);
        base.OnDestroy();
    }
}
