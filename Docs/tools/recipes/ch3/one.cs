// one customer at a time (as the tutorial): OrderSystem.maxConcurrentOrders = 1, layout re-applied
var FL = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
var os = UnityEngine.Object.FindObjectOfType<OrderSystem>(); if (os == null) return "no OS";
os.maxConcurrentOrders = 1; var m = typeof(OrderSystem).GetMethod("ApplyLayout", FL); if (m != null) m.Invoke(os, null);
return "one slot, layout " + (m != null);
