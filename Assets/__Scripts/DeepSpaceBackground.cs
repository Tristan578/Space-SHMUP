using UnityEngine;

/// <summary>
/// Procedurally generates a deep-space parallax background using particle system
/// Creates multiple layers of stars with different speeds and sizes
/// Attach to a GameObject in the scene and it will auto-configure
/// </summary>
public class DeepSpaceBackground : MonoBehaviour
{
    [Header("Star Field Settings")]
    [Tooltip("Number of star particles")]
    public int starCount = 500;

    [Tooltip("Minimum star size")]
    public float minStarSize = 0.05f;

    [Tooltip("Maximum star size")]
    public float maxStarSize = 0.3f;

    [Tooltip("Vertical scroll speed (parallax effect)")]
    public float scrollSpeed = 2f;

    [Tooltip("Width of the star field")]
    public float fieldWidth = 30f;

    [Tooltip("Height of the star field")]
    public float fieldHeight = 40f;

    [Tooltip("Z-depth range for stars (closer to camera = smaller Z)")]
    public float minDepth = 0.1f;

    [Tooltip("Z-depth range for stars (farther from camera = larger Z)")]
    public float maxDepth = 5f;

    [Header("Colors")]
    [Tooltip("Star color palette")]
    public Color[] starColors = new Color[]
    {
        new Color(1f, 1f, 1f, 1f),      // White
        new Color(0.7f, 0.8f, 1f, 1f),  // Blue-white
        new Color(1f, 0.9f, 0.7f, 1f),  // Yellow-white
        new Color(0.8f, 0.8f, 1f, 1f),  // Pale blue
        new Color(1f, 0.7f, 0.7f, 1f)   // Red-white
    };

    [Header("Nebula Effect")]
    [Tooltip("Enable nebula cloud effect")]
    public bool enableNebula = true;

    [Tooltip("Number of nebula particles")]
    public int nebulaCount = 50;

    [Tooltip("Nebula color")]
    public Color nebulaColor = new Color(0.3f, 0.1f, 0.5f, 0.3f); // Purple

    private ParticleSystem starParticleSystem;
    private ParticleSystem nebulaParticleSystem;

    void Start()
    {
        // Update camera background
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            // Change from solid color to skybox or transparent
            mainCam.clearFlags = CameraClearFlags.SolidColor;
            mainCam.backgroundColor = new Color(0.02f, 0.02f, 0.05f, 1f); // Very dark blue-black
            Debug.Log($"DeepSpaceBackground: Camera background set to dark blue. Far plane: {mainCam.farClipPlane}, Near plane: {mainCam.nearClipPlane}, Ortho: {mainCam.orthographic}");
        }

        Debug.Log($"DeepSpaceBackground: Creating star field at position {transform.position}");

        // For orthographic cameras, use sprite-based stars instead
        if (mainCam != null && mainCam.orthographic)
        {
            CreateSimpleStars();
        }
        else
        {
            CreateStarField();
        }

        if (enableNebula)
        {
            CreateNebulaEffect();
        }
    }

    void CreateSimpleStars()
    {
        Debug.Log("Creating simple sprite-based stars for orthographic camera");

        // Get camera bounds for proper coverage
        Camera cam = Camera.main;
        float camHeight = cam.orthographicSize * 2f;
        float camWidth = camHeight * cam.aspect;

        Debug.Log($"Camera bounds: Width={camWidth}, Height={camHeight}");

        for (int i = 0; i < starCount; i++)
        {
            GameObject star = GameObject.CreatePrimitive(PrimitiveType.Quad);
            star.name = $"Star_{i}";
            star.transform.SetParent(transform);

            // Random position covering full camera view
            float x = Random.Range(-camWidth / 2f, camWidth / 2f);
            float y = Random.Range(-camHeight / 2f, camHeight / 2f);
            float z = Random.Range(minDepth, maxDepth);

            star.transform.position = new Vector3(x, y, z);

            // Random size
            float size = Random.Range(minStarSize, maxStarSize);
            star.transform.localScale = Vector3.one * size;

            // Random color
            Color color = starColors[Random.Range(0, starColors.Length)];
            Renderer rend = star.GetComponent<Renderer>();
            rend.material = new Material(Shader.Find("Unlit/Color"));
            rend.material.color = color;

            // Add scrolling behavior
            SimpleStarScroll scroll = star.AddComponent<SimpleStarScroll>();
            scroll.scrollSpeed = scrollSpeed * (size / maxStarSize);
            scroll.wrapHeight = camHeight;
            scroll.wrapWidth = camWidth;
        }
    }

    void CreateStarField()
    {
        // Create star particle system
        GameObject starGO = new GameObject("StarField");
        starGO.transform.SetParent(transform);
        starGO.transform.localPosition = Vector3.zero;

        starParticleSystem = starGO.AddComponent<ParticleSystem>();
        var main = starParticleSystem.main;
        main.startLifetime = Mathf.Infinity;
        main.startSpeed = 0;
        main.maxParticles = starCount;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        // Emission
        var emission = starParticleSystem.emission;
        emission.rateOverTime = 0;

        // Shape
        var shape = starParticleSystem.shape;
        shape.enabled = false;

        // Renderer
        var renderer = starParticleSystem.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.sortingOrder = -100; // Render behind everything

        // Create material with unlit shader
        Material starMat = new Material(Shader.Find("Particles/Standard Unlit"));
        starMat.EnableKeyword("_EMISSION");
        starMat.SetColor("_EmissionColor", Color.white);
        renderer.material = starMat;

        // Manually emit particles
        EmitStars();

        // Add velocity for scrolling
        var velocityModule = starParticleSystem.velocityOverLifetime;
        velocityModule.enabled = true;
        velocityModule.space = ParticleSystemSimulationSpace.World;
        velocityModule.y = -scrollSpeed;

        Debug.Log($"DeepSpaceBackground: Created {starCount} stars. ParticleSystem active: {starParticleSystem.gameObject.activeSelf}");
    }

    void EmitStars()
    {
        ParticleSystem.Particle[] particles = new ParticleSystem.Particle[starCount];

        for (int i = 0; i < starCount; i++)
        {
            // Random position with depth variation
            float zDepth = Random.Range(minDepth, maxDepth);

            Vector3 position = new Vector3(
                Random.Range(-fieldWidth / 2f, fieldWidth / 2f),
                Random.Range(-fieldHeight / 2f, fieldHeight / 2f),
                zDepth // Random depth - stars at different Z positions
            );

            // Random size (larger stars are brighter)
            float size = Random.Range(minStarSize, maxStarSize);

            // Larger stars twinkle less, smaller stars twinkle more
            float twinkle = Mathf.Lerp(1f, 0.5f, size / maxStarSize);

            // Random color
            Color color = starColors[Random.Range(0, starColors.Length)];
            color.a = Random.Range(0.5f, 1f);

            particles[i].position = position;
            particles[i].startSize = size;
            particles[i].startColor = color;
            particles[i].remainingLifetime = Mathf.Infinity;

            // Set velocity for parallax (closer/larger stars move faster)
            float parallaxSpeed = scrollSpeed * (size / maxStarSize) * Random.Range(0.8f, 1.2f);
            particles[i].velocity = new Vector3(0, -parallaxSpeed, 0);
        }

        starParticleSystem.SetParticles(particles, starCount);
        Debug.Log($"DeepSpaceBackground: Set {starCount} star particles. First star at {particles[0].position}");
    }

    void CreateNebulaEffect()
    {
        // Create nebula particle system
        GameObject nebulaGO = new GameObject("Nebula");
        nebulaGO.transform.SetParent(transform);
        nebulaGO.transform.localPosition = Vector3.zero;

        nebulaParticleSystem = nebulaGO.AddComponent<ParticleSystem>();
        var main = nebulaParticleSystem.main;
        main.startLifetime = Mathf.Infinity;
        main.startSpeed = 0;
        main.startSize = new ParticleSystem.MinMaxCurve(2f, 5f);
        main.maxParticles = nebulaCount;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        // Emission
        var emission = nebulaParticleSystem.emission;
        emission.rateOverTime = 0;

        // Renderer
        var renderer = nebulaParticleSystem.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.sortingOrder = -110; // Render behind stars

        Material nebulaMat = new Material(Shader.Find("Particles/Standard Unlit"));
        nebulaMat.SetColor("_Color", nebulaColor);
        nebulaMat.EnableKeyword("_ALPHABLEND_ON");
        renderer.material = nebulaMat;

        // Manually emit nebula clouds
        EmitNebula();

        // Add slow velocity
        var velocityModule = nebulaParticleSystem.velocityOverLifetime;
        velocityModule.enabled = true;
        velocityModule.space = ParticleSystemSimulationSpace.World;
        velocityModule.y = -scrollSpeed * 0.3f; // Slower than stars
    }

    void EmitNebula()
    {
        ParticleSystem.Particle[] particles = new ParticleSystem.Particle[nebulaCount];

        for (int i = 0; i < nebulaCount; i++)
        {
            Vector3 position = new Vector3(
                Random.Range(-fieldWidth / 2f, fieldWidth / 2f),
                Random.Range(-fieldHeight / 2f, fieldHeight / 2f),
                Random.Range(maxDepth, maxDepth + 5f) // Behind the stars
            );

            particles[i].position = position;
            particles[i].startSize = Random.Range(2f, 5f);
            particles[i].startColor = nebulaColor;
            particles[i].remainingLifetime = Mathf.Infinity;
            particles[i].velocity = new Vector3(0, -scrollSpeed * 0.3f, 0);
        }

        nebulaParticleSystem.SetParticles(particles, nebulaCount);
    }

    void Update()
    {
        // Wrap particles when they go off screen
        WrapParticles(starParticleSystem, starCount);
        if (enableNebula && nebulaParticleSystem != null)
        {
            WrapParticles(nebulaParticleSystem, nebulaCount);
        }
    }

    void WrapParticles(ParticleSystem ps, int count)
    {
        if (ps == null) return;

        ParticleSystem.Particle[] particles = new ParticleSystem.Particle[count];
        int numParticles = ps.GetParticles(particles);

        for (int i = 0; i < numParticles; i++)
        {
            // If particle goes below screen, wrap to top
            if (particles[i].position.y < -fieldHeight / 2f)
            {
                Vector3 pos = particles[i].position;
                pos.y = fieldHeight / 2f;
                particles[i].position = pos;
            }
        }

        ps.SetParticles(particles, numParticles);
    }

    void OnValidate()
    {
        // Update in editor when values change
        if (Application.isPlaying && starParticleSystem != null)
        {
            var velocityModule = starParticleSystem.velocityOverLifetime;
            velocityModule.y = -scrollSpeed;

            if (nebulaParticleSystem != null)
            {
                var nebulaVelocityModule = nebulaParticleSystem.velocityOverLifetime;
                nebulaVelocityModule.y = -scrollSpeed * 0.3f;
            }
        }
    }
}
