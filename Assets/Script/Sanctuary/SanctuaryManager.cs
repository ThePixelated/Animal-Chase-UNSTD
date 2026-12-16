using System;
using System.Collections.Generic;
using UnityEngine;

public class SanctuaryManager : MonoBehaviour
{
    [SerializeField] private UISanctuary m_UISanctuary;
    [SerializeField] private MeshFilter animalObj; 
    private int _pickedIndex;
    public static CellData CurrentCellData;
    public List<AnimalData> LocalAnimalDataPlayer { get; set; } = new List<AnimalData>();
    public static Action<int> onChoosingAnimal;
    [HideInInspector] public static void ChoosingAnimal(int data) => onChoosingAnimal?.Invoke(data);
    public static Action<int> onSellAnimal;
    [HideInInspector] public static void SellingAnimal(int data) => onSellAnimal?.Invoke(data);
    public static Action onLimitSellQuantity;
    [HideInInspector] public static void LimitSellQuantity() => onLimitSellQuantity?.Invoke();
    public static Action<int> onCallCellData;
    [HideInInspector] public static void CallCellData(int data) => onCallCellData?.Invoke(data);
    public static Action<int> onToggleFavoriteAnimal;
    [HideInInspector] public static void ToggleFavoriteAnimal(int data) => onToggleFavoriteAnimal?.Invoke(data);
    public static Action<int> onToggleLockAnimal;
    [HideInInspector] public static void ToggleLockAnimal(int data) => onToggleFavoriteAnimal?.Invoke(data);

    private void OnEnable()
    {
        onChoosingAnimal += ChoosenAnimal;
    }

    private void OnDisable()
    {
        onChoosingAnimal -= ChoosenAnimal;
    }

    public void ChoosenAnimal(int dataIndex)
    {
        _pickedIndex = dataIndex;
        m_UISanctuary.RenderChosenAnimal(dataIndex);
        animalObj.sharedMesh = PlayerData.Data.AnimalSanctuary[dataIndex].Base.AnimalObj.transform.GetChild(0).GetComponent<MeshFilter>().sharedMesh;
        CallCellData(_pickedIndex);
        Debug.Log(CurrentCellData.IndexAnimal);
    }

    private void Start()
    {
        LocalAnimalDataPlayer = PlayerData.Data.AnimalSanctuary;
        ChoosenAnimal(PlayerData.Data.AnimalInUse);
        //animalObj.sharedMesh = PlayerData.Data.AnimalSanctuary[PlayerData.Data.AnimalInUse].Base.AnimalObj.transform.GetChild(0).GetComponent<MeshFilter>().sharedMesh;
        //CallCellData(PlayerData.Data.AnimalInUse);
    }

    public void PickedAnimal()
    {
        PlayerData.SetRefPlayerData(_pickedIndex, ref PlayerData.Data.AnimalInUse);
        m_UISanctuary.RenderChosenAnimal(_pickedIndex);
    }

    public void FavoritedAnimalButton()
    {
        PlayerData.Data.AnimalSanctuary[_pickedIndex].isFavorite = !PlayerData.Data.AnimalSanctuary[_pickedIndex].isFavorite; // jangan gini
        m_UISanctuary.RenderChosenAnimal(_pickedIndex);
        ToggleFavoriteAnimal(_pickedIndex);
    }

    public void LockedAnimalButton()
    {
        PlayerData.Data.AnimalSanctuary[_pickedIndex].isLocked = !PlayerData.Data.AnimalSanctuary[_pickedIndex].isLocked; // jangan gini
        m_UISanctuary.RenderChosenAnimal(_pickedIndex);
        ToggleLockAnimal(_pickedIndex);
    }

    public void SellAnimal()
    {
        if (PlayerData.Data.AnimalSanctuary.Count < 2)
        {
            LimitSellQuantity();
            return;
        }

        if (_pickedIndex == PlayerData.Data.AnimalInUse)
        {
            return;
        }

        if (LocalAnimalDataPlayer[_pickedIndex].isLocked)
        {
            return;
        }

        PlayerData.SetInfoPlayer(PlayerData.Data.AnimalSanctuary[_pickedIndex].AnimalValue, ref PlayerData.Data.InfoPlayer.MainCurrency);
        PlayerData.AnimalSanctuaryRemove(_pickedIndex);

        if (_pickedIndex < PlayerData.Data.AnimalInUse)
        {
            PlayerData.Data.AnimalInUse--; // jangan gini
        }

        SellingAnimal(_pickedIndex);
    }
}
