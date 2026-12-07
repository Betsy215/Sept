// pt1207: what a player sees on arrival: menu book open, arranging lesson, foods that overlap (red), the Ready button.
// CLOSEBOOK true closes the menu book like the player's tap.
var mb = UnityEngine.Object.FindObjectOfType<MenuBook>(); var book = mb != null && mb.IsOpen;
if (CLOSEBOOK && book) mb.Close();
var outp = "D2|book " + book + "|lesson " + ArrangeLesson.Running + "|overlap ";
foreach (var d in UnityEngine.Object.FindObjectsOfType<DraggableFood>()) if (d.gameObject.activeInHierarchy && d.HasOverlap()) outp += d.name + "@" + ((Vector2)d.transform.position).ToString("F2") + " ";
outp += "|places "; foreach (var d in UnityEngine.Object.FindObjectsOfType<DraggableFood>()) if (d.gameObject.activeInHierarchy) outp += d.name + "@" + ((Vector2)d.transform.position).ToString("F2") + " ";
var g = UnityEngine.Object.FindObjectOfType<GamePhaseManager>();
var db = g != null ? typeof(GamePhaseManager).GetField("doneButton", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)?.GetValue(g) as UnityEngine.UI.Button : null;
return outp + "|ready " + (db != null ? db.interactable.ToString() : "?");
