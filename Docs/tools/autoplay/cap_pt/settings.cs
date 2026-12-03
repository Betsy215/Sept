// 2 Dec 2026 art review: open the settings card (the gear's own Animator trigger)
var s = UnityEngine.Object.FindObjectOfType<SettingsButtonsController>(); if (s == null) return "no settings";
if (s.settingsAnimator == null) return "no animator"; s.settingsAnimator.SetTrigger(s.showTrigger); return "settings shown";
