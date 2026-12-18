
using UnityEngine;
using TMPro;

public class SistemaLixo : MonoBehaviour
{
    [Header("Referências")]
    public Camera camara;
    public Transform pontoDeTransporte;

    [Header("Mensagens")]
    public TextMeshProUGUI promptAgarrar;
    public TextMeshProUGUI promptLargar;
    public TextMeshProUGUI promptDepositar;

    [Header("Configurações")]
    public float distancia = 3f;

    private GameObject lixoAtual;
    private Collider[] colisoresLixo;

    void Start()
    {
        AtualizarPrompts(false, false, false);
    }

    void Update()
    {
        if (camara == null || pontoDeTransporte == null)
            return;

        if (lixoAtual == null)
        {
            bool pertoLixo = VerificarLixoProximo();

            AtualizarPrompts(pertoLixo, false, false);

            if (Input.GetKeyDown(KeyCode.E))
                ApanharLixo();
        }
        else
        {
            bool pertoEcoponto = VerificarEcopontoProximo();

            AtualizarPrompts(false, true, pertoEcoponto);

            if (Input.GetKeyDown(KeyCode.E))
                TentarDepositar();

            if (Input.GetKeyDown(KeyCode.Q))
                LargarLivremente();
        }
    }

    void AtualizarPrompts(bool agarrar, bool largar, bool depositar)
    {
        if (promptAgarrar != null)
            promptAgarrar.gameObject.SetActive(agarrar);

        if (promptLargar != null)
            promptLargar.gameObject.SetActive(largar);

        if (promptDepositar != null)
            promptDepositar.gameObject.SetActive(depositar);
    }

    bool VerificarLixoProximo()
    {
        Ray raio = new Ray(
            camara.transform.position,
            camara.transform.forward
        );

        RaycastHit[] hits = Physics.RaycastAll(raio, distancia);

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.GetComponentInParent<IdentificarLixo>() != null)
                return true;
        }

        return false;
    }

    bool VerificarEcopontoProximo()
    {
        Ray raio = new Ray(
            camara.transform.position,
            camara.transform.forward
        );

        RaycastHit[] hits = Physics.RaycastAll(raio, distancia);

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.GetComponentInParent<Ecoponto>() != null)
                return true;
        }

        return false;
    }

    void ApanharLixo()
    {
        Ray raio = new Ray(
            camara.transform.position,
            camara.transform.forward
        );

        RaycastHit[] hits = Physics.RaycastAll(raio, distancia);

        foreach (RaycastHit hit in hits)
        {
            IdentificarLixo identificacao =
                hit.collider.GetComponentInParent<IdentificarLixo>();

            if (identificacao != null)
            {
                lixoAtual = identificacao.gameObject;

                Debug.Log("Lixo apanhado: " + identificacao.tipo);

                colisoresLixo =
                    lixoAtual.GetComponentsInChildren<Collider>();

                foreach (Collider col in colisoresLixo)
                    col.enabled = false;

                lixoAtual.transform.SetParent(pontoDeTransporte);
                lixoAtual.transform.localPosition = Vector3.zero;
                lixoAtual.transform.localRotation = Quaternion.identity;

                return;
            }
        }
    }

    void TentarDepositar()
    {
        Ray raio = new Ray(
            camara.transform.position,
            camara.transform.forward
        );

        RaycastHit hit;

        if (Physics.Raycast(raio, out hit, distancia))
        {
            Ecoponto ecoponto =
                hit.collider.GetComponentInParent<Ecoponto>();

            if (ecoponto != null)
            {
                bool correto = ecoponto.Depositar(lixoAtual);

                if (correto)
                {
                    if (MissionManager.Instance != null)
                    {
                        MissionManager.Instance.AddProgress(
                            MissionType.Waste
                        );
                    }

                    lixoAtual = null;
                    colisoresLixo = null;
                }
                else
                {
                    LargarLixo();
                }
            }
        }
    }

    void LargarLivremente()
    {
        Debug.Log("LIXO LARGADO LIVREMENTE!");

        Vector3 posicao = pontoDeTransporte.position;

        LargarLixoNaPosicao(posicao);
    }

    void LargarLixo()
    {
        Vector3 posicao =
            camara.transform.position
            - camara.transform.forward * 2f
            + camara.transform.right * 0.8f;

        LargarLixoNaPosicao(posicao);
    }

    void LargarLixoNaPosicao(Vector3 posicao)
    {
        if (lixoAtual == null)
            return;

        RaycastHit[] hits = Physics.RaycastAll(
            posicao + Vector3.up * 10f,
            Vector3.down,
            30f
        );

        bool encontrouChao = false;
        float alturaMaisBaixa = Mathf.Infinity;

        foreach (RaycastHit hit in hits)
        {
            if (hit.transform.root == transform.root)
                continue;

            if (hit.collider.GetComponentInParent<Ecoponto>() != null)
                continue;

            if (hit.point.y < alturaMaisBaixa)
            {
                alturaMaisBaixa = hit.point.y;
                posicao = hit.point;
                encontrouChao = true;
            }
        }

        if (!encontrouChao)
        {
            Debug.LogWarning("Não foi encontrado chão para largar o lixo!");
            return;
        }

        lixoAtual.transform.SetParent(null);
        lixoAtual.transform.position = posicao;

        foreach (Collider col in colisoresLixo)
        {
            if (col != null)
                col.enabled = true;
        }

        Bounds limites = new Bounds(
            lixoAtual.transform.position,
            Vector3.zero
        );

        bool encontrouLimites = false;

        Renderer[] renderizadores =
            lixoAtual.GetComponentsInChildren<Renderer>();

        foreach (Renderer r in renderizadores)
        {
            if (!encontrouLimites)
            {
                limites = r.bounds;
                encontrouLimites = true;
            }
            else
            {
                limites.Encapsulate(r.bounds);
            }
        }

        if (encontrouLimites)
        {
            float correcao =
                posicao.y + 0.05f - limites.min.y;

            lixoAtual.transform.position +=
                Vector3.up * correcao;
        }

        lixoAtual = null;
        colisoresLixo = null;
    }
}
