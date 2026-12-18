
using UnityEngine;
using UnityEngine.InputSystem;

public class SistemaPaineis : MonoBehaviour
{
    [Header("Referências")]
    public Camera camara;
    public Transform pontoDeTransporte;
    public GameObject painelSolar;
    public GameObject sitioPainel;

    [Header("Configurações")]
    public float distancia = 3f;

    private bool aSegurar;
    private bool colocado;
    private bool aOlharParaSitio;

    private Collider[] colisores;

    public bool PainelColocado
    {
        get { return colocado; }
    }

    private void Awake()
    {
        if (camara == null)
            camara = Camera.main;

        if (painelSolar != null)
        {
            colisores = painelSolar.GetComponentsInChildren<Collider>(true);
            painelSolar.SetActive(false);
        }

        if (sitioPainel != null)
            sitioPainel.SetActive(false);

        if (painelSolar == null ||
            sitioPainel == null ||
            pontoDeTransporte == null ||
            camara == null)
        {
            Debug.LogError(
                "Faltam referências no SistemaPaineis!",
                this
            );

            enabled = false;
        }
    }

    [ContextMenu("Receber painel (teste)")]
    public void ReceberPainel()
    {
        if (colisores == null || colocado || aSegurar)
            return;

        painelSolar.SetActive(true);
        sitioPainel.SetActive(true);

        foreach (Collider col in colisores)
            col.enabled = false;

        painelSolar.transform.SetParent(pontoDeTransporte);
        painelSolar.transform.localPosition = Vector3.zero;
        painelSolar.transform.localRotation = Quaternion.identity;

        aSegurar = true;

        Debug.Log("Painel solar recebido!");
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

        bool acertou = Physics.Raycast(
            raio,
            out RaycastHit hit,
            distancia,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Collide
        );

        if (!acertou)
            return;

        if (!hit.collider.transform.IsChildOf(sitioPainel.transform))
            return;

        aOlharParaSitio = true;

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            ColocarPainel();
        }
    }

    private void ColocarPainel()
    {
        painelSolar.transform.SetParent(null);

        painelSolar.transform.SetPositionAndRotation(
            sitioPainel.transform.position,
            sitioPainel.transform.rotation
        );

        foreach (Collider col in colisores)
            col.enabled = true;

        sitioPainel.SetActive(false);

        aSegurar = false;
        colocado = true;
        aOlharParaSitio = false;

        Debug.Log("Painel solar colocado!");

        // Conta apenas o painel solar.
        if (MissionManager2.Instance != null)
        {
            MissionManager2.Instance.AddProgress(
                MissionType2.SolarPanel
            );
        }
        else
        {
            Debug.LogWarning(
                "Não existe MissionManager2 na cena!",
                this
            );
        }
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
            "Press E to Place Solar Panel",
            estilo
        );
    }
}
