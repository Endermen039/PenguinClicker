using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class SpecialShopManagerScript : MonoBehaviour
{
    [SerializeField] private ResourceManager resourceManager;
    [SerializeField] private List<SpecialShopData> ownedItems = new();
    [SerializeField] private GameObject topHat;
    [SerializeField] private GameObject fishTrophy;
    [SerializeField] private Button hatButton;
    [SerializeField] private Image topHatImage;
    [SerializeField] private Button trophyButton;
    [SerializeField] private Image trophyImage;

    public bool PurchaseItem(SpecialShopData item)
    {
        if (resourceManager.totalMaterials < item.cost)
            return false;
        resourceManager.SubtractMaterial(item.cost);

        ownedItems.Add(item);

        HandlePurchase(item);

        return true;
    }

    private void HandlePurchase(SpecialShopData item)
    {
        switch (item.itemType)
        {
            case SpecialItemType.Cosmetic:
                Debug.Log("Cosmetic purchased: " + item.itemName);
                topHat.SetActive(true);
                topHatImage.enabled = false;
                hatButton.interactable = false;
                
                break;

            case SpecialItemType.Trophy:
                Debug.Log("Trophy purchased! Victory!");
                fishTrophy.SetActive(true);
                trophyImage.enabled = false;
                trophyButton.interactable = false;
                break;
        }
    }
}
