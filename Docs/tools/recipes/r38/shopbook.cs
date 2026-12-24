var sm = SessionManager.Instance; if (sm == null) return "no session";
var s = sm.GetCurrentSession(); s.levelsCompleted = UnityEngine.Mathf.Max(s.levelsCompleted, 25); sm.SetCurrentLevel(25);
s.journalFilled = true; s.journal = new System.Collections.Generic.List<string>(); s.journalNew = new System.Collections.Generic.List<string>(); sm.EarnJournal("c3book", 34); sm.MarkJournalShown("c3book");
UnityEngine.SceneManagement.SceneManager.LoadScene("Shop"); return "shop asked; pages " + string.Join(",", sm.JournalPages().ToArray());
