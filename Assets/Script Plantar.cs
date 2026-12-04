using UnityEngine;

public class PlantingInteractor : MonoBehaviour
{
    public float interactionDistance = 3f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            TryPlant();
        }
    }

    void TryPlant()
    {
        Ray ray = new Ray(
            transform.position,
            transform.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit,
            interactionDistance))
        {
            SoilPlot soil = hit.collider.GetComponent<SoilPlot>();

            if (soil != null)
            {
                soil.TryPlant();
            }
        }
    }
}