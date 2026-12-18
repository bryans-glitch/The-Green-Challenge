
using UnityEngine;
using UnityEngine.InputSystem;

public class CaixaFerramentas : MonoBehaviour
{
    [Header("Referências")]
    public Camera camara;
    public SistemaPaineis sistemaPaineis;

    [Header("Configurações")]
    public float distancia = 3f;

    private bool aberta;
    private bool aOlharParaCaixa;

    private void Start()
    {
        if (camara == null)
            camara = Camera.main;

        if (camara == null || sistemaPaineis == null)
        {
            Debug.LogError(
                "Faltam referências na CaixaFerramentas!",
                this
            );

            enabled = false;
        }
    }

    private void Update()
    {
        aOlharParaCaixa = false;

        if (aberta)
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

        if (!hit.collider.transform.IsChildOf(transform))
            return;

        aOlharParaCaixa = true;

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            AbrirCaixa();
        }
    }

    private void AbrirCaixa()
    {
        aberta = true;
        aOlharParaCaixa = false;

        sistemaPaineis.ReceberPainel();

        Debug.Log("Caixa de ferramentas aberta!");
    }

    private void OnGUI()
    {
        if (!aOlharParaCaixa)
            return;

        GUIStyle estilo = new GUIStyle();
        estilo.fontSize = 20;
        estilo.fontStyle = FontStyle.Bold;
        estilo.normal.textColor = Color.white;
        estilo.alignment = TextAnchor.MiddleCenter;

        GUI.Label(
            new Rect(
                0,
                Screen.height * 0.65f,
                Screen.width,
                40
            ),
            "Press E to build a Solar Panel",
            estilo
        );
    }
}
