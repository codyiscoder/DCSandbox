using UnityEngine;
using UnityEngine.InputSystem;

namespace DCSandbox.Scripts;

internal class BombScript : MonoBehaviour
{
    public bool isIfTouch;
    private bool exploded;

    private const float Radius = 25f;
    private const float Force = 100f;

    private AudioSource audioSource;

    private void Awake() => audioSource = GetComponentInChildren<AudioSource>();

    private void Update()
    {
        if (!isIfTouch && !exploded && ControllerInputPoller.instance.rightControllerSecondaryButton || !isIfTouch && !exploded && Keyboard.current.kKey.wasPressedThisFrame)
            Explode();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isIfTouch || exploded)
            return;

        Explode();
    }

    private void Explode()
    {
        exploded = true;

        AudioSource.PlayClipAtPoint(
            audioSource.clip,
            transform.position,
            audioSource.volume
        );

        Collider[] colliders = Physics.OverlapSphere(transform.position, Radius);

        foreach (Collider collider in colliders)
        {
            Rigidbody rb = collider.attachedRigidbody;

            if (rb == null)
                continue;

            rb.AddExplosionForce(
                Force,
                transform.position,
                Radius,
                1f,
                ForceMode.Impulse
            );
        }

        ParticleEffects.Create(
            position: transform.position,
            color: Color.orange,
            count: 100,
            speed: 20f,
            startSize: 0.3f,
            startLifetime: 0.5f,
            shapeType: ParticleSystemShapeType.Sphere,
            radius: .75f,
            objectName: "Explosion"
        );

        Destroy(gameObject);
    }
}