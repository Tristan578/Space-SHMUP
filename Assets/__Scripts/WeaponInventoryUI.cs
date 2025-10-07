using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class WeaponInventoryUI : MonoBehaviour
{
    public static WeaponInventoryUI S; // Singleton

    [System.Serializable]
    public class WeaponSlot
    {
        public eWeaponType weaponType;
        public GameObject slotObject;
        public Image iconImage;
        public Image backgroundImage;
        public TextMeshProUGUI levelText;
        public Color unlockedColor = Color.white;
        public Color lockedColor = new Color(0.3f, 0.3f, 0.3f, 0.5f);
        public Color selectedColor = new Color(1f, 1f, 0.5f, 1f); // Yellow tint when selected
    }

    [Header("Weapon Slots")]
    public WeaponSlot[] weaponSlots;

    [Header("Weapon Icon Sprites")]
    public Sprite iconBlaster;
    public Sprite iconSpread;
    public Sprite iconPhaser;
    public Sprite iconMissile;
    public Sprite iconLaser;
    public Sprite iconShield;

    [Header("Shield Slot")]
    public GameObject shieldSlotObject;
    public Image shieldIconImage;
    public Image shieldBackgroundImage;
    public TextMeshProUGUI shieldLevelText;
    public Color shieldMaxColor = new Color(0.5f, 1f, 0.5f, 1f); // Green when max

    [Header("Visual Effects")]
    public float iconBaseAlpha = 0.6f; // Translucency for icons
    public float pulseSpeed = 2f;
    public float pulseMinAlpha = 0.4f;
    public float pulseMaxAlpha = 1f;
    public float flickerSpeed = 0.5f;
    public float flickerMinAlpha = 0.5f;
    public float flickerMaxAlpha = 0.7f;
    public Color selectedGlowColor = new Color(1f, 0.9f, 0.3f, 1f); // Yellow glow
    public float glowPulseSpeed = 3f;

    private bool shouldPulseShield = false;
    private float pulseTimer = 0f;
    private float flickerTimer = 0f;
    private float glowTimer = 0f;
    private eWeaponType currentSelectedWeapon = eWeaponType.none;

    private void Awake()
    {
        S = this;
    }

    private void Start()
    {
        LoadWeaponIcons();
        ForceIconSizes(); // Ensure icons are visible size
        RefreshAllWeapons();
    }

    void ForceIconSizes()
    {
        // Force icon sizes to be large and visible
        foreach (WeaponSlot slot in weaponSlots)
        {
            if (slot.iconImage != null)
            {
                slot.iconImage.rectTransform.sizeDelta = new Vector2(64, 64);
                Debug.Log($"[WeaponInventoryUI] Set {slot.weaponType} icon size to 64x64");
            }
        }

        if (shieldIconImage != null)
        {
            shieldIconImage.rectTransform.sizeDelta = new Vector2(64, 64);
            Debug.Log("[WeaponInventoryUI] Set shield icon size to 64x64");
        }
    }

    void LoadWeaponIcons()
    {
        // Assign sprites to weapon slot icon images
        foreach (WeaponSlot slot in weaponSlots)
        {
            if (slot.iconImage == null) continue;

            Sprite iconSprite = GetWeaponIconSprite(slot.weaponType);
            if (iconSprite != null)
            {
                slot.iconImage.sprite = iconSprite;
                Debug.Log($"[WeaponInventoryUI] Loaded icon for {slot.weaponType}");
            }
            else
            {
                Debug.LogWarning($"[WeaponInventoryUI] No icon sprite assigned for {slot.weaponType}");
            }
        }

        // Assign shield icon
        if (shieldIconImage != null && iconShield != null)
        {
            shieldIconImage.sprite = iconShield;
            Debug.Log("[WeaponInventoryUI] Loaded shield icon");
        }
    }

    Sprite GetWeaponIconSprite(eWeaponType type)
    {
        switch (type)
        {
            case eWeaponType.blaster: return iconBlaster;
            case eWeaponType.spread: return iconSpread;
            case eWeaponType.phaser: return iconPhaser;
            case eWeaponType.missile: return iconMissile;
            case eWeaponType.laser: return iconLaser;
            default: return null;
        }
    }

    private void Update()
    {
        // Handle shield pulsing effect
        if (shouldPulseShield && shieldBackgroundImage != null)
        {
            pulseTimer += Time.deltaTime * pulseSpeed;
            float alpha = Mathf.Lerp(pulseMinAlpha, pulseMaxAlpha, (Mathf.Sin(pulseTimer) + 1f) / 2f);

            Color color = shieldBackgroundImage.color;
            color.a = alpha;
            shieldBackgroundImage.color = color;
        }

        // Handle flickering effect on all weapon icons
        flickerTimer += Time.deltaTime * flickerSpeed;
        float flickerAlpha = Mathf.Lerp(flickerMinAlpha, flickerMaxAlpha, (Mathf.Sin(flickerTimer) + 1f) / 2f);

        foreach (WeaponSlot slot in weaponSlots)
        {
            if (slot.iconImage != null)
            {
                Color color = slot.iconImage.color;
                color.a = flickerAlpha;
                slot.iconImage.color = color;
            }
        }

        // Flicker shield icon too
        if (shieldIconImage != null && Hero.S != null && Hero.S.shieldLevel > 0)
        {
            Color color = shieldIconImage.color;
            color.a = flickerAlpha;
            shieldIconImage.color = color;
        }

        // Handle glowing outline for selected weapon
        glowTimer += Time.deltaTime * glowPulseSpeed;
        float glowIntensity = (Mathf.Sin(glowTimer) + 1f) / 2f; // 0 to 1

        WeaponSlot selectedSlot = GetWeaponSlot(currentSelectedWeapon);
        if (selectedSlot != null && selectedSlot.backgroundImage != null)
        {
            // Pulse the glow color
            Color glowColor = Color.Lerp(Color.white, selectedGlowColor, glowIntensity);
            selectedSlot.backgroundImage.color = glowColor;
        }
    }

    public void RefreshAllWeapons()
    {
        foreach (WeaponSlot slot in weaponSlots)
        {
            int level = WeaponInventory.S.GetWeaponLevel(slot.weaponType);
            UpdateWeaponDisplay(slot.weaponType, level);
        }

        // Update selected weapon highlight
        eWeaponType current = WeaponInventory.S.GetCurrentWeapon();
        UpdateSelectedWeapon(current);

        // Update shield
        if (Hero.S != null)
        {
            UpdateShieldDisplay((int)Hero.S.shieldLevel);
        }
    }

    public void UpdateWeaponDisplay(eWeaponType type, int level)
    {
        WeaponSlot slot = GetWeaponSlot(type);
        if (slot == null) return;

        // Update level text
        if (slot.levelText != null)
        {
            slot.levelText.text = level.ToString();
        }

        // Update visual state (locked/unlocked)
        bool isUnlocked = level > 0;

        if (slot.iconImage != null)
        {
            // Set translucent white color (flickering will adjust alpha in Update)
            Color iconColor = Color.white;
            iconColor.a = iconBaseAlpha;
            slot.iconImage.color = iconColor;
        }

        if (slot.backgroundImage != null)
        {
            slot.backgroundImage.color = isUnlocked ? slot.unlockedColor : slot.lockedColor;
        }
    }

    public void UpdateSelectedWeapon(eWeaponType type)
    {
        currentSelectedWeapon = type; // Track for glow effect in Update

        foreach (WeaponSlot slot in weaponSlots)
        {
            if (slot.backgroundImage != null)
            {
                bool isSelected = (slot.weaponType == type);
                bool isUnlocked = WeaponInventory.S.IsWeaponUnlocked(slot.weaponType);

                if (isSelected && isUnlocked)
                {
                    // Selected weapon - glow will be applied in Update()
                    slot.backgroundImage.color = selectedGlowColor;
                }
                else if (isUnlocked)
                {
                    // Normal unlocked color
                    slot.backgroundImage.color = slot.unlockedColor;
                }
                else
                {
                    // Locked color
                    slot.backgroundImage.color = slot.lockedColor;
                }
            }
        }
    }

    public void UpdateShieldDisplay(int shieldLevel)
    {
        if (shieldLevelText != null)
        {
            shieldLevelText.text = shieldLevel.ToString();
        }

        // Check if shield is at max level
        bool isMaxShield = (shieldLevel >= 4);

        if (isMaxShield)
        {
            // Start pulsing effect
            shouldPulseShield = true;
            if (shieldBackgroundImage != null)
            {
                shieldBackgroundImage.color = shieldMaxColor;
            }
        }
        else
        {
            // Stop pulsing effect
            shouldPulseShield = false;
            if (shieldBackgroundImage != null)
            {
                Color normalColor = Color.white;
                normalColor.a = 1f;
                shieldBackgroundImage.color = normalColor;
            }
        }

        // Darken shield if at 0 (dead)
        if (shieldLevel <= 0)
        {
            if (shieldIconImage != null)
            {
                shieldIconImage.color = new Color(0.3f, 0.3f, 0.3f, 0.5f);
            }
        }
        else
        {
            if (shieldIconImage != null)
            {
                shieldIconImage.color = Color.white;
            }
        }
    }

    private WeaponSlot GetWeaponSlot(eWeaponType type)
    {
        foreach (WeaponSlot slot in weaponSlots)
        {
            if (slot.weaponType == type)
            {
                return slot;
            }
        }
        return null;
    }

    // Called when hero picks up a weapon power-up
    public void OnWeaponPickup(eWeaponType type, int newLevel)
    {
        UpdateWeaponDisplay(type, newLevel);
    }

    // Called when hero's shield level changes
    public void OnShieldChanged(int newShieldLevel)
    {
        UpdateShieldDisplay(newShieldLevel);
    }
}
