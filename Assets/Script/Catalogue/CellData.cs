using UnityEngine;
using UnityEngine.UI;

public class CellData : MonoBehaviour
{
    public Image thumbnail;
    public Image background;
    public Image shaded;
    [SerializeField] private Button buttonCell;
    public BaseDataAnimal BaseDataAnimal { get; set; }

    private void Start()
    {
        buttonCell.onClick.AddListener(ChooseAnimalButton);
    }

    public void ChooseAnimalButton()
    {
        CatalogueManager.ChoosingAnimal(BaseDataAnimal);
    }
}
