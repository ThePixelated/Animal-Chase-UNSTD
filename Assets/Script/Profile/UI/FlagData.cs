using UnityEngine;
using UnityEngine.UI;

public class FlagData : MonoBehaviour
{
    [SerializeField] private Button subFlagBtn;
    public CountryData CountryData { get; set; }


    private void Awake()
    {
        name = CountryData.CountryName;
        gameObject.GetComponent<Image>().sprite = CountryData.CountrySprite;

        subFlagBtn.onClick.AddListener(ChooseFlag);
    }

    public void ChooseFlag()
    {
        UIFlag.ChoosingFlag(CountryData.CountryIndexID);
    }
}
