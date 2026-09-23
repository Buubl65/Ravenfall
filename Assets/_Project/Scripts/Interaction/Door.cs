using UnityEngine;

public abstract class Door : MonoBehaviour, IInteractable
{
    [SerializeField] protected string openText = "Відкрити";
    [SerializeField] private Animator animator;

    private IDoorCondition condition;

    public void SetCondition(IDoorCondition condition)
    {
        this.condition = condition;
    }

    public virtual void Interact(PlayerInteractor interactor)
    {
        if (condition == null)
        {
            Debug.LogError($"Для дверей {name} не встановлена умова відкриття", this);
            return;
        }

        if (condition.CanOpen(interactor))
        {
            Open();
        }
        else
        {
            Debug.Log(condition.GetFailMessage());
        }
    }

    public virtual string GetInteractionText(PlayerInteractor interactor)
    {
        if (condition == null || condition.CanOpen(interactor))
        {
            return openText;
        }

        return condition.GetFailMessage();
    }

    protected virtual void Open()
    {
        Debug.Log($"Двері {gameObject.name} відкриті");
    }
}