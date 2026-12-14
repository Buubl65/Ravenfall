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
        if (interactor == null || CrossSceneController.Ensure().IsTransitioning) return;
        var transition = DoorTransitionController.Instance;
        if (!transition)
            transition = new GameObject("Door transition", typeof(AudioSource)).AddComponent<DoorTransitionController>();
        if (transition.IsTransitioning) return;
        if (string.IsNullOrWhiteSpace(exitDoorId) || string.IsNullOrWhiteSpace(targetScene) ||
            !Application.CanStreamedLevelBeLoaded(targetScene))
        {
            Debug.LogError($"Check Target Scene '{targetScene}' and Exit Door Id '{exitDoorId}'.", this);
            return;
        }
        this.interactor = interactor;
        if (doorLock && doorLock.IsLocked && !doorLock.TryUnlock(interactor))
        {
            LockDoor();
            return;
        }
        OpenDoor();
        transition.Trigger(this, TransitionRoutine);
    }

    private IEnumerator TransitionRoutine()
    {
        CrossSceneController controller = CrossSceneController.Instance;
        // The source scene and this door are destroyed during loading. The entire
        // load/teleport/fade operation must run on the persistent controller.
        var key = doorLock is KeyDoorLock keyed ? keyed.SharedKey : null;
        controller.StartCoroutine(CompleteTransition(controller, targetScene, exitDoorId, interactor, key));
        while (controller && controller.IsTransitioning) yield return null;
    }

    private static IEnumerator CompleteTransition(CrossSceneController controller, string scene, string exitId, IInteractor actor, ItemData key)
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
            if (target && key && target.doorLock is KeyDoorLock partner && partner.SharedKey == key)
                partner.SetLocked(false);
            if (target && target.ExitPoint && actor != null && !(actor is Object unityActor && !unityActor))
                TeleportInteractor(actor, target.ExitPoint);
            else
                Debug.LogWarning($"Cannot place player at door '{exitId}' in '{scene}'. Check Door Id, Exit Point and PlayerInteractor.");
            yield return controller.FinishTransition();
        }
        finally
        {
            if (controller) controller.CancelTransition();
        }
    }
}
