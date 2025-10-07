using UnityEngine;

/// <summary>
/// EnemyShield provides health to individual shield GameObjects on Enemy_4
/// When health reaches 0, the GameObject is disabled
/// </summary>
public class EnemyShield : MonoBehaviour
{
    [Header("Shield Properties")]
    [Tooltip("Shield health points")]
    public float health = 10;

    private Vector3 initialPosition;
    private Quaternion initialRotation;

    void Start()
    {
        // Store initial transform for potential reset
        initialPosition = transform.localPosition;
        initialRotation = transform.localRotation;
    }

    /// <summary>
    /// Returns true if this shield is still active (health > 0)
    /// </summary>
    public bool isActive
    {
        get { return gameObject.activeInHierarchy; }
    }

    /// <summary>
    /// Reduces health by the damage amount. If health <= 0, disables the GameObject
    /// </summary>
    /// <param name="damage">Amount of damage to apply</param>
    public void TakeDamage(float damage)
    {
        health -= damage;

        if (health <= 0)
        {
            // Create explosion at shield's position (lighter, larger than normal)
            Renderer rend = GetComponentInChildren<Renderer>();
            float explosionSize = 3f; // Larger than normal enemies, lighter than boss death

            if (rend != null)
            {
                float rendererSize = Mathf.Max(rend.bounds.size.x, rend.bounds.size.y, rend.bounds.size.z);
                explosionSize = Mathf.Max(rendererSize * 2f, 3f);
            }

            // Shield explosions don't play enemy sounds (just visual effect)
            Explosion.CreateExplosion(transform.position, explosionSize);

            // Disable this GameObject when health is depleted
            gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// Resets the shield to full health and re-enables it
    /// </summary>
    public void ResetShield()
    {
        health = 10; // Reset to default health
        transform.localPosition = initialPosition;
        transform.localRotation = initialRotation;
        gameObject.SetActive(true);
    }
}
