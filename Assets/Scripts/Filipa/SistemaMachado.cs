
using UnityEngine;
using TMPro;

public class SistemaMachado : MonoBehaviour
{
    [Header("Referências")]
    public Camera camara;
    public GameObject machado;
    public Transform pontoMachado;
    public TextMeshProUGUI mensagemMachado;

    [Header("Mensagens")]
    public TextMeshProUGUI promptApanharMachado;
    public TextMeshProUGUI promptLargarMachado;
    public TextMeshProUGUI promptCortar;

    [Header("Configurações")]
    public float distanciaMachado = 5f;
    public float distanciaRegresso = 2f;

    private bool machadoNaMao = false;

    private Vector3 posicaoOriginal;
    private Quaternion rotacaoOriginal;
    private Vector3 escalaOriginal;
    private Transform paiOriginal;

    void Start()
    {
        if (machado != null)
        {
            posicaoOriginal = machado.transform.position;
            rotacaoOriginal = machado.transform.rotation;
            escalaOriginal = machado.transform.localScale;
            paiOriginal = machado.transform.parent;
        }

        AtualizarMensagens(false, false, false);
    }

    void Update()
    {
        if (machado == null ||
            camara == null ||
            pontoMachado == null)
            return;

        if (!machadoNaMao)
        {
            float distancia = Vector3.Distance(
                camara.transform.position,
                machado.transform.position
            );

            bool perto = distancia <= distanciaMachado;

            if (mensagemMachado != null)
                mensagemMachado.gameObject.SetActive(false);

            AtualizarMensagens(perto, false, false);

            if (perto && Input.GetKeyDown(KeyCode.E))
            {
                ApanharMachado();
            }
        }
        else
        {
            AtualizarMensagens(false, true, true);

            if (Input.GetKeyDown(KeyCode.Q))
            {
                LargarMachado();
            }
        }
    }

    void AtualizarMensagens(bool apanhar, bool largar, bool cortar)
    {
        if (promptApanharMachado != null)
            promptApanharMachado.gameObject.SetActive(apanhar);

        if (promptLargarMachado != null)
            promptLargarMachado.gameObject.SetActive(largar);

        if (promptCortar != null)
            promptCortar.gameObject.SetActive(cortar);
    }

    void ApanharMachado()
    {
        machadoNaMao = true;

        if (mensagemMachado != null)
            mensagemMachado.gameObject.SetActive(false);

        AtualizarMensagens(false, true, true);

        Debug.Log("MACHADO APANHADO!");

        Collider[] colisores =
            machado.GetComponentsInChildren<Collider>();

        foreach (Collider col in colisores)
        {
            col.enabled = false;
        }

        machado.transform.SetParent(pontoMachado, false);

        machado.transform.localPosition =
            new Vector3(0.25f, -0.45f, 0.6f);

        machado.transform.localRotation =
            Quaternion.Euler(0f, 75f, -75f);
    }

    void LargarMachado()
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
        float distanciaMaisProxima = Mathf.Infinity;
        RaycastHit melhorHit = new RaycastHit();

        foreach (RaycastHit hit in hits)
        {
            if (hit.transform.root == transform.root)
                continue;

            if (hit.transform == machado.transform ||
                hit.transform.IsChildOf(machado.transform))
                continue;

            if (hit.collider.GetComponentInParent<Ecoponto>() != null)
                continue;

            if (hit.distance < distanciaMaisProxima)
            {
                distanciaMaisProxima = hit.distance;
                melhorHit = hit;
                encontrouChao = true;
            }
        }

        if (!encontrouChao)
        {
            Debug.LogWarning("Não foi encontrado chão para largar o machado!");
            return;
        }

        posicaoLargar = melhorHit.point;

        machado.transform.SetParent(null);
        machado.transform.position = posicaoLargar;
        machado.transform.localScale = escalaOriginal;

        float distanciaOriginal = Vector3.Distance(
            posicaoLargar,
            posicaoOriginal
        );

        if (distanciaOriginal <= distanciaRegresso)
        {
            machado.transform.SetParent(paiOriginal);
            machado.transform.position = posicaoOriginal;
            machado.transform.rotation = rotacaoOriginal;

            Debug.Log("MACHADO DEVOLVIDO AO LOCAL ORIGINAL!");
        }
        else
        {
            machado.transform.rotation = Quaternion.Euler(
                0f,
                rotacaoOriginal.eulerAngles.y,
                90f
            );

            Renderer[] renderizadores =
                machado.GetComponentsInChildren<Renderer>();

            if (renderizadores.Length > 0)
            {
                Bounds limites = renderizadores[0].bounds;

                foreach (Renderer r in renderizadores)
                    limites.Encapsulate(r.bounds);

                float correcao =
                    posicaoLargar.y + 0.02f - limites.min.y;

                machado.transform.position +=
                    Vector3.up * correcao;
            }

            Debug.Log("MACHADO LARGADO NO CHÃO!");
        }

        Collider[] colisores =
            machado.GetComponentsInChildren<Collider>();

        foreach (Collider col in colisores)
        {
            col.enabled = true;
        }

        machadoNaMao = false;

        AtualizarMensagens(false, false, false);
    }
}
