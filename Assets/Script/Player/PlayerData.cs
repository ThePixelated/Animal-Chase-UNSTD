using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerData : MonoBehaviour
{
    [SerializeField] private FlagDatabase flagDatabase;
    [SerializeField] private AnimalData_SO innitialAnimal; // siapin DB nama
    public static PlayerSaveData Data { get; private set; } = new PlayerSaveData(); // ini dimaujin ke script scene main menu, do not destroy

    private void Awake()
    {
        var loadedData = SaveSystem.LoadData();
        if (loadedData != null)
        {
            Data = loadedData;
            Debug.Log("DATA LOADED!");
            //SaveSystem.PrintJSONData();
        }
        else
        {
            // buatin method first time innitialization
            Debug.LogWarning("CREATE NEW DATA!");

            Data.UserID = "UID" + Guid.NewGuid().ToString();
            Data.InfoPlayer = new InfoPlayer
            {
                UserName = Data.UserID,
                Miles = 0,
                MainCurrency = 0,
                TotalMainCurreny = 0,
                Animal = 0,
                TotalAnimal = 0,
                AnimalUnlocked = 0,
                PlayTime = 0,
                JoinedDate = DateTime.Now.ToString()
            };
            Data.CountryData = new CountryData();
            Data.CountryData = flagDatabase.DictCountryData["Indonesia"]; // ada indonesia coyy
            Data.ItemPlayer = new ItemPlayer();
            Data.AnimalInUse = 0;
            Data.AnimalSanctuary = new List<AnimalData>(innitialAnimal.AnimalData);
            //Data.AnimalSanctuary = innitialAnimal.AnimalData;
            Data.AnimalCollection = new AnimalCollection();

            SavePlayerData();
            SaveSystem.PrintJSONData();

            //Debug.Log(Data.InfoPlayer.JoinedDate);
        }


        Data.ItemPlayer.Totem = 2; // ngetest doank
    }

    public static void SetCountry(CountryData newData)
    {
        Data.CountryData = newData;
        SavePlayerData();
    }

    public static void SetUserName(string newData)
    {
        Data.InfoPlayer.UserName = newData;
        SavePlayerData();
    }

    public static void SetPlaytime(int newData)
    {
        Data.InfoPlayer.PlayTime = newData;
        SavePlayerData();
    }

    public static void SetInfoPlayer(int newData, ref int targetInfo)
    {
        targetInfo += newData;
        SavePlayerData();
    }

    public static void SetItemPlayer(int newData, ref int targetItem)
    {
        targetItem = newData;
        SavePlayerData();
    }

    public static void SetRefPlayerData(int newData, ref int targetItem)
    {
        targetItem = newData;
        SavePlayerData();
}

public static void AnimalSanctuaryRemove(int dataIndex)
    {
        Data.AnimalSanctuary.RemoveAt(dataIndex);
    }

    private static void SavePlayerData()
    {
        // - save all PlayerPrefs
        // ....

        SaveSystem.SaveData(Data);
    }
}
