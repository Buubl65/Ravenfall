using UnityEngine;

public interface IInteractor 
{
    Transform transform { get; }

    Inventory Inventory { get; }
}
