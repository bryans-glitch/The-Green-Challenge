using UnityEngine;

public class SoilPlot : MonoBehaviour
{
    public GameObject plantPrefab;
    public Transform plantPosition;

    private bool isPlanted = false;

    public void TryPlant()
    {
        if (isPlanted)
        {
            Debug.Log("This soil already has a plant!");
            return;
        }

        if (plantPrefab == null)
        {
            Debug.LogWarning("Plant prefab is missing!");
            return;
        }

        Vector3 spawnPosition = plantPosition != null
            ? plantPosition.position
            : transform.position + Vector3.up * 0.3f;

        Instantiate(
            plantPrefab,
            spawnPosition,
            Quaternion.identity
        );

        isPlanted = true;

        Debug.Log("Seed planted successfully!");
    }
}