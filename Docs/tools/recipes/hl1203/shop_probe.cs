// the shop's cards: price field, the card's label, the popup's first line (3 Dec 2026 price change)
var sb = new System.Text.StringBuilder();
foreach (var c in UnityEngine.Object.FindObjectsOfType<ShopItemController>(true))
{
    if (c == null) continue;
    var n = c.itemName ?? c.name;
    if (!(n == "Juice" || n == "Grandma" || n == "Yoga" || n == "OvenUpgrade" || n.StartsWith("KDecor") || n == "Upgrade" || n == "Coconut")) continue;
    var pt = c.transform.Find("PriceText"); var lab = pt != null ? pt.GetComponent<TMPro.TextMeshProUGUI>() : null;
    var first = (c.popupInfoText ?? "").Split('\n')[0];
    sb.Append(n + " " + c.price + " label[" + (lab != null ? lab.text : "-") + "] popup[" + first + "] btn[" + c.purchaseButtonText + "]; ");
}
return sb.ToString();
