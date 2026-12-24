var n = UnityEngine.GameObject.Find("WelcomeNote"); if (n == null) return "no note";
foreach (var b in n.GetComponentsInChildren<UnityEngine.UI.Button>()) { b.onClick.Invoke(); return "tapped " + b.name; }
return "no button";
