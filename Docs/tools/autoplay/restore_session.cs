// r35: puts Captures/session_r35.json back as the saved game. Run in EDIT mode, before Play (the game loads it at start).
if (UnityEditor.EditorApplication.isPlaying) return "stop play first";
var p = System.IO.Path.Combine(Application.dataPath, "../Captures/session_r35.json"); if (!System.IO.File.Exists(p)) return "no saved file";
var j = System.IO.File.ReadAllText(p); PlayerPrefs.SetString("FoodTruckSession", j); PlayerPrefs.Save();
return "restored " + j.Length + " chars";
