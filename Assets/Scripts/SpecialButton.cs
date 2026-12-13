using UnityEngine;
using UnityEngine.UI;

public class SpecialButton : MonoBehaviour
{
    [SerializeField] private SpecialShopManagerScript shopManager;
    [SerializeField] private SpecialShopData item;

    public void BuyItem()
    {
        Debug.Log("BuyItem was called!");
        shopManager.PurchaseItem(item);
        
    }
}
