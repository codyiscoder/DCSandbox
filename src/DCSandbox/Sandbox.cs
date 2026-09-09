using DCSandbox.Scripts;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace DCSandbox;

public class Sandbox
{
    public string Name = "Unnamed";
    public bool HasRigidBody;
    public PrimitiveType? Primitive;
    public GameObject Prefab;
    public Type script;
    public string type = "objects";

    public Material material;
    public Shader shader = Shader.Find("GorillaTag/UberShader");
    public Color color = new Color(.1f, .1f, .1f);
}

public static class SandboxItems
{
    public static List<Sandbox> Items = new()
    {
        new Sandbox
        {
            Name = "Cube",
            Primitive = PrimitiveType.Cube,
            HasRigidBody = true
        },

        new Sandbox
        {
            Name = "Sphere",
            Primitive = PrimitiveType.Sphere,
            color = Color.blue,
            HasRigidBody = true
        },

        new Sandbox
        {
            Name = "Capsule",
            Primitive = PrimitiveType.Capsule,
            color = Color.yellow,
            HasRigidBody = true
        },

        new Sandbox
        {
            Name = "Cylinder",
            Primitive = PrimitiveType.Cylinder,
            color = Color.green,
            HasRigidBody = true,
        },

        new Sandbox
        {
            Name = "Nuke",
            Prefab = AssetUtils.Load<GameObject>(Plugin.bundle, "Nuke"),
            HasRigidBody = true,
            script = typeof(NukeScript),
            type = "weapons"
        },

        // fix ROT
        new Sandbox
        {
            Name = "Revolver",
            Prefab = AssetUtils.Load<GameObject>(Plugin.bundle, "revolver"),
            script = typeof(RevolverScript),
            type = "weapons"
        },
    };
}