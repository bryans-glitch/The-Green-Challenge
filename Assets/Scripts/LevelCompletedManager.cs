using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelCompleteManager : MonoBehaviour
{
    [Header("Referências da UI")]
    [SerializeField] private GameObject levelCompletePopup;

    [Header("Configuração")]
    [SerializeField] private string nextSceneName = "Level2";

    private bool levelAlreadyCompleted = false;

    private void Start()
    {
        // Garante que o popup começa escondido e o jogo a correr normalmente
        if (levelCompletePopup != null)
        {
            levelCompletePopup.SetActive(false);
        }
        Time.timeScale = 1f;
    }

    // Chamado quando o jogador termina todas as missões
    public void ShowLevelComplete()
    {
        // Evita que o popup seja mostrado mais do que uma vez
        if (levelAlreadyCompleted) return;
        levelAlreadyCompleted = true;

        if (levelCompletePopup != null)
        {
            levelCompletePopup.SetActive(true);
        }

        // Pausa o jogo
        Time.timeScale = 0f;
    }

    // Chamado pelo botão NEXT LEVEL
    public void GoToNextLevel()
    {
        // Retoma o tempo ANTES de mudar de cena (senão o Nível 2 começava parado)
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextSceneName);
    }
}
