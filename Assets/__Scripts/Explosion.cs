using UnityEngine;
using System.Collections;

/// <summary>
/// Creates a procedural explosion effect using particle systems
/// Randomizes particle count, colors, and sizes for variety
/// </summary>
public class Explosion : MonoBehaviour
{
    [Header("Explosion Settings")]
    public float duration = 1.5f;
    public float minParticles = 30;
    public float maxParticles = 60;
    public float particleSpeed = 5f;
    public float particleLifetime = 1.2f;

    [Header("Color Themes")]
    public Color[] explosionColors = new Color[]
    {
        new Color(1f, 0.5f, 0f),    // Orange
        new Color(1f, 0.8f, 0f),    // Yellow-orange
        new Color(1f, 0.3f, 0f),    // Red-orange
        new Color(1f, 1f, 0.5f),    // Yellow
        new Color(0.8f, 0.2f, 0f)   // Dark red
    };

    public static void CreateExplosion(Vector3 position, float size = 1f, Enemy enemyRef = null)
    {
        GameObject explosionGO = new GameObject("Explosion");
        explosionGO.transform.position = position;

        Explosion explosion = explosionGO.AddComponent<Explosion>();
        explosion.GenerateExplosion(size);

        // Play explosion sound based on enemy type
        if (ExplosionAudioManager.S != null && enemyRef != null)
        {
            ExplosionAudioManager.S.PlayExplosion(enemyRef);
        }
    }

    void GenerateExplosion(float size)
    {
        // Create particle system
        ParticleSystem ps = gameObject.AddComponent<ParticleSystem>();

        // Stop the system immediately to allow configuration
        ps.Stop();

        ParticleSystemRenderer renderer = GetComponent<ParticleSystemRenderer>();

        // Configure main module
        var main = ps.main;
        main.startLifetime = particleLifetime;
        main.startSpeed = particleSpeed * size;
        main.startSize = new ParticleSystem.MinMaxCurve(0.1f * size, 0.3f * size);
        main.maxParticles = (int)maxParticles;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.duration = duration;
        main.loop = false;

        // Randomize color scheme - pick 2-3 colors from the palette
        int colorCount = Random.Range(2, 4);
        Gradient gradient = new Gradient();
        GradientColorKey[] colorKeys = new GradientColorKey[colorCount];
        GradientAlphaKey[] alphaKeys = new GradientAlphaKey[3];

        for (int i = 0; i < colorCount; i++)
        {
            Color randomColor = explosionColors[Random.Range(0, explosionColors.Length)];
            colorKeys[i] = new GradientColorKey(randomColor, i / (float)(colorCount - 1));
        }

        alphaKeys[0] = new GradientAlphaKey(1f, 0f);
        alphaKeys[1] = new GradientAlphaKey(0.8f, 0.5f);
        alphaKeys[2] = new GradientAlphaKey(0f, 1f);

        gradient.SetKeys(colorKeys, alphaKeys);
        main.startColor = new ParticleSystem.MinMaxGradient(gradient);

        // Configure emission - burst all at once
        var emission = ps.emission;
        emission.rateOverTime = 0;
        int particleCount = Random.Range((int)minParticles, (int)maxParticles);
        emission.SetBursts(new ParticleSystem.Burst[]
        {
            new ParticleSystem.Burst(0f, particleCount)
        });

        // Shape - sphere explosion
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.1f * size;
        shape.radiusThickness = 0f; // Emit from surface

        // Velocity over lifetime - particles slow down
        var velocityOverLifetime = ps.velocityOverLifetime;
        velocityOverLifetime.enabled = true;
        velocityOverLifetime.speedModifier = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.2f));

        // Size over lifetime - particles shrink
        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

        // Renderer settings
        renderer.material = new Material(Shader.Find("Particles/Standard Unlit"));
        renderer.material.SetColor("_Color", Color.white);
        renderer.renderMode = ParticleSystemRenderMode.Billboard;

        // Add some debris particles (larger, fewer)
        CreateDebrisParticles(size);

        // Play the explosion
        ps.Play();

        // Destroy after explosion completes
        Destroy(gameObject, duration + particleLifetime);
    }

    void CreateDebrisParticles(float size)
    {
        GameObject debrisGO = new GameObject("ExplosionDebris");
        debrisGO.transform.SetParent(transform);
        debrisGO.transform.localPosition = Vector3.zero;

        ParticleSystem debris = debrisGO.AddComponent<ParticleSystem>();

        // Stop the system immediately to allow configuration
        debris.Stop();

        ParticleSystemRenderer renderer = debrisGO.GetComponent<ParticleSystemRenderer>();

        var main = debris.main;
        main.startLifetime = particleLifetime * 1.5f;
        main.startSpeed = particleSpeed * size * 0.7f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.2f * size, 0.5f * size);
        main.maxParticles = 20;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.duration = duration;
        main.loop = false;

        // Darker colors for debris
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color(0.3f, 0.3f, 0.3f),
            new Color(0.6f, 0.4f, 0.2f)
        );

        var emission = debris.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[]
        {
            new ParticleSystem.Burst(0f, Random.Range(8, 15))
        });

        var shape = debris.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.1f * size;

        // Add rotation to debris
        var rotationOverLifetime = debris.rotationOverLifetime;
        rotationOverLifetime.enabled = true;
        rotationOverLifetime.z = new ParticleSystem.MinMaxCurve(-360f, 360f);

        renderer.material = new Material(Shader.Find("Particles/Standard Unlit"));
        renderer.renderMode = ParticleSystemRenderMode.Billboard;

        debris.Play();
    }
}
