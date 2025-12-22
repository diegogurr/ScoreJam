using UnityEngine;

[CreateAssetMenu(menuName = "ScoreJam/Difficulty Settings", fileName = "DifficultySettings")]
public class DifficultySettings : ScriptableObject
{
    [Header("Run")]
    [Min(1)] public int startLives = 3;

    [Header("Player")]
    [Min(0f)] public float playerMoveSpeed = 5f;

    [Header("Slide")]
    [Min(0f)] public float slideSpeed = 14f;
    [Min(0f)] public float slideDuration = 0.25f;
    [Min(0f)] public float slideCooldown = 0.45f;
    public string slideSfxName = "Slide";
    public string slideHitSfxName = "Crack";

    [Header("NPC Spawn")]
    [Min(0)] public int npcCount = 4;
    [Min(0f)] public float npcSpawnPadding = 0.5f;

    [Header("NPC Move/AI")]
    [Min(0f)] public float npcMoveSpeed = 3f;
    [Min(0f)] public float npcSteer = 8f;
    [Min(0f)] public float npcRespawnDelay = 1.2f;
    [Min(0f)] public float npcRespawnRandomBonus = 0.4f;
    [Min(0f)] public float npcWanderRadius = 4f;
    [Min(0f)] public float npcTargetReachedDistance = 0.5f;

    [Header("NPC Speed Ramp (over time)")]
    [Min(0f)] public float npcSpeedMultiplierStart = 1f;
    [Min(0f)] public float npcSpeedMultiplierIncrease = 0.1f; // X
    [Min(0.01f)] public float npcSpeedMultiplierEverySeconds = 10f; // Y
    [Min(0f)] public float npcSpeedMultiplierMax = 0f; // 0 = no max

    
    [Header("Referee")]
    [Min(0f)] public float refereeViewDistance = 6f;
    [Range(0f, 360f)] public float refereeConeAngle = 90f;

    [Header("Referee Cone Colors (by lives)")]
    [Tooltip("Cone color when you are at full starting lives (e.g. 3/3).")]
    public Color refereeConeColorFullLives = Color.white;
    [Tooltip("Cone color after losing 1 life (e.g. 2/3).")]
    public Color refereeConeColorAfterFirstLoss = Color.yellow;
    [Tooltip("Cone color after losing 2+ lives (e.g. 1/3 or less).")]
    public Color refereeConeColorAfterSecondLoss = Color.red;
    
    [Header("Referee Ramp (over time)")]
    [Min(0.01f)] public float refereeBuffEverySeconds = 15f;
    [Min(0f)] public float refereeDistanceBuffPerStep = 0.1f;
    [Min(0f)] public float refereeAngleBuffPerStep = 0.05f;

    [Min(1f)] public float refereeMaxDistanceMultiplier = 2f;
    [Min(1f)] public float refereeMaxAngleMultiplier = 1.5f;

    [Header("Scoring")]
    [Min(0f)] public float pointsPerSuccess = 10f;
    [Min(1)] public int streakIncreaseEverySuccesses = 3;
    [Min(0f)] public float streakIncreaseAmount = 1f; // X
    [Min(0f)] public float startingStreakValue = 1f;

    [Header("Foul FX")]
    public string foulSfxName = "Whistle";
    public bool foulFlashEnabled = true;
    public Color foulFlashColor = new Color(1f, 0f, 0f, 0.35f);
    [Min(0.01f)] public float foulFlashFadeSeconds = 0.25f;
    [Min(0.01f)] public float foulFreezeSeconds = 1f;

    [Header("Game Over FX")]
    public string gameOverSfxName = "GameOver";

    [Header("Camera Shake")]
    [Min(0f)] public float cameraShakeDuration = 0.1f;
    [Min(0f)] public float cameraShakeIntensity = 0.1f;
    
    [Header("Music")]
    public string backgroundMusicName = "BackgroundMusic";
}


