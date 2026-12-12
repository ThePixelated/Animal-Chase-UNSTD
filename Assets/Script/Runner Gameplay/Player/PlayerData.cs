using System;
using UnityEngine;

public class PlayerData : MonoBehaviour
{
    //public static string CountryData { get; private set; }
    //public static int Distance { get; private set; }
    //public static int MainCurrency { get; private set; }
    [SerializeField] private FlagDatabase flagDatabase;
    public static PlayerSaveData Data { get; private set; } = new PlayerSaveData(); // ini dimaujin ke script scene main menu, do not destroy

    private void Awake()
    {
        var loadedData = SaveSystem.LoadData();
        if (loadedData != null)
        {
            Data = loadedData;
        }
        else
        {
            // buatin method first time innitialization

            Data.UserID = "UID" + Guid.NewGuid().ToString();
            Data.InfoPlayer = new InfoPlayer();
            Data.InfoPlayer.Miles = 0;
            Data.InfoPlayer.MainCurrency = 0;
            Data.InfoPlayer.TotalMainCurreny = 0;
            Data.InfoPlayer.Animal = 0;
            Data.InfoPlayer.TotalAnimal = 0;
            Data.InfoPlayer.AnimalUnlocked = 0;
            Data.InfoPlayer.PlayTime = 0;
            Data.InfoPlayer.JoinedDate = DateTime.Today;
            Data.CountryData = flagDatabase.CountryDatas[76]; // hardcoded index "78 indonesia" harusnya tapi jadi iceland



            SavePlayerData();
            //Debug.Log(Data.CountryData.CountryName);
        }
        
    }

    public static void SetCountry(CountryData newData)
    {
        Data.CountryData = newData;
        SavePlayerData();
    }

    public static void SetUserID(string newData)
    {
        Data.UserID = newData;
        SavePlayerData();
    }

    private static void SavePlayerData()
    {
        // - save all PlayerPrefs
        // ....

        SaveSystem.SaveData(Data);
    }

    //private void Awake()
    //{
    //    LoadData();
    //}

    //public static void SetPlayerData(string key, float value) => PlayerPrefs.SetFloat(key, value);
    //public static void SetPlayerData(string key, int value) => PlayerPrefs.SetInt(key, value);
    //public static void SetPlayerData(string key, string value) => PlayerPrefs.SetString(key, value);

    //private static void LoadData()
    //{
    //    if (PlayerPrefs.HasKey("Distance"))
    //    {
    //        int checkValDistance = PlayerPrefs.GetInt("", 0);

    //        // .. validasi ke backend (ntar, belom gua setup)

    //        //Distance = checkValDistance;
    //    }

    //    if (PlayerPrefs.HasKey("MainCurrency"))
    //    {
    //        int checkValMainCurrency = PlayerPrefs.GetInt("", 0);

    //        // .. validasi ke backend (ntar, belom gua setup)

    //        //Distance = checkValMainCurrency;
    //    }
    //}


    // ini nyoba" doang bisa apa ngga (i've never tested it)
    private void ComponentLoadData(string key, ref object dataType)
    {
        if (PlayerPrefs.HasKey(key))
        {
            object checkValData;
            switch (dataType)
            {
                case int:
                    checkValData = PlayerPrefs.GetInt(key, 0);
                    break;
                case float:
                    checkValData = PlayerPrefs.GetFloat(key, 0);
                    break;
                case string:
                    checkValData = PlayerPrefs.GetString(key, "0");
                    break;
                default:
                    checkValData = null;
                    break;
            }

            dataType = checkValData;

            // .. validasi ke backend (ntar, belom gua setup)

            //this.dataType = ;
        }
    }
}
