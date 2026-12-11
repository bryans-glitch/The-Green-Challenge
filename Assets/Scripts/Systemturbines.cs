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

    private void Start()
    {
        if (camara == null)
        {
            camara = Camera.main;
        }

        if (turbina == null || sitioTurbina == null || pontoDeTransporte == null)
        {
            Debug.LogError("Faltam referências no SistemaTurbinas!", this);
            enabled = false;
            return;
        }

        colisores = turbina.GetComponentsInChildren<Collider>(true);

        // A turbina e o sítio só aparecem quando o jogador recebe a turbina
        turbina.SetActive(false);
        sitioTurbina.SetActive(false);
    }

    // Chamar esta função quando o jogador recebe a turbina
    [ContextMenu("Receber turbina (teste)")]
    public void ReceberTurbina()
    {
        if (aSegurar || colocada)
        {
            return;
        }

        turbina.SetActive(true);
        sitioTurbina.SetActive(true);

        foreach (Collider col in colisores)
        {
            col.enabled = false;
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
        {
            return;
        }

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
        {
            return;
        }

        if (!hit.collider.transform.IsChildOf(sitioTurbina.transform))
        {
            return;
        }

        aOlharParaSitio = true;

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            ColocarTurbina();
        }
    }

    private void ColocarTurbina()
    {
        turbina.transform.SetParent(null);
        turbina.transform.position = sitioTurbina.transform.position;
        turbina.transform.rotation = sitioTurbina.transform.rotation;

        foreach (Collider col in colisores)
        {
            col.enabled = true;
        }

        // Esconde o realce
        sitioTurbina.SetActive(false);

        aSegurar = false;
        colocada = true;
        aOlharParaSitio = false;

        Debug.Log("Turbina colocada!");
    }

    private void OnGUI()
    {
        if (!aOlharParaSitio)
        {
            return;
        }

        GUIStyle estilo = new GUIStyle();
        estilo.fontSize = 20;
        estilo.fontStyle = FontStyle.Bold;
        estilo.normal.textColor = Color.white;
        estilo.alignment = TextAnchor.MiddleCenter;

        GUI.Label(
            new Rect(0, Screen.height * 0.65f, Screen.width, 40),
            "Press E to Place Wind Turbine",
            estilo
        );
    }
}