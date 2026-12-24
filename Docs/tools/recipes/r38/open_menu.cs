if (UnityEditor.EditorApplication.isPlaying) return "already playing";
UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
return "opened " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name + " compiling " + UnityEditor.EditorApplication.isCompiling + " has StarRule.MoneyDay " + (typeof(StarRule).GetMethod("MoneyDay") != null) + " perks " + (System.Type.GetType("CustomerPerks, Assembly-CSharp") != null);
