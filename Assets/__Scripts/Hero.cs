using UnityEngine;
using System.Collections;

/// <summary>
/// Player-controlled spaceship with movement, barrel roll, shields, and weapon systems.
/// Singleton pattern ensures only one hero exists in the scene.
/// </summary>
public class Hero : MonoBehaviour
{
    static public Hero S { get; private set; }

    [Header("Movement Settings")]
    [Tooltip("Base movement speed in units per second")]
    public float speed = 30;
    [Tooltip("Ship roll angle multiplier when moving horizontally")]
    public float rollMult = -45;
    [Tooltip("Ship pitch angle multiplier when moving vertically")]
    public float pitchMult = 30;
    [Tooltip("Projectile prefab to fire")]
    public GameObject projectilePrefab;
    [Tooltip("Speed of fired projectiles")]
    public float projectileSpeed = 40;
    [Tooltip("Array of weapons attached to this ship")]
    public Weapon[] weapons;

    [Header("Barrel Roll Settings")]
    [Tooltip("Time to complete a full 360-degree barrel roll")]
    public float barrelRollDuration = 0.8f;
    [Tooltip("Degrees to rotate during barrel roll (360 = full rotation)")]
    public float barrelRollAngle = 360f;
    [Tooltip("Reference to the child ship mesh GameObject for rotation")]
    public GameObject heroShipMesh;
    [Tooltip("Player is invincible during barrel roll")]
    public bool invincibleDuringRoll = true;
    [Tooltip("Movement speed multiplier during barrel roll")]
    public float barrelRollSpeedMultiplier = 3f;
    [Tooltip("Time scale during barrel roll (0.3 = 30% speed)")]
    public float slowMotionTimeScale = 0.3f;
    [Tooltip("Time window for double-tap detection in seconds")]
    public float doubleTapWindow = 2.0f;
    [Tooltip("Radius around hero to check for nearby enemies (triggers slow-motion)")]
    public float enemyProximityRadius = 10f;
    [Tooltip("Cooldown between barrel rolls in seconds")]
    public float barrelRollCooldown = 1.5f;

    [Header("Shield Settings")]
    [Tooltip("Reference to parent shield rotator GameObject")]
    public GameObject shieldSystemGO;
    [Tooltip("Array of shield GameObjects")]
    public GameObject[] shieldGOs;
    [Tooltip("Shield rotation speed in degrees per second")]
    public float shieldRotationSpeed = 2500f;
    private Material[] shieldMaterials;
    [Tooltip("Prefab for shield projectile when at max shield level")]
    public GameObject shieldProjectilePrefab;


    [Header("Dynamic State")]
    [Tooltip("Current shield level (0-4, displayed in inspector)")]
    [Range(0, 4)]
    [SerializeField]
    private float _shieldLevel = 4;

    [Tooltip("Reference to the last GameObject that triggered collision (prevents double triggers)")]
    private GameObject lastTriggerGo = null;

    /// <summary>
    /// Delegate for weapon firing event - subscribed to by weapon systems
    /// </summary>
    public delegate void WeaponFireDelegate();
    /// <summary>
    /// Weapon fire event - fired when spacebar is pressed
    /// </summary>
    public WeaponFireDelegate fireEvent;

    // Barrel roll state
    private bool isBarrelRolling = false;
    private float barrelRollStartTime;
    private float barrelRollDirection; // -1 for left, 1 for right
    private float lastBarrelRollEndTime = -999f; // Track when last barrel roll ended for cooldown

    // Double-tap detection
    private float lastTapTime = -999f;
    private int lastTapDirection = 0; // -1 left, 1 right, 0 none
    private float lastHorizontalInput = 0f;

    private void Awake()
    {
        if (S == null)
        {
            S = this; // Set the Singleton only if it's null
        } else
        {
            Debug.LogError("Hero.Awake() - Attempted to assign second Hero.S!");
        }
        // fireEvent += TempFire;

        // Reset the weapons to start _Hero with 1 blaster
        ClearWeapons();
        weapons[0].SetType(eWeaponType.blaster);

        // Get materials for both shields
        if (shieldGOs.Length > 0)
        {
            shieldMaterials = new Material[shieldGOs.Length];
            for (int i = 0; i < shieldGOs.Length; i++)
            {
                shieldMaterials[i] = shieldGOs[i].GetComponent<Renderer>().material;
            }
        }
    }

    private void Start()
    {
        UpdateShieldVisuals();
    }
    // Update is called once per frame
    void Update()
    {
        // Pull in information from the Input class
        float hAxis = Input.GetAxis("Horizontal");
        float vAxis = Input.GetAxis("Vertical");

        // Debug horizontal input for barrel roll debugging only
        // if (Mathf.Abs(hAxis) > 0.01f)
        // {
        //     Debug.Log($"H-AXIS: {hAxis:F3}, lastStrongDir: {lastStrongDirection:F1}, rolling: {isBarrelRolling}");
        // }

        // Detect direction change for barrel roll
        DetectBarrelRoll(hAxis);

        // Movement (3x faster during barrel roll for dramatic dodging)
        Vector3 pos = transform.position;
        float currentSpeed = speed;
        if (isBarrelRolling)
        {
            currentSpeed *= barrelRollSpeedMultiplier; // 3x speed during barrel roll
        }
        pos.x += hAxis * currentSpeed * Time.deltaTime;
        pos.y += vAxis * currentSpeed * Time.deltaTime;
        transform.position = pos;

        // Handle rotation (barrel roll or normal rotation)
        UpdateRotation(hAxis, vAxis);

        // Use the fireEvent to fire weapons when the Spacebar is pressed
        // Cannot fire during barrel roll
        if (Input.GetAxis("Jump") == 1 && fireEvent != null && !isBarrelRolling)
        {
            fireEvent();
        }

        // Rotate the shield every frame
        if (shieldSystemGO != null)
        {
            shieldSystemGO.transform.Rotate(Vector3.up, shieldRotationSpeed * Time.deltaTime);
        }
    }

    void DetectBarrelRoll(float currentHAxis)
    {
        // Only trigger barrel roll if not already rolling
        if (isBarrelRolling) return;

        float currentTime = Time.unscaledTime;

        // Check cooldown
        float timeSinceLastRoll = currentTime - lastBarrelRollEndTime;
        if (timeSinceLastRoll < barrelRollCooldown)
        {
            return;
        }

        // Use direct key detection instead of smoothed axis
        // This detects the exact frame a key is pressed
        bool leftPressed = Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A);
        bool rightPressed = Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D);

        if (leftPressed || rightPressed)
        {
            int currentDirection = leftPressed ? -1 : 1;
            float timeSinceLastTap = currentTime - lastTapTime;

            // Check if this is a double-tap within the time window
            if (lastTapDirection != 0 && timeSinceLastTap < doubleTapWindow)
            {
                // DOUBLE TAP - Start barrel roll
                StartBarrelRoll(currentDirection);

                // Reset tap tracking
                lastTapTime = -999f;
                lastTapDirection = 0;
            }
            else
            {
                // First tap - store for double-tap detection
                lastTapTime = currentTime;
                lastTapDirection = currentDirection;
            }
        }

        lastHorizontalInput = currentHAxis;
    }

    void StartBarrelRoll(float direction)
    {
        isBarrelRolling = true;
        barrelRollDirection = direction;
        barrelRollStartTime = Time.unscaledTime; // Use unscaled time so slow-mo doesn't affect duration

        // Check for nearby enemies within proximity radius
        Enemy[] nearbyEnemies = GetEnemiesInProximity();

        // Only activate slow motion if enemies are nearby
        if (nearbyEnemies.Length > 0)
        {
            // Use global time scaling - this slows down everything within proximity
            Time.timeScale = slowMotionTimeScale;
            Time.fixedDeltaTime = 0.02f * Time.timeScale;
        }
    }

    /// <summary>
    /// Get all enemies within the proximity radius of the hero
    /// </summary>
    Enemy[] GetEnemiesInProximity()
    {
        Enemy[] allEnemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        System.Collections.Generic.List<Enemy> nearbyEnemies = new System.Collections.Generic.List<Enemy>();

        foreach (Enemy enemy in allEnemies)
        {
            if (enemy != null)
            {
                float distance = Vector3.Distance(transform.position, enemy.transform.position);
                if (distance <= enemyProximityRadius)
                {
                    nearbyEnemies.Add(enemy);
                }
            }
        }

        return nearbyEnemies.ToArray();
    }

    void UpdateRotation(float hAxis, float vAxis)
    {
        if (heroShipMesh == null)
        {
            // Auto-find the ship child - try common names first
            Transform shipTransform = transform.Find("heroShip");
            if (shipTransform == null) shipTransform = transform.Find("Ship");
            if (shipTransform == null) shipTransform = transform.Find("ship");

            // If still not found, get first child with a Renderer
            if (shipTransform == null && transform.childCount > 0)
            {
                for (int i = 0; i < transform.childCount; i++)
                {
                    Transform child = transform.GetChild(i);
                    if (child.GetComponentInChildren<Renderer>() != null)
                    {
                        shipTransform = child;
                        break;
                    }
                }
            }

            if (shipTransform != null)
            {
                heroShipMesh = shipTransform.gameObject;
            }
            else
            {
                return; // No ship mesh found
            }
        }

        if (isBarrelRolling)
        {
            // Calculate barrel roll progress using unscaled time
            float elapsed = Time.unscaledTime - barrelRollStartTime;
            float t = elapsed / barrelRollDuration;

            if (t >= 1f)
            {
                // Barrel roll complete - return to vertical
                isBarrelRolling = false;
                lastBarrelRollEndTime = Time.unscaledTime; // Start cooldown timer (unscaled)

                // Restore normal time
                Time.timeScale = 1f;
                Time.fixedDeltaTime = 0.02f;

                // Ship faces upward: -90 X rotation, pitch for up/down, roll on Z
                heroShipMesh.transform.localRotation = Quaternion.Euler(-90 + (vAxis * pitchMult), 0, 0);
            }
            else
            {
                // Perform barrel roll (rotate around Z-axis while maintaining vertical facing)
                // Apply smooth easing (ease-in-out for cinematic slow-mo effect)
                float easedT;
                if (t < 0.5f)
                {
                    // Ease in (first half) - accelerate smoothly
                    easedT = 2f * t * t;
                }
                else
                {
                    // Ease out (second half) - decelerate smoothly
                    float invT = 1f - t;
                    easedT = 1f - 2f * invT * invT;
                }

                float currentRollAngle = barrelRollDirection * barrelRollAngle * easedT;

                // Ship faces upward (-90 X) with barrel roll on Z-axis
                heroShipMesh.transform.localRotation = Quaternion.Euler(-90 + (vAxis * pitchMult), 0, currentRollAngle);
            }
        }
        else
        {
            // Normal flight - stay vertical (no roll), only pitch for up/down movement
            // -90 on X-axis makes the ship face upward instead of forward
            heroShipMesh.transform.localRotation = Quaternion.Euler(-90 + (vAxis * pitchMult), 0, 0);
        }
    }

    /* void TempFire()
    {
        GameObject projGO = Instantiate<GameObject>(projectilePrefab);
        projGO.transform.position = this.transform.position;
        // Note: The movement logic is now on the ProjectileHero script.
        Rigidbody projRB = projGO.GetComponent<Rigidbody>();
        ProjectileHero proj = projGO.GetComponent<ProjectileHero>();
        proj.t = eWeaponType.blaster;
        float tSpeed = Main.GET_WEAPON_DEFINITION(proj.t).velocity;
        projRB.angularVelocity = Vector3.up * tSpeed;
    } */

    void OnTriggerEnter(Collider other)
    {
        Transform rootT = other.gameObject.transform.root;
        GameObject go = rootT.gameObject;

        // Make sure it's not the same triggering go as last time
        if (go == lastTriggerGo)
        {
            return;
        }

        lastTriggerGo = go;

        Enemy enemy = go.GetComponent<Enemy>();
        PowerUp pUp = go.GetComponent<PowerUp>();
        if (enemy != null) {  // If the shield was triggered by an enemy
            // Invincibility during barrel roll
            if (isBarrelRolling && invincibleDuringRoll)
            {
                // Check if this is a boss (Enemy_4)
                bool isBoss = go.GetComponent<Enemy_4>() != null;

                if (isBoss)
                {
                    // Boss: Player is invincible but boss is NOT destroyed
                    return;
                }
                else
                {
                    // Regular enemies: Barrel roll kill - destroy enemy and award bonus points
                    Renderer rend = enemy.GetComponentInChildren<Renderer>();
                    float explosionSize = 1.5f;
                    if (rend != null)
                    {
                        float rendererSize = Mathf.Max(rend.bounds.size.x, rend.bounds.size.y, rend.bounds.size.z);
                        explosionSize = Mathf.Max(rendererSize, 1.5f);
                    }
                    Explosion.CreateExplosion(go.transform.position, explosionSize, enemy);

                    Main.SHIP_DESTROYED(enemy, true); // Award score with barrel roll multiplier
                    Destroy(go);
                    return;
                }
            }

            shieldLevel--;

            // Play shield hit sound
            if (WeaponAudioManager.S != null)
            {
                if (shieldLevel <= 0)
                {
                    WeaponAudioManager.S.PlayShieldDownSound(); // Shield destroyed sound
                }
                else
                {
                    WeaponAudioManager.S.PlayShieldHitSound(); // Shield hit sound
                }
            }

            // Check if this is Enemy_4 (which has its own shield system)
            Enemy_4 enemy4 = go.GetComponent<Enemy_4>();
            if (enemy4 != null)
            {
                // Enemy_4 should reduce its shield, not be destroyed
                EnemyShield enemy4Shield = enemy4.GetComponent<EnemyShield>();
                if (enemy4Shield != null && enemy4Shield.isActive)
                {
                    enemy4Shield.TakeDamage(1); // Reduce Enemy_4 shield by 1
                }
                // Don't destroy Enemy_4
            }
            else
            {
                // All other enemies are destroyed on collision with shield
                // Get explosion size from enemy renderer
                Renderer rend = enemy.GetComponentInChildren<Renderer>();
                float explosionSize = 1.5f; // Default minimum size
                if (rend != null)
                {
                    float rendererSize = Mathf.Max(rend.bounds.size.x, rend.bounds.size.y, rend.bounds.size.z);
                    // Ensure minimum visible explosion size
                    explosionSize = Mathf.Max(rendererSize, 1.5f);
                }
                Explosion.CreateExplosion(go.transform.position, explosionSize, enemy);
                Main.SHIP_DESTROYED(enemy); // Normal kill
                Destroy(go);
            }
        } else if (pUp != null)
        {
            AbsorbPowerUp(pUp);
        }
        else
        {
            Debug.LogWarning("Shield trigger hit by non-enemy: " + go.gameObject.name);
        }
    }

    void UpdateShieldVisuals()
    {
        if (shieldMaterials == null || shieldMaterials.Length == 0) return; // don't run if the shield material isn't set

        // Determine the color based on the shield level
        Color shieldColor;
        switch ((int)_shieldLevel)
        {
            case 1: // Gray
                shieldColor = new Color(0.5f, 0.5f, 0.5f, 0.8f);
                break;
            case 2: // Blue
                shieldColor = new Color(0, 0.5f, 1f, 0.85f);
                break;
            case 3: // Brighter Blue
                shieldColor = new Color(0, 1f, 1f, 0.9f);
                break;
            case 4: // Green
                shieldColor = new Color(0, 1f, 0, 0.95f);
                break;
            default: // Cover level 0 and any unexpected values
                shieldColor = Color.clear; // fully transparent
                break;
        }
        
        foreach (Material mat in shieldMaterials)
        {
            mat.color = shieldColor;
        }
    }

    /// <summary>
    /// Absorb a power-up and apply its effects
    /// </summary>
    public void AbsorbPowerUp(PowerUp pUp)
    {
        switch (pUp.type)
        {
            case eWeaponType.shield:
                // If already at max shield, fire shield projectile
                if (shieldLevel >= 4)
                {
                    FireShieldProjectile();
                }
                else
                {
                    shieldLevel++;

                    // Play shield activation sound
                    if (WeaponAudioManager.S != null)
                    {
                        WeaponAudioManager.S.PlayShieldActivateSound();
                    }
                }
                break;

            // Special power-ups (instant effects or temporary buffs)
            case eWeaponType.screenClear:
                BuffManager.ACTIVATE_SCREEN_CLEAR();
                break;

            case eWeaponType.rapidFire:
                BuffManager.ACTIVATE_RAPID_FIRE();
                break;

            case eWeaponType.doubleScore:
                BuffManager.ACTIVATE_DOUBLE_SCORE();
                break;

            default:
                // Add weapon to inventory system
                if (WeaponInventory.S != null)
                {
                    WeaponInventory.S.AddWeapon(pUp.type);

                    // Auto-switch to the new weapon when picked up
                    WeaponInventory.S.TrySwitchWeapon(pUp.type);
                }
                else
                {
                    // Fallback to old system if WeaponInventory not present
                    if (pUp.type == weapons[0].type)
                    {
                        // If it's the same type as the current weapon, try to add to an empty slot
                        Weapon emptyW = GetEmptyWeaponSlot();
                        if (emptyW != null)
                        {
                            // set it to pUp.type
                            emptyW.SetType(pUp.type);
                        }
                    }
                    else
                    {
                        // It's a different type, so clear all and set this as the primary weapon
                        ClearWeapons();
                        weapons[0].SetType(pUp.type);
                    }
                }
                break;
        }
        pUp.AbsorbedBy(this.gameObject);
    }

    public float shieldLevel
    {
        get { return (_shieldLevel); }
        set
        {
            _shieldLevel = Mathf.Min(value, 4);

            // Update shield visuals
            UpdateShieldVisuals();

            // Update weapon inventory UI
            if (WeaponInventoryUI.S != null)
            {
                WeaponInventoryUI.S.OnShieldChanged((int)_shieldLevel);
            }

            // If the shield is going to be set to less than zero
            if (value < 0)
            {
                // Restore normal time in case player died during barrel roll
                Time.timeScale = 1f;
                Time.fixedDeltaTime = 0.02f;

                // Create hero explosion effect
                CreateHeroExplosion();

                // Show game over screen
                GameOverUI.ShowGameOver();

                Destroy(this.gameObject); // destroy the hero
            }
        }
    }

    void FireShieldProjectile()
    {
        // Fire a ring of projectiles in all directions (pufferfish spike pattern)
        int projectileCount = 16; // Number of projectiles in the ring
        float angleStep = 360f / projectileCount;

        for (int i = 0; i < projectileCount; i++)
        {
            float angle = i * angleStep;
            CreateShieldRingProjectile(angle);
        }

        // Play shield shot firing sound
        if (WeaponAudioManager.S != null)
        {
            WeaponAudioManager.S.PlayShieldShotSound();
        }
    }

    /// <summary>
    /// Sacrifice one shield level to fire shield projectile ring
    /// </summary>
    public void SacrificeShield()
    {
        // Can only sacrifice if shield level > 1
        if (shieldLevel <= 1)
        {
            return;
        }

        shieldLevel--;
        FireShieldProjectile();
    }

    void CreateShieldRingProjectile(float angleDegrees)
    {
        // Create projectile using a simple sphere primitive
        GameObject shieldGO = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        shieldGO.name = "ShieldRing_Projectile";
        shieldGO.layer = 10; // ProjectileHero layer - MUST be set for collision with enemies
        shieldGO.transform.position = transform.position;
        shieldGO.transform.localScale = Vector3.one * 0.4f;

        // Match current shield color
        Renderer rend = shieldGO.GetComponent<Renderer>();
        if (shieldMaterials != null && shieldMaterials.Length > 0)
        {
            // Create new material instance with shield color
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = shieldMaterials[0].color;
            rend.material = mat;
        }

        // Add physics
        Rigidbody rb = shieldGO.AddComponent<Rigidbody>();
        rb.isKinematic = false; // MUST be non-kinematic for collision with kinematic enemies
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.constraints = RigidbodyConstraints.FreezePositionZ;
        rb.freezeRotation = true; // Prevent physics rotation affecting trajectory

        // Create non-bouncing physics material (same as ProjectileHero)
        PhysicsMaterial noBounceMat = new PhysicsMaterial("ShieldProjectile_NoBounce");
        noBounceMat.bounciness = 0f;
        noBounceMat.dynamicFriction = 0f;
        noBounceMat.staticFriction = 0f;
        noBounceMat.frictionCombine = PhysicsMaterialCombine.Minimum;
        noBounceMat.bounceCombine = PhysicsMaterialCombine.Minimum;

        // Calculate velocity direction from angle
        float angleRad = angleDegrees * Mathf.Deg2Rad;
        Vector3 direction = new Vector3(Mathf.Sin(angleRad), Mathf.Cos(angleRad), 0f);
        rb.linearVelocity = direction * 25f; // Increased speed of projectiles

        // The primitive sphere already has a SphereCollider
        SphereCollider col = shieldGO.GetComponent<SphereCollider>();
        col.radius = 0.3f; // Slightly larger for better hit detection
        col.isTrigger = false; // NOT a trigger - use collision for Enemy detection
        col.material = noBounceMat; // Apply no-bounce material

        // Add bounds check - set keepOnScreen to FALSE so projectiles can leave the screen
        BoundsCheck bc = shieldGO.AddComponent<BoundsCheck>();
        bc.keepOnScreen = false;
        bc.radius = 0.2f;

        // Add shield projectile behavior
        ProjectileShield ps = shieldGO.AddComponent<ProjectileShield>();
        ps.damage = 20f; // High damage - should one-shot basic enemies
        ps.speed = 0f; // Speed already set via velocity
        ps.rotationSpeed = 360f;
    }

    /// <summary>
    /// Switch to a new weapon type at specified level
    /// </summary>
    public void SwitchWeapon(eWeaponType type, int level)
    {
        // Clear all current weapons (except shields)
        ClearWeapons();

        // Set primary weapon to the new type
        weapons[0].SetType(type);

        // Add additional weapon slots based on level
        for (int i = 1; i < Mathf.Min(level, weapons.Length); i++)
        {
            weapons[i].SetType(type);
        }

        // Play weapon switch sound
        if (WeaponAudioManager.S != null)
        {
            WeaponAudioManager.S.PlayWeaponSwitchSound();
        }
    }

    Weapon GetEmptyWeaponSlot()
    {
        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i].type == eWeaponType.none)
            {
                return (weapons[i]);
            }
        }
        return (null);
    }

    void ClearWeapons()
    {
        foreach (Weapon w in weapons)
        {
            w.SetType(eWeaponType.none);
        }
    }

    void CreateHeroExplosion()
    {
        // Get the size of the hero ship based on its renderer bounds
        Renderer rend = GetComponentInChildren<Renderer>();
        float explosionSize = 4f; // Large dramatic explosion, slightly smaller than Enemy_4

        if (rend != null)
        {
            // Use the largest dimension of the bounds
            float rendererSize = Mathf.Max(rend.bounds.size.x, rend.bounds.size.y, rend.bounds.size.z);
            // Scale up hero explosion to be dramatic (2.5x multiplier)
            explosionSize = Mathf.Max(rendererSize * 2.5f, 4f);
        }

        // Create explosion at hero's position
        Explosion.CreateExplosion(transform.position, explosionSize);

        // Play player death sound
        if (ExplosionAudioManager.S != null)
        {
            ExplosionAudioManager.S.PlayPlayerDeath();
        }
    }

    /// <summary>
    /// Take damage from boss laser attack
    /// </summary>
    public void TakeLaserDamage(int damage)
    {
        // Only take damage if not barrel rolling
        if (isBarrelRolling && invincibleDuringRoll)
        {
            return;
        }

        shieldLevel -= damage;
    }

    /// <summary>
    /// Take damage from mine explosion
    /// </summary>
    public void TakeMineDamage(int damage)
    {
        // Only take damage if not barrel rolling
        if (isBarrelRolling && invincibleDuringRoll)
        {
            return;
        }

        shieldLevel -= damage;
    }
}
