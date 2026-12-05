var lm = UnityEngine.Object.FindObjectOfType<LevelManager>();
var cm = UnityEngine.Object.FindObjectOfType<CustomerManager>();
return "scene " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name + " ts " + Time.timeScale + " | day started " + (lm != null && lm.DayStarted) + " | paused " + (lm != null && lm.IsPaused()) + " | hold " + CustomerManager.HoldArrivals;
