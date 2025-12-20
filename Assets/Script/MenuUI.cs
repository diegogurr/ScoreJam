using TMPro;
using UnityEngine;

public class MenuUI : MonoBehaviour
{
    [SerializeField] private TMP_InputField usernameInput;

    private void Start()
    {
        usernameInput.text = GameManager.I.Username;
        usernameInput.onValueChanged.AddListener(OnUsernameChanged);
    }

    public void OnUsernameChanged(string value)
    {
        if (!string.IsNullOrWhiteSpace(value))
            GameManager.I.SetUsername(value);
    }

    public void OnPlayPressed()
    {
        GameManager.I.StartRun();
    }
}