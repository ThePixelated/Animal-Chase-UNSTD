using Unity.VisualScripting;
using UnityEngine;

public class UISelection : MonoBehaviour
{

    [SerializeField] private GameObject[] selectionBtns;
    [SerializeField] private GameObject[] selectionSections;
    private int _indexSelection = 0;

    private void Awake()
    {
        InnitialStatePanel();
    }

    public void SelectSection(int indexSection)
    {
        for (int i = 0; i < 2; i++)
        {
            ConfigStatePanel();
            _indexSelection = indexSection;
        }
    }

    private void ConfigStatePanel()
    {
        var temp = selectionBtns[_indexSelection].transform;
        GameObject selectedPrev = temp.GetChild(1).gameObject;
        selectedPrev.SetActive(!selectedPrev.activeSelf);

        GameObject nonSelectedPrev = temp.GetChild(0).gameObject;
        nonSelectedPrev.SetActive(!nonSelectedPrev.activeSelf);

        selectionSections[_indexSelection].SetActive(!selectionSections[_indexSelection].activeSelf);
    }

    private void InnitialStatePanel()
    {
        for (int i = 0; i < selectionSections.Length; i++)
        {
            var temp = selectionBtns[i].transform;
            GameObject selectedPrev = temp.GetChild(1).gameObject;
            selectedPrev.SetActive(i == 0 ? true : false);

            GameObject nonSelectedPrev = temp.GetChild(0).gameObject;
            nonSelectedPrev.SetActive(i == 0 ? false : true);

            selectionSections[i].SetActive(i == 0 ? true : false);
        }
    }
}
