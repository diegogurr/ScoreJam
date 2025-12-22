using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerController))]
public class SlideTackleController : MonoBehaviour
{
    // Tunables come only from DifficultySettings.
    private float slideSpeed;
    private float slideDuration;
    private float slideCooldown;
    private float baseSlideCooldown;
    private string slideSfxName = "Slide";
    private string slideHitSfxName = "Crack";

    private PlayerController player;
    private float slideTimer;
    private float cooldownTimer;
    private Vector2 slideDir;
    private bool isSliding; 
    private TrailRenderer trail;

    public event System.Action<NPCController> OnSlideHit;

    private void Awake()
    {
        player = GetComponent<PlayerController>();
        trail = GetComponentInChildren<TrailRenderer>();
        if (trail != null)
            trail.emitting = false;
    }


    public void ApplyDifficulty(DifficultySettings settings)
    {
        baseSlideCooldown = settings.slideCooldown;
        slideCooldown = baseSlideCooldown * GameManager.I.SlideCooldownMult;

        slideSpeed = settings.slideSpeed;
        slideDuration = settings.slideDuration;
        slideSfxName = settings.slideSfxName;
        slideHitSfxName = settings.slideHitSfxName;
    }

    public void ApplyRuntimeModifiers(float cooldownMult)
    {
        slideCooldown = baseSlideCooldown * cooldownMult;
    }

    private void Update()
    {
        if (GameManager.I.State != GameState.Playing) return;

        if (cooldownTimer > 0)
            cooldownTimer -= Time.deltaTime;

        // Fallback: allow SPACE to trigger slide even if the InputActions binding isn't set.
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (cooldownTimer <= 0 && !isSliding)
                StartSlide();
        }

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
        if (GameManager.I != null && GameManager.I.State != GameState.Playing) return;
        if (cooldownTimer > 0 || isSliding) return;

        StartSlide();
    }

    private void StartSlide()
    {
        isSliding = true;
        slideTimer = slideDuration;
        cooldownTimer = slideCooldown;

        if (trail != null)
            trail.emitting = true;
        
        if (!string.IsNullOrWhiteSpace(slideSfxName) && AudioManager.instance != null)
            AudioManager.instance.PlaySoundSFXWithoutPitch(slideSfxName);

        slideDir = player.FacingDir.sqrMagnitude > 0.01f
            ? player.FacingDir.normalized
            : Vector2.right;

        player.MovementLocked = true;
    }

    private void EndSlide()
    {
        isSliding = false;
        player.MovementLocked = false;

        if (trail != null)
            trail.emitting = false;
    }


    /// <summary>0..1, where 1 means "ready".</summary>
    public float CooldownNormalized
    {
        get
        {
            if (slideCooldown <= 0f) return 1f;
            if (isSliding) return 0f;
            return Mathf.Clamp01(1f - (cooldownTimer / slideCooldown));
        }
    }

    public void CancelSlideAndStop()
    {
        isSliding = false;
        slideTimer = 0f;
        player.MovementLocked = false;
        player.Stop();
        
        if (trail != null)
            trail.emitting = false;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isSliding) return;

        NPCController npc = other.GetComponent<NPCController>();
        if (npc == null || !npc.IsActive) return;

        npc.OnHitBySlide();

        if (!string.IsNullOrWhiteSpace(slideHitSfxName) && AudioManager.instance != null)
            AudioManager.instance.PlaySoundSFXWithoutPitch(slideHitSfxName);

        OnSlideHit?.Invoke(npc);
    }

}