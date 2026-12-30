using UnityEngine;

namespace DCSandbox.Scripts;

internal class GunScript : MonoBehaviour
{
    private static GunScript leftHeld;
    private static GunScript rightHeld;

    private BoxCollider trigger;
    private Rigidbody body;
    private AudioSource audioSource;

    private Transform holdingHand;
    private bool isLeft;
    private bool wasLeftGrip, wasRightGrip, wasFiring;

    private Vector3 lastPosition, velocity;

    private void Start()
    {
        foreach (Transform part in GetComponentsInChildren<Transform>())
            part.gameObject.layer = LayerMask.NameToLayer("Prop");

        foreach (Collider col in GetComponentsInChildren<Collider>())
            col.excludeLayers = LayerMask.GetMask("Gorilla Head", "Gorilla Hand");

        trigger = gameObject.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size *= 5f;

        if (!TryGetComponent(out body))
            body = gameObject.AddComponent<Rigidbody>();

        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        bool leftGrip = ControllerInputPoller.instance.leftGrab;
        bool rightGrip = ControllerInputPoller.instance.rightGrab;
        bool firing = (isLeft ? ControllerInputPoller.instance.leftControllerIndexFloat : ControllerInputPoller.instance.rightControllerIndexFloat) > 0.5f;

        if (holdingHand == null)
        {
            if (leftGrip && !wasLeftGrip && leftHeld == null)
                TryGrab(GorillaTagger.Instance.leftHandTransform, true);

            if (holdingHand == null && rightGrip && !wasRightGrip && rightHeld == null)
                TryGrab(GorillaTagger.Instance.rightHandTransform, false);
        }
        else if (!(isLeft ? leftGrip : rightGrip))
        {
            transform.SetParent(null, true);
            body.isKinematic = false;
            body.linearVelocity = velocity;

            if (isLeft)
                leftHeld = null;
            else
                rightHeld = null;

            holdingHand = null;
        }
        else if (firing && !wasFiring && audioSource != null && audioSource.clip != null)
        {
            audioSource.PlayOneShot(audioSource.clip);
        }

        wasLeftGrip = leftGrip;
        wasRightGrip = rightGrip;
        wasFiring = firing;
    }

    private void LateUpdate()
    {
        if (holdingHand != null && Time.deltaTime > 0f)
            velocity = (transform.position - lastPosition) / Time.deltaTime;

        lastPosition = transform.position;
    }

    private void TryGrab(Transform hand, bool left)
    {
        if (trigger.ClosestPoint(hand.position) != hand.position)
            return;

        holdingHand = hand;
        isLeft = left;

        if (left)
            leftHeld = this;
        else
            rightHeld = this;

        body.isKinematic = true;
        transform.SetParent(hand, true);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        lastPosition = transform.position;
        velocity = Vector3.zero;
    }
}