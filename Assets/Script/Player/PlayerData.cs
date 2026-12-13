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
            Debug.Log("DATA LOADED!");
            SaveSystem.PrintJSONData();
        }
        else
        {
            // buatin method first time innitialization
            Debug.LogWarning("CREATE NEW DATA!");

            Data.UserID = "UID" + Guid.NewGuid().ToString();
            Data.InfoPlayer = new InfoPlayer
            {
                Miles = 0,
                MainCurrency = 0,
                TotalMainCurreny = 0,
                Animal = 0,
                TotalAnimal = 0,
                AnimalUnlocked = 0,
                PlayTime = 0,
                JoinedDate = DateTime.Now.ToString()
            };
            Data.CountryData = flagDatabase.CountryDatas[76]; // hardcoded index "78 indonesia" harusnya tapi jadi iceland

            Data.ItemPlayer = new ItemPlayer();

            SavePlayerData();

            SaveSystem.PrintJSONData();
            Debug.Log(Data.InfoPlayer.JoinedDate);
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

    public static void SetPlaytime(int newData)
    {
        Data.InfoPlayer.PlayTime = newData;
        SavePlayerData();
    }

    public static void SetMiles(int newData)
    {
        Data.InfoPlayer.Miles += newData;
        SavePlayerData();
    }

    public static void SetMainCurrency(int newData)
    {
        Data.InfoPlayer.MainCurrency += newData;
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
