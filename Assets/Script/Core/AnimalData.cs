using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AnimalData
{
    public string Name;
    public bool isFavorite;
    public bool isLocked;
    public int AnimalValue;
    public AnimalStats Stats;
    public BaseDataAnimal Base;
}

[Serializable]
public class AnimalStats
{
    public int idkman;
}

[Serializable]
public class BaseDataAnimal
{
    public Sprite Thumbnail;
    public GameObject AnimalObj;
    public AnimalType AnimalType;
    public CollectibleType CollectibleType;
    public AnimalTier Tier;
    public Color TierColor;
}

[Serializable]
public class AnimalCollection
{
    [SerializeField]
    public Dictionary<AnimalType, bool> Collections = new Dictionary<AnimalType, bool>();

    public AnimalCollection()
    {
        for (int i = 0; i < Enum.GetNames(typeof(AnimalType)).Length; i++)
        {
            this.Collections.Add((AnimalType)i, false);
        }
    }
}

public enum CollectibleType
{
    WORTEL
}

public enum AnimalTier
{
    UNCOMMON,
    RARE,
    EPIC,
    LEGENDARY
}

public enum AnimalType
{
    Axolotl,
    Bear,
    Bunny,
    Cat, 
    Chicken,
    Cow,
    Crocodile,
    Dog,
    Elephant,
    Fox,
    Frog,
    Mole,
    Monkey,
    Mouse,
    Panda,
    Parrot,
    Penguin,
    Piglet,
    Turtle,
    Unicorn
}
