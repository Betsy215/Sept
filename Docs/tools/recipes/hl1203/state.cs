var sm = SessionManager.Instance; var l = DayLesson.Current;
var cm = UnityEngine.Object.FindObjectOfType<CustomerManager>(); var os = UnityEngine.Object.FindObjectOfType<OrderSystem>();
var k = UnityEngine.SceneManagement.SceneManager.GetSceneByName("KitchenScene").isLoaded;
return "lesson " + (l != null ? l.name : "none") + " | hold " + CustomerManager.HoldArrivals + " | freeze " + (os != null && os.freezeTimer) + " | candyRunning " + CandyGift.Running + " | kitchen " + k + " | seen " + (sm != null && sm.LessonSeen("handle_anytime")) + " | ts " + Time.timeScale;
