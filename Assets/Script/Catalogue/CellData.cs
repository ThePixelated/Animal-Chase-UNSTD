using UnityEngine;
using UnityEngine.UI;

public class CellData : MonoBehaviour
{
    public GameObject favoriteObj;
    public GameObject lockObj;
    public GameObject Piwpiw;
    public Image thumbnail;
    public Image background;
    public Image shaded;
    //public Image favorite;
    //public Image locked;
    [SerializeField] private Button buttonCell;
    public BaseDataAnimal BaseDataAnimal { get; set; }
    public int IndexAnimal { get; set; } = 0;
    
    private void OnEnable()
    {
        SanctuaryManager.onSellAnimal += DestroyObj;
        SanctuaryManager.onCallCellData += ReturnThisCellData;
    }

    private void OnDisable()
    {
        SanctuaryManager.onCallCellData -= ReturnThisCellData;
        SanctuaryManager.onSellAnimal -= DestroyObj;

    }

    private void OnDestroy()
    {
        SanctuaryManager.onCallCellData -= ReturnThisCellData;
        SanctuaryManager.onSellAnimal -= DestroyObj;
    }

    private void DestroyObj(int data)
    {
        //if (IndexAnimal == data)
        //{
            Destroy(gameObject);
        //}
    }

    private void Start()
    {
        buttonCell.onClick.AddListener(ChooseAnimalCatalogue);
        buttonCell.onClick.AddListener(ChooseAnimalSanctuary);
    }

    public void ChooseAnimalCatalogue()
    {
        CatalogueManager.ChoosingAnimal(BaseDataAnimal);
    }

    public void ChooseAnimalSanctuary()
    {
        SanctuaryManager.ChoosingAnimal(IndexAnimal);
    }

    public void ReturnThisCellData(int data)
    {
        if (IndexAnimal == data)
        {
            SanctuaryManager.CurrentCellData = this;
        }
    }
}
