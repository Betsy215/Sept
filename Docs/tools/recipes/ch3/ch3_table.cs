// chapter 3 mock: the table 1/4 shorter (cloth covers 37.5 % of the screen instead of 50 %), items moved down with it
var FL = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
var tl = UnityEngine.Object.FindObjectOfType<TableLayer>(); if (tl == null) return "no TableLayer";
if (tl.screenCoveragePercent < 0.4f) return "already short";
var cs = tl.tableClothSprite; var oldTop = cs.bounds.max.y; var bottom = cs.bounds.min.y;
tl.screenCoveragePercent = 0.375f;
typeof(TableLayer).GetMethod("SetupTableLayout", FL).Invoke(tl, null);
var newTop = cs.bounds.max.y; var k = (newTop - bottom) / (oldTop - bottom); var d = newTop - oldTop;
var skip = new System.Collections.Generic.HashSet<string> { "Camera", "Canvas", "PopupCanvas", "EventSystem", "OrderSystem", "ScoreManager", "LevelManager", "SpawnPoint", "CustomerManager", "SessionInitializer", "TableLayer", "GamePhaseManager", "ArrangementUI", "RefillSystem", "ClothFront", "OrderSlot0", "OrderSlot1", "CustomerSpots", "PatienceMeter0", "PatienceMeter1" };
var sb = new System.Text.StringBuilder("top " + oldTop.ToString("F2") + " -> " + newTop.ToString("F2") + " k " + k.ToString("F2") + "; ");
foreach (var r in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
{
    if (skip.Contains(r.name) || r.name.StartsWith("PatienceMeter") || !r.activeInHierarchy) continue;
    var p = r.transform.position; if (p.y > oldTop + 0.8f && r.name != "YogaHire") continue;
    var ny = p.y <= oldTop ? bottom + (p.y - bottom) * k : p.y + d;   // above the edge (hen band, kitchen button, the yoga lady on her cushion): straight down with the edge
    r.transform.position = new Vector3(p.x, ny, p.z); sb.Append(r.name + " " + p.y.ToString("F2") + "->" + ny.ToString("F2") + ", ");
}
var cm = UnityEngine.Object.FindObjectOfType<CustomerManager>(); if (cm != null) sb.Append(" custY " + cm.twoSlotCustomerY);
return sb.ToString();
