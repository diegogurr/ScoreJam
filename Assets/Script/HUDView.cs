using System.Collections;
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
    [SerializeField] private Image slideCooldownImage;

    [Tooltip("Optional. If null, will auto-find at runtime.")]
    [SerializeField] private SlideTackleController slide;

    [Header("Foul FX")]
    [Tooltip("Full-screen Image (stretch) used to flash red on fouls.")]
    [SerializeField] private Image foulFlashImage;

    private bool hooked;
    private Coroutine foulFlashRoutine;

    private void Awake()
    {
        ConfigureFoulFlashImage();
    }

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
        if(slideCooldownImage != null)
            slideCooldownImage.fillAmount = slide != null ? slide.CooldownNormalized : 1f;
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
        GameManager.I.OnFoulFx += OnFoulFx;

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
        GameManager.I.OnFoulFx -= OnFoulFx;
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

    private void OnFoulFx(Color color, float fadeSeconds)
    {
        if (foulFlashImage == null) return;

        ConfigureFoulFlashImage();

        if (foulFlashRoutine != null)
            StopCoroutine(foulFlashRoutine);

        foulFlashRoutine = StartCoroutine(FoulFlashRoutine(color, fadeSeconds));
    }

    private void ConfigureFoulFlashImage()
    {
        if (foulFlashImage == null) return;

        // Force full-screen stretch so you never get the "small square in the middle" issue.
        if (foulFlashImage.transform is RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = Vector2.zero;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        foulFlashImage.raycastTarget = false;

        // Ensure invisible at start
        var c = foulFlashImage.color;
        c.a = 0f;
        foulFlashImage.color = c;
    }

    private IEnumerator FoulFlashRoutine(Color color, float fadeSeconds)
    {
        // Keep it enabled; we just drive alpha.
        if (!foulFlashImage.gameObject.activeSelf)
            foulFlashImage.gameObject.SetActive(true);

        // Start at requested alpha
        float startA = Mathf.Clamp01(color.a);
        color.a = startA;
        foulFlashImage.color = color;

        float t = 0f;
        float dur = Mathf.Max(0.01f, fadeSeconds);

        while (t < dur)
        {
            t += Time.unscaledDeltaTime;
            float a = Mathf.Lerp(startA, 0f, t / dur);
            Color c = foulFlashImage.color;
            c.a = a;
            foulFlashImage.color = c;
            yield return null;
        }

        // Ensure fully transparent at end
        Color end = foulFlashImage.color;
        end.a = 0f;
        foulFlashImage.color = end;
        foulFlashRoutine = null;
    }
}


