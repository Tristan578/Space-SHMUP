using UnityEngine;
using System.Collections;

/// <summary>
/// Boss laser attack that sweeps across the screen
/// Boss must remain stationary during charge and fire
/// </summary>
public class BossLaser : MonoBehaviour
{
    [Header("Laser Properties")]
    [Tooltip("Duration of laser charge phase in seconds")]
    public float chargeDuration = 1.5f;
    [Tooltip("Duration of laser fire phase in seconds")]
    public float fireDuration = 0.8f;
    [Tooltip("Width of laser beam")]
    public float beamWidth = 3f;
    [Tooltip("Damage in shield levels")]
    public int damage = 2;
    [Tooltip("Layer mask for entities that can be damaged")]
    public LayerMask damageLayer;

    [Header("Visual Settings")]
    [Tooltip("Color of laser during charge phase")]
    public Color chargeColor = Color.yellow;
    [Tooltip("Color of laser when firing")]
    public Color fireColor = Color.white;
    [Tooltip("Glow intensity during charge")]
    public float chargeGlowIntensity = 2f;

    [Header("Audio")]
    [Tooltip("Sound played during laser charge")]
    public AudioClip chargeSound;
    [Tooltip("Sound played when laser fires")]
    public AudioClip fireSound;

    private LineRenderer laserLine;
    private LineRenderer warningLine;
    private BoxCollider laserCollider;
    private AudioSource audioSource;
    private bool isFiring = false;
    private bool isCharging = false;

    public enum LaserDirection { Horizontal, Vertical }
    private LaserDirection currentDirection;

    void Awake()
    {
        // Create warning line (thin preview)
        GameObject warningObj = new GameObject("LaserWarning");
        warningObj.transform.SetParent(transform);
        warningLine = warningObj.AddComponent<LineRenderer>();
        warningLine.startWidth = 0.1f;
        warningLine.endWidth = 0.1f;
        warningLine.material = new Material(Shader.Find("Sprites/Default"));
        warningLine.startColor = chargeColor;
        warningLine.endColor = chargeColor;
        warningLine.enabled = false;

        // Create main laser line
        GameObject laserObj = new GameObject("LaserBeam");
        laserObj.transform.SetParent(transform);
        laserLine = laserObj.AddComponent<LineRenderer>();
        laserLine.startWidth = beamWidth;
        laserLine.endWidth = beamWidth;
        laserLine.material = new Material(Shader.Find("Sprites/Default"));
        laserLine.startColor = fireColor;
        laserLine.endColor = fireColor;
        laserLine.enabled = false;

        // Create box collider for damage
        laserCollider = laserObj.AddComponent<BoxCollider>();
        laserCollider.isTrigger = true;
        laserCollider.enabled = false;

        // Audio source
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    /// <summary>
    /// Fire laser attack (called by boss)
    /// </summary>
    public IEnumerator FireLaser(Vector3 bossPosition)
    {
        if (isFiring || isCharging) yield break;

        // Randomly choose direction
        currentDirection = (Random.value > 0.5f) ? LaserDirection.Horizontal : LaserDirection.Vertical;

        // Charge phase
        yield return StartCoroutine(ChargeLaser(bossPosition));

        // Fire phase
        yield return StartCoroutine(FireBeam(bossPosition));

        // Cleanup
        isFiring = false;
        isCharging = false;
    }

    IEnumerator ChargeLaser(Vector3 bossPosition)
    {
        isCharging = true;

        // Show warning line
        warningLine.enabled = true;
        SetupWarningLine(bossPosition);

        // Play charge sound
        if (chargeSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(chargeSound);
        }

        // Pulse warning line
        float elapsed = 0f;
        while (elapsed < chargeDuration)
        {
            elapsed += Time.deltaTime;
            float pulse = Mathf.PingPong(elapsed * 4f, 1f);
            Color pulseColor = Color.Lerp(chargeColor, Color.white, pulse);
            warningLine.startColor = pulseColor;
            warningLine.endColor = pulseColor;
            yield return null;
        }

        warningLine.enabled = false;
    }

    IEnumerator FireBeam(Vector3 bossPosition)
    {
        isFiring = true;

        // Show laser beam
        laserLine.enabled = true;
        SetupLaserBeam(bossPosition);

        // Enable collider
        laserCollider.enabled = true;

        // Play fire sound
        if (fireSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(fireSound);
        }

        // Keep beam active for duration
        yield return new WaitForSeconds(fireDuration);

        // Disable laser
        laserLine.enabled = false;
        laserCollider.enabled = false;
    }

    void SetupWarningLine(Vector3 bossPosition)
    {
        BoundsCheck bndCheck = GetComponentInParent<BoundsCheck>();
        float screenWidth = bndCheck.camWidth * 2;
        float screenHeight = bndCheck.camHeight * 2;

        if (currentDirection == LaserDirection.Horizontal)
        {
            // Horizontal laser through boss Y position
            Vector3 start = new Vector3(-screenWidth, bossPosition.y, bossPosition.z);
            Vector3 end = new Vector3(screenWidth, bossPosition.y, bossPosition.z);
            warningLine.SetPosition(0, start);
            warningLine.SetPosition(1, end);
        }
        else
        {
            // Vertical laser through boss X position
            Vector3 start = new Vector3(bossPosition.x, screenHeight, bossPosition.z);
            Vector3 end = new Vector3(bossPosition.x, -screenHeight, bossPosition.z);
            warningLine.SetPosition(0, start);
            warningLine.SetPosition(1, end);
        }
    }

    void SetupLaserBeam(Vector3 bossPosition)
    {
        BoundsCheck bndCheck = GetComponentInParent<BoundsCheck>();
        float screenWidth = bndCheck.camWidth * 2;
        float screenHeight = bndCheck.camHeight * 2;

        if (currentDirection == LaserDirection.Horizontal)
        {
            // Horizontal laser
            Vector3 start = new Vector3(-screenWidth, bossPosition.y, bossPosition.z);
            Vector3 end = new Vector3(screenWidth, bossPosition.y, bossPosition.z);
            laserLine.SetPosition(0, start);
            laserLine.SetPosition(1, end);

            // Setup collider
            Vector3 center = (start + end) / 2f;
            laserCollider.center = transform.InverseTransformPoint(center);
            laserCollider.size = new Vector3(screenWidth * 2, beamWidth, 1f);
        }
        else
        {
            // Vertical laser
            Vector3 start = new Vector3(bossPosition.x, screenHeight, bossPosition.z);
            Vector3 end = new Vector3(bossPosition.x, -screenHeight, bossPosition.z);
            laserLine.SetPosition(0, start);
            laserLine.SetPosition(1, end);

            // Setup collider
            Vector3 center = (start + end) / 2f;
            laserCollider.center = transform.InverseTransformPoint(center);
            laserCollider.size = new Vector3(beamWidth, screenHeight * 2, 1f);
        }
    }

    void OnTriggerStay(Collider other)
    {
        // Only damage player while beam is active
        if (!isFiring || !laserCollider.enabled) return;

        Hero hero = other.GetComponent<Hero>();
        if (hero != null)
        {
            // Deal damage to player shields
            hero.TakeLaserDamage(damage);
        }
    }

    public bool IsAttacking()
    {
        return isFiring || isCharging;
    }
}
