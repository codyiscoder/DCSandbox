using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DCSandbox.UI;

internal class DebugGUI : MonoBehaviour
{
    private bool GUIEnabled = true;
    private List<GameObject> spawnedItems = new();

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
                GameObject spawnedObject = SandboxSpawner.Spawn(item);
                spawnedItems.Add(spawnedObject);
            }

            index++;
        }

        if (GUI.Button(new Rect(10, 40 + (30 * index), 200, 25), "clear"))
        {
            foreach (var item in spawnedItems)
            {
                if (item != null)
                    Destroy(item);
            }

            spawnedItems.Clear();
        }
    }
}