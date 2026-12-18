
using UnityEngine;
using TMPro;

public class SistemaSementes : MonoBehaviour
{
    [Header("Referências")]
    public Camera camara;
    public GameObject sacoSementes;
    public Transform pontoSementes;

    [Header("Configurações")]
    public float distancia = 5f;
    public float distanciaRegresso = 2f;

    [Header("Mensagens")]
    public TextMeshProUGUI promptApanharSaco;
    public TextMeshProUGUI promptLargarSaco;
    public TextMeshProUGUI promptPlantar;

    private bool sacoNaMao = false;

    public bool SacoNaMao => sacoNaMao;

    public static bool SacoNaMaoGlobal { get; private set; }

    public static int FrameApanhouSaco { get; private set; } = -1;

    private Vector3 posicaoOriginal;
    private Quaternion rotacaoOriginal;
    private Transform paiOriginal;

    void Start()
    {
        SacoNaMaoGlobal = false;
        FrameApanhouSaco = -1;

        AtualizarMensagens(false, false, false);

        if (sacoSementes != null)
        {
            posicaoOriginal = sacoSementes.transform.position;
            rotacaoOriginal = sacoSementes.transform.rotation;
            paiOriginal = sacoSementes.transform.parent;
        }
    }

    void Update()
    {
        if (sacoSementes == null ||
            camara == null ||
            pontoSementes == null)
            return;

        if (!sacoNaMao)
        {
            Ray raio = new Ray(
                camara.transform.position,
                camara.transform.forward
            );

            RaycastHit hit;

            bool perto = false;

            if (Physics.Raycast(raio, out hit, distancia))
            {
                if (hit.collider.transform == sacoSementes.transform ||
                    hit.collider.transform.IsChildOf(sacoSementes.transform))
                {
                    perto = true;
                }
            }

            AtualizarMensagens(perto, false, false);

            if (perto && Input.GetKeyDown(KeyCode.E))
                ApanharSaco();
        }
        else
        {
            if (promptApanharSaco != null)
                promptApanharSaco.gameObject.SetActive(false);

            if (promptLargarSaco != null)
                promptLargarSaco.gameObject.SetActive(true);

            if (promptPlantar != null)
                promptPlantar.gameObject.SetActive(true);

            if (Input.GetKeyDown(KeyCode.Q))
                LargarSaco();
        }
    }

    void AtualizarMensagens(bool apanhar, bool largar, bool plantar)
    {
        if (promptApanharSaco != null)
            promptApanharSaco.gameObject.SetActive(apanhar);

        if (promptLargarSaco != null)
            promptLargarSaco.gameObject.SetActive(largar);

        if (promptPlantar != null)
            promptPlantar.gameObject.SetActive(plantar);
    }

    void ApanharSaco()
    {
        Ray raio = new Ray(
            camara.transform.position,
            camara.transform.forward
        );

        RaycastHit hit;

        if (Physics.Raycast(raio, out hit, distancia))
        {
            if (hit.collider.transform == sacoSementes.transform ||
                hit.collider.transform.IsChildOf(sacoSementes.transform))
            {
                sacoNaMao = true;
                SacoNaMaoGlobal = true;

                FrameApanhouSaco = Time.frameCount;

                Collider[] colisores =
                    sacoSementes.GetComponentsInChildren<Collider>();

                foreach (Collider col in colisores)
                    col.enabled = false;

                sacoSementes.transform.SetParent(pontoSementes, false);

                sacoSementes.transform.localScale = Vector3.one;

                sacoSementes.transform.localPosition =
                    new Vector3(0.45f, -0.45f, 1.5f);

                sacoSementes.transform.localRotation =
                    Quaternion.Euler(0f, 0f, 15f);

                Debug.Log("SACO DE SEMENTES APANHADO!");
                Debug.Log("ESTADO DO SACO: " + SacoNaMaoGlobal);
            }
        }
    }

    void LargarSaco()
    {
        Vector3 posicaoLargar =
            camara.transform.position
            + camara.transform.forward * 0.8f
            + camara.transform.right * 0.7f;

        RaycastHit[] hits = Physics.RaycastAll(
            posicaoLargar + Vector3.up * 10f,
            Vector3.down,
            30f
        );

        bool encontrouChao = false;
        float alturaMaisBaixa = Mathf.Infinity;

        foreach (RaycastHit hit in hits)
        {
            if (hit.transform.root == transform.root)
                continue;

            if (hit.collider.transform == sacoSementes.transform ||
                hit.collider.transform.IsChildOf(sacoSementes.transform))
                continue;

            if (hit.collider.GetComponentInParent<Ecoponto>() != null)
                continue;

            if (hit.point.y < alturaMaisBaixa)
            {
                alturaMaisBaixa = hit.point.y;
                posicaoLargar = hit.point;
                encontrouChao = true;
            }
        }

        if (!encontrouChao)
        {
            Debug.LogWarning("Não foi encontrado chão para largar o saco!");
            return;
        }

        sacoSementes.transform.SetParent(null);
        sacoSementes.transform.rotation = rotacaoOriginal;
        sacoSementes.transform.position = posicaoLargar;

        float distanciaOriginal = Vector3.Distance(
            posicaoLargar,
            posicaoOriginal
        );

        if (distanciaOriginal <= distanciaRegresso)
        {
            sacoSementes.transform.SetParent(paiOriginal);
            sacoSementes.transform.position = posicaoOriginal;
            sacoSementes.transform.rotation = rotacaoOriginal;

            Debug.Log("SACO DEVOLVIDO AO LOCAL ORIGINAL!");
        }
        else
        {
            Renderer[] renderizadores =
                sacoSementes.GetComponentsInChildren<Renderer>();

            if (renderizadores.Length > 0)
            {
                Bounds limites = renderizadores[0].bounds;

                foreach (Renderer r in renderizadores)
                    limites.Encapsulate(r.bounds);

                float correcao =
                    posicaoLargar.y + 0.02f - limites.min.y;

                sacoSementes.transform.position +=
                    Vector3.up * correcao;
            }

            Debug.Log("SACO LARGADO NO CHÃO!");
        }

        Collider[] colisores =
            sacoSementes.GetComponentsInChildren<Collider>();

        foreach (Collider col in colisores)
            col.enabled = true;

        sacoNaMao = false;
        SacoNaMaoGlobal = false;

        AtualizarMensagens(false, false, false);

        Debug.Log("ESTADO DO SACO: " + SacoNaMaoGlobal);
    }
}
