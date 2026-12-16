using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UISelectedItemPack : MonoBehaviour
{
    [SerializeField] private GameObject selectedPackPanel;
    [SerializeField] private Transform parentContent;
    [SerializeField] private GameObject prefabCard;
    [SerializeField] private TextMeshProUGUI McTxt;
    [SerializeField] private TextMeshProUGUI titlePacnTxt;
    [SerializeField] private TextMeshProUGUI sub_titlePacnTxt;

    private PackItemData _packItemData;
    private List<GameObject> _objPrefabCard = new List<GameObject>();

    private void OnEnable()
    {
        PacksManager.onChooseItemPack += PackItemChosen;
    }

    private void OnDisable()
    {
        PacksManager.onChooseItemPack -= PackItemChosen;
    }

    private void Start()
    {
        McTxt.text = "Mc " + PlayerData.Data.InfoPlayer.MainCurrency.ToString();
    }

    private void PackItemChosen(PackItemData data)
    {
        selectedPackPanel.SetActive(true);
        _packItemData = data;

        RenderAllCard();
    }

    private void RenderAllCard()
    {
        foreach (var item in _objPrefabCard)
        {
            Destroy(item);
        }

        _objPrefabCard.Clear();

        titlePacnTxt.text = _packItemData.PackName;
        sub_titlePacnTxt.text = _packItemData.PackItemShop.IndividualPackName; 
        for (int i = 0; i < _packItemData.PackItemShop.IndividualPacks.Count; i++)
        {
            var obj = Instantiate(prefabCard, parentContent);
            _objPrefabCard.Add(obj);
        }
    }
}
