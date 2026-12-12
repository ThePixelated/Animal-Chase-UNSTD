using System;
using UnityEngine;

[System.Serializable]
public class PlayerSaveData
{
    public string UserID;
    public InfoPlayer InfoPlayer;
    public CountryData CountryData;
}

[System.Serializable]
public class InfoPlayer
{
    public int Miles;
    public int MainCurrency;
    public int TotalMainCurreny;
    public int Animal;
    public int TotalAnimal;
    public int AnimalUnlocked;
    public int PlayTime;
    public DateTime JoinedDate;
}