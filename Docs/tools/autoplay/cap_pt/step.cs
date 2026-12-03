// 2 Dec 2026 art review: a few quick serves (the play test's step, practised player)
// 2 Dec 2026 play test (driver_pt1202.py): step_r35.cs plus an order tracker appended to every answer:
// "#O" then per open order "startedAt,items,displayTime,customer,foods" (the driver counts each order once by startedAt).
// one autoplay action: serve the oldest needed food; refill an empty item (as a kitchen trip would); report state
var lm = UnityEngine.Object.FindObjectOfType<LevelManager>(); if (lm == null) return "S|noLM";
if (lm.levelCompletePanel != null && lm.levelCompletePanel.activeSelf) return "S|done";
var os = UnityEngine.Object.FindObjectOfType<OrderSystem>(); if (os == null) return "S|noOS";
var ev = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current);
var FLc = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
var OT = "";
var olist = typeof(OrderSystem).GetField("orders", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(os) as System.Collections.IList;
if (olist != null) foreach (var oo in olist) { var o = oo as OrderSystem.ActiveOrder; if (o == null || !o.active || o.thinking) continue;
    var fl = new System.Collections.Generic.List<string>(); foreach (var it in o.items) fl.Add(it.foodType + (string.IsNullOrEmpty(it.variant) ? "" : ":" + it.variant));
    OT += ";" + o.startedAt.ToString("F2") + "," + o.items.Count + "," + o.displayTime.ToString("F1") + "," + (o.customer != null ? o.customer.name.Replace("(Clone)", "") : "-") + "," + string.Join("+", fl.ToArray()); }
OT = "#O" + OT;
// Coffee (2 Dec 2026): the machine holds 6 beans a day and step_r35 never refilled them, so after six brews every coffee
// order expired. Now an empty bean box is refilled (a kitchen trip: the driver waits KTRIP), and with true true the
// machine is restarted whenever it stands idle with room on the tray (what a practised player does).
var cmM = UnityEngine.Object.FindObjectOfType<CoffeeMachine>(); var bcM = UnityEngine.Object.FindObjectOfType<BeanContainer>();
System.Func<bool> machineIdle = () => cmM != null && !(bool)typeof(CoffeeMachine).GetField("isBrewing", FLc).GetValue(cmM) && !(bool)typeof(CoffeeMachine).GetField("cupWaiting", FLc).GetValue(cmM);
System.Func<string> coffeeWork = () => {
    if (cmM == null || !machineIdle()) return null;
    var cri = (RefillableItem)typeof(CoffeeMachine).GetField("coffeeRefillableItem", FLc).GetValue(cmM);
    if (cri == null || !cri.HasSpace(1)) return null;
    if (bcM != null && !bcM.HasEnoughBeans(1)) { bcM.RefillToFull(); return "S|refill|Beans"; }
    cmM.OnPointerClick(ev); return "S|brew|Coffee"; };
var types = os.GetCurrentOrderTypes();
if (types.Count == 0 && true) { var cw = coffeeWork(); if (cw != null) return cw + "|idle|" + OT; }
if (types.Count == 0) return "S|idle|" + lm.DayTimeLeft.ToString("F1") + "|" + OT;
// r35 (30 Nov 2026): step.cs served only the OLDEST wanted food and, when that was a coffee still brewing, did nothing else
// (day 3 of the first r35 run: 23 brew taps, 15 serves, 0 stars). Like a player, this one serves any wanted food that is
// ready, and starts the coffee machine or refills an empty basket only when nothing can be served.
string emptyFood = null;
foreach (var food in types)
{
    if (food == "IceCream")
    {
        var st = UnityEngine.Object.FindObjectOfType<IceCreamStation>(); if (st == null) return "S|missing|IceCream" + "|" + OT;
        string want = null; foreach (var tv in os.GetCurrentOrderTypesWithVariants()) if (tv.StartsWith("IceCream:")) { want = tv.Substring(9); break; }
        if (want == null) return "S|missing|IceCream variant" + "|" + OT;
        if (st.ConesLeft <= 0) { st.RefillCones(); return "S|refill|Cones" + "|" + OT; }
        var short_ = false; foreach (var ch in want) { var need = 0; foreach (var c2 in want) if (c2 == ch) need++; if (st.Left(IceCreamStation.Letters.IndexOf(ch)) < need) short_ = true; }
        if (short_) { st.RefillAll(); return "S|refill|IceCream" + "|" + OT; }
        st.OnTap(IceCreamTap.Kind.Cross, 0); st.OnTap(IceCreamTap.Kind.Holder, 0);
        foreach (var ch in want) st.OnTap(IceCreamTap.Kind.Section, IceCreamStation.Letters.IndexOf(ch));
        st.OnTap(IceCreamTap.Kind.Cone, 0); return "S|served|IceCream:" + want + "|" + OT;
    }
    ServeableItem found = null;
    foreach (var it in UnityEngine.Object.FindObjectsOfType<ServeableItem>()) if (it.GetFoodType() == food && it.gameObject.activeInHierarchy) { found = it; break; }
    if (found == null) return "S|missing|" + food + "|" + OT;
    var ri = found.GetComponent<RefillableItem>();
    if (ri != null && (int)typeof(RefillableItem).GetField("currentCount", FLc).GetValue(ri) <= 0) { if (emptyFood == null) emptyFood = food; continue; }
    found.OnPointerDown(ev); found.OnPointerUp(ev); found.OnPointerClick(ev);
    return "S|served|" + food + "|" + OT;
}
if (emptyFood == "Coffee") { var cw = coffeeWork(); return (cw ?? "S|brew|busy") + "|" + OT; }
if (emptyFood != null)
{
    foreach (var it in UnityEngine.Object.FindObjectsOfType<ServeableItem>()) if (it.GetFoodType() == emptyFood && it.gameObject.activeInHierarchy) { var ri = it.GetComponent<RefillableItem>(); if (ri != null) ri.IncreaseCount(99); return "S|refill|" + emptyFood + "|" + OT; }
}
if (true) { var cw2 = coffeeWork(); if (cw2 != null) return cw2 + "|" + OT; }
return "S|wait" + "|" + OT;
