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

    private void Start()
    {
        var data = PlayerData.Data.InfoPlayer;

        milesTxt.text = data.Miles.ToString();
        mainCurrencyTxt.text = data.MainCurrency.ToString();
        totalMainCurrenyTxt.text = data.TotalMainCurreny.ToString();
        animalTxt.text = data.Animal.ToString();
        totalAnimalTxt.text = data.TotalAnimal.ToString();
        animalUnlockedTxt.text = data.AnimalUnlocked.ToString();
        playTimeTxt.text = data.PlayTime.ToString();
        joinedDateTxt.text = data.JoinedDate.ToString();
    }
}
