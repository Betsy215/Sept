// pt1207 P1 re-test: red foods, the Cake's place, the table's own overlap test and the Ready button on arrival
var g = UnityEngine.Object.FindObjectOfType<GamePhaseManager>(); if (g == null) return "no GamePhaseManager";
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance;
var outp = "P1|phase " + g.GetCurrentPhase() + "|red ";
foreach (var d in UnityEngine.Object.FindObjectsOfType<DraggableFood>()) if (d.gameObject.activeInHierarchy && d.HasOverlap()) outp += d.name + " ";
foreach (var d in UnityEngine.Object.FindObjectsOfType<DraggableFood>()) if (d.gameObject.activeInHierarchy && (d.name.Contains("Cake") || d.name.Contains("IceCream"))) outp += "|" + d.name + "@" + ((Vector2)d.transform.position).ToString("F2");
var any = typeof(GamePhaseManager).GetMethod("AnyItemsOverlapping", BF); var db = typeof(GamePhaseManager).GetField("doneButton", BF)?.GetValue(g) as UnityEngine.UI.Button;
return outp + "|anyOverlap " + (any != null ? any.Invoke(g, null) : "?") + "|ready interactable " + (db != null ? db.interactable.ToString() : "?") + "|kitchenRed " + KitchenArrange.AnyRed;
