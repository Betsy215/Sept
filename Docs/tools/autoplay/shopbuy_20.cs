// 27 Dec 2026 (20-day chapters): the cheapest card the shop sells now, bought through the real popup if the wallet pays it;
// a locked card is passed over. One buy a call.
var shop = UnityEngine.Object.FindObjectOfType<ShopManager>(); if (shop == null) return "B|noshop";
var allow = new System.Collections.Generic.HashSet<string>{"Yoga","Coffee","KDecorRug","PotGreen","KDecorTop","Oven","CoffeeMachine","Chef","IceCup","C2ShopWaffle","C2ShopBatch","KDecorRail","PotFlowers","KDecorShelf","C3ShopBoard","C3ShopOven","C3ShopSheet","C3ShopMug","C3DecoGlobe","C3DecoDolls"};
var sm = SessionManager.Instance; ShopItemController best = null; var skipped = "";
foreach (var c in UnityEngine.Object.FindObjectsOfType<ShopItemController>()) {
    var key = c.itemType == ItemType.Upgrade ? c.upgradeFoodType : c.itemName;
    if (!allow.Contains(key) || c.isPurchased || !c.gameObject.activeInHierarchy) continue;
    if (SessionManager.IsLockedInShop(c.itemName) || SessionManager.IsLockedInShop(c.gameObject.name) || ShopManager.IsLockedCard(c)) { skipped += " locked:" + key; continue; }
    if (best == null || c.price < best.price) best = c;
}
if (best == null) return "B|nothing left, wallet " + sm.GetTotalScore() + skipped;
var name = best.itemType == ItemType.Upgrade ? best.upgradeFoodType : best.itemName;
if (!sm.CanAfford(best.price)) return "B|saving for " + name + " " + best.price + " have " + sm.GetTotalScore() + skipped;
var before = sm.GetTotalScore(); var paid = best.price; shop.ShowPurchasePopup(best); shop.ConfirmPurchase();
if (sm.GetTotalScore() >= before) { shop.CancelPurchase(); return "B|refused " + name + " " + paid + " have " + before; }
return "B|bought " + name + " " + paid + " " + before + " -> " + sm.GetTotalScore();
