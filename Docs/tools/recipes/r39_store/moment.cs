// a good moment for a store picture: two orders up, nobody thinking, MIN things not served yet, one of them WANT ("" = any), every flower nearly whole; then the game stands still. The day's clock is kept at LEFT seconds.
var lm = UnityEngine.Object.FindObjectOfType<LevelManager>(); var os = UnityEngine.Object.FindObjectOfType<OrderSystem>(); if (os == null || lm == null) return "no day";
typeof(LevelManager).GetField("dayTimeLeft", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(lm, LEFTf);
var list = (System.Collections.Generic.List<OrderSystem.ActiveOrder>)typeof(OrderSystem).GetField("orders", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(os);
var open = 0; var think = 0; var n = 0; var served = 0; var want = "WANT" == ""; var low = 99; var s = "";
foreach (var o in list) { if (!o.active) continue; if (o.thinking) { think++; continue; } open++; low = System.Math.Min(low, o.petals); foreach (var i in o.items) { if (i.isServed) served++; else { n++; if (i.foodType == "WANT") want = true; s += i.foodType + (i.variant ?? "") + " "; } } }
foreach (var r in UnityEngine.Object.FindObjectsOfType<RefillableItem>()) r.RefillToFull(); foreach (var b in UnityEngine.Object.FindObjectsOfType<BeanContainer>()) b.RefillToFull();
var y = UnityEngine.Object.FindObjectOfType<YogaHire>(); var FL = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance; var fr = y != null ? typeof(YogaHire).GetField("front", FL).GetValue(y) as UnityEngine.SpriteRenderer : null; var there = fr != null && fr.color.a > 0.9f; if (y == null) YogaHire.StartDay(lm, os);
var ok = there && open >= 2 && think == 0 && n >= MIN && served <= MAXS && want; if (ok) UnityEngine.Time.timeScale = 0f;
s += " yoga " + there; return (ok ? "ok" : "wait") + " open " + open + " think " + think + " left " + n + " served " + served + " petals " + low + " " + s;
