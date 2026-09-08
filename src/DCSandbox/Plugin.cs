using BepInEx;
using DCSandbox.UI;
using UnityEngine;
using static DCSandbox.Constants;

namespace DCSandbox;

[BepInPlugin(GUID, PluginName, PluginVersion)]
public class Plugin : BaseUnityPlugin
{
    public static AssetBundle bundle;

    private void Awake()
    {
        bundle = AssetUtils.LoadBundle("DCSandbox.Assets.sandbox");
        GorillaTagger.OnPlayerSpawned(PlayerSpawned);
    }

    private void PlayerSpawned()
    {
        new GameObject("DCSandbox", typeof(DebugGUI));
    }
}

public static class Constants
{
    public const string
        PluginName = "DCSandbox",
        PluginVersion = "0.0.1",
        Author = "developercody";

    public const string GUID = $"net.{Author}.{PluginName}";
}