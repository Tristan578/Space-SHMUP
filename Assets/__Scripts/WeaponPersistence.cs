using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Static persistence system that carries weapon inventory across level transitions
/// Weapons reset to level 1 but types are preserved
/// </summary>
public static class WeaponPersistence
{
    // Tracks which weapon types the player has unlocked
    private static HashSet<eWeaponType> unlockedWeapons = new HashSet<eWeaponType>();

    // Tracks the currently active weapon selection
    private static eWeaponType activeWeapon = eWeaponType.blaster;

    // Flag to indicate if this is the first level (true start)
    private static bool isFirstLevel = true;

    /// <summary>
    /// Save current weapon state before level transition
    /// </summary>
    public static void SaveWeaponState(Dictionary<eWeaponType, int> weaponLevels, eWeaponType currentWeapon)
    {
        unlockedWeapons.Clear();

        // Save all unlocked weapons (level > 0)
        foreach (var kvp in weaponLevels)
        {
            if (kvp.Value > 0 && kvp.Key != eWeaponType.none && kvp.Key != eWeaponType.shield)
            {
                unlockedWeapons.Add(kvp.Key);
                Debug.Log($"[WeaponPersistence] Saved unlocked weapon: {kvp.Key}");
            }
        }

        // Save active weapon selection
        activeWeapon = currentWeapon;
        Debug.Log($"[WeaponPersistence] Saved active weapon: {activeWeapon}");

        // No longer first level
        isFirstLevel = false;
    }

    /// <summary>
    /// Restore weapon state at the start of a new level
    /// Returns dictionary with all unlocked weapons set to level 1
    /// </summary>
    public static Dictionary<eWeaponType, int> GetRestoredWeaponLevels()
    {
        Dictionary<eWeaponType, int> restoredLevels = new Dictionary<eWeaponType, int>();

        // Initialize all weapons to 0
        restoredLevels[eWeaponType.blaster] = 0;
        restoredLevels[eWeaponType.spread] = 0;
        restoredLevels[eWeaponType.phaser] = 0;
        restoredLevels[eWeaponType.missile] = 0;
        restoredLevels[eWeaponType.laser] = 0;
        restoredLevels[eWeaponType.shield] = 0;

        if (isFirstLevel)
        {
            // First level - only blaster at level 1
            restoredLevels[eWeaponType.blaster] = 1;
            Debug.Log("[WeaponPersistence] First level - starting with blaster only");
        }
        else
        {
            // Subsequent levels - restore all unlocked weapons at level 1
            foreach (eWeaponType weapon in unlockedWeapons)
            {
                restoredLevels[weapon] = 1;
                Debug.Log($"[WeaponPersistence] Restored {weapon} at level 1");
            }

            // Ensure blaster is always available
            if (!unlockedWeapons.Contains(eWeaponType.blaster))
            {
                restoredLevels[eWeaponType.blaster] = 1;
            }
        }

        return restoredLevels;
    }

    /// <summary>
    /// Get the weapon that should be active at level start
    /// </summary>
    public static eWeaponType GetActiveWeapon()
    {
        if (isFirstLevel)
        {
            return eWeaponType.blaster;
        }

        // Make sure active weapon is still unlocked
        if (unlockedWeapons.Contains(activeWeapon))
        {
            Debug.Log($"[WeaponPersistence] Restoring active weapon: {activeWeapon}");
            return activeWeapon;
        }

        // Fallback to blaster if active weapon not available
        Debug.Log($"[WeaponPersistence] Active weapon {activeWeapon} not available, using blaster");
        return eWeaponType.blaster;
    }

    /// <summary>
    /// Reset all persistence (for game restart or returning to menu)
    /// </summary>
    public static void ResetAll()
    {
        unlockedWeapons.Clear();
        activeWeapon = eWeaponType.blaster;
        isFirstLevel = true;
        Debug.Log("[WeaponPersistence] Reset all weapon persistence");
    }

    /// <summary>
    /// Check if this is the first level (true game start)
    /// </summary>
    public static bool IsFirstLevel()
    {
        return isFirstLevel;
    }
}
