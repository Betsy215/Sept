using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// The coffee machine on the table. A tap (through the EventSystem, like ServeableItem) consumes
/// one bean and plays the brew animation; animation events add the cups to the Coffee item.
/// </summary>
public class CoffeeMachine : MonoBehaviour, IDraggable, IUpgradeable, IPointerClickHandler
{
    [Header("References")] [SerializeField]
    private BeanContainer beanContainer;

    [SerializeField] private RefillableItem coffeeRefillableItem;
    [SerializeField] private Animator animator;

    [Tooltip("Canvas that holds the pause / level-complete popups. Taps are ignored while it is active. Auto-found from a ServeableItem if not assigned.")]
    [SerializeField] private GameObject popupCanvas;

    [Header("Upgrade Level Sprites")] [SerializeField]
    private Sprite level2Sprite;

    private SpriteRenderer spriteRenderer;
    private bool isBrewing = false;
    private int currentUpgradeLevel = 1;
    private int cupsBrewedThisSession = 0;

    // Level the running brew was started with.
    private int activeBrewingLevel = 1;

    // A level-2 machine always brews two cups: the shop card says "two cups per brew", and with one cup still on the
    // tray it brewed only one (owner's play test, 14 November 2026). When the tray has room for one cup only, the
    // second waits under the wand (the brew's own frame "1-66") and goes to the tray the moment a cup is served; the
    // machine starts no new brew until then.
    private bool cupWaiting;
    private Sprite cupWaitingSprite;

    // False during the arrangement phase, where a tap on the machine is the start of a drag.
    private bool brewingEnabled = true;

    // Light and sounds while it brews (owner, 14 November 2026): the round button glows from the tap to the last cup,
    // a pour sound runs with the stream and a steam sound with each milk foam. The sounds follow the animation's own
    // frames (the first pour frame, each foam frame), so they can never run ahead of the picture; the steam waits a
    // moment more, until the wand is seen in the cup (owner, 14 November: "the foam sound needs a small delay").
    private const float FoamSoundDelay = 0.2f;
    // Brew time (owner, 29 November 2026: "make coffee brew faster by 1 seconds"): the clips are 5 s (one cup) and 6.92 s
    // (two cups); each is played that much faster (4 s and 5.92 s), so the cups and the sounds still follow the frames.
    private const float OneCupClip = 5f, TwoCupClip = 6.9167f, BrewSecondsCut = 1f;
    private SpriteRenderer brewLight;
    private Coroutine brewFx;

    private void Start()
    {
        Debug.Log($"🟢 CoffeeMachine Start() - currentUpgradeLevel: {currentUpgradeLevel}, Time: {Time.frameCount}");

        if (beanContainer == null)
            beanContainer = GetComponentInChildren<BeanContainer>();

        if (animator == null)
            animator = GetComponent<Animator>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (popupCanvas == null)
        {
            var anyServeable = FindObjectOfType<ServeableItem>();
            if (anyServeable != null) popupCanvas = anyServeable.popupCanvas;
        }

        if (animator != null && !isBrewing)
            animator.enabled = false;
    }

    /// <summary>
    /// IDraggable: GamePhaseManager turns dragging on for the arrangement phase and off for play.
    /// Brewing is only allowed while dragging is off, so a tap during arrangement never consumes a bean.
    /// </summary>
    public void SetDraggingEnabled(bool enabled)
    {
        brewingEnabled = !enabled;

        var draggable = GetComponent<DraggableFood>();
        if (draggable == null && enabled)
            draggable = gameObject.AddComponent<DraggableFood>();

        if (draggable != null)
            draggable.SetDraggingEnabled(enabled);
    }

    private bool CanAcceptInput()
    {
        if (!brewingEnabled) return false;
        if (Time.timeScale == 0f) return false; // paused
        if (popupCanvas != null && popupCanvas.activeInHierarchy) return false; // pause / level-complete popup is up
        return true;
    }

    // Fires only when the finger went down and came back up on this machine (or its bean container).
    public void OnPointerClick(PointerEventData eventData)
    {
        if (!CanAcceptInput()) return;

        if (CanBrew())
            StartBrewing();
    }

    private bool CanBrew()
    {
        if (isBrewing || cupWaiting) return false;
        if (beanContainer == null || coffeeRefillableItem == null) return false;

        return beanContainer.HasEnoughBeans(1) && coffeeRefillableItem.HasSpace(1);
    }

    private void StartBrewing()
    {
        isBrewing = true;
        cupsBrewedThisSession = 0;

        beanContainer.ConsumeBeans(1);
        Debug.Log($"☕ Consumed 1 bean. Level {currentUpgradeLevel} machine starting...");

        activeBrewingLevel = currentUpgradeLevel >= 2 ? 2 : 1;

        if (animator != null)
        {
            animator.enabled = true;
            animator.Rebind(); // force immediate reinitialization
            animator.SetInteger("BrewingLevel", activeBrewingLevel);
            animator.SetTrigger("StartBrewing");
            var clip = activeBrewingLevel == 2 ? TwoCupClip : OneCupClip; animator.speed = clip / (clip - BrewSecondsCut);
            Debug.Log($"🟢 Animator triggered - BrewingLevel: {activeBrewingLevel}");
        }
        else
        {
            // No animator to raise the finish events: deliver the cups right away instead of
            // leaving the machine stuck in isBrewing forever with a bean gone.
            Debug.LogWarning("CoffeeMachine: no Animator - brewing instantly");
            OnFinish1Cup();
            if (isBrewing) OnFinish2Cup();
        }

        if (isBrewing) BrewFeedback(true);
    }

    /// The button's light (a child sprite on the frames' own 512 canvas, Resources/Coffee/brew_light) and the brew sounds.
    private void BrewFeedback(bool on)
    {
        if (brewFx != null) { StopCoroutine(brewFx); brewFx = null; }
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (on && brewLight == null && spriteRenderer != null)
        {
            var lit = Resources.Load<Sprite>("Coffee/brew_light");
            if (lit != null)
            {
                var go = new GameObject("BrewLight"); go.transform.SetParent(transform, false);
                brewLight = go.AddComponent<SpriteRenderer>(); brewLight.sprite = lit;
            }
        }
        if (brewLight != null)
        {
            if (spriteRenderer != null) { brewLight.sortingLayerID = spriteRenderer.sortingLayerID; brewLight.sortingOrder = spriteRenderer.sortingOrder + 1; }
            brewLight.enabled = on;
        }
        if (on && isActiveAndEnabled) brewFx = StartCoroutine(BrewSounds());
    }

    private System.Collections.IEnumerator BrewSounds()
    {
        string shown = null;
        while (isBrewing)
        {
            var frame = spriteRenderer != null && spriteRenderer.sprite != null ? spriteRenderer.sprite.name : null;
            if (frame != shown)
            {
                shown = frame;
                if (frame == "1-66") cupWaitingSprite = spriteRenderer.sprite;   // one finished cup under the wand
                if (frame == "0-2" || frame == "1-2") PlayBrewSound("Coffee/coffee_pour");          // the stream starts (one cup, two cups)
                else if (frame == "1-5" || frame == "1-6")                                           // the wand goes into a cup
                {
                    yield return new WaitForSeconds(FoamSoundDelay);
                    if (isBrewing) PlayBrewSound("Coffee/coffee_steam");
                }
            }
            yield return null;
        }
        brewFx = null;
    }

    private static void PlayBrewSound(string path)
    {
        var clip = Resources.Load<AudioClip>(path);
        if (clip != null && AudioManager.Instance != null) AudioManager.Instance.PlaySFX(clip);
    }

    // Animation event
    public void OnFinish1Cup()
    {
        if (!isBrewing) return; // stray event from a looping clip after completion

        cupsBrewedThisSession++;

        if (coffeeRefillableItem != null)
            coffeeRefillableItem.IncreaseCount(1);

        Debug.Log($"☕ Cup 1 done! Cups this session: {cupsBrewedThisSession}");

        // Decide on the level this brew was started with, not the upgrade level: a level-2
        // machine that had room for only one cup plays the 1-cup clip, which never reaches
        // OnFinish2Cup, and the clip loops - every loop would add a free cup.
        if (activeBrewingLevel == 1)
            CompleteBrewing();
        // Level 2: animation continues automatically to OnFinish2Cup — no extra bean consumed
    }

    // Animation event
    public void OnFinish2Cup()
    {
        if (!isBrewing) return;

        if (activeBrewingLevel >= 2)
        {
            cupsBrewedThisSession++;

            if (coffeeRefillableItem != null)
            {
                if (coffeeRefillableItem.HasSpace(1)) coffeeRefillableItem.IncreaseCount(1);
                else cupWaiting = true;   // the tray is full: the cup stays on the machine (Update hands it over)
            }

            Debug.Log($"☕ Cup 2 done! Total cups brewed: {cupsBrewedThisSession}{(cupWaiting ? " (waiting on the machine)" : "")}");
        }

        CompleteBrewing();
    }

    // Also raised as an animation event at the end of both brew clips.
    private void CompleteBrewing()
    {
        if (!isBrewing) return;
        isBrewing = false;

        if (animator != null)
            animator.enabled = false;

        BrewFeedback(false);
        RestoreUpgradeSprite();
        if (cupWaiting && cupWaitingSprite != null && spriteRenderer != null) spriteRenderer.sprite = cupWaitingSprite;

        Debug.Log($"✅ Brewing complete! Level {currentUpgradeLevel} machine finished {cupsBrewedThisSession} cup(s).");
        cupsBrewedThisSession = 0;
    }

    /// The cup waiting on the machine goes to the tray as soon as there is room for it.
    private void Update()
    {
        if (!cupWaiting || coffeeRefillableItem == null || !coffeeRefillableItem.HasSpace(1)) return;
        cupWaiting = false;
        coffeeRefillableItem.IncreaseCount(1);
        RestoreUpgradeSprite();
    }

    private void RestoreUpgradeSprite()
    {
        if (spriteRenderer == null) return;

        switch (currentUpgradeLevel)
        {
            case 2:
                if (level2Sprite != null)
                    spriteRenderer.sprite = level2Sprite;
                break;
            case 1:
            default:
                break;
        }
    }

    public void SetUpgradeLevel(int level)
    {
        Debug.Log($"🟡 CoffeeMachine SetUpgradeLevel({level}) called - Time: {Time.frameCount}");
        currentUpgradeLevel = level;

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
        if (animator == null)
            animator = GetComponent<Animator>();

        if (spriteRenderer != null)
            switch (currentUpgradeLevel)
            {
                case 2:
                    if (level2Sprite != null)
                    {
                        spriteRenderer.sprite = level2Sprite;
                        Debug.Log($"🎨 CoffeeMachine: Updated to Level 2 sprite");
                    }
                    else
                    {
                        Debug.LogWarning("⚠️ level2Sprite not assigned in Inspector!");
                    }

                    break;

                case 1:
                default:
                    Debug.Log($"🎨 CoffeeMachine: Using Level 1 sprite (default)");
                    break;
            }
        else
            Debug.LogError("❌ CoffeeMachine: SpriteRenderer not found!");

        Debug.Log($"⬆️ CoffeeMachine: Upgrade level set to {level}");
    }
}