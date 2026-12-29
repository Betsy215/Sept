using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

/// The candy jar on the table's back band (owner, 26 October 2026): an empty jar from the start; the shop sells candies
/// (three fill it); every tap on the jar gives one candy away: the customer with the least patience left gets one whole
/// flower of time back. Built at runtime by Ensure() from LevelManager.Start, next to the flower pots under TableDecor;
/// pictures Resources/Decor/candy_jar_0..9 (Store/redesign/candy_jar/jar_states9.py). Candies live in the session (SessionManager.Candies).
public class CandyJar : MonoBehaviour, IPointerClickHandler
{
    public const int Full = 9; public const int PerPurchase = 3;        // the jar PICTURE is full at nine; the shop sells three at a time. No cap on the count (owner, 26 November 2026: "keep a count, don't cap candy in the jar"): CountLabel shows it
    public static readonly Vector3 LocalPosition = new Vector3(0.62f, -0.065f, 0f); // on the back band between the hen and the pots, its bottom on the hen's line (owner, 26 October: all fixed items' bottoms align)
    public const float Scale = 0.42f;                                 // smaller (owner); Gemini's jar fills 0.6 of its canvas; its base lands on the pots' bottom line: centre = -0.357 + 0.696 x scale

    private SpriteRenderer sr; private OrderSystem orderSystem; private Coroutine shake; private Vector3 rest;

    public static void Ensure()
    {
        if (FindObjectOfType<CandyJar>() != null) return;
        if (!CandyGift.JarOnTable) return;
        if (SessionManager.CurrentChapter >= 3) return;   // chapter 3 has no waiting bars, so no candy (owner, 21 December 2026)   // not before day 3 (owner, 24 November 2026)
        var decor = GameObject.Find("TableDecor"); if (decor == null) return;
        var pot = decor.transform.Find("PotFlowers"); var potSr = pot != null ? pot.GetComponent<SpriteRenderer>() : null;
        var go = new GameObject("CandyJar", typeof(SpriteRenderer), typeof(BoxCollider), typeof(CandyJar)); go.transform.SetParent(decor.transform, false);
        go.transform.localPosition = LocalPosition; go.transform.localScale = Vector3.one * Scale;
        var sr = go.GetComponent<SpriteRenderer>(); sr.sortingLayerID = potSr != null ? potSr.sortingLayerID : 0; sr.sortingOrder = potSr != null ? potSr.sortingOrder : 1;
        var jar = go.GetComponent<CandyJar>(); jar.sr = sr; jar.Refresh();
        var s = sr.sprite != null ? sr.sprite.bounds.size : new Vector3(2.4f, 2.4f, 0f); go.GetComponent<BoxCollider>().size = new Vector3(s.x, s.y, 0.2f);
    }

    private void Start() { orderSystem = FindObjectOfType<OrderSystem>(); rest = transform.localPosition; Refresh(); }

    /// The shake returns to this spot; TableBackRowAlign moves the jar after Ensure, so it tells us the new rest.
    public void Rebase() { rest = transform.localPosition; }

    public static int Candies => SessionManager.Instance != null ? SessionManager.Instance.Candies : 0;

    public void Refresh()
    {
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        var s = Resources.Load<Sprite>("Decor/candy_jar_" + Mathf.Clamp(Candies, 0, Full)); if (s != null) sr.sprite = s;
        CountLabel();
    }

    /// The number of candies, at the jar's lower right (26 November 2026): the hen's yellow with a brown outline; hidden at zero
    private TMPro.TextMeshPro count;
    private void CountLabel()
    {
        if (count == null)
        {
            var g = new GameObject("Count"); g.transform.SetParent(transform, false); g.transform.localPosition = CountPos;
            count = g.AddComponent<TMPro.TextMeshPro>();
            var font = Resources.Load<TMPro.TMP_FontAsset>("Fonts & Materials/beachday SDF"); if (font != null) count.font = font;
            count.fontSize = CountSize; count.alignment = TMPro.TextAlignmentOptions.Center; count.enableWordWrapping = false;
            count.rectTransform.sizeDelta = new Vector2(1.6f, 0.8f);
            count.color = new Color(1f, 0.78f, 0.3f);
            count.fontMaterial = new Material(count.fontSharedMaterial);
            count.fontMaterial.SetFloat("_OutlineWidth", 0.25f); count.fontMaterial.SetColor("_OutlineColor", new Color(0.27f, 0.15f, 0.05f));
            count.fontMaterial.DisableKeyword("UNDERLAY_ON");
            count.sortingLayerID = sr.sortingLayerID; count.sortingOrder = sr.sortingOrder + 1;
        }
        var n = Candies; count.text = ShowCountOnJar && n > 0 ? n.ToString() : "";
    }
    public static Vector3 CountPos = new Vector3(0.62f, -0.6f, 0f); public static float CountSize = 4.2f;
    public static bool ShowCountOnJar = false;   // off: the owner asked for the count on a card (a tap on the jar while arranging); the number on the jar is a proposal

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.pointerCurrentRaycast.gameObject != gameObject) return;
        // while arranging, a tap shows how many candies there are (owner, 26 November 2026); in the day it gives one away
        var phase = FindObjectOfType<GamePhaseManager>();
        if (phase != null && phase.GetCurrentPhase() == GamePhase.ARRANGEMENT) { CandyGift.ShowCountCard(this); return; }
        Tap();
    }

    /// What a fed candy shows (owner, 11 December 2026: "a more obvious effect once we feed customer a candy"), added up:
    /// 1 the candy flies to the customer, 2 the customer smiles and hops with hearts, 4 the flowers bloom one by one,
    /// 8 a candy-coloured burst. 0 = as shipped until 2026.12.09 (the jar pops, one flower bounces). See CandyEffect.
    /// The owner's pick from the demo clips, 11 December 2026: "use 5" = 1 + 2 + 4.
    public static int Effect = CandyEffect.Fly | CandyEffect.React | CandyEffect.Bloom;

    /// One candy to the customer lowest on patience: a whole flower of time back; nothing to give or no customer: a shake
    public bool Tap()
    {
        if (Time.timeScale == 0f) return false;
        if (orderSystem == null) orderSystem = FindObjectOfType<OrderSystem>();
        if (Effect != 0)
        {
            var order = orderSystem != null ? orderSystem.LowestForCandy() : null;
            if (Candies <= 0 || order == null) { Reject(); return false; }
            SessionManager.Instance.UseCandy(); Refresh();
            StartCoroutine(Pop(transform));
            var chew = Resources.Load<AudioClip>("Decor/candy_chew"); if (chew == null) chew = Resources.Load<AudioClip>("Decor/candy_give");
            if (chew != null && AudioManager.Instance != null) AudioManager.Instance.PlaySFX(chew);
            StartCoroutine(CandyEffect.Run(this, orderSystem, order, Effect));
            return true;
        }
        if (Candies <= 0 || orderSystem == null || !orderSystem.GiveFlowerToLowest()) { Reject(); return false; }
        SessionManager.Instance.UseCandy(); Refresh();
        StartCoroutine(Pop(transform));
        // a chewing sound when a candy is fed (owner, 15 November 2026): Resources/Decor/candy_chew once picked, the old give sound until then
        var give = Resources.Load<AudioClip>("Decor/candy_chew"); if (give == null) give = Resources.Load<AudioClip>("Decor/candy_give");
        if (give != null && AudioManager.Instance != null) AudioManager.Instance.PlaySFX(give);
        return true;
    }

    private void Reject()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayWrongItemSFX();
        if (shake != null) StopCoroutine(shake); shake = StartCoroutine(Shake());
    }

    private IEnumerator Pop(Transform t)
    {
        if (popRun == 0) popRest = t.localScale;   // a tap in the middle of a pop: the jar's real size, not the bigger one of that moment (29 December 2026)
        var run = ++popRun; var s0 = popRest; var e = 0f;
        while (e < 0.18f)
        {
            e += Time.deltaTime; var k = Mathf.Sin(Mathf.Clamp01(e / 0.18f) * Mathf.PI); t.localScale = s0 * (1f + 0.22f * k); yield return null;
            if (popRun != run) yield break;
        }
        t.localScale = s0; popRun = 0;
    }
    private Vector3 popRest; private int popRun;

    private IEnumerator Shake()
    {
        for (var i = 0; i < 3; i++)
        {
            transform.localPosition = rest + Vector3.right * 0.06f; yield return new WaitForSeconds(0.06f);
            transform.localPosition = rest + Vector3.left * 0.06f; yield return new WaitForSeconds(0.06f);
        }
        transform.localPosition = rest; shake = null;
    }
}
