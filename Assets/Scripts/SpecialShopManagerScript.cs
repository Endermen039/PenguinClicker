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
    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private GameObject specialShop;
    [SerializeField] private AudioSource audioSource;

    public void PlaySpecialSound()
    {
        audioSource.PlayOneShot(audioSource.clip);
    }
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
                PlaySpecialSound();
                dialogueManager.StartHatDialogue();
                topHat.SetActive(true);
                topHatImage.enabled = false;
                hatButton.interactable = false;
                
                break;

            case SpecialItemType.Trophy:
                PlaySpecialSound();
                dialogueManager.StartTrophyDialogue();
                specialShop.SetActive(false);
                fishTrophy.SetActive(true);
                trophyImage.enabled = false;
                trophyButton.interactable = false;
                break;
        }
    }
}
