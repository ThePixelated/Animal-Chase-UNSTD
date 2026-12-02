using UnityEngine;

public class PlayerData : MonoBehaviour
{
    public static int Distance { get; private set; }
    public static int MainCurrency { get; private set; }

    private void Awake()
    {
        LoadData();
    }

    //public static void SetFloat(string key, float value) => PlayerPrefs.SetFloat(key, value);
    //public static void SetInt(string key, int value) => PlayerPrefs.SetInt(key, value);
    //public static void SetString(string key, string value) => PlayerPrefs.SetString(key, value);

    public static void SetPlayerData(string key, float value) => PlayerPrefs.SetFloat(key, value);
    public static void SetPlayerData(string key, int value) => PlayerPrefs.SetInt(key, value);
    public static void SetPlayerData(string key, string value) => PlayerPrefs.SetString(key, value);

    private static void LoadData()
    {
        if (PlayerPrefs.HasKey("Distance"))
        {
            int checkValDistance = PlayerPrefs.GetInt("", 0);

            // .. validasi ke backend (ntar, belom gua setup)

            Distance = checkValDistance;
        }

        if (PlayerPrefs.HasKey("MainCurrency"))
        {
            int checkValMainCurrency = PlayerPrefs.GetInt("", 0);

            // .. validasi ke backend (ntar, belom gua setup)

            Distance = checkValMainCurrency;
        }
    }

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
