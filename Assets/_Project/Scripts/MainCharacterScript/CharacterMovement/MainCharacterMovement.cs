using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class MainCharacterMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float runSpeed = 6f;
    [SerializeField] private float rotationSpeed = 100f;

    [Header("References")]
    [SerializeField] private CharacterController controller;

    private Vector2 moveInput;
    private bool isSprinting;
    private float verticalSpeed;

    public Vector2 MoveInput => CutsceneController.BlocksPlayerControl ? Vector2.zero : moveInput;
    public bool IsRunning => !CutsceneController.BlocksPlayerControl && isSprinting;

    public event Action OnAttackPressed;

    private void Awake()
    {
        if (!controller)
            controller = GetComponent<CharacterController>();
    }

    private void OnDisable()
    {
        moveInput = Vector2.zero;
        isSprinting = false;
        verticalSpeed = 0f;
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnSprint(InputValue value)
    {
        isSprinting = value.isPressed;
    }

    public void OnAttack(InputValue value)
    {
        if (value.isPressed && !CutsceneController.BlocksPlayerControl)
            OnAttackPressed?.Invoke();
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f || !controller.enabled) return;

        Vector2 input = MoveInput;
        if (Mathf.Abs(input.x) > 0.01f)
            transform.Rotate(0f, input.x * rotationSpeed * dt, 0f);

        float speed = IsRunning ? runSpeed : moveSpeed;
        float forwardSpeed = Mathf.Abs(input.y) > 0.01f ? input.y * speed : 0f;
        verticalSpeed += Physics.gravity.y * dt;
        Vector3 velocity = transform.forward * forwardSpeed + Vector3.up * verticalSpeed;
        CollisionFlags hits = controller.Move(velocity * dt);
        if ((hits & CollisionFlags.Below) != 0 && verticalSpeed < 0f)
            verticalSpeed = -2f; // Keep contact while walking downhill.
    }
}
