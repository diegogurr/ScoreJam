using UnityEngine;

public class UIStateController : MonoBehaviour
{
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject gameplayHUD;
    [SerializeField] private GameObject gameOverPanel;

    private void Start()
    {
        UpdateUI(GameManager.I.State);
        GameManager.I.OnRunStarted += OnRunStarted;
        GameManager.I.OnRunEnded += OnRunEnded;
        GameManager.I.OnMenuOpened += OnMenuOpened;
    }

    private void OnDestroy()
    {
        GameManager.I.OnRunStarted -= OnRunStarted;
        GameManager.I.OnRunEnded -= OnRunEnded;
    }

    private void OnRunStarted()
    {
        UpdateUI(GameState.Playing);
    }
    private void OnMenuOpened()
    {
        UpdateUI(GameState.Menu);
    }
    private void OnRunEnded()
    {
        UpdateUI(GameState.GameOver);
    }

    private void UpdateUI(GameState state)
    {
        menuPanel.SetActive(state == GameState.Menu);
        gameplayHUD.SetActive(state == GameState.Playing);
        gameOverPanel.SetActive(state == GameState.GameOver);
    }
}