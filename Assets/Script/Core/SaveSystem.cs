using UnityEngine;

public class SaveSystem : MonoBehaviour
{
   public static void SaveData(PlayerSaveData data)
    {
        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString("CountryData", json);
    }

    public static PlayerSaveData LoadData()
    {
        string json = PlayerPrefs.GetString("CountryData", "NULL");

        if (json != "NULL")
        {
            PlayerSaveData parseCountryData = JsonUtility.FromJson<PlayerSaveData>(json);
            //Debug.Log(parseCountryData == null ? "NULL" : "APAANSI");
            return parseCountryData;
        }


        return null;
    }
}
