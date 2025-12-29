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
    private int powerUpCount;

    private void Start()
    {
        ResetPowerUpState();

        if (GameManager.I != null)
        {
            GameManager.I.OnScoreChanged += OnScoreChanged;
            GameManager.I.OnRunStarted += ResetPowerUpState;
            GameManager.I.OnMenuOpened += ResetPowerUpState;
            GameManager.I.OnRunEnded += OnRunEnded;
        }
    }

    private void OnDestroy()
    {
        if (GameManager.I != null)
        {
            GameManager.I.OnScoreChanged -= OnScoreChanged;
            GameManager.I.OnRunStarted -= ResetPowerUpState;
            GameManager.I.OnMenuOpened -= ResetPowerUpState;
            GameManager.I.OnRunEnded -= OnRunEnded;
        }
    }

    private void ResetPowerUpState()
    {
        nextScore = firstAtScore;
        powerUpCount = 0;
        armed = true;
        if (popup != null)
            popup.Hide();
    }

    private void OnRunEnded()
    {
        // Safety: if the popup was open when the run ended, make sure it's hidden.
        if (popup != null)
            popup.Hide();
        armed = true;
    }

    private void OnScoreChanged(int score)
    {
        if (!armed) return;
        if (GameManager.I.State != GameState.Playing) return;

        // SE sto per triggerare il powerup → niente shake
        if (score >= nextScore)
        {
            armed = false;
            TriggerChoice();
            return;
        }

        // Altrimenti è uno score "normale"
        GameManager.I.ShakeCamera();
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

        powerUpCount++;

        int extraCost = Mathf.RoundToInt(everyScore * (1f + powerUpCount * 0.35f));
        nextScore += extraCost;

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