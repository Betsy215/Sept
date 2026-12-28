// 2 Dec 2026 play test: open the Stars tab, buy the first star card the player's OWN stars pay for (earned + granted - spent;
// the editor's bought 15-star pack is left out, a new player has none), then back to Coins. MODE "look" only opens the tab.
var shop = UnityEngine.Object.FindObjectOfType<ShopManager>(); if (shop == null) return "SB|noshop";
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public;
var setTab = typeof(ShopManager).GetMethod("SetTab", BF); var TabOf = typeof(ShopManager).GetMethod("TabOf", BF);
setTab.Invoke(shop, new object[]{ ShopManager.ShopTab.Stars });
var sm = SessionManager.Instance; var s = sm.GetCurrentSession();
var own = sm.GetTotalStars() + s.starsGranted - s.starsSpent;
var outp = "SB|own " + own + "|avail " + sm.StarsAvailable;
if ("MODE" == "look") return outp + "|tab open";
var order = new[]{ "StarTable", "StarYoga", "StarKitchen", "StarLight" };   // strict order: saves for the next one
var stop = false;
foreach (var want in order) { if (stop) break; foreach (var c in UnityEngine.Object.FindObjectsOfType<ShopItemController>()) {
    if (c.isPurchased || !c.gameObject.activeInHierarchy || !c.itemName.Contains(want)) continue;
    if (TabOf.Invoke(TabOf.IsStatic ? null : shop, new object[]{ c }).ToString() != "Stars") continue;
    if (own < c.price) { outp += "|saving for " + c.itemName + " " + c.price; stop = true; break; }
    var before = sm.StarsAvailable; shop.ShowPurchasePopup(c); shop.ConfirmPurchase();
    outp += "|bought " + c.itemName + " " + c.price + " stars " + before + "->" + sm.StarsAvailable; own -= c.price; stop = true; break;
} }
setTab.Invoke(shop, new object[]{ ShopManager.ShopTab.Coins });
return outp;
