using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Shield projectile fired when player picks up shield power-up at max shield level
/// Rotates rapidly and damages all enemies it hits
/// </summary>
[RequireComponent(typeof(BoundsCheck))]
[RequireComponent(typeof(Rigidbody))]
public class ProjectileShield : MonoBehaviour
{
    [Header("Shield Projectile Settings")]
    public float damage = 10f;
    public float speed = 20f;
    public float rotationSpeed = 720f; // degrees per second

    private BoundsCheck bndCheck;
    private Rigidbody rigid;
    private HashSet<Enemy> hitEnemies = new HashSet<Enemy>(); // Track enemies already hit

    void Awake()
    {
        bndCheck = GetComponent<BoundsCheck>();
        rigid = GetComponent<Rigidbody>();

        Debug.Log($"[ProjectileShield] Created on layer {gameObject.layer}, isTrigger: {GetComponent<Collider>()?.isTrigger}");
    }

    void Start()
    {
        // Velocity is set by Hero.CreateShieldRingProjectile() when created
        // Only set velocity if it hasn't been set yet (for backward compatibility)
        if (rigid.linearVelocity.magnitude < 0.1f && speed > 0)
        {
            rigid.linearVelocity = Vector3.up * speed;
        }
    }

    void Update()
    {
        // Rotate rapidly in multiple axes for visual effect
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        transform.Rotate(Vector3.right, rotationSpeed * 0.5f * Time.deltaTime);

        // Check if the projectile is off the screen (any direction)
        if (bndCheck.LocIs(BoundsCheck.eScreenLocs.offUp) ||
            bndCheck.LocIs(BoundsCheck.eScreenLocs.offDown) ||
            bndCheck.LocIs(BoundsCheck.eScreenLocs.offLeft) ||
            bndCheck.LocIs(BoundsCheck.eScreenLocs.offRight))
        {
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter(Collision coll)
    {
        Debug.Log($"[ProjectileShield] Collision detected with: {coll.gameObject.name} (Layer {coll.gameObject.layer})");
        GameObject otherGO = coll.gameObject;

        // PRIORITY 1: Check if this is a boss shield orb (EnemyShield component)
        EnemyShield bossShield = otherGO.GetComponent<EnemyShield>();
        if (bossShield != null && bossShield.isActive)
        {
            // Hit boss shield - damage the shield, not the boss core
            float shieldDamage = damage / 3f; // Reduced damage to boss shields too
            bossShield.TakeDamage(shieldDamage);
            Debug.Log($"[ProjectileShield] Hit boss shield - dealt {shieldDamage} damage");
            return; // Shield projectile passes through, don't damage core
        }

        // PRIORITY 2: Check for collision with enemy core
        Enemy enemy = otherGO.GetComponent<Enemy>();
        Debug.Log($"[ProjectileShield] Enemy component found: {enemy != null}");
        if (enemy != null)
        {
            // Only damage each enemy once
            if (!hitEnemies.Contains(enemy))
            {
                hitEnemies.Add(enemy);

                // Calculate actual damage (reduce for boss enemies)
                float actualDamage = damage;
                bool isBoss = otherGO.GetComponent<Enemy_4>() != null;

                if (isBoss)
                {
                    actualDamage = damage / 3f; // 1/3 damage against bosses
                    Debug.Log($"[ProjectileShield] Boss detected - reducing damage to {actualDamage}");
                }

                // Apply damage
                float oldHealth = enemy.health;
                enemy.health -= actualDamage;
                Debug.Log($"[ProjectileShield] Damaged {enemy.gameObject.name}: {oldHealth} -> {enemy.health} (damage: {actualDamage})");

                // Check if enemy is destroyed
                if (enemy.health <= 0)
                {

                    // Trigger explosion at enemy position
                    Renderer rend = enemy.GetComponentInChildren<Renderer>();
                    float explosionSize = 1.5f; // Default minimum size
                    if (rend != null)
                    {
                        float rendererSize = Mathf.Max(rend.bounds.size.x, rend.bounds.size.y, rend.bounds.size.z);
                        // Ensure minimum visible explosion size
                        explosionSize = Mathf.Max(rendererSize, 1.5f);
                    }
                    Explosion.CreateExplosion(enemy.transform.position, explosionSize, enemy);

                    // Call SHIP_DESTROYED which handles scoring and cleanup
                    Main.SHIP_DESTROYED(enemy);

                    // Destroy enemy
                    Debug.Log($"[ProjectileShield] Destroying enemy: {enemy.gameObject.name}");
                    Destroy(enemy.gameObject);
                }
                else
                {
                    Debug.Log($"[ProjectileShield] Enemy {enemy.gameObject.name} survived with {enemy.health} health");
                }
            }
            // Don't destroy shield projectile - it passes through
        }
    }
}
