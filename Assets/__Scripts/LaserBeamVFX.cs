using UnityEngine;

/// <summary>
/// Creates a glowing laser beam visual effect
/// Attach to ProjectileHero prefab for lasers
/// </summary>
[RequireComponent(typeof(LineRenderer))]
public class LaserBeamVFX : MonoBehaviour
{
    [Header("Beam Settings")]
    [Tooltip("Starting width of the laser beam")]
    public float beamWidth = 0.2f;

    [Tooltip("Main beam color (cyan/electric blue)")]
    public Color beamColor = new Color(0f, 1f, 1f, 1f);

    [Tooltip("Core color (white hot center)")]
    public Color coreColor = new Color(1f, 1f, 1f, 1f);

    [Tooltip("Length of the beam")]
    public float beamLength = 0.5f;

    [Tooltip("Pulsing intensity variation")]
    public float pulseIntensity = 0.3f;

    [Tooltip("Pulse speed")]
    public float pulseSpeed = 5f;

    private LineRenderer lineRenderer;
    private Material beamMaterial;
    private float pulseTimer = 0f;

    void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        ConfigureLineRenderer();
    }

    void ConfigureLineRenderer()
    {
        lineRenderer.startWidth = beamWidth;
        lineRenderer.endWidth = beamWidth * 0.8f;
        lineRenderer.positionCount = 2;
        lineRenderer.useWorldSpace = false;

        // Set positions (local space, pointing up)
        lineRenderer.SetPosition(0, Vector3.zero);
        lineRenderer.SetPosition(1, Vector3.up * beamLength);

        // Create gradient for color
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(coreColor, 0.0f),
                new GradientColorKey(beamColor, 0.5f),
                new GradientColorKey(beamColor, 1.0f)
            },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(1.0f, 0.0f),
                new GradientAlphaKey(0.8f, 1.0f)
            }
        );
        lineRenderer.colorGradient = gradient;

        // Material settings
        if (lineRenderer.material != null)
        {
            beamMaterial = lineRenderer.material;
        }
    }

    void Update()
    {
        // Pulsing effect
        pulseTimer += Time.deltaTime * pulseSpeed;
        float pulse = Mathf.Sin(pulseTimer) * pulseIntensity + 1f;

        // Apply pulse to width
        lineRenderer.startWidth = beamWidth * pulse;
        lineRenderer.endWidth = beamWidth * 0.8f * pulse;

        // Apply pulse to material if using custom shader
        if (beamMaterial != null && beamMaterial.HasProperty("_Intensity"))
        {
            beamMaterial.SetFloat("_Intensity", 3f * pulse);
        }
    }

    void OnDestroy()
    {
        // Clean up material instance
        if (beamMaterial != null)
        {
            Destroy(beamMaterial);
        }
    }

    /// <summary>
    /// Update beam length dynamically (useful for charging effects)
    /// </summary>
    public void SetBeamLength(float length)
    {
        beamLength = length;
        lineRenderer.SetPosition(1, Vector3.up * beamLength);
    }
}
