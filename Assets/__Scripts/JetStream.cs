using UnityEngine;

/// <summary>
/// Procedural jetstream effect that extends/retracts based on ship movement
/// Attaches to the hero ship and creates visual thrust trails
/// </summary>
public class JetStream : MonoBehaviour
{
    [Header("Jetstream Settings")]
    public float maxEmissionRate = 100f;   // Maximum particles per second
    public float particleLifetime = 0.8f;  // How long particles last
    public float particleSpeed = 5f;       // Initial particle speed
    public float particleSize = 0.3f;      // Size of smoke particles
    public Color smokeColor = new Color(0.8f, 0.8f, 0.9f, 0.6f); // Light gray-blue smoke

    [Header("Dynamic")]
    private float currentEmissionRate = 0f;
    private ParticleSystem leftJet;
    private ParticleSystem rightJet;
    private Vector3 lastPosition;
    private float lastVerticalVelocity = 0f;

    void Start()
    {
        lastPosition = transform.position;

        // Create left jetstream
        leftJet = CreateJetStreamParticles("LeftJetStream", new Vector3(-0.3f, -0.2f, 0f));

        // Create right jetstream
        rightJet = CreateJetStreamParticles("RightJetStream", new Vector3(0.3f, -0.2f, 0f));

        // Debug.Log("JetStream particle systems created");
    }

    ParticleSystem CreateJetStreamParticles(string name, Vector3 localPosition)
    {
        GameObject jetGO = new GameObject(name);
        jetGO.transform.parent = transform;
        jetGO.transform.localPosition = localPosition;

        ParticleSystem ps = jetGO.AddComponent<ParticleSystem>();

        // Main module
        var main = ps.main;
        main.startLifetime = particleLifetime;
        main.startSpeed = particleSpeed;
        main.startSize = new ParticleSystem.MinMaxCurve(particleSize * 0.8f, particleSize * 1.2f);
        main.startColor = smokeColor;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 200;

        // Emission module
        var emission = ps.emission;
        emission.rateOverTime = 0; // We'll control this dynamically

        // Shape module - cone pointing downward
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 10f; // Narrow cone
        shape.radius = 0.05f;
        shape.rotation = new Vector3(0, 0, 0); // Point down

        // Color over lifetime - fade out
        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(Color.white, 0.0f),
                new GradientColorKey(Color.white, 1.0f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(0.8f, 0.0f),
                new GradientAlphaKey(0.0f, 1.0f)
            }
        );
        colorOverLifetime.color = gradient;

        // Size over lifetime - grow slightly
        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 1.5f));

        // Renderer - try URP shaders
        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.sortingOrder = -1; // Behind ship

        // Create material with URP-compatible shader
        Material particleMat = null;
        string[] urpShaders = {
            "Universal Render Pipeline/Particles/Unlit",
            "Particles/Standard Unlit",
            "Mobile/Particles/Additive",
            "Unlit/Transparent"
        };

        foreach (string shaderName in urpShaders)
        {
            Shader shader = Shader.Find(shaderName);
            if (shader != null)
            {
                particleMat = new Material(shader);
                particleMat.color = smokeColor;
                // Debug.Log($"JetStream using URP shader: {shaderName}");
                break;
            }
        }

        if (particleMat == null)
        {
            // Debug.LogWarning("No URP shader found, creating default material");
            particleMat = new Material(Shader.Find("Standard"));
            particleMat.color = smokeColor;
        }

        renderer.material = particleMat;

        // Debug.Log($"Created {name} particle system");

        return ps;
    }

    void Update()
    {
        // Calculate vertical velocity
        float currentVerticalVelocity = (transform.position.y - lastPosition.y) / Time.deltaTime;
        lastPosition = transform.position;

        // Smooth velocity for less jitter
        lastVerticalVelocity = Mathf.Lerp(lastVerticalVelocity, currentVerticalVelocity, 0.3f);

        // Determine target emission rate based on movement
        float targetEmissionRate;

        if (lastVerticalVelocity > 0.1f)
        {
            // Moving upward - strong thrust
            targetEmissionRate = Mathf.Clamp(lastVerticalVelocity * 30f, 30f, maxEmissionRate);
        }
        else if (lastVerticalVelocity < -0.1f)
        {
            // Moving downward - minimal idle thrust (ship still has engines on)
            targetEmissionRate = 10f;
        }
        else
        {
            // Stationary or moving horizontally - idle thrust
            targetEmissionRate = 15f;
        }

        // Smoothly adjust emission rate
        currentEmissionRate = Mathf.Lerp(currentEmissionRate, targetEmissionRate, 0.1f);

        // Update particle systems
        UpdateParticleSystem(leftJet);
        UpdateParticleSystem(rightJet);
    }

    void UpdateParticleSystem(ParticleSystem ps)
    {
        if (ps == null) return;

        var emission = ps.emission;
        emission.rateOverTime = currentEmissionRate;

        // Always keep playing - jetstream is always active
        if (!ps.isPlaying)
        {
            ps.Play();
        }
    }

    void OnDestroy()
    {
        if (leftJet != null) Destroy(leftJet.gameObject);
        if (rightJet != null) Destroy(rightJet.gameObject);
    }
}
