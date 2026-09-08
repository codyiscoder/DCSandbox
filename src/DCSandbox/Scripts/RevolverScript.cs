using UnityEngine;
using UnityEngine.InputSystem;

namespace DCSandbox.Scripts;

internal class RevolverScript : MonoBehaviour
{
    private AudioSource audioSource;

    private void Start()
    {
        transform.parent = GorillaTagger.Instance.rightHandTransform;
        transform.localPosition = Vector3.zero;

        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (ControllerInputPoller.instance.rightControllerIndexFloat > .5f || Keyboard.current.rKey.wasPressedThisFrame)
            Shoot();
    }

    private void Shoot()
    {
        audioSource.PlayOneShot(audioSource.clip);
    }
}