var t = UnityEngine.Object.FindObjectOfType<TestTutorialSkip>(); if (t == null) return "no TestTutorialSkip";
var b = t.transform.GetComponentInChildren<UnityEngine.UI.Button>(true); if (b == null || !b.gameObject.activeInHierarchy) return "button hidden";
b.onClick.Invoke(); return "pressed";
