using UnityEngine;
using Unity.Cinemachine;

public class CinemachineZoneTrigger : MonoBehaviour
{
    [SerializeField] private CinemachineCamera myZoneCamera;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            myZoneCamera.Priority = 20;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            myZoneCamera.Priority = 10;
        }
    }
}
