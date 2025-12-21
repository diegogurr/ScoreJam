using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    // Tunables come only from DifficultySettings.
    private float moveSpeed;
    private float baseMoveSpeed;

    public Vector2 MoveInput { get; private set; }
    public Vector2 FacingDir { get; private set; } = Vector2.right;
    public bool MovementLocked { get; set; }

    private Rigidbody2D rb;
    [SerializeField] private Transform facingIndicator;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.freezeRotation = true;
    }

    public void ApplyDifficulty(DifficultySettings settings)
    {
        baseMoveSpeed = settings.playerMoveSpeed;
        moveSpeed = baseMoveSpeed * GameManager.I.PlayerMoveSpeedMult;
    }

    public void ApplyRuntimeModifiers(float moveSpeedMult)
    {
        moveSpeed = baseMoveSpeed * moveSpeedMult;
    }

    // === INPUT SYSTEM CALLBACK ===
    public void Move(InputAction.CallbackContext context)
    {
        MoveInput = context.ReadValue<Vector2>();

        if (MoveInput.sqrMagnitude > 1f)
            MoveInput.Normalize();

        if (MoveInput.sqrMagnitude > 0.001f)
            FacingDir = MoveInput;
    }

    private void FixedUpdate()
    {
        if (MovementLocked)
            return;

        rb.linearVelocity = MoveInput * moveSpeed;
    }

    // === USATO DA SLIDE / STUN / ETC ===
    public void OverrideVelocity(Vector2 velocity)
    {
        rb.linearVelocity = velocity;
    }

    public void Stop()
    {
        rb.linearVelocity = Vector2.zero;
    }

    public void ResetPosition(Vector2 worldPos)
    {
        MovementLocked = false;
        rb.linearVelocity = Vector2.zero;
        transform.position = worldPos;
    }
    private void LateUpdate()
    {
        if (FacingDir.sqrMagnitude < 0.001f) return;

        float angle = Mathf.Atan2(FacingDir.y, FacingDir.x) * Mathf.Rad2Deg;

        facingIndicator.rotation = Quaternion.Euler(0, 0, angle - 90f);
    }



}