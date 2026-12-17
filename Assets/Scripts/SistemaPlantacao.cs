
using UnityEngine;

public class SistemaPlantacao : MonoBehaviour
{
    [Header("Referências")]
    public Camera camara;
    public SistemaSementes sistemaSementes;
    public Collider areaPlantacao;
    public GameObject prefabArvore;

    [Header("Configurações")]
    public float distanciaInteracao = 8f;
    public float margem = 0.7f;

    private bool jaPlantado = false;

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.E))
            return;

        Debug.Log("SISTEMA DE PLANTAÇÃO: tecla E detetada!");

        if (jaPlantado)
        {
            Debug.Log("Este terreno já foi plantado.");
            return;
        }

        if (camara == null ||
            sistemaSementes == null ||
            areaPlantacao == null ||
            prefabArvore == null)
        {
            Debug.LogError("FALTAM REFERÊNCIAS NO SISTEMA DE PLANTAÇÃO!");
            return;
        }

        if (!sistemaSementes.SacoNaMao)
        {
            Debug.Log("O sistema não deteta o saco na mão.");
            return;
        }

        Vector3 pontoProximo = areaPlantacao.bounds.ClosestPoint(
            camara.transform.position
        );

        Vector2 posJogador = new Vector2(
            camara.transform.position.x,
            camara.transform.position.z
        );

        Vector2 posTerreno = new Vector2(
            pontoProximo.x,
            pontoProximo.z
        );

        float distancia = Vector2.Distance(posJogador, posTerreno);

        Debug.Log("Distância ao terreno: " + distancia);

        if (distancia <= distanciaInteracao)
        {
            PlantarArvores();
        }
        else
        {
            Debug.Log("Estás demasiado longe do terreno.");
        }
    }

    void PlantarArvores()
    {
        Bounds limites = areaPlantacao.bounds;

        int quantidade = Random.Range(1, 4);
        int arvoresCriadas = 0;
        int tentativas = 0;

        while (arvoresCriadas < quantidade && tentativas < 100)
        {
            tentativas++;

            float x = Random.Range(
                limites.min.x + margem,
                limites.max.x - margem
            );

            float z = Random.Range(
                limites.min.z + margem,
                limites.max.z - margem
            );

            Ray raio = new Ray(
                new Vector3(x, limites.max.y + 10f, z),
                Vector3.down
            );

            RaycastHit hit;

            if (areaPlantacao.Raycast(raio, out hit, 30f))
            {
                Quaternion rotacao = Quaternion.Euler(
                    0f,
                    Random.Range(0f, 360f),
                    0f
                );

                Instantiate(prefabArvore, hit.point, rotacao);

                arvoresCriadas++;
            }
        }

        Debug.Log("ÁRVORES CRIADAS: " + arvoresCriadas);

        if (arvoresCriadas > 0)
        {
            jaPlantado = true;
            Debug.Log("PLANTAÇÃO CONCLUÍDA!");
        }
        else
        {
            Debug.LogWarning("Não foi possível plantar neste terreno.");
        }
    }
}
