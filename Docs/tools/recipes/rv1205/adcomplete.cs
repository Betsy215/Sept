// as if the player watched the restart ad to the end
var svc = InterstitialAdService.Instance; if (svc == null) return "no ad service";
svc.OnUnityAdsShowComplete(InterstitialAdService.AdUnitId, UnityEngine.Advertisements.UnityAdsShowCompletionState.COMPLETED);
return "ad complete sent, ts " + Time.timeScale;
