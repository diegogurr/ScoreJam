using UnityEngine;

[DefaultExecutionOrder(-50)]
public class FoulSystem : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private SlideTackleController slide;
    [SerializeField] private RefereeController referee;
    [SerializeField] private Transform player;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsureExists()
    {
        // If the scene doesn't contain a FoulSystem, create one automatically so scoring works.
        if (FindFirstObjectByType<FoulSystem>() != null) return;
        var go = new GameObject("FoulSystem");
        go.AddComponent<FoulSystem>();
    }

    private void Awake()
    {
        AutoWireIfNeeded();

        if (slide == null)
        {
            Debug.LogWarning("FoulSystem: slide reference missing; scoring will not work.", this);
            return;
        }

        slide.OnSlideHit += ResolveFoul;
    }

    private void AutoWireIfNeeded()
    {
        if (slide == null) slide = FindFirstObjectByType<SlideTackleController>();
        if (referee == null) referee = FindFirstObjectByType<RefereeController>();

        if (player == null)
        {
            var pc = FindFirstObjectByType<PlayerController>();
            if (pc != null) player = pc.transform;
        }
    }

    private void ResolveFoul(NPCController npc)
    {
        if (referee == null || player == null)
        {
            Debug.LogWarning("FoulSystem: referee/player reference missing; treating as foul.", this);
            GameManager.I.RegisterFoul();
            return;
        }

        bool seen = referee.IsPlayerSeen(player.position);

        if (seen)
        {
            GameManager.I.RegisterFoul();
            return;
        }

        GameManager.I.RegisterSuccessfulSlide();
    }

    private void OnDestroy()
    {
        if (slide != null)
            slide.OnSlideHit -= ResolveFoul;
    }
}