using UnityEngine;

/// <summary>
/// Wind-knife visual effect for mine explosions
/// Creates slashing wind blade particles that spiral outward
/// </summary>
public class WindKnifeExplosion : MonoBehaviour
{
    [Header("Wind Blade Settings")]
    public int bladeCount = 8;
    public float bladeSpeed = 10f;
    public float bladeLifetime = 0.5f;
    public float spiralAngle = 45f; // Degrees of rotation as they expand

    [Header("Visual Settings")]
    public Color bladeColor = new Color(0.5f, 1f, 1f, 0.8f); // Cyan/white
    public float bladeLength = 2f;
    public float bladeWidth = 0.3f;

    [Header("Prefabs")]
    public GameObject bladePrefab; // Simple quad or sprite

    void Start()
    {
        CreateWindBlades();
        Destroy(gameObject, bladeLifetime + 0.1f);
    }

    void CreateWindBlades()
    {
        float angleStep = 360f / bladeCount;

        for (int i = 0; i < bladeCount; i++)
        {
            float angle = i * angleStep;
            CreateBlade(angle);
        }
    }

    void CreateBlade(float initialAngle)
    {
        GameObject blade;

        if (bladePrefab != null)
        {
            blade = Instantiate(bladePrefab, transform.position, Quaternion.identity, transform);
        }
        else
        {
            // Create simple quad if no prefab assigned
            blade = GameObject.CreatePrimitive(PrimitiveType.Quad);
            blade.transform.SetParent(transform);
            blade.transform.position = transform.position;
            Destroy(blade.GetComponent<Collider>()); // No collision needed
        }

        // Setup visual
        Renderer renderer = blade.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material = new Material(Shader.Find("Sprites/Default"));
            renderer.material.color = bladeColor;
        }

        // Scale to blade dimensions
        blade.transform.localScale = new Vector3(bladeWidth, bladeLength, 1f);

        // Initial rotation
        blade.transform.rotation = Quaternion.Euler(0, 0, initialAngle);

        // Add movement component
        WindBlade bladeScript = blade.AddComponent<WindBlade>();
        bladeScript.speed = bladeSpeed;
        bladeScript.initialAngle = initialAngle;
        bladeScript.spiralAngle = spiralAngle;
        bladeScript.lifetime = bladeLifetime;
        bladeScript.startColor = bladeColor;
    }
}

/// <summary>
/// Individual wind blade behavior
/// </summary>
public class WindBlade : MonoBehaviour
{
    public float speed = 10f;
    public float initialAngle = 0f;
    public float spiralAngle = 45f;
    public float lifetime = 0.5f;
    public Color startColor = Color.white;

    private float spawnTime;
    private Renderer bladeRenderer;
    private Material bladeMaterial;

    void Start()
    {
        spawnTime = Time.time;
        bladeRenderer = GetComponent<Renderer>();
        if (bladeRenderer != null)
        {
            bladeMaterial = bladeRenderer.material;
        }
    }

    void Update()
    {
        float elapsed = Time.time - spawnTime;
        float progress = elapsed / lifetime;

        if (progress >= 1f)
        {
            Destroy(gameObject);
            return;
        }

        // Move outward in spiral pattern
        float currentAngle = initialAngle + (spiralAngle * progress);
        float radians = currentAngle * Mathf.Deg2Rad;

        Vector3 direction = new Vector3(Mathf.Cos(radians), Mathf.Sin(radians), 0f);
        transform.position += direction * speed * Time.deltaTime;

        // Rotate blade to face movement direction
        transform.rotation = Quaternion.Euler(0, 0, currentAngle);

        // Fade out
        if (bladeMaterial != null)
        {
            Color fadeColor = startColor;
            fadeColor.a = Mathf.Lerp(startColor.a, 0f, progress);
            bladeMaterial.color = fadeColor;
        }
    }
}
