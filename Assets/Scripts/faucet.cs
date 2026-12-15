using UnityEngine;
using UnityEngine.InputSystem;

public class faucet : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float reachRange = 2.5f;

    [Header("Water Controlled By This Faucet")]
    [SerializeField] private ParticleSystem water;

    [Header("Prompt")]
    [SerializeField] private string promptMessage = "Press E to Turn Off Water";

    private bool isLookingAtFaucet;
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

        if (water == null)
        {
            Debug.LogWarning("No water assigned to this faucet!", this);
        }
    }

    private void Update()
    {
        isLookingAtFaucet = false;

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

        faucet target = hit.collider.GetComponentInParent<faucet>();

        if (target != this)
        {
            return;
        }

        isLookingAtFaucet = true;

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            TurnOffWater();
        }
    }

    private void TurnOffWater()
    {
        if (water == null)
        {
            return;
        }

        water.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ligada = false;
        isLookingAtFaucet = false;

        // Avisa o gestor de missões (conta +1 em "Turn off taps")
        if (MissionManager.Instance != null)
        {
            MissionManager.Instance.AddProgress(MissionType.Taps);
        }

        Debug.Log("Bathroom water turned off!");
    }

    private void OnGUI()
    {
        if (!isLookingAtFaucet)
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