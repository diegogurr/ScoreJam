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

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.freezeRotation = true;

        sr = GetComponentInChildren<SpriteRenderer>();
        col = GetComponent<Collider2D>();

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

        if (sr) sr.enabled = false;
        if (col) col.enabled = false;
    }

    public void ForceResetPosition(Vector2 worldPos)
    {
        // Bring back NPC if it was "killed" by slide
        IsActive = true;
        respawnTimer = 0f;

        if (sr) sr.enabled = true;
        if (col) col.enabled = true;

        rb.linearVelocity = Vector2.zero;
        transform.position = worldPos;
        PickNewTarget();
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
