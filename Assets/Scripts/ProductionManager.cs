using UnityEngine;

public class ProductionManager : MonoBehaviour
{
    [SerializeField] private ResourceManager resourceManager;

    public float materialsPerSec = 0.0f;

    public void IncreaseMaterialsPerSec(float amount)
    {
        materialsPerSec += amount;
    }

    private void Update()
    {
        if (materialsPerSec > 0.0f)
        {
            resourceManager.AddMaterial(materialsPerSec * Time.deltaTime);
        }
    }

}
