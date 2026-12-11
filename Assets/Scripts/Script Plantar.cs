using UnityEngine;
using System.Collections;

public class SoilPlot : MonoBehaviour
{
    [Header("Plant Prefabs")]
    public GameObject earthHillPrefab;
    public GameObject turnipPlantPrefab;
    public GameObject turnipFruitPrefab;

    [Header("Four Plant Positions")]
    public Transform[] plantPositions = new Transform[4];

    [Header("Fruit Positions")]
    public Transform[] fruitPositions = new Transform[4];

    [Header("Growth Time")]
    public float earthHillTime = 2f;
    public float plantGrowthTime = 8f;

    [Header("Plant Size")]
    public float plantScaleMultiplier = 3f;

    [Header("Watering")]
    public float waterGrowthReduction = 4f;

    private const int MaxPlants = 4;

    private bool[] isPlanted;
    private bool[] isFullyGrown;
    private bool[] isGrowing;
    private bool[] waterRequested;

    private float[] remainingGrowthTimes;
    private GameObject[] currentPlants;

    private void Awake()
    {
        isPlanted = new bool[MaxPlants];
        isFullyGrown = new bool[MaxPlants];
        isGrowing = new bool[MaxPlants];
        waterRequested = new bool[MaxPlants];

        remainingGrowthTimes = new float[MaxPlants];
        currentPlants = new GameObject[MaxPlants];
    }

    private Transform GetPosition(int index)
    {
        if (plantPositions == null ||
            index < 0 ||
            index >= plantPositions.Length)
            return null;

        return plantPositions[index];
    }

    private void SetPlantScale(int index, GameObject prefab)
    {
        if (currentPlants[index] != null)
        {
            currentPlants[index].transform.localScale =
                prefab.transform.localScale * plantScaleMultiplier;
        }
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
            if (isPlanted[i] && isGrowing[i] &&
                !isFullyGrown[i] && !waterRequested[i])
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

    public void TryPlant()
    {
        if (earthHillPrefab == null ||
            turnipPlantPrefab == null ||
            turnipFruitPrefab == null)
        {
            Debug.LogWarning("A plant prefab is missing!", this);
            return;
        }

        for (int i = 0; i < MaxPlants; i++)
        {
            if (!isPlanted[i] && GetPosition(i) != null)
            {
                isPlanted[i] = true;
                StartCoroutine(GrowTurnip(i));

                Debug.Log("Turnip planted in position " + (i + 1));
                return;
            }
        }

        Debug.Log("All four planting spaces are occupied!");
    }

    public void WaterPlants()
    {
        bool wateredSomething = false;

        for (int i = 0; i < MaxPlants; i++)
        {
            if (isPlanted[i] && isGrowing[i] &&
                !isFullyGrown[i] && !waterRequested[i])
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

    private IEnumerator GrowTurnip(int index)
    {
        Transform position = GetPosition(index);

        if (position == null)
            yield break;

        // PHASE 1: EarthHill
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

        // PHASE 2: Medium Turnip
        currentPlants[index] = Instantiate(
            turnipPlantPrefab,
            position.position,
            position.rotation,
            position
        );

        SetPlantScale(index, turnipPlantPrefab);

        isGrowing[index] = true;
        remainingGrowthTimes[index] = plantGrowthTime;

        while (remainingGrowthTimes[index] > 0f)
        {
            if (waterRequested[index])
            {
                remainingGrowthTimes[index] = Mathf.Max(
                    0f,
                    remainingGrowthTimes[index] - waterGrowthReduction
                );

                waterRequested[index] = false;

                Debug.Log("Turnip " + (index + 1) + " received water!");
            }

            remainingGrowthTimes[index] -= Time.deltaTime;

            yield return null;
        }

        if (currentPlants[index] != null)
            Destroy(currentPlants[index]);

        currentPlants[index] = null;

        // PHASE 3: Fully grown Turnip
        Transform fruitPosition = null;

        if (fruitPositions != null &&
            index < fruitPositions.Length)
        {
            fruitPosition = fruitPositions[index];
        }

        if (fruitPosition == null)
            fruitPosition = position;

        currentPlants[index] = Instantiate(
            turnipFruitPrefab,
            fruitPosition.position,
            fruitPosition.rotation,
            fruitPosition
        );

        SetPlantScale(index, turnipFruitPrefab);

        isFullyGrown[index] = true;
        isGrowing[index] = false;

        Debug.Log("TURNIP " + (index + 1) + " FULLY GROWN!");
    }
}
