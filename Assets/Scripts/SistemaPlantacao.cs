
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
        if (jaPlantado)
            return;

        if (camara == null ||
            sistemaSementes == null ||
            areaPlantacao == null ||
            prefabArvore == null)
            return;

        // Só permite plantar se estiveres com o saco na mão
        if (!sistemaSementes.SacoNaMao)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            TentarPlantar();
        }
    }

    void TentarPlantar()
    {
        Ray raio = new Ray(
            camara.transform.position,
            camara.transform.forward
        );

        RaycastHit hit;

        // Confirma que estás a olhar para este quadrado
        if (areaPlantacao.Raycast(raio, out hit, distanciaInteracao))
        {
            PlantarArvores();
        }
    }

    void PlantarArvores()
    {
        jaPlantado = true;

        // Escolhe aleatoriamente entre 1 e 3 árvores
        int quantidade = Random.Range(1, 4);

        Bounds limites = areaPlantacao.bounds;

        int arvoresCriadas = 0;
        int tentativas = 0;

        while (arvoresCriadas < quantidade && tentativas < 50)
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

            Ray raioChao = new Ray(
                new Vector3(x, limites.max.y + 10f, z),
                Vector3.down
            );

            RaycastHit hit;

            if (areaPlantacao.Raycast(raioChao, out hit, 30f))
            {
                Vector3 posicao = hit.point;

                Quaternion rotacao = Quaternion.Euler(
                    0f,
                    Random.Range(0f, 360f),
                    0f
                );

                Instantiate(prefabArvore, posicao, rotacao);

                arvoresCriadas++;
            }
        }

        Debug.Log("PLANTAÇÃO CONCLUÍDA! Árvores criadas: " + arvoresCriadas);
    }
}
