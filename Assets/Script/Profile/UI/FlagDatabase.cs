using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FlagDatabase", menuName = "Scriptable Objects/FlagDatabase")]
public class FlagDatabase : ScriptableObject
{
    public List<CountryData> ListCountryData = new List<CountryData>();

    [SerializeField]
    public Dictionary<string, CountryData> DictCountryData = new Dictionary<string, CountryData>();

    private void OnValidate()
    {
        DictCountryData.Clear();

        foreach (var item in ListCountryData)
        {
            DictCountryData.Add(item.CountryName, item);
        }
    }
}

[System.Serializable]
public class CountryData
{
    public string CountryName;
    public int CountryIndexID;
    public Sprite CountrySprite;
}
