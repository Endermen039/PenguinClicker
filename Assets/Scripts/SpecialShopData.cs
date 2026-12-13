using UnityEngine;

[CreateAssetMenu(fileName = "New Special Item", menuName = "Shop/Special Data", order = 1)]

public class SpecialShopData : ScriptableObject
{
    public string itemName;
    [TextArea] public string description;

    public float cost;
    public Sprite itemSprite;
    public SpecialItemType itemType;
}

public enum SpecialItemType
{
    Cosmetic,
    Trophy
}