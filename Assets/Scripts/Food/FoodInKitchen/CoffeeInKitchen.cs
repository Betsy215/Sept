using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class CoffeeInKitchen : MonoBehaviour, IPointerClickHandler
{
    [Header("Audio")] public AudioClip refillSound;

    [Header("Pop Effect")] public float popScale = 1.3f;
    public float popDuration = 0.15f;
    public float returnDuration = 0.1f;

    [Header("Debug")] public bool enableDebugLogs = true;

    private Vector3 originalScale;
    private Coroutine popCoroutine;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    // Coffee is a chapter 1 food: no bags in another chapter's kitchen (owner, 18 December 2026: "we also need to hide
    // or show these items in kitchen based on chapters"). Fails open without a session, like KitchenFoodGate.
    private void Start()
    {
        var sm = SessionManager.Instance;
        if (sm != null && sm.HasActiveSession() && !sm.IsFoodItemActive("Coffee")) gameObject.SetActive(false);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (Time.timeScale == 0f) return; // paused: UI taps still arrive, gameplay must not

        DebugLog("Coffee clicked - refilling beans...");

        if (refillSound != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(refillSound);
            DebugLog("Playing refill sound");
        }

        var beanContainer = FindObjectOfType<BeanContainer>();
        if (beanContainer != null)
            beanContainer.RefillToFull();
        else
            DebugLog("ERROR: BeanContainer not found!");

        if (popCoroutine != null)
            StopCoroutine(popCoroutine);
        popCoroutine = StartCoroutine(PopEffect());
    }

    private IEnumerator PopEffect()
    {
        var targetScale = originalScale * popScale;

        var elapsed = 0f;
        while (elapsed < popDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            var t = Mathf.SmoothStep(0f, 1f, elapsed / popDuration);
            transform.localScale = Vector3.LerpUnclamped(originalScale, targetScale, t);
            yield return null;
        }

        transform.localScale = targetScale;

        elapsed = 0f;
        while (elapsed < returnDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            var t = Mathf.SmoothStep(0f, 1f, elapsed / returnDuration);
            transform.localScale = Vector3.LerpUnclamped(targetScale, originalScale, t);
            yield return null;
        }

        transform.localScale = originalScale;
    }

    private void DebugLog(string message)
    {
        if (enableDebugLogs) Debug.Log($"[CoffeeInKitchen] {message}");
    }
}