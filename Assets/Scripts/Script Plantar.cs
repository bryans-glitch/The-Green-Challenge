

using UnityEngine;
using System.Collections;

public class SoilPlot : MonoBehaviour
{
    [Header("Vegetable Allowed")]
    public CropType soilCropType;

    [Header("Shared Prefab")]
    public GameObject earthHillPrefab;

    [Header("Carrot Prefabs")]
    public GameObject carrotPlantPrefab;
    public GameObject carrotFruitPrefab;

    [Header("Turnip Prefabs")]
    public GameObject turnipPlantPrefab;
    public GameObject turnipFruitPrefab;

    [Header("Pumpkin Prefabs")]
    public GameObject pumpkinPlantPrefab;
    public GameObject pumpkinFruitPrefab;

    [Header("Corn Prefabs")]
    public GameObject cornFruitPrefab;

    [Header("Automatic Plant Positions")]
    public float spacing = 0.6f;
    public float plantHeight = 0f;
    public float fruitHeight = 0f;

    [Header("Growth Time")]
    public float earthHillTime = 2f;
    public float plantGrowthTime = 8f;

    [Header("Plant Size")]
    public float plantScaleMultiplier = 3f;

    [Header("Watering")]
    public float waterGrowthReduction = 4f;

    private const int MaxPlants = 4;

    private Transform[] plantPositions;
    private Transform[] fruitPositions;

    private bool[] isPlanted;
    private bool[] isFullyGrown;
    private bool[] isGrowing;
    private bool[] waterRequested;

    private float[] remainingGrowthTimes;
    private GameObject[] currentPlants;

    private void Awake()
    {
        CreatePlantPositions();

        isPlanted = new bool[MaxPlants];
        isFullyGrown = new bool[MaxPlants];
        isGrowing = new bool[MaxPlants];
        waterRequested = new bool[MaxPlants];

        remainingGrowthTimes = new float[MaxPlants];
        currentPlants = new GameObject[MaxPlants];
    }

    private void CreatePlantPositions()
    {
        plantPositions = new Transform[MaxPlants];
        fruitPositions = new Transform[MaxPlants];

        for (int i = 0; i < MaxPlants; i++)
        {
            float x = (i % 2 == 0) ? -spacing / 2f : spacing / 2f;
            float z = (i < 2) ? -spacing / 2f : spacing / 2f;

            GameObject plantPoint = new GameObject(
                "PlantPosition_" + i
            );

            plantPoint.transform.SetParent(transform, false);

            plantPoint.transform.localPosition =
                new Vector3(x, plantHeight, z);

            plantPoint.transform.localRotation = Quaternion.identity;

            plantPositions[i] = plantPoint.transform;

            GameObject fruitPoint = new GameObject(
                "FruitPosition_" + i
            );

            fruitPoint.transform.SetParent(transform, false);

            fruitPoint.transform.localPosition =
                new Vector3(x, fruitHeight, z);

            fruitPoint.transform.localRotation = Quaternion.identity;

            fruitPositions[i] = fruitPoint.transform;
        }
    }

    private Transform GetPosition(int index)
    {
        if (plantPositions == null ||
            index < 0 ||
            index >= plantPositions.Length)
            return null;

        return plantPositions[index];
    }

    private GameObject GetMediumPrefab()
    {
        switch (soilCropType)
        {
            case CropType.Carrot:
                return carrotPlantPrefab;

            case CropType.Turnip:
                return turnipPlantPrefab;

            case CropType.Pumpkin:
                return pumpkinPlantPrefab;

            case CropType.Corn:
                return carrotPlantPrefab;
        }

        return null;
    }

    private GameObject GetFinalPrefab()
    {
        switch (soilCropType)
        {
            case CropType.Carrot:
                return carrotFruitPrefab;

            case CropType.Turnip:
                return turnipFruitPrefab;

            case CropType.Pumpkin:
                return pumpkinFruitPrefab;

            case CropType.Corn:
                return cornFruitPrefab;
        }

        return null;
    }

    public bool CanPlant()
    {
        for (int i = 0; i < MaxPlants; i++)
        {
            if (GetPosition(i) != null && !isPlanted[i])
                return true;
        }

        return false;
    }

    public bool CanWater()
    {
        for (int i = 0; i < MaxPlants; i++)
        {
            if (isPlanted[i] &&
                isGrowing[i] &&
                !isFullyGrown[i] &&
                !waterRequested[i])
                return true;
        }

        return false;
    }

    public bool IsFullyGrown()
    {
        bool hasPlant = false;

        for (int i = 0; i < MaxPlants; i++)
        {
            if (isPlanted[i])
            {
                hasPlant = true;

                if (!isFullyGrown[i])
                    return false;
            }
        }

        return hasPlant;
    }

    public bool TryPlant(CropType selectedSeed)
    {
        if (selectedSeed != soilCropType)
        {
            Debug.Log("Wrong seeds for this soil!");
            return false;
        }

        if (earthHillPrefab == null ||
            GetMediumPrefab() == null ||
            GetFinalPrefab() == null)
        {
            Debug.LogWarning("A plant prefab is missing!", this);
            return false;
        }

        for (int i = 0; i < MaxPlants; i++)
        {
            if (!isPlanted[i] && GetPosition(i) != null)
            {
                isPlanted[i] = true;

                StartCoroutine(GrowPlant(i));

                Debug.Log(
                    soilCropType +
                    " planted in position " + (i + 1)
                );

                return true;
            }
        }

        Debug.Log("All four planting spaces are occupied!");
        return false;
    }

    public void WaterPlants()
    {
        bool wateredSomething = false;

        for (int i = 0; i < MaxPlants; i++)
        {
            if (isPlanted[i] &&
                isGrowing[i] &&
                !isFullyGrown[i] &&
                !waterRequested[i])
            {
                waterRequested[i] = true;
                wateredSomething = true;
            }
        }

        if (wateredSomething)
            Debug.Log("Plants watered! Growth accelerated!");
        else
            Debug.Log("No plants need watering!");
    }

    private void SetPlantScale(int index, GameObject prefab)
    {
        if (currentPlants[index] != null)
        {
            currentPlants[index].transform.localScale =
                prefab.transform.localScale * plantScaleMultiplier;
        }
    }

    private IEnumerator GrowPlant(int index)
    {
        Transform position = GetPosition(index);

        if (position == null)
            yield break;

        // PHASE 1: EARTHHILL

        currentPlants[index] = Instantiate(
            earthHillPrefab,
            position.position,
            position.rotation,
            position
        );

        SetPlantScale(index, earthHillPrefab);

        yield return new WaitForSeconds(earthHillTime);

        if (currentPlants[index] != null)
            Destroy(currentPlants[index]);

        // PHASE 2: MEDIUM VEGETABLE

        GameObject mediumPrefab = GetMediumPrefab();

        currentPlants[index] = Instantiate(
            mediumPrefab,
            position.position,
            position.rotation,
            position
        );

        SetPlantScale(index, mediumPrefab);

        isGrowing[index] = true;
        remainingGrowthTimes[index] = plantGrowthTime;

        while (remainingGrowthTimes[index] > 0f)
        {
            if (waterRequested[index])
            {
                remainingGrowthTimes[index] = Mathf.Max(
                    0f,
                    remainingGrowthTimes[index] -
                    waterGrowthReduction
                );

                waterRequested[index] = false;

                Debug.Log(soilCropType + " received water!");
            }

            remainingGrowthTimes[index] -= Time.deltaTime;

            yield return null;
        }

        if (currentPlants[index] != null)
            Destroy(currentPlants[index]);

        currentPlants[index] = null;

        // PHASE 3: FULLY GROWN VEGETABLE

        Transform fruitPosition = fruitPositions[index];

        if (fruitPosition == null)
            fruitPosition = position;

        GameObject finalPrefab = GetFinalPrefab();

        currentPlants[index] = Instantiate(
            finalPrefab,
            fruitPosition.position,
            fruitPosition.rotation,
            fruitPosition
        );

        SetPlantScale(index, finalPrefab);

        isFullyGrown[index] = true;
        isGrowing[index] = false;

        Debug.Log(soilCropType + " FULLY GROWN!");
    }
}
