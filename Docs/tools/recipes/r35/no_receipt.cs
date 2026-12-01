// r35: a good moment for the beach picture: no receipt on screen (the top band would cut it), nobody thinking, an order open
var os = UnityEngine.Object.FindObjectOfType<OrderSystem>(); if (os == null) return "no day";
var receipts = 0; foreach (var p in UnityEngine.Object.FindObjectsOfType<SimpleScorePopup>()) if (p.isActiveAndEnabled) receipts++;
var n = os.GetCurrentOrderTypes().Count;
return (receipts == 0 && !os.AnyThinking() && n >= 2 ? "ok" : "wait") + " receipts " + receipts + " thinking " + os.AnyThinking() + " foods wanted " + n;
