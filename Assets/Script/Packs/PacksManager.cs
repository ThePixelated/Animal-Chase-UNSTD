using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor.Rendering;
using UnityEngine;

public class PacksManager : MonoBehaviour
{ 
    [SerializeField] private Transform showcasePackParentTransf;
    [SerializeField] private GameObject prefabShowcasePack;
    [SerializeField] private GameObject prefabPackItem;
    [SerializeField] private List<ShopPacks_SO> packShowcase = new List<ShopPacks_SO>();
    [SerializeField] private AnimalCatalogue animalCalatogue;
    [SerializeField] Dictionary<AnimalType, BaseDataAnimal> dictAnimalCatalogue = new Dictionary<AnimalType, BaseDataAnimal>();
    private List<ShopPacks_SO> _localPackShowcase;

    public static event Action<PackItemData> onChooseItemPack;

    [HideInInspector] public static void ChoosingItemPack(PackItemData data)
    {
        onChooseItemPack?.Invoke(data);
    }

    private void Awake()
    {
        _localPackShowcase = new List<ShopPacks_SO>(packShowcase);

        for (int i = 0; i < animalCalatogue.Data.Count; i++)
        {
            dictAnimalCatalogue.Add(animalCalatogue.Data[i].AnimalType, animalCalatogue.Data[i]);
        }
    }

    private void Start()
    {
        for (int i = 0; i < _localPackShowcase.Count; i++)
        {
            GameObject panel = Instantiate(prefabShowcasePack, showcasePackParentTransf);
            panel.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = _localPackShowcase[i].PackName;

            Transform contentParentTransf = panel.transform.GetChild(1).GetChild(0).GetChild(0);
            List<PackItemShop> temp = _localPackShowcase[i].AvailablePack;

            for (int j = 0; j < temp.Count; j++)
            {
                GameObject objPackItem = Instantiate(prefabPackItem, contentParentTransf);
                // ambil count individual pack, cari mediannya

                for (int k = 0; k < temp[j].IndividualPacks.Count; k++)
                {
                    temp[j].IndividualPacks[k].AnimalData = dictAnimalCatalogue[temp[j].IndividualPacks[k].IndexCatalogue];
                }

                PackItemData packItem = objPackItem.GetComponent<PackItemData>();
                packItem.PackName = _localPackShowcase[i].PackName;
                packItem.PackItemShop = temp[j];
            }
        }

        _localPackShowcase.Clear();
        _localPackShowcase = null;
    }
}
