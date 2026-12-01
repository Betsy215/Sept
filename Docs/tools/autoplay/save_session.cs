// r35: the saved game (PlayerPrefs "FoodTruckSession") written to Captures/session_r35.json, so a play test can be
// interrupted for other editor work and carried on later (restore_session.cs, in edit mode, before Play)
var j = PlayerPrefs.GetString("FoodTruckSession", "");
System.IO.File.WriteAllText(System.IO.Path.Combine(Application.dataPath, "../Captures/session_r35.json"), j);
return "saved " + j.Length + " chars";
