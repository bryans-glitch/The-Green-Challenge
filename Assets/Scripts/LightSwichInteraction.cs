using UnityEngine;
using UnityEngine.InputSystem;

public class LightSwitchInteraction : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float reachRange = 2.5f;

    [Header("Lights Controlled By This Switch")]
    [SerializeField] private Light[] lightsToControl;

    [Header("Prompt")]
    [SerializeField]
    private string promptMessage =
        "Press E to Toggle Light";

    private bool isLookingAtSwitch;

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

        if (lightsToControl == null ||
            lightsToControl.Length == 0)
        {
            Debug.LogWarning(
                "No lights assigned to this switch!",
                this
            );
        }
    }

    private void Update()
    {
        isLookingAtSwitch = false;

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

        LightSwitchInteraction target =
            hit.collider.GetComponentInParent
            <LightSwitchInteraction>();

        if (target != this)
        {
            return;
        }

        isLookingAtSwitch = true;

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            
    Animator armsAnimator = playerCamera.GetComponentInChildren<Animator>();

    if (armsAnimator != null)
    {
        armsAnimator.SetTrigger("InteragirLuz");
    }

    ToggleLights();
}
        
    }

    private void ToggleLights()
    {
        if (lightsToControl == null ||
            lightsToControl.Length == 0)
        {
            Debug.LogWarning(
                "This switch has no lights assigned!",
                this
            );

            return;
        }

        // If at least one light is ON,
        // turn the whole group OFF.
        // Otherwise, turn the whole group ON.

        bool turnOn = true;

        foreach (Light lightComponent in lightsToControl)
        {
            if (lightComponent != null &&
                lightComponent.enabled)
            {
                turnOn = false;
                break;
            }
        }

        foreach (Light lightComponent in lightsToControl)
        {
            if (lightComponent != null)
            {
                lightComponent.enabled = turnOn;
            }
        }

        // Avisa o gestor de missões:
        // apagar as luzes conta +1, voltar a acendê-las tira 1
        if (MissionManager.Instance != null)
        {
            if (turnOn)
            {
                MissionManager.Instance.RemoveProgress(MissionType.Lights);
            }
            else
            {
                MissionManager.Instance.AddProgress(MissionType.Lights);
            }
        }

        Debug.Log(
            turnOn
            ? "Room lights turned ON!"
            : "Room lights turned OFF!"
        );
    }

    private void OnGUI()
    {
        if (!isLookingAtSwitch)
        {
            return;
        }

        GUIStyle style = new GUIStyle();
        style.fontSize = 20;
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = Color.white;
        style.alignment = TextAnchor.MiddleCenter;

        GUI.Label(
            new Rect(
                0,
                Screen.height * 0.65f,
                Screen.width,
                40
            ),
            promptMessage,
            style
        );
    }
}