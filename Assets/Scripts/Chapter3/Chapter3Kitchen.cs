using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// The kitchen on a chapter 3 day (owner, 21 December 2026: "do same for kitchen, make things align with our regular
/// game play"): the game's own KitchenScene. Its ovens bake the cookies (the only recipe on a chapter 3 day, so a tap
/// starts the bake at once; the batch goes to the table's trays: OvenKitchenBase.OnRefill), the truck's foods are not
/// shown (SessionManager.IsFoodItemActive), and this adds the big milk bottle and the cocoa pot, which refill the
/// table's bottle and jug at a tap, like the juice. Places are shares of the kitchen picture.
/// </summary>
public class Chapter3Kitchen : MonoBehaviour, IPointerClickHandler
{
    public int kind;   // 1 milk, 2 cocoa
    private Coroutine pop;

    public static void Apply()
    {
        if (!Chapter3Proto.DayOn) return;
        Transform bg = null;
        foreach (var c in FindObjectsOfType<Canvas>()) if (c.gameObject.scene.name == "KitchenScene") bg = c.transform.Find("bg");
        if (bg == null || bg.Find("c3milk") != null) return;
        Make(bg, "c3milk", "bigmilk", 1, new Vector2(0.49f, 0.455f), new Vector2(150f, 272f));   // smaller since 23 December 2026 (owner: "the milk bottle in the kitchen is too big")   // on the counter, clear of the pull handle at the right edge
        if (Chapter3Proto.CocoaOpen) Make(bg, "c3cocoa", "cocoabag", 2, new Vector2(0.735f, 0.455f), new Vector2(230f, 250f));   // from hot cocoa's day on: the cocoa bag (21 December 2026), a tap fills the table's jar
    }

    private static void Make(Transform bg, string name, string picture, int kind, Vector2 at, Vector2 size)
    {
        var tex = Resources.Load<Texture2D>("Chapter3/proto/" + picture); if (tex == null) return;
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Chapter3Kitchen));
        var rt = (RectTransform)go.transform; rt.SetParent(bg, false);
        rt.anchorMin = rt.anchorMax = at; rt.pivot = new Vector2(0.5f, 0f); rt.anchoredPosition = Vector2.zero; rt.sizeDelta = size;
        var img = go.GetComponent<Image>(); img.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f); img.preserveAspect = true;
        go.GetComponent<Chapter3Kitchen>().kind = kind;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (Time.timeScale == 0f || Chapter3Proto.Instance == null) return;   // paused: UI taps still arrive, gameplay must not
        Chapter3Proto.Instance.TapBig(kind);
        if (pop != null) StopCoroutine(pop);
        pop = StartCoroutine(Pop());
    }

    private IEnumerator Pop()
    {
        for (var t = 0f; t < 0.25f; t += Time.unscaledDeltaTime) { transform.localScale = Vector3.one * (1f + 0.3f * Mathf.Sin(Mathf.PI * t / 0.25f)); yield return null; }
        transform.localScale = Vector3.one;
    }
}
