// move each order slot's bubble root by the same amount its customer's spot moved (the game places bubbles at order time)
var sb = new System.Text.StringBuilder();
foreach (var n in new[] { "OrderSlot0", "OrderSlot1", "PatienceMeter0", "PatienceMeter1" }) { var g = GameObject.Find(n); if (g != null) { g.transform.position += new Vector3(0, -1.25f, 0); sb.Append(n + " down; "); } }
return sb.ToString();
