using UnityEngine;
using UnityEngine.InputSystem;

public class buttonshower2 : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float reachRange = 2.5f;

    [Header("Water Controlled By This Button")]
    [SerializeField] private ParticleSystem watershower;

    [Header("Prompt")]
    [SerializeField] private string promptMessage = "Press E to Turn Off Shower";

    private bool isLookingAtButton;
    private bool ligada = true;

    private void Start()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        if (playerCamera == null)
        {
            Debug.LogError("Player camera not assigned!", this);
            enabled = false;
            return;
        }

        if (watershower == null)
        {
            Debug.LogWarning("No water assigned to this shower button!", this);
        }
    }

    private void Update()
    {
        isLookingAtButton = false;

        // Se a água já está desligada, não há nada para fazer
        if (!ligada)
        {
            return;
        }

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (!Physics.Raycast(
            ray,
            out RaycastHit hit,
            reachRange,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Collide))
        {
            return;
        }

        buttonshower2 target = hit.collider.GetComponentInParent<buttonshower2>();

        if (target != this)
        {
            return;
        }

        isLookingAtButton = true;

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            TurnOffShower();
        }
    }

    private void TurnOffShower()
    {
        if (watershower == null)
        {
            return;
        }

        watershower.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ligada = false;
        isLookingAtButton = false;

        // Avisa o gestor de missões (conta +1 em "Turn off taps")
        if (MissionManager.Instance != null)
        {
            MissionManager.Instance.AddProgress(MissionType.Taps);
        }

        Debug.Log("Shower water turned off!");
    }

    private void OnGUI()
    {
        if (!isLookingAtButton)
        {
            return;
        }

        GUIStyle style = new GUIStyle();
        style.fontSize = 20;
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = Color.white;
        style.alignment = TextAnchor.MiddleCenter;

        GUI.Label(
            new Rect(0, Screen.height * 0.65f, Screen.width, 40),
            promptMessage,
            style
        );
    }
}