using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private int solarPanels = 0;

    public int SolarPanels
    {
        get { return solarPanels; }
    }

    public void AddSolarPanels(int amount)
    {
        solarPanels += amount;
        Debug.Log("Painéis solares: " + solarPanels);
    }

    public bool UseSolarPanel()
    {
        if (solarPanels <= 0)
        {
            return false;
        }

        solarPanels--;
        Debug.Log("Painéis solares restantes: " + solarPanels);
        return true;
    }
}