using UnityEngine;

public enum UpgradeType
{
    MaterialsPerClick,
    PassiveProduction,
}
    [CreateAssetMenu(
        fileName = "New Upgrade",
        menuName = "Game/Upgrade",
        order = 1)
    ]
public class UpgradeData : ScriptableObject
{
    public string upgradeName;
    public string description;
    public float baseCost;
    public float effectValue;
    public float costMultiplier;
    public UpgradeType upgradeType;
    public Sprite upgradeIcon;
    public bool isRepeatable;
    public int maxLevel;
    public int curLevel;

}
