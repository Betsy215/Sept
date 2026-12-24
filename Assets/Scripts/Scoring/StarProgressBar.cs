using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class StarProgressBar : MonoBehaviour
{
    [Header("Star GameObjects")]
    public Transform star1;
    public Transform star2;
    public Transform star3;
    
    [Header("Star UI Images")]
    public Image star1Image;
    public Image star2Image;
    public Image star3Image;
    
    [Header("Star Sprites")]
    public Sprite starFilledSprite;
    public Sprite starUnfilledSprite;
    
    [Header("Optional Text Displays")]
    public TextMeshProUGUI currentScoreText;
    public TextMeshProUGUI nextStarText;
    public TextMeshProUGUI performanceText;
    
    [Header("Animation Settings")]
    public bool useAnimations = true;
    
    [Header("Level Data")]
    public LevelData currentLevelData;
    
    private float lastDisplayedScore = -1;
    private OrderSystem orderSystem;
    private LevelManager levelManager;
    private bool dayClosed;   // the day has ended: the stars are the exact count, nothing more is expected
    private bool[] starStates = new bool[3];
    private Vector3[] originalStarScales = new Vector3[3];
    private Coroutine[] starAnimations = new Coroutine[3];
    private bool originalScalesStored = false;

    // Awake, not Start: LevelManager.Start() calls Initialize() -> UpdateDisplay(0) before this
    // component's Start() ran, and an animation started then lerped from an all-zero
    // originalStarScales, leaving the star invisible.
    void Awake()
    {
        StoreOriginalStarScales();
        AutoFindComponents();
    }

    void Start()
    {
        InitializeStars();
    }

    void OnDisable()
    {
        // Coroutines die when the object is deactivated; don't leave a star frozen mid-pop
        for (int i = 0; i < 3; i++)
        {
            starAnimations[i] = null;
            Transform star = GetStarTransform(i);
            if (star != null && originalScalesStored) star.localScale = originalStarScales[i];
        }
    }
    
    void AutoFindComponents()
    {
        // Look for Image components instead of SpriteRenderer
        if (star1 != null && star1Image == null)
            star1Image = star1.GetComponent<Image>();
            
        if (star2 != null && star2Image == null)
            star2Image = star2.GetComponent<Image>();
            
        if (star3 != null && star3Image == null)
            star3Image = star3.GetComponent<Image>();
    }
    
    public void Initialize(LevelData levelData)
    {
        currentLevelData = levelData;
        dayClosed = false; forced = -1;
        InitializeStars();

        // Stars whose threshold is 0 (or that a level starts with already met) are shown filled
        // without the "earned" pop; the pop is for stars earned during play.
        UpdateDisplay(0, animate: false);
    }

    void InitializeStars()
    {
        SetAllStarsUnfilled();
    }

    void StoreOriginalStarScales()
    {
        if (originalScalesStored) return;
        originalStarScales[0] = star1 != null ? star1.localScale : Vector3.one;
        originalStarScales[1] = star2 != null ? star2.localScale : Vector3.one;
        originalStarScales[2] = star3 != null ? star3.localScale : Vector3.one;
        originalScalesStored = true;
    }

    public void UpdateDisplay(float currentScore)
    {
        UpdateDisplay(currentScore, useAnimations);
    }

    /// The day has ended: from here the stars are the exact count of the day's customers (LevelManager.OnLevelComplete
    /// calls this before it reads and saves them).
    public void CloseDay()
    {
        dayClosed = true;
        RefreshStars();
    }

    /// The day's stars as counted elsewhere (a chapter 3 day counts its own customers; 21 December 2026).
    public void Force(int stars) { forced = Mathf.Clamp(stars, 0, 3); dayClosed = true; RefreshStars(); }
    /// The same while the day runs: chapter 3's stars follow the day's money (23 December 2026).
    public void Live(int stars) { forced = Mathf.Clamp(stars, 0, 3); RefreshStars(); }
    private int forced = -1;
    private ScoreManager moneySource;   // the day's tips, for the money stars of chapters 1 and 2

    /// A customer's order has closed (served or lost): the stars may have changed though the money has not.
    public void RefreshStars()
    {
        UpdateDisplay(lastDisplayedScore < 0 ? 0 : lastDisplayedScore, useAnimations);
    }

    void UpdateDisplay(float currentScore, bool animate)
    {
        lastDisplayedScore = currentScore;

        UpdateStars(currentScore, animate);
        UpdateTexts(currentScore);
    }

    void UpdateStars(float currentScore, bool animate)
    {
        if (currentLevelData == null) return;
        
        // Stars from the customers served, not from money (owner, 14 November 2026; StarRule). The level's money lines
        // (LevelData.starThreshold1..3) are no longer read here.
        if (orderSystem == null) orderSystem = FindObjectOfType<OrderSystem>();
        int earned = 0;
        if (orderSystem != null)
        {
            // During the day: what the day will end on if everyone still to come is served (StarRule.StarsSoFar).
            // Once the day is closed (CloseDay), or without a running clock, the customers counted are all there is.
            if (levelManager == null) levelManager = FindObjectOfType<LevelManager>();
            int toCome = 0;
            if (!dayClosed && levelManager != null && levelManager.DayStarted && !levelManager.DayOver)
                toCome = StarRule.StillToCome(orderSystem.CustomersServed - orderSystem.ServedWhileFrozen, orderSystem.CustomersLost, orderSystem.OpenOrders,
                    levelManager.DayDuration - levelManager.DayTimeLeft, levelManager.DayTimeLeft);
            else if (!dayClosed) toCome = orderSystem.OpenOrders;
            earned = StarRule.StarsSoFar(orderSystem.CustomersServed, orderSystem.CustomersLost, toCome);
        }
        // Chapters 1 and 2 since 24 December 2026: the day's tips against the day's line (StarRule.MoneyStars); the stars
        // now fill as the money comes in, as in chapter 3, instead of starting at three and falling
        var session = SessionManager.Instance;
        if (session != null && StarRule.MoneyDay(session.GetCurrentLevelIndex()))
        {
            if (moneySource == null) moneySource = FindObjectOfType<ScoreManager>();
            earned = StarRule.MoneyStars(moneySource != null ? moneySource.PaidTipsToday : 0f, StarRule.MoneyTarget(session.GetCurrentLevelIndex()));
        }
        if (forced >= 0) earned = forced;
        bool[] newStarStates = { earned >= 1, earned >= 2, earned >= 3 };
        
        for (int i = 0; i < 3; i++)
        {
            if (newStarStates[i] != starStates[i])
            {
                starStates[i] = newStarStates[i];
                UpdateStarVisual(i, newStarStates[i]);
                
                // StartCoroutine throws if the GameObject is inactive in the hierarchy
                if (newStarStates[i] && animate && useAnimations && gameObject.activeInHierarchy)
                {
                    // Equal thresholds / a reset-then-earn in quick succession can re-trigger the
                    // same star while its pop is still running; restart instead of stacking.
                    if (starAnimations[i] != null) StopCoroutine(starAnimations[i]);
                    starAnimations[i] = StartCoroutine(AnimateStarEarned(i));
                }
            }
        }
    }
    
    void UpdateStarVisual(int starIndex, bool isEarned)
    {
        // Use Image component instead of SpriteRenderer
        Image starImage = GetStarImage(starIndex);
        if (starImage == null) return;

        starImage.sprite = isEarned ? starFilledSprite : starUnfilledSprite;
    }
    
    // New method to get Image component instead of SpriteRenderer
    Image GetStarImage(int starIndex)
    {
        switch (starIndex)
        {
            case 0: return star1Image;
            case 1: return star2Image;
            case 2: return star3Image;
            default: return null;
        }
    }
    
    void UpdateTexts(float currentScore)
    {
        if (currentScoreText != null)
        {
            currentScoreText.text = $"Score: {currentScore:F0}";
        }
        
        if (nextStarText != null && currentLevelData != null)
        {
            float scoreToNext = currentLevelData.GetScoreToNextStar(currentScore);
            if (scoreToNext > 0)
            {
                nextStarText.text = $"{scoreToNext:F0} to next star";
            }
            else
            {
                nextStarText.text = "Max stars earned!";
            }
        }
        
        if (performanceText != null && currentLevelData != null)
        {
            performanceText.text = currentLevelData.GetPerformanceDescription(currentScore);
        }
    }
    
    void SetAllStarsUnfilled()
    {
        for (int i = 0; i < 3; i++)
        {
            starStates[i] = false;
            UpdateStarVisual(i, false);
        }
    }
    
    public void SetStarSprites(Sprite filled, Sprite unfilled)
    {
        starFilledSprite = filled;
        starUnfilledSprite = unfilled;
        
        for (int i = 0; i < 3; i++)
        {
            UpdateStarVisual(i, starStates[i]);
        }
    }
    
    public int GetEarnedStarsCount()
    {
        int count = 0;
        for (int i = 0; i < 3; i++)
        {
            if (starStates[i]) count++;
        }
        return count;
    }
    
    IEnumerator AnimateStarEarned(int starIndex)
    {
        Transform starTransform = GetStarTransform(starIndex);
        if (starTransform == null) yield break;

        StoreOriginalStarScales();
        Vector3 originalScale = originalStarScales[starIndex];
        if (originalScale == Vector3.zero) originalScale = Vector3.one; // never animate a star to nothing
        Vector3 targetScale = originalScale * 1.2f;
        
        // Scale up
        float duration = 0.3f;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            float t = elapsed / duration;
            starTransform.localScale = Vector3.Lerp(originalScale, targetScale, t);
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        // Scale back down
        elapsed = 0f;
        while (elapsed < duration)
        {
            float t = elapsed / duration;
            starTransform.localScale = Vector3.Lerp(targetScale, originalScale, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        starTransform.localScale = originalScale;
        starAnimations[starIndex] = null;
    }
    
    Transform GetStarTransform(int starIndex)
    {
        switch (starIndex)
        {
            case 0: return star1;
            case 1: return star2;
            case 2: return star3;
            default: return null;
        }
    }
}