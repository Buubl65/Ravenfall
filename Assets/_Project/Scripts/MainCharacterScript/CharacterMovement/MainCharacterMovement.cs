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

    public Vector2 MoveInput => moveInput;
    public bool IsRunning => isSprinting;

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
        if (value.isPressed)
            OnAttackPressed?.Invoke();
    }

    private void Update()
    {
        if (Mathf.Abs(moveInput.x) > 0.01f)
        {
            float rotation = moveInput.x * rotationSpeed * Time.deltaTime;
            transform.Rotate(0f, rotation, 0f);
        }
        
        if (Mathf.Abs(moveInput.y) > 0.01f)
        {
            Vector3 moveDirection = transform.forward * moveInput.y;
            float speed = isSprinting ? runSpeed : moveSpeed;

            controller.Move(
                moveDirection * speed * Time.deltaTime
            );
        }
    }
}
