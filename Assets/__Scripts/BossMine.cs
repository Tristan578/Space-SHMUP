using UnityEngine;

/// <summary>
/// Mine dropped by boss that explodes on proximity to player
/// Creates wind-knife visual effect
/// </summary>
public class BossMine : MonoBehaviour
{
    [Header("Mine Properties")]
    [Tooltip("Time before mine auto-explodes in seconds")]
    public float autoExplodeTime = 3f;
    [Tooltip("Damage dealt to hero in shield levels")]
    public int damage = 1;
    [Tooltip("Speed of pulsing glow effect")]
    public float pulseSpeed = 2f;

    [Header("Visual Effects")]
    [Tooltip("Base color of mine")]
    public Color mineColor = Color.red;
    [Tooltip("Explosion effect prefab")]
    public GameObject explosionPrefab;

    [Header("Audio")]
    [Tooltip("Sound played when mine is placed")]
    public AudioClip placementSound;
    [Tooltip("Sound played when mine explodes")]
    public AudioClip explosionSound;

    private SphereCollider proximityTrigger;
    private Renderer mineRenderer;
    private Material mineMaterial;
    private AudioSource audioSource;
    private bool hasExploded = false;
    private float spawnTime;

    void Start()
    {
        spawnTime = Time.time;

        // Get renderer for pulsing effect
        mineRenderer = GetComponent<Renderer>();
        if (mineRenderer != null)
        {
            mineMaterial = mineRenderer.material;
            mineMaterial.color = mineColor;
        }

        // Audio
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;

        if (placementSound != null)
        {
            audioSource.PlayOneShot(placementSound);
        }

        // Auto-explode after set time (no proximity trigger needed)
        Invoke("Explode", autoExplodeTime);
    }

    void Update()
    {
        // Pulsing glow effect that speeds up as explosion approaches
        if (mineRenderer != null)
        {
            float timeAlive = Time.time - spawnTime;
            float timeRemaining = autoExplodeTime - timeAlive;
            float urgency = 1f - (timeRemaining / autoExplodeTime); // 0 to 1

            float currentPulseSpeed = pulseSpeed * (1f + urgency * 3f); // Speed up over time
            float pulse = Mathf.PingPong(Time.time * currentPulseSpeed, 1f);

            // Color gets brighter/more intense as explosion approaches
            Color pulseColor = Color.Lerp(mineColor, Color.white, pulse * (0.5f + urgency * 0.5f));
            mineMaterial.color = pulseColor;

            // Scale pulse gets more dramatic
            float scale = 1f + (pulse * (0.2f + urgency * 0.3f));
            transform.localScale = Vector3.one * scale;
        }
    }

    void Explode()
    {
        if (hasExploded) return;
        hasExploded = true;

        // Play explosion sound
        if (explosionSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(explosionSound);
        }

        // Create wind-knife explosion effect
        if (explosionPrefab != null)
        {
            GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Destroy(explosion, 1f); // Effect lasts 1 second
        }

        // Damage hero if nearby
        if (Hero.S != null)
        {
            float distanceToHero = Vector3.Distance(transform.position, Hero.S.transform.position);
            float damageRadius = 3f; // Explosion damage radius

            if (distanceToHero <= damageRadius)
            {
                // Check if hero is barrel rolling (invincible)
                bool isInvincible = Hero.S.GetType().GetField("isBarrelRolling",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                    ?.GetValue(Hero.S) as bool? ?? false;

                bool invincibleDuringRoll = Hero.S.GetType().GetField("invincibleDuringRoll",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)
                    ?.GetValue(Hero.S) as bool? ?? false;

                if (isInvincible && invincibleDuringRoll)
                {
                    return;
                }

                // Apply damage to shields
                Hero.S.shieldLevel -= damage;
            }
        }

        // Destroy mine
        Destroy(gameObject, 0.1f); // Small delay for sound to play
    }

    /// <summary>
    /// Can be destroyed by player weapons
    /// </summary>
    void OnCollisionEnter(Collision collision)
    {
        ProjectileHero projectile = collision.gameObject.GetComponent<ProjectileHero>();
        if (projectile != null && !hasExploded)
        {
            // Mine destroyed by player shot (no damage)
            Destroy(projectile.gameObject);
            Destroy(gameObject);
        }
    }

}
