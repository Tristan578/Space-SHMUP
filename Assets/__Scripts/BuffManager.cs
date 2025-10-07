using UnityEngine;
using System.Collections;

/// <summary>
/// Manages temporary power-up buffs for the player
/// </summary>
public class BuffManager : MonoBehaviour
{
    public static BuffManager S; // Singleton

    [Header("Buff Durations")]
    public float rapidFireDuration = 8f;
    public float doubleScoreDuration = 10f;

    [Header("Buff State")]
    public bool rapidFireActive = false;
    public bool doubleScoreActive = false;
    public float rapidFireTimeRemaining = 0f;
    public float doubleScoreTimeRemaining = 0f;

    void Awake()
    {
        if (S == null)
        {
            S = this;
        }
        else
        {
            Debug.LogError("BuffManager.Awake() - Attempted to assign second BuffManager.S!");
            Destroy(gameObject);
        }
    }

    void Update()
    {
        // Update rapid fire buff
        if (rapidFireActive)
        {
            rapidFireTimeRemaining -= Time.deltaTime;
            if (rapidFireTimeRemaining <= 0)
            {
                rapidFireActive = false;
                rapidFireTimeRemaining = 0f;
                Debug.Log("Rapid Fire buff expired");
            }
        }

        // Update double score buff
        if (doubleScoreActive)
        {
            doubleScoreTimeRemaining -= Time.deltaTime;
            if (doubleScoreTimeRemaining <= 0)
            {
                doubleScoreActive = false;
                doubleScoreTimeRemaining = 0f;
                Debug.Log("Double Score buff expired");
            }
        }
    }

    /// <summary>
    /// Activate screen clear - destroys all enemies on screen
    /// </summary>
    public static void ACTIVATE_SCREEN_CLEAR()
    {
        Debug.Log("★★★ SCREEN CLEAR ACTIVATED! ★★★");

        // Find all enemies in the scene
        Enemy[] allEnemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);

        foreach (Enemy enemy in allEnemies)
        {
            // Create explosion at enemy position
            Renderer rend = enemy.GetComponentInChildren<Renderer>();
            float explosionSize = 1.5f;
            if (rend != null)
            {
                float rendererSize = Mathf.Max(rend.bounds.size.x, rend.bounds.size.y, rend.bounds.size.z);
                explosionSize = Mathf.Max(rendererSize, 1.5f);
            }
            Explosion.CreateExplosion(enemy.transform.position, explosionSize, enemy);

            // Award points (no barrel roll bonus for screen clear)
            Main.SHIP_DESTROYED(enemy, false);

            // Destroy enemy
            Destroy(enemy.gameObject);
        }

        Debug.Log($"Screen Clear destroyed {allEnemies.Length} enemies!");
    }

    /// <summary>
    /// Activate rapid fire buff
    /// </summary>
    public static void ACTIVATE_RAPID_FIRE()
    {
        if (S == null) return;

        S.rapidFireActive = true;
        S.rapidFireTimeRemaining = S.rapidFireDuration;
        Debug.Log($"★ RAPID FIRE ACTIVATED! {S.rapidFireDuration}s ★");
    }

    /// <summary>
    /// Activate double score buff
    /// </summary>
    public static void ACTIVATE_DOUBLE_SCORE()
    {
        if (S == null) return;

        S.doubleScoreActive = true;
        S.doubleScoreTimeRemaining = S.doubleScoreDuration;
        Debug.Log($"★ DOUBLE SCORE ACTIVATED! {S.doubleScoreDuration}s ★");
    }

    /// <summary>
    /// Get fire rate multiplier (for rapid fire buff)
    /// </summary>
    public static float GET_FIRE_RATE_MULTIPLIER()
    {
        if (S != null && S.rapidFireActive)
        {
            return 2f; // 2x fire rate
        }
        return 1f;
    }

    /// <summary>
    /// Get score multiplier (for double score buff)
    /// </summary>
    public static float GET_SCORE_MULTIPLIER()
    {
        if (S != null && S.doubleScoreActive)
        {
            return 2f; // 2x score
        }
        return 1f;
    }
}
