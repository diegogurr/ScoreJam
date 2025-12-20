using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class NPCController : MonoBehaviour
{
    // Tunables come only from DifficultySettings.
    private float baseMoveSpeed;
    private float moveSpeedMultiplier = 1f;
    private float steer;
    private float wanderRadius;
    private float targetReachedDistance;
    private float respawnDelay;
    private float respawnRandomBonus;

    public bool IsActive { get; private set; } = true;
    [SerializeField] private BoxCollider2D bounds;

    private Rigidbody2D rb;
    private Vector2 target;
    private float respawnTimer;
    private SpriteRenderer sr;
    private Collider2D col;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.freezeRotation = true;

        sr = GetComponentInChildren<SpriteRenderer>();
        col = GetComponent<Collider2D>();

        PickNewTarget();
    }

    public void ApplyDifficulty(DifficultySettings settings)
    {
        if (settings == null) return;
        baseMoveSpeed = settings.npcMoveSpeed;
        steer = settings.npcSteer;
        respawnDelay = settings.npcRespawnDelay;
        respawnRandomBonus = settings.npcRespawnRandomBonus;
        wanderRadius = settings.npcWanderRadius;
        targetReachedDistance = settings.npcTargetReachedDistance;
    }

    public void SetMoveSpeedMultiplier(float multiplier)
    {
        moveSpeedMultiplier = Mathf.Max(0f, multiplier);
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
        if (!IsActive) return;

        Vector2 dir = (target - (Vector2)transform.position).normalized;
        float speed = baseMoveSpeed * moveSpeedMultiplier;
        Vector2 desired = dir * speed;
        rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, desired, 1f - Mathf.Exp(-steer * Time.fixedDeltaTime));
    }

    public void OnHitBySlide()
    {
        if (!IsActive) return;

        IsActive = false;
        rb.linearVelocity = Vector2.zero;
        respawnTimer = respawnDelay + Random.Range(0f, respawnRandomBonus);

        if (sr) sr.enabled = false;
        if (col) col.enabled = false;
    }

    private void Respawn()
    {
        IsActive = true;
        PickNewTarget();

        if (sr) sr.enabled = true;
        if (col) col.enabled = true;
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

}
