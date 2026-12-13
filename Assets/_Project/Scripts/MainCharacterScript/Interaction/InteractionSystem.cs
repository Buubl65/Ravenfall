using UnityEngine;
using UnityEngine.InputSystem;

public sealed class InteractionSystem : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private float interactionDistance = 2f;
    [SerializeField] private float rayHeight = 1.2f;
    [SerializeField] private LayerMask interactionLayers = ~0;

    [Header("UI")]
    [Tooltip("Якщо не призначено - підказка виводиться через IInteractionPrompter на цьому ж об'єкті (наприклад, в консоль)")]
    [SerializeField] private UIInteract _uiPrompter;

    private IInteractable _currentInteractable;
    private InputAction _interactAction;
    private PlayerInteractor _playerInteractor;
    private IInteractionPrompter _prompter;
    private Collider _lastCollider;
    private Component _targetComponent;

    public IInteractable CurrentInteractable => _currentInteractable;

    private void Awake()
    {
        _playerInteractor = GetComponent<PlayerInteractor>();
        _prompter = _uiPrompter ? _uiPrompter : GetComponent<IInteractionPrompter>();

        if (_playerInteractor == null)
        {
            Debug.LogError(
                "PlayerInteractor не знайдено на об'єкті гравця.",
                this
            );

            enabled = false;
            return;
        }

        PlayerInput playerInput = GetComponent<PlayerInput>();

        if (playerInput == null)
        {
            Debug.LogError(
                "PlayerInput не знайдено на об'єкті гравця.",
                this
            );

            enabled = false;
            return;
        }

        _interactAction = playerInput.actions.FindAction(
            "Interact",
            throwIfNotFound: false
        );

        if (_interactAction == null)
        {
            Debug.LogError(
                "Input Action 'Interact' не знайдено.",
                this
            );

            enabled = false;
        }
    }

    private void Update()
    {
        CheckInteraction();

        if (_currentInteractable == null)
            return;

        if (_interactAction.WasPressedThisFrame())
        {
            _currentInteractable.Interact(_playerInteractor);
        }
    }

    private void CheckInteraction()
    {
        IInteractable previous = _currentInteractable;
        _currentInteractable = null;

        Vector3 rayOrigin =
            transform.position + Vector3.up * rayHeight;

        Ray ray = new Ray(
            rayOrigin,
            transform.forward
        );

        if (!CutsceneController.BlocksPlayerControl && _interactAction.enabled && Physics.Raycast(
                ray,
                out RaycastHit hit,
                interactionDistance,
                interactionLayers,
                QueryTriggerInteraction.Ignore))
        {
            // Resolve only when the collider changes. Keep the Unity object as well:
            // interface references do not implement Unity's destroyed-object null check.
            if (_lastCollider != hit.collider || !_targetComponent)
            {
                _lastCollider = hit.collider;
                _targetComponent = hit.collider.GetComponentInParent<IInteractable>() as Component;
            }
            if (_targetComponent && _targetComponent.gameObject.activeInHierarchy)
                _currentInteractable = _targetComponent as IInteractable;
        }
        else
        {
            _lastCollider = null;
            _targetComponent = null;
        }

        if (_currentInteractable != previous)
            LogInteractionChanged(_currentInteractable);
    }

    private void LogInteractionChanged(IInteractable interactable)
    {
        if (_prompter == null)
            return;

        if (interactable != null)
            _prompter.Show(interactable.GetInteractionText());
        else
            _prompter.Hide();
    }

    private void OnDisable()
    {
        _lastCollider = null;
        _targetComponent = null;
        _currentInteractable = null;
        _prompter?.Hide();
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 rayOrigin =
            transform.position + Vector3.up * rayHeight;

        Gizmos.color = Color.red;

        Gizmos.DrawSphere(rayOrigin, 0.05f);

        Gizmos.DrawLine(
            rayOrigin,
            rayOrigin + transform.forward * interactionDistance
        );

        Gizmos.DrawSphere(
            rayOrigin + transform.forward * interactionDistance,
            0.05f
        );
    }
}
