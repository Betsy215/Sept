// chapter 3 mock: customers stand lower by the same amount the table top came down (knees still at the cloth's edge)
var cm = UnityEngine.Object.FindObjectOfType<CustomerManager>(); if (cm == null) return "no CM";
if (cm.twoSlotCustomerY < -1f) return "already down";
cm.twoSlotCustomerY -= 1.25f;
var spots = GameObject.Find("CustomerSpots"); var n = 0;
if (spots != null) foreach (Transform s in spots.transform) { s.position += new Vector3(0, -1.25f, 0); n++; }
return "customers down 1.25, spots moved " + n;
