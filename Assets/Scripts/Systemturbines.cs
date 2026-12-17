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

    private void Awake()
    {
        if (camara == null)
        {
            camara = Camera.main;
        }

        // Esconde SEMPRE o que existir, mesmo que falte alguma referência
        if (turbina != null)
        {
            colisores = turbina.GetComponentsInChildren<Collider>(true);
            turbina.SetActive(false);
        }

        if (sitioTurbina != null)
        {
            sitioTurbina.SetActive(false);
        }

        if (turbina == null || sitioTurbina == null || pontoDeTransporte == null)
        {
            Debug.LogError("Faltam referências no SistemaTurbinas! Preenche todos os campos no Inspector.", this);
            enabled = false;
        }
    }

    // Chamado pela caixa de ferramentas depois de o painel ser colocado
    [ContextMenu("Receber turbina (teste)")]
    public void ReceberTurbina()
    {
        if (colisores == null || turbina == null || sitioTurbina == null || pontoDeTransporte == null)
        {
            Debug.LogError("SistemaTurbinas: não é possível receber a turbina, faltam referências.", this);
            return;
        }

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

        // Avisa o painel de missões: +1 em Panels/Turbines
        if (MissionManager2.Instance != null)
        {
            MissionManager2.Instance.AddProgress(MissionType2.PanelsTurbines);
        }
        else
        {
            Debug.LogWarning("SistemaTurbinas: não há MissionManager2 na cena, a missão não foi contada.", this);
        }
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