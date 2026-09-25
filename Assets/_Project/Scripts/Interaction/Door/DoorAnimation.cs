using UnityEngine;

public class DoorAnimation : MonoBehaviour
{
    private Animator _animator;

    [SerializeField] private AudioClip sound;

    private AudioSource _audioSource;

    private bool _isFinished;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _audioSource = GetComponent<AudioSource>();
    }

    public void Open()
    {
        if (_isFinished)
            return;

        _animator.SetTrigger("Open");

        if (sound != null && _audioSource != null)
            _audioSource.PlayOneShot(sound);

        _isFinished = true;
    }
}