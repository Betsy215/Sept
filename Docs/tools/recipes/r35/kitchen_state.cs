// r35: what the kitchen shows right now (for the capture log)
var g = UnityEngine.Object.FindObjectOfType<GamePhaseManager>(); var sb = new System.Text.StringBuilder();
sb.Append("phase " + (g != null ? g.GetCurrentPhase().ToString() : "-") + " kitchen open " + (KitchenSceneManager.Instance != null && KitchenSceneManager.Instance.IsKitchenOpen) + " NEW on:");
foreach (var t in Resources.FindObjectsOfTypeAll<RectTransform>()) if (t.name == "NewTag" && t.gameObject.scene.name == "KitchenScene" && t.gameObject.activeInHierarchy) sb.Append(" " + t.parent.name);
return sb.ToString();
