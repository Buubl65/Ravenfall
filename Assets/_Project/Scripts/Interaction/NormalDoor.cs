using UnityEngine;

public class NormalDoor : Door
{
    private void Awake()
    {
        SetCondition(new NoDoorCondition());
    }
}
