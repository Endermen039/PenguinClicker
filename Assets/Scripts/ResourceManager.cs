using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    [SerializeField] public float totalMaterials = 0.0f;
    public float materialsPerClick = 1.0f;

    public void AddMaterial(float mat)
    {
        totalMaterials = totalMaterials + mat;

    }

    public bool SubtractMaterial(float mat)
    {

        if (totalMaterials - mat < 0)
        {
            return false;
        }
        totalMaterials = totalMaterials - mat;
        return true;
    }

    public bool AuthorizeTransaction(float cost)
    {
        return totalMaterials >= cost;
    }

    public void IncreaseMaterialsOnClick(float amount)
    {
        materialsPerClick += amount;
    }
}
