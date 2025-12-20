using Dan.Demo;
using UnityEngine;
using TMPro;
using Dan.Main;
using Dan.Models;

public class LeaderboardManager : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private GameManager gameManager;

    [Header("UI")]
    [SerializeField] private Transform entryParent;
    [SerializeField] private EntryDisplay entryPrefab;
    [SerializeField] private CanvasGroup loadingPanel;

    [Header("Settings")]
    [SerializeField] private int entriesToTake = 100;

    public void LoadLeaderboard()
    {
        ToggleLoading(true);

        var query = new LeaderboardSearchQuery
        {
            Skip = 0,
            Take = entriesToTake,
            TimePeriod = Dan.Enums.TimePeriodType.AllTime
        };

        Leaderboards.ScoreJam_Leaderboard.GetEntries(
            query,
            OnEntriesLoaded,
            OnError
        );
    }

    private void OnEntriesLoaded(Entry[] entries)
    {
        foreach (Transform t in entryParent)
            Destroy(t.gameObject);

        foreach (var entry in entries)
            CreateEntry(entry);

        ToggleLoading(false);
    }

    private void CreateEntry(Entry entry)
    {
        var go = Instantiate(entryPrefab, entryParent);
        go.GetComponent<EntryDisplay>().SetEntry(entry);
    }

    public void UploadScore()
    {
        print(gameManager.Username+" "+gameManager.Score);
        Leaderboards.ScoreJam_Leaderboard.UploadNewEntry(
            gameManager.Username,
            gameManager.Score,
            success =>
            {
                if (success)
                    LoadLeaderboard();
            }
        );
    }

    private void ToggleLoading(bool on)
    {
        if (!loadingPanel) return;

        loadingPanel.alpha = on ? 1f : 0f;
        loadingPanel.interactable = on;
        loadingPanel.blocksRaycasts = on;
    }

    private void OnError(string error)
    {
        Debug.LogError(error);
        ToggleLoading(false);
    }
}