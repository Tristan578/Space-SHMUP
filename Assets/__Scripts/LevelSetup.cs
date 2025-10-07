using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class LevelSetup : MonoBehaviour
{
#if UNITY_EDITOR
    [ContextMenu("Create All 10 Levels")]
    public void CreateAllLevels()
    {
        // Create folder if it doesn't exist
        if (!AssetDatabase.IsValidFolder("Assets/_LevelData"))
        {
            AssetDatabase.CreateFolder("Assets", "_LevelData");
        }

        // ACT 1: TRAINING GROUNDS (Levels 1-3)

        // Level 1 - First Contact
        LevelData level1 = ScriptableObject.CreateInstance<LevelData>();
        level1.levelNumber = 1;
        level1.levelName = "First Contact";
        level1.objective = "Destroy 20 enemies";
        level1.enemy0Percent = 100f;
        level1.enemy1Percent = 0f;
        level1.enemy2Percent = 0f;
        level1.enemy3Percent = 0f;
        level1.enemy4Percent = 0f;
        level1.spawnDelay = 2.0f;
        level1.totalEnemies = 25;
        level1.enemiesRequiredToKill = 20;
        level1.powerUpDropChance = 0.3f;
        level1.enemyHealthMultiplier = 1.0f; // Level 1: base health
        level1.enemySpeedMultiplier = 1.0f; // Level 1: base speed
        level1.startingShieldLevel = 4;
        level1.availablePowerUps = new eWeaponType[] { eWeaponType.blaster, eWeaponType.shield };
        AssetDatabase.CreateAsset(level1, "Assets/_LevelData/Level_1.asset");

        // Level 2 - Wave Riders
        LevelData level2 = ScriptableObject.CreateInstance<LevelData>();
        level2.levelNumber = 2;
        level2.levelName = "Wave Riders";
        level2.objective = "Destroy 30 enemies";
        level2.enemy0Percent = 70f;
        level2.enemy1Percent = 30f;
        level2.enemy2Percent = 0f;
        level2.enemy3Percent = 0f;
        level2.enemy4Percent = 0f;
        level2.spawnDelay = 1.5f;
        level2.totalEnemies = 40;
        level2.enemiesRequiredToKill = 30;
        level2.powerUpDropChance = 0.25f;
        level2.enemyHealthMultiplier = 1.1f; // +10% health
        level2.enemySpeedMultiplier = 1.15f; // +15% speed
        level2.startingShieldLevel = 4;
        level2.availablePowerUps = new eWeaponType[] { eWeaponType.blaster, eWeaponType.spread, eWeaponType.shield };
        AssetDatabase.CreateAsset(level2, "Assets/_LevelData/Level_2.asset");

        // Level 3 - Evasive Maneuvers
        LevelData level3 = ScriptableObject.CreateInstance<LevelData>();
        level3.levelNumber = 3;
        level3.levelName = "Evasive Maneuvers";
        level3.objective = "Destroy 40 enemies";
        level3.enemy0Percent = 40f;
        level3.enemy1Percent = 40f;
        level3.enemy2Percent = 20f;
        level3.enemy3Percent = 0f;
        level3.enemy4Percent = 0f;
        level3.spawnDelay = 1.2f;
        level3.totalEnemies = 50;
        level3.enemiesRequiredToKill = 40;
        level3.powerUpDropChance = 0.2f;
        level3.enemyHealthMultiplier = 1.2f; // +20% health
        level3.enemySpeedMultiplier = 1.3f; // +30% speed
        level3.startingShieldLevel = 3;
        level3.availablePowerUps = new eWeaponType[] { eWeaponType.blaster, eWeaponType.spread, eWeaponType.phaser, eWeaponType.shield };
        AssetDatabase.CreateAsset(level3, "Assets/_LevelData/Level_3.asset");

        // ACT 2: DEEP SPACE BATTLE (Levels 4-6)

        // Level 4 - Crossfire
        LevelData level4 = ScriptableObject.CreateInstance<LevelData>();
        level4.levelNumber = 4;
        level4.levelName = "Crossfire";
        level4.objective = "Destroy 50 enemies";
        level4.enemy0Percent = 30f;
        level4.enemy1Percent = 30f;
        level4.enemy2Percent = 30f;
        level4.enemy3Percent = 10f;
        level4.enemy4Percent = 0f;
        level4.spawnDelay = 1.0f;
        level4.totalEnemies = 60;
        level4.enemiesRequiredToKill = 50;
        level4.powerUpDropChance = 0.18f;
        level4.enemyHealthMultiplier = 1.3f; // +30% health
        level4.enemySpeedMultiplier = 1.45f; // +45% speed
        level4.startingShieldLevel = 3;
        level4.availablePowerUps = new eWeaponType[] { eWeaponType.blaster, eWeaponType.spread, eWeaponType.phaser, eWeaponType.missile, eWeaponType.shield };
        AssetDatabase.CreateAsset(level4, "Assets/_LevelData/Level_4.asset");

        // Level 5 - Siege
        LevelData level5 = ScriptableObject.CreateInstance<LevelData>();
        level5.levelNumber = 5;
        level5.levelName = "Siege";
        level5.objective = "Destroy 60 enemies";
        level5.enemy0Percent = 25f;
        level5.enemy1Percent = 25f;
        level5.enemy2Percent = 25f;
        level5.enemy3Percent = 25f;
        level5.enemy4Percent = 0f;
        level5.spawnDelay = 0.8f;
        level5.totalEnemies = 75;
        level5.enemiesRequiredToKill = 60;
        level5.powerUpDropChance = 0.15f;
        level5.enemyHealthMultiplier = 1.4f; // +40% health
        level5.enemySpeedMultiplier = 1.6f; // +60% speed
        level5.startingShieldLevel = 3;
        level5.availablePowerUps = new eWeaponType[] { eWeaponType.blaster, eWeaponType.spread, eWeaponType.phaser, eWeaponType.missile, eWeaponType.laser, eWeaponType.shield };
        AssetDatabase.CreateAsset(level5, "Assets/_LevelData/Level_5.asset");

        // Level 6 - Guardian BOSS
        LevelData level6 = ScriptableObject.CreateInstance<LevelData>();
        level6.levelNumber = 6;
        level6.levelName = "Guardian - BOSS";
        level6.objective = "Defeat the Guardian";
        level6.enemy0Percent = 30f;
        level6.enemy1Percent = 30f;
        level6.enemy2Percent = 0f;
        level6.enemy3Percent = 0f;
        level6.enemy4Percent = 40f; // Boss + support
        level6.spawnDelay = 2.0f;
        level6.totalEnemies = 25;
        level6.enemiesRequiredToKill = 15; // Includes boss
        level6.powerUpDropChance = 0.25f;
        level6.enemyHealthMultiplier = 1.5f; // +50% health (boss level)
        level6.enemySpeedMultiplier = 1.75f; // +75% speed
        level6.startingShieldLevel = 4;
        level6.availablePowerUps = new eWeaponType[] { eWeaponType.spread, eWeaponType.phaser, eWeaponType.missile, eWeaponType.laser, eWeaponType.shield };
        AssetDatabase.CreateAsset(level6, "Assets/_LevelData/Level_6.asset");

        // ACT 3: FINAL ASSAULT (Levels 7-10)

        // Level 7 - Onslaught
        LevelData level7 = ScriptableObject.CreateInstance<LevelData>();
        level7.levelNumber = 7;
        level7.levelName = "Onslaught";
        level7.objective = "Destroy 80 enemies";
        level7.enemy0Percent = 25f;
        level7.enemy1Percent = 25f;
        level7.enemy2Percent = 25f;
        level7.enemy3Percent = 25f;
        level7.enemy4Percent = 0f;
        level7.spawnDelay = 0.6f;
        level7.totalEnemies = 100;
        level7.enemiesRequiredToKill = 80;
        level7.powerUpDropChance = 0.12f;
        level7.enemyHealthMultiplier = 1.6f; // +60% health
        level7.enemySpeedMultiplier = 1.9f; // +90% speed
        level7.startingShieldLevel = 2;
        level7.availablePowerUps = new eWeaponType[] { eWeaponType.spread, eWeaponType.phaser, eWeaponType.missile, eWeaponType.laser, eWeaponType.shield };
        AssetDatabase.CreateAsset(level7, "Assets/_LevelData/Level_7.asset");

        // Level 8 - Chaos Theory
        LevelData level8 = ScriptableObject.CreateInstance<LevelData>();
        level8.levelNumber = 8;
        level8.levelName = "Chaos Theory";
        level8.objective = "Destroy 100 enemies";
        level8.enemy0Percent = 20f;
        level8.enemy1Percent = 25f;
        level8.enemy2Percent = 30f;
        level8.enemy3Percent = 25f;
        level8.enemy4Percent = 0f;
        level8.spawnDelay = 0.5f;
        level8.totalEnemies = 120;
        level8.enemiesRequiredToKill = 100;
        level8.powerUpDropChance = 0.1f;
        level8.enemyHealthMultiplier = 1.7f; // +70% health
        level8.enemySpeedMultiplier = 2.05f; // +105% speed
        level8.startingShieldLevel = 2;
        level8.availablePowerUps = new eWeaponType[] { eWeaponType.phaser, eWeaponType.missile, eWeaponType.laser, eWeaponType.shield };
        AssetDatabase.CreateAsset(level8, "Assets/_LevelData/Level_8.asset");

        // Level 9 - Endgame
        LevelData level9 = ScriptableObject.CreateInstance<LevelData>();
        level9.levelNumber = 9;
        level9.levelName = "Endgame";
        level9.objective = "Destroy 120 enemies";
        level9.enemy0Percent = 10f;
        level9.enemy1Percent = 20f;
        level9.enemy2Percent = 35f;
        level9.enemy3Percent = 35f;
        level9.enemy4Percent = 0f;
        level9.spawnDelay = 0.4f;
        level9.totalEnemies = 150;
        level9.enemiesRequiredToKill = 120;
        level9.powerUpDropChance = 0.08f;
        level9.enemyHealthMultiplier = 1.8f; // +80% health
        level9.enemySpeedMultiplier = 2.2f; // +120% speed
        level9.startingShieldLevel = 1;
        level9.availablePowerUps = new eWeaponType[] { eWeaponType.missile, eWeaponType.laser, eWeaponType.shield };
        AssetDatabase.CreateAsset(level9, "Assets/_LevelData/Level_9.asset");

        // Level 10 - Final Stand FINAL BOSS
        LevelData level10 = ScriptableObject.CreateInstance<LevelData>();
        level10.levelNumber = 10;
        level10.levelName = "Final Stand - THE COMMANDER";
        level10.objective = "Defeat The Commander";
        level10.enemy0Percent = 20f;
        level10.enemy1Percent = 20f;
        level10.enemy2Percent = 20f;
        level10.enemy3Percent = 20f;
        level10.enemy4Percent = 20f; // Final boss + waves
        level10.spawnDelay = 1.5f;
        level10.totalEnemies = 50;
        level10.enemiesRequiredToKill = 30;
        level10.powerUpDropChance = 0.15f;
        level10.enemyHealthMultiplier = 2.0f; // +100% health (FINAL BOSS!)
        level10.enemySpeedMultiplier = 2.5f; // +150% speed
        level10.startingShieldLevel = 3;
        level10.availablePowerUps = new eWeaponType[] { eWeaponType.spread, eWeaponType.phaser, eWeaponType.missile, eWeaponType.laser, eWeaponType.shield };
        AssetDatabase.CreateAsset(level10, "Assets/_LevelData/Level_10.asset");

        // Link levels together
        level1.nextLevel = level2;
        level2.nextLevel = level3;
        level3.nextLevel = level4;
        level4.nextLevel = level5;
        level5.nextLevel = level6;
        level6.nextLevel = level7;
        level7.nextLevel = level8;
        level8.nextLevel = level9;
        level9.nextLevel = level10;
        level10.nextLevel = null; // End of game

        // Mark all assets as dirty so Unity saves the changes
        EditorUtility.SetDirty(level1);
        EditorUtility.SetDirty(level2);
        EditorUtility.SetDirty(level3);
        EditorUtility.SetDirty(level4);
        EditorUtility.SetDirty(level5);
        EditorUtility.SetDirty(level6);
        EditorUtility.SetDirty(level7);
        EditorUtility.SetDirty(level8);
        EditorUtility.SetDirty(level9);
        EditorUtility.SetDirty(level10);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("✅ Created all 10 levels in Assets/_LevelData/");
        Debug.Log("Act 1 (Training): Levels 1-3");
        Debug.Log("Act 2 (Battle): Levels 4-6 (Boss at 6)");
        Debug.Log("Act 3 (Assault): Levels 7-10 (Final Boss at 10)");
    }
#endif
}
