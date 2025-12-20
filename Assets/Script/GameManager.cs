using System;
using UnityEngine;

public enum GameState { Menu, Playing, PowerUpChoice, GameOver, Paused }

public class GameManager : MonoBehaviour
{
    public static GameManager I { get; private set; }

    [Header("Difficulty (optional)")]
    [SerializeField] private DifficultySettings difficulty;

    public GameState State { get; private set; } = GameState.Menu;

    public int Score { get; private set; }
    public int Streak { get; private set; } = 1; // used as multiplier
    public int Multiplier { get; private set; } = 1;
    public int Lives { get; private set; }
    public int HighScore { get; private set; }

    public event Action OnRunStarted;
    public event Action OnRunEnded;
    public event Action<int> OnScoreChanged;
    public event Action<int> OnLivesChanged;
    public event Action<int, int> OnStreakChanged;
    public event Action<int> OnHighScoreChanged;

    private const string HighScoreKey = "ScoreJam.HighScore";

    // scoring config (from difficulty)
    private int startLives;
    private int pointsPerSuccess;
    private int streakIncreaseEverySuccesses;
    private int startingStreakValue;
    private int successesTowardNextStreak;

    private void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;

        HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);
    }

    private void Start()
    {
        //ToMenu();
        StartRun();
    }

    public void ToMenu()
    {
        State = GameState.Menu;
        ResetRunValues();
    }

    public void StartRun()
    {
        ApplyDifficultyIfAny();
        ResetRunValues();
        State = GameState.Playing;
        OnRunStarted?.Invoke();
        BroadcastAll();
    }

    public void GameOver()
    {
        if (State == GameState.GameOver) return;
        State = GameState.GameOver;
        OnRunEnded?.Invoke();
    }

    public void TogglePause()
    {
        if (State == GameState.Playing) State = GameState.Paused;
        else if (State == GameState.Paused) State = GameState.Playing;
    }

    public void AddScore(int amount)
    {
        Score = Mathf.Max(0, Score + amount);
        OnScoreChanged?.Invoke(Score);

        if (Score > HighScore)
        {
            HighScore = Score;
            PlayerPrefs.SetInt(HighScoreKey, HighScore);
            OnHighScoreChanged?.Invoke(HighScore);
        }
    }

    public void SetStreak(int streak)
    {
        Streak = Mathf.Max(1, streak);
        Multiplier = Streak;
        OnStreakChanged?.Invoke(Streak, Multiplier);
    }

    public void RegisterSuccessfulSlide()
    {
        successesTowardNextStreak++;
        if (successesTowardNextStreak >= Mathf.Max(1, streakIncreaseEverySuccesses))
        {
            successesTowardNextStreak = 0;
            SetStreak(Streak + 1);
        }
        else
        {
            OnStreakChanged?.Invoke(Streak, Multiplier);
        }

        int points = Mathf.Max(0, pointsPerSuccess) * Mathf.Max(1, Streak);
        AddScore(points);
    }

    public void RegisterFoul()
    {
        successesTowardNextStreak = 0;
        SetStreak(startingStreakValue);
        LoseLife();
    }

    public void LoseLife()
    {
        Lives = Mathf.Max(0, Lives - 1);
        OnLivesChanged?.Invoke(Lives);

        if (Lives <= 0)
            GameOver();
    }

    private void ResetRunValues()
    {
        Score = 0;
        successesTowardNextStreak = 0;
        SetStreak(startingStreakValue);
        Lives = startLives;
    }

    private void ApplyDifficultyIfAny()
    {
        if (difficulty == null)
        {
            Debug.LogError("GameManager: DifficultySettings not assigned. Assign it on the GameManager to avoid mismatched defaults.", this);
            // Safe defaults (still not editable in random inspectors anymore).
            startLives = 3;
            pointsPerSuccess = 10;
            streakIncreaseEverySuccesses = 3;
            startingStreakValue = 1;
            return;
        }

        // Run-wide values
        startLives = difficulty.startLives;
        pointsPerSuccess = difficulty.pointsPerSuccess;
        streakIncreaseEverySuccesses = difficulty.streakIncreaseEverySuccesses;
        startingStreakValue = difficulty.startingStreakValue;

        // Player + abilities
        foreach (var p in FindObjectsOfType<PlayerController>())
            p.ApplyDifficulty(difficulty);

        foreach (var s in FindObjectsOfType<SlideTackleController>())
            s.ApplyDifficulty(difficulty);

        // Referee
        foreach (var r in FindObjectsOfType<RefereeController>())
            r.ApplyDifficulty(difficulty);
        // FoulSystem has no tunables; it just routes foul/success.

        // NPCs: apply settings; spawner (if present) can also enforce count.
        foreach (var n in FindObjectsOfType<NPCController>())
            n.ApplyDifficulty(difficulty);

        var spawner = FindObjectOfType<NPCSpawner>();
        if (spawner != null)
            spawner.ApplyDifficulty(difficulty);
    }

    private void BroadcastAll()
    {
        OnScoreChanged?.Invoke(Score);
        OnLivesChanged?.Invoke(Lives);
        OnStreakChanged?.Invoke(Streak, Multiplier);
        OnHighScoreChanged?.Invoke(HighScore);
    }
}
