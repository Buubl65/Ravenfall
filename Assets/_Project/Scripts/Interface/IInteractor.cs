using UnityEngine;

public interface IInteractor 
{
    Transform transform { get; }

    IItemInventory Inventory { get; }
}
