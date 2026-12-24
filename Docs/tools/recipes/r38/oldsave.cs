var sm = SessionManager.Instance; var s = sm.GetCurrentSession(); var sb = new System.Text.StringBuilder();
s.purchasedCharacters.RemoveAll(c => c == "Grandma" || c == "Businessman");
sb.Append("without them: ");
foreach (var d in new[] { 0, 2, 3, 5, 6, 9, 11, 12, 13, 15, 24, 27 }) sb.Append("idx" + d + "=" + string.Join("+", sm.CustomersDueAt(d).ToArray()) + " ");
sb.Append("| ad before: "); for (var d = 0; d < 39; d++) if (MapScreen.AdDueBefore(d)) sb.Append("ch" + Chapter.Of(d) + "d" + Chapter.DayInChapter(d) + " ");
return sb.ToString();
