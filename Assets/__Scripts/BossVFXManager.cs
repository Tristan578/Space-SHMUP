using UnityEngine;
using System.Collections;

/// <summary>
/// Manages dramatic visual effects during boss battles
/// Red screen pulsing and fiery star particles when Enemy_4 is on screen
/// </summary>
public class BossVFXManager : MonoBehaviour
{
    public static BossVFXManager S; // Singleton

    [Header("Boss Detection")]
    private Enemy_4 activeBoss = null;
    private bool bossVFXActive = false;

    [Header("Red Pulse Effect")]
    public float pulseDuration = 1.5f; // How long one pulse cycle takes
    public Color redTint = new Color(1f, 0.3f, 0.3f, 0.15f); // Red overlay color
    private float pulseTimer = 0f;

    [Header("Camera Overlay")]
    private GameObject overlayQuad;
    private Material overlayMaterial;
    private Renderer overlayRenderer;

    [Header("Star Fire Effect")]
    public Color fireColorStart = new Color(1f, 0.4f, 0f, 1f); // Bright Orange
    public Color fireColorEnd = new Color(1f, 0.1f, 0f, 1f); // Bright Red-Orange
    public Color normalStarColor = Color.white;
    public float fireIntensity = 2.5f; // HDR intensity multiplier
    private ParticleSystem[] allStarSystems;
    private ParticleSystem.MainModule[] starMainModules;
    private Color[] originalStarColors;

    void Awake()
    {
        if (S == null)
        {
            S = this;
        }
        else
        {
            Debug.LogError("BossVFXManager.Awake() - Attempted to assign second BossVFXManager.S!");
            Destroy(gameObject);
        }
    }

    void Start()
    {
        CreateCameraOverlay();
        CacheStarParticleSystems();
    }

    void Update()
    {
        CheckForBoss();

        if (bossVFXActive)
        {
            UpdateRedPulse();
            UpdateStarFireEffect();
        }
    }

    /// <summary>
    /// Check if Enemy_4 is alive and on screen
    /// </summary>
    void CheckForBoss()
    {
        // Find active boss if we don't have one cached
        if (activeBoss == null)
        {
            Enemy_4[] bosses = FindObjectsByType<Enemy_4>(FindObjectsSortMode.None);
            if (bosses.Length > 0)
            {
                // Get first boss that's on screen
                foreach (Enemy_4 boss in bosses)
                {
                    BoundsCheck bc = boss.GetComponent<BoundsCheck>();
                    if (bc != null && bc.isOnScreen)
                    {
                        activeBoss = boss;
                        StartBossVFX();
                        break;
                    }
                }
            }
        }
        else
        {
            // Check if cached boss is still alive and on screen
            if (activeBoss == null || !activeBoss.gameObject.activeInHierarchy)
            {
                StopBossVFX();
            }
            else
            {
                BoundsCheck bc = activeBoss.GetComponent<BoundsCheck>();
                if (bc != null && !bc.isOnScreen)
                {
                    // Boss went off screen temporarily
                    StopBossVFX();
                }
            }
        }
    }

    /// <summary>
    /// Start boss VFX
    /// </summary>
    void StartBossVFX()
    {
        if (bossVFXActive) return;

        bossVFXActive = true;
        pulseTimer = 0f;

        if (overlayQuad != null)
        {
            overlayQuad.SetActive(true);
        }

        // Play boss battle music
        if (MusicManager.S != null)
        {
            MusicManager.S.PlayBossMusic();
        }

        Debug.Log("★★★ BOSS BATTLE VFX ACTIVATED ★★★");
    }

    /// <summary>
    /// Stop boss VFX
    /// </summary>
    void StopBossVFX()
    {
        if (!bossVFXActive) return;

        bossVFXActive = false;
        activeBoss = null;

        // Hide overlay
        if (overlayQuad != null)
        {
            overlayQuad.SetActive(false);
        }

        // Reset star colors
        ResetStarColors();

        // Resume level music
        if (MusicManager.S != null)
        {
            MusicManager.S.StopBossMusic();
        }

        Debug.Log("Boss Battle VFX Deactivated");
    }

    /// <summary>
    /// Create fullscreen quad overlay for red pulse effect
    /// </summary>
    void CreateCameraOverlay()
    {
        Camera mainCam = Camera.main;
        if (mainCam == null)
        {
            Debug.LogError("BossVFXManager: No main camera found!");
            return;
        }

        // Create quad that covers the screen
        overlayQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        overlayQuad.name = "_BossOverlay";
        Destroy(overlayQuad.GetComponent<Collider>()); // Remove collider

        // Parent to camera so it moves with camera
        overlayQuad.transform.SetParent(mainCam.transform);

        // Position in front of camera (close to near plane)
        float zDistance = mainCam.nearClipPlane + 0.5f;
        overlayQuad.transform.localPosition = new Vector3(0, 0, zDistance);
        overlayQuad.transform.localRotation = Quaternion.identity;

        // Scale to cover screen - works for ORTHOGRAPHIC camera
        float height = mainCam.orthographicSize * 2f;
        float width = height * mainCam.aspect;
        overlayQuad.transform.localScale = new Vector3(width, height, 1f);

        Debug.Log($"BossVFXManager: Created overlay quad - size: {width}x{height} at z={zDistance}");

        // Create transparent material
        overlayRenderer = overlayQuad.GetComponent<Renderer>();
        overlayMaterial = new Material(Shader.Find("Sprites/Default"));
        overlayMaterial.color = new Color(1f, 0f, 0f, 0f); // Start transparent
        overlayRenderer.material = overlayMaterial;
        overlayRenderer.sortingOrder = 100; // Render on top

        // Start disabled
        overlayQuad.SetActive(false);
    }

    /// <summary>
    /// Update red pulse effect (fade in/out)
    /// </summary>
    void UpdateRedPulse()
    {
        if (overlayMaterial == null) return;

        pulseTimer += Time.deltaTime;

        // Sine wave pulse (0 to 1 to 0)
        float pulsePhase = (pulseTimer % pulseDuration) / pulseDuration;
        float intensity = Mathf.Sin(pulsePhase * Mathf.PI); // 0 -> 1 -> 0

        // Apply to overlay alpha
        Color currentColor = redTint;
        currentColor.a = redTint.a * intensity;
        overlayMaterial.color = currentColor;
    }

    /// <summary>
    /// Cache all star particle systems in the scene
    /// </summary>
    void CacheStarParticleSystems()
    {
        // Find the _Background GameObject which contains star particle systems
        GameObject background = GameObject.Find("_Background");
        if (background != null)
        {
            allStarSystems = background.GetComponentsInChildren<ParticleSystem>();

            if (allStarSystems.Length > 0)
            {
                starMainModules = new ParticleSystem.MainModule[allStarSystems.Length];
                originalStarColors = new Color[allStarSystems.Length];

                for (int i = 0; i < allStarSystems.Length; i++)
                {
                    starMainModules[i] = allStarSystems[i].main;

                    // Store original color
                    var colorOverLifetime = starMainModules[i].startColor;
                    if (colorOverLifetime.mode == ParticleSystemGradientMode.Color)
                    {
                        originalStarColors[i] = colorOverLifetime.color;
                    }
                    else
                    {
                        originalStarColors[i] = Color.white;
                    }
                }

                Debug.Log($"BossVFXManager cached {allStarSystems.Length} star particle systems");
            }
            else
            {
                Debug.LogWarning("BossVFXManager: No particle systems found in _Background");
            }
        }
        else
        {
            Debug.LogWarning("BossVFXManager: _Background GameObject not found. Star fire effect disabled.");
        }
    }

    /// <summary>
    /// Update star fire effect (gradient between orange and red)
    /// </summary>
    void UpdateStarFireEffect()
    {
        if (allStarSystems == null || allStarSystems.Length == 0) return;

        // Pulse between fire colors with sine wave for more dramatic effect
        float pulsePhase = (pulseTimer % pulseDuration) / pulseDuration;
        float sineWave = Mathf.Sin(pulsePhase * Mathf.PI * 2f); // -1 to 1
        float t = (sineWave + 1f) * 0.5f; // Convert to 0 to 1

        Color fireColor = Color.Lerp(fireColorStart, fireColorEnd, t);

        // Boost intensity for visibility (HDR color)
        fireColor.r *= fireIntensity;
        fireColor.g *= fireIntensity;
        fireColor.b *= fireIntensity;

        // Apply to all star systems
        for (int i = 0; i < allStarSystems.Length; i++)
        {
            if (allStarSystems[i] != null)
            {
                var main = starMainModules[i];
                main.startColor = fireColor;
            }
        }
    }

    /// <summary>
    /// Reset stars to original colors
    /// </summary>
    void ResetStarColors()
    {
        if (allStarSystems == null || allStarSystems.Length == 0) return;

        for (int i = 0; i < allStarSystems.Length; i++)
        {
            if (allStarSystems[i] != null)
            {
                var main = starMainModules[i];
                main.startColor = originalStarColors[i];
            }
        }
    }

    /// <summary>
    /// Public method to force activate/deactivate boss VFX (for testing)
    /// </summary>
    public static void FORCE_BOSS_VFX(bool active)
    {
        if (S == null) return;

        if (active)
        {
            S.bossVFXActive = true;
            if (S.overlayQuad != null) S.overlayQuad.SetActive(true);
        }
        else
        {
            S.StopBossVFX();
        }
    }

    void OnDestroy()
    {
        // Clean up overlay quad
        if (overlayQuad != null)
        {
            Destroy(overlayQuad);
        }
    }
}
