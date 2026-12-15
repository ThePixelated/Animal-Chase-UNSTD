
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AnimalCatalogue", menuName = "Scriptable Objects/AnimalCatalogue")]
public class AnimalCatalogue : ScriptableObject
{
    public List<BaseDataAnimal> Data;
}
