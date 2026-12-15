using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum MissionType
{
    Lights,
    Taps,
    Waste
}

public class MissionManager : MonoBehaviour
{
    public static MissionManager Instance { get; private set; }

    [Header("Objetivos")]
    [SerializeField] private int lightsGoal = 3;
    [SerializeField] private int tapsGoal = 3;
    [SerializeField] private int wasteGoal = 10;

    [Header("Textos (TextMeshPro)")]
    [SerializeField] private TMP_Text lightsText;
    [SerializeField] private TMP_Text tapsText;
    [SerializeField] private TMP_Text wasteText;

    [Header("Barra de progresso")]
    [SerializeField] private Image progressFill;

    private int lights;
    private int taps;
    private int waste;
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

    public void AddProgress(MissionType type)
    {
        switch (type)
        {
            case MissionType.Lights: lights = Mathf.Min(lights + 1, lightsGoal); break;
            case MissionType.Taps: taps = Mathf.Min(taps + 1, tapsGoal); break;
            case MissionType.Waste: waste = Mathf.Min(waste + 1, wasteGoal); break;
        }

        UpdateUI();
        VerificarFim();
    }

    public void RemoveProgress(MissionType type)
    {
        switch (type)
        {
            case MissionType.Lights: lights = Mathf.Max(lights - 1, 0); break;
            case MissionType.Taps: taps = Mathf.Max(taps - 1, 0); break;
            case MissionType.Waste: waste = Mathf.Max(waste - 1, 0); break;
        }

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (lightsText != null) lightsText.text = lights + "/" + lightsGoal;
        if (tapsText != null) tapsText.text = taps + "/" + tapsGoal;
        if (wasteText != null) wasteText.text = waste + "/" + wasteGoal;

        int total = lightsGoal + tapsGoal + wasteGoal;
        int feito = lights + taps + waste;

        if (progressFill != null)
        {
            progressFill.fillAmount = (float)feito / total;
        }
    }

    private void VerificarFim()
    {
        if (jaCompletou) return;

        if (lights >= lightsGoal && taps >= tapsGoal && waste >= wasteGoal)
        {
            jaCompletou = true;
            Debug.Log("Todas as missoes concluidas!");

            if (OnAllMissionsCompleted != null)
            {
                OnAllMissionsCompleted();
            }
        }
    }
}