// 2 Dec 2026 play test: the saved game written to Captures/session_FILE.json (restore_pt.cs puts it back, edit mode)
var j = PlayerPrefs.GetString("FoodTruckSession", "");
System.IO.File.WriteAllText(System.IO.Path.Combine(Application.dataPath, "../Captures/session_FILE.json"), j);
return "saved " + j.Length + " chars";
