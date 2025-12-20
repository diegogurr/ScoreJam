using System;
using UnityEngine;

public enum GameState { Menu, Playing, PowerUpChoice, GameOver, Paused }

public class GameManager : MonoBehaviour
{
    public static GameManager I { get; private set; }

    [Header("Run Settings")]
    [SerializeField] private int startLives = 3;

    public GameState State { get; private set; } = GameState.Menu;

    public int Score { get; private set; }
    public int Streak { get; private set; }
    public int Multiplier { get; private set; } = 1;
    public int Lives { get; private set; }

    public event Action OnRunStarted;
    public event Action OnRunEnded;
    public event Action<int> OnScoreChanged;
    public event Action<int> OnLivesChanged;
    public event Action<int, int> OnStreakChanged;

    private void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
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
    }

    public void SetStreak(int streak)
    {
        Streak = Mathf.Max(0, streak);
        Multiplier = 1 + (Streak / 5);
        OnStreakChanged?.Invoke(Streak, Multiplier);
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
        SetStreak(0);
        Lives = startLives;
    }

    private void BroadcastAll()
    {
        OnScoreChanged?.Invoke(Score);
        OnLivesChanged?.Invoke(Lives);
        OnStreakChanged?.Invoke(Streak, Multiplier);
    }
}
