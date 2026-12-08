using System;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private ResourceManager resourceManager;
    public void OnMaterialButtonClicked()
    {
        resourceManager.AddMaterial(resourceManager.materialsPerClick);
    }
}
