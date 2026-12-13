using System;
using TMPro;
using UnityEngine;

public class UIInfoPlayer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI milesTxt;
    [SerializeField] private TextMeshProUGUI mainCurrencyTxt;
    [SerializeField] private TextMeshProUGUI totalMainCurrenyTxt;
    [SerializeField] private TextMeshProUGUI animalTxt;
    [SerializeField] private TextMeshProUGUI totalAnimalTxt;
    [SerializeField] private TextMeshProUGUI animalUnlockedTxt;
    [SerializeField] private TextMeshProUGUI playTimeTxt;
    [SerializeField] private TextMeshProUGUI joinedDateTxt;

    [SerializeField] private bool _joinedDateTimeVisible = true;

    private void Start()
    {
        var data = PlayerData.Data.InfoPlayer;

        milesTxt.text = data.Miles.ToString();
        mainCurrencyTxt.text = data.MainCurrency.ToString();
        totalMainCurrenyTxt.text = data.TotalMainCurreny.ToString();
        animalTxt.text = data.Animal.ToString();
        totalAnimalTxt.text = data.TotalAnimal.ToString();
        animalUnlockedTxt.text = data.AnimalUnlocked.ToString();

        int spaceIndex = data.JoinedDate.IndexOf(" ");
        string parseDate = data.JoinedDate.ToString();
        string subset = parseDate.Substring(0, (_joinedDateTimeVisible ? parseDate.Length: spaceIndex));
        joinedDateTxt.text = subset;

        TimeSpan time = TimeSpan.FromSeconds(data.PlayTime);
        playTimeTxt.text = time.Hours.ToString() + "h " + time.Minutes.ToString() + "minutes";
    }
}
