var k = KitchenSceneManager.Instance;
return "card " + RecipeCard.Running + " demo " + RecipeDemo.Running + " played " + RecipeDemo.Played + " last [" + RecipeDemo.Last + "] kitchenOpen " + (k != null && k.IsKitchenOpen) + " ts " + UnityEngine.Time.timeScale + " scene " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name + " lvl " + SessionManager.Instance.GetCurrentLevelIndex();
