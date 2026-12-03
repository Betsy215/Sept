// r35 play test (30 Nov 2026): shopbuy.cs with the kitchen decoration cards in the order
// buy the first affordable item in the natural order through the real shop popup
var shop = UnityEngine.Object.FindObjectOfType<ShopManager>(); if (shop == null) return "B|noshop";
var order = new[]{"Juice","KDecorRug","Grandma","Choux","KDecorTop","Chef","Cake","Yoga","KDecorRail","Businessman","CoffeeMachine","Coffee","KDecorShelf","Apple","Cookies","Coconut","PotFlowers","PotGreen","Oven","IceCream"};   // r35: the four kitchen decorations among the rest; 2 Dec 2026: + the chapter 2 cards (second and third oven, two more flavours)
var cards = UnityEngine.Object.FindObjectsOfType<ShopItemController>();
var sm = SessionManager.Instance;
foreach (var name in order) foreach (var c in cards) {
    var key = c.itemType == ItemType.Upgrade ? c.upgradeFoodType : c.itemName;
    if (key != name || c.isPurchased || !c.gameObject.activeInHierarchy) continue;
    if (SessionManager.IsLockedInShop(c.itemName) || SessionManager.IsLockedInShop(c.gameObject.name)) continue;   // a chapter 2 card in chapter 1: the shop refuses it
    if (!sm.CanAfford(c.price)) return "B|cannot afford " + name + " " + c.price + " have " + sm.GetTotalScore();
    var before = sm.GetTotalScore(); shop.ShowPurchasePopup(c); shop.ConfirmPurchase();
    if (sm.GetTotalScore() >= before) { shop.CancelPurchase(); return "B|refused " + name + " " + c.price + " have " + before; }   // nothing was taken: the shop said no
    return "B|bought " + name + " " + c.price + " " + before + " -> " + sm.GetTotalScore();
}
return "B|nothing left";
