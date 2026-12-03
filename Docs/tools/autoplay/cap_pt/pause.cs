// 2 Dec 2026 art review: pause (MODE on) or resume (MODE off) the day like the pause cookie
var lm = UnityEngine.Object.FindObjectOfType<LevelManager>(); if (lm == null) return "no LevelManager";
if ("MODE" == "on") lm.PauseGame(); else lm.ResumeGame(); return "pause MODE, timeScale " + Time.timeScale;
