// r35 play test: tutstep.cs that can stop before a tap (TAPNOW false) and at the end card (PRESSEND false), so both can
// be photographed first, and that presses Let's go on chapter 2's flower gift card.
var td = UnityEngine.Object.FindObjectOfType<TutorialDirector>(); if (td == null) return UnityEngine.Time.time.ToString("F1") + "|T|none";
var F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
var t = typeof(TutorialDirector);
var end = (GameObject)t.GetField("endCard", F).GetValue(td);
if (end != null && end.activeInHierarchy) { if (!PRESSEND) return UnityEngine.Time.time.ToString("F1") + "|T|endcard"; t.GetMethod("OnLetsGo", F).Invoke(td, null); return UnityEngine.Time.time.ToString("F1") + "|T|letsgo"; }
var fg = GameObject.Find("FlowerGift");
if (fg != null) { foreach (var bt in fg.GetComponentsInChildren<UnityEngine.UI.Button>()) if (bt.name == "LetsGo" && bt.transform.localScale.x > 0.9f) { if (!TAPNOW) return UnityEngine.Time.time.ToString("F1") + "|T|flowergift ready"; bt.onClick.Invoke(); return UnityEngine.Time.time.ToString("F1") + "|T|flowergift pressed"; } return UnityEngine.Time.time.ToString("F1") + "|T|flowergift opening"; }
var cap = (TMPro.TextMeshProUGUI)t.GetField("caption", F).GetValue(td);
var words = cap != null && cap.isActiveAndEnabled ? cap.text.Replace("\n", " ") : "";
var hit = t.GetField("awaitingHit", F);
if (hit.GetValue(td) != null) { if (!TAPNOW) return UnityEngine.Time.time.ToString("F1") + "|T|pending|" + words; hit.SetValue(td, null); t.GetField("tapped", F).SetValue(td, true); return UnityEngine.Time.time.ToString("F1") + "|T|tapped|" + words; }
return UnityEngine.Time.time.ToString("F1") + "|T|wait|" + words + (DayBoard.Showing ? "|board" : "");
