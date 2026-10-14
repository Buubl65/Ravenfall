
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

/// Наближення камери на певну точку/об'єкт через Cinemachine virtual camera.
public class CameraCloseup : Closeup
{
    [SerializeField] private CinemachineCamera closeupCamera;
    [SerializeField] private GameObject[] objectsToHide;

    private void Start()
    {
        if (closeupCamera != null)
            closeupCamera.gameObject.SetActive(false);
    }

    public override IEnumerator ActivationRoutine()
    {
        if (closeupCamera != null)
            closeupCamera.gameObject.SetActive(true);

        SetHiddenObjectsActive(false);

        yield return null;
    }

    public override IEnumerator DeactivationRoutine()
    {
        if (closeupCamera != null)
            closeupCamera.gameObject.SetActive(false);

        SetHiddenObjectsActive(true);

        yield return null;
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