using UnityEngine;

namespace DCSandbox.Scripts;

internal class TrampolineScript : MonoBehaviour
{
    public float bounceForce = 15f;

    private void OnCollisionEnter(Collision collision)
    {
        Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();

        if (rb != null)
            rb.AddForce(Vector3.up * bounceForce, ForceMode.VelocityChange);
    }
}