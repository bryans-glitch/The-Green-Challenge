using UnityEngine;

public class faucetkitchen : MonoBehaviour
{
    public ParticleSystem waterkitchen;
    private bool ligada = true;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (ligada)
            {
                waterkitchen.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                ligada = false;

                Debug.Log("Water turned off!");
            }
        }
    }
}