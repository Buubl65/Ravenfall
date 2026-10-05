using UnityEngine;

[RequireComponent(typeof(MainCharacterMovement))]
public class MainCharacterAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private MainCharacterMovement movement;

    private static readonly int SpeedParam = Animator.StringToHash("Speed");
    private static readonly int IsRunningParam = Animator.StringToHash("IsRunning");
    private static readonly int AttackParam = Animator.StringToHash("Attack");

    private void Awake()
    {
        if (!movement)
            movement = GetComponent<MainCharacterMovement>();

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

        animator.SetFloat(SpeedParam, Mathf.Abs(moveInput.y));
        animator.SetBool(IsRunningParam, movement.IsRunning && moveInput.y > 0.01f);
    }

    private void HandleAttackPressed()
    {
        if (animator)
            animator.SetTrigger(AttackParam);
    }
}