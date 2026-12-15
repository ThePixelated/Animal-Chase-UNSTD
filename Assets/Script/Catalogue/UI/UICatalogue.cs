
using TMPro;
using UnityEngine;


public class UICatalogue : MonoBehaviour
{
    [SerializeField] private CatalogueManager m_catalogueManager;
    [SerializeField] private Transform parentContent;
    [SerializeField] private GameObject prefabCell; // CellData.cs : // img anim, img, bg, img, panel, img fav, img lock, img, highlight, img unclokded, button, subscribe ke event/delegate 

    [SerializeField] private TextMeshProUGUI McTxt;
    [SerializeField] private TextMeshProUGUI tierTxt;
    [SerializeField] private TextMeshProUGUI statusCharTxt; // cek by PlayerData, cek lewat animal collection udah ada belom

    //private List<BaseDataAnimal> _animalCatalogue;

    private void OnEnable()
    {
        CatalogueManager.onChooseAnimal += UpdateRenderText;
    }

    private void OnDisable()
    {
        CatalogueManager.onChooseAnimal -= UpdateRenderText;
    }

    private void UpdateRenderText(BaseDataAnimal data)
    {
        tierTxt.text = data.Tier.ToString();
        //statusChar.text = data.
    }

    private void Start()
    {
        //_animalCatalogue = m_catalogueManager.AnimalCatalogue.Data;

        McTxt.text = "Mc " + PlayerData.Data.InfoPlayer.MainCurrency.ToString();
        tierTxt.text = m_catalogueManager.AnimalCatalogue.Data[0].Tier.ToString();

        foreach (var item in m_catalogueManager.AnimalCatalogue.Data)
        {
            // INITIALIZE

            var tempe = Instantiate(prefabCell, parentContent); // add parent ntar


            CellData cellData = tempe.GetComponent<CellData>();
            cellData.BaseDataAnimal = item;
            cellData.thumbnail.sprite = cellData.BaseDataAnimal.Thumbnail;
            cellData.background.color = cellData.BaseDataAnimal.TierColor;
            cellData.shaded.color = cellData.BaseDataAnimal.TierColor;
        }
    }
}
