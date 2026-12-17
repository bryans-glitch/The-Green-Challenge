using UnityEngine;

public class SistemaLixo : MonoBehaviour
{
    [Header("Referências")]
    public Camera camara;
    public Transform pontoDeTransporte;

    [Header("Configurações")]
    public float distancia = 10f;

    private GameObject lixoAtual;
    private Collider[] colisoresLixo;

    void Update()
    {
        // APANHAR OU DEPOSITAR COM E
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (lixoAtual == null)
            {
                ApanharLixo();
            }
            else
            {
                TentarDepositar();
            }
        }

        // LARGAR LIVREMENTE COM Q
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (lixoAtual != null)
            {
                LargarLivremente();
            }
        }
    }

    // APANHAR LIXO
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
                {
                    col.enabled = false;
                }

                lixoAtual.transform.SetParent(pontoDeTransporte);

                lixoAtual.transform.localPosition = Vector3.zero;
                lixoAtual.transform.localRotation = Quaternion.identity;

                return;
            }
        }
    }

    // TENTAR DEPOSITAR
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
                    Debug.Log("DEPOSITO CORRETO!");

                    // Avisa o gestor de missões (conta +1 em "Separate waste")
                    if (MissionManager.Instance != null)
                    {
                        MissionManager.Instance.AddProgress(MissionType.Waste);
                    }

                    lixoAtual = null;
                    colisoresLixo = null;
                }
                else
                {
                    Debug.Log("DEPOSITO ERRADO!");

                    LargarLixo();
                }
            }
        }
    }

    // LARGAR LIXO ATRÁS E AO LADO DO JOGADOR
    void LargarLixo()
    {
        Vector3 posicao =
            camara.transform.position
            - camara.transform.forward * 2.0f
            + camara.transform.right * 0.8f;

        LargarLixoNaPosicao(posicao);
    }

    // LARGAR LIVREMENTE NO LOCAL ONDE ESTÁ A SER SEGURADO
    void LargarLivremente()
    {
        Debug.Log("LIXO LARGADO LIVREMENTE!");

        Vector3 posicao = pontoDeTransporte.position;

        LargarLixoNaPosicao(posicao);
    }

    // MÉTODO COMUM PARA LARGAR O LIXO NO CHÃO
    void LargarLixoNaPosicao(Vector3 posicao)
    {
        if (lixoAtual == null)
            return;

        // Procura o chão por baixo da posição escolhida
        RaycastHit[] hits = Physics.RaycastAll(
            posicao + Vector3.up * 10f,
            Vector3.down,
            30f
        );

        bool encontrouChao = false;
        float alturaMaisBaixa = Mathf.Infinity;

        foreach (RaycastHit hit in hits)
        {
            // Ignora o jogador
            if (hit.transform.root == transform.root)
                continue;

            // Ignora os ecopontos
            if (hit.collider.GetComponentInParent<Ecoponto>() != null)
                continue;

            // Escolhe a superfície mais baixa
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

        // Retira o lixo do ponto de transporte
        lixoAtual.transform.SetParent(null);

        lixoAtual.transform.position = posicao;

        // Reativa os colisores
        foreach (Collider col in colisoresLixo)
        {
            if (col != null)
            {
                col.enabled = true;
            }
        }

        // Corrige a altura para o objeto não ficar enterrado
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

        Debug.Log("POSICAO FINAL DO LIXO: " + lixoAtual.transform.position);

        // Limpa as referências
        lixoAtual = null;
        colisoresLixo = null;
    }
}