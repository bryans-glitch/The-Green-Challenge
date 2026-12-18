
using UnityEngine;

public enum CropType
{
    Carrot,
    Turnip,
    Pumpkin,
    Corn
}

public class SeedInventory : MonoBehaviour
{
    public CropType selectedSeed;
    public bool hasSelectedSeed = false;

    public void SelectSeed(CropType seed)
    {
        selectedSeed = seed;
        hasSelectedSeed = true;

        Debug.Log("Selected seed: " + selectedSeed);
    }
}
