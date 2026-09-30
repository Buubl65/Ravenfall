using UnityEngine;
using Unity.Cinemachine;

[RequireComponent(typeof(Collider))]
public class CinemachineZoneTrigger : MonoBehaviour
{
    [SerializeField] private CinemachineCamera zoneCamera;
    [SerializeField] private int activePriority = 20;

    private int defaultPriority;

    private void Awake()
    {
        Debug.Assert(zoneCamera, "CinemachineZoneTrigger потребує призначеної камери", gameObject);

        if (zoneCamera)
            defaultPriority = zoneCamera.Priority;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!zoneCamera || !IsPlayer(other))
            return;

        zoneCamera.Priority = activePriority;
    }

    private void OnTriggerExit(Collider other)
    {
        if (!zoneCamera || !IsPlayer(other))
            return;

        zoneCamera.Priority = defaultPriority;
    }

    private bool IsPlayer(Collider other)
    {
        return other.GetComponentInParent<PlayerInteractor>() != null;
    }
}