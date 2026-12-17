using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelCompleteManager : MonoBehaviour
{
    [Header("Referências da UI")]
    [SerializeField] private GameObject levelCompletePopup;

    [Header("Configuração")]
    [SerializeField] private string nextSceneName = "nivel2";

    private bool levelAlreadyCompleted = false;
    private MissionManager missionManager;

    private void Start()
    {
        // O popup começa escondido e o jogo a correr normalmente
        if (levelCompletePopup != null)
        {
            levelCompletePopup.SetActive(false);
        }
        else
        {
            Debug.LogError("LevelCompleteManager: o campo Level Complete Popup não está ligado no Inspector.", this);
        }

        Time.timeScale = 1f;

        // Fica à escuta do evento do gestor de missões do Nível 1
        missionManager = MissionManager.Instance;

        if (missionManager != null)
        {
            missionManager.OnAllMissionsCompleted += ShowLevelComplete;
            Debug.Log("LevelCompleteManager: ligado ao MissionManager.");
        }
        else
        {
            Debug.LogError("LevelCompleteManager: não encontrei o MissionManager na cena.", this);
        }
    }

    private void OnDestroy()
    {
        // Deixa de ouvir o evento quando este objeto é destruído
        if (missionManager != null)
        {
            missionManager.OnAllMissionsCompleted -= ShowLevelComplete;
        }
    }

    // Chamado automaticamente quando a última missão do Nível 1 é concluída
    public void ShowLevelComplete()
    {
        // Garante que o popup só aparece uma vez
        if (levelAlreadyCompleted) return;
        levelAlreadyCompleted = true;

        Debug.Log("LevelCompleteManager: missões concluídas, a mostrar o popup.");

        if (levelCompletePopup != null)
        {
            levelCompletePopup.SetActive(true);
        }

        // Liberta o rato para o jogador conseguir clicar no botão
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Pausa o jogo
        Time.timeScale = 0f;
    }

    // Chamado pelo botão NEXT LEVEL
    public void GoToNextLevel()
    {
        if (!Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            Debug.LogError("LevelCompleteManager: a cena '" + nextSceneName + "' não existe no Build Profiles/Build Settings ou o nome está errado.", this);
            return;
        }

        // Retoma o tempo ANTES de mudar de cena
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextSceneName);
    }
}