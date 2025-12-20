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

    [Header("Referee")]
    [Min(0f)] public float refereeViewDistance = 6f;
    [Range(0f, 360f)] public float refereeConeAngle = 90f;
    [Min(0f)] public float refereeRotationSpeed = 90f;

    [Header("Scoring")]
    [Min(0)] public int pointsPerSuccess = 10;
    [Min(1)] public int streakIncreaseEverySuccesses = 3;
    [Min(1)] public int startingStreakValue = 1;
}


