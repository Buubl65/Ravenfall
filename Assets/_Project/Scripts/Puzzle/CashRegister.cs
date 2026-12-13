using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(CodePuzzle), typeof(CloseupInspection))]
public sealed class CashRegister : MonoBehaviour, IInteractable
{
    [SerializeField] private PickupItem reward;
    [SerializeField] private UnityEvent drawerOpened = new();
    private CodePuzzle puzzle;
    private CloseupInspection inspection;
    private IInteractor customer;
    public bool DrawerOpen { get; private set; }

    private void Awake()
    {
        puzzle = GetComponent<CodePuzzle>();
        inspection = GetComponent<CloseupInspection>();
        if (!reward) reward = GetComponentInChildren<PickupItem>(true);
    }

    private void Start()
    {
        if (!puzzle.IsSolved || DrawerOpen) return;
        DrawerOpen = true;
        if (TryGetComponent<Animator>(out var animator) && animator.runtimeAnimatorController)
            animator.Play("Open", 0, 1f);
    }

    public string GetInteractionText() => !puzzle.IsSolved ? "Оглянути касу" :
        reward && reward.IsTaken ? "Каса порожня" : "Оглянути шухляду";

    public void Interact(IInteractor actor)
    {
        if (puzzle.IsSolved)
        {
            if (DrawerOpen && reward && !reward.IsTaken) reward.TryCollect(actor);
            return;
        }
        if (inspection.TryOpen(actor)) customer = actor;
    }

    // Animation Event on the last frame of the drawer's non-looping clip.
    public void OnDrawerOpened()
    {
        if (!puzzle.IsSolved || DrawerOpen) return;
        DrawerOpen = true;
        drawerOpened.Invoke();
        if (reward && customer?.transform) reward.TryCollect(customer);
        customer = null;
        inspection.Close();
    }
}
