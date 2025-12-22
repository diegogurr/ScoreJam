using System;
using Dan.Main;
using TMPro;
using UnityEngine;
using System.Collections;

public enum GameState { Menu, Playing, PowerUpChoice, GameOver, Paused }

public class GameManager : MonoBehaviour
{
    public static GameManager I { get; private set; }

    [Header("Difficulty (optional)")]
    [SerializeField] private DifficultySettings difficulty;
    public LeaderboardManager leaderboardManager;
    public GameState State { get; private set; } = GameState.Menu;

    public int Score { get; private set; }
    public float Streak { get; private set; } = 1f; // used as multiplier
    public float Multiplier { get; private set; } = 1f;
    public int Lives { get; private set; }
    public int HighScore { get; private set; }
    
    public string Username { get; private set; }
    public event Action OnRunStarted;
    public event Action OnMenuOpened;
    public event Action OnRunEnded;
    public event Action<int> OnScoreChanged;
    public event Action<int> OnLivesChanged;
    public event Action<float, float> OnStreakChanged;
    public event Action<int> OnHighScoreChanged;
    public event Action<Color, float> OnFoulFx;

    private const string HighScoreKey = "ScoreJam.HighScore";
    private int lastRefereeBuffStep = -1;

    // scoring config (from difficulty)
    private int startLives;
    private float pointsPerSuccess;
    private int streakIncreaseEverySuccesses;
    private float streakIncreaseAmount;
    private float startingStreakValue;
    private int successesTowardNextStreak;

    // foul fx (from difficulty)
    private string foulSfxName = "Whistle";
    private bool foulFlashEnabled = true;
    private Color foulFlashColor = new Color(1f, 0f, 0f, 0.35f);
    private float foulFlashFadeSeconds = 0.25f;
    private float foulFreezeSeconds = 1f;
    private bool foulSequenceRunning;

    // Used to restore timeScale when exiting temporary freezes (e.g. power-up choice).
    private float savedTimeScale = 1f;

    // game over fx (from difficulty)
    private string gameOverSfxName = "GameOver";

    // music (from difficulty)
    private string backgroundMusicName = "BackgroundMusic";

    // referee cone colors (from difficulty)
    private Color refereeConeColorFullLives = Color.white;
    private Color refereeConeColorAfterFirstLoss = Color.yellow;
    private Color refereeConeColorAfterSecondLoss = Color.red;

    // position reset
    private Vector2 playerResetPos;
    private Vector2 refereeResetPos;
    private Vector2[] npcResetPositions = Array.Empty<Vector2>();

    // npc speed ramp (from difficulty)
    public float NpcSpeedMultiplier { get; private set; } = 1f;
    private float npcSpeedMultiplierStart = 1f;
    private float npcSpeedMultiplierIncrease = 0f;
    private float npcSpeedMultiplierEverySeconds = 9999f;
    private float npcSpeedMultiplierMax = 0f; // 0 = no max
    private float runTimeSeconds;
    private int lastNpcRampStep = -1;
    
    [Header("PowerUp Runtime Modifiers")]
    public float PlayerMoveSpeedMult { get; private set; } = 1f;
    public float SlideCooldownMult { get; private set; } = 1f;

    public float NpcSpeedMult { get; private set; } = 1f;
    public float NpcScaleMult { get; private set; } = 1f;

    public float RefereeViewDistanceMult { get; private set; } = 1f;
    public float RefereeConeAngleMult { get; private set; } = 1f;

    private void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;

        if (PlayerPrefs.HasKey("PlayerName"))
            Username = PlayerPrefs.GetString("PlayerName");
        else
        {
            Username = GenerateRandomUsername();
            PlayerPrefs.SetString("PlayerName", Username);
        }
        
        
        HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);
    }


    private void Start()
    {
        ToMenu();
    }

    public void ToMenu()
    {
        // Safety: ensure the game isn't left frozen when going back to menu.
        Time.timeScale = 1f;
        State = GameState.Menu;
        OnMenuOpened?.Invoke();
        ResetRunValues();
        EnsureBackgroundMusic();
    }

    public void StartRun()
    {
        ApplyDifficultyIfAny();
        ResetRunValues();
        CacheResetPositions();
        State = GameState.Playing;
        OnRunStarted?.Invoke();
        BroadcastAll();
        EnsureBackgroundMusic();
    }

    public void GameOver()
    {
        if (State == GameState.GameOver) return;

        // Safety: ensure the game isn't left frozen when entering game over.
        Time.timeScale = 1f;
        State = GameState.GameOver;

        // Stop background music while showing leaderboard / game over screen.
        if (AudioManager.instance != null)
            AudioManager.instance.StopMusic();

        if (!string.IsNullOrWhiteSpace(gameOverSfxName) && AudioManager.instance != null)
            AudioManager.instance.PlaySoundSFXWithoutPitch(gameOverSfxName);

        OnRunEnded?.Invoke();
        leaderboardManager.UploadScore();
        LeaderboardCreator.ResetPlayer();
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

    public void SetStreak(float streak)
    {
        Streak = Mathf.Max(1f, streak);
        Multiplier = Streak;
        OnStreakChanged?.Invoke(Streak, Multiplier);
    }

    public void RegisterSuccessfulSlide()
    {
        successesTowardNextStreak++;
        if (successesTowardNextStreak >= Mathf.Max(1, streakIncreaseEverySuccesses))
        {
            successesTowardNextStreak = 0;
            SetStreak(Streak + Mathf.Max(0f, streakIncreaseAmount));
        }
        else
        {
            OnStreakChanged?.Invoke(Streak, Multiplier);
        }

        int points = Mathf.RoundToInt(Mathf.Max(0f, pointsPerSuccess) * Mathf.Max(1f, Streak));
        AddScore(points);
    }

    public void RegisterFoul()
    {
        if (foulSequenceRunning) return;

        // FX first (so even game-over foul still plays feedback)
        if (!string.IsNullOrWhiteSpace(foulSfxName) && AudioManager.instance != null)
            AudioManager.instance.PlaySoundSFXWithoutPitch(foulSfxName);

        if (foulFlashEnabled)
            OnFoulFx?.Invoke(foulFlashColor, Mathf.Max(0.01f, foulFlashFadeSeconds));

        successesTowardNextStreak = 0;
        SetStreak(startingStreakValue);
        LoseLife();

        if (State != GameState.GameOver)
            StartCoroutine(FoulSequence());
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

        runTimeSeconds = 0f;
        lastNpcRampStep = -1;
        UpdateNpcSpeedRamp(force: true);
        
        PlayerMoveSpeedMult = 1f;
        SlideCooldownMult = 1f;
        NpcSpeedMult = 1f;
        NpcScaleMult = 1f;
        RefereeViewDistanceMult = 1f;
        RefereeConeAngleMult = 1f;

        // Important: push the reset modifiers to runtime objects.
        // Otherwise, Player/NPC/Referee/Slide may keep the previous run's power-up multipliers.
        ApplyRuntimeModifiersToScene();
    }
    public void ApplyPowerUp(PowerUpEffect pu)
    {
        if (pu == null) return;

        switch (pu.kind)
        {
            case PowerUpKind.PlayerMoveSpeedMult:     PlayerMoveSpeedMult *= pu.multiplier; break;
            case PowerUpKind.SlideCooldownMult:       SlideCooldownMult *= pu.multiplier; break;
            case PowerUpKind.NpcSpeedMult:            NpcSpeedMult *= pu.multiplier; break;
            case PowerUpKind.NpcScaleMult:            NpcScaleMult *= pu.multiplier; break;
            case PowerUpKind.RefereeViewDistanceMult: RefereeViewDistanceMult *= pu.multiplier; break;
            case PowerUpKind.RefereeConeAngleMult:    RefereeConeAngleMult *= pu.multiplier; break;
        }

        // Applica subito ai runtime objects
        ApplyRuntimeModifiersToScene();
    }

    public void ShakeCamera()
    {
        Camera.main.GetComponent<CameraShake>()?.TriggerShake(difficulty.cameraShakeDuration,difficulty.cameraShakeIntensity );
    }
    
    private void ApplyRuntimeModifiersToScene()
    {
        foreach (var p in FindObjectsOfType<PlayerController>())
            p.ApplyRuntimeModifiers(PlayerMoveSpeedMult);

        foreach (var s in FindObjectsOfType<SlideTackleController>())
            s.ApplyRuntimeModifiers(SlideCooldownMult);

        foreach (var n in FindObjectsOfType<NPCController>())
            n.ApplyRuntimeModifiers(NpcSpeedMult, NpcScaleMult);

        foreach (var r in FindObjectsOfType<RefereeController>())
            r.ApplyRuntimeModifiers(RefereeViewDistanceMult, RefereeConeAngleMult);
    }
    public void EnterPowerUpChoice()
    {
        if (State != GameState.Playing) return;
        State = GameState.PowerUpChoice;

        // Freeze gameplay while the choice UI is open.
        savedTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        // Stop any ongoing slide and lock player movement to avoid drift while frozen.
        foreach (var s in FindObjectsOfType<SlideTackleController>())
            s.CancelSlideAndStop();

        var p = FindFirstObjectByType<PlayerController>();
        if (p != null)
        {
            p.MovementLocked = true;
            p.Stop();
        }

        // Extra safety: stop NPC velocities so nothing is moving when we resume.
        foreach (var n in FindObjectsOfType<NPCController>())
            n.StopMotion();
    }

    public void ExitPowerUpChoice()
    {
        if (State != GameState.PowerUpChoice) return;

        // Resume gameplay.
        Time.timeScale = savedTimeScale <= 0f ? 1f : savedTimeScale;

        var p = FindFirstObjectByType<PlayerController>();
        if (p != null)
        {
            p.MovementLocked = false;
            p.Stop();
        }

        State = GameState.Playing;
    }

    private void ApplyDifficultyIfAny()
    {
        if (difficulty == null)
        {
            Debug.LogError("GameManager: DifficultySettings not assigned. Assign it on the GameManager to avoid mismatched defaults.", this);
            // Safe defaults (still not editable in random inspectors anymore).
            startLives = 3;
            pointsPerSuccess = 10f;
            streakIncreaseEverySuccesses = 3;
            streakIncreaseAmount = 1f;
            startingStreakValue = 1f;

            foulSfxName = "Whistle";
            foulFlashEnabled = true;
            foulFlashColor = new Color(1f, 0f, 0f, 0.35f);
            foulFlashFadeSeconds = 0.25f;
            foulFreezeSeconds = 1f;
            gameOverSfxName = "GameOver";

            refereeConeColorFullLives = Color.white;
            refereeConeColorAfterFirstLoss = Color.yellow;
            refereeConeColorAfterSecondLoss = Color.red;

            npcSpeedMultiplierStart = 1f;
            npcSpeedMultiplierIncrease = 0f;
            npcSpeedMultiplierEverySeconds = 9999f;
            npcSpeedMultiplierMax = 0f;
            return;
        }

        // Run-wide values
        startLives = difficulty.startLives;
        pointsPerSuccess = difficulty.pointsPerSuccess;
        streakIncreaseEverySuccesses = difficulty.streakIncreaseEverySuccesses;
        streakIncreaseAmount = difficulty.streakIncreaseAmount;
        startingStreakValue = difficulty.startingStreakValue;

        foulSfxName = difficulty.foulSfxName;
        foulFlashEnabled = difficulty.foulFlashEnabled;
        foulFlashColor = difficulty.foulFlashColor;
        foulFlashFadeSeconds = difficulty.foulFlashFadeSeconds;
        foulFreezeSeconds = difficulty.foulFreezeSeconds;
        gameOverSfxName = difficulty.gameOverSfxName;
        backgroundMusicName = difficulty.backgroundMusicName;

        refereeConeColorFullLives = difficulty.refereeConeColorFullLives;
        refereeConeColorAfterFirstLoss = difficulty.refereeConeColorAfterFirstLoss;
        refereeConeColorAfterSecondLoss = difficulty.refereeConeColorAfterSecondLoss;

        npcSpeedMultiplierStart = difficulty.npcSpeedMultiplierStart;
        npcSpeedMultiplierIncrease = difficulty.npcSpeedMultiplierIncrease;
        npcSpeedMultiplierEverySeconds = difficulty.npcSpeedMultiplierEverySeconds;
        npcSpeedMultiplierMax = difficulty.npcSpeedMultiplierMax;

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

        // Apply current ramp multiplier immediately after difficulty is applied.
        UpdateNpcSpeedRamp(force: true);

        var spawner = FindObjectOfType<NPCSpawner>();
        if (spawner != null)
            spawner.ApplyDifficulty(difficulty);
    }

    public Color GetRefereeConeColorForLives(int lives)
    {
        int full = Mathf.Max(1, startLives);
        int livesLost = Mathf.Max(0, full - Mathf.Max(0, lives));

        if (livesLost <= 0) return refereeConeColorFullLives;
        if (livesLost == 1) return refereeConeColorAfterFirstLoss;
        return refereeConeColorAfterSecondLoss;
    }

    private void BroadcastAll()
    {
        OnScoreChanged?.Invoke(Score);
        OnLivesChanged?.Invoke(Lives);
        OnStreakChanged?.Invoke(Streak, Multiplier);
        OnHighScoreChanged?.Invoke(HighScore);
    }

    private void Update()
    {
        if (State != GameState.Playing) return;

        runTimeSeconds += Time.deltaTime;
        UpdateNpcSpeedRamp(force: false);
        UpdateRefereeBuff();

    }

    private void UpdateNpcSpeedRamp(bool force)
    {
        int step = 0;
        if (npcSpeedMultiplierEverySeconds > 0.0001f)
            step = Mathf.FloorToInt(runTimeSeconds / npcSpeedMultiplierEverySeconds);

        if (!force && step == lastNpcRampStep) return;
        lastNpcRampStep = step;

        float mult = Mathf.Max(0f, npcSpeedMultiplierStart + (step * npcSpeedMultiplierIncrease));
        if (npcSpeedMultiplierMax > 0f)
            mult = Mathf.Min(mult, npcSpeedMultiplierMax);

        NpcSpeedMultiplier = mult;

        foreach (var n in FindObjectsOfType<NPCController>())
            n.SetMoveSpeedMultiplier(NpcSpeedMultiplier);
    }
    private void UpdateRefereeBuff()
    {
        if (difficulty == null || difficulty.refereeBuffEverySeconds <= 0f)
            return;

        int step = Mathf.FloorToInt(runTimeSeconds / difficulty.refereeBuffEverySeconds);
        if (step == lastRefereeBuffStep) return;

        lastRefereeBuffStep = step;

        float distMult = Mathf.Min(
            1f + step * difficulty.refereeDistanceBuffPerStep,
            difficulty.refereeMaxDistanceMultiplier
        );

        float angleMult = Mathf.Min(
            1f + step * difficulty.refereeAngleBuffPerStep,
            difficulty.refereeMaxAngleMultiplier
        );

        foreach (var r in FindObjectsOfType<RefereeController>())
            r.ApplyBuff(distMult, angleMult);
    }

    private void CacheResetPositions()
    {
        // Cache current positions as the "restart after foul" locations.
        var p = FindFirstObjectByType<PlayerController>();
        if (p != null) playerResetPos = p.transform.position;

        var r = FindFirstObjectByType<RefereeController>();
        if (r != null) refereeResetPos = r.transform.position;

        var npcs = FindObjectsOfType<NPCController>();
        npcResetPositions = new Vector2[npcs.Length];
        for (int i = 0; i < npcs.Length; i++)
            npcResetPositions[i] = npcs[i].transform.position;
    }

    private IEnumerator FoulSequence()
    {
        foulSequenceRunning = true;

        // Freeze gameplay
        State = GameState.Paused;
        Time.timeScale = 0f;

        // Stop any ongoing slide to avoid resuming mid-slide
        foreach (var s in FindObjectsOfType<SlideTackleController>())
            s.CancelSlideAndStop();

        // Wait in realtime
        yield return new WaitForSecondsRealtime(Mathf.Max(0.01f, foulFreezeSeconds));

        // Reset positions (keep progression/score/etc.)
        ResetPositionsAfterFoul();

        // Resume
        Time.timeScale = 1f;
        if (State != GameState.GameOver)
            State = GameState.Playing;

        foulSequenceRunning = false;
    }

    private void EnsureBackgroundMusic()
    {
        if (AudioManager.instance == null) return;
        if (string.IsNullOrWhiteSpace(backgroundMusicName)) return;
        AudioManager.instance.PlayMusic(backgroundMusicName);
    }

    private void ResetPositionsAfterFoul()
    {
        // Player
        var p = FindFirstObjectByType<PlayerController>();
        if (p != null)
            p.ResetPosition(playerResetPos);

        // Referee
        var r = FindFirstObjectByType<RefereeController>();
        if (r != null)
            r.ResetPosition(refereeResetPos);

        // NPCs
        var npcs = FindObjectsOfType<NPCController>();
        for (int i = 0; i < npcs.Length; i++)
        {
            Vector2 pos = (i < npcResetPositions.Length) ? npcResetPositions[i] : (Vector2)npcs[i].transform.position;
            npcs[i].ForceResetPosition(pos);
        }
    }

    private string GenerateRandomUsername()
    {
        return "Player" + UnityEngine.Random.Range(1000, 9999);
    }
    public void SetUsername(string name)
    {
        Username = name;
        PlayerPrefs.SetString("PlayerName", name);
        PlayerPrefs.Save();
    }


}
