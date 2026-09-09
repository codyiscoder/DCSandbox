using BepInEx;
using DCSandbox.Patches;
using DCSandbox.UI;
using HarmonyLib;
using UnityEngine;
using static DCSandbox.Constants;

namespace DCSandbox;

[BepInPlugin(GUID, PluginName, PluginVersion)]
public class Plugin : BaseUnityPlugin
{
    public static AssetBundle bundle;

    private void Awake()
    {
        Harmony.CreateAndPatchAll(typeof(Plugin));

        bundle = AssetUtils.LoadBundle("DCSandbox.Assets.sandbox");
        GorillaTagger.OnPlayerSpawned(PlayerSpawned);
    }

    private void PlayerSpawned()
    {
        new GameObject(
            "DCSandbox",
            typeof(DebugGUI),
            typeof(GorillaQuitBoxPatch));
    }
}

// ion know why i did this, ig its easier to change the plugin guid and stuff if i do it this way
public static class Constants
{
    public const string
        PluginName = "DCSandbox",
        PluginVersion = "0.0.2",
        Author = "developercody";

    public const string GUID = $"net.{Author}.{PluginName}";
}