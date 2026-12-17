
using UnityEngine;

public class SistemaLimpeza : MonoBehaviour
{
    [Header("Configurações")]
    public float distanciaInteracao = 3f;

    [Header("Referências")]
    public Camera camara;

    private bool limpo = false;

    void Update()
    {
        if (limpo || camara == null)
            return;

        float distancia = Vector3.Distance(
            camara.transform.position,
            transform.position
        );

        if (distancia <= distanciaInteracao &&
            Input.GetKeyDown(KeyCode.E))
        {
            LimparTerreno();
        }
    }

    void LimparTerreno()
    {
        limpo = true;

        // Destrói apenas os objetos dentro deste terreno
        foreach (Transform objeto in transform)
        {
            Destroy(objeto.gameObject);
        }

        Debug.Log("TERRENO LIMPO!");
    }
}

