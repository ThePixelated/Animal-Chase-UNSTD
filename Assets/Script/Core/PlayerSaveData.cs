using System;
using System.Collections.Generic;

[Serializable]
public class PlayerSaveData
{
    public string UserID;
    public InfoPlayer InfoPlayer;
    public ItemPlayer ItemPlayer;
    public CountryData CountryData;
    public int AnimalInUse;
    public List<AnimalData> AnimalSanctuary;
    public AnimalCollection AnimalCollection;
}

[Serializable]
public class InfoPlayer
{
    public string UserName;
    public int Miles;
    public int MainCurrency;
    public int TotalMainCurreny;
    public int Animal;
    public int TotalAnimal;
    public int AnimalUnlocked;
    public int PlayTime;
    public string JoinedDate;
}

[Serializable]
public class ItemPlayer // JANGAN DI INTIALIZE
{
    public int Totem;
}