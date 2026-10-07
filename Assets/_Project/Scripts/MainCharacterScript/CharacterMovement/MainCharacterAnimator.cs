using UnityEngine;

[RequireComponent(typeof(MainCharacterMovement))]
public class MainCharacterAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private MainCharacterMovement movement;

    [Header("Locomotion Blend")]
    [Tooltip("-1 = назад, 0 = ідл, 0.5 = хода, 1 = біг")]
    [SerializeField] private float speedDampTime = 0.15f;

    [SerializeField] private float longIdleDelay = 8f;

    private static readonly int SpeedParam = Animator.StringToHash("Speed");
    private static readonly int IsIdleLongParam = Animator.StringToHash("IsIdleLong");
    private static readonly int AttackParam = Animator.StringToHash("Attack");

    private float idleTimer;

    private void Awake()
    {
        if (!movement)
            movement = GetComponent<MainCharacterMovement>();
        if(!animator)
            animator = GetComponentInChildren<Animator>();

        Debug.Assert(animator, "MainCharacterAnimator потребує призначеного Animator", gameObject);
    }

    private void OnEnable()
    {
        movement.OnAttackPressed += HandleAttackPressed;
    }

    private void OnDisable()
    {
        movement.OnAttackPressed -= HandleAttackPressed;
    }

    private void Update()
    {
        if (!animator)
            return;

        Vector2 moveInput = movement.MoveInput;
        bool isMoving = Mathf.Abs(moveInput.y) > 0.01f;

        float targetSpeed;
        if (moveInput.y < -0.01f)
            targetSpeed = -1f; 
        else if (moveInput.y > 0.01f)
            targetSpeed = movement.IsRunning ? 1f : 0.5f; 
        else
            targetSpeed = 0f; 

        animator.SetFloat(SpeedParam, targetSpeed, speedDampTime, Time.deltaTime);

        idleTimer = isMoving ? 0f : idleTimer + Time.deltaTime;
        animator.SetBool(IsIdleLongParam, idleTimer >= longIdleDelay);
    }

    private void HandleAttackPressed()
    {
        if (animator)
            animator.SetTrigger(AttackParam);
    }
}