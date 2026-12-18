
using UnityEngine;
using UnityEngine.InputSystem;

public class SistemaTurbinas : MonoBehaviour
{
    [Header("Referências")]
    public Camera camara;
    public Transform pontoDeTransporte;
    public GameObject turbina;
    public GameObject sitioTurbina;

    [Header("Configurações")]
    public float distancia = 3f;

    private bool aSegurar;
    private bool colocada;
    private bool aOlharParaSitio;

    private Collider[] colisores;
    private Rigidbody[] rigidbodies;

    private void Awake()
    {
        if (camara == null)
            camara = Camera.main;

        if (turbina != null)
        {
            colisores = turbina.GetComponentsInChildren<Collider>(true);
            rigidbodies = turbina.GetComponentsInChildren<Rigidbody>(true);

            turbina.SetActive(false);
        }

        if (sitioTurbina != null)
            sitioTurbina.SetActive(false);

        if (camara == null || turbina == null ||
            sitioTurbina == null || pontoDeTransporte == null)
        {
            Debug.LogError(
                "SistemaTurbinas: faltam referências no Inspector!",
                this
            );

            enabled = false;
        }
    }

    public void ReceberTurbina()
    {
        if (aSegurar || colocada)
            return;

        turbina.SetActive(true);
        sitioTurbina.SetActive(true);

        foreach (Collider col in colisores)
            col.enabled = false;

        foreach (Rigidbody rb in rigidbodies)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        turbina.transform.SetParent(pontoDeTransporte);
        turbina.transform.localPosition = Vector3.zero;
        turbina.transform.localRotation = Quaternion.identity;

        aSegurar = true;

        Debug.Log("Turbina recebida!");
    }

    private void Update()
    {
        aOlharParaSitio = false;

        if (!aSegurar)
            return;

        Ray raio = new Ray(
            camara.transform.position,
            camara.transform.forward
        );

        if (!Physics.Raycast(
            raio,
            out RaycastHit hit,
            distancia,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Collide))
            return;

        if (!hit.collider.transform.IsChildOf(sitioTurbina.transform))
            return;

        aOlharParaSitio = true;

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            ColocarTurbina();
        }
    }

    private void ColocarTurbina()
    {
        Vector3 posicaoFinal = sitioTurbina.transform.position;
        Quaternion rotacaoFinal = sitioTurbina.transform.rotation;

        turbina.transform.SetParent(null);

        turbina.transform.SetPositionAndRotation(
            posicaoFinal,
            rotacaoFinal
        );

        foreach (Rigidbody rb in rigidbodies)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        foreach (Collider col in colisores)
            col.enabled = true;

        sitioTurbina.SetActive(false);

        aSegurar = false;
        colocada = true;
        aOlharParaSitio = false;

        Debug.Log("Turbina colocada!");
        
        // Não adiciona progresso às missões.
    }

    private void OnGUI()
    {
        if (!aOlharParaSitio)
            return;

        GUIStyle estilo = new GUIStyle();
        estilo.fontSize = 20;
        estilo.fontStyle = FontStyle.Bold;
        estilo.normal.textColor = Color.white;
        estilo.alignment = TextAnchor.MiddleCenter;

        GUI.Label(
            new Rect(0, Screen.height * 0.65f,
            Screen.width, 40),
            "Press E to Place Wind Turbine",
            estilo
        );
    }
}
