using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class MainCharacterMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float rotationSpeed = 100f;

    [Header("References")]
    [SerializeField] private CharacterController controller;

    private Vector2 moveInput;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void Update()
    {
        if (Mathf.Abs(moveInput.x) > 0.01f)
        {
            float rotation = moveInput.x * rotationSpeed * Time.deltaTime;
            transform.Rotate(0f, rotation, 0f);
        }

        if (Mathf.Abs(moveInput.y) > 0.01f)
        {
            Vector3 moveDirection = transform.forward * moveInput.y;

            controller.Move(
                moveDirection * moveSpeed * Time.deltaTime
            );
        }
    }
}