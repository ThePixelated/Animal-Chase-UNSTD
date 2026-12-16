using UnityEngine;
using UnityEngine.UI;

public class PackItemData : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private PackItemShop packItemShop;
    public string PackName { get; set; }
    public PackItemShop PackItemShop { get { return packItemShop; } set { packItemShop = value; } }

    private void Start()
    {
        button.onClick.AddListener(ChooseItemPack);
    }

    private void ChooseItemPack()
    {
        PacksManager.ChoosingItemPack(this);
    }
}
