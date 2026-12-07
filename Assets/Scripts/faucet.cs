using UnityEngine;

public class faucet : MonoBehaviour
{
    public ParticleSystem water;
    private bool ligada = true;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (ligada)
            {
                water.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                ligada = false;

                Debug.Log("Water turned off!");
            }
        }
    }
}