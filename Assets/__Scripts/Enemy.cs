using UnityEngine;

/// <summary>
/// Base enemy class with health, movement, and scoring.
/// Requires BoundsCheck component for screen boundary detection.
/// </summary>
[RequireComponent(typeof(BoundsCheck))]
public class Enemy : MonoBehaviour
{
    [Header("Enemy Properties")]
    [Tooltip("Movement speed in units per second")]
    public float speed = 10f;
    [Tooltip("Fire rate in seconds per shot (unused in base class)")]
    public float fireRate = 0.3f;
    [Tooltip("Health points - damage required to destroy enemy")]
    public float health = 10;
    [Tooltip("Score points awarded when destroyed")]
    public int score = 100;
    [Tooltip("Chance to drop power-up when destroyed (0-1)")]
    public float powerUpDropChance = 1f;

    protected bool calledShipDestroyed = false;
    protected BoundsCheck bndCheck;
    protected virtual void Awake()
    {
        bndCheck = GetComponent<BoundsCheck>();
    }
    // This is a property: a method that acts like a field
    public Vector3 pos
    {
        get { return (this.transform.position); }
        set { this.transform.position = value; }
    }

    // Update is called once per frame
    void Update()
    {
        Move();

        // Check whether this Enemy has gone off the bottom of the screen
        if (bndCheck.LocIs(BoundsCheck.eScreenLocs.offDown))
        {
            // We're off the bottom, so destroy this GameObject
            Destroy(gameObject);
        }
    }

    public virtual void Move()
    {
        Vector3 tempPos = pos;
        tempPos.y -= speed * Time.deltaTime;
        pos = tempPos;
    }

    /*private void OnCollisionEnter(Collision coll)
    {
        GameObject otherGO = coll.gameObject;
        if (otherGO.GetComponent<ProjectileHero>() != null)
        {
            Destroy(otherGO); // destroy projectile
            Destroy(gameObject); // destroy enemy GO
        } else
        {
            Debug.Log("Enemy hit by non-projectilehero: " + otherGO.name);
        }
    }*/

    private void OnTriggerEnter(Collider other)
    {
        GameObject otherGO = other.gameObject;

        // Check for laser projectiles (trigger-based)
        ProjectileHero p = otherGO.GetComponent<ProjectileHero>();
        if (p != null && p.type == eWeaponType.laser)
        {
            if (bndCheck.isOnScreen)
            {
                // Apply initial damage
                health -= Main.GET_WEAPON_DEFINITION(p.type).damageOnHit;

                // Add this enemy to laser's hit list for continuous DOT
                p.AddHitEnemy(this);

                // Check if enemy destroyed
                if (health <= 0)
                {
                    if (!calledShipDestroyed)
                    {
                        calledShipDestroyed = true;
                        Main.SHIP_DESTROYED(this);
                    }
                    // Create explosion effect before destroying
                    CreateExplosionEffect();
                    Destroy(this.gameObject);
                }
            }
        }
    }

    private void OnCollisionEnter(Collision coll)
    {
        GameObject otherGO = coll.gameObject;

        // Check for collisions with ProjectileHero (non-laser only)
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
                // Get the damage amount from the Main WEAP_DICT
                health -= Main.GET_WEAPON_DEFINITION(p.type).damageOnHit;
                // Destroy the projectile
                Destroy(otherGO);

                if (health <= 0)
                {
                    if (!calledShipDestroyed)
                    {
                        // Tell the Main singleton that this ship was destroyed
                        calledShipDestroyed = true;
                        Main.SHIP_DESTROYED(this);
                    }
                    // Create explosion effect before destroying
                    CreateExplosionEffect();
                    Destroy(this.gameObject);
                }
            }
            else
            {
                // Off screen, just destroy the projectile
                Destroy(otherGO);
            }
        }

        // Check for collisions with shield projectiles (ProjectileShield handles its own damage logic)
        ProjectileShield shieldProj = otherGO.GetComponent<ProjectileShield>();
        if (shieldProj != null)
        {
            // Shield projectile handles the damage/destruction logic itself
            // We don't need to do anything here - just let the collision happen
            Debug.Log($"[Enemy] Collision with shield projectile detected on {gameObject.name}");
        }
    }

    protected void CreateExplosionEffect()
    {
        // Get the size of this enemy based on its renderer bounds
        Renderer rend = GetComponentInChildren<Renderer>();
        float explosionSize = 1.5f; // Default minimum size

        if (rend != null)
        {
            // Use the largest dimension of the bounds
            float rendererSize = Mathf.Max(rend.bounds.size.x, rend.bounds.size.y, rend.bounds.size.z);
            // Ensure minimum visible explosion size (renderer bounds can be very small due to scale)
            explosionSize = Mathf.Max(rendererSize, 1.5f);
        }

        // Create explosion at this enemy's position with enemy reference for audio
        Explosion.CreateExplosion(transform.position, explosionSize, this);
    }
}
