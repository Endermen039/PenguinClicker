using System;
using UnityEngine;
using UnityEngine.UIElements;

public class UIManager : MonoBehaviour
{
    [SerializeField] private ResourceManager resourceManager;
    [SerializeField] private GameObject specialShopUI;


    public void OnMaterialButtonClicked()
    {
        resourceManager.AddMaterial(resourceManager.materialsPerClick);
    }

    public void OnSpecialShopOpen()
    {
        specialShopUI.gameObject.SetActive(true);
    }

    public void OnSpecialShopClose()
    {
        specialShopUI.gameObject.SetActive(false);
    }
}
