using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class DraggableFood : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerDownHandler,
    IPointerUpHandler
{
    [Header("Drag Settings")] [Tooltip("How smoothly the item follows the drag")] [Range(0.1f, 1f)]
    public float dragSmoothness = 0.8f;

    [Tooltip("Z-offset when dragging (brings item to front)")]
    public float dragZOffset = -1f;

    [Header("Visual Feedback")] [Tooltip("Scale multiplier when dragging")] [Range(0.8f, 1.5f)]
    public float dragScale = 1.05f;

    [Tooltip("Color when touched/dragging (darker)")]
    public Color touchedColor = new(0.7f, 0.7f, 0.7f, 1f);

    [Tooltip("Color when overlap is detected (reddish)")]
    public Color overlapColor = new(1f, 0.5f, 0.5f, 1f);

    [Header("iOS-Style Wiggle (Built-in)")] [Tooltip("Enable wiggle effect when dragging is enabled")]
    public bool enableWiggle = true;

    [Header("Collision Settings")] [Tooltip("Enable overlap prevention between items")]
    public bool preventOverlap = true;

    [Tooltip("Minimum distance between food items (based on sprite bounds)")] [Range(0f, 2f)]
    public float minDistanceBetweenItems = 0f;

    [Tooltip("Use sprite bounds for accurate collision detection")]
    public bool useSpriteBounds = true;

    [Header("Debug")] public bool enableDebugLogs = false;

    [Tooltip("Show visual gizmos for collision detection")]
    public bool showCollisionGizmos = false;

    // Authentic iOS wiggle constants (reverse-engineered from iOS SpringBoard)
    private const float WIGGLE_ROTATION = 1f; // ±1 degree (iOS standard)  
    private const float WIGGLE_SPEED = 20f; // ~0.1s per cycle (fast like iOS)
    private const float WIGGLE_POSITION = 0.01f; // ~1 pixel equivalent in Unity units

    // Private variables
    private bool isDraggingEnabled = false;
    private bool isDragging = false;
    private bool isTouched = false;
    private bool isWiggling = false;
    private bool isWigglePaused = false; // Paused for a drag; resumes when the drag ends
    private bool hasOverlap = false;

    // Transform values
    private Vector3 originalScale;
    private Color originalColor;
    private float originalZ;
    private Vector3 originalPosition;
    private Vector3 originalRotation;
    private Vector3 lastValidPosition;

    // Wiggle variables
    private float wigglePhaseOffset;
    private Coroutine wiggleCoroutine;

    // References
    private TableLayer tableLayer;
    private GamePhaseManager gamePhaseManager;
    private ServeableItem[] allFoodItems;
    private Camera mainCamera;
    private SpriteRenderer spriteRenderer;
    private Vector3 offset;

    // Collision detection
    private float itemRadius;
    /// The drag system's own collision radius for this item (read by FixedStation to keep things off the station)
    public float ItemRadius => itemRadius;
    // The overlap test uses the item's own rectangle (owner, 26 October 2026: bread turned red near the ice cream station
    // although they did not touch: a circle of half the longest side gave the wide station a large phantom margin above
    // and below). halfSize = half the collider's width and height, centreOffset = the collider's centre from the pivot.
    private Vector2 halfSize = new Vector2(0.25f, 0.25f), centreOffset;
    public Vector2 HalfSize => halfSize;
    public Vector2 CentreOffset => centreOffset;
    private Coroutine overlapCheckCoroutine;
    private static readonly WaitForSeconds OverlapCheckInterval = new(0.1f); // no per-tick allocation

    // Multi-touch: only the finger that pressed this item may drag it. A second finger landing on
    // the item mid-drag used to overwrite the offset and end the drag early.
    private const int NoPointer = int.MinValue;
    private int activePointerId = NoPointer;

    // NEW: Refill system integration
    private RefillableItem refillableItem;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        mainCamera = Camera.main;
        originalScale = transform.localScale;
        originalZ = transform.position.z;

        // Store original transform for wiggle
        originalPosition = transform.localPosition;
        originalRotation = transform.localEulerAngles;
        lastValidPosition = transform.position;

        // iOS-authentic random phase offset (prevents sync between items)
        wigglePhaseOffset = Random.Range(0f, 0.1f); // Random 0-100ms offset like iOS

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
            CalculateItemRadius();
        }

        // NEW: Get RefillableItem component
        refillableItem = GetComponent<RefillableItem>();
    }

    public void Initialize(TableLayer tableLayerRef, GamePhaseManager phaseManagerRef, ServeableItem[] foodItemsArray)
    {
        tableLayer = tableLayerRef;
        gamePhaseManager = phaseManagerRef;
        allFoodItems = foodItemsArray;

        // Recalculate radius in case sprite was loaded after Awake
        CalculateItemRadius();

        DebugLog($"Initialized {gameObject.name} with radius: {itemRadius}");
    }

    private void CalculateItemRadius()
    {
        if (useSpriteBounds)
        {
            // NEW: Use RefillableItem bounds if available (includes padding)
            Bounds bounds;
            if (refillableItem != null)
            {
                bounds = refillableItem.GetBoundsWithPadding();
                DebugLog($"Using RefillableItem bounds with padding for {gameObject.name}");
            }
            else
            {
                // Try BoxCollider (3D) first
                var boxCollider3D = GetComponent<BoxCollider>();
                if (boxCollider3D != null)
                {
                    bounds = boxCollider3D.bounds;
                    DebugLog($"Using BoxCollider (3D) bounds for {gameObject.name}");
                }
                else if (spriteRenderer != null && spriteRenderer.sprite != null)
                {
                    // Use actual sprite bounds for accurate collision
                    bounds = spriteRenderer.bounds;
                    DebugLog($"Using SpriteRenderer bounds for {gameObject.name}");
                }
                else
                {
                    // Fallback to default size
                    bounds = new Bounds(transform.position, Vector3.one * 0.5f);
                    DebugLog($"Using fallback bounds for {gameObject.name}");
                }
            }

            // Use the larger of width/height and divide by 2 for radius
            itemRadius = Mathf.Max(bounds.size.x, bounds.size.y) / 2f;
            // the rectangle from the collider's LOCAL centre and size: world bounds lag a frame behind a move, so measuring
            // the offset from them right after the layout placed the items gave stale numbers (26 October 2026)
            var bc = GetComponent<BoxCollider>(); var ls = transform.lossyScale;
            if (bc != null)
            {
                halfSize = new Vector2(Mathf.Abs(bc.size.x * ls.x), Mathf.Abs(bc.size.y * ls.y)) * 0.5f;
                centreOffset = new Vector2(bc.center.x * ls.x, bc.center.y * ls.y);
            }
            else if (spriteRenderer != null && spriteRenderer.sprite != null)
            {
                var sbb = spriteRenderer.sprite.bounds;
                halfSize = new Vector2(Mathf.Abs(sbb.extents.x * ls.x), Mathf.Abs(sbb.extents.y * ls.y));
                centreOffset = new Vector2(sbb.center.x * ls.x, sbb.center.y * ls.y);
            }
            else { halfSize = new Vector2(bounds.extents.x, bounds.extents.y); centreOffset = Vector2.zero; }
        }
        else
        {
            // Simple approximation based on transform scale
            itemRadius = Mathf.Max(transform.localScale.x, transform.localScale.y) * 0.5f;
            halfSize = new Vector2(itemRadius, itemRadius); centreOffset = Vector2.zero;
        }

        DebugLog($"Calculated radius for {gameObject.name}: {itemRadius}");
    }

    public void SetDraggingEnabled(bool enabled)
    {
        isDraggingEnabled = enabled;

        if (isDraggingEnabled)
        {
            // ✅ Check immediately when enabling
            CheckAndUpdateOverlapState();

            // ✅ Start periodic checking coroutine
            if (overlapCheckCoroutine == null)
                overlapCheckCoroutine = StartCoroutine(OverlapCheckLoop());

            if (enableWiggle && !isWiggling)
                StartWiggle();
        }
        else
        {
            // Phase switched to PLAYING while a finger was still dragging: finish the drag now,
            // otherwise the item stays enlarged at the drag Z and OnEndDrag is ignored forever.
            if (isDragging) StopDragging();
            isTouched = false;
            activePointerId = NoPointer;

            // ✅ Stop checking coroutine when disabled
            if (overlapCheckCoroutine != null)
            {
                StopCoroutine(overlapCheckCoroutine);
                overlapCheckCoroutine = null;
            }

            if (isWiggling || isWigglePaused)
                StopWiggle();

            // ✅ Clear overlap state when disabling
            hasOverlap = false;
            RestoreOriginalVisuals();
        }
    }

    // === WIGGLE FUNCTIONALITY ===

    private void StartWiggle()
    {
        if (isWiggling || !enableWiggle) return;

        isWiggling = true;
        wiggleCoroutine = StartCoroutine(WiggleCoroutine());

        DebugLog($"Started iOS wiggle for {gameObject.name}");
    }

    /// <summary>
    /// Coroutine that checks for overlaps periodically.
    /// Only runs when dragging is enabled, automatically stops when disabled.
    /// Replaces the Update() method with a more efficient approach.
    /// </summary>
    private IEnumerator OverlapCheckLoop()
    {
        while (isDraggingEnabled)
        {
            CheckAndUpdateOverlapState();
            yield return OverlapCheckInterval; // Check every 100ms
        }
    }

    /// <summary>
    /// Check current overlap state and update visuals if needed
    /// </summary>
    private void CheckAndUpdateOverlapState()
    {
        var currentOverlap = CheckOverlapAtPosition(transform.position);

        if (currentOverlap != hasOverlap)
        {
            hasOverlap = currentOverlap;

            // Update visuals based on current state
            if (hasOverlap)
                ApplyOverlapVisuals();
            else if (isTouched)
                ApplyTouchedVisuals();
            else
                RestoreOriginalVisuals();

            // Notify GamePhaseManager about overlap state change
            if (gamePhaseManager != null) gamePhaseManager.OnItemOverlapChanged();

            DebugLog($"Overlap state changed to: {hasOverlap}");
        }
    }

    private void StopWiggle()
    {
        if (!isWiggling && !isWigglePaused) return;

        isWiggling = false;
        isWigglePaused = false;

        if (wiggleCoroutine != null)
        {
            StopCoroutine(wiggleCoroutine);
            wiggleCoroutine = null;
        }

        // Reset transform to original state
        transform.localPosition = originalPosition;
        transform.localEulerAngles = originalRotation;

        DebugLog($"Stopped iOS wiggle for {gameObject.name}");
    }

    /// The arranging lesson carries this item for a moment (ArrangeLesson): its wiggle, which would hold it in place,
    /// waits meanwhile and goes on after.
    public void LessonHold(bool hold) { if (hold) PauseWiggle(); else ResumeWiggle(); }

    private void PauseWiggle()
    {
        if (!isWiggling) return;

        // Clear the running flag so ResumeWiggle/StartWiggle can restart the coroutine later.
        isWiggling = false;
        isWigglePaused = true;

        if (wiggleCoroutine != null)
        {
            StopCoroutine(wiggleCoroutine);
            wiggleCoroutine = null;
        }

        // Don't reset transform - keep current position
        DebugLog($"Paused wiggle for {gameObject.name}");
    }

    private void ResumeWiggle()
    {
        isWigglePaused = false;

        if (isDraggingEnabled && enableWiggle && !isWiggling)
            StartWiggle();
    }

    private IEnumerator WiggleCoroutine()
    {
        while (isWiggling && isDraggingEnabled && !isDragging)
        {
            var time = Time.time + wigglePhaseOffset;

            // iOS-authentic wiggle motion: rotation + subtle position
            var rotationWiggle = Mathf.Sin(time * WIGGLE_SPEED) * WIGGLE_ROTATION;
            var positionWiggleX = Mathf.Sin(time * WIGGLE_SPEED * 0.7f) * WIGGLE_POSITION;
            var positionWiggleY = Mathf.Cos(time * WIGGLE_SPEED * 0.9f) * WIGGLE_POSITION;

            // Apply wiggle
            transform.localEulerAngles = originalRotation + Vector3.forward * rotationWiggle;
            transform.localPosition = originalPosition + new Vector3(positionWiggleX, positionWiggleY, 0);

            yield return null;
        }
    }

    /// Moves a target position so the item's rectangle (centreOffset, halfSize) lies inside the table's interactive
    /// bounds; a rectangle wider or taller than the table is centred on it
    private Vector3 ClampRectToTable(Vector3 p)
    {
        if (tableLayer == null) return p;
        var tb = tableLayer.InteractiveBounds; if (tb.size.x <= 0f || tb.size.y <= 0f) return p;
        var minX = p.x + centreOffset.x - halfSize.x; var maxX = p.x + centreOffset.x + halfSize.x;
        var minY = p.y + centreOffset.y - halfSize.y; var maxY = p.y + centreOffset.y + halfSize.y;
        if (maxX - minX >= tb.size.x) p.x = tb.center.x - centreOffset.x; else if (minX < tb.min.x) p.x += tb.min.x - minX; else if (maxX > tb.max.x) p.x -= maxX - tb.max.x;
        if (maxY - minY >= tb.size.y) p.y = tb.center.y - centreOffset.y; else if (minY < tb.min.y) p.y += tb.min.y - minY; else if (maxY > tb.max.y) p.y -= maxY - tb.max.y;
        return p;
    }

    // === COLLISION DETECTION ===

    private bool CheckOverlapAtPosition(Vector3 testPosition)
    {
        if (!preventOverlap || allFoodItems == null) return false;

        foreach (var otherItem in allFoodItems)
        {
            if (otherItem == null || otherItem.gameObject == gameObject || !otherItem.gameObject.activeInHierarchy)
                continue;

            var otherPosition = otherItem.transform.position;

            // the two rectangles (ignore Z): overlap when they are closer than their half sizes on BOTH axes
            Vector2 otherHalf, otherOffset;
            var od = otherItem.GetComponent<DraggableFood>();
            if (od != null) { otherHalf = od.halfSize; otherOffset = od.centreOffset; }
            else { var r = GetItemRadius(otherItem); otherHalf = new Vector2(r, r); otherOffset = Vector2.zero; }
            var dx = Mathf.Abs(testPosition.x + centreOffset.x - (otherPosition.x + otherOffset.x));
            var dy = Mathf.Abs(testPosition.y + centreOffset.y - (otherPosition.y + otherOffset.y));
            if (dx < halfSize.x + otherHalf.x + minDistanceBetweenItems && dy < halfSize.y + otherHalf.y + minDistanceBetweenItems)
            {
                // Runs every drag frame: only build the string when it will be logged
                if (enableDebugLogs)
                    DebugLog($"Overlap detected with {otherItem.GetFoodType()} - dx {dx:F2}, dy {dy:F2}");
                return true;
            }
        }

        // the kitchen's pull handle, where the player put it on the table's edge (15 November 2026): no food on it
        if (PullHandle.TableOverlaps(new Vector2(testPosition.x + centreOffset.x, testPosition.y + centreOffset.y), halfSize)) return true;

        return false;
    }

    /// True when this item can be carried straight from one place to the other without lying on anything, and the end
    /// place is one a drag may leave it at (the day 2 lesson's hand, GamePhaseManager.LessonMove).
    public bool PathFree(Vector3 from, Vector3 to)
    {
        CalculateItemRadius();
        if ((ClampRectToTable(to) - to).sqrMagnitude > 0.0001f) return false;
        var others = FindObjectsOfType<DraggableFood>();   // the coffee machine too, which is not in the food list
        for (var k = 1; k <= 12; k++)
        {
            var at = Vector3.Lerp(from, to, k / 12f); if (CheckOverlapAtPosition(at)) return false;
            foreach (var o in others)
                if (o != null && o != this && Mathf.Abs(at.x + centreOffset.x - o.transform.position.x - o.centreOffset.x) < halfSize.x + o.halfSize.x + 0.05f
                    && Mathf.Abs(at.y + centreOffset.y - o.transform.position.y - o.centreOffset.y) < halfSize.y + o.halfSize.y + 0.05f) return false;
        }
        return true;
    }

    /// <summary>
    /// Public method to check if this item currently has overlap
    /// </summary>
    public bool HasOverlap()
    {
        return CheckOverlapAtPosition(transform.position);
    }

    private float GetItemRadius(ServeableItem item)
    {
        // Try to get DraggableFood component to use its calculated radius
        var draggable = item.GetComponent<DraggableFood>();
        if (draggable != null) return draggable.itemRadius;

        // NEW: Try to get RefillableItem bounds (now uses BoxCollider 3D)
        var refillable = item.GetComponent<RefillableItem>();
        if (refillable != null)
        {
            var bounds = refillable.GetBoundsWithPadding();
            return Mathf.Max(bounds.size.x, bounds.size.y) / 2f;
        }

        // Try BoxCollider (3D) first
        var boxCollider3D = item.GetComponent<BoxCollider>();
        if (boxCollider3D != null)
        {
            var bounds = boxCollider3D.bounds;
            return Mathf.Max(bounds.size.x, bounds.size.y) / 2f;
        }

        // Fallback: calculate from sprite renderer
        var sr = item.GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null && useSpriteBounds)
        {
            var bounds = sr.bounds;
            return Mathf.Max(bounds.size.x, bounds.size.y) / 2f;
        }

        // Default fallback
        return 0.5f;
    }

    // === DRAG FUNCTIONALITY ===

    private bool EnsureCamera()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        return mainCamera != null;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!isDraggingEnabled) return;
        if (Time.timeScale == 0f) return; // paused during arrangement: ignore like ServeableItem does
        if (activePointerId != NoPointer && eventData.pointerId != activePointerId) return; // second finger
        if (!EnsureCamera()) return;

        activePointerId = eventData.pointerId;
        isTouched = true;
        ApplyTouchedVisuals();

        var worldPos = mainCamera.ScreenToWorldPoint(eventData.position);
        worldPos.z = originalZ;
        offset = transform.position - worldPos;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointerId) return;
        isTouched = false;

        if (isDragging) return; // OnEndDrag (fired after OnPointerUp) finishes the drag and releases the pointer

        activePointerId = NoPointer;
        if (!isDraggingEnabled) return;

        // A tap without a drag must keep the red overlap tint; the periodic check only
        // repaints on state *changes*, so restoring unconditionally lost it until the next move.
        if (hasOverlap) ApplyOverlapVisuals();
        else RestoreOriginalVisuals();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!isDraggingEnabled) return;
        if (eventData.pointerId != activePointerId) return; // pointer down was rejected (paused / second finger)
        if (isDragging) return;
        StartDragging();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDraggingEnabled || !isDragging) return;
        if (eventData.pointerId != activePointerId) return;
        if (!EnsureCamera()) return;

        var worldPos = mainCamera.ScreenToWorldPoint(eventData.position);
        worldPos.z = originalZ;
        var targetPosition = worldPos + offset;

        // Clamp to table bounds: the item's whole drag rectangle stays on the table, not only its pivot (owner,
        // 26 October 2026: the ice cream station could be dragged off the bottom of the screen; its glasses hang under its pivot)
        if (tableLayer != null)
            targetPosition = ClampRectToTable(tableLayer.ClampToTableBounds(targetPosition));

        // Check for overlap at target position
        var wouldOverlap = CheckOverlapAtPosition(targetPosition);
        var overlapStateChanged = wouldOverlap != hasOverlap;

        // Update visual feedback
        if (wouldOverlap)
        {
            if (!hasOverlap)
            {
                hasOverlap = true;
                ApplyOverlapVisuals();
                DebugLog("Overlap detected - showing red but allowing movement");
            }
        }
        else
        {
            if (hasOverlap)
            {
                hasOverlap = false;
                ApplyTouchedVisuals();
            }
        }

        // ALWAYS allow movement (no blocking)
        var smoothPosition = Vector3.Lerp(transform.position, targetPosition, dragSmoothness);
        smoothPosition.z = originalZ + dragZOffset;
        transform.position = smoothPosition;

        // Update last valid position
        lastValidPosition = smoothPosition;
        lastValidPosition.z = originalZ;

        // Notify GamePhaseManager when overlap state changes
        if (overlapStateChanged && gamePhaseManager != null) gamePhaseManager.OnItemOverlapChanged();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointerId) return;
        activePointerId = NoPointer;

        // Not gated on isDraggingEnabled: if dragging was disabled mid-drag the drag was already
        // finished in SetDraggingEnabled(false) and isDragging is false here.
        if (isDragging) StopDragging();
    }

    private void StartDragging()
    {
        isDragging = true;
        transform.localScale = originalScale * dragScale;
        lastValidPosition = transform.position;
        lastValidPosition.z = originalZ;

        // Pause wiggle while dragging
        PauseWiggle();
    }

    private void StopDragging()
    {
        isDragging = false;
        transform.localScale = originalScale;

        // Snap to last valid position
        var finalPosition = lastValidPosition;
        finalPosition.z = originalZ;
        transform.position = finalPosition;

        // Update original position for wiggle
        UpdateOriginalPosition();

        // Resume wiggle if still enabled
        ResumeWiggle();

        // Re-evaluate overlap where the item actually landed and paint it right away
        hasOverlap = CheckOverlapAtPosition(finalPosition);
        if (hasOverlap) ApplyOverlapVisuals();
        else if (isTouched) ApplyTouchedVisuals();
        else RestoreOriginalVisuals();

        // Final check after drag ends
        if (gamePhaseManager != null) gamePhaseManager.OnItemOverlapChanged();
    }

    private void UpdateOriginalPosition()
    {
        originalPosition = transform.localPosition;
    }

    /// Moves the item by code and makes that its rest position, so the arrangement wiggle (which swings round
    /// originalPosition) does not pull it back to where the scene put it (18 October: the coconut tray slid back
    /// onto the ice cream station after being pushed off).
    /// Brings the item's whole rectangle onto the table from wherever the layout put it, by the same rule a drag
    /// uses. For the ice cream station (15 November 2026): it was placed by its box picture, and the glasses under the
    /// box hung below the allowed area, so after the first drag it could never be put back as low as it started.
    public void KeepRectOnTable()
    {
        CalculateItemRadius();
        SetRestPosition(ClampRectToTable(transform.position));
    }

    /// The bottom edge of the item's drag rectangle, in world units (fresh measure)
    public float RectBottom()
    {
        CalculateItemRadius();
        return transform.position.y + centreOffset.y - halfSize.y;
    }

    /// Where the item rests in the world, without the wiggle it may be in the middle of: what the save keeps (24 December
    /// 2026; Ready saved the wiggled place, so every food crept by up to 0.01 a day)
    public Vector3 RestPosition => !isWiggling ? transform.position : transform.parent != null ? transform.parent.TransformPoint(originalPosition) : originalPosition;

    public void SetRestPosition(Vector3 world)
    {
        world.z = transform.position.z;
        transform.position = world;
        originalPosition = transform.localPosition;
        lastValidPosition = world;
    }

    private void ApplyTouchedVisuals()
    {
        if (spriteRenderer != null) spriteRenderer.color = touchedColor;
    }

    private void ApplyOverlapVisuals()
    {
        if (spriteRenderer != null) spriteRenderer.color = overlapColor;
    }

    private void RestoreOriginalVisuals()
    {
        if (spriteRenderer != null) spriteRenderer.color = originalColor;
    }

    private void OnDisable()
    {
        // Deactivated mid-drag: settle the item without StopDragging(), which would try to
        // restart the wiggle coroutine on an object that is no longer active.
        if (isDragging)
        {
            isDragging = false;
            transform.localScale = originalScale;
            var finalPosition = lastValidPosition;
            finalPosition.z = originalZ;
            transform.position = finalPosition;
            UpdateOriginalPosition();
        }

        isTouched = false;
        hasOverlap = false;
        activePointerId = NoPointer;
        RestoreOriginalVisuals();

        // ✅ Stop overlap check coroutine if running
        if (overlapCheckCoroutine != null)
        {
            StopCoroutine(overlapCheckCoroutine);
            overlapCheckCoroutine = null;
        }

        // Clean up wiggle coroutine if object is disabled
        StopWiggle();
    }

    private void DebugLog(string message)
    {
        if (enableDebugLogs)
            Debug.Log($"DraggableFood ({gameObject.name}): {message}");
    }

    // === DEBUG VISUALIZATION ===

    private void OnDrawGizmos()
    {
        if (!showCollisionGizmos || !isDraggingEnabled) return;

        // Draw this item's collision radius
        Gizmos.color = hasOverlap ? Color.red : Color.green;
        Gizmos.DrawWireSphere(transform.position, itemRadius);

        // Draw minimum distance circle
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, itemRadius + minDistanceBetweenItems);

        // NEW: Draw refill padding if available
        if (refillableItem != null)
        {
            Gizmos.color = Color.blue;
            var bounds = refillableItem.GetBoundsWithPadding();
            Gizmos.DrawWireCube(bounds.center, bounds.size);
        }
    }
}