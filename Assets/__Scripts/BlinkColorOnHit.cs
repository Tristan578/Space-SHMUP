using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[DisallowMultipleComponent]
public class BlinkColorOnHit : MonoBehaviour
{
    // >>> FIX 1: Removed 'static'. These are now regular instance variables. <<<
    // You can configure these per-enemy in the Inspector if you like.
    [SerializeField] private float blinkDuration = 0.1f;
    [SerializeField] private Color blinkColor = Color.red;

    [Header("Dynamic")]
    public bool showingColor = false;
    public float blinkCompleteTime;

    private Material[] materials;
    private Color[] originalColors;
    private BoundsCheck bndCheck;

    private void Awake()
    {
        bndCheck = GetComponentInParent<BoundsCheck>();

        // This gets the materials and automatically creates instances if they don't exist,
        // preventing the "all enemies change" issue.
        materials = Utils.GetAllMaterials(gameObject);
        originalColors = new Color[materials.Length];
        for (int i = 0; i < materials.Length; i++)
        {
            originalColors[i] = materials[i].color;
        }
    }

    void Update()
    {
        if (showingColor && Time.time > blinkCompleteTime)
        {
            RevertColors();
        }
    }

    private void OnDestroy()
    {
        // Ensure that the materials are reverted to their original colors
        RevertColors();
    }

    void OnCollisionEnter(Collision collision)
    {
        ProjectileHero p = collision.gameObject.GetComponent<ProjectileHero>();
        if (p != null)
        {
            if (bndCheck != null && !bndCheck.isOnScreen) return;

            // >>> FIX 2: Moved SetColors() INSIDE the check. <<<
            // Now, this will only run when hit by a ProjectileHero.
            SetColors();
        }

        // Also handle shield projectiles
        ProjectileShield shieldProj = collision.gameObject.GetComponent<ProjectileShield>();
        if (shieldProj != null)
        {
            if (bndCheck != null && !bndCheck.isOnScreen) return;
            SetColors();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Handle laser projectiles (which use triggers instead of collisions)
        ProjectileHero p = other.gameObject.GetComponent<ProjectileHero>();
        if (p != null && p.type == eWeaponType.laser)
        {
            if (bndCheck != null && !bndCheck.isOnScreen) return;
            SetColors();
        }
    }

    void SetColors()
    {
        foreach (Material m in materials)
        {
            m.color = blinkColor;
        }
        showingColor = true;
        blinkCompleteTime = Time.time + blinkDuration;
    }

    void RevertColors()
    {
        for (int i = 0; i < materials.Length; i++)
        {
            materials[i].color = originalColors[i];
        }
        showingColor = false;
    }
}
