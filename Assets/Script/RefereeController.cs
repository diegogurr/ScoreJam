using UnityEngine;

public class RefereeController : MonoBehaviour
{
    // BASE (da difficulty)
    private float baseViewDistance;
    private float baseConeAngle;

    // VALORI ATTIVI
    private float viewDistance;
    private float coneAngle;
    
    private float runtimeDistMult = 1f, runtimeAngleMult = 1f;

// ramp multipliers (calcolati dal GameManager nel tempo)
    private float rampDistMult = 1f, rampAngleMult = 1f;
    public float GetViewDistance() => viewDistance;
    public float GetConeAngle() => coneAngle;
    public Vector2 GetForward() => forward;

    private Vector2 forward;
    private Rigidbody2D rb;

    [Header("Facing / Cone Direction")]
    [Tooltip("If enabled (and a Rigidbody2D exists), the cone will point in the direction the referee is moving.")]
    [SerializeField] private bool forwardFromVelocity = true;
    [Tooltip("Minimum speed (world units/sec) required to update forward from velocity (prevents jitter when nearly still).")]
    [SerializeField] private float forwardMinSpeed = 0.05f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        forward = transform.right;
    }

    public void ResetPosition(Vector2 worldPos)
    {
        transform.position = worldPos;
        forward = transform.right;
    }

    public void ApplyDifficulty(DifficultySettings settings)
    {
        baseViewDistance = settings.refereeViewDistance;
        baseConeAngle = settings.refereeConeAngle;

        // reset buff
        ApplyBuff(baseViewDistance, baseConeAngle);
    }

    public void ApplyBuff(float distanceMult, float angleMult)
    {
        rampDistMult = distanceMult;
        rampAngleMult = angleMult;
        ApplyFinal();
    }

    public void ApplyRuntimeModifiers(float distMult, float angleMult)
    {
        runtimeDistMult = distMult;
        runtimeAngleMult = angleMult;
        ApplyFinal();
    }

    private void ApplyFinal()
    {
        viewDistance = baseViewDistance * rampDistMult * runtimeDistMult;
        coneAngle = baseConeAngle * rampAngleMult * runtimeAngleMult;

        // HARD CAPS (anti-ref-blind)
        viewDistance = Mathf.Max(viewDistance, baseViewDistance * 0.6f);
        coneAngle   = Mathf.Max(coneAngle,   baseConeAngle   * 0.55f);
    }


    private void Update()
    {
        if (GameManager.I.State != GameState.Playing) return;

        // Forward = movement direction (requested behavior).
        if (forwardFromVelocity && rb != null)
        {
            Vector2 v = rb.linearVelocity;
            if (v.sqrMagnitude >= forwardMinSpeed * forwardMinSpeed)
                forward = v.normalized;
            // else: keep last forward (so the cone doesn't snap when stopping)
        }
        else
        {
            // Fallback: forward follows the object's rotation.
            forward = transform.right;
        }
    }

    public bool IsPlayerSeen(Vector2 playerPos)
    {
        Vector2 toPlayer = playerPos - (Vector2)transform.position;
        if (toPlayer.magnitude > viewDistance) return false;

        float angle = Vector2.Angle(forward, toPlayer);
        return angle <= coneAngle * 0.5f;
    }
}
