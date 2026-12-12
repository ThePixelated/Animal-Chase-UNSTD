using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FlagDatabase", menuName = "Scriptable Objects/FlagDatabase")]
public class FlagDatabase : ScriptableObject
{
    public List<CountryData> CountryDatas = new List<CountryData>();
}

[System.Serializable]
public class CountryData
{
    public string CountryName;
    public int CountryIndexID;
    public Sprite CountrySprite;
}
