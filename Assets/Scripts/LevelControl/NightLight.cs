using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// The night on the table and the hanging night light (owner, 27 November 2026).
///  - Every night the table dims a little (owner: "we don't want the night to be too dark so just dim it a little when no
///    light"): a navy sheet over the tablecloth and a matching tint on everything standing on the table.
///  - The night light is a star shop item (3 stars, "StarLight"; owner: "I want the lamp to be a shop item, 3 stars").
///    Once bought, each night a light drops from the top centre of the screen on its cord, with one small bounce and a
///    swing, flickers on and fades in: chapter 1 a red mushroom pendant, chapter 2 a woven rattan dome, chapter 3 a string
///    of fairy lights (owner: "For chapter 1 use the mushroom light, Chapter 2 use the rattan dome, Chapter 3 use fairy
///    lights"). The tutorials showed it too, bought or not, while they played at night (27 November to 9 December 2026; TutorialDirector.AtNight). It casts a warm pool on the tablecloth
///    only, brightest in the middle of the cloth and fading gradually out to its edges, with a small halo round the light;
///    the background is left as it is (the customers too until 9 December; since then they stand in the night's shade, below).
/// The lit table since 9 December 2026 (owner: "it needs to be real light effect ... leave the lamp itself unchanged, we
/// only need to change the light effect on table", their pick 12 of the second round of previews): once the lamp is on
/// the night on the table deepens (DarkLit) and opens in a round pool under the lamp; the pool's light is ADDED to the
/// cloth and the food (Resources/Lights/LightAdd.shader), not laid over them as a pale layer; a faint beam hangs in the
/// air between the lamp and the pool; the customers stand in the night's shade with a little warm light on them. A night
/// without the lamp is as before. Lab and previews: Docs/tools/recipes/light1209, Store/light_2026-12-09.
/// Placement: the pendant's cord top sits just above the screen and the shade hangs 0.55 to 1.3 world units below the top
/// edge, between the settings and pause buttons and above the order bubbles. The bought lamp itself takes taps since 26
/// December 2026 (LampTap below), nothing else here does. The lamp and the night sheet use the default sprite shader; the pool, beam and customer glow use LightAdd
/// (in Resources, so it is in every build; without it those three are simply left out).
/// Night strength follows DayNightTint.CurrentStage (dusk 0.4, night 1); a day that starts already at night shows the light
/// hanging and lit, without the drop. Built at runtime by LevelManager next to DayNightTint; the scene reload of a new
/// day, a restart or the map removes it. Drafts and previews: Store/lamp_2026-11-26 (HangingLightPreview, editor only).
/// </summary>
public class NightLight : MonoBehaviour
{
    public const string ItemName = "StarLight";   // starts with "Star": the shop files it under the star tab
    public const int StarPrice = 5;   // 5 since 27 December 2026 (chapters of 20 days hold 62 stars; it was 3)
    public static bool Owned => SessionManager.Instance != null && SessionManager.Instance.OwnsStarItem(ItemName);

    /// The light's pictures per chapter (Resources/Lights/<name>_off, _on, _emit); null = no light in that chapter.
    public static string ArtFor(int chapter) => chapter == 1 ? "mushroom" : chapter == 2 ? "rattan" : chapter == 3 ? "fairy" : null;

    private const float Dim = 0.24f;                 // the navy sheet's alpha over the cloth at full night (owner: "a tiny bit darker")
    // the pool's brightest point is the middle of the tablecloth, fading slowly out to its edges (owner, 27 November 2026:
    // "make the brightest part in the middle of the table ... brighter and more gradient")
    // 9 December 2026: a round pool exp(-d^2) over an ellipse PoolRX x PoolRY, its middle PoolDown of the cloth below the
    // cloth's back edge
    private const float PoolRX = 2.3f, PoolRY = 1.9f, PoolDown = 0.40f;
    private const float DarkLit = 0.55f;             // the navy over the cloth outside the pool once the lamp is on
    private const float ItemDark = 0.75f;            // how far the things on the table go to LitTint outside the pool
    private const float WarmPeak = 0.22f, BeamPeak = 0.16f, AirPeak = 0.04f, HaloPeak = 0.22f;   // WarmPeak and BeamPeak are added light
    private const float CustomerDim = 0.7f, CustomerGlow = 0.10f;
    private const float TopFade = 0.35f;             // the warm light fades in over this much below the cloth's back edge
    private const float TutorialDelay = 0.4f;        // the tutorial opens with the drop (28 November 2026; was 1.5 s, after the first note)
    private const float PendantDrop = 0.55f;         // the pendant's attach point rests this far below the screen's top edge
    private static readonly Color Navy = new Color(0.07f, 0.08f, 0.21f);
    private static readonly Color NightTint = new Color(0.58f, 0.60f, 0.74f);
    private static readonly Color LitTint = new Color(0.40f, 0.44f, 0.68f);
    private static readonly Color CustomerTint = new Color(0.52f, 0.56f, 0.80f);
    private static readonly Color WarmColour = new Color(1f, 0.78f, 0.48f);       // the glow in the air round the lamp (unchanged)
    private static readonly Color PoolColour = new Color(1f, 0.72f, 0.40f);
    private static readonly Color BeamColour = new Color(1f, 0.80f, 0.50f);
    private static readonly Color CustomerGlowColour = new Color(1f, 0.74f, 0.42f);
    private static readonly Color HaloColour = new Color(1f, 0.86f, 0.58f);
    private static readonly Color CordColour = new Color(0.27f, 0.23f, 0.2f);
    // where the light's glow sits below the attach point, as a share of the painted height
    private static float LightAt(string art) => art == "mushroom" ? 0.8f : art == "rattan" ? 0.85f : 0.75f;

    private SpriteRenderer sheet, warm, air, fixture, emit, cord, halo, beam, customerGlow;
    private Material addMaterial;
    private Texture2D sheetTex;
    private Transform pivot;
    private Sprite off, on;
    private bool fairy, started, tutorial;
    private static int FoodLayer;
    private float clothTop, poolX, poolY, rest, start, height, painted, lightX, startedAt, dropStart = -1f, lastLit = -1f, lastK, nextScan, scanLit = -1f;
    private Bounds cloth;
    private MaterialPropertyBlock block;
    private readonly Dictionary<SpriteRenderer, Color32> tinted = new Dictionary<SpriteRenderer, Color32>();
    private static Sprite glowSprite, cordSprite;

    /// The light has dropped in and is fully on (true too when this chapter has no light to show). The tutorial waits for
    /// it before its customer comes.
    public bool LightOn => started && (fixture == null || lastLit >= 0.99f);

    /// Editor captures only: the night as it was before this (no dim, no light).
    public static bool Off;
    /// Editor captures only: >= 0 shows the drop at this many seconds (frame-by-frame recordings).
    public static float DebugTime = -1f;

    private void Start()
    {
        if (Off) { enabled = false; return; }
        var clothGo = GameObject.Find("TableCloth");
        var clothSr = clothGo != null ? clothGo.GetComponent<SpriteRenderer>() : null;
        var cam = Camera.main;
        if (clothSr == null || cam == null) { enabled = false; return; }
        cloth = clothSr.bounds; clothTop = cloth.max.y;
        var front = GameObject.Find("ClothFront"); var frontSr = front != null ? front.GetComponent<SpriteRenderer>() : null;
        if (frontSr != null) cloth.Encapsulate(frontSr.bounds);
        var back = GameObject.Find("ClothBack"); var backSr = back != null ? back.GetComponent<SpriteRenderer>() : null;   // the far edge's lip (TableLayer.AddBackEdge) dims with the cloth
        if (backSr != null) cloth.Encapsulate(backSr.bounds);
        poolX = clothSr.bounds.center.x; poolY = clothTop - PoolDown * clothSr.bounds.size.y;   // on the cloth itself (not its front drop)

        sheet = MakeSr("NightSheet", transform, null, "Table", 2);   // over the cloth and its front drop, under everything on it
        sheet.transform.position = new Vector3(cloth.center.x, cloth.center.y, 0f);
        sheetTex = new Texture2D(48, 48, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        // FullRect: a Tight mesh is cut from the texture's alpha when the sprite is made, before the sheet is filled in
        sheet.sprite = Sprite.Create(sheetTex, new Rect(0, 0, 48, 48), new Vector2(0.5f, 0.5f), 48f / cloth.size.y, 0, SpriteMeshType.FullRect);
        sheet.transform.localScale = new Vector3(cloth.size.x / cloth.size.y, 1f, 1f);
        FillSheet(0f);
        sheet.color = new Color(1f, 1f, 1f, 0f);

        lightX = cam.transform.position.x;
        // the tutorials play at night and show the light even before it is bought (owner, 27 November 2026: "for tutorial,
        // add the light"): it drops in once, TutorialDelay seconds after the scene starts, so it does not land on the first note
        tutorial = TutorialDirector.AtNight && TutorialDirector.DemoRunning;   // not day 1's soft opening: a real day, the light only when bought
        var art = Owned || tutorial ? ArtFor(SessionManager.CurrentChapter) : null;
        if (art != null) BuildLight(art, cam);
        started = true; startedAt = Time.unscaledTime;
    }

    private void BuildLight(string art, Camera cam)
    {
        off = Resources.Load<Sprite>("Lights/" + art + "_off"); on = Resources.Load<Sprite>("Lights/" + art + "_on");
        var emitSprite = Resources.Load<Sprite>("Lights/" + art + "_emit");
        if (off == null || on == null) return;
        fairy = art == "fairy";
        height = off.bounds.size.y;                  // the whole picture (pivot at the top: it hangs below its attach point)
        painted = fairy ? 0.69f : 0.75f;            // its painted part (Resources/Lights metas: ppu set so pendants are 0.75 tall, the string 3.0 wide)

        // the warm pool, exactly over the cloth, fading in below its back edge; its light is added
        var addShader = Resources.Load<Shader>("Lights/LightAdd");
        if (addShader != null) addMaterial = new Material(addShader);
        if (addMaterial != null)
        {
            var tex = new Texture2D(64, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[64 * 64];
            for (var y = 0; y < 64; y++) for (var x = 0; x < 64; x++)
            {
                var wx = cloth.min.x + (x + 0.5f) / 64f * cloth.size.x; var wy = cloth.min.y + (y + 0.5f) / 64f * cloth.size.y;
                var fade = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((clothTop - wy) / TopFade));
                px[y * 64 + x] = new Color(1f, 1f, 1f, Pool(wx, wy) * fade);
            }
            tex.SetPixels(px); tex.Apply();
            warm = MakeSr("WarmPool", transform, Sprite.Create(tex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f), 64f / cloth.size.y, 0, SpriteMeshType.FullRect), "FoodItems", 60);
            warm.sharedMaterial = addMaterial;
            warm.transform.position = new Vector3(cloth.center.x, cloth.center.y, 0f);
            warm.transform.localScale = new Vector3(cloth.size.x / cloth.size.y, 1f, 1f);
            warm.color = Clear(PoolColour);
            // a little of the lamp's warmth on the customers behind the table
            customerGlow = MakeSr("CustomerGlow", transform, GlowSprite(), "Default", 50);
            customerGlow.sharedMaterial = addMaterial;
            customerGlow.transform.position = new Vector3(lightX, clothTop + 0.9f, 0f);
            customerGlow.transform.localScale = new Vector3(1.78f, 1.10f, 1f); customerGlow.color = Clear(CustomerGlowColour);
        }

        var top = cam.transform.position.y + cam.orthographicSize;
        pivot = new GameObject("NightLightCord").transform; pivot.SetParent(transform, false);
        pivot.position = new Vector3(lightX, top + 0.05f, 0f);
        rest = fairy ? 0.05f : 0.05f + PendantDrop;                    // cord length at rest
        start = fairy ? rest - 1.0f : -(height + 0.3f);              // out of sight above the screen

        air = MakeSr("AirGlow", transform, GlowSprite(), "FoodItems", 61);
        air.transform.position = new Vector3(lightX, (top - PendantDrop - painted + clothTop) * 0.5f, 0f);
        air.transform.localScale = new Vector3(1.7f, 2.0f, 1f); air.color = Clear(WarmColour);
        if (!fairy)
        {
            cord = MakeSr("Cord", pivot, CordSprite(), "FoodItems", 70);
            cord.color = CordColour;
        }
        fixture = MakeSr("Light", pivot, off, "FoodItems", 70);
        halo = MakeSr("Halo", fixture.transform, GlowSprite(), "FoodItems", 69);
        halo.transform.localPosition = new Vector3(0f, -painted * LightAt(art), 0f);
        halo.transform.localScale = fairy ? new Vector3(1.5f, 0.35f, 1f) : new Vector3(0.5f, 0.5f, 1f);
        halo.color = Clear(HaloColour);
        if (emitSprite != null) { emit = MakeSr("LightOn", fixture.transform, emitSprite, "FoodItems", 72); emit.enabled = false; }
        beamUp = height - painted * LightAt(art);
        if (addMaterial != null && !fairy) BuildBeam(pivot.position.y - rest - height + beamUp);
        if (Owned && !tutorial)
        {
            tapBox = fixture.gameObject.AddComponent<BoxCollider>(); tapBox.size = new Vector3(off.bounds.size.x, off.bounds.size.y, 0.2f); tapBox.center = off.bounds.center; tapBox.enabled = false;
            fixture.gameObject.AddComponent<LampTap>().lamp = this;
        }
        Place(start, 0f);
    }

    // The beam starts this far above the picture's lower edge: at the light itself, behind the shade, and comes out under
    // it (26 December 2026; it was 0.12, which is under the bulb, since the picture has empty rows below the lamp).
    private float beamUp;
    private const float BeamTopFade = 0.22f;         // world units over which the beam grows from nothing at its top (no hard edge)

    /// The beam: a soft cone of added light from the pendant (lampY at rest) down to just under the pool's middle,
    /// narrow at the lamp, as wide as the pool below, fading out toward the table.
    private void BuildBeam(float lampY)
    {
        const int bw = 64, bh = 96; const float edge = 2.2f, topHalf = 0.16f;
        var bottom = poolY + PoolRY * 0.15f; var bottomHalf = PoolRX * 1.05f; var length = lampY - bottom;
        if (length <= 0.2f) return;
        var tex = new Texture2D(bw, bh, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; var px = new Color[bw * bh];
        for (var y = 0; y < bh; y++) for (var x = 0; x < bw; x++)
        {
            var v = (y + 0.5f) / bh; var half = Mathf.Lerp(bottomHalf, topHalf, v) / bottomHalf; var u = Mathf.Abs((x + 0.5f) / bw * 2f - 1f) / half;
            var a = Mathf.Exp(-Mathf.Pow(u, edge) * 1.6f) * Mathf.Clamp01((1.3f - u) * 3f) * Mathf.SmoothStep(0f, 1f, v / 0.3f) * (0.45f + 0.55f * v) * Mathf.SmoothStep(0f, 1f, (1f - v) * length / BeamTopFade);
            px[y * bw + x] = new Color(1f, 1f, 1f, a);
        }
        tex.SetPixels(px); tex.Apply();
        var ppu = bh / length;
        beam = MakeSr("Beam", transform, Sprite.Create(tex, new Rect(0, 0, bw, bh), new Vector2(0.5f, 1f), ppu, 0, SpriteMeshType.FullRect), "FoodItems", 61);
        beam.sharedMaterial = addMaterial;
        beam.transform.localScale = new Vector3(2f * bottomHalf / (bw / ppu), 1f, 1f);
        beam.color = Clear(BeamColour);
    }

    // ---- a tap on the bought lamp turns it off and on again (owner, 26 December 2026: "after player purchase the lamp, I
    // want the lamp to be interactable, so when it's clicked on, it can be turned on and turned off. Make sure this doesn't
    // interfere with things around it"). Only a picture changes: off, the night is as it is without the lamp. Every night
    // starts with the lamp on. Its box is the lamp itself (about 1.1 x 1 world units); the nearest things that take a tap,
    // the settings and pause buttons, are 0.8 away or more on every screen, the bubbles take none.
    private bool switchedOff; private float power = 1f, switchedAt = -10f; private BoxCollider tapBox;
    private const float SwitchSeconds = 0.18f, SettledAfter = 1.7f;   // SettledAfter: dropped in, flicker done
    public bool SwitchedOff => switchedOff;

    public void Switch()
    {
        if (Time.timeScale == 0f || tapBox == null || !tapBox.enabled) return;   // paused, or not hanging yet
        switchedOff = !switchedOff; switchedAt = Time.unscaledTime;
        var click = Resources.Load<AudioClip>("Lights/lamp_click"); if (click != null && AudioManager.Instance != null) AudioManager.Instance.PlaySFX(click);
        Haptics.Tap();
    }

    private void OnDestroy() { if (addMaterial != null) Destroy(addMaterial); }

    private static Color Clear(Color c) => new Color(c.r, c.g, c.b, 0f);

    private SpriteRenderer MakeSr(string name, Transform parent, Sprite s, string layer, int order)
    {
        var go = new GameObject(name); go.transform.SetParent(parent, false);
        var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = s; sr.sortingLayerName = layer; sr.sortingOrder = order;
        return sr;
    }

    /// The light's reach on the table: 1 in the pool's middle, falling round and soft to its edge (exp(-d^2), d in the
    /// ellipse PoolRX x PoolRY).
    private float Pool(float x, float y)
    {
        var dx = (x - poolX) / PoolRX; var dy = (y - poolY) / PoolRY;
        return Mathf.Exp(-(dx * dx + dy * dy));
    }

    private void FillSheet(float lit)
    {
        var px = new Color[48 * 48];
        for (var y = 0; y < 48; y++) for (var x = 0; x < 48; x++)
        {
            var wx = cloth.min.x + (x + 0.5f) / 48f * cloth.size.x; var wy = cloth.min.y + (y + 0.5f) / 48f * cloth.size.y;
            // no lamp, or not on yet: the same light dim everywhere; lit: a deeper night that opens in the pool
            px[y * 48 + x] = new Color(Navy.r, Navy.g, Navy.b, lit <= 0f ? Dim : Mathf.Lerp(Dim, DarkLit * (1f - Pool(wx, wy)), lit));
        }
        sheetTex.SetPixels(px); sheetTex.Apply();
    }

    private static Sprite GlowSprite()
    {
        if (glowSprite != null) return glowSprite;
        const int n = 64; var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        var px = new Color[n * n];
        for (var y = 0; y < n; y++) for (var x = 0; x < n; x++)
        {
            var dx = (x + 0.5f - n / 2f) / (n / 2f) * 2.2f; var dy = (y + 0.5f - n / 2f) / (n / 2f) * 2.2f; var d2 = dx * dx + dy * dy;
            px[y * n + x] = new Color(1f, 1f, 1f, Mathf.Exp(-1.5f * d2) * Mathf.Clamp01((2.2f - Mathf.Sqrt(d2)) * 2f));
        }
        tex.SetPixels(px); tex.Apply();
        glowSprite = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n / 2f / 2.2f);   // 1 world unit = 1 radius
        return glowSprite;
    }

    private static Sprite CordSprite()
    {
        if (cordSprite != null) return cordSprite;
        var tex = new Texture2D(2, 2); tex.SetPixels(new[] { Color.white, Color.white, Color.white, Color.white }); tex.Apply();
        cordSprite = Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 1f), 2f);
        return cordSprite;
    }

    private void Update()
    {
        if (!started) return;
        var s = DayNightTint.CurrentStage;
        var k = s <= 1f ? 0.4f * s : 0.4f + 0.6f * Mathf.Clamp01(s - 1f);
        float lit = 0f;
        if (fixture != null)
        {
            if (k > 0.75f && dropStart < 0f)
                dropStart = tutorial ? Mathf.Max(Time.unscaledTime, startedAt + TutorialDelay)                       // the tutorial: seen dropping in
                    : Time.unscaledTime - startedAt < 1f ? Time.unscaledTime - 10f : Time.unscaledTime;             // a day that starts at night: no drop
            if (k <= 0.75f) dropStart = -1f;
            var t = DebugTime >= 0f ? DebugTime : dropStart < 0f ? -1f : Time.unscaledTime - dropStart;
            float length = start, swing = 0f;
            if (t >= 0f)
            {
                length = rest + (start - rest) * Mathf.Exp(-5f * t) * Mathf.Cos(8f * t);          // one small bounce
                if (!fairy) swing = 7f * Mathf.Exp(-2.2f * t) * Mathf.Sin(6.5f * t);
                lit = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - 1.0f) / 0.6f));
                if (t > 1.0f && t < 1.3f && Mathf.Sin(t * 70f) <= -0.3f) lit *= 0.35f;            // a short flicker as it catches
                var since = Time.unscaledTime - switchedAt;                                       // tapped: a small nudge on its cord
                if (!fairy && since < 2f) swing += 3f * Mathf.Exp(-2.6f * since) * Mathf.Sin(7f * since);
            }
            if (tapBox != null) tapBox.enabled = t >= SettledAfter;
            if (t < 0f) switchedOff = false;                                                      // the next night starts with the lamp on
            power = Mathf.MoveTowards(power, switchedOff ? 0f : 1f, Time.unscaledDeltaTime / SwitchSeconds);
            lit *= power;
            Place(length, swing);
            fixture.sprite = lit > 0.5f ? on : off;
            if (emit != null) { emit.enabled = lit > 0.01f; emit.color = new Color(1f, 1f, 1f, lit); }
            var dim = Mathf.Lerp(1f, 0.85f, k * (1f - lit));
            fixture.color = new Color(dim, dim, dim);
            if (cord != null) cord.color = CordColour * dim;
            if (warm != null) warm.color = new Color(PoolColour.r, PoolColour.g, PoolColour.b, WarmPeak * lit * k);
            if (customerGlow != null) customerGlow.color = new Color(CustomerGlowColour.r, CustomerGlowColour.g, CustomerGlowColour.b, CustomerGlow * lit * k);
            if (beam != null)
            {
                var fb = fixture.bounds; beam.transform.position = new Vector3(fb.center.x, fb.min.y + beamUp, 0f);
                beam.color = new Color(BeamColour.r, BeamColour.g, BeamColour.b, BeamPeak * lit * k);
            }
            air.color = new Color(WarmColour.r, WarmColour.g, WarmColour.b, AirPeak * lit * k);
            halo.color = new Color(HaloColour.r, HaloColour.g, HaloColour.b, HaloPeak * lit * k);
        }
        if (Mathf.Abs(lit - lastLit) > 0.02f || (lit >= 1f && lastLit < 1f) || (lit <= 0f && lastLit > 0f)) { FillSheet(lit); lastLit = lit; }
        sheet.color = new Color(1f, 1f, 1f, k);

        // the same dim on everything standing on the table (a property block, so the game's own colours stay untouched)
        if (k <= 0.001f && lastK <= 0.001f) return;
        if (Time.unscaledTime < nextScan && Mathf.Abs(k - lastK) < 0.05f && Mathf.Approximately(lit, scanLit) && DebugTime < 0f) return;
        nextScan = Time.unscaledTime + 0.25f; lastK = k; scanLit = lit;   // every frame while the lamp comes on, so the things on the table follow it smoothly
        if (block == null) block = new MaterialPropertyBlock();
        if (FoodLayer == 0) FoodLayer = SortingLayer.NameToID("FoodItems");
        var unlit = Color.Lerp(Color.white, NightTint, k * Dim / 0.42f);
        foreach (var sr in FindObjectsOfType<SpriteRenderer>())
        {
            if (sr.sortingLayerID != FoodLayer || sr.transform.IsChildOf(transform)) continue;   // the id, not the name: the name makes a new string per sprite, four times a second
            var c = unlit;
            if (lit > 0f) { var bb = sr.bounds; c = Color.Lerp(unlit, Color.Lerp(Color.white, LitTint, k * ItemDark * (1f - Pool(bb.center.x, bb.min.y + 0.15f * bb.size.y))), lit); }
            Tint(sr, c);
        }
        // the customers (and the hired yoga lady) stand in the night's shade once the lamp is on, less so near the lamp
        if (fixture == null || (lit <= 0f && !shaded)) return;
        shaded = lit > 0f;
        foreach (var customer in FindObjectsOfType<CustomerController>()) foreach (var sr in customer.GetComponentsInChildren<SpriteRenderer>()) Shade(sr, k * lit);
        var yoga = FindObjectOfType<YogaHire>();
        if (yoga != null) foreach (var sr in yoga.GetComponentsInChildren<SpriteRenderer>()) if (sr.name == "Back" || sr.name == "Front") Shade(sr, k * lit);
    }

    private bool shaded;

    private void Shade(SpriteRenderer sr, float amount)
    {
        if (sr.sprite == null) return;
        var near = Mathf.Exp(-Mathf.Pow(Mathf.Abs(sr.bounds.center.x - lightX) / 1.8f, 2f));
        Tint(sr, Color.Lerp(Color.white, CustomerTint, amount * CustomerDim * (1f - 0.55f * near)));
    }

    /// The tint as a property block, so the game's own colours stay untouched; set only when it changes.
    private void Tint(SpriteRenderer sr, Color colour)
    {
        Color32 c = colour;
        if (tinted.TryGetValue(sr, out var was) && was.r == c.r && was.g == c.g && was.b == c.b) return;
        tinted[sr] = c;
        sr.GetPropertyBlock(block);
        block.SetColor("_Color", colour);
        sr.SetPropertyBlock(block);
    }

    private void Place(float length, float swing)
    {
        pivot.localRotation = Quaternion.Euler(0f, 0f, swing);
        fixture.transform.localPosition = new Vector3(0f, -length, 0f);
        if (cord != null) { cord.enabled = length > 0f; cord.transform.localScale = new Vector3(0.022f, Mathf.Max(0f, length), 1f); }
    }
}

/// The tap on the hanging lamp, through the EventSystem like the candy jar's. A swipe that starts and ends on the lamp (the
/// kitchen's, KitchenSwipe) is no tap.
public class LampTap : MonoBehaviour, IPointerClickHandler
{
    public NightLight lamp;
    public void OnPointerClick(PointerEventData e)
    {
        if (e.pointerCurrentRaycast.gameObject != gameObject || (e.position - e.pressPosition).magnitude > Screen.width * 0.06f) return;
        if (lamp != null) lamp.Switch();
    }
}
