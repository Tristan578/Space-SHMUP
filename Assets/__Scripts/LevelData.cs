using UnityEngine;

[CreateAssetMenu(fileName = "Level_", menuName = "Space SHMUP/Level Data")]
public class LevelData : ScriptableObject
{
    [Header("Level Info")]
    public int levelNumber = 1;
    public string levelName = "Training Mission";
    public string objective = "Destroy 20 enemies";

    [Header("Enemy Spawn Configuration")]
    [Range(0f, 100f)] public float enemy0Percent = 50f;
    [Range(0f, 100f)] public float enemy1Percent = 25f;
    [Range(0f, 100f)] public float enemy2Percent = 15f;
    [Range(0f, 100f)] public float enemy3Percent = 10f;
    [Range(0f, 100f)] public float enemy4Percent = 0f; // Boss

    [Header("Difficulty Settings")]
    public float spawnDelay = 2.5f; // Time between spawns
    public int enemiesPerWave = 3; // How many enemies to spawn at once
    public int totalEnemies = 20; // Total enemies to spawn
    public float powerUpDropChance = 0.15f; // Chance for power-up drop

    [Header("Enemy Difficulty Multipliers")]
    public float enemyHealthMultiplier = 1f; // Multiplies enemy base health
    public float enemySpeedMultiplier = 1f; // Multiplies enemy base speed

    [Header("Victory Conditions")]
    public int enemiesRequiredToKill = 15; // How many to kill to complete
    public int bossesRequiredToKill = 0; // How many bosses (Enemy_4) required (0 = disabled)
    public int scoreThreshold = 0; // Optional score requirement (0 = disabled)
    public float timeLimit = 0f; // Optional time limit in seconds (0 = disabled)

    [Header("Side Objective (Optional Bonus)")]
    public string sideObjectiveDescription = ""; // e.g., "Complete without taking damage"
    public enum SideObjectiveType { None, NoDamage, TimeLimit, BarrelRollKills, HighScore }
    public SideObjectiveType sideObjectiveType = SideObjectiveType.None;
    public float sideObjectiveValue = 0f; // Time in seconds, score threshold, or barrel roll count
    public bool sideObjectiveCompleted = false; // Set at runtime

    [Header("Player Starting State")]
    public int startingShieldLevel = 4; // Shield level when starting this level (1-4)

    [Header("Power-Up Pool")]
    public eWeaponType[] availablePowerUps = new eWeaponType[]
    {
        eWeaponType.blaster,
        eWeaponType.spread,
        eWeaponType.shield
    }; // Which power-ups can drop in this level

    [Header("Next Level")]
    public LevelData nextLevel; // Reference to next level data

    // Validate that percentages add up to ~100
    private void OnValidate()
    {
        float total = enemy0Percent + enemy1Percent + enemy2Percent + enemy3Percent + enemy4Percent;
        if (Mathf.Abs(total - 100f) > 0.1f && total > 0)
        {
            Debug.LogWarning($"Level {levelNumber}: Enemy percentages add up to {total}% (should be 100%)");
        }
    }
}
