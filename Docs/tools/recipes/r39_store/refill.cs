// every plate, basket and bean hopper full again (for filming)
var n = 0; foreach (var r in UnityEngine.Object.FindObjectsOfType<RefillableItem>()) { r.RefillToFull(); n++; } foreach (var b in UnityEngine.Object.FindObjectsOfType<BeanContainer>()) b.RefillToFull();
return "refilled " + n;
