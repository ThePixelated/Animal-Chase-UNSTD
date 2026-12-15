using System;
using UnityEngine;

public class CatalogueManager : MonoBehaviour
{
    [SerializeField] private AnimalCatalogue animalCatalogue_SO;
    [SerializeField] private MeshFilter animalObj;
    // img anim, img, bg, img, panel, img fav, img lock, img, highlight, img unclokded, button

    public AnimalCatalogue AnimalCatalogue { get { return animalCatalogue_SO; } private set { } }

    private void Start()
    {
        animalObj.sharedMesh = animalCatalogue_SO.Data[0].AnimalObj.transform.GetChild(0).GetComponent<MeshFilter>().sharedMesh;
    }

    public static Action<BaseDataAnimal> onChooseAnimal;
    public static void ChoosingAnimal(BaseDataAnimal data)
    {
        onChooseAnimal?.Invoke(data);
    }

    private void OnEnable()
    {
        onChooseAnimal += ChangeAnimalObj;
    }

    private void OnDisable()
    {
        onChooseAnimal -= ChangeAnimalObj;
    }

    private void ChangeAnimalObj(BaseDataAnimal data)
    {
        GameObject targetData = data.AnimalObj;

        var childMesh = targetData.transform.GetChild(0).GetComponent<MeshFilter>().sharedMesh;

        animalObj.sharedMesh = childMesh;

    }
}
