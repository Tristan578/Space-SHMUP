using UnityEngine;

/// <summary>
/// Boss enemy with multi-phase combat, orbital shields, laser attacks, and mine dropping.
/// Requires EnemyShield component for shield system.
/// </summary>
[RequireComponent(typeof(EnemyShield))]
public class Enemy_4 : Enemy
{
    [Header("Enemy_4 Movement")]
    [Tooltip("Duration of interpolation movement between points")]
    public float duration = 4;
    [Tooltip("Rotation speed to face movement direction")]
    public float turnSpeed = 2f;

    [Header("Boss Phase System")]
    [Tooltip("Speed multiplier in Phase 2 (shields down)")]
    public float phase2SpeedMultiplier = 1.5f;
    [Tooltip("Speed multiplier in Phase 3 (enraged/low health)")]
    public float phase3SpeedMultiplier = 2.0f;
    [Tooltip("Health percentage to enter Phase 3 (0.3 = 30%)")]
    public float phase3HealthThreshold = 0.3f;

    [Header("Boss Health & Damage")]
    [Tooltip("Health multiplier vs normal enemies (5 = 5x health)")]
    public float bossHealthMultiplier = 5f;
    [Tooltip("Damage multiplier for laser weapons vs boss (0.3 = 30% damage)")]
    public float laserDamageMultiplier = 0.3f;
    [Tooltip("Damage multiplier for shield projectiles vs boss (0.1 = 10% damage)")]
    public float shieldProjectileDamageMultiplier = 0.1f;

    [Header("Boss Attack Systems")]
    [Tooltip("Enemy_0 prefab for orbital shields")]
    public GameObject enemy0Prefab;
    [Tooltip("Mine prefab for dropping mines")]
    public GameObject minePrefab;

    [Header("Boss Audio")]
    [Tooltip("Sound played during laser charge")]
    public AudioClip laserChargeSound;
    [Tooltip("Sound played when laser fires")]
    public AudioClip laserFireSound;

    private BossLaser bossLaser;
    private BossOrbitalShields orbitalShields;
    private EnemyShield[] allShields;
    private EnemyShield thisShield;
    private Vector3 p0, p1; // The two points to interpolate
    private Vector3 moveDirection; // Current movement direction for facing
    private float timeStart; // Birth time for this Enemy_4
    private int currentPhase = 1; // 1=shielded, 2=shields down, 3=low health
    private float baseHealth; // Store initial health for phase calculations
    private float baseDuration; // Store base movement duration

    // Attack timers
    private float lastLaserTime = 0f;
    private float lastMineTime = 0f;
    private float lastShieldReleaseTime = 0f;
    private bool isAttacking = false;

    void Start()
    {
        allShields = GetComponentsInChildren<EnemyShield>();
        thisShield = GetComponent<EnemyShield>();

        // Apply boss health multiplier
        health *= bossHealthMultiplier;

        // Also boost shield health if shields exist
        foreach (EnemyShield shield in allShields)
        {
            if (shield != null && shield != thisShield)
            {
                shield.health *= bossHealthMultiplier;
            }
        }
        if (thisShield != null)
        {
            thisShield.health *= bossHealthMultiplier;
        }

        // Store base values for phase calculations
        baseHealth = health;
        baseDuration = duration;

        // Initially set p0 & p1 to the current position (from Main.SpawnEnemy())
        p0 = p1 = pos;
        InitMovement();

        // Initialize boss systems
        bossLaser = gameObject.AddComponent<BossLaser>();
        bossLaser.chargeSound = laserChargeSound;
        bossLaser.fireSound = laserFireSound;

        orbitalShields = gameObject.AddComponent<BossOrbitalShields>();
        orbitalShields.enemy0Prefab = enemy0Prefab;
    }

    void InitMovement()
    {
        p0 = p1; // Set p0 to the old p1
        // Assign a new on-screen location to p1
        float widMinRad = bndCheck.camWidth - bndCheck.radius;
        float hgtMinRad = bndCheck.camHeight - bndCheck.radius;

        // Prevent teleporting to bottom 1/5 of screen (player area)
        float minY = -hgtMinRad + (hgtMinRad * 2f * 0.2f); // Bottom 20% excluded

        p1.x = Random.Range(-widMinRad, widMinRad);
        p1.y = Random.Range(minY, hgtMinRad); // Top 80% of screen only

        // Make sure that it moves to a different quadrant of the screen
        if (p0.x * p1.x > 0 && p0.y * p1.y > 0)
        {
            if (Mathf.Abs(p0.x) > Mathf.Abs(p0.y))
            {
                p1.x *= -1;
            }
            else
            {
                p1.y *= -1;
            }
        }

        // Reset the time
        timeStart = Time.time;
    }

    public override void Move()
    {
        // Check and update boss phase
        UpdateBossPhase();

        // Update attack patterns
        UpdateAttacks();

        // Don't move while attacking with laser
        if (isAttacking)
        {
            return;
        }

        // This completely overrides Enemy.Move() with a linear interpolation
        float u = (Time.time - timeStart) / duration;

        if (u >= 1)
        {
            InitMovement();
            u = 0;
        }

        u = u - 0.15f * Mathf.Sin(u * 2 * Mathf.PI); // Easing: Sine -0.15
        Vector3 newPos = (1 - u) * p0 + u * p1; // Simple linear interpolation

        // Calculate move direction for rotation
        moveDirection = (newPos - pos).normalized;
        pos = newPos;

        // Rotate to face movement direction
        if (moveDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(Vector3.forward, moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }
    }

    void UpdateBossPhase()
    {
        int previousPhase = currentPhase;

        // Phase 3: Low health (enraged)
        if (health <= baseHealth * phase3HealthThreshold)
        {
            currentPhase = 3;
            duration = baseDuration / phase3SpeedMultiplier;
        }
        // Phase 2: Shields down (aggressive)
        else if (!thisShield.isActive)
        {
            currentPhase = 2;
            duration = baseDuration / phase2SpeedMultiplier;
        }
        // Phase 1: Shielded (normal)
        else
        {
            currentPhase = 1;
            duration = baseDuration;
        }

        // Activate orbital shields based on phase change
        if (currentPhase != previousPhase)
        {
            if (currentPhase == 1 && health <= baseHealth * 0.75f)
            {
                orbitalShields.ActivateShields(3); // 3 shields in phase 1
            }
            else if (currentPhase == 2)
            {
                orbitalShields.ActivateShields(4); // 4 shields in phase 2
            }
            else if (currentPhase == 3)
            {
                orbitalShields.ActivateShields(6); // 6 shields in phase 3
            }
        }
    }

    void UpdateAttacks()
    {
        // Check if boss laser is already attacking
        if (bossLaser != null && bossLaser.IsAttacking())
        {
            isAttacking = true;
            return;
        }
        else
        {
            isAttacking = false;
        }

        // Laser attack timing based on phase
        float laserInterval = currentPhase == 1 ? 15f : (currentPhase == 2 ? 10f : 8f);
        if (Time.time - lastLaserTime >= laserInterval && bossLaser != null)
        {
            StartCoroutine(bossLaser.FireLaser(transform.position));
            lastLaserTime = Time.time;
        }

        // Mine dropping (Phase 2+)
        if (currentPhase >= 2)
        {
            float mineInterval = currentPhase == 2 ? 5f : 3f;
            if (Time.time - lastMineTime >= mineInterval && minePrefab != null)
            {
                DropMine();
                lastMineTime = Time.time;
            }
        }

        // Shield release attack (Phase 3 only, if has orbital shields)
        if (currentPhase == 3 && orbitalShields != null && orbitalShields.HasActiveShields())
        {
            float shieldReleaseInterval = 12f; // Every 12 seconds in phase 3
            if (Time.time - lastShieldReleaseTime >= shieldReleaseInterval)
            {
                ReleaseOrbitalShields();
                lastShieldReleaseTime = Time.time;
            }
        }
    }

    void DropMine()
    {
        GameObject mine = Instantiate(minePrefab, transform.position, Quaternion.identity);
    }

    void ReleaseOrbitalShields()
    {
        if (orbitalShields != null && orbitalShields.HasActiveShields())
        {
            orbitalShields.ReleaseShields();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        GameObject otherGO = other.gameObject;

        // Check for laser projectiles (trigger-based)
        ProjectileHero p = otherGO.GetComponent<ProjectileHero>();
        if (p != null && p.type == eWeaponType.laser)
        {
            if (bndCheck.isOnScreen)
            {
                // Apply reduced laser damage to shields (boss is tankier vs laser)
                float dmg = Main.GET_WEAPON_DEFINITION(p.type).damageOnHit * laserDamageMultiplier;
                thisShield.TakeDamage(dmg);

                // Add this enemy to laser's hit list for continuous DOT
                p.AddHitEnemy(this);

                // Check if destroyed
                if (!thisShield.isActive && !calledShipDestroyed)
                {
                    Main.SHIP_DESTROYED(this);
                    calledShipDestroyed = true;
                    // Create explosion effect before destroying
                    CreateExplosionEffect();
                    Destroy(gameObject);
                }
            }
        }
    }

    /// <summary>
    /// Enemy_4 Collisions are handled differently from other Enemy subclasses
    ///   to enable protection by EnemyShields.
    /// </summary>
    /// <param name="coll"></param>
    void OnCollisionEnter(Collision coll)
    {
        GameObject otherGO = coll.gameObject;

        // Make sure this was hit by a ProjectileHero
        ProjectileHero p = otherGO.GetComponent<ProjectileHero>();
        if (p != null)
        {
            // Lasers use triggers, not collisions
            if (p.type == eWeaponType.laser)
            {
                return; // Ignore - handled by OnTriggerEnter
            }

            // Only damage this Enemy if it's on screen
            if (bndCheck.isOnScreen)
            {
                {
                    // Non-laser weapons: destroy projectile immediately
                    Destroy(otherGO);

                    // Find the GameObject of this Enemy_4 that was actually hit
                    GameObject hitGO = coll.contacts[0].thisCollider.gameObject;
                    if (hitGO == otherGO)
                    {
                        hitGO = coll.contacts[0].otherCollider.gameObject;
                    }

                    // Get the damage amount from the Main WEAP_DICT.
                    float dmg = Main.GET_WEAPON_DEFINITION(p.type).damageOnHit;

                    // Reduce damage from shield projectiles (they're too powerful vs boss)
                    if (p.GetComponent<ProjectileShield>() != null)
                    {
                        dmg *= shieldProjectileDamageMultiplier;
                    }

                    // Find the EnemyShield that was hit (if there was one)
                    bool shieldFound = false;
                    foreach (EnemyShield es in allShields)
                    {
                        if (es.gameObject == hitGO)
                        {
                            es.TakeDamage(dmg);
                            shieldFound = true;
                        }
                    }
                    if (!shieldFound) thisShield.TakeDamage(dmg);
                }

                // If thisShield is still active, then it has not been destroyed
                if (thisShield.isActive) return;

                // This ship was destroyed so tell Main about it
                if (!calledShipDestroyed)
                {
                    Main.SHIP_DESTROYED(this);
                    calledShipDestroyed = true;
                }

                // Create explosion effect before destroying
                CreateExplosionEffect();
                // Destroy this Enemy_4
                Destroy(gameObject);
            }
            else
            {
                // Off screen, just destroy the projectile
                Destroy(otherGO);
            }
        }
        else
        {
            Debug.Log("Enemy_4 hit by non-ProjectileHero: " + otherGO.name);
        }
    }

    // Override explosion to make it much larger for boss enemy
    new protected void CreateExplosionEffect()
    {
        // Get the size of this enemy based on its renderer bounds
        Renderer rend = GetComponentInChildren<Renderer>();
        float explosionSize = 5f; // Much larger default for boss

        if (rend != null)
        {
            // Use the largest dimension of the bounds
            float rendererSize = Mathf.Max(rend.bounds.size.x, rend.bounds.size.y, rend.bounds.size.z);
            // Boss explosion is 3x the normal size
            explosionSize = Mathf.Max(rendererSize * 3f, 5f);
        }

        // Create explosion at this enemy's position with enemy reference for audio
        Explosion.CreateExplosion(transform.position, explosionSize, this);
    }
}
