using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CrossSceneDoor : DoorBase
{
    [SerializeField] private string doorId;
    [SerializeField] private string exitDoorId;
    [SerializeField] private string targetScene;

    private DoorLockBase doorLock;

    private void Awake()
    {
        doorLock = GetComponent<DoorLockBase>();
    }

    public override bool IsLocked()
    {
        return doorLock && doorLock.IsLocked;
    }

    public override void Interact(IInteractor interactor)
    {
        this.interactor = interactor;

        if (doorLock && doorLock.IsLocked && !doorLock.TryUnlock(interactor))
        {
            LockDoor();
            return;
        }

        OpenDoor();
        DoorTransitionController.Instance.Trigger(this, TransitionRoutine);
    }

    private IEnumerator TransitionRoutine()
    {
        yield return CrossSceneController.Instance.LoadLevelRoutine(targetScene);

        CrossSceneDoor targetDoor = FindExitDoor();

        if (targetDoor != null)
        {
            TeleportInteractor(targetDoor.ExitPoint);
        }
        else
        {
            Debug.LogWarning(
                $"Не знайдено дверей з Id: {exitDoorId} на сцені {targetScene}"
            );
        }

        yield return CrossSceneController.Instance.FinishTransition();
    }

    private CrossSceneDoor FindExitDoor()
    {
        CrossSceneDoor[] doors = FindObjectsByType<CrossSceneDoor>();
        foreach (var door in doors)
        {
            if (door.doorId == exitDoorId)
                return door;
        }
        return null;
    }
}