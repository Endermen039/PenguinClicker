using System.Collections.Generic;
using System.Net;
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    [SerializeField] private ResourceManager resourceManager;
    [SerializeField] private ProductionManager productionManager;
    [SerializeField] private List<UpgradeData> upgradeAssets;
    [SerializeField] private AudioSource audioSource;
    private List<UpgradeProgress> upgradeProgress = new List<UpgradeProgress>();

    private void Awake()
    {
        InitializeUpgrades();
    }
    private void InitializeUpgrades()
    {
        foreach (UpgradeData upgrade in upgradeAssets)
        {
            UpgradeProgress progress = new UpgradeProgress
            {
                upgradeData = upgrade,
                currentLevel = 0,
                currentCost = upgrade.baseCost
            };

            upgradeProgress.Add(progress);
        }
    }
    public UpgradeProgress GetUpgradeProgress(UpgradeData upgrade)
    {
        return upgradeProgress.Find(
            progress => progress.upgradeData == upgrade
        );
    }

    public void PurchaseUpgrade(UpgradeData upgradeData)
    {
        UpgradeProgress progress = GetUpgradeProgress(upgradeData);

        if (progress == null)
        {
            return;
        }

        if (upgradeData.maxLevel != -1 && progress.currentLevel >= upgradeData.maxLevel)
        {
            return;
        }

        if (!resourceManager.SubtractMaterial(progress.currentCost))
        {
            return;
        }

        if (upgradeData.upgradeType == UpgradeType.MaterialsPerClick)
        {
            resourceManager.IncreaseMaterialsOnClick(upgradeData.effectValue);
        }

        if (upgradeData.upgradeType == UpgradeType.PassiveProduction)
        {
            productionManager.IncreaseMaterialsPerSec(upgradeData.effectValue);
        }

        audioSource.PlayOneShot(audioSource.clip);

        progress.currentLevel += 1;

        progress.currentCost *= upgradeData.costMultiplier;

    }
}
