using UnityEngine;

public class NoDoorCondition : IDoorCondition
{
    public bool CanOpen(PlayerInteractor interactor)
    {
        return true;
    }

    public string GetFailMessage()
    {
        return string.Empty;
    }
}
