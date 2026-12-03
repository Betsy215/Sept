// 2 Dec 2026 play test: every shop card (all tabs) with price, owned, locked; wallet and stars
var sm = SessionManager.Instance; var outp = "L|wallet " + sm.GetTotalScore().ToString("F0") + "|stars " + sm.StarsAvailable;
var TabOf = typeof(ShopManager).GetMethod("TabOf", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Instance);
var shop = UnityEngine.Object.FindObjectOfType<ShopManager>();
foreach (var c in UnityEngine.Resources.FindObjectsOfTypeAll<ShopItemController>()) {
    if (!c.gameObject.scene.IsValid()) continue;
    var key = c.itemType == ItemType.Upgrade ? c.upgradeFoodType : c.itemName;
    string tab = "?"; try { tab = TabOf.Invoke(TabOf.IsStatic ? null : shop, new object[]{ c }).ToString(); } catch (System.Exception) {}
    var locked = SessionManager.IsLockedInShop(c.itemName) || SessionManager.IsLockedInShop(c.gameObject.name);
    outp += "|" + key + ":" + c.price + ":" + tab + (c.isPurchased ? ":owned" : "") + (locked ? ":locked" : "") + (c.gameObject.activeSelf ? "" : ":hidden");
}
return outp;
