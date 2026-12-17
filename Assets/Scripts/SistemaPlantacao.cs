
using UnityEngine;
using System.Collections;

public class SistemaPlantacao : MonoBehaviour
{
    [Header("Referências")]
    public Camera camara;
    public SistemaSementes sistemaSementes;
    public Collider areaPlantacao;
    public GameObject prefabArvore;
    public GameObject prefabArvoreGrande;

    [Header("Configurações")]
    public float distanciaInteracao = 8f;
    public float margem = 0.7f;
    public float tempoCrescimento = 15f;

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
            prefabArvore == null ||
            prefabArvoreGrande == null)
        {
            Debug.LogError("FALTAM REFERÊNCIAS NO SISTEMA DE PLANTAÇÃO!");
            return;
        }

        if (!SistemaSementes.SacoNaMaoGlobal)
        {
            Debug.Log("O sistema não deteta o saco na mão.");
            return;
        }

        if (Time.frameCount == SistemaSementes.FrameApanhouSaco)
        {
            Debug.Log("Saco acabado de apanhar. Ainda não é possível plantar.");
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

        float distancia = Vector2.Distance(
            posJogador,
            posTerreno
        );

        Debug.Log("Distância ao terreno: " + distancia);

        if (distancia <= distanciaInteracao)
        {
            PlantarArvore();
        }
        else
        {
            Debug.Log("Estás demasiado longe do terreno.");
        }
    }

    void PlantarArvore()
    {
        Bounds limites = areaPlantacao.bounds;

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

            GameObject novaPlanta = Instantiate(
                prefabArvore,
                hit.point,
                rotacao
            );

            jaPlantado = true;

            Debug.Log("PLANTAÇÃO CONCLUÍDA! UMA PLANTA CRIADA.");

            StartCoroutine(
                CrescerArvore(novaPlanta, hit.point, rotacao)
            );
        }
        else
        {
            Debug.LogWarning("Não foi possível encontrar o terreno para plantar.");
        }
    }

    IEnumerator CrescerArvore(
        GameObject planta,
        Vector3 posicao,
        Quaternion rotacao
    )
    {
        Debug.Log("A PLANTA VAI CRESCER EM " + tempoCrescimento + " SEGUNDOS!");

        yield return new WaitForSeconds(tempoCrescimento);

        if (planta != null)
        {
            Destroy(planta);

            Instantiate(
                prefabArvoreGrande,
                posicao,
                rotacao
            );

            Debug.Log("A ÁRVORE CRESCEU!");
        }
    }
}
