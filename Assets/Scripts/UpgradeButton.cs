using UnityEngine;

public class UpgradeButton : MonoBehaviour
{
    [SerializeField] private UpgradeData upgradeData;
    [SerializeField] private UpgradeManager upgradeManager;

    public void OnUpgradeClick()
    {
        upgradeManager.PurchaseUpgrade(upgradeData);
    }
}
