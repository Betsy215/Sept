var p = Chapter3Proto.Instance; if (p == null) return "no chapter 3 screen";
var F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public;
var T = typeof(Chapter3Proto);
if (RecipeCard.Running || DayBoard.Showing || Chapter3Proto.DemoRunning) return "busy: card " + RecipeCard.Running + " board " + DayBoard.Showing + " demo " + Chapter3Proto.DemoRunning;
var said = T.GetField("tutSaid", F).GetValue(p) as string;
if (UnityEngine.GameObject.Find("TutorialTap") != null) { var f = T.GetField("tutTapped", F); f.SetValue(f.IsStatic ? null : p, true); return "sticker: " + said; }
var t = T.GetField("tutTarget", F).GetValue(p) as UnityEngine.RectTransform;
if (t == null) return "no target; said [" + said + "]";
var go = UnityEngine.EventSystems.ExecuteEvents.ExecuteHierarchy(t.gameObject, new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current), UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler);
return "tapped " + t.name + " -> " + (go != null ? go.name : "nobody") + " | said [" + said + "]";
