using UnityEngine;

public class RefereeController : MonoBehaviour
{
    // BASE (da difficulty)
    private float baseViewDistance;
    private float baseConeAngle;
    private float baseRotationSpeed;

    // VALORI ATTIVI
    private float viewDistance;
    private float coneAngle;
    private float rotationSpeed;
    
    private float runtimeDistMult = 1f, runtimeAngleMult = 1f, runtimeRotMult = 1f;

// ramp multipliers (calcolati dal GameManager nel tempo)
    private float rampDistMult = 1f, rampAngleMult = 1f, rampRotMult = 1f;
    public float GetViewDistance() => viewDistance;
    public float GetConeAngle() => coneAngle;
    public Vector2 GetForward() => forward;

    private float currentAngle;
    private Vector2 forward;

    public void ResetPosition(Vector2 worldPos)
    {
        transform.position = worldPos;
        currentAngle = 0f;
        forward = Vector2.right;
    }

    public void ApplyDifficulty(DifficultySettings settings)
    {
        baseViewDistance = settings.refereeViewDistance;
        baseConeAngle = settings.refereeConeAngle;
        baseRotationSpeed = settings.refereeRotationSpeed;

        // reset buff
        ApplyBuff(baseViewDistance, baseConeAngle,baseRotationSpeed );
    }

    public void ApplyBuff(float distanceMult, float angleMult, float rotationMult)
    {
        rampDistMult = distanceMult;
        rampAngleMult = angleMult;
        rampRotMult = rotationMult;
        ApplyFinal();
    }

    public void ApplyRuntimeModifiers(float distMult, float angleMult, float rotMult)
    {
        runtimeDistMult = distMult;
        runtimeAngleMult = angleMult;
        runtimeRotMult = rotMult;
        ApplyFinal();
    }

    private void ApplyFinal()
    {
        viewDistance = baseViewDistance * rampDistMult * runtimeDistMult;
        coneAngle = baseConeAngle * rampAngleMult * runtimeAngleMult;
        rotationSpeed = baseRotationSpeed * rampRotMult * runtimeRotMult;
    }

    private void Update()
    {
        if (GameManager.I.State != GameState.Playing) return;

        currentAngle += rotationSpeed * Time.deltaTime;
        forward = new Vector2(
            Mathf.Cos(currentAngle * Mathf.Deg2Rad),
            Mathf.Sin(currentAngle * Mathf.Deg2Rad)
        );
    }

    public bool IsPlayerSeen(Vector2 playerPos)
    {
        Vector2 toPlayer = playerPos - (Vector2)transform.position;
        if (toPlayer.magnitude > viewDistance) return false;

        float angle = Vector2.Angle(forward, toPlayer);
        return angle <= coneAngle * 0.5f;
    }
}
