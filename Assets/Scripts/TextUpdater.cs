using UnityEngine;
using TMPro;

public class TextUpdater : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textComponent;
    [SerializeField] public ResourceManager resourceManager;

    private void Update()
    {
        float textTotal = resourceManager.totalMaterials;
        textComponent.text = textTotal.ToString("F0");
    }

}
