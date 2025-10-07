using UnityEngine;

/// <summary>
/// Creates a particle trail effect for missile projectiles
/// Attach to ProjectileHero prefab for missiles
/// </summary>
[RequireComponent(typeof(ParticleSystem))]
public class MissileTrailVFX : MonoBehaviour
{
    [Header("References")]
    public MissileData missileData;

    private ParticleSystem ps;
    private ParticleSystem.MainModule mainModule;
    private ParticleSystem.EmissionModule emissionModule;
    private ParticleSystem.ColorOverLifetimeModule colorModule;
    private ParticleSystem.ShapeModule shapeModule;

    void Awake()
    {
        ps = GetComponent<ParticleSystem>();

        if (missileData == null)
        {
            Debug.LogWarning("MissileTrailVFX: No MissileData assigned, using default values");
            return;
        }

        ConfigureParticleSystem();
    }

    void ConfigureParticleSystem()
    {
        // Main module
        mainModule = ps.main;
        mainModule.startLifetime = missileData.particleLifetime;
        mainModule.startSize = missileData.particleSize;
        mainModule.startSpeed = 1f;
        mainModule.simulationSpace = ParticleSystemSimulationSpace.World;
        mainModule.maxParticles = 100;

        // Emission module
        emissionModule = ps.emission;
        emissionModule.rateOverTime = missileData.emissionRate;

        // Color over lifetime
        colorModule = ps.colorOverLifetime;
        colorModule.enabled = true;

        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(missileData.trailColor, 0.0f),
                new GradientColorKey(missileData.trailColorSecondary, 1.0f)
            },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(1.0f, 0.0f),
                new GradientAlphaKey(0.0f, 1.0f)
            }
        );
        colorModule.color = new ParticleSystem.MinMaxGradient(gradient);

        // Shape module - emit from back of missile
        shapeModule = ps.shape;
        shapeModule.shapeType = ParticleSystemShapeType.Cone;
        shapeModule.angle = 15f;
        shapeModule.radius = 0.1f;
        shapeModule.rotation = new Vector3(-90, 0, 0); // Point backward
    }

    void OnValidate()
    {
        // Update in editor when values change
        if (Application.isPlaying && ps != null && missileData != null)
        {
            ConfigureParticleSystem();
        }
    }
}
