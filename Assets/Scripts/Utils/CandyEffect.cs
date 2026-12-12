using System.Collections;
using UnityEngine;

/// What the player sees when a candy is fed (owner, 11 December 2026: "i want a more obvious effect once we feed
/// customer a candy"). Parts, switched by CandyJar.Effect (added up): 1 the candy flies from the jar to the
/// customer's mouth and the flowers fill when it lands; 2 the customer wears the happy face and hops, hearts float up;
/// 4 the flowers bloom one after another (PatienceMeter.BloomOneByOne); 8 a ring of candy-coloured sparks.
/// Everything runs on the jar (it lives through the day) and is made in code, apart from Resources/Decor/candy_one.
public static class CandyEffect
{
    public const int Fly = 1, React = 2, Bloom = 4, Burst = 8;
    // Short on purpose (owner, 11 December 2026: "make sure its short enough so doesn't impact game play"): about a
    // second in all, nothing waits for it, and the order's time is given at the tap, before any of it shows.
    public static float FlySeconds = 0.35f, BloomStep = 0.1f, HappySeconds = 0.8f, HopHeight = 0.2f, HopSeconds = 0.4f;

    public static IEnumerator Run(CandyJar jar, OrderSystem orders, OrderSystem.ActiveOrder order, int parts)
    {
        var layer = jar.GetComponent<SpriteRenderer>().sortingLayerID;
        // The time first, in the tap's own frame: play never waits for the pictures, and a second tap goes to the next
        // customer in need. The flowers that were not whole keep their picture until the candy lands.
        PatienceMeter.HoldFlowers(order, FlySeconds + 0.5f);
        orders.GiveCandyTime(order);
        if ((parts & Fly) != 0) yield return FlyCandy(jar.transform.position + Vector3.up * 0.2f, order, layer);
        if (jar == null) yield break;
        if (!order.active) yield break;   // served meanwhile: the order's flowers are gone with it, nothing left to show
        if ((parts & Bloom) != 0) PatienceMeter.BloomOneByOne(order);
        else { PatienceMeter.ReleaseFlowers(order); orders.CandyPop(); }
        if ((parts & Burst) != 0) jar.StartCoroutine(Sparks(Middle(order), layer));
        if ((parts & React) != 0 && order.customer != null) jar.StartCoroutine(Happy(jar, order, layer));
    }

    // ---- where things are
    static Bounds? Body(OrderSystem.ActiveOrder o)
    {
        var c = o != null ? o.customer : null; if (c == null) return null;
        var sr = c.happySpriteRenderer != null && c.happySpriteRenderer.enabled ? c.happySpriteRenderer : c.GetComponent<SpriteRenderer>();
        return sr != null && sr.sprite != null ? sr.bounds : (Bounds?)null;
    }
    static Vector3 Mouth(OrderSystem.ActiveOrder o)
    {
        var b = Body(o); if (b.HasValue) return new Vector3(b.Value.center.x, b.Value.max.y - b.Value.size.y * 0.27f, 0f);
        return PatienceMeter.TryRowPosition(o, out var at) ? at : Vector3.zero;
    }
    static Vector3 Middle(OrderSystem.ActiveOrder o)
    {
        var b = Body(o); if (b.HasValue) return new Vector3(b.Value.center.x, b.Value.max.y - b.Value.size.y * 0.22f, 0f);
        return PatienceMeter.TryRowPosition(o, out var at) ? at : Vector3.zero;
    }
    static Vector3 HeadTop(OrderSystem.ActiveOrder o)
    {
        var b = Body(o); if (b.HasValue) return new Vector3(b.Value.center.x, b.Value.max.y - b.Value.size.y * 0.06f, 0f);
        return PatienceMeter.TryRowPosition(o, out var at) ? at : Vector3.zero;
    }

    // ---- 1: the candy flies
    static IEnumerator FlyCandy(Vector3 from, OrderSystem.ActiveOrder order, int layer)
    {
        var g = new GameObject("CandyFly"); var sr = g.AddComponent<SpriteRenderer>();
        sr.sprite = Resources.Load<Sprite>("Decor/candy_one"); sr.sortingLayerID = layer; sr.sortingOrder = 60;
        var size = sr.sprite != null ? 0.5f / Mathf.Max(0.01f, sr.sprite.bounds.size.x) : 0.2f;   // about half a unit wide
        var t = 0f;
        while (t < FlySeconds && g != null)
        {
            t += Time.deltaTime; var k = Mathf.Clamp01(t / FlySeconds); var e = k * k * (3f - 2f * k);
            var to = Mouth(order);
            var top = Vector3.Lerp(from, to, 0.5f) + Vector3.up * 1.1f;
            g.transform.position = Vector3.Lerp(Vector3.Lerp(from, top, e), Vector3.Lerp(top, to, e), e);
            g.transform.rotation = Quaternion.Euler(0f, 0f, -420f * e);
            g.transform.localScale = Vector3.one * size * (k < 0.8f ? Mathf.Lerp(0.7f, 1.25f, k / 0.8f) : Mathf.Lerp(1.25f, 0.35f, (k - 0.8f) / 0.2f));
            yield return null;
        }
        if (g != null) Object.Destroy(g);
    }

    // ---- 2: the customer smiles, hops, hearts float up
    static IEnumerator Happy(CandyJar jar, OrderSystem.ActiveOrder order, int layer)
    {
        var c = order.customer; if (c == null) yield break;
        var hop = c.GetComponent<CandyHop>(); if (hop == null) hop = c.gameObject.AddComponent<CandyHop>();
        hop.Begin(order);
        var head = Middle(order); var wide = Body(order).HasValue ? Body(order).Value.size.x * 0.42f : 0.5f;
        jar.StartCoroutine(Heart(head + new Vector3(-wide, 0.05f, 0f), 0f, -0.22f, layer));
        jar.StartCoroutine(Heart(head + new Vector3(wide, 0.15f, 0f), 0.12f, 0.22f, layer));
        jar.StartCoroutine(Heart(head + new Vector3(wide * 0.2f, 0.55f, 0f), 0.26f, 0.05f, layer));
    }

    static IEnumerator Heart(Vector3 at, float delay, float drift, int layer)
    {
        if (delay > 0f) yield return new WaitForSeconds(delay);
        var g = new GameObject("CandyHeart"); var sr = g.AddComponent<SpriteRenderer>();
        sr.sprite = HeartSprite(); sr.sortingLayerID = layer; sr.sortingOrder = 61;
        var t = 0f; const float life = 0.8f;
        while (t < life)
        {
            t += Time.deltaTime; var k = t / life;
            g.transform.position = at + new Vector3(drift * k + Mathf.Sin(k * 7f) * 0.05f, 0.95f * k, 0f);
            g.transform.localScale = Vector3.one * (k < 0.25f ? Mathf.Lerp(0.2f, 1f, k / 0.25f) : 1f) * 0.95f;
            sr.color = new Color(1f, 1f, 1f, k < 0.6f ? 1f : 1f - (k - 0.6f) / 0.4f);
            yield return null;
        }
        Object.Destroy(g);
    }

    // ---- 8: a ring of candy-coloured sparks
    static readonly Color[] Candy = { new Color(0.97f, 0.55f, 0.70f), new Color(0.98f, 0.84f, 0.30f), new Color(0.55f, 0.87f, 0.75f) };
    static IEnumerator Sparks(Vector3 at, int layer)
    {
        const int n = 14; var parts = new Transform[n]; var srs = new SpriteRenderer[n];
        for (var i = 0; i < n; i++)
        {
            var g = new GameObject("CandySpark"); var sr = g.AddComponent<SpriteRenderer>();
            sr.sprite = StarSprite(); sr.color = Candy[i % Candy.Length]; sr.sortingLayerID = layer; sr.sortingOrder = 59;
            parts[i] = g.transform; srs[i] = sr;
        }
        var t = 0f; const float life = 0.7f;
        while (t < life)
        {
            t += Time.deltaTime; var k = t / life; var e = 1f - (1f - k) * (1f - k);
            for (var i = 0; i < n; i++)
            {
                var a = (i * 360f / n + 40f * k) * Mathf.Deg2Rad; var r = (i % 2 == 0 ? 1.25f : 0.85f) * e + 0.15f;
                parts[i].position = at + new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r * 0.9f, 0f);
                parts[i].localScale = Vector3.one * (i % 2 == 0 ? 3.2f : 2.2f) * (k < 0.3f ? k / 0.3f : 1f - (k - 0.3f) / 0.7f);
                parts[i].rotation = Quaternion.Euler(0f, 0f, 180f * k);
            }
            yield return null;
        }
        foreach (var p in parts) if (p != null) Object.Destroy(p.gameObject);
    }

    // ---- sounds
    /// The flower pop at a pitch (the blooms climb); silent when sound effects are off
    public static void Pop(float pitch)
    {
        var clip = Resources.Load<AudioClip>("Audio/flower_pop"); var am = AudioManager.Instance;
        if (clip == null || am == null || !am.IsSFXEnabled()) return;
        var g = new GameObject("CandyPop"); var src = g.AddComponent<AudioSource>();
        src.clip = clip; src.pitch = pitch; src.volume = am.sfxVolume; src.spatialBlend = 0f; src.Play();
        Object.Destroy(g, clip.length / Mathf.Max(0.1f, pitch) + 0.1f);
    }

    // ---- little pictures made in code
    static Sprite heart, star;
    static Sprite HeartSprite()
    {
        if (heart != null) return heart;
        const int n = 64; var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
        var px = new Color[n * n];
        for (var y = 0; y < n; y++)
        for (var x = 0; x < n; x++)
        {
            // the heart as a distance: tip at (0, 0), top near 1, half a unit wide each side
            var u = Mathf.Abs((x + 0.5f - n / 2f) / n * 1.24f); var v = (y + 0.5f) / n * 1.24f - 0.1f;
            float d;
            if (u + v > 1f) d = Mathf.Sqrt((u - 0.25f) * (u - 0.25f) + (v - 0.75f) * (v - 0.75f)) - 0.3536f;
            else
            {
                var m = 0.5f * Mathf.Max(u + v, 0f);
                d = Mathf.Sqrt(Mathf.Min(u * u + (v - 1f) * (v - 1f), (u - m) * (u - m) + (v - m) * (v - m))) * Mathf.Sign(u - v);
            }
            var a = Mathf.Clamp01(-d / 0.03f);
            var c = Color.Lerp(new Color(0.84f, 0.24f, 0.40f), new Color(0.98f, 0.47f, 0.61f), Mathf.Clamp01(-d / 0.09f));   // a darker rim
            var su = (x + 0.5f - n / 2f) / n * 1.24f + 0.2f; var sv = v - 0.78f;
            c = Color.Lerp(c, Color.white, Mathf.Clamp01(1f - (su * su + sv * sv) / 0.008f) * 0.75f);                        // a small shine, upper left
            px[y * n + x] = new Color(c.r, c.g, c.b, a);
        }
        tex.SetPixels(px); tex.Apply();
        heart = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 160f);
        return heart;
    }
    static Sprite StarSprite()
    {
        if (star != null) return star;
        const int n = 24; var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
        var px = new Color[n * n];
        for (var y = 0; y < n; y++)
        for (var x = 0; x < n; x++)
        {
            var dx = Mathf.Abs(x + 0.5f - n / 2f) / (n / 2f); var dy = Mathf.Abs(y + 0.5f - n / 2f) / (n / 2f);
            var a = Mathf.Clamp01((1f - Mathf.Min(dx + dy * 3f, dy + dx * 3f)) * 1.6f);       // a four-point star
            px[y * n + x] = new Color(1f, 1f, 1f, a);
        }
        tex.SetPixels(px); tex.Apply();
        star = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f);
        return star;
    }
}

/// The fed customer's happy face and two small hops (CandyEffect part 2). The customer's Animator writes the position
/// every frame, so the hop is added after it, in LateUpdate, and never piles up.
public class CandyHop : MonoBehaviour
{
    OrderSystem.ActiveOrder order; CustomerController customer; float t = -1f; Vector3 added, wrote;

    public void Begin(OrderSystem.ActiveOrder o)
    {
        order = o; customer = GetComponent<CustomerController>(); t = 0f;
        if (customer != null) customer.SetSpriteState(true);
    }

    void LateUpdate()
    {
        if (t < 0f) return;
        if (added != Vector3.zero && transform.position == wrote) transform.position -= added;   // nobody moved the customer since: take the last hop out
        added = Vector3.zero;
        t += Time.deltaTime;
        var waiting = order != null && order.active && customer != null && customer.IsWaitingForOrder();
        if (t >= CandyEffect.HappySeconds || !waiting)
        {
            if (waiting) customer.SetSpriteState(false);   // served meanwhile: the customer's own happy face stays
            t = -1f; return;
        }
        if (t < CandyEffect.HopSeconds)
        {
            var half = CandyEffect.HopSeconds * 0.5f;
            added = Vector3.up * Mathf.Abs(Mathf.Sin(t / half * Mathf.PI)) * CandyEffect.HopHeight * (t < half ? 1f : 0.5f);   // two hops, the second smaller
            transform.position += added; wrote = transform.position;
        }
    }
}

