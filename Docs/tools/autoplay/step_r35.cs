// one autoplay action: serve the oldest needed food; refill an empty item (as a kitchen trip would); report state
var lm = UnityEngine.Object.FindObjectOfType<LevelManager>(); if (lm == null) return "S|noLM";
if (lm.levelCompletePanel != null && lm.levelCompletePanel.activeSelf) return "S|done";
var os = UnityEngine.Object.FindObjectOfType<OrderSystem>(); if (os == null) return "S|noOS";
var types = os.GetCurrentOrderTypes();
if (types.Count == 0) return "S|idle|" + lm.DayTimeLeft.ToString("F1");
// r35 (30 Nov 2026): step.cs served only the OLDEST wanted food and, when that was a coffee still brewing, did nothing else
// (day 3 of the first r35 run: 23 brew taps, 15 serves, 0 stars). Like a player, this one serves any wanted food that is
// ready, and starts the coffee machine or refills an empty basket only when nothing can be served.
var ev = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current);
var FLc = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
string emptyFood = null;
foreach (var food in types)
{
    if (food == "IceCream")
    {
        var st = UnityEngine.Object.FindObjectOfType<IceCreamStation>(); if (st == null) return "S|missing|IceCream";
        string want = null; foreach (var tv in os.GetCurrentOrderTypesWithVariants()) if (tv.StartsWith("IceCream:")) { want = tv.Substring(9); break; }
        if (want == null) return "S|missing|IceCream variant";
        if (st.ConesLeft <= 0) { st.RefillCones(); return "S|refill|Cones"; }
        var short_ = false; foreach (var ch in want) { var need = 0; foreach (var c2 in want) if (c2 == ch) need++; if (st.Left(IceCreamStation.Letters.IndexOf(ch)) < need) short_ = true; }
        if (short_) { st.RefillAll(); return "S|refill|IceCream"; }
        st.OnTap(IceCreamTap.Kind.Cross, 0); st.OnTap(IceCreamTap.Kind.Holder, 0);
        foreach (var ch in want) st.OnTap(IceCreamTap.Kind.Section, IceCreamStation.Letters.IndexOf(ch));
        st.OnTap(IceCreamTap.Kind.Cone, 0); return "S|served|IceCream:" + want;
    }
    ServeableItem found = null;
    foreach (var it in UnityEngine.Object.FindObjectsOfType<ServeableItem>()) if (it.GetFoodType() == food && it.gameObject.activeInHierarchy) { found = it; break; }
    if (found == null) return "S|missing|" + food;
    var ri = found.GetComponent<RefillableItem>();
    if (ri != null && (int)typeof(RefillableItem).GetField("currentCount", FLc).GetValue(ri) <= 0) { if (emptyFood == null) emptyFood = food; continue; }
    found.OnPointerDown(ev); found.OnPointerUp(ev); found.OnPointerClick(ev);
    return "S|served|" + food;
}
if (emptyFood == "Coffee") { var cm = UnityEngine.Object.FindObjectOfType<CoffeeMachine>(); if (cm != null) cm.OnPointerClick(ev); return "S|brew|Coffee"; }
if (emptyFood != null)
{
    foreach (var it in UnityEngine.Object.FindObjectsOfType<ServeableItem>()) if (it.GetFoodType() == emptyFood && it.gameObject.activeInHierarchy) { var ri = it.GetComponent<RefillableItem>(); if (ri != null) ri.IncreaseCount(99); return "S|refill|" + emptyFood; }
}
return "S|wait";
