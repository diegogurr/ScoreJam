using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDView : MonoBehaviour
{
    [Header("Text")]
    [SerializeField] private TMP_Text highScoreText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text multiplierText;

    [Header("Slide Cooldown")]
    [SerializeField] private Slider slideCooldownSlider;
    [Tooltip("Optional. If null, will auto-find at runtime.")]
    [SerializeField] private SlideTackleController slide;

    private bool hooked;

    private void OnEnable()
    {
        HookGameManager();
    }

    private void OnDisable()
    {
        UnhookGameManager();
    }

    private void Update()
    {
        // In case this HUD is enabled before GameManager Awake(), keep trying until it exists.
        if (!hooked && GameManager.I != null)
            HookGameManager();

        if (slide == null)
            slide = FindFirstObjectByType<SlideTackleController>();

        if (slideCooldownSlider != null)
            slideCooldownSlider.value = slide != null ? slide.CooldownNormalized : 1f;
    }

    private void HookGameManager()
    {
        if (GameManager.I == null) return;

        if (hooked) return;
        hooked = true;

        GameManager.I.OnScoreChanged += OnScoreChanged;
        GameManager.I.OnHighScoreChanged += OnHighScoreChanged;
        GameManager.I.OnLivesChanged += OnLivesChanged;
        GameManager.I.OnStreakChanged += OnStreakChanged;

        // init
        OnHighScoreChanged(GameManager.I.HighScore);
        OnScoreChanged(GameManager.I.Score);
        OnLivesChanged(GameManager.I.Lives);
        OnStreakChanged(GameManager.I.Streak, GameManager.I.Multiplier);
    }

    private void UnhookGameManager()
    {
        if (GameManager.I == null) return;
        GameManager.I.OnScoreChanged -= OnScoreChanged;
        GameManager.I.OnHighScoreChanged -= OnHighScoreChanged;
        GameManager.I.OnLivesChanged -= OnLivesChanged;
        GameManager.I.OnStreakChanged -= OnStreakChanged;
        hooked = false;
    }

    private void OnHighScoreChanged(int hs)
    {
        if (highScoreText != null)
            highScoreText.text = $"HIGH: {hs}";
    }

    private void OnScoreChanged(int score)
    {
        if (scoreText != null)
            scoreText.text = $"SCORE: {score}";
    }

    private void OnLivesChanged(int lives)
    {
        if (livesText != null)
            livesText.text = $"LIVES: {lives}";
    }

    private void OnStreakChanged(float streak, float multiplier)
    {
        if (multiplierText != null)
            multiplierText.text = $"x{multiplier:0.##}";
    }
}


