using System.IO;
using System.Reflection;
using UnityEngine;

namespace DCSandbox;

public static class AssetUtils
{
    public static AssetBundle LoadBundle(string resourceName)
    {
        using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);

        if (stream == null)
            return null;

        using MemoryStream memoryStream = new();
        stream.CopyTo(memoryStream);

        return AssetBundle.LoadFromMemory(memoryStream.ToArray());
    }

    public static T Load<T>(AssetBundle bundle, string assetName) where T : Object => bundle.LoadAsset<T>(assetName);
}