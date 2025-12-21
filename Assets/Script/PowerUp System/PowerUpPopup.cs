using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PowerUpPopup : MonoBehaviour
{
    [SerializeField] private CanvasGroup group;
    [SerializeField] private Transform buttonsParent;
    [SerializeField] private PowerUpButton buttonPrefab;

    private Action<PowerUpEffect> onChosen;

    public void Show(List<PowerUpEffect> choices, Action<PowerUpEffect> chosenCallback)
    {
        onChosen = chosenCallback;

        foreach (Transform t in buttonsParent)
            Destroy(t.gameObject);

        foreach (var c in choices)
        {
            var b = Instantiate(buttonPrefab, buttonsParent);
            b.Bind(c, () => onChosen?.Invoke(c));
        }

        SetVisible(true);
    }

    public void Hide()
    {
        SetVisible(false);
    }

    private void SetVisible(bool v)
    {
        gameObject.SetActive(v);

        if (!group) return;

        group.alpha = v ? 1 : 0;
        group.interactable = v;
        group.blocksRaycasts = v;
    }

}