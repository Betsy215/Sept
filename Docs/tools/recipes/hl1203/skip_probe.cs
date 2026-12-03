var t = UnityEngine.Object.FindObjectOfType<TestTutorialSkip>(); if (t == null) return "no TestTutorialSkip";
var b = t.transform.GetComponentInChildren<UnityEngine.UI.Button>(true);
return "button " + (b != null && b.gameObject.activeInHierarchy) + " | lesson " + (DayLesson.Current != null) + " | seen " + SessionManager.Instance.LessonSeen("handle_anytime");
