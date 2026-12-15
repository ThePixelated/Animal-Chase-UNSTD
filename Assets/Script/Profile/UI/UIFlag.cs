using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIFlag : MonoBehaviour
{
    [SerializeField] private GameObject flagButton;
    [SerializeField] private FlagDatabase flagDatabase;
    [SerializeField] private Transform gridParent;
    [SerializeField] private GameObject flagButtons_prefab;
    [SerializeField] private GameObject flagPanelChooser;

    private bool isPanelChooseFlagOpen = false;
    private List<CountryData> _countryData = new List<CountryData>();

    public static Action<int> onFlagChoose;
    public static void ChoosingFlag(int index)
    {
        onFlagChoose?.Invoke(index);
    }

    private void OnEnable()
    {
        onFlagChoose += SetChoosenFlag;
    }

    private void OnDisable()
    {
        onFlagChoose -= SetChoosenFlag;
    }

    private void Start()
    {
        _countryData = flagDatabase.ListCountryData;

        for (int i = 0; i < _countryData.Count; i++)
        {
            var flag = Instantiate(flagButtons_prefab, gridParent);
            FlagData flagdata = flag.GetComponent<FlagData>();

            flagdata.CountryData = _countryData[i];
        }

        //Debug.LogWarning(PlayerData.Data.CountryData.CountryName);
        flagButton.GetComponent<Image>().sprite = PlayerData.Data.CountryData.CountrySprite;
        //CountryData PlayerCountryData = JsonUtility.FromJson<CountryData>(PlayerPrefs.GetString("CountryData"));
        //flagButton.GetComponent<Image>().sprite = PlayerCountryData.CountrySprite;
    }

    private void SetChoosenFlag(int index)
    {
        PlayerData.SetCountry(_countryData[index]); 

        //string jsonCountryData = JsonUtility.ToJson(_countryData[index]);
        //PlayerData.SetPlayerData("CountryData", jsonCountryData);


        //CountryData PlayerCountryData = JsonUtility.FromJson<CountryData>(PlayerPrefs.GetString("CountryData"));
        flagButton.GetComponent<Image>().sprite = PlayerData.Data.CountryData.CountrySprite;
    }

    public void TogglePanelFlagChooser()
    {
        isPanelChooseFlagOpen = !isPanelChooseFlagOpen;
        flagPanelChooser.SetActive(isPanelChooseFlagOpen);
    }

    // tombol sub-flag -> update player data -> update flag based on player data
}
