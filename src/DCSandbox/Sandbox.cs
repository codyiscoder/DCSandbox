using DCSandbox.Scripts;
using DCSandbox.Tools;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace DCSandbox;

public class Sandbox
{
    public string Name = "Unnamed";
    public bool HasRigidBody;
    public float Mass = 1f;
    public PrimitiveType? Primitive;
    public GameObject Prefab;
    public Vector3 Scale = Vector3.one;

    public Type Script;
    public Action<GameObject> Configure;
    public string Type = "objects";

    public Shader Shader = Shader.Find("GorillaTag/UberShader");
    public Color Color = new(.1f, .1f, .1f);
}

public static class SandboxItems
{
    private static Sandbox Primitive(
        string name,
        PrimitiveType primitive,
        Vector3 scale,
        Color color,
        bool hasRigidBody = true,
        float mass = 1f)
    {
        return new Sandbox
        {
            Name = name,
            Primitive = primitive,
            Scale = scale,
            Color = color,
            HasRigidBody = hasRigidBody,
            Mass = mass
        };
    }

    private static Sandbox Prop(
        string name,
        string prefab,
        Vector3 scale,
        Type script = null,
        Action<GameObject> configure = null,
        bool hasRigidBody = true,
        float mass = 1f)
    {
        return new Sandbox
        {
            Name = name,
            Prefab = DCAssetUtils.Load<GameObject>(Plugin.bundle, prefab),
            Script = script,
            Scale = scale,
            Configure = configure,
            HasRigidBody = hasRigidBody,
            Mass = mass,
            Type = "objects"
        };
    }

    private static Sandbox Weapon(
        string name,
        string prefab,
        Vector3 scale,
        Type script = null,
        Action<GameObject> configure = null,
        bool hasRigidBody = true,
        float mass = 1f)
    {
        return new Sandbox
        {
            Name = name,
            Prefab = DCAssetUtils.Load<GameObject>(Plugin.bundle, prefab),
            Script = script,
            Scale = scale,
            Configure = configure,
            HasRigidBody = hasRigidBody,
            Mass = mass,
            Type = "weapons"
        };
    }

    public static List<Sandbox> Items = new()
    {
        Primitive("Cube", PrimitiveType.Cube, Vector3.one * .8f, new(.1f, .1f, .1f)),
        Primitive("Sphere", PrimitiveType.Sphere, Vector3.one * .8f, Color.blue),
        Primitive("Capsule", PrimitiveType.Capsule, Vector3.one * .8f, Color.yellow),
        Primitive("Cylinder", PrimitiveType.Cylinder, Vector3.one * .8f, Color.green),

        Prop("Shed", "shed", Vector3.one * 100, hasRigidBody: true, mass: 10f),

        Weapon("Nuke", "Nuke", Vector3.one, typeof(BombScript)),
        Weapon("Landmine", "Landmine", Vector3.one * 20, typeof(BombScript), obj => obj.GetComponent<BombScript>().isIfTouch = true),
        Weapon("C4", "C4", Vector3.one * 50, typeof(BombScript)),
        Weapon("Revolver", "revolver", Vector3.one * 1.5f, typeof(GunScript)),
        Weapon("Sword", "sword", Vector3.one * 5, typeof(SwordScript))
    };
}