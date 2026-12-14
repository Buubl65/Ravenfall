using UnityEngine;

public sealed class MiaRunRoute : MonoBehaviour
{
    public Transform finish;
    public GameObject previewModel;
    [Min(0.1f)] public float height = 1.65f;
    public float facingOffset;

    private void Awake()
    {
        if (previewModel) previewModel.SetActive(false);
    }
}
