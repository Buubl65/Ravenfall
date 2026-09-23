using UnityEngine;

public interface IDoorCondition
{
    bool CanOpen(PlayerInteractor interactor);
    string GetFailMessage();
}
