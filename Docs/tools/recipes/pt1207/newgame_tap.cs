// pt1207: a tap on the menu's NEW GAME cookie with a saved game (the "Start a new game?" note should show; nothing else)
// HIDETREATS true takes the Daily Treats board away first (no collect, so its PlayerPrefs stay as they were)
if (HIDETREATS) { var tb = GameObject.Find("DailyTreatsCanvas"); if (tb != null) UnityEngine.Object.DestroyImmediate(tb); }
var cp = UnityEngine.Object.FindObjectOfType<ClickPlay>(); if (cp == null) return "no ClickPlay";
var e = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current);
e.position = RectTransformUtility.WorldToScreenPoint(null, cp.transform.position); e.pressPosition = e.position;
cp.OnPointerDown(e); cp.OnPointerUp(e);
return "tapped; confirm showing " + NewGameConfirm.Showing + ", treats board " + (GameObject.Find("DailyTreatsCanvas") != null) + ", scene " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
