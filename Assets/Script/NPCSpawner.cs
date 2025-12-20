using UnityEngine;

/// <summary>
/// Spawns/removes NPCs to match a target count. Uses an existing NPC in the scene as a template,
/// so you don't need a prefab to start iterating quickly.
/// </summary>
public class NPCSpawner : MonoBehaviour
{
    [Header("Difficulty (optional)")]
    [SerializeField] private DifficultySettings difficulty;

    [Header("Spawn Area")]
    [SerializeField] private BoxCollider2D bounds;
    // Tunable comes only from DifficultySettings (npcSpawnPadding).

    [Header("Template (optional)")]
    [Tooltip("If null, the spawner will use the first NPCController found under this object as the template.")]
    [SerializeField] private NPCController template;

    [Tooltip("If true, the template GameObject will be kept enabled as a normal NPC. If false, it can be disabled and only used as a clone source.")]
    [SerializeField] private bool keepTemplateEnabled = true;

    private bool initialized;

    private void Start()
    {
        // Let GameManager apply difficulty first if it wants; but we still support stand-alone usage.
        EnsurePopulation();
    }

    public void ApplyDifficulty(DifficultySettings settings)
    {
        difficulty = settings;
        EnsurePopulation();
    }

    public void EnsurePopulation()
    {
        if (bounds == null)
        {
            Debug.LogWarning("NPCSpawner: bounds not set.", this);
            return;
        }

        if (template == null)
            template = GetComponentInChildren<NPCController>(includeInactive: true);

        if (template == null)
        {
            Debug.LogWarning("NPCSpawner: no NPCController found to use as template.", this);
            return;
        }

        int targetCount = difficulty != null ? Mathf.Max(0, difficulty.npcCount) : CountExistingNPCs();
        if (targetCount <= 0)
            targetCount = 0;

        // Make sure template has correct bounds/settings too.
        ConfigureNPC(template);

        // Optionally disable template.
        if (!keepTemplateEnabled)
            template.gameObject.SetActive(false);
        else
            template.gameObject.SetActive(true);

        // Build current list (excluding template if disabled).
        NPCController[] existing = GetComponentsInChildren<NPCController>(includeInactive: true);

        int currentEnabledCount = 0;
        foreach (var npc in existing)
        {
            if (npc == null) continue;
            if (!npc.gameObject.activeInHierarchy) continue;
            currentEnabledCount++;
        }

        // If template is disabled, it doesn't count toward enabled NPCs; but targetCount is "active NPCs".
        // We'll spawn until we match.
        while (currentEnabledCount < targetCount)
        {
            SpawnOne();
            currentEnabledCount++;
        }

        // Remove extras (prefer removing non-template NPCs).
        if (currentEnabledCount > targetCount)
        {
            int toRemove = currentEnabledCount - targetCount;
            RemoveExtras(toRemove);
        }

        initialized = true;
    }

    private int CountExistingNPCs()
    {
        // Fallback: keep current scene count as target.
        int count = 0;
        foreach (var npc in GetComponentsInChildren<NPCController>(includeInactive: false))
            if (npc != null) count++;
        return count;
    }

    private void SpawnOne()
    {
        var go = Instantiate(template.gameObject, transform);
        go.name = "NPC (Spawned)";
        go.SetActive(true);

        var npc = go.GetComponent<NPCController>();
        if (npc != null)
            ConfigureNPC(npc);

        float padding = difficulty != null ? Mathf.Max(0f, difficulty.npcSpawnPadding) : 0.5f;
        go.transform.position = RandomPointInBounds(bounds, padding);
    }

    private void RemoveExtras(int toRemove)
    {
        if (toRemove <= 0) return;

        // Remove from the end to avoid deleting the template if possible.
        var npcs = GetComponentsInChildren<NPCController>(includeInactive: false);
        for (int i = npcs.Length - 1; i >= 0 && toRemove > 0; i--)
        {
            var npc = npcs[i];
            if (npc == null) continue;
            if (npc == template && keepTemplateEnabled) continue;
            Destroy(npc.gameObject);
            toRemove--;
        }
    }

    private void ConfigureNPC(NPCController npc)
    {
        if (npc == null) return;
        npc.SetBounds(bounds);
        if (difficulty != null)
            npc.ApplyDifficulty(difficulty);

        // Make sure newly spawned NPCs immediately match the current ramp multiplier.
        if (GameManager.I != null)
            npc.SetMoveSpeedMultiplier(GameManager.I.NpcSpeedMultiplier);
    }

    private static Vector2 RandomPointInBounds(BoxCollider2D box, float padding)
    {
        Bounds b = box.bounds;
        float minX = b.min.x + padding;
        float maxX = b.max.x - padding;
        float minY = b.min.y + padding;
        float maxY = b.max.y - padding;

        // If padding is too big, fall back safely.
        if (minX > maxX) { minX = b.center.x; maxX = b.center.x; }
        if (minY > maxY) { minY = b.center.y; maxY = b.center.y; }

        return new Vector2(Random.Range(minX, maxX), Random.Range(minY, maxY));
    }
}


