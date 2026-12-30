using UnityEngine;

namespace DCSandbox;

public static class SandboxSpawner
{
    private const int SpawnLayer = 13;
    private const int HandLayer = 9;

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

        spawnedObject.transform.localScale = item.Scale;
        Transform rig = GorillaTagger.Instance.offlineVRRig.transform;
        spawnedObject.transform.position = rig.position + rig.forward;

        if (item.HasRigidBody)
        {
            if (spawnedObject.GetComponent<Rigidbody>() == null)
                spawnedObject.AddComponent<Rigidbody>();

            spawnedObject.GetComponent<Rigidbody>().mass = item.Mass;

            if (spawnedObject.GetComponentInChildren<Collider>() == null)
                spawnedObject.AddComponent<BoxCollider>();
        }

        foreach (Renderer renderer in spawnedObject.GetComponentsInChildren<Renderer>(true))
        {
            foreach (Material material in renderer.materials)
            {
                Texture texture = material.HasProperty("_MainTex") ? material.GetTexture("_MainTex") : null;
                Color color = material.HasProperty("_Color") ? material.GetColor("_Color") : Color.white;

                if (item.Primitive.HasValue)
                    color = item.Color;

                material.shader = item.Shader;

                material.SetColor("_BaseColor", color);
                material.color = color;

                if (texture != null)
                {
                    material.SetTexture("_BaseMap", texture);
                    material.mainTexture = texture;
                    material.EnableKeyword("_USE_TEXTURE");
                }
            }
        }

        if (item.Script != null)
            spawnedObject.AddComponent(item.Script);

        item.Configure?.Invoke(spawnedObject);

        foreach (Collider collider in spawnedObject.GetComponentsInChildren<Collider>(true))
        {
            if (collider.isTrigger)
                continue;

            GameObject handSurface = new GameObject("HandSurface") { layer = HandLayer };
            handSurface.transform.SetParent(collider.transform, false);

            switch (collider)
            {
                case BoxCollider box:
                    BoxCollider boxCopy = handSurface.AddComponent<BoxCollider>();
                    boxCopy.center = box.center;
                    boxCopy.size = box.size;
                    break;

                case SphereCollider sphere:
                    SphereCollider sphereCopy = handSurface.AddComponent<SphereCollider>();
                    sphereCopy.center = sphere.center;
                    sphereCopy.radius = sphere.radius;
                    break;

                case CapsuleCollider capsule:
                    CapsuleCollider capsuleCopy = handSurface.AddComponent<CapsuleCollider>();
                    capsuleCopy.center = capsule.center;
                    capsuleCopy.radius = capsule.radius;
                    capsuleCopy.height = capsule.height;
                    capsuleCopy.direction = capsule.direction;
                    break;

                case MeshCollider mesh:
                    MeshCollider meshCopy = handSurface.AddComponent<MeshCollider>();
                    meshCopy.sharedMesh = mesh.sharedMesh;
                    meshCopy.convex = mesh.convex;
                    break;
            }
        }

        return spawnedObject;
    }
}