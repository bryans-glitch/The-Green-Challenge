using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum MissionType2
{
    PanelsTurbines,
    Garden,
    Tree
}

public class MissionManager2 : MonoBehaviour
{
    public static MissionManager2 Instance { get; private set; }

    [Header("Objetivos")]
    [SerializeField] private int panelsTurbinesGoal = 2;
    [SerializeField] private int gardenGoal = 4;
    [SerializeField] private int treeGoal = 1;

    [Header("Textos (TextMeshPro)")]
    [SerializeField] private TMP_Text panelsTurbinesText;
    [SerializeField] private TMP_Text gardenText;
    [SerializeField] private TMP_Text treeText;

    [Header("Barra de progresso")]
    [SerializeField] private Image progressFill;

    private int panelsTurbines;
    private int garden;
    private int tree;
    private bool jaCompletou;

    public event System.Action OnAllMissionsCompleted;

    private void Awake()
    {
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
            case MissionType2.PanelsTurbines: panelsTurbines = Mathf.Min(panelsTurbines + 1, panelsTurbinesGoal); break;
            case MissionType2.Garden: garden = Mathf.Min(garden + 1, gardenGoal); break;
            case MissionType2.Tree: tree = Mathf.Min(tree + 1, treeGoal); break;
        }

        UpdateUI();
        VerificarFim();
    }

    public void RemoveProgress(MissionType2 type)
    {
        switch (type)
        {
            case MissionType2.PanelsTurbines: panelsTurbines = Mathf.Max(panelsTurbines - 1, 0); break;
            case MissionType2.Garden: garden = Mathf.Max(garden - 1, 0); break;
            case MissionType2.Tree: tree = Mathf.Max(tree - 1, 0); break;
        }

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (panelsTurbinesText != null) panelsTurbinesText.text = panelsTurbines + "/" + panelsTurbinesGoal;
        if (gardenText != null) gardenText.text = garden + "/" + gardenGoal;
        if (treeText != null) treeText.text = tree + "/" + treeGoal;

        int total = panelsTurbinesGoal + gardenGoal + treeGoal;
        int feito = panelsTurbines + garden + tree;

        if (progressFill != null)
        {
            progressFill.fillAmount = (float)feito / total;
        }
    }

    private void VerificarFim()
    {
        if (jaCompletou) return;

        if (panelsTurbines >= panelsTurbinesGoal && garden >= gardenGoal && tree >= treeGoal)
        {
            jaCompletou = true;
            Debug.Log("Todas as missoes do nivel 2 concluidas!");

            if (OnAllMissionsCompleted != null)
            {
                OnAllMissionsCompleted();
            }
        }
    }
}