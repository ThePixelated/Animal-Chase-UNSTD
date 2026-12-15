using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIUsername : MonoBehaviour
{
    [SerializeField] private TMP_InputField usernameInputField;

    private void Start()
    {
        usernameInputField.text = PlayerData.Data.InfoPlayer.UserName;
    }

    public void OnEndEdit()
    {
        if (!string.IsNullOrEmpty(usernameInputField.text))
        {
            PlayerData.SetUserName(usernameInputField.text);
            return;
        }

        usernameInputField.text = PlayerData.Data.InfoPlayer.UserName;
    }
}
