using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// The tutorial banner as a taped note (owner, 27 November 2026: "for tutorial i like the taped note, put the tape in the
/// middle. when a tutorial banner shows up, add an animation for it to show up"; picked animation C, slide and flutter).
/// A torn cream paper strip (Resources/Tutorial/note_paper, 9-sliced, 20 units of shadow on every side), one mint gingham
/// washi tape centred on its top edge at -4 degrees (Tutorial/note_tape), the words in Delius bold, dark brown.
/// Used by every tutorial banner: TutorialDirector's caption, the menu lesson (MenuBook) and the arrangement hint
/// (GamePhaseManager). Art and its script: Store/ui/tutorial_banner_2026-11-26 (game_art.py).
public class TapedNote : MonoBehaviour
{
    public const float Tilt = -1.2f;                                   // the note lies a little crooked
    public const float Pad = 20f;                                      // the picture's shadow margin, canvas units
    public static readonly Color Ink = new Color(0.24f, 0.12f, 0.04f);
    private const float SlideSeconds = 0.4f, FlutterFrom = 0.36f, FlutterSeconds = 0.36f, SlideFrom = 650f;

    // The waiting sway and glow (owner, 29 November 2026: "use E for the banner"; the previews and their numbers are in
    // Store/ui/note_effects_2026-11-29/notes.md): once the note has settled it turns a little about its tape, and a warm
    // glow breathes under the paper with the same 1.6 s beat, for as long as the note is shown.
    private const float SwayDegrees = 1.2f, SwayPeriod = 1.6f, SwayGrow = 0.4f, GlowReach = 26f, GlowIn = 0.3f;
    private static readonly Color GlowColour = new Color(1f, 0.84f, 0.43f);
    private bool swaying;
    private float waited;
    private Image glow;

    private RectTransform rt;
    private CanvasGroup group;
    private bool playing;
    private float time;
    private Vector2 home, written;
    private Vector3 baseScale, writtenScale;

    /// Real seconds per frame, or the recorder's fixed step (Time.captureFramerate), as MenuBook does.
    private static float Dt => Time.captureDeltaTime > 0f ? Time.captureDeltaTime : Time.unscaledDeltaTime;

    /// Turns a banner (an Image with its words) into the taped note. Safe to call again.
    public static TapedNote Dress(Image card, TMP_Text words, float maxFont)
    {
        if (card == null) return null;
        var paper = Resources.Load<Sprite>("Tutorial/note_paper");
        if (paper != null) { card.sprite = paper; card.type = Image.Type.Sliced; card.pixelsPerUnitMultiplier = 1f; card.color = Color.white; }
        var rt = card.rectTransform;
        if (rt.Find("Tape") == null)
        {
            var tapeSprite = Resources.Load<Sprite>("Tutorial/note_tape");
            if (tapeSprite != null)
            {
                var go = new GameObject("Tape", typeof(RectTransform), typeof(Image));
                go.transform.SetParent(rt, false);
                var tape = go.GetComponent<Image>(); tape.sprite = tapeSprite; tape.raycastTarget = false;
                var trt = tape.rectTransform; trt.anchorMin = trt.anchorMax = new Vector2(0.5f, 1f); trt.pivot = new Vector2(0.5f, 0.5f);
                trt.anchoredPosition = new Vector2(0f, -Pad - 4f); trt.sizeDelta = new Vector2(222f, 78f); trt.localRotation = Quaternion.Euler(0f, 0f, -4f);
            }
        }
        if (words != null)
        {
            var font = Resources.Load<TMP_FontAsset>("Fonts & Materials/Delius SDF");
            if (font != null) { words.font = font; words.fontSharedMaterial = font.material; }
            words.fontStyle = FontStyles.Bold; words.color = Ink; words.characterSpacing = 0f;
            words.enableAutoSizing = true; words.fontSizeMax = maxFont; words.fontSizeMin = 36f;
            words.alignment = TextAlignmentOptions.Center; words.enableWordWrapping = true;
        }
        var note = card.GetComponent<TapedNote>(); if (note == null) note = card.gameObject.AddComponent<TapedNote>();
        note.rt = rt;
        if (!note.playing) rt.localRotation = Quaternion.Euler(0f, 0f, Tilt);
        return note;
    }

    /// The words inside the paper: clear of the torn edges, the shadow margin and the tape.
    public static void FitWords(RectTransform words)
    {
        if (words == null) return;
        words.anchorMin = Vector2.zero; words.anchorMax = Vector2.one; words.pivot = new Vector2(0.5f, 0.5f);
        words.offsetMin = new Vector2(Pad + 46f, Pad + 20f); words.offsetMax = new Vector2(-Pad - 46f, -Pad - 26f);
        words.localRotation = Quaternion.identity; words.localScale = Vector3.one;
    }

    /// Animation C: the note slides in from the left on a tilt and settles with a little paper flutter (a squash and
    /// two small wobbles), about 0.7 s. Call it after the note is placed; the place may still change while it plays.
    /// The page sound of the journal, for a note that shows or changes its words (owner, 29 November 2026: "do we have
    /// page flip sound effect for journal? use that for the tutorial notes too, each note play a sound").
    public static void Flip()
    {
        var clip = Resources.Load<AudioClip>("UI/page_flip");
        if (clip != null && AudioManager.Instance != null) AudioManager.Instance.PlaySFX(clip);
    }

    public void Appear()
    {
        Flip();
        if (rt == null) rt = (RectTransform)transform;
        if (group == null) { group = GetComponent<CanvasGroup>(); if (group == null) group = gameObject.AddComponent<CanvasGroup>(); }
        if (!playing) { home = rt.anchoredPosition; baseScale = rt.localScale; }
        time = 0f; playing = true; swaying = false;
        if (glow != null) glow.gameObject.SetActive(false);
        Pose();
    }

    private void OnDisable()
    {
        if (playing) Settle();
        if (swaying) { swaying = false; if (rt != null) { rt.anchoredPosition = home; rt.localScale = baseScale; rt.localRotation = Quaternion.Euler(0f, 0f, Tilt); } }
        if (glow != null) glow.gameObject.SetActive(false);
    }

    private void OnDestroy() { if (glow != null) Destroy(glow.gameObject); }

    private void Update()
    {
        if (playing) { time += Dt; Pose(); }
        else if (swaying) { waited += Dt; Sway(); }
    }

    /// Someone else put the note elsewhere since this wrote its place. Not by "!=": Unity hands the place back rounded (36.82605
    /// for 36.82609, now and then), and each of those took the spot in the middle of the slide or the sway for the new rest
    /// place, so a note sat up to 6 % of the screen left of its middle (found while filming the demos, 24 December 2026).
    private bool Moved => (rt.anchoredPosition - written).sqrMagnitude > 0.01f;

    private static Vector2 Turn(Vector2 v, float degrees)
    {
        var r = degrees * Mathf.Deg2Rad; var c = Mathf.Cos(r); var s = Mathf.Sin(r);
        return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
    }

    private void Sway()
    {
        if (rt == null) return;
        if (Moved) home = rt.anchoredPosition;   // placed anew by its owner: the new rest place
        if (rt.localScale != writtenScale) baseScale = rt.localScale;
        var beat = Mathf.Sin(2f * Mathf.PI * waited / SwayPeriod);
        var turn = SwayDegrees * beat * Mathf.Clamp01(waited / SwayGrow);
        // about the tape's centre, not the paper's own pivot
        var toTape = Vector2.Scale(new Vector2(rt.rect.width * (0.5f - rt.pivot.x), rt.rect.height * (1f - rt.pivot.y) - Pad - 4f), baseScale);
        written = home + Turn(toTape, Tilt) - Turn(toTape, Tilt + turn);
        rt.anchoredPosition = written; writtenScale = baseScale; rt.localScale = baseScale;
        rt.localRotation = Quaternion.Euler(0f, 0f, Tilt + turn);

        // the glow: a picture just under the paper (the sibling before it), following it
        if (glow == null)
        {
            var sprite = Resources.Load<Sprite>("Tutorial/note_glow"); if (sprite == null || rt.parent == null) return;
            var go = new GameObject("NoteGlow", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            go.GetComponent<LayoutElement>().ignoreLayout = true;
            go.transform.SetParent(rt.parent, false);
            glow = go.GetComponent<Image>(); glow.sprite = sprite; glow.type = Image.Type.Sliced; glow.pixelsPerUnitMultiplier = 1f; glow.raycastTarget = false;
        }
        var g = glow.rectTransform;
        if (g.parent != rt.parent) g.SetParent(rt.parent, false);
        if (!glow.gameObject.activeSelf) glow.gameObject.SetActive(true);
        var mine = rt.GetSiblingIndex(); var its = g.GetSiblingIndex();
        if (its != mine - 1) g.SetSiblingIndex(its < mine ? mine - 1 : mine);
        var grow = 2f * (GlowReach - Pad);                                  // the paper's drawn edge is Pad inside its rect
        g.anchorMin = rt.anchorMin; g.anchorMax = rt.anchorMax; g.pivot = rt.pivot;
        g.sizeDelta = rt.sizeDelta + new Vector2(grow, grow);
        var shift = Vector2.Scale(new Vector2((rt.pivot.x - 0.5f) * grow, (rt.pivot.y - 0.5f) * grow), baseScale);   // grown evenly on every side
        g.anchoredPosition = written + Turn(shift, Tilt + turn);
        g.localScale = baseScale; g.localRotation = rt.localRotation;
        var alpha = (0.15f + 0.85f * (0.5f + 0.5f * beat)) * Mathf.Clamp01(waited / GlowIn) * (group != null ? group.alpha : 1f);
        glow.color = new Color(GlowColour.r, GlowColour.g, GlowColour.b, alpha);
    }

    private void Pose()
    {
        // someone else moved or sized the note while it plays (its place for this screen): that is the new rest place
        if (time > 0f && Moved) home = rt.anchoredPosition;
        if (time > 0f && rt.localScale != writtenScale) baseScale = rt.localScale;
        if (time >= FlutterFrom + FlutterSeconds) { Settle(); return; }
        var u = Mathf.Clamp01(time / SlideSeconds); var e = 1f - Mathf.Pow(1f - u, 3f);
        var offset = new Vector2(-SlideFrom * (1f - e), 40f * Mathf.Sin(Mathf.PI * u) * (1f - e));
        var rot = Tilt - 10f * (1f - e); var scale = Vector3.one;
        if (time > FlutterFrom)
        {
            var v = Mathf.Clamp01((time - FlutterFrom) / FlutterSeconds); var damp = Mathf.Pow(1f - v, 1.5f);
            rot = Tilt + 3f * Mathf.Sin(2f * Mathf.PI * 2f * v) * damp;
            var sq = 0.06f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(v * 2.2f)) * damp; scale = new Vector3(1f + sq, 1f - sq, 1f);
        }
        if (group != null) group.alpha = Mathf.Clamp01(time / 0.1f);
        written = home + offset; rt.anchoredPosition = written;
        writtenScale = Vector3.Scale(baseScale, scale); rt.localScale = writtenScale;
        rt.localRotation = Quaternion.Euler(0f, 0f, rot);
    }

    private void Settle()
    {
        playing = false;
        if (rt == null) return;
        if (Moved) home = rt.anchoredPosition;
        if (rt.localScale != writtenScale) baseScale = rt.localScale;
        rt.anchoredPosition = home; rt.localScale = baseScale; rt.localRotation = Quaternion.Euler(0f, 0f, Tilt);
        if (group != null) group.alpha = 1f;
        written = home; writtenScale = baseScale;
        if (isActiveAndEnabled) { swaying = true; waited = 0f; }            // the waiting sway takes over
    }
}
