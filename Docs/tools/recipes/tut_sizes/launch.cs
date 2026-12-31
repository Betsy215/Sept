// new game as a player taps it, without the "are you sure" card
var c = UnityEngine.Object.FindObjectOfType<ClickPlay>(); if (c == null) return "no play button in " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
var F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
typeof(ClickPlay).GetMethod("Launch", F).Invoke(c, null); return "launched";
