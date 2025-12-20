using UnityEngine;

public class FoulSystem : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private SlideTackleController slide;
    [SerializeField] private RefereeController referee;
    [SerializeField] private Transform player;

    [Header("Scoring")]
    [SerializeField] private int basePoints = 10;

    private void Awake()
    {
        slide.OnSlideHit += ResolveFoul;
    }

    private void ResolveFoul(NPCController npc)
    {
        bool seen = referee.IsPlayerSeen(player.position);

        if (seen)
        {
            // Punizione
            GameManager.I.SetStreak(0);
            GameManager.I.LoseLife();
            return;
        }

        // Successo
        int newStreak = GameManager.I.Streak + 1;
        GameManager.I.SetStreak(newStreak);

        int points = basePoints * GameManager.I.Multiplier;
        GameManager.I.AddScore(points);
    }

    private void OnDestroy()
    {
        slide.OnSlideHit -= ResolveFoul;
    }
}