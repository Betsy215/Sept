using UnityEngine;
using UnityEngine.UI;

/// The kitchen's decorations as things to buy (owner, 29 November 2026: "I want to put them into shop for player to
/// purchase, only after that, we display those in kitchen"; "leave the egg basket in it, leave the awning in it.
/// everything [else] strip out of kitchen. use the original art we have. put 1 2 3 as a set in shop, and 4 5 6 as a
/// set ... 7 8 9 as a set ... 12 in shop"; "put kitchen decoration in coins shop. Use same name and text for them
/// 'decoration' - 'For kitchen'"; prices 450 / 550 / 650 / 250, each +100 on 3 December 2026 (owner: kitchen items cost 100 more): 550 / 650 / 750 / 350; "show new label when they are new in kitchen").
///
/// The kitchen picture is the artist's own without those ten things (Resources/Kitchen/decor/bg_bare); each bought set
/// is the artist's own pixels drawn back at its place (set_top, set_rail, set_shelf, rug), so a kitchen with all four
/// is the picture the game always had. Art and places: Store/kitchen_decor_sets_2026-11-29 (sets.json).
/// Looks only: the save keeps them in SessionData.kitchenDecor, not in purchasedDecor (that one adds patience). A game
/// begun before they were sold keeps all four (SessionManager load); a new game starts with none.
public static class KitchenDecor
{
    public class Def
    {
        public string name, art; public int price;
        public Rect place;                       // on the 1080 x 1920 kitchen picture: x and y of the top left corner, from the picture's top left
    }

    public const string ShopName = "Decoration", ShopWords = "For kitchen";

    // the places are sets.json's (the overlay pictures are cropped to their things with 4 px of air)
    public static readonly Def[] Defs =
    {
        new Def { name = "KDecorTop",   art = "set_top",   price = 550, place = new Rect(111f, 15f, 387f, 189f) },
        new Def { name = "KDecorRail",  art = "set_rail",  price = 650, place = new Rect(555f, 40f, 439f, 244f) },
        new Def { name = "KDecorShelf", art = "set_shelf", price = 750, place = new Rect(126f, 244f, 310f, 142f) },
        new Def { name = "KDecorRug",   art = "rug",       price = 350, place = new Rect(323f, 1685f, 506f, 190f) },
    };

    public static readonly string[] Names = { "KDecorTop", "KDecorRail", "KDecorShelf", "KDecorRug" };

    public static bool Is(string name) => name != null && name.StartsWith("KDecor");

    /// Once per kitchen load (beside KitchenArrange.Apply): the bare picture, then every owned set over it, under
    /// everything else in the kitchen. A set bought since the last day wears NEW.
    public static void Apply()
    {
        Transform bg = null;
        foreach (var canvas in Object.FindObjectsOfType<Canvas>())
            if (canvas.gameObject.scene.name == "KitchenScene") { bg = canvas.transform.Find("bg"); if (bg != null) break; }
        if (bg == null || bg.Find("Decor") != null) return;
        var bare = Resources.Load<Sprite>("Kitchen/decor/bg_bare"); var picture = bg.GetComponent<Image>();
        if (bare == null || picture == null) return;            // no art: the kitchen stays as it was drawn
        picture.sprite = bare;
        var go = new GameObject("Decor", typeof(RectTransform)); go.layer = bg.gameObject.layer;
        var root = (RectTransform)go.transform; root.SetParent(bg, false); root.SetAsFirstSibling();   // over the picture, under every kitchen thing
        root.anchorMin = Vector2.zero; root.anchorMax = Vector2.one; root.offsetMin = Vector2.zero; root.offsetMax = Vector2.zero;
        var sm = SessionManager.Instance;
        foreach (var d in Defs)
        {
            if (sm == null || !sm.IsDecorPurchased(d.name)) continue;
            var sprite = Resources.Load<Sprite>("Kitchen/decor/" + d.art); if (sprite == null) continue;
            var o = new GameObject(d.name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image)); o.layer = go.layer;
            var rt = (RectTransform)o.transform; rt.SetParent(root, false);
            // as shares of the picture, so it lies on its own pixels on every screen
            rt.anchorMin = new Vector2(d.place.xMin / 1080f, 1f - d.place.yMax / 1920f); rt.anchorMax = new Vector2(d.place.xMax / 1080f, 1f - d.place.yMin / 1920f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var img = o.GetComponent<Image>(); img.sprite = sprite; img.raycastTarget = false;
            if (sm.IsNewToArrange("Decor:" + d.name))
            {
                NewTag.OnUI(rt, true);
                GlowFx.New(img);                                                       // the new-thing glow, as on every other new kitchen thing (owner, 30 November 2026)
                // the cabinet-top set lies at the very top of the kitchen picture, where a label on its top edge is off
                // the screen on a phone: its label hangs from the set's lower edge instead (owner, 30 November 2026)
                var tag = d.name == "KDecorTop" ? rt.Find("NewTag") as RectTransform : null;
                if (tag != null) tag.anchoredPosition = new Vector2(tag.anchoredPosition.x, -rt.rect.height / 2f + tag.sizeDelta.y * 0.2f);
            }
        }
    }
}
