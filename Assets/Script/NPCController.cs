using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class NPCController : MonoBehaviour
{
    // Tunables come only from DifficultySettings.
    private float moveSpeed = 2.5f;
    private Vector3 baseScale;

    private float baseMoveSpeed;
    private float moveSpeedMultiplier = 1f;
    private float steer;
    private float wanderRadius;
    private float targetReachedDistance;
    private float respawnDelay;
    private float respawnRandomBonus;
    private float runtimeNpcSpeedMult = 1f;
    public bool IsActive { get; private set; } = true;
    [SerializeField] private BoxCollider2D bounds;

    private Rigidbody2D rb;
    private Vector2 target;
    private float respawnTimer;
    private SpriteRenderer sr;
    private Collider2D col;
    private Renderer[] cachedRenderers;
    private Collider2D[] cachedColliders;

    [Header("Facing / Direction")]
    [SerializeField] private bool rotateToMovement = true;
    [Tooltip("Minimum movement speed (world units/sec) required to update facing.")]
    [SerializeField] private float rotateMinSpeed = 0.05f;
    [Tooltip("Angle offset applied after computing Atan2(dir.y, dir.x). Use -90 if your sprite faces 'up' by default.")]
    [SerializeField] private float facingAngleOffset = -90f;
    private Transform facingVisual;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.freezeRotation = true;

        sr = GetComponentInChildren<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        cachedRenderers = GetComponentsInChildren<Renderer>(includeInactive: true);
        cachedColliders = GetComponentsInChildren<Collider2D>(includeInactive: true);
        facingVisual = sr != null ? sr.transform : transform;

        baseScale = transform.localScale;

        PickNewTarget();
    }


    public void ApplyDifficulty(DifficultySettings settings)
    {
        if (settings == null) return;
        baseMoveSpeed = settings.npcMoveSpeed;
        moveSpeed = baseMoveSpeed; // poi verrà moltiplicato dal ramp

        steer = settings.npcSteer;
        respawnDelay = settings.npcRespawnDelay;
        respawnRandomBonus = settings.npcRespawnRandomBonus;
        wanderRadius = settings.npcWanderRadius;
        targetReachedDistance = settings.npcTargetReachedDistance;
    }
    public void ApplyRuntimeModifiers(float npcSpeedMult, float npcScaleMult)
    {
        runtimeNpcSpeedMult = npcSpeedMult;
        transform.localScale = baseScale * npcScaleMult;

        // aggiorna subito la velocità effettiva (con ramp attuale)
        SetMoveSpeedMultiplier(GameManager.I.NpcSpeedMultiplier);
    }

    public void SetMoveSpeedMultiplier(float rampMult)
    {
        float final = baseMoveSpeed * rampMult * runtimeNpcSpeedMult;
        // usa final nel tuo movimento (o assegnalo a una variabile moveSpeedCurrent)
        moveSpeed = final;
    }

    public void SetBounds(BoxCollider2D newBounds)
    {
        bounds = newBounds;
    }

    private void Update()
    {
        if (GameManager.I.State != GameState.Playing) return;

        if (!IsActive)
        {
            respawnTimer -= Time.deltaTime;
            if (respawnTimer <= 0f)
                Respawn();
            return;
        }

        if (((Vector2)transform.position - target).sqrMagnitude < targetReachedDistance * targetReachedDistance)
            PickNewTarget();
    }

    private void FixedUpdate()
    {
        if (GameManager.I != null && GameManager.I.State != GameState.Playing)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (!IsActive) return;

        Vector2 dir = (target - (Vector2)transform.position).normalized;
        float speed = moveSpeed * moveSpeedMultiplier;
        Vector2 desired = dir * speed;
        rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, desired, 1f - Mathf.Exp(-steer * Time.fixedDeltaTime));

        UpdateFacingFromVelocity(rb.linearVelocity);
    }

    public void StopMotion()
    {
        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }

    public void OnHitBySlide()
    {
        if (!IsActive) return;

        IsActive = false;
        rb.linearVelocity = Vector2.zero;
        respawnTimer = respawnDelay + Random.Range(0f, respawnRandomBonus);

        SetSelfAndChildrenEnabled(false);
    }

    public void ForceResetPosition(Vector2 worldPos)
    {
        // Bring back NPC if it was "killed" by slide
        IsActive = true;
        respawnTimer = 0f;

        SetSelfAndChildrenEnabled(true);

        rb.linearVelocity = Vector2.zero;
        transform.position = worldPos;
        PickNewTarget();
    }

    private void Respawn()
    {
        IsActive = true;
        PickNewTarget();

        SetSelfAndChildrenEnabled(true);
    }

    private void PickNewTarget()
    {
        Vector2 random = Random.insideUnitCircle * wanderRadius;
        Vector2 candidate = (Vector2)transform.position + random;

        if (bounds == null)
        {
            // Fallback: keep target around current position if bounds isn't assigned.
            target = candidate;
            return;
        }

        Bounds b = bounds.bounds;
        candidate.x = Mathf.Clamp(candidate.x, b.min.x, b.max.x);
        candidate.y = Mathf.Clamp(candidate.y, b.min.y, b.max.y);

        target = candidate;
    }

    private void SetSelfAndChildrenEnabled(bool enabled)
    {
        // Disabling only the first SpriteRenderer was leaving other child visuals/colliders alive.
        // We cache these arrays in Awake so this stays cheap at runtime.
        if (cachedRenderers != null)
        {
            for (int i = 0; i < cachedRenderers.Length; i++)
            {
                var r = cachedRenderers[i];
                if (r == null) continue;
                r.enabled = enabled;
            }
        }

        if (cachedColliders != null)
        {
            for (int i = 0; i < cachedColliders.Length; i++)
            {
                var c = cachedColliders[i];
                if (c == null) continue;
                c.enabled = enabled;
            }
        }
    }

    private void UpdateFacingFromVelocity(Vector2 velocity)
    {
        if (!rotateToMovement || facingVisual == null) return;

        if (velocity.sqrMagnitude < rotateMinSpeed * rotateMinSpeed)
            return;

        float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
        facingVisual.rotation = Quaternion.Euler(0f, 0f, angle + facingAngleOffset);
    }

}
