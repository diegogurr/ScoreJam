using System.Collections.Generic;
using UnityEngine;

public class PowerUpManager : MonoBehaviour
{
    [Header("Trigger")]
    [SerializeField] private int firstAtScore = 200;
    [SerializeField] private int everyScore = 200;

    [Header("Pool")]
    [SerializeField] private List<PowerUpEffect> pool = new();

    [Header("UI")]
    [SerializeField] private PowerUpPopup popup;
    [SerializeField] private int choicesCount = 3;

    private int nextScore;
    private bool armed = true;

    private void Start()
    {
        nextScore = firstAtScore;
        GameManager.I.OnScoreChanged += OnScoreChanged;
    }

    private void OnDestroy()
    {
        if (GameManager.I != null)
            GameManager.I.OnScoreChanged -= OnScoreChanged;
    }

    private void OnScoreChanged(int score)
    {
        if (!armed) return;
        if (GameManager.I.State != GameState.Playing) return;

        if (score < nextScore) return;

        armed = false;
        TriggerChoice();
    }

    private void TriggerChoice()
    {
        GameManager.I.EnterPowerUpChoice();

        var picks = PickRandomDistinct(pool, choicesCount);
        popup.Show(picks, OnChosen);
    }

    private void OnChosen(PowerUpEffect chosen)
    {
        GameManager.I.ApplyPowerUp(chosen);

        nextScore += everyScore;
        armed = true;

        GameManager.I.ExitPowerUpChoice();
        popup.Hide();
    }

    private static List<PowerUpEffect> PickRandomDistinct(List<PowerUpEffect> src, int count)
    {
        var list = new List<PowerUpEffect>(src);
        var result = new List<PowerUpEffect>();
        count = Mathf.Clamp(count, 1, list.Count);

        for (int i = 0; i < count; i++)
        {
            int idx = Random.Range(0, list.Count);
            result.Add(list[idx]);
            list.RemoveAt(idx);
        }
        return result;
    }
}