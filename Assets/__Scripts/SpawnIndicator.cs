using UnityEngine;
using System.Collections;

/// <summary>
/// Visual indicator that shows where an enemy is about to spawn
/// Appears at the top edge of the screen, pulses/blinks, then fades out
/// </summary>
public class SpawnIndicator : MonoBehaviour
{
    [Header("Visual Settings")]
    public Color warningColor = new Color(1f, 0f, 0f, 0.7f); // Red with transparency
    public float blinkSpeed = 8f; // How fast it blinks (Hz)
    public float indicatorDuration = 0.8f; // How long indicator shows before spawn
    public float fadeOutDuration = 0.3f; // How long fade out takes

    [Header("Size")]
    public float indicatorSize = 0.5f; // Radius of the indicator circle

    private Material mat;
    private Renderer rend;
    private float spawnTime;
    private float createTime;
    private bool fadingOut = false;

    void Awake()
    {
        createTime = Time.time;
        spawnTime = createTime + indicatorDuration;

        // Get or create renderer
        rend = GetComponent<Renderer>();
        if (rend != null)
        {
            // Create material instance
            mat = new Material(Shader.Find("Sprites/Default"));
            mat.color = warningColor;
            rend.material = mat;
        }
    }

    void Update()
    {
        if (fadingOut)
        {
            // Fade out
            float fadeProgress = (Time.time - spawnTime) / fadeOutDuration;
            if (fadeProgress >= 1f)
            {
                Destroy(gameObject);
                return;
            }

            Color currentColor = warningColor;
            currentColor.a = warningColor.a * (1f - fadeProgress);
            if (mat != null) mat.color = currentColor;
        }
        else
        {
            // Blink effect using sine wave
            float blinkPhase = Mathf.Sin(Time.time * blinkSpeed * Mathf.PI * 2f);
            float alpha = Mathf.Lerp(0.3f, 1f, (blinkPhase + 1f) / 2f); // Map -1...1 to 0.3...1

            Color currentColor = warningColor;
            currentColor.a = warningColor.a * alpha;
            if (mat != null) mat.color = currentColor;

            // Check if it's time to start fading out
            if (Time.time >= spawnTime)
            {
                fadingOut = true;
            }
        }
    }

    /// <summary>
    /// Create a spawn indicator at the specified position
    /// </summary>
    public static GameObject Create(Vector3 spawnPosition, float warningTime = 0.8f)
    {
        // Create a simple sphere primitive
        GameObject indicator = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        indicator.name = "SpawnIndicator";
        indicator.layer = LayerMask.NameToLayer("Default"); // Non-interactive layer

        // Remove collider - purely visual
        Collider col = indicator.GetComponent<Collider>();
        if (col != null) Destroy(col);

        // Position at spawn location
        indicator.transform.position = spawnPosition;
        indicator.transform.localScale = Vector3.one * 0.5f; // Small indicator

        // Add the SpawnIndicator component
        SpawnIndicator script = indicator.AddComponent<SpawnIndicator>();
        script.indicatorDuration = warningTime;

        return indicator;
    }

    void OnDestroy()
    {
        // Clean up material
        if (mat != null)
        {
            Destroy(mat);
        }
    }
}
