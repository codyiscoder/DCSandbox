using UnityEngine;

namespace DCSandbox.Scripts;

public static class ParticleEffects
{
    public static ParticleSystem Create(
        Vector3 position,
        Color? color = null,

        float startSize = 0.3f,
        float endSize = 0f,
        float startLifetime = 0.4f,
        int count = 100,
        int maxParticles = 100,
        float speed = 10f,
        float endSpeedMultiplier = 0f,

        Vector3? direction = null,
        float directionRandomness = 1f,
        float gravity = 0f,

        ParticleSystemShapeType shapeType = ParticleSystemShapeType.Sphere,

        float radius = 0.5f,
        float duration = 1f,

        bool loop = false,
        bool fadeOut = true,

        bool shrinkOverLifetime = true,
        bool slowDownOverLifetime = true,

        bool noise = false,
        float noiseStrength = 1f,

        Shader shader = null,
        Material material = null,

        string objectName = "Particle",
        Transform parent = null
    )
    {
        shader ??= Shader.Find("GorillaTag/UberShader");

        GameObject effectObject = new GameObject(objectName);
        effectObject.transform.position = position;

        if (parent != null)
            effectObject.transform.SetParent(parent);

        ParticleSystem particles = effectObject.AddComponent<ParticleSystem>();

        var main = particles.main;

        main.loop = loop;
        main.playOnAwake = false;
        main.duration = duration;
        main.startLifetime = startLifetime;
        main.startSpeed = speed;
        main.startSize = startSize;
        main.maxParticles = maxParticles;
        main.gravityModifier = gravity;

        if (color.HasValue)
            main.startColor = color.Value;

        var emission = particles.emission;

        emission.enabled = true;
        emission.rateOverTime = 0;
        emission.rateOverDistance = 0;

        emission.SetBursts(new[]
        {
            new ParticleSystem.Burst(
                0f,
                (short)Mathf.Clamp(count, 0, short.MaxValue)
            )
        });

        var shape = particles.shape;

        shape.enabled = true;
        shape.shapeType = shapeType;
        shape.radius = radius;
        shape.randomDirectionAmount = directionRandomness;

        if (direction.HasValue && direction.Value != Vector3.zero)
        {
            effectObject.transform.rotation =
                Quaternion.LookRotation(direction.Value.normalized);
        }

        if (fadeOut && color.HasValue)
        {
            var colorOverLifetime = particles.colorOverLifetime;

            colorOverLifetime.enabled = true;

            Gradient gradient = new Gradient();

            gradient.SetKeys(
                new[]
                {
                    new GradientColorKey(color.Value, 0f),
                    new GradientColorKey(color.Value, 0.7f),
                    new GradientColorKey(color.Value, 1f)
                },
                new[]
                {
                    new GradientAlphaKey(color.Value.a, 0f),
                    new GradientAlphaKey(color.Value.a, 0.7f),
                    new GradientAlphaKey(0f, 1f)
                }
            );

            colorOverLifetime.color = gradient;
        }

        if (shrinkOverLifetime)
        {
            var sizeOverLifetime = particles.sizeOverLifetime;

            sizeOverLifetime.enabled = true;

            float endSizeMultiplier =
                startSize > 0f
                    ? Mathf.Max(0f, endSize / startSize)
                    : 0f;

            AnimationCurve sizeCurve = new AnimationCurve(
                new Keyframe(0f, 1f),
                new Keyframe(0.7f, 1f),
                new Keyframe(1f, endSizeMultiplier)
            );

            sizeOverLifetime.size =
                new ParticleSystem.MinMaxCurve(1f, sizeCurve);
        }

        if (slowDownOverLifetime)
        {
            var limitVelocity = particles.limitVelocityOverLifetime;

            limitVelocity.enabled = true;
            limitVelocity.space = ParticleSystemSimulationSpace.World;

            limitVelocity.limit =
                new ParticleSystem.MinMaxCurve(
                    speed,
                    speed * Mathf.Clamp01(endSpeedMultiplier)
                );
        }

        if (noise)
        {
            var noiseModule = particles.noise;

            noiseModule.enabled = true;
            noiseModule.strength = noiseStrength;
            noiseModule.frequency = 0.5f;
            noiseModule.scrollSpeed = 0.5f;
        }

        ParticleSystemRenderer renderer =
            effectObject.GetComponent<ParticleSystemRenderer>();

        if (renderer != null)
        {
            if (material != null)
            {
                renderer.material = material;
            }
            else if (shader != null)
            {
                Material newMaterial = new Material(shader);

                if (color.HasValue)
                    newMaterial.color = color.Value;

                renderer.material = newMaterial;
            }
        }

        particles.Play();

        if (!loop)
        {
            float destroyTime =
                duration +
                startLifetime +
                0.2f;

            Object.Destroy(effectObject, destroyTime);
        }

        return particles;
    }
}