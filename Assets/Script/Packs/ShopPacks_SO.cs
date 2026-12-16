using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ShopPacks_SO", menuName = "Scriptable Objects/ShopPacks_SO")]
public class ShopPacks_SO : ScriptableObject
{
    public string PackName;
    public List<PackItemShop> AvailablePack = new List<PackItemShop>();
}

[System.Serializable]
public class PackItemShop
{
    public string IndividualPackName;
    public List<AnimalItem> IndividualPacks = new List<AnimalItem>();
    [SerializeField]
    public Dictionary<AnimalTier, float> TierPercentage = new Dictionary<AnimalTier, float>();
}

[System.Serializable]
public class AnimalItem
{
    public AnimalType IndexCatalogue;
    public BaseDataAnimal AnimalData;
}