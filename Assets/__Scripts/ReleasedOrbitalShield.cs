using UnityEngine;

/// <summary>
/// Component added to orbital shields when released by boss.
/// Makes them fly toward the player's last known position at increased speed.
/// </summary>
public class ReleasedOrbitalShield : MonoBehaviour
{
    private Vector3 flyDirection;
    private float speed = 15f;
    private bool initialized = false;

    /// <summary>
    /// Initialize released shield with direction toward player
    /// </summary>
    public void Initialize(Vector3 direction)
    {
        flyDirection = direction.normalized;
        initialized = true;
    }

    void Update()
    {
        if (!initialized) return;

        // Move in the direction set when released
        transform.position += flyDirection * speed * Time.deltaTime;

        // Disable the normal Enemy_0 movement
        Enemy_0 enemy0 = GetComponent<Enemy_0>();
        if (enemy0 != null)
        {
            enemy0.enabled = false; // Disable normal Enemy_0 behavior
        }
    }
}
