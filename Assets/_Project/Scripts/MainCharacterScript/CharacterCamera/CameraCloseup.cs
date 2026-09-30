
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

/// Наближення камери на певну точку/об'єкт через Cinemachine virtual camera.
public class CameraCloseup : Closeup
{
    [SerializeField] private CinemachineCamera closeupCamera;
    [SerializeField] private GameObject[] objectsToHide;

    [SerializeField] private int activePriority = 100;
    [SerializeField] private int defaultPriority = 0;

    private void Start()
    {
        closeupCamera.gameObject.SetActive(false);
    }

    public override IEnumerator ActivationRoutine()
    {
        closeupCamera.Priority = activePriority;
        yield return null;
    }

    public override IEnumerator DeactivationRoutine()
    {
        closeupCamera.Priority = defaultPriority;
        yield return null;
    }

    private void SetHiddenObjectsActive(bool active)
    {
        foreach (var obj in objectsToHide)
        {
            if (obj)
                obj.SetActive(active);
        }
    }
}