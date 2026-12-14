using System.Collections.Generic;
using UnityEngine;
using Unity.Cinemachine;

[RequireComponent(typeof(Collider))]
public class CinemachineZoneTrigger : MonoBehaviour
{
    [SerializeField] private CinemachineCamera zoneCamera;

    private readonly HashSet<Collider> occupants = new();

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        var previousColor = Gizmos.color;
        var previousMatrix = Gizmos.matrix;
        Gizmos.color = Color.cyan;

        foreach (var box in GetComponents<BoxCollider>())
        {
            Gizmos.matrix = box.transform.localToWorldMatrix;
            Gizmos.DrawWireCube(box.center, box.size);
        }

        Gizmos.matrix = previousMatrix;
        Gizmos.color = previousColor;
    }
#endif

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
        if (!zoneCamera || !IsPlayer(other) || !occupants.Add(other) || occupants.Count != 1)
            return;

        zoneCamera.gameObject.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!zoneCamera || !occupants.Remove(other) || occupants.Count != 0)
            return;

        zoneCamera.gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        occupants.Clear();
        if (zoneCamera) zoneCamera.gameObject.SetActive(false);
    }

    private bool IsPlayer(Collider other)
    {
        return other.GetComponentInParent<PlayerInteractor>() != null;
    }
}
