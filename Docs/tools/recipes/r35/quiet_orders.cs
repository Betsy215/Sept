// r35: a good moment for the day picture: two customers have their orders up, nobody is still thinking (no "..." bubble),
// and the newer order is young (its flowers are whole)
var os = UnityEngine.Object.FindObjectOfType<OrderSystem>(); if (os == null) return "no day";
var list = (System.Collections.Generic.List<OrderSystem.ActiveOrder>)typeof(OrderSystem).GetField("orders", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(os);
var open = 0; var think = 0; foreach (var o in list) { if (!o.active) continue; if (o.thinking) think++; else open++; }
return (open >= 2 && think == 0 ? "ok" : "wait") + " open " + open + " thinking " + think;
