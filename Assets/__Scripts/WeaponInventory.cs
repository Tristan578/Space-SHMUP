using UnityEngine;
using System.Collections.Generic;

public class WeaponInventory : MonoBehaviour
{
    public static WeaponInventory S; // Singleton

    [Header("Weapon Inventory")]
    private Dictionary<eWeaponType, int> weaponLevels = new Dictionary<eWeaponType, int>();
    private eWeaponType currentWeapon = eWeaponType.blaster;

    [Header("Shield")]
    public int maxShieldLevel = 4;

    private void Awake()
    {
        S = this;
        InitializeInventory();
    }

    private void InitializeInventory()
    {
        // Restore weapon inventory from persistence (carries between levels)
        weaponLevels = WeaponPersistence.GetRestoredWeaponLevels();

        // Restore active weapon selection
        currentWeapon = WeaponPersistence.GetActiveWeapon();

        Debug.Log($"[WeaponInventory] Initialized with active weapon: {currentWeapon}");

        // Apply restored weapon to hero after a brief delay (wait for Hero to initialize)
        StartCoroutine(ApplyRestoredWeaponDelayed());
    }

    System.Collections.IEnumerator ApplyRestoredWeaponDelayed()
    {
        // Wait for Hero to be ready
        yield return new WaitForSeconds(0.1f);

        if (Hero.S != null && weaponLevels.ContainsKey(currentWeapon) && weaponLevels[currentWeapon] > 0)
        {
            Hero.S.SwitchWeapon(currentWeapon, weaponLevels[currentWeapon]);
            Debug.Log($"[WeaponInventory] Applied restored weapon: {currentWeapon} Level {weaponLevels[currentWeapon]}");
        }

        // Update UI
        if (WeaponInventoryUI.S != null)
        {
            WeaponInventoryUI.S.RefreshAllWeapons();
        }
    }

    private void Update()
    {
        // Check for number key input to switch weapons
        if (Input.GetKeyDown(KeyCode.Alpha1)) TrySwitchWeapon(eWeaponType.blaster);
        if (Input.GetKeyDown(KeyCode.Alpha2)) TrySwitchWeapon(eWeaponType.spread);
        if (Input.GetKeyDown(KeyCode.Alpha3)) TrySwitchWeapon(eWeaponType.phaser);
        if (Input.GetKeyDown(KeyCode.Alpha4)) TrySwitchWeapon(eWeaponType.missile);
        if (Input.GetKeyDown(KeyCode.Alpha5)) TrySwitchWeapon(eWeaponType.laser);

        // Shield sacrifice on key 6 (only if shield level > 1)
        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            if (Hero.S != null && Hero.S.shieldLevel > 1)
            {
                Hero.S.SacrificeShield();
            }
            else if (Hero.S != null)
            {
                Debug.Log("Cannot sacrifice shield - need at least 2 shield levels!");
            }
        }
    }

    public void AddWeapon(eWeaponType type)
    {
        if (type == eWeaponType.none || type == eWeaponType.shield) return;

        // Increment weapon level
        if (weaponLevels.ContainsKey(type))
        {
            weaponLevels[type]++;
        }
        else
        {
            weaponLevels[type] = 1;
        }

        Debug.Log($"Weapon Inventory: {type} upgraded to level {weaponLevels[type]}");

        // Update UI
        if (WeaponInventoryUI.S != null)
        {
            WeaponInventoryUI.S.UpdateWeaponDisplay(type, weaponLevels[type]);
        }
    }

    public void TrySwitchWeapon(eWeaponType type)
    {
        // Check if weapon is unlocked (level > 0)
        if (!weaponLevels.ContainsKey(type) || weaponLevels[type] <= 0)
        {
            Debug.Log($"Weapon {type} not unlocked yet!");
            return;
        }

        // If already using this weapon, just refresh it (in case level changed)
        if (currentWeapon == type)
        {
            Debug.Log($"Refreshing {type} (Level {weaponLevels[type]})");
            // Re-apply weapon to update level
            if (Hero.S != null)
            {
                Hero.S.SwitchWeapon(type, weaponLevels[type]);
            }
            return;
        }

        // Switch weapon
        currentWeapon = type;
        Debug.Log($"Switched to {type} (Level {weaponLevels[type]})");

        // Apply weapon to hero
        if (Hero.S != null)
        {
            Hero.S.SwitchWeapon(type, weaponLevels[type]);
        }

        // Update UI
        if (WeaponInventoryUI.S != null)
        {
            WeaponInventoryUI.S.UpdateSelectedWeapon(type);
        }
    }

    public int GetWeaponLevel(eWeaponType type)
    {
        if (weaponLevels.ContainsKey(type))
        {
            return weaponLevels[type];
        }
        return 0;
    }

    public bool IsWeaponUnlocked(eWeaponType type)
    {
        return GetWeaponLevel(type) > 0;
    }

    public eWeaponType GetCurrentWeapon()
    {
        return currentWeapon;
    }

    public void ResetInventory()
    {
        InitializeInventory();
        currentWeapon = eWeaponType.blaster;

        // Update UI
        if (WeaponInventoryUI.S != null)
        {
            WeaponInventoryUI.S.RefreshAllWeapons();
        }
    }

    /// <summary>
    /// Get copy of weapon levels dictionary (for persistence)
    /// </summary>
    public Dictionary<eWeaponType, int> GetWeaponLevels()
    {
        return new Dictionary<eWeaponType, int>(weaponLevels);
    }

    /// <summary>
    /// Save current weapon state to persistence system (called before level transition)
    /// </summary>
    public void SaveWeaponState()
    {
        WeaponPersistence.SaveWeaponState(weaponLevels, currentWeapon);
        Debug.Log($"[WeaponInventory] Saved weapon state for next level");
    }

    /// <summary>
    /// Set bonus weapon level (from side objective reward)
    /// </summary>
    public void SetBonusWeaponLevel(eWeaponType type, int level)
    {
        if (type == eWeaponType.none || type == eWeaponType.shield) return;

        weaponLevels[type] = level;
        Debug.Log($"[WeaponInventory] Bonus weapon level set: {type} = {level}");

        // Save to persistence for next level
        WeaponPersistence.SaveWeaponState(weaponLevels, currentWeapon);
    }
}
