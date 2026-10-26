using UnityEngine;
using UnityEngine.InputSystem;

/// Зчитує ввід меню через PlayerInput (Send Messages) і перемикає Action Map між грою та UI.
/// Вішається на той самий об'єкт, що й PlayerInput гравця. Дії Navigate/Confirm/Cancel мають бути в мапі UI.
[RequireComponent(typeof(PlayerInput))]
public class UIInput : MonoBehaviour
{
    [SerializeField] private string gameplayMap = "Player";
    [SerializeField] private string uiMap = "UI";

    private PlayerInput playerInput;
    private Vector2 navigateInput;
    private bool confirmPressed;
    private bool cancelPressed;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        EnableGameplay();
    }

    public void EnableUI()
    {
        SwitchMap(uiMap);
    }

    public void EnableGameplay()
    {
        SwitchMap(gameplayMap);
    }

    private void SwitchMap(string mapName)
    {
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
    }

    public void OnConfirm(InputValue value)
    {
        if (value.isPressed)
            confirmPressed = true;
    }

    public void OnCancel(InputValue value)
    {
        if (value.isPressed)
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