using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Main game controller - manages enemy spawning, weapon definitions, and game state.
/// Singleton pattern ensures only one Main controller exists in the scene.
/// </summary>
public class Main : MonoBehaviour
{
    static public Main S;
    static private Dictionary<eWeaponType, WeaponDefinition> WEAP_DICT;

    [Header("Enemy Spawning")]
    [Tooltip("Enable/disable enemy spawning")]
    public bool spawnEnemies = true;
    [Tooltip("Array of enemy prefabs to spawn")]
    public GameObject[] prefabEnemies;
    [Tooltip("Enemies spawned per second (overridden by level data)")]
    public float enemySpawnPerSecond = 0.5f;
    [Tooltip("Default distance from screen edge for enemy spawn")]
    public float enemyInsetDefault = 1.5f;

    [Header("Game Settings")]
    [Tooltip("Delay before restarting game after player death")]
    public float gameRestartDelay = 2f;
    [Tooltip("PowerUp prefab to spawn when enemies destroyed")]
    public GameObject prefabPowerUp;
    [Tooltip("Array of weapon definitions")]
    public WeaponDefinition[] weaponDefinitions;
    [Tooltip("Frequency distribution for power-up types")]
    public eWeaponType[] powerUpFrequency = new eWeaponType[]
    {
        eWeaponType.blaster, eWeaponType.blaster,
        eWeaponType.spread, eWeaponType.shield
    };

    private BoundsCheck bndCheck;
    private LevelData currentLevelData;
    private float currentPowerUpDropChance = 1f;

    [Header("Formation Spawning")]
    [Tooltip("Chance to spawn enemy formation instead of single enemy")]
    public float formationChance = 0.15f;
    private int consecutiveSingleSpawns = 0;

    private void Awake()
    {
        S = this;
        // Set bndCheck to reference the BoundsCheck component on this GameObject
        bndCheck = GetComponent<BoundsCheck>();

        // Invoke SpawnEnemy() once (once in 2 seconds, based on enemySpawnPerSecond)
        Invoke(nameof(SpawnEnemy), 1f / enemySpawnPerSecond);

        // A generic Dictionary with eWeaponType as the key
        WEAP_DICT = new Dictionary<eWeaponType, WeaponDefinition>();
        foreach (WeaponDefinition def in weaponDefinitions)
        {
            WEAP_DICT[def.type] = def;
        }
    }

    public void SpawnEnemy()
    {
        // Check if we should stop spawning (level limit reached)
        if (LevelManager.S != null && LevelManager.S.ShouldStopSpawning())
        {
            return; // Don't schedule more spawns
        }

        // if spawnEnemies is false, skip to the next invoke of SpawnEnemy()
        if (!spawnEnemies)
        {
            float delay = (currentLevelData != null) ? currentLevelData.spawnDelay : (1f / enemySpawnPerSecond);
            Invoke(nameof(SpawnEnemy), delay);
            return;
        }

        // Determine if we should spawn a formation (higher chance after many single spawns)
        consecutiveSingleSpawns++;
        bool shouldSpawnFormation = false;

        // Formation spawning logic - only for levels 3+
        if (LevelManager.S != null && LevelManager.S.currentLevel != null && LevelManager.S.currentLevel.levelNumber >= 3)
        {
            // Increase formation chance based on consecutive single spawns
            float adjustedFormationChance = formationChance + (consecutiveSingleSpawns * 0.05f);
            shouldSpawnFormation = Random.value < adjustedFormationChance;
        }

        if (shouldSpawnFormation)
        {
            // Spawn formation
            consecutiveSingleSpawns = 0;
            SpawnEnemyFormation();
        }
        else
        {
            // Spawn single enemy
            SpawnSingleEnemy();
        }

        // Invoke SpawnEnemy() again with level-based delay
        float spawnDelay = (currentLevelData != null) ? currentLevelData.spawnDelay : (1f / enemySpawnPerSecond);
        Invoke(nameof(SpawnEnemy), spawnDelay);
    }

    void SpawnSingleEnemy()
    {
        // Pick enemy type based on level data if available
        int ndx;
        if (LevelManager.S != null)
        {
            ndx = LevelManager.S.GetRandomEnemyType();
            LevelManager.S.RegisterEnemySpawned();
        }
        else
        {
            // Fallback to old random selection
            ndx = Random.Range(0, prefabEnemies.Length);
        }

        // Check if this is Enemy_2 (side spawner) by checking the prefab name
        bool isEnemy2 = prefabEnemies[ndx].name.Contains("Enemy_2");

        Vector3 spawnPos;
        Vector3 indicatorPos;
        float warningTime = 0.8f;

        if (isEnemy2)
        {
            // Enemy_2 spawns from the side - calculate side spawn position
            // Replicate Enemy_2's spawn logic
            Vector3 p0 = Vector3.zero;
            p0.x = -bndCheck.camWidth - enemyInsetDefault;
            p0.y = Random.Range(-bndCheck.camHeight, bndCheck.camHeight);

            // Randomly choose left or right side
            if (Random.value > 0.5f)
            {
                p0.x *= -1; // Spawn from right side instead
            }

            spawnPos = p0;

            // Place indicator at edge of visible screen (not off-screen)
            indicatorPos = p0;
            if (p0.x < 0)
            {
                // Left side spawn
                indicatorPos.x = -bndCheck.camWidth + 0.5f;
            }
            else
            {
                // Right side spawn
                indicatorPos.x = bndCheck.camWidth - 0.5f;
            }
        }
        else
        {
            // Normal top spawn for Enemy_0, Enemy_1, Enemy_3, Enemy_4
            float enemyInset = enemyInsetDefault;
            spawnPos = Vector3.zero;
            float xMin = -bndCheck.camWidth + enemyInset;
            float xMax = bndCheck.camWidth - enemyInset;
            spawnPos.x = Random.Range(xMin, xMax);
            spawnPos.y = bndCheck.camHeight + enemyInset;

            // Indicator at top edge of visible screen
            indicatorPos = spawnPos;
            indicatorPos.y = bndCheck.camHeight - 0.5f;
        }

        // Create spawn indicator
        SpawnIndicator.Create(indicatorPos, warningTime);

        // Delay actual enemy spawn by indicator duration
        StartCoroutine(SpawnSingleEnemyDelayed(ndx, spawnPos, warningTime, isEnemy2));
    }

    IEnumerator SpawnSingleEnemyDelayed(int enemyIndex, Vector3 spawnPos, float delay, bool isEnemy2 = false)
    {
        yield return new WaitForSeconds(delay);

        GameObject go = Instantiate<GameObject>(prefabEnemies[enemyIndex]);

        // Apply level difficulty multipliers
        if (currentLevelData != null)
        {
            Enemy enemy = go.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.health *= currentLevelData.enemyHealthMultiplier;
                enemy.speed *= currentLevelData.enemySpeedMultiplier;
            }
        }

        // Enemy_2 calculates its own position in Start(), so we handle it specially
        if (!isEnemy2)
        {
            go.transform.position = spawnPos;
        }
        else
        {
            // For Enemy_2, set the preset spawn position to match our indicator
            Enemy_2 enemy2 = go.GetComponent<Enemy_2>();
            if (enemy2 != null)
            {
                enemy2.usePresetSpawnPos = true;
                enemy2.presetP0 = spawnPos;
            }
        }
    }

    void SpawnEnemyFormation()
    {
        // Pick enemy type for the entire formation
        int ndx;
        if (LevelManager.S != null)
        {
            ndx = LevelManager.S.GetRandomEnemyType();
        }
        else
        {
            ndx = Random.Range(0, prefabEnemies.Length);
        }

        // Get formation type based on level
        int levelNum = (LevelManager.S != null && LevelManager.S.currentLevel != null) ? LevelManager.S.currentLevel.levelNumber : 1;
        FormationSpawner.FormationType formationType = FormationSpawner.GetRandomFormation(levelNum);

        // Calculate center spawn position
        float enemyInset = enemyInsetDefault;
        Vector3 centerPos = Vector3.zero;
        float xMin = -bndCheck.camWidth + enemyInset + 3f; // Extra inset for formations
        float xMax = bndCheck.camWidth - enemyInset - 3f;
        centerPos.x = Random.Range(xMin, xMax);
        centerPos.y = bndCheck.camHeight + enemyInset;

        // Start coroutine to spawn formation
        StartCoroutine(FormationSpawner.SpawnFormation(formationType, centerPos, prefabEnemies, ndx, currentLevelData));
    }

    void DelayedRestart()
    {
        // Invoke the Restart() method in gameRestartDelay seconds
        Invoke(nameof(Restart), gameRestartDelay);
    }

    void Restart()
    {
        // Reset score
        ScoreManager.RESET_SCORE();

        // Reload __Scene 0 to restart the game
        SceneManager.LoadScene("__Scene_0");
    }

    static public void HERO_DIED()
    {
        // Play game over music
        if (MusicManager.S != null)
        {
            MusicManager.S.PlayGameOverMusic();
        }

        S.DelayedRestart();
    }

    static public void SHIP_DESTROYED(Enemy e, bool barrelRollKill = false)
    {
        // Add score for destroyed enemy
        ScoreManager.ADD_SCORE(e, barrelRollKill);

        // Notify level manager with enemy reference for boss tracking
        if (LevelManager.S != null)
        {
            LevelManager.S.RegisterEnemyKilled(e);
        }

        // Potentially generate a PowerUp
        if (S.prefabPowerUp != null)
        {
            // Use level-based drop chance or enemy's drop chance
            float dropChance = (S.currentLevelData != null) ? S.currentLevelData.powerUpDropChance : e.powerUpDropChance;

            if (Random.value <= dropChance)
            {
                // Choose which PowerUp to pick randomly
                eWeaponType puType = eWeaponType.none; // Default to none

                // Use level's available power-ups if defined
                if (S.currentLevelData != null && S.currentLevelData.availablePowerUps.Length > 0)
                {
                    int randomIndex = Random.Range(0, S.currentLevelData.availablePowerUps.Length);
                    puType = S.currentLevelData.availablePowerUps[randomIndex];
                }
                else if (S.powerUpFrequency.Length > 0)
                {
                    // Fallback to old system
                    int randomIndex = Random.Range(0, S.powerUpFrequency.Length);
                    puType = S.powerUpFrequency[randomIndex];
                }

                // Spawn the PowerUp
                GameObject go = Instantiate<GameObject>(S.prefabPowerUp);
                PowerUp pu = go.GetComponent<PowerUp>();
                // Set it to the proper type
                pu.type = puType;
                // Set the PowerUp's position to the Enemy's position
                pu.transform.position = e.transform.position;
            }
        }
    }

    /// <summary>
    /// Set current level configuration (called by LevelManager)
    /// </summary>
    public void SetLevelData(LevelData levelData)
    {
        currentLevelData = levelData;
        currentPowerUpDropChance = levelData.powerUpDropChance;
    }

    /// <summary>
    /// Get weapon definition from dictionary by weapon type
    /// </summary>
    static public WeaponDefinition GET_WEAPON_DEFINITION(eWeaponType wt)
    {
        if (WEAP_DICT.ContainsKey(wt))
        {
            return (WEAP_DICT[wt]);
        }

        return (new WeaponDefinition());
    }
}
