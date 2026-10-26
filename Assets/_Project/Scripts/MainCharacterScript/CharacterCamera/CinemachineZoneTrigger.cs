using UnityEngine;
using Unity.Cinemachine;

[RequireComponent(typeof(Collider))]
public class CinemachineZoneTrigger : MonoBehaviour
{
    [SerializeField] private CinemachineCamera zoneCamera;

    private void Awake()
    {
        Debug.Assert(
            zoneCamera,
            "CinemachineZoneTrigger потребує призначеної камери",
            gameObject
        );

        if (zoneCamera)
            zoneCamera.gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!zoneCamera || !IsPlayer(other))
            return;

        zoneCamera.gameObject.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!zoneCamera || !IsPlayer(other))
            return;

        zoneCamera.gameObject.SetActive(false);
    }

    private bool IsPlayer(Collider other)
    {
        return other.GetComponentInParent<PlayerInteractor>() != null;
    }
}
