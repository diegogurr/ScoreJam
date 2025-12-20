using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerController))]
public class SlideTackleController : MonoBehaviour
{
    [Header("Slide")]
    [SerializeField] private float slideSpeed = 14f;
    [SerializeField] private float slideDuration = 0.25f;
    [SerializeField] private float slideCooldown = 0.45f;

    private PlayerController player;
    private float slideTimer;
    private float cooldownTimer;
    private Vector2 slideDir;
    private bool isSliding; 
    
    public event System.Action<NPCController> OnSlideHit;

    private void Awake()
    {
        player = GetComponent<PlayerController>();
    }

    private void Update()
    {
        if (GameManager.I.State != GameState.Playing) return;

        if (cooldownTimer > 0)
            cooldownTimer -= Time.deltaTime;

        if (!isSliding) return;

        slideTimer -= Time.deltaTime;
        player.OverrideVelocity(slideDir * slideSpeed);

        if (slideTimer <= 0)
            EndSlide();
    }

    // === INPUT CALLBACK ===
    public void OnSlide(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        if (cooldownTimer > 0 || isSliding) return;

        StartSlide();
    }

    private void StartSlide()
    {
        isSliding = true;
        slideTimer = slideDuration;
        cooldownTimer = slideCooldown;

        slideDir = player.FacingDir.sqrMagnitude > 0.01f
            ? player.FacingDir.normalized
            : Vector2.right;

        player.MovementLocked = true;
    }

    private void EndSlide()
    {
        isSliding = false;
        player.MovementLocked = false;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isSliding) return;

        NPCController npc = other.GetComponent<NPCController>();
        if (npc == null || !npc.IsActive) return;

        npc.OnHitBySlide();
        OnSlideHit?.Invoke(npc);
    }

}