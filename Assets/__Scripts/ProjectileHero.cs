using UnityEngine;

/// <summary>
/// Hero projectile with physics-based movement, homing (missiles), and DOT (lasers).
/// Requires BoundsCheck and Rigidbody components.
/// </summary>
[RequireComponent(typeof(BoundsCheck))]
[RequireComponent(typeof(Rigidbody))]
public class ProjectileHero : MonoBehaviour
{
    private BoundsCheck bndCheck;
    private Renderer rend;
    private Rigidbody rigid;

    [Header("Projectile Settings")]
    [Tooltip("Projectile speed in units per second")]
    public float speed = 40f;
    [Tooltip("Rotation speed in degrees per second")]
    public float spinSpeed = 360f;

    [Header("Dynamic")]
    [SerializeField]
    private eWeaponType _type;

    // Missile-specific fields
    private int homingAttempts = 0;
    private Transform targetEnemy;
    private float missileRotationSpeed = 180f; // degrees per second

    // Laser-specific fields
    private float laserDotTimer = 0f;
    private float laserDotDuration = 3f;
    private System.Collections.Generic.List<Enemy> hitEnemies = new System.Collections.Generic.List<Enemy>();

    public eWeaponType type
    {
        get { return (_type); }
        set { SetType(value); }
    }

    private void Awake()
    {
        bndCheck = GetComponent<BoundsCheck>();
        rend = GetComponent<Renderer>();
        // >>> FIX 2: Get the component into the correctly named 'rigid' field <<<
        rigid = GetComponent<Rigidbody>();

        // Lock rotation to prevent bouncing/spinning
        if (rigid != null)
        {
            rigid.freezeRotation = true;

            // Create non-bouncing physics material
            PhysicsMaterial noBounceMat = new PhysicsMaterial("NoBounce");
            noBounceMat.bounciness = 0f;
            noBounceMat.dynamicFriction = 0f;
            noBounceMat.staticFriction = 0f;
            noBounceMat.frictionCombine = PhysicsMaterialCombine.Minimum;
            noBounceMat.bounceCombine = PhysicsMaterialCombine.Minimum;

            // Apply to all colliders
            Collider[] colliders = GetComponents<Collider>();
            foreach (Collider col in colliders)
            {
                col.material = noBounceMat;
            }
        }
    }

    void Update()
    {
        // Movement is now handled by the physics engine, so we removed it from Update().

        // Spin can still be handled by the transform.
        transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime);

        // Missile homing behavior
        if (_type == eWeaponType.missile && homingAttempts < 2)
        {
            UpdateMissileHoming();
        }

        // Laser DOT behavior - continuously apply damage to all hit enemies
        if (_type == eWeaponType.laser)
        {
            UpdateLaserDOT();
        }

        // Check if the projectile is off the screen.
        if (bndCheck.LocIs(BoundsCheck.eScreenLocs.offUp))
        {
            Destroy(gameObject);
        }
    }

    void UpdateMissileHoming()
    {
        // Find nearest enemy if we don't have a target
        if (targetEnemy == null)
        {
            FindNearestEnemy();
            homingAttempts++;
        }

        // Home toward target
        if (targetEnemy != null)
        {
            Vector3 directionToTarget = (targetEnemy.position - transform.position).normalized;
            Vector3 currentVelocity = vel;

            // Smoothly rotate toward target
            Vector3 newVelocity = Vector3.RotateTowards(
                currentVelocity,
                directionToTarget * currentVelocity.magnitude,
                missileRotationSpeed * Mathf.Deg2Rad * Time.deltaTime,
                0f
            );

            vel = newVelocity;

            // If target is destroyed, attempt to find a new one
            if (targetEnemy == null || !targetEnemy.gameObject.activeInHierarchy)
            {
                targetEnemy = null;
            }
        }

        // After 2 attempts, missile flies straight
        if (homingAttempts >= 2)
        {
            targetEnemy = null;
        }
    }

    void FindNearestEnemy()
    {
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        float nearestDistance = Mathf.Infinity;
        Transform nearest = null;

        foreach (Enemy enemy in enemies)
        {
            float distance = Vector3.Distance(transform.position, enemy.transform.position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = enemy.transform;
            }
        }

        targetEnemy = nearest;
    }

    void UpdateLaserDOT()
    {
        laserDotTimer += Time.deltaTime;

        // Apply DOT damage to all enemies in the hit list
        float damageThisFrame = Main.GET_WEAPON_DEFINITION(_type).damagePerSec * Time.deltaTime;

        // Clean up list - remove destroyed enemies
        hitEnemies.RemoveAll(enemy => enemy == null || enemy.health <= 0);

        // Apply damage to all enemies currently being hit
        foreach (Enemy enemy in hitEnemies)
        {
            if (enemy != null)
            {
                enemy.health -= damageThisFrame;
            }
        }

        // Laser expires after duration
        if (laserDotTimer >= laserDotDuration)
        {
            Destroy(gameObject);
        }
    }

    public void SetType(eWeaponType eType)
    {
        _type = eType;
        WeaponDefinition def = Main.GET_WEAPON_DEFINITION(_type);
        rend.material.color = def.projectileColor;

        // Lasers use trigger colliders to ghost through enemies
        if (_type == eWeaponType.laser)
        {
            // Convert all colliders to triggers
            Collider[] colliders = GetComponents<Collider>();
            foreach (Collider col in colliders)
            {
                col.isTrigger = true;
            }

            // Keep rigidbody for movement
            if (rigid != null)
            {
                rigid.isKinematic = false;
                rigid.useGravity = false;
            }
        }
    }

    public void AddHitEnemy(Enemy enemy)
    {
        // Add enemy to hit list if not already there
        if (!hitEnemies.Contains(enemy))
        {
            hitEnemies.Add(enemy);
        }
        // Laser continues moving (no longer stops)
    }

    // This property now correctly and safely modifies the Rigidbody's velocity.
    public Vector3 vel
    {
        // >>> FIX 4: The property now accesses the 'rigid' field, fixing the infinite loop <<<
        get { return rigid.linearVelocity; }
        set { rigid.linearVelocity = value; }
    }
}
