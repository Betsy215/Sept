using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// The question before a new game writes over a saved one (owner, 5 December 2026: "if they have a game already, when
/// click on new, show a pop up - start a new game?"). A dimmed screen, the taped paper note with the question, and the
/// two cookies the shop's purchase question uses: X (keep my game) on the left, the tick (start over) on the right.
/// Built in code on its own overlay canvas; it destroys itself on either answer.
public class NewGameConfirm : MonoBehaviour
{
    public const string Question = "Start a new game?";
    public const string Warning = "Your saved truck will be lost.";

    public static bool Showing => current != null;
    private static NewGameConfirm current;
    private Action onYes;

    public static void Show(Action yes)
    {
        if (current != null) return;
        var go = new GameObject("NewGameConfirm", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        current = go.AddComponent<NewGameConfirm>();
        current.onYes = yes;
        current.Build(go);
    }

    private void Build(GameObject go)
    {
        var canvas = go.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 80;
        var scaler = go.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920); scaler.matchWidthOrHeight = 0.5f;
        var root = (RectTransform)go.transform;

        var dim = NewImage("Dim", root, new Color(0.12f, 0.08f, 0.05f, 0.55f)); dim.raycastTarget = true;   // taps stop here
        Stretch(dim.rectTransform);

        var paper = NewImage("Note", root, Color.white); paper.raycastTarget = false;
        var prt = paper.rectTransform; prt.anchorMin = prt.anchorMax = prt.pivot = new Vector2(0.5f, 0.5f);
        prt.anchoredPosition = new Vector2(0f, 90f); prt.sizeDelta = new Vector2(980f, 420f);
        var wordsGo = new GameObject("Words", typeof(RectTransform), typeof(TextMeshProUGUI)); wordsGo.transform.SetParent(prt, false);
        var words = wordsGo.GetComponent<TextMeshProUGUI>(); words.raycastTarget = false;
        words.text = Question + "\n<size=62%>" + Warning + "</size>";
        var note = TapedNote.Dress(paper, words, 78f); TapedNote.FitWords(words.rectTransform);
        if (note != null) note.Appear();

        Cookie("No", root, "UI/cookie_no", new Vector2(-170f, -250f), Close);
        Cookie("Yes", root, "UI/cookie_yes", new Vector2(170f, -250f), () => { var yes = onYes; Close(); yes?.Invoke(); });
    }

    private void Cookie(string name, RectTransform parent, string sprite, Vector2 at, Action click)
    {
        var img = NewImage(name, parent, Color.white);
        img.sprite = Resources.Load<Sprite>(sprite); img.preserveAspect = true;
        var rt = img.rectTransform; rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = at; rt.sizeDelta = new Vector2(210f, 206f);
        var button = img.gameObject.AddComponent<Button>(); button.transition = Selectable.Transition.None;
        button.onClick.AddListener(() => click());
    }

    private void Close()
    {
        if (current == this) current = null;
        Destroy(gameObject);
    }

    private void OnDestroy() { if (current == this) current = null; }

    private static Image NewImage(string name, RectTransform parent, Color colour)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image)); go.transform.SetParent(parent, false);
        var img = go.GetComponent<Image>(); img.color = colour; return img;
    }

    private static void Stretch(RectTransform rt) { rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero; }
}
