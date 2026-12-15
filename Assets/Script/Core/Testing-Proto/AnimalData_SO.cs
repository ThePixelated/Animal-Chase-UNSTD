using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AnimalData_SO", menuName = "Scriptable Objects/AnimalData_SO")]
public class AnimalData_SO : ScriptableObject
{
    public List<AnimalData> AnimalData;
}
