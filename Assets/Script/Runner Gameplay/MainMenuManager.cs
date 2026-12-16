using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private MeshFilter animalObj;
    [SerializeField] private GameObject mainMenuObj;

    private void OnEnable()
    {
        GameManager.onGameStart += DisableHomeHUD;
    }

    private void OnDisable()
    {
        GameManager.onGameStart -= DisableHomeHUD;
    }

    private void DisableHomeHUD()
    {
        mainMenuObj.SetActive(false);
    }

    private void Start()
    {
        animalObj.sharedMesh = PlayerData.Data.AnimalSanctuary[PlayerData.Data.AnimalInUse].Base.AnimalObj.transform.GetChild(0).GetComponent<MeshFilter>().sharedMesh;
    }
}
