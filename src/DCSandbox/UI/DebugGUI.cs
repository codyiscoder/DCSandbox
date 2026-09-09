using GorillaLocomotion;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DCSandbox.UI;

internal class DebugGUI : MonoBehaviour
{
    private bool GUIEnabled = true;
    private int lyr;

    private List<GameObject> spawnedItems = new();

    private void Awake()
    {
        lyr = GTPlayer.Instance.locomotionEnabledLayers;
        lyr |= 1 << 8;
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            GUIEnabled = !GUIEnabled;
    }

    private void OnGUI()
    {
        if (!GUIEnabled)
            return;

        GUI.Label(new Rect(10, 10, 300, 20), $"{Constants.PluginName} v{Constants.PluginVersion}");

        int index = 0;

        foreach (var item in SandboxItems.Items)
        {
            if (GUI.Button(new Rect(10, 40 + (30 * index), 200, 25), item.Name))
            {
                GameObject spawnedObject = null;

                if (item.Primitive.HasValue)
                    spawnedObject = GameObject.CreatePrimitive(item.Primitive.Value);
                else if (item.Prefab != null)
                    spawnedObject = Instantiate(item.Prefab);

                if (spawnedObject != null)
                {
                    foreach (Transform child in spawnedObject.GetComponentsInChildren<Transform>(true))
                        child.gameObject.layer = lyr;

                    spawnedObject.transform.position = GorillaTagger.Instance.offlineVRRig.transform.position + GorillaTagger.Instance.offlineVRRig.transform.forward;

                    if (item.HasRigidBody && spawnedObject.GetComponent<Rigidbody>() == null)
                        spawnedObject.AddComponent<Rigidbody>();

                    if (item.HasRigidBody && spawnedObject.GetComponentInChildren<Collider>() == null)
                        spawnedObject.AddComponent<BoxCollider>();

                    Renderer renderer = spawnedObject.GetComponent<Renderer>();

                    if (renderer != null)
                    {
                        renderer.material.shader = item.shader;
                        renderer.material.color = item.color;
                    }

                    if (item.script != null)
                        spawnedObject.AddComponent(item.script);
                    
                    spawnedItems.Add(spawnedObject);
                }
            }

            index++;
        }

        if (GUI.Button(new Rect(10, 40 + (30 * index), 200, 25), "Clear Spawned Items"))
        {
            foreach (var item in spawnedItems)
                Destroy(item);

            spawnedItems.Clear();
        }
    }
}