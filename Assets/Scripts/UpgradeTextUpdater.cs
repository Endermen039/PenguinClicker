using System.Resources;
using TMPro;
using UnityEngine;

public class UpgradeTextUpdater : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textComponent;
    [SerializeField] private UpgradeData upgradeData;
    [SerializeField] private UpgradeManager upgradeManager;

    private UpgradeProgress progress;

    private void Start()
    {
        progress = upgradeManager.GetUpgradeProgress(upgradeData);
        UpdateText();
    }

    private void Update()
    {
        UpdateText();
    }

    private void UpdateText()
    {
        textComponent.text = $"Cost: {progress.currentCost:F1}   Level: {progress.currentLevel}";
    }

}
