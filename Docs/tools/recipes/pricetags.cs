// every coin card: what it costs, and what its tag, its popup and its button say
var o = ""; var bad = 0; var n = 0;
foreach (var c in UnityEngine.Resources.FindObjectsOfTypeAll<ShopItemController>()) {
    if (!c.gameObject.scene.IsValid() || c.price <= 0) continue;
    var t = c.transform.Find("PriceText"); var tag = t != null ? t.GetComponent<TMPro.TextMeshProUGUI>().text : "-"; var want = Money.Format(c.price);
    var star = !(c.popupInfoText ?? "").TrimStart().StartsWith("$"); if (star) continue; n++;
    var first = c.popupInfoText.Trim().Split('\n')[0].Trim(); var ok = tag.Trim() == want && first == want && c.purchaseButtonText.Trim() == want; if (!ok) bad++;
    if (c.gameObject.activeInHierarchy || !ok) o += (ok ? "" : "WRONG ") + c.itemName + (c.itemType == ItemType.Upgrade ? "/" + c.upgradeFoodType : "") + " " + c.price + (ok ? "" : " tag [" + tag + "] popup [" + first + "] button [" + c.purchaseButtonText + "]") + (c.gameObject.activeInHierarchy ? "" : " (hidden)") + " | ";
}
return n + " coin cards, " + bad + " wrong: " + o;
