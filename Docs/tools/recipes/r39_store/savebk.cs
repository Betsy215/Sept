// The saved game (PlayerPrefs, shared by every editor on this Mac): MODE=0 copies it to Captures/save_backup.json, MODE=1 puts the copy back.
// Replace MODE first (python3 wt.py savebk.cs MODE=0). Copy before the first test, put it back when all tests are done.
var K = (string)typeof(SessionManager).GetField("SESSION_SAVE_KEY", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public).GetValue(null);
var f = System.IO.Path.Combine(UnityEngine.Application.dataPath, "../Captures/save_backup.json");
if (MODE == 0) { System.IO.File.WriteAllText(f, UnityEngine.PlayerPrefs.GetString(K, "")); return "backed up " + UnityEngine.PlayerPrefs.GetString(K, "").Length; }
UnityEngine.PlayerPrefs.SetString(K, System.IO.File.ReadAllText(f)); UnityEngine.PlayerPrefs.DeleteKey(AudioManager.DayTrackKey); UnityEngine.PlayerPrefs.Save(); return "restored " + UnityEngine.PlayerPrefs.GetString(K, "").Length;
