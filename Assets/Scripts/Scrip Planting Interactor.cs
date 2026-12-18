
using UnityEngine;
using UnityEngine.InputSystem;

public class PlantingInteractor : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;
    public SeedInventory seedInventory;

    [Header("Interaction")]
    public float interactionDistance = 4f;

    [Header("Planting Sound")]
    public AudioSource audioSource;
    public AudioClip plantingSound;

    private SeedBag currentBag;
    private SoilPlot currentSoil;

    private void Start()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;

        if (seedInventory == null)
            seedInventory = GetComponent<SeedInventory>();

        if (seedInventory == null)
            seedInventory = FindFirstObjectByType<SeedInventory>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        currentBag = null;
        currentSoil = null;

        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactionDistance))
        {
            currentBag = hit.collider.GetComponentInParent<SeedBag>();
            currentSoil = hit.collider.GetComponentInParent<SoilPlot>();

            if (currentBag != null &&
                Keyboard.current != null &&
                Keyboard.current.eKey.wasPressedThisFrame)
            {
                currentBag.SelectSeed(seedInventory);
            }

            if (currentSoil != null &&
                Keyboard.current != null)
            {
                if (Keyboard.current.fKey.wasPressedThisFrame)
                {
                    if (seedInventory != null &&
                        seedInventory.hasSelectedSeed)
                    {
                        bool podePlantar =
                            seedInventory.selectedSeed == currentSoil.soilCropType &&
                            currentSoil.CanPlant();

                        if (podePlantar)
                        {
                            currentSoil.TryPlant(seedInventory.selectedSeed);

                            if (audioSource != null && plantingSound != null)
                            {
                                audioSource.PlayOneShot(plantingSound);
                            }
                        }
                    }
                    else
                    {
                        Debug.Log("Choose seeds first!");
                    }
                }

                if (Keyboard.current.qKey.wasPressedThisFrame)
                {
                    currentSoil.WaterPlants();
                }
            }
        }
    }

    private void OnGUI()
    {
        if (currentBag != null)
        {
            GUI.Label(
                new Rect(20, Screen.height - 80, 400, 30),
                "Press E to select " + currentBag.seedType + " seeds"
            );
        }

        if (currentSoil != null)
        {
            if (seedInventory == null ||
                !seedInventory.hasSelectedSeed)
            {
                GUI.Label(
                    new Rect(20, Screen.height - 80, 500, 30),
                    "Choose seeds before planting!"
                );
            }
            else if (seedInventory.selectedSeed != currentSoil.soilCropType)
            {
                GUI.Label(
                    new Rect(20, Screen.height - 80, 500, 30),
                    "Wrong seeds for this soil!"
                );
            }
            else if (currentSoil.CanPlant())
            {
                GUI.Label(
                    new Rect(20, Screen.height - 80, 500, 30),
                    "Press F to plant " + currentSoil.soilCropType
                );
            }

            if (currentSoil.CanWater())
            {
                GUI.Label(
                    new Rect(20, Screen.height - 50, 500, 30),
                    "Press Q to water plants"
                );
            }
        }
    }
}
