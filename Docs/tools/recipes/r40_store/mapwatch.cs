// filming the map: until play mode ends, every editor tick the test-only buttons are hidden and a day card is closed
// as soon as it is made (its cancel button pressed), so the level map shows clean.
int ticks = 0; UnityEditor.EditorApplication.CallbackFunction watch = null;
watch = () =>
{
    ticks++;
    if (!UnityEngine.Application.isPlaying || ticks > 200000) { UnityEditor.EditorApplication.update -= watch; return; }
    foreach (var nm in new[] { "TestShop", "TestCookies", "Coins", "StarsHave", "Home", "ToGameMap", "RoadSign" }) { var g = UnityEngine.GameObject.Find(nm); if (g != null) g.SetActive(false); }
    if (CLOSE == 1) foreach (var b in UnityEngine.Object.FindObjectsOfType<UnityEngine.UI.Button>()) if (b.name == "btn_cancel") { b.onClick.Invoke(); break; }
};
UnityEditor.EditorApplication.update += watch;
return "watching the map";
