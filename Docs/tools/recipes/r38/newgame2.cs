var dt = UnityEngine.GameObject.Find("DailyTreatsCanvas"); if (dt != null) UnityEngine.Object.DestroyImmediate(dt);
var cp = UnityEngine.Object.FindObjectOfType<ClickPlay>(); if (cp == null) return "no ClickPlay";
var e = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current); cp.OnPointerDown(e); cp.OnPointerUp(e);
return "pressed play; treats closed " + (dt != null) + " confirm " + NewGameConfirm.Showing;
