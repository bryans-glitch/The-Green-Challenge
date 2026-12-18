
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum MissionType2
{
    SolarPanel,
    Garden,
    Tree
}

public class MissionManager2 : MonoBehaviour
{
    public static MissionManager2 Instance { get; private set; }

    [Header("Objetivos")]
    [SerializeField] private int solarPanelGoal = 1;
    [SerializeField] private int gardenGoal = 4;
    [SerializeField] private int treeGoal = 1;

    [Header("Textos (TextMeshPro)")]
    [SerializeField] private TMP_Text solarPanelText;
    [SerializeField] private TMP_Text gardenText;
    [SerializeField] private TMP_Text treeText;

    [Header("Barra de progresso")]
    [SerializeField] private Image progressFill;

    private int solarPanel;
    private int garden;
    private int tree;

    private bool jaCompletou;

    public event System.Action OnAllMissionsCompleted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Já existe outro MissionManager2 na cena!");
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        UpdateUI();
    }

    public void AddProgress(MissionType2 type)
    {
        switch (type)
        {
            case MissionType2.SolarPanel:
                solarPanel = Mathf.Min(solarPanel + 1, solarPanelGoal);
                break;

            case MissionType2.Garden:
                garden = Mathf.Min(garden + 1, gardenGoal);
                break;

            case MissionType2.Tree:
                tree = Mathf.Min(tree + 1, treeGoal);
                break;
        }

        UpdateUI();
        VerificarFim();
    }

    public void RemoveProgress(MissionType2 type)
    {
        switch (type)
        {
            case MissionType2.SolarPanel:
                solarPanel = Mathf.Max(solarPanel - 1, 0);
                break;

            case MissionType2.Garden:
                garden = Mathf.Max(garden - 1, 0);
                break;

            case MissionType2.Tree:
                tree = Mathf.Max(tree - 1, 0);
                break;
        }

        UpdateUI();

        if (solarPanel < solarPanelGoal ||
            garden < gardenGoal ||
            tree < treeGoal)
        {
            jaCompletou = false;
        }
    }

    private void UpdateUI()
    {
        if (solarPanelText != null)
            solarPanelText.text = solarPanel + "/" + solarPanelGoal;

        if (gardenText != null)
            gardenText.text = garden + "/" + gardenGoal;

        if (treeText != null)
            treeText.text = tree + "/" + treeGoal;

        int total = solarPanelGoal + gardenGoal + treeGoal;
        int feito = solarPanel + garden + tree;

        if (progressFill != null && total > 0)
            progressFill.fillAmount = (float)feito / total;
    }

    private void VerificarFim()
    {
        if (jaCompletou)
            return;

        if (solarPanel >= solarPanelGoal &&
            garden >= gardenGoal &&
            tree >= treeGoal)
        {
            jaCompletou = true;

            Debug.Log("Todas as missoes do nivel concluidas!");

            OnAllMissionsCompleted?.Invoke();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
