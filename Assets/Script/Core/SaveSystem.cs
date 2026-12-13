using UnityEngine;

public class SaveSystem : MonoBehaviour
{
   public static void SaveData(PlayerSaveData data)
    {
        string json = JsonUtility.ToJson(data, true);
        PlayerPrefs.SetString("PlayerSaveData", json);
    }

    public static PlayerSaveData LoadData()
    {
        string json = PlayerPrefs.GetString("PlayerSaveData", "NULL");

        if (json != "NULL")
        {
            PlayerSaveData parsePlayerSaveData = JsonUtility.FromJson<PlayerSaveData>(json);
            //Debug.Log(parseCountryData == null ? "NULL" : "APAANSI");
            return parsePlayerSaveData;
        }


        return null;
    }

    public static void PrintJSONData()
    {
        Debug.LogAssertion(PlayerPrefs.GetString("PlayerSaveData", "DATA NULL"));
    }
}
