// chapter 3 single customer: centred left-right on the screen and DY lower (bubble and flowers move with her)
float DY = -1.25f;
var spots = GameObject.Find("CustomerSpots"); if (spots == null) return "no spots"; var s0 = spots.transform.Find("Spot0"); if (s0 == null || s0.childCount == 0) return "no customer";
if (s0.position.y < -0.5f) DY = 0f; var c = s0.GetChild(0); var b = new Bounds(); var first = true;
foreach (var r in c.GetComponentsInChildren<SpriteRenderer>()) { if (!r.enabled) continue; if (first) { b = r.bounds; first = false; } else b.Encapsulate(r.bounds); }
var dx = Camera.main.transform.position.x - b.center.x; var d = new Vector3(dx, DY, 0);
s0.position += d; var n = 0;
foreach (var nm in new[] { "OrderSlot0", "PatienceMeter0" }) { var g = GameObject.Find(nm); if (g != null) { g.transform.position += d; n++; } }
return c.name + " centre " + b.center.x.ToString("F2") + " moved " + d + " also " + n + " scale " + c.localScale.x.ToString("F2") + " bottom " + (b.min.y + DY).ToString("F2");
