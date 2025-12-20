using UnityEngine;

public class RefereeController : MonoBehaviour
{
    [Header("Vision")]
    [SerializeField] private float viewDistance = 6f;
    [SerializeField] private float coneAngle = 90f;
    [SerializeField] private float rotationSpeed = 90f;

    private float currentAngle;
    private Vector2 forward;

    private void Update()
    {
        if (GameManager.I.State != GameState.Playing) return;

        currentAngle += rotationSpeed * Time.deltaTime;
        forward = new Vector2(
            Mathf.Cos(currentAngle * Mathf.Deg2Rad),
            Mathf.Sin(currentAngle * Mathf.Deg2Rad)
        );
    }

    public void ApplyDifficulty(DifficultySettings settings)
    {
        if (settings == null) return;
        viewDistance = settings.refereeViewDistance;
        coneAngle = settings.refereeConeAngle;
        rotationSpeed = settings.refereeRotationSpeed;
    }

    public bool IsPlayerSeen(Vector2 playerPos)
    {
        Vector2 toPlayer = playerPos - (Vector2)transform.position;

        if (toPlayer.magnitude > viewDistance)
            return false;

        float angle = Vector2.Angle(forward, toPlayer);
        return angle <= coneAngle * 0.5f;
    }
}