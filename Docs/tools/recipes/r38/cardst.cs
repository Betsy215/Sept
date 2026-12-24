var c = UnityEngine.GameObject.Find("RecipeCard");
var sm = SessionManager.Instance; var s = sm.GetCurrentSession();
string t = ""; if (c != null) foreach (var x in c.GetComponentsInChildren<TMPro.TextMeshProUGUI>()) t += x.name + "=" + x.text + "; ";
return "scene " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name + " lvl " + sm.GetCurrentLevelIndex() + " card " + (c != null) + " running " + RecipeCard.Running + " pending " + RecipeCard.Pending.Count + " | " + t + " chars " + string.Join(",", s.purchasedCharacters) + " ts " + UnityEngine.Time.timeScale;
