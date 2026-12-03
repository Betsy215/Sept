// 2 Dec 2026 play test: what holds a day that shows no customer (phase, clock, spawner, cards over the table)
var lm = UnityEngine.Object.FindObjectOfType<LevelManager>(); var g = UnityEngine.Object.FindObjectOfType<GamePhaseManager>();
var cm = UnityEngine.Object.FindObjectOfType<CustomerManager>(); var os = UnityEngine.Object.FindObjectOfType<OrderSystem>();
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance;
string F(object o, string n) { if (o == null) return "null"; var f = o.GetType().GetField(n, BF); if (f != null) return "" + f.GetValue(o); var p = o.GetType().GetProperty(n, BF); return p != null ? "" + p.GetValue(o) : "?"; }
var cards = ""; foreach (var n in new[]{ "CandyGift", "FlowerGift", "StarGift", "DayBoard", "ArrangeLesson", "Pause" }) if (GameObject.Find(n) != null) cards += n + " ";
return "K|timeScale " + Time.timeScale + "|dayLeft " + (lm != null ? lm.DayTimeLeft.ToString("F1") : "-") + "|phase " + F(g, "currentPhase") + "|kitchenReady " + F(g, "kitchenReady")
  + "|cm.enabled " + (cm != null && cm.enabled) + "|spawned " + F(cm, "spawnedCount") + "|arrived " + F(cm, "arrivedCount") + "|os.enabled " + (os != null && os.enabled) + "|cards " + cards
  + "|kitchenOpen " + (KitchenSceneManager.Instance != null ? F(KitchenSceneManager.Instance, "IsKitchenOpen") : "-");
