using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// Зчитує ввід меню через PlayerInput (Send Messages) і перемикає Action Map між грою та UI.
/// Вішається на той самий об'єкт, що й PlayerInput гравця. Дії Navigate/Confirm/Cancel мають бути в мапі UI.
[RequireComponent(typeof(PlayerInput))]
public class UIInput : MonoBehaviour
{
    [SerializeField] private string gameplayMap = "Player";
    [SerializeField] private string uiMap = "UI";

    private readonly List<Object> uiOwners = new();
    private PlayerInput playerInput;
    private Vector2 navigateInput;
    private bool confirmPressed;
    private bool cancelPressed;
    public event System.Action InventoryRequested;

    public void OnPrevious(InputValue value)
    {
        if (value.isPressed && !CutsceneController.BlocksPlayerControl &&
            uiOwners.Count == 0 && playerInput.currentActionMap?.name == gameplayMap)
            InventoryRequested?.Invoke();
    }

    private IMenuInputReceiver ActiveReceiver =>
        uiOwners.Count > 0 ? uiOwners[uiOwners.Count - 1] as IMenuInputReceiver : null;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        SwitchMap(uiOwners.Count > 0 ? uiMap : gameplayMap);
    }

    // A modal owns input until it closes. Only the top modal consumes buttons.
    public void AcquireUI(Object owner)
    {
        if (!owner || uiOwners.Contains(owner)) return;
        uiOwners.Add(owner);
        SwitchMap(uiMap);
    }
    public void ReleaseUI(Object owner)
    {
        bool wasTop = IsUIOwner(owner);
        if (!uiOwners.Remove(owner)) return;
        if (wasTop) SwitchMap(uiOwners.Count > 0 ? uiMap : gameplayMap);
    }
    public bool IsUIOwner(Object owner) => uiOwners.Count > 0 && uiOwners[uiOwners.Count - 1] == owner;

    public bool TryGetPointerPress(Object owner, out Vector2 position)
    {
        position = default;
        if (!IsUIOwner(owner)) return false;
        var map = playerInput.currentActionMap;
        var point = map?.FindAction("Point");
        if (point == null || map.FindAction("Click")?.WasPressedThisFrame() != true) return false;
        position = point.ReadValue<Vector2>();
        return true;
    }

    public void EnableUI()
    {
        SwitchMap(uiMap);
    }

    public void EnableGameplay()
    {
        if (uiOwners.Count == 0) SwitchMap(gameplayMap);
    }

    private void SwitchMap(string mapName)
    {
        if (!playerInput) playerInput = GetComponent<PlayerInput>();
        if (!playerInput || playerInput.actions == null) return;
        foreach (var map in playerInput.actions.actionMaps)
        {
            if (map.name != mapName)
                map.Disable();
        }

        playerInput.SwitchCurrentActionMap(mapName);

        navigateInput = Vector2.zero;
        confirmPressed = false;
        cancelPressed = false;
    }

    public void OnNavigate(InputValue value)
    {
        navigateInput = value.Get<Vector2>();
        ActiveReceiver?.Navigate(navigateInput);
    }

    public void OnConfirm(InputValue value)
    {
        if (!value.isPressed) return;
        if (ActiveReceiver is IMenuInputReceiver receiver)
            receiver.Confirm();
        else
            confirmPressed = true;
    }

    public void OnCancel(InputValue value)
    {
        if (!value.isPressed) return;
        if (ActiveReceiver is IMenuInputReceiver receiver)
            receiver.Cancel();
        else
            cancelPressed = true;
    }

    public Vector2 GetPrimaryAxis()
    {
        return navigateInput;
    }

    // "З'їдає" натискання - повертає true лише один раз за кадр, де воно сталось
    public bool IsConfirmDown()
    {
        if (!confirmPressed)
            return false;

        confirmPressed = false;
        return true;
    }

    public bool IsCancelDown()
    {
        if (!cancelPressed)
            return false;

        cancelPressed = false;
        return true;
    }
}
