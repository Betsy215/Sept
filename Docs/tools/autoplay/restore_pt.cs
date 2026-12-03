// 2 Dec 2026 play test: puts Captures/session_FILE.json back as the saved game. Edit mode only, before Play.
if (UnityEditor.EditorApplication.isPlaying) return "stop play first";
var p = System.IO.Path.Combine(Application.dataPath, "../Captures/session_FILE.json"); if (!System.IO.File.Exists(p)) return "no saved file";
var j = System.IO.File.ReadAllText(p); PlayerPrefs.SetString("FoodTruckSession", j); PlayerPrefs.Save();
return "restored " + j.Length + " chars";
