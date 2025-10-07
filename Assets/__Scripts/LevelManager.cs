using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Manages level progression, objectives, and victory/failure conditions.
/// Singleton pattern ensures only one level manager exists.
/// </summary>
public class LevelManager : MonoBehaviour
{
    public static LevelManager S;

    [Header("Level Configuration")]
    [Tooltip("Current level data (set automatically from allLevels)")]
    public LevelData currentLevel;
    [Tooltip("Array of all level data in progression order")]
    public LevelData[] allLevels;

    [Header("Level State")]
    [Tooltip("Total enemies spawned this level")]
    public int enemiesSpawned = 0;
    [Tooltip("Total enemies killed this level")]
    public int enemiesKilled = 0;
    [Tooltip("Total boss enemies killed this level")]
    public int bossesKilled = 0;
    [Tooltip("Time when level started")]
    public float levelStartTime;
    [Tooltip("Level completion flag")]
    public bool levelComplete = false;
    [Tooltip("Level failure flag")]
    public bool levelFailed = false;

    [Header("Side Objective Tracking")]
    [Tooltip("Side objective completion flag")]
    public bool sideObjectiveCompleted = false;
    [Tooltip("Number of barrel roll kills this level")]
    public int barrelRollKills = 0;
    private float startingShieldLevel = 4;

    private static int persistentLevelIndex = 0; // Persists between scene loads

    private void Awake()
    {
        S = this;
    }

    private void Start()
    {
        // If no current level set, use persistent index
        if (currentLevel == null && allLevels != null && allLevels.Length > 0)
        {
            if (persistentLevelIndex >= 0 && persistentLevelIndex < allLevels.Length)
            {
                currentLevel = allLevels[persistentLevelIndex];
            }
            else
            {
                currentLevel = allLevels[0];
                persistentLevelIndex = 0;
            }
        }

        if (currentLevel == null)
        {
            Debug.LogError("No level data assigned to LevelManager!");
            return;
        }

        StartLevel();
    }

    public void StartLevel()
    {
        levelStartTime = Time.time;
        enemiesSpawned = 0;
        enemiesKilled = 0;
        bossesKilled = 0;
        levelComplete = false;
        levelFailed = false;
        sideObjectiveCompleted = false;
        barrelRollKills = 0;

        // Store starting shield level for no-damage objective
        if (Hero.S != null)
        {
            startingShieldLevel = Hero.S.shieldLevel;
        }

        Debug.Log($"Starting {currentLevel.levelName} - Objective: {currentLevel.objective}");
        if (!string.IsNullOrEmpty(currentLevel.sideObjectiveDescription))
        {
            Debug.Log($"Side Objective: {currentLevel.sideObjectiveDescription}");
        }

        // Tell Main to use this level's configuration
        if (Main.S != null)
        {
            Main.S.SetLevelData(currentLevel);
        }

        // Weapons now persist via WeaponPersistence system (initialized in WeaponInventory.Awake)
        // They reset to level 1 but keep types and active selection

        // Set starting shield level based on difficulty
        if (Hero.S != null)
        {
            Hero.S.shieldLevel = currentLevel.startingShieldLevel;
            Debug.Log($"[LevelManager] Shield reset to {currentLevel.startingShieldLevel}");
        }

        // Change background theme for this level
        if (BackgroundManager.S != null)
        {
            BackgroundManager.S.SetLevelBackground(currentLevel.levelNumber);
        }

        // Play level music
        if (MusicManager.S != null)
        {
            MusicManager.S.PlayLevelMusic(currentLevel.levelNumber);
        }

        // Show level start with slow-mo effect
        StartCoroutine(ShowLevelStart());
    }

    private System.Collections.IEnumerator ShowLevelStart()
    {
        // Slow-mo effect when level starts
        Time.timeScale = 0.3f;

        // Wait for 1 second (scaled time)
        yield return new WaitForSecondsRealtime(1.5f);

        // Resume normal time
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (levelComplete || levelFailed) return;
        if (currentLevel == null) return; // Safety check

        // Check time limit
        if (currentLevel.timeLimit > 0)
        {
            float elapsed = Time.time - levelStartTime;
            if (elapsed >= currentLevel.timeLimit)
            {
                FailLevel("Time's up!");
                return;
            }
        }

        // Check victory conditions
        CheckVictoryConditions();
    }

    public void RegisterEnemySpawned()
    {
        enemiesSpawned++;
    }

    public void RegisterEnemyKilled(Enemy enemy = null)
    {
        enemiesKilled++;

        // Debug what enemy type we received
        if (enemy != null)
        {
            Debug.Log($"[RegisterEnemyKilled] Enemy type: {enemy.GetType().Name}");
        }

        // Check if this was a boss
        if (enemy != null && enemy is Enemy_4)
        {
            bossesKilled++;
            Debug.Log($"[LevelManager] Boss killed! Total: {bossesKilled}/{currentLevel.bossesRequiredToKill}");
        }

        CheckVictoryConditions();
    }

    private void CheckVictoryConditions()
    {
        // Check boss kill requirement (if specified)
        if (currentLevel.bossesRequiredToKill > 0)
        {
            Debug.Log($"[Boss Level Check] Bosses killed: {bossesKilled}/{currentLevel.bossesRequiredToKill}");

            if (bossesKilled < currentLevel.bossesRequiredToKill)
            {
                Debug.Log($"[Boss Level] Need {currentLevel.bossesRequiredToKill - bossesKilled} more boss kills!");
                return; // Not enough bosses killed yet
            }

            // Boss killed! Now check if all on-screen enemies cleared
            Enemy[] remainingEnemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
            int onScreenEnemies = 0;

            foreach (Enemy enemy in remainingEnemies)
            {
                if (enemy != null && enemy.GetComponent<BoundsCheck>() != null)
                {
                    if (enemy.GetComponent<BoundsCheck>().isOnScreen)
                    {
                        onScreenEnemies++;
                    }
                }
            }

            if (onScreenEnemies > 0)
            {
                Debug.Log($"[Boss Level] Boss defeated but {onScreenEnemies} enemies still on screen - keep fighting!");
                return; // Not all on-screen enemies cleared
            }

            // All bosses killed AND screen cleared
            Debug.Log($"★ Boss Victory! All enemies cleared!");
            CompleteLevel();
            return;
        }

        // Regular level victory conditions
        if (enemiesKilled >= currentLevel.enemiesRequiredToKill)
        {
            // Check optional score threshold
            if (currentLevel.scoreThreshold > 0)
            {
                Debug.Log($"Score check: {ScoreManager.CURRENT_SCORE} / {currentLevel.scoreThreshold}");
                if (ScoreManager.CURRENT_SCORE >= currentLevel.scoreThreshold)
                {
                    CompleteLevel();
                }
                else
                {
                    Debug.Log("Waiting for score threshold...");
                }
            }
            else
            {
                Debug.Log($"Victory! Killed {enemiesKilled}/{currentLevel.enemiesRequiredToKill}");
                CompleteLevel();
            }
        }
    }

    private void CompleteLevel()
    {
        if (levelComplete) return;

        levelComplete = true;
        Debug.Log($"Level Complete! Killed {enemiesKilled}/{currentLevel.enemiesRequiredToKill} enemies");

        // Destroy all remaining enemies and award points
        DestroyRemainingEnemies();

        // Don't interrupt music - just continue playing level music
        // Music will change when next level starts (if different track)

        // Check and apply side objective reward BEFORE showing UI
        CheckSideObjective();
        if (sideObjectiveCompleted)
        {
            ApplySideObjectiveReward();
        }

        // Show level complete UI
        if (LevelCompleteUI.S != null)
        {
            float timeBonus = CalculateTimeBonus();
            LevelCompleteUI.S.ShowLevelComplete(currentLevel, timeBonus, sideObjectiveCompleted);
        }
    }

    void CheckSideObjective()
    {
        if (currentLevel.sideObjectiveType == LevelData.SideObjectiveType.None)
        {
            return; // No side objective
        }

        switch (currentLevel.sideObjectiveType)
        {
            case LevelData.SideObjectiveType.NoDamage:
                // Check if player took no damage
                if (Hero.S != null && Hero.S.shieldLevel >= startingShieldLevel)
                {
                    sideObjectiveCompleted = true;
                    Debug.Log("★ Side Objective Complete: No Damage Taken!");
                }
                break;

            case LevelData.SideObjectiveType.TimeLimit:
                // Check if completed within time limit
                float elapsed = Time.time - levelStartTime;
                if (elapsed <= currentLevel.sideObjectiveValue)
                {
                    sideObjectiveCompleted = true;
                    Debug.Log($"★ Side Objective Complete: Finished in {elapsed:F1}s (limit: {currentLevel.sideObjectiveValue}s)!");
                }
                break;

            case LevelData.SideObjectiveType.BarrelRollKills:
                // Check if enough barrel roll kills
                if (barrelRollKills >= currentLevel.sideObjectiveValue)
                {
                    sideObjectiveCompleted = true;
                    Debug.Log($"★ Side Objective Complete: {barrelRollKills} Barrel Roll Kills!");
                }
                break;

            case LevelData.SideObjectiveType.HighScore:
                // Check if score threshold met
                if (ScoreManager.CURRENT_SCORE >= currentLevel.sideObjectiveValue)
                {
                    sideObjectiveCompleted = true;
                    Debug.Log($"★ Side Objective Complete: Score {ScoreManager.CURRENT_SCORE}!");
                }
                break;
        }
    }

    void ApplySideObjectiveReward()
    {
        // Reward: +1 level to current weapon for next stage
        if (Hero.S != null && WeaponInventory.S != null)
        {
            eWeaponType currentWeapon = WeaponInventory.S.GetCurrentWeapon();
            int currentLevel = WeaponInventory.S.GetWeaponLevel(currentWeapon);
            int newLevel = Mathf.Min(currentLevel + 1, 5); // Max level 5

            // This will take effect when next level starts
            WeaponInventory.S.SetBonusWeaponLevel(currentWeapon, newLevel);

            Debug.Log($"★ BONUS REWARD: {currentWeapon} upgraded to Level {newLevel} for next stage!");
        }
    }

    private void DestroyRemainingEnemies()
    {
        // Find all enemies in the scene (using newer Unity API)
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);

        foreach (Enemy enemy in enemies)
        {
            if (enemy != null)
            {
                // Award points for the enemy using ScoreManager
                ScoreManager.ADD_SCORE(enemy, false);
                Debug.Log($"[LevelComplete] Awarded points for remaining {enemy.GetType().Name}");

                // Create explosion at enemy position
                Vector3 enemyPos = enemy.transform.position;

                // Get explosion size from enemy's renderer
                Renderer rend = enemy.GetComponentInChildren<Renderer>();
                float explosionSize = 1.5f; // Default
                if (rend != null)
                {
                    explosionSize = Mathf.Max(rend.bounds.size.x, rend.bounds.size.y, rend.bounds.size.z);
                    explosionSize = Mathf.Max(explosionSize, 1.5f); // Ensure minimum size
                }

                Explosion.CreateExplosion(enemyPos, explosionSize, enemy);

                // Destroy the enemy
                Destroy(enemy.gameObject);
            }
        }

        if (enemies.Length > 0)
        {
            Debug.Log($"[LevelComplete] Destroyed {enemies.Length} remaining enemies");
        }
    }

    private void FailLevel(string reason)
    {
        if (levelFailed) return;

        levelFailed = true;
        Debug.Log($"Level Failed: {reason}");

        // You can show a fail UI here or just restart
        Invoke("RestartLevel", 2f);
    }

    private float CalculateTimeBonus()
    {
        if (currentLevel.timeLimit <= 0) return 0f;

        float elapsed = Time.time - levelStartTime;
        float timeRemaining = currentLevel.timeLimit - elapsed;
        return Mathf.Max(0, timeRemaining * 100); // 100 points per second remaining
    }

    public void LoadNextLevel()
    {
        if (currentLevel.nextLevel != null)
        {
            // Save weapon state before level transition
            if (WeaponInventory.S != null)
            {
                WeaponInventory.S.SaveWeaponState();
            }

            // Find index of next level in allLevels array
            for (int i = 0; i < allLevels.Length; i++)
            {
                if (allLevels[i] == currentLevel.nextLevel)
                {
                    persistentLevelIndex = i;
                    break;
                }
            }

            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else
        {
            Debug.Log("No more levels! Game complete!");
            // Show victory screen or return to menu
            // For now, restart from level 1
            persistentLevelIndex = 0;
            ScoreManager.RESET_SCORE();
            WeaponPersistence.ResetAll(); // Reset weapons on game complete
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void RestartLevel()
    {
        // Keep same level index, just reload scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Get enemy type to spawn based on level percentages
    public int GetRandomEnemyType()
    {
        if (currentLevel == null)
        {
            Debug.LogError("GetRandomEnemyType: currentLevel is null!");
            return 0;
        }

        float roll = Random.Range(0f, 100f);
        float cumulative = 0f;

        cumulative += currentLevel.enemy0Percent;
        if (roll < cumulative) return 0;

        cumulative += currentLevel.enemy1Percent;
        if (roll < cumulative) return 1;

        cumulative += currentLevel.enemy2Percent;
        if (roll < cumulative) return 2;

        cumulative += currentLevel.enemy3Percent;
        if (roll < cumulative) return 3;

        cumulative += currentLevel.enemy4Percent;
        if (roll < cumulative) return 4;

        return 0; // Default to enemy 0
    }

    public bool ShouldStopSpawning()
    {
        // Stop spawning if level complete or failed
        if (levelComplete || levelFailed)
        {
            return true;
        }

        // Boss levels: Allow spawning until required boss count spawned, then stop
        if (currentLevel.bossesRequiredToKill > 0)
        {
            // Stop spawning once we've spawned enough bosses
            if (enemiesSpawned >= currentLevel.bossesRequiredToKill)
            {
                return true; // Boss(es) spawned, no more spawning
            }
            return false; // Keep spawning until boss count reached
        }

        return false;
    }
}
