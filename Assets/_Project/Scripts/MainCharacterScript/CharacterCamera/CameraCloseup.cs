
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

/// Наближення камери на певну точку/об'єкт через Cinemachine virtual camera.
public class CameraCloseup : Closeup
{
    [SerializeField] private CinemachineCamera closeupCamera;
    [SerializeField] private GameObject[] objectsToHide = {};
    private CinemachineBrain brain;
    private bool hiding;
    public Camera OutputCamera => brain ? brain.OutputCamera : null;

    private void Awake()
    {
        if (closeupCamera != null)
            closeupCamera.gameObject.SetActive(false);
    }

    public override IEnumerator ActivationRoutine()
    {
        brain = closeupCamera ? CinemachineCore.FindPotentialTargetBrain(closeupCamera) : null;
        if (closeupCamera != null)
            closeupCamera.gameObject.SetActive(true);

        SetHiddenObjectsActive(false);
        hiding = true;

        yield return null;
    }

    public override IEnumerator DeactivationRoutine()
    {
        if (closeupCamera != null)
            closeupCamera.gameObject.SetActive(false);

        RestoreObjects();
        yield return null;
        while (brain && (Time.timeScale > 0f || brain.IgnoreTimeScale) &&
               brain.IsBlending && brain.IsLiveChild(closeupCamera))
            yield return null;
    }

    protected override void OnDisable()
    {
        if (closeupCamera) closeupCamera.gameObject.SetActive(false);
        RestoreObjects();
        base.OnDisable();
    }

    private void RestoreObjects()
    {
        if (!hiding) return;
        hiding = false;
        SetHiddenObjectsActive(true);
    }

    private void SetHiddenObjectsActive(bool active)
    {
        foreach (var obj in objectsToHide)
        {
            if (obj != null)
                obj.SetActive(active);
        }
    }
}
