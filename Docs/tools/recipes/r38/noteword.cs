var f = typeof(RecipeDemo).GetField("noteWords", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var w = f.GetValue(null) as TMPro.TextMeshProUGUI;
var on = w != null && w.gameObject.activeInHierarchy;
return "demo " + (RecipeDemo.Running || Chapter3Proto.DemoRunning) + " card " + RecipeCard.Running + " |" + (on ? w.text + "| font " + w.fontSize.ToString("F0") + " lines " + w.textInfo.lineCount + " over " + w.isTextOverflowing : "") + "| last [" + RecipeDemo.Last + Chapter3Proto.DemoLast + "]";
