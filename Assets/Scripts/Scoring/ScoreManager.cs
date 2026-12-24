using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [Header("UI Elements")] public TextMeshProUGUI inGameScoreText; // For in-game score display
    public TextMeshProUGUI finalScoreText; // For level complete panel
    public TextMeshProUGUI totalScoreText; // Session total score
    public TextMeshProUGUI feedbackText; // For showing "+10 points!" etc.

    [Header("UI Overlay Elements")] public TextMeshProUGUI overlayScoreText; // Your new overlay score text

    [Header("Game References")] public OrderSystem orderSystem; // Reference to order system
    public LevelManager levelManager; // Reference to level manager
    public StarProgressBar starProgressBar;

    [Header("Per-Item Scoring Settings")] public int pointsPerItem = 10; // Points for each correct item served
    public int timeBonusMultiplier = 5; // Points per second remaining when order completed

    [Header("Item-Specific Points")] public ItemPointValues[] itemPoints; // Specific points for different items

    [Header("Score Popup Settings")]
    public bool enableScorePopups = true; // Set to false temporarily if animation still delayed

    public Canvas gameCanvas; // Assign your main game Canvas
    public TMP_FontAsset popupFont; // FIXED: Assign Beachday SDF font here
    public Sprite popupBackgroundSprite;

    [Header("Popup Management")] public bool clearPopupOnLevelEnd = true; // Clear popup when level ends
    public bool clearPopupOnLevelStart = true; // Clear popup when level starts

    [Header("Audio")] public AudioSource audioSource;
    public AudioClip pointsSound;
    public AudioClip bonusSound;
    public AudioClip penaltySound;

    // Score tracking
    private float currentScore = 0; // Level score (for star progress)
    public float currentOrderItemPoints = 0; // Track points for current order items
    private float totalTipsEarned = 0f;
    private float currentTipMultiplier = 1.0f;
    // What the wallet really got today, in whole dollars, as the receipts showed it: the day-end card reads these, so
    // its two lines are the sum of the day's receipts (26 November 2026; on a replayed day each order is rounded by itself).
    private float paidSaleToday = 0f, paidTipsToday = 0f;
    public float PaidSaleToday => paidSaleToday;
    public float PaidTipsToday => paidTipsToday;

    /// Share of each order's money that goes to the wallet: 1 on a first play, ReplayPayFactor on a day already
    /// finished (economy rebalance, 12 October 2026). The level score, and so the stars, still use the full value.
    [System.NonSerialized] public float payFactor = 1f;

    [Serializable]
    public class ItemPointValues
    {
        public string itemType;
        public int points;
    }

    private void Start()
    {
        // Try to auto-find the in-game score text if not assigned
        if (inGameScoreText == null)
        {
            // Look for common names for in-game score display
            GameObject[] possibleObjects =
            {
                GameObject.Find("scoreText"),
                GameObject.Find("ScoreText"),
                GameObject.Find("InGameScore"),
                GameObject.Find("CurrentScore"),
                GameObject.Find("LevelScore")
            };

            foreach (var obj in possibleObjects)
                if (obj != null)
                {
                    var textComponent = obj.GetComponent<TextMeshProUGUI>();
                    if (textComponent != null && obj != finalScoreText?.gameObject)
                    {
                        inGameScoreText = textComponent;
                        Debug.Log($"ScoreManager: Auto-found in-game score text: {obj.name}");
                        break;
                    }
                }
        }

        // Auto-find game canvas if not assigned
        if (gameCanvas == null)
        {
            gameCanvas = FindObjectOfType<Canvas>();
            if (gameCanvas != null)
            {
                Debug.Log("ScoreManager: Auto-found Canvas for popups");
            }
            else
            {
                Debug.LogWarning("ScoreManager: No Canvas found! Score popups will be disabled.");
                enableScorePopups = false;
            }
        }

        UpdateScoreUI();

        // Subscribe to session events
        SetupSessionEvents();

        // Update total score display
        UpdateTotalScoreUI();
    }

    // UPDATED: Enhanced session event setup
    private void SetupSessionEvents()
    {
        if (SessionManager.Instance != null)
        {
            // Remove old subscription to avoid duplicates
            SessionManager.Instance.OnTotalScoreChanged -= UpdateTotalScoreDisplay;
            // Subscribe to session total score changes
            SessionManager.Instance.OnTotalScoreChanged += UpdateTotalScoreDisplay;

            Debug.Log("ScoreManager: Subscribed to session total score changes");
        }
    }

    // UPDATED: Reset score method with popup clearing
    public void ResetScore()
    {
        currentScore = 0;
        currentOrderItemPoints = 0; // Reset current order tracking
        paidSaleToday = 0f; paidTipsToday = 0f; dayEnded = false;

        // Clear popup when starting new level
        if (clearPopupOnLevelStart) ClearScorePopup();

        UpdateScoreUI();
        if (starProgressBar != null)
            starProgressBar.UpdateDisplay(0);
        Debug.Log("Score reset for new level");
    }

    public void SetCurrentTipMultiplier(float multiplier)
    {
        currentTipMultiplier = multiplier;
        Debug.Log($"ScoreManager: Tip multiplier set to {multiplier}x");
    }

    public void AwardItemPoints(string itemType)
    {
        var points = GetPointsForItem(itemType);

        currentScore += points;
        currentOrderItemPoints += points; // Accumulate but don't add to session yet

        if (starProgressBar != null)
            starProgressBar.UpdateDisplay(currentScore);
        PlayPointsSound();
    }

    /// Points of one served item, also added to the level score (two customers: each order keeps its own total)
    public float AwardItemPointsValue(string itemType)
    {
        var points = GetPointsForItem(itemType);
        AwardItemPoints(itemType);
        return points;
    }

    /// Ice cream pays per scoop (owner, 18 October): the item's points times the scoops on the cone, one award
    public float AwardItemPointsValue(string itemType, int times)
    {
        times = Mathf.Max(1, times);
        var points = GetPointsForItem(itemType) * times;
        currentScore += points;
        currentOrderItemPoints += points;
        if (starProgressBar != null) starProgressBar.UpdateDisplay(currentScore);
        PlayPointsSound();
        return points;
    }

    /// Completion bonus for one order: its own points, time left and customer tip multiplier (12 October 2026)
    public void AwardOrderCompletionBonus(float remainingTime, float fullTime, float basepoints, float tipMultiplier)
    {
        currentFullTime = fullTime;   // the order's whole waiting time: the tip goes by the share left (Pay.Tip, 20 December 2026)
        AwardOrderCompletionBonus(remainingTime, basepoints, tipMultiplier);
        currentFullTime = 0f;
    }
    private float currentFullTime;

    public void AwardOrderCompletionBonus(float remainingTime, float basepoints, float tipMultiplier)
    {
        currentTipMultiplier = tipMultiplier;
        currentOrderItemPoints = basepoints;
        AwardOrderCompletionBonus(remainingTime, basepoints);
    }

    /// Expiry of one order: the points of what it got are still paid, no tip
    public void ApplyOrderExpiredPenalty(float pointsServed)
    {
        currentOrderItemPoints = pointsServed;
        ApplyOrderExpiredPenalty();
    }

    public void AwardOrderCompletionBonus(float remainingTime, float basepoints)
    {
        var timeBonusPoints = remainingTime * timeBonusMultiplier;
        var tipRaw = basepoints * timeBonusPoints / 100f * currentTipMultiplier;
        // since 20 December 2026 the tip is $ 1 to $ 5 by the waiting time left, and the food itself pays nothing (Pay)
        var tip = Pay.TipsOnly ? Pay.Tip(remainingTime, currentFullTime, currentTipMultiplier) : Money.Whole(tipRaw);   // whole dollars when earned (owner, 26 November 2026: no cents at all); it was cents
        totalTipsEarned += tip;

        currentScore += tip;

        // ADD ALL POINTS TO SESSION NOW
        // the sale and the tip are each rounded to a whole dollar after the replay share (7.50 -> 8): the receipt, the
        // day-end card and the wallet all use these two numbers
        var paidSale = Pay.TipsOnly ? 0f : Money.Whole(currentOrderItemPoints * payFactor);
        var paidTip = Pay.TipsOnly ? tip : Money.Whole(tip * payFactor);
        paidSaleToday += paidSale; paidTipsToday += paidTip;
        var totalPoints = paidSale + paidTip;
        if (SessionManager.Instance != null && SessionManager.Instance.HasActiveSession())
            SessionManager.Instance.AddScoreImmediately(totalPoints);

        UpdateScoreUI(); // Score display updates here
        if (starProgressBar != null)
            starProgressBar.UpdateDisplay(currentScore);

        var tipLevel = SimpleScorePopup.PendingTip; SimpleScorePopup.PendingTip = SimpleScorePopup.TipLevel.None;   // the finished order's level, for its receipt
        StartCoroutine(DelayedCombinedPopup(paidSale, paidTip, tipLevel));
        PlayBonusSound();

        currentOrderItemPoints = 0;
    }

    public float GetTotalTipsEarned()
    {
        return totalTipsEarned;
    }

    private bool dayEnded;   // OnLevelEnd has run and no new day has begun

    // NEW: Show one combined popup after order completion
    private IEnumerator DelayedCombinedPopup(float itemPoints, float timeBonus, SimpleScorePopup.TipLevel tipLevel = SimpleScorePopup.TipLevel.None)
    {
        // Wait for served item animation to finish
        yield return new WaitForSeconds(0.2f);
        if (dayEnded) yield break;   // a tip in the day's last 0.2 s: paid, but no receipt over the day-end card (24 December 2026)

        // Show combined popup
        SimpleScorePopup.NextTip = tipLevel;
        ShowScorePopup(itemPoints, timeBonus);
        SimpleScorePopup.NextTip = SimpleScorePopup.TipLevel.None;   // not left over for another popup when this one was not shown
    }

    public void ApplyOrderExpiredPenalty()
    {
        // FIX: Still award points earned before expiration (not since 20 December 2026: food pays nothing, a customer
        // who leaves tips nothing)
        if (currentOrderItemPoints > 0 && !Pay.TipsOnly)
        {
            // Add accumulated points to session (a whole dollar after the replay share, the same number on the receipt)
            var paidSale = Money.Whole(currentOrderItemPoints * payFactor);
            paidSaleToday += paidSale;
            if (SessionManager.Instance != null && SessionManager.Instance.HasActiveSession())
                SessionManager.Instance.AddScoreImmediately(paidSale);

            UpdateScoreUI(); // Update score display

            // Show popup with earned points (no bonus)
            StartCoroutine(DelayedCombinedPopup(paidSale, 0f));
        }

        ShowFeedback("Order Expired!", Color.red);
        PlayPenaltySound();

        currentOrderItemPoints = 0;
        Debug.Log("Order expired - awarded points for items served");
    }

    // UPDATED: Show level score instead of session total score
    private void UpdateScoreUI()
    {
        var displayScore = SessionManager.Instance != null ? SessionManager.Instance.GetTotalScore() : 0f;

        var scoreDisplayText = Money.Format(displayScore);

        if (inGameScoreText != null)
            inGameScoreText.text = scoreDisplayText;
        else
            Debug.LogWarning("ScoreManager: inGameScoreText is null!");

        if (finalScoreText != null)
            finalScoreText.text = "Level Score: " + currentScore.ToString("F2");

        if (overlayScoreText != null)
            overlayScoreText.text = scoreDisplayText;
    }

    // Update total score UI
    private void UpdateTotalScoreUI()
    {
        if (totalScoreText != null && SessionManager.Instance != null)
        {
            var totalScore = SessionManager.Instance.GetTotalScore();
            totalScoreText.text = "Total Score: " + totalScore.ToString("F2");
        }
    }

    // UPDATED: Callback for session total score changes
    private void UpdateTotalScoreDisplay(float f)
    {
        // Update dedicated total score text if you have one
        if (totalScoreText != null) totalScoreText.text = "Total Score: " + f.ToString("F2");

        Debug.Log($"ScoreManager: Total score updated to {f}");
    }

    // UPDATED: Now shows combined popup only
    private void ShowScorePopup(float basePoints, float bonusPoints = 0)
    {
        if (!enableScorePopups)
        {
            Debug.Log("Score popups are disabled in settings");
            return;
        }

        if (gameCanvas == null)
        {
            Debug.LogError("gameCanvas is null! Cannot create popup.");
            return;
        }

        Debug.Log($"Creating COMBINED popup: itemPoints={basePoints}, timeBonus={bonusPoints}");

        // Create one popup with combined points
        var popup = SimpleScorePopup.CreateCombinedPopupWithFont(
            gameCanvas.transform,
            basePoints,
            bonusPoints,
            popupFont,
            popupBackgroundSprite
        );
    }

    // NEW: Method to manually clear current popup
    public void ClearScorePopup()
    {
        SimpleScorePopup.ClearCurrentPopup();
    }

    // NEW: Method called when level ends (call this from LevelManager)
    public void OnLevelEnd()
    {
        // Clear popup when level ends if enabled
        if (clearPopupOnLevelEnd) ClearScorePopup();
        dayEnded = true;

        Debug.Log("ScoreManager: Level ended");
    }


    // Helper method to get points for specific item types
    private int GetPointsForItem(string itemType)
    {
        // Check if there are specific points for this item type
        foreach (var itemPoint in itemPoints)
            if (itemPoint.itemType == itemType)
                return itemPoint.points;

        // Return default points if no specific value found
        return pointsPerItem;
    }

    private void AddScore(float points)
    {
        currentScore += points;

        // UNCOMMENT THIS LINE:
        if (SessionManager.Instance != null && SessionManager.Instance.HasActiveSession())
            SessionManager.Instance.AddScoreImmediately(points);

        UpdateScoreUI();
        if (starProgressBar != null)
            starProgressBar.UpdateDisplay(currentScore);
    }

    // Helper method to show feedback text
    private void ShowFeedback(string message, Color? color = null)
    {
        if (feedbackText != null)
        {
            feedbackText.text = message;
            feedbackText.color = color ?? Color.green;

            // Auto-hide feedback after a delay
            CancelInvoke("HideFeedback");
            Invoke("HideFeedback", 2f);
        }
        else
        {
            // If no feedback text component, just log it
            Debug.Log($"Score Feedback: {message}");
        }
    }

    private void HideFeedback()
    {
        if (feedbackText != null)
            feedbackText.text = "";
    }

    // Audio methods
    private void PlayPointsSound()
    {
        if (audioSource != null && pointsSound != null)
            audioSource.PlayOneShot(pointsSound);
        else if (AudioManager.Instance != null) AudioManager.Instance.PlayItemPickup();
    }

    private void PlayBonusSound()
    {
        if (audioSource != null && bonusSound != null)
            audioSource.PlayOneShot(bonusSound);
        else if (AudioManager.Instance != null) AudioManager.Instance.PlayOrderComplete();
    }

    private void PlayPenaltySound()
    {
        if (audioSource != null && penaltySound != null) audioSource.PlayOneShot(penaltySound);
    }

    // Clean up events when destroyed
    private void OnDestroy()
    {
        if (SessionManager.Instance != null) SessionManager.Instance.OnTotalScoreChanged -= UpdateTotalScoreDisplay;
    }

    // Public getters
    public float GetCurrentScore()
    {
        return currentScore;
    }
}