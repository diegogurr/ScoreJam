using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private TMP_Text usernameText;
    [SerializeField] private TMP_Text scoreText;

    private void OnEnable()
    {
        usernameText.text = GameManager.I.Username;
        scoreText.text = $"Score: {GameManager.I.Score}";
    }
}