var spots = GameObject.Find("CustomerSpots"); if (spots == null) return "no spots";
var sb = new System.Text.StringBuilder(); var ok = true;
foreach (Transform s in spots.transform) { sb.Append(s.name + " " + s.position.x.ToString("F2") + " kids " + s.childCount + "; "); if (s.childCount == 0) ok = false; }
var cm = UnityEngine.Object.FindObjectOfType<CustomerManager>();
return (ok ? "BOTH " : "WAIT ") + sb;
