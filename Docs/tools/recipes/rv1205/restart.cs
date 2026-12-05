// review 5 Dec 2026: press Restart in a running day, then try Pause while the ad is pending; report the frozen state
var lm = UnityEngine.Object.FindObjectOfType<LevelManager>(); if (lm == null) return "no LevelManager, scene " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
InterstitialAdService.DayPlayedThisLaunch = true;
var before = "ts " + Time.timeScale;
lm.RestartLevel();
var mid = "after Restart ts " + Time.timeScale + " paused " + lm.IsPaused();
lm.PauseGame(); lm.RestartLevel();
return before + " | " + mid + " | after Pause+Restart taps ts " + Time.timeScale + " paused " + lm.IsPaused();
