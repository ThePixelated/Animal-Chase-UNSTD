using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIUsername : MonoBehaviour
{
    [SerializeField] private TMP_InputField usernameInputField;

    private void Start()
    {
        usernameInputField.text = PlayerData.Data.UserID;
    }

    public void OnEndEdit()
    {
        if (!string.IsNullOrEmpty(usernameInputField.text))
        {
            PlayerData.SetUserID(usernameInputField.text);
            return;
        }

        usernameInputField.text = PlayerData.Data.UserID;
    }
}
