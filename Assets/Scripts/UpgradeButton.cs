using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeButton : MonoBehaviour
{
    [SerializeField] private UpgradeData upgradeData;
    [SerializeField] private UpgradeManager upgradeManager;
    [SerializeField] private Image buttonImage;
    [SerializeField] private ResourceManager resourceManager;



    private UpgradeProgress progress;

    private Color affordableColor;
    private Color unaffordableColor;

    private void Start()
    {
        progress = upgradeManager.GetUpgradeProgress(upgradeData);

        ColorUtility.TryParseHtmlString("#BDFFD1", out affordableColor);
        ColorUtility.TryParseHtmlString("#5E9A70", out unaffordableColor);


    }

    public void OnUpgradeClick()
    {
        upgradeManager.PurchaseUpgrade(upgradeData);
    }

    private void Update()
    {


        if (progress.currentCost <= resourceManager.totalMaterials)
        {
            buttonImage.color = affordableColor;
        }
        else
        {
            buttonImage.color = unaffordableColor;
        }
    }
}
