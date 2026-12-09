using System.Resources;
using TMPro;
using UnityEngine;

public class fpsScript : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textComponent;
    [SerializeField] public ProductionManager productionManager;

    private void Update()
    {
        float textFPS = productionManager.materialsPerSec;
        textComponent.text = $"{textFPS.ToString():F1} fps";
    }

}
