using UnityEngine;

namespace DCSandbox;

public static class SandboxSpawner
{
    private const int SpawnLayer = 13;

    public static GameObject Spawn(Sandbox item)
    {
        GameObject spawnedObject = null;

        if (item.Primitive.HasValue)
            spawnedObject = GameObject.CreatePrimitive(item.Primitive.Value);
        else if (item.Prefab != null)
            spawnedObject = Object.Instantiate(item.Prefab);

        if (spawnedObject == null)
        {
            Debug.LogError($"failed to spawn item: {item.Name}");
            return null;
        }

        foreach (Transform child in spawnedObject.GetComponentsInChildren<Transform>(true))
            child.gameObject.layer = SpawnLayer;

        Transform rig = GorillaTagger.Instance.offlineVRRig.transform;

        spawnedObject.transform.position =
            rig.position + rig.forward;

        if (item.HasRigidBody)
        {
            if (spawnedObject.GetComponent<Rigidbody>() == null)
                spawnedObject.AddComponent<Rigidbody>();

            if (spawnedObject.GetComponentInChildren<Collider>() == null)
                spawnedObject.AddComponent<BoxCollider>();
        }

        foreach (Renderer renderer in spawnedObject.GetComponentsInChildren<Renderer>(true))
        {
            renderer.material.shader = item.Shader;
            renderer.material.color = item.Color;
        }

        if (item.Script != null)
            spawnedObject.AddComponent(item.Script);

        item.Configure?.Invoke(spawnedObject);

        return spawnedObject;
    }
}