// 27 Dec 2026 (20-day chapters): the next chapter's door, paid as soon as the player's OWN stars (earned + given - spent; the
// editor's 100 test stars left out) and the coins are there, through the game's own rule.
var sm = SessionManager.Instance; var s = sm.GetCurrentSession();
var own = sm.GetTotalStars() + s.starsGranted + s.starsFromCoins - s.starsSpent;
for (var c = 2; c <= 3; c++) {
    if (SessionManager.IsChapterOpen(c)) continue;
    var sp = SessionManager.StarPrice(c); var cp = SessionManager.CoinPrice(c);
    if (own < sp) return "D|stars " + own + " of " + sp + " for chapter " + c + "|wallet " + sm.GetTotalScore();
    if (!sm.CanAfford(cp)) return "D|saving coins " + sm.GetTotalScore() + " of " + cp + " for chapter " + c + "|stars " + own;
    var ok = sm.UnlockChapterWithStars(c);
    return "D|opened " + c + " " + ok + "|stars left " + (sm.GetTotalStars() + s.starsGranted + s.starsFromCoins - s.starsSpent) + "|wallet " + sm.GetTotalScore();
}
return "D|all open|stars " + own + "|wallet " + sm.GetTotalScore();
