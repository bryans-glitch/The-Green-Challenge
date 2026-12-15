using UnityEngine;
using UnityEngine.InputSystem;

public class PlantingInteractor : MonoBehaviour
{
    public float interactionDistance = 3f;
    public Camera playerCamera;

    private SoilPlot targetSoil;
    private bool canShowPlantPrompt;
    private bool canShowWaterPrompt;

    void Start()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;
    }

    void Update()
    {
        canShowPlantPrompt = false;
        canShowWaterPrompt = false;
        targetSoil = null;

        if (playerCamera == null)
            return;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            SoilPlot soil = hit.collider.GetComponentInParent<SoilPlot>();

            if (soil != null)
            {
                targetSoil = soil;

                canShowPlantPrompt = soil.CanPlant();
                canShowWaterPrompt = soil.CanWater();

                if (Keyboard.current != null)
                {
                    if (canShowPlantPrompt &&
                        Keyboard.current.fKey.wasPressedThisFrame)
                    {
                        targetSoil.TryPlant();
                    }

                    if (canShowWaterPrompt &&
                        Keyboard.current.gKey.wasPressedThisFrame)
                    {
                        targetSoil.WaterPlants();
                    }
                }
            }
        }
    }

    void OnGUI()
    {
        if (!canShowPlantPrompt && !canShowWaterPrompt)
            return;

        GUIStyle style = new GUIStyle();
        style.fontSize = 20;
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = Color.white;
        style.alignment = TextAnchor.MiddleCenter;

        if (canShowPlantPrompt)
        {
            GUI.Label(
                new Rect(0, Screen.height * 0.62f, Screen.width, 40),
                "Press F to Plant",
                style
            );
        }

        if (canShowWaterPrompt)
        {
            GUI.Label(
                new Rect(0, Screen.height * 0.67f, Screen.width, 40),
                "Press G to Water",
                style
            );
        }
    }
}
