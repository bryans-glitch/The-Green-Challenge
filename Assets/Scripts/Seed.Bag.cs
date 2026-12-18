
using UnityEngine;

public class SeedBag : MonoBehaviour
{
    [Header("Seed Type")]
    public CropType seedType;

    public void SelectSeed(SeedInventory inventory)
    {
        if (inventory == null)
        {
            Debug.LogWarning("SeedInventory not found!");
            return;
        }

        inventory.SelectSeed(seedType);

        Debug.Log(seedType + " seeds selected!");
    }
}
