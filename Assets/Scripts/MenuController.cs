using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    [Header("Menu Principal (objetos a esconder)")]
    [SerializeField] private GameObject[] mainMenuObjects;

    [Header("Paineis")]
    [SerializeField] private GameObject storyPanel;
    [SerializeField] private GameObject howToPlayPanel;

    [Header("Cena do Nivel 1")]
    [SerializeField] private string firstLevelSceneName = "Actual level 1.1";

    private void Start()
    {
        Debug.Log("MenuController Start a correr");

        // Ao arrancar: menu principal visivel, paineis escondidos
        ShowMainMenu();
    }

    private void SetMainMenuActive(bool active)
    {
        foreach (GameObject obj in mainMenuObjects)
        {
            if (obj != null)
            {
                obj.SetActive(active);
            }
        }
    }

    public void ShowMainMenu()
    {
        SetMainMenuActive(true);
        storyPanel.SetActive(false);
        howToPlayPanel.SetActive(false);
    }

    // Botao PLAY
    public void OnPlayClicked()
    {
        Debug.Log("Play clicked!");

        SetMainMenuActive(false);
        storyPanel.SetActive(true);
        howToPlayPanel.SetActive(false);

        Debug.Log("Story panel ativo: " + storyPanel.activeSelf);
    }

    // Botao HOW TO PLAY
    public void OnHowToPlayClicked()
    {
        Debug.Log("How to Play clicked!");

        SetMainMenuActive(false);
        howToPlayPanel.SetActive(true);
        storyPanel.SetActive(false);

        Debug.Log("HowToPlay panel ativo: " + howToPlayPanel.activeSelf);
    }

    // Botao BACK TO MENU
    public void OnBackToMenuClicked()
    {
        Debug.Log("Back to Menu clicked!");
        ShowMainMenu();
    }

    // Botao START MISSION
    public void OnStartMissionClicked()
    {
        Debug.Log("Start Mission clicked!");

        storyPanel.SetActive(false);
        SceneManager.LoadScene(firstLevelSceneName);
    }

    // Botao QUIT
    public void OnQuitClicked()
    {
        Debug.Log("Quit clicked!");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}