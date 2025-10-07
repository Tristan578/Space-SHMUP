using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages Enemy_0 shields that orbit around the boss.
/// Acts as additional protection layer with spawning and release attacks.
/// </summary>
public class BossOrbitalShields : MonoBehaviour
{
    [Header("Orbital Shield Settings")]
    [Tooltip("Enemy_0 prefab to use for orbital shields")]
    public GameObject enemy0Prefab;
    [Tooltip("Maximum number of orbital shields")]
    public int maxOrbitalShields = 4;
    [Tooltip("Radius of orbit around boss")]
    public float orbitRadius = 5f;
    [Tooltip("Orbit rotation speed in degrees per second")]
    public float orbitSpeed = 90f;
    [Tooltip("Time between shield respawns when under max")]
    public float spawnInterval = 8f;

    [Header("Shield Properties")]
    [Tooltip("Health of each orbital shield (higher than normal Enemy_0)")]
    public int orbitalShieldHealth = 15;
    [Tooltip("Points awarded for destroying an orbital shield")]
    public int pointsPerShield = 200;

    private List<GameObject> orbitalShields = new List<GameObject>();
    private float currentAngle = 0f;
    private bool isActive = false;
    private float lastSpawnTime = 0f;

    void Update()
    {
        if (!isActive) return;

        // Update orbital angle
        currentAngle += orbitSpeed * Time.deltaTime;
        if (currentAngle >= 360f) currentAngle -= 360f;

        // Update shield positions
        UpdateOrbitalPositions();

        // Check for respawning
        if (orbitalShields.Count < maxOrbitalShields && Time.time - lastSpawnTime >= spawnInterval)
        {
            SpawnOrbitalShield();
        }

        // Clean up destroyed shields
        orbitalShields.RemoveAll(shield => shield == null);
    }

    void UpdateOrbitalPositions()
    {
        int validShields = orbitalShields.Count;
        if (validShields == 0) return;

        float angleStep = 360f / validShields;

        for (int i = 0; i < validShields; i++)
        {
            if (orbitalShields[i] == null) continue;

            // Calculate position on circular orbit
            float angle = currentAngle + (i * angleStep);
            float radians = angle * Mathf.Deg2Rad;

            Vector3 offset = new Vector3(
                Mathf.Cos(radians) * orbitRadius,
                Mathf.Sin(radians) * orbitRadius,
                0f
            );

            orbitalShields[i].transform.position = transform.position + offset;

            // Optional: Make shields face outward
            orbitalShields[i].transform.rotation = Quaternion.Euler(0, 0, angle);
        }
    }

    /// <summary>
    /// Activate orbital shield system with specified count
    /// </summary>
    public void ActivateShields(int count)
    {
        isActive = true;
        maxOrbitalShields = count;

        // Spawn initial shields
        for (int i = 0; i < count; i++)
        {
            SpawnOrbitalShield();
        }
    }

    /// <summary>
    /// Deactivate and clear all shields
    /// </summary>
    public void DeactivateShields()
    {
        isActive = false;
        ClearAllShields();
    }

    void SpawnOrbitalShield()
    {
        if (enemy0Prefab == null)
        {
            return;
        }

        // Spawn Enemy_0
        GameObject shield = Instantiate(enemy0Prefab);
        shield.transform.position = transform.position;

        // Modify Enemy_0 properties
        Enemy enemy = shield.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.health = orbitalShieldHealth;
            enemy.score = pointsPerShield;
            shield.tag = "OrbitalShield";
        }

        orbitalShields.Add(shield);
        lastSpawnTime = Time.time;
    }

    void ClearAllShields()
    {
        foreach (GameObject shield in orbitalShields)
        {
            if (shield != null)
            {
                // Get enemy component for explosion
                Enemy enemy = shield.GetComponent<Enemy>();
                if (enemy != null)
                {
                    // Award points and create explosion
                    Main.SHIP_DESTROYED(enemy);
                }

                Destroy(shield);
            }
        }
        orbitalShields.Clear();
    }

    /// <summary>
    /// Get count of active shields
    /// </summary>
    public int GetActiveShieldCount()
    {
        orbitalShields.RemoveAll(s => s == null);
        return orbitalShields.Count;
    }

    /// <summary>
    /// Check if orbital shields are protecting boss
    /// </summary>
    public bool HasActiveShields()
    {
        return GetActiveShieldCount() > 0;
    }

    /// <summary>
    /// Release all orbital shields - they become independent enemies that move toward player
    /// </summary>
    public void ReleaseShields()
    {
        foreach (GameObject shield in orbitalShields)
        {
            if (shield != null)
            {
                shield.tag = "Untagged";

                Enemy_0 enemy0 = shield.GetComponent<Enemy_0>();
                if (enemy0 != null)
                {
                    Vector3 directionToPlayer = (Hero.S.transform.position - shield.transform.position).normalized;
                    enemy0.speed = 15f;
                    shield.AddComponent<ReleasedOrbitalShield>().Initialize(directionToPlayer);
                }
            }
        }

        orbitalShields.Clear();
        isActive = false;
    }

    void OnDestroy()
    {
        ClearAllShields();
    }
}
