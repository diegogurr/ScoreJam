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

    public float GetViewDistance() => viewDistance;
    public float GetConeAngle() => coneAngle;
    public Vector2 GetForward() => forward;

    private float currentAngle;
    private Vector2 forward;

    public void ApplyDifficulty(DifficultySettings settings)
    {
        baseViewDistance = settings.refereeViewDistance;
        baseConeAngle = settings.refereeConeAngle;
        baseRotationSpeed = settings.refereeRotationSpeed;

        // reset buff
        ApplyBuff(1f, 1f, 1f);
    }

    public void ApplyBuff(float distanceMult, float angleMult, float rotationMult)
    {
        viewDistance = baseViewDistance * distanceMult;
        coneAngle = baseConeAngle * angleMult;
        rotationSpeed = baseRotationSpeed * rotationMult;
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
