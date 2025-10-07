using UnityEngine;
using UnityEngine.UI;

public class WeaponIconDebugger : MonoBehaviour
{
    void Start()
    {
        // Wait a frame for WeaponInventoryUI to initialize
        Invoke("DebugIconStates", 0.1f);
    }

    void DebugIconStates()
    {
        if (WeaponInventoryUI.S == null)
        {
            Debug.LogError("[IconDebugger] WeaponInventoryUI.S is null!");
            return;
        }

        Debug.Log("=== WEAPON ICON DEBUG ===");

        foreach (var slot in WeaponInventoryUI.S.weaponSlots)
        {
            if (slot.iconImage == null)
            {
                Debug.LogWarning($"[IconDebugger] {slot.weaponType} iconImage is NULL");
                continue;
            }

            Debug.Log($"[IconDebugger] {slot.weaponType}:");
            Debug.Log($"  - GameObject Active: {slot.iconImage.gameObject.activeInHierarchy}");
            Debug.Log($"  - Component Enabled: {slot.iconImage.enabled}");
            Debug.Log($"  - Sprite: {(slot.iconImage.sprite != null ? slot.iconImage.sprite.name : "NULL")}");
            Debug.Log($"  - Color: {slot.iconImage.color}");
            Debug.Log($"  - RectTransform Size: {slot.iconImage.rectTransform.sizeDelta}");
            Debug.Log($"  - RectTransform Scale: {slot.iconImage.rectTransform.localScale}");
            Debug.Log($"  - Canvas Renderer Cull: {slot.iconImage.canvasRenderer.cull}");
        }

        // Check shield icon
        if (WeaponInventoryUI.S.shieldIconImage != null)
        {
            var shield = WeaponInventoryUI.S.shieldIconImage;
            Debug.Log($"[IconDebugger] Shield:");
            Debug.Log($"  - GameObject Active: {shield.gameObject.activeInHierarchy}");
            Debug.Log($"  - Component Enabled: {shield.enabled}");
            Debug.Log($"  - Sprite: {(shield.sprite != null ? shield.sprite.name : "NULL")}");
            Debug.Log($"  - Color: {shield.color}");
            Debug.Log($"  - RectTransform Size: {shield.rectTransform.sizeDelta}");
            Debug.Log($"  - RectTransform Scale: {shield.rectTransform.localScale}");
        }
    }
}
