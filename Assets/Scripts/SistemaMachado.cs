
using UnityEngine;
using TMPro;

public class SistemaMachado : MonoBehaviour
{
    [Header("Referências")]
    public Camera camara;
    public GameObject machado;
    public Transform pontoMachado;
    public TextMeshProUGUI mensagemMachado;

    [Header("Configurações")]
    public float distanciaMachado = 5f;
    public Vector3 escalaNaMao = new Vector3(0.35f, 0.35f, 0.35f);

    private bool machadoNaMao = false;

    void Update()
    {
        if (machado == null || camara == null || pontoMachado == null)
            return;

        if (machadoNaMao)
        {
            if (mensagemMachado != null)
                mensagemMachado.gameObject.SetActive(false);

            return;
        }

        float distancia = Vector3.Distance(
            camara.transform.position,
            machado.transform.position
        );

        bool perto = distancia <= distanciaMachado;

        if (mensagemMachado != null)
            mensagemMachado.gameObject.SetActive(perto);

        if (perto && Input.GetKeyDown(KeyCode.E))
        {
            ApanharMachado();
        }
    }

    void ApanharMachado()
    {
        machadoNaMao = true;

        if (mensagemMachado != null)
            mensagemMachado.gameObject.SetActive(false);

        Debug.Log("MACHADO APANHADO!");

        Collider[] colisores =
            machado.GetComponentsInChildren<Collider>();

        foreach (Collider col in colisores)
        {
            col.enabled = false;
        }

        machado.transform.SetParent(pontoMachado, false);

      // Posição do machado na mão
machado.transform.localPosition =
    new Vector3(-0.25f, -0.45f, 0.6f);

    // Rotação do machado na mão
    machado.transform.localRotation =
    Quaternion.Euler(75f, 25f, 0f);
    
}
}