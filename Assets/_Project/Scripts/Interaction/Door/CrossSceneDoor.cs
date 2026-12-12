using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CrossSceneDoor : DoorBase
{
    [SerializeField] private string doorId;
    [SerializeField] private string exitDoorId;
    [SerializeField] private string targetScene;
    private DoorLockBase doorLock;
    private static readonly HashSet<CrossSceneDoor> Doors = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetRegistry() => Doors.Clear();
    private void OnEnable() => Doors.Add(this);
    private void OnDisable() => Doors.Remove(this);
    private void Awake() => doorLock = GetComponent<DoorLockBase>();
    public override bool IsLocked() => doorLock && doorLock.IsLocked;

    public override void Interact(IInteractor interactor)
    {
        if (interactor == null || !DoorTransitionController.Instance ||
            DoorTransitionController.Instance.IsTransitioning ||
            !CrossSceneController.Instance || CrossSceneController.Instance.IsTransitioning) return;
        if (!Application.CanStreamedLevelBeLoaded(targetScene))
        {
            Debug.LogError($"Scene is not available: {targetScene}", this);
            return;
        }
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
        CrossSceneController controller = CrossSceneController.Instance;
        // The source scene and this door are destroyed during loading. The entire
        // load/teleport/fade operation must run on the persistent controller.
        yield return controller.StartCoroutine(CompleteTransition(controller, targetScene, exitDoorId, interactor));
    }

    private static IEnumerator CompleteTransition(CrossSceneController controller, string scene, string exitId, IInteractor actor)
    {
        try
        {
            yield return controller.LoadLevelRoutine(scene);
            CrossSceneDoor target = null;
            foreach (CrossSceneDoor door in Doors)
            {
                if (door && door.doorId == exitId && door.gameObject.scene == SceneManager.GetActiveScene())
                {
                    target = door;
                    break;
                }
            }
            if (actor == null || (actor is Object previousActor && !previousActor))
                actor = Object.FindAnyObjectByType<PlayerInteractor>();
            if (target && actor != null && !(actor is Object unityActor && !unityActor))
                TeleportInteractor(actor, target.ExitPoint);
            else
                Debug.LogWarning($"Cannot place player at door '{exitId}' in '{scene}'. Ensure the destination scene contains a player or the original player persists.");
            yield return controller.FinishTransition();
        }
        finally
        {
            if (controller) controller.CancelTransition();
        }
    }
}
