using UnityEngine;
using UnityEngine.InputSystem;

public class DoorInteraction : MonoBehaviour
{
    [Header("Door")]
    [SerializeField] private Animator doorAnimator;
    [SerializeField] private int objectNumber = 1;

    [Header("Interaction")]
    [SerializeField] private float reachRange = 2.5f;
    [SerializeField] private Camera playerCamera;

    private bool isOpen;
    private string animBoolName;

    private void Start()
    {
        // Find references if they were not assigned
        if (doorAnimator == null)
            doorAnimator = GetComponent<Animator>();

        if (playerCamera == null)
            playerCamera = Camera.main;

        animBoolName = "isOpen_Obj_" + objectNumber;

        if (doorAnimator == null)
        {
            Debug.LogError("Door Animator is missing!", this);
            enabled = false;
            return;
        }

        if (playerCamera == null)
        {
            Debug.LogError("Player camera is missing!", this);
            enabled = false;
            return;
        }

        bool parameterExists = false;

        foreach (AnimatorControllerParameter parameter
                 in doorAnimator.parameters)
        {
            if (parameter.name == animBoolName &&
                parameter.type == AnimatorControllerParameterType.Bool)
            {
                parameterExists = true;
                break;
            }
        }

        if (!parameterExists)
        {
            Debug.LogError(
                "Missing Animator Bool: " + animBoolName,
                this
            );

            enabled = false;
        }
    }

    private void Update()
    {
        // Check if E was pressed using the new Input System
        if (Keyboard.current == null ||
            !Keyboard.current.eKey.wasPressedThisFrame)
            return;

        // Cast a ray from the center of the camera
        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, reachRange))
        {
            MoveableObject target =
                hit.collider.GetComponentInParent<MoveableObject>();

            // Only interact with this door
            if (target != null &&
                target.gameObject == gameObject)
            {
                isOpen = !isOpen;
Animator armsAnimator = playerCamera.GetComponentInChildren<Animator>();

if (armsAnimator != null)
{
    armsAnimator.SetTrigger("InteragirLuz");
}
                doorAnimator.SetBool(animBoolName, isOpen);

                Debug.Log(
                    isOpen ? "Door opened!" : "Door closed!"
                );
            }
        }
    }
}