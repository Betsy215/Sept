foreach (var b in UnityEngine.Object.FindObjectsOfType<UnityEngine.UI.Button>()) if (b.gameObject.activeInHierarchy && b.name == "BTN" && (ROOT == "" || b.transform.root.name == ROOT)) { b.onClick.Invoke(); return "pressed BTN"; }
return "no BTN";
