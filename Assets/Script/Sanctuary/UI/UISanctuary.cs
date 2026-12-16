using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Unity.Cinemachine.CinemachineSplineRoll;

public class UISanctuary : MonoBehaviour
{
    [SerializeField] private SanctuaryManager m_sanctuaryManager;
    [SerializeField] private Button pickBtn;
    [SerializeField] private GameObject favoriteBtn;
    [SerializeField] private Sprite unfavoritSprite;
    [SerializeField] private Sprite favoritedSprite;
    [SerializeField] private GameObject lockBtn;
    [SerializeField] private Sprite unLockSprite;
    [SerializeField] private Sprite lockedSprite;
    [SerializeField] private Transform parentContent;
    [SerializeField] private GameObject prefabCell;

    [SerializeField] private TMP_InputField animalNameIF;
    [SerializeField] private TextMeshProUGUI infoStatTxt;
    [SerializeField] private TextMeshProUGUI animalValueTxt;
    [SerializeField] private TextMeshProUGUI pickButtonTxt;
    [SerializeField] private TextMeshProUGUI mainCurrencyTxt;

    // sorted filter, tier, locked, favorited, price

    List<AnimalData> _localListAnimalData = new List<AnimalData>();
    //List<GameObject> _instantiateObj = new List<GameObject>();
    private int _currentIndexAnimal;

    private void OnEnable()
    {
        SanctuaryManager.onSellAnimal += AnimalSold;
        SanctuaryManager.onToggleFavoriteAnimal += ToggleAnimalFavAndLock;
        SanctuaryManager.onToggleLockAnimal += ToggleAnimalFavAndLock;
    }

    private void OnDisable()
    {
        SanctuaryManager.onSellAnimal -= AnimalSold;
        SanctuaryManager.onToggleFavoriteAnimal -= ToggleAnimalFavAndLock;
        SanctuaryManager.onToggleLockAnimal -= ToggleAnimalFavAndLock;
    }

    private void AnimalSold(int dataIndex)
    {
        mainCurrencyTxt.text = "Mc " + PlayerData.Data.InfoPlayer.MainCurrency.ToString();
        _localListAnimalData = PlayerData.Data.AnimalSanctuary;
        m_sanctuaryManager.ChoosenAnimal(PlayerData.Data.AnimalInUse);
        RenderCellAnimal();
    }

    //private void ToggleAnimalFavAndLock(int dataIndex)
    //{
    //    CellData cellData = SanctuaryManager.CurrentCellData;
    //    cellData.favoriteObj.SetActive(_localListAnimalData[dataIndex].isFavorite ? true : false);
    //}

    private void ToggleAnimalFavAndLock(int dataIndex)
    {
        CellData cellData = SanctuaryManager.CurrentCellData;
        cellData.favoriteObj.SetActive(_localListAnimalData[dataIndex].isFavorite ? true : false);
        cellData.lockObj.SetActive(_localListAnimalData[dataIndex].isLocked ? true : false);
    }

    private void Start()
    {
        mainCurrencyTxt.text = "Mc " + PlayerData.Data.InfoPlayer.MainCurrency.ToString();

        if (m_sanctuaryManager.LocalAnimalDataPlayer == null) // race prevention
            m_sanctuaryManager.LocalAnimalDataPlayer = PlayerData.Data.AnimalSanctuary;

        _localListAnimalData = PlayerData.Data.AnimalSanctuary;
        _currentIndexAnimal = PlayerData.Data.AnimalInUse;

        RenderCellAnimal();
        //RenderChosenAnimal(_currentIndexAnimal);
    }

    public void RenderChosenAnimal(int indexAnimalData)
    {
        //Debug.Log($"ChoosenAnimal: {indexAnimalData} | CurrentIndex: {_currentIndexAnimal} | AnimalInUse: {PlayerData.Data.AnimalInUse}");

        AnimalData tempAnimalData = _localListAnimalData[indexAnimalData];

        Image favBtn = favoriteBtn.GetComponent<Image>();
        favBtn.sprite = tempAnimalData.isFavorite ? favoritedSprite : unfavoritSprite;

        Image _lockBtn = lockBtn.GetComponent<Image>();
        _lockBtn.sprite = tempAnimalData.isLocked ? lockedSprite : unLockSprite;

        animalNameIF.text = tempAnimalData.Name;

        bool isAnimalPicked = (indexAnimalData == PlayerData.Data.AnimalInUse) ? true : false;
        pickButtonTxt.text = isAnimalPicked ? "Picked" : "Pick";
        pickBtn.interactable = !isAnimalPicked;

        animalValueTxt.text = "Mc " + tempAnimalData.AnimalValue.ToString();
        infoStatTxt.text = "Info Stats:\n  " + tempAnimalData.Stats.idkman.ToString();

        _currentIndexAnimal = indexAnimalData;
    }

    private void RenderCellAnimal()
    {
        int i = 0;
        foreach (var item in _localListAnimalData)
        {
            // INITIALIZE

            GameObject obj = Instantiate(prefabCell, parentContent);

            CellData cellData = obj.GetComponent<CellData>();
            cellData.BaseDataAnimal = item.Base;
            cellData.thumbnail.sprite = cellData.BaseDataAnimal.Thumbnail;
            cellData.background.color = cellData.BaseDataAnimal.TierColor;
            cellData.shaded.color = cellData.BaseDataAnimal.TierColor;
            cellData.favoriteObj.SetActive(item.isFavorite ? true : false);
            cellData.lockObj.SetActive(item.isLocked ? true : false);
            cellData.Piwpiw.SetActive(true);
            cellData.IndexAnimal = i;
            i++;
        }
    }
}
