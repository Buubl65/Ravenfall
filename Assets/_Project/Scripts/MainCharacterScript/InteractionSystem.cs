using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionSystem : MonoBehaviour
{
    [SerializeField] private float interactionDistance = 2f;
    [SerializeField] private float rayHeight = 1.2f;

    private IInteractable currentInteractable;
    private InputAction interactAction;

    private void Awake()
    {
        PlayerInput playerInput = GetComponent<PlayerInput>();
        interactAction = playerInput.actions["Interact"];
    }

    private void Update()
    {
        CheckInteraction();

        if (currentInteractable != null &&
            interactAction.WasPressedThisFrame())
        {
            currentInteractable.Interact();
        }
    }

    private void CheckInteraction()
    {
        currentInteractable = null;

        Vector3 origin = transform.position + Vector3.up * rayHeight;

        Ray ray = new Ray(origin, transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            currentInteractable =
                hit.collider.GetComponent<IInteractable>();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 origin = transform.position + Vector3.up * rayHeight;

        Gizmos.color = Color.red;

        Gizmos.DrawSphere(origin, 0.05f);

        Gizmos.DrawLine(
            origin,
            origin + transform.forward * interactionDistance
        );

        Gizmos.DrawSphere(
            origin + transform.forward * interactionDistance,
            0.05f
        );
    }
}