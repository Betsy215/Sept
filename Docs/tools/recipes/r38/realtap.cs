var td = UnityEngine.Object.FindObjectOfType<TutorialDirector>(); if (td == null) return "none"; var F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance; var t = typeof(TutorialDirector);
var cap = (TMPro.TextMeshProUGUI)t.GetField("caption", F).GetValue(td); var before = cap.isActiveAndEnabled ? cap.text : "-";
t.GetMethod("HandleTap", F).Invoke(td, new object[] { new UnityEngine.Vector2(UnityEngine.Screen.width / 2f, UnityEngine.Screen.height / 3f) });
return before + " | tapped now " + t.GetField("tapped", F).GetValue(td);
