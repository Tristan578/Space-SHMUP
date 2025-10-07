using UnityEngine;

/// <summary>
/// Weapon system with multiple weapon types and special power-ups.
/// Supports blaster, spread, laser, and special abilities.
/// </summary>

public enum eWeaponType
{
    none, // default
    blaster, // a simple blaster
    spread, // multiple shots simultaneously
    phaser, // [NI] shots that move in waves
    missile, // [NI] homing missiles

    laser, // [NI] damage over time
    shield, // Raise shieldLevel

    // Special power-ups (temporary buffs)
    screenClear, // Destroys all enemies on screen
    rapidFire, // 2x fire rate for 8 seconds
    doubleScore // 2x score for 10 seconds
}

[System.Serializable]
public class WeaponDefinition
{
    public eWeaponType type = eWeaponType.none;
    [Tooltip("Letter to show on the PowerUp Cube")]
    public string letter;
    [Tooltip("Color of PowerUp Cube")]
    public Color powerUpColor = Color.white;
    [Tooltip("Prefab of Weapon model that is attached to the Player Ship")]
    public GameObject weaponModelPrefab;
    [Tooltip("Prefab of projectile that is fired")]
    public GameObject projectilePrefab;
    [Tooltip("Color of the Projectile that is fired")]
    public Color projectileColor = Color.white;
    [Tooltip("Damage caused when a single projectile hits an enemy")]
    public float damageOnHit = 4;
    [Tooltip("Damage caused per second by the laser [NI]")]
    public float damagePerSec = 0;
    [Tooltip("Seconds to delay between shots")]
    public float delayBetweenShots = 0;
    [Tooltip("Velocity of individual projectiles")]
    public float velocity = 50;

}
public class Weapon : MonoBehaviour
{
    static public Transform PROJECTILE_ANCHOR;

    [Header("Dynamic")]
    [SerializeField]
    [Tooltip("Setting this manually while playing does not work properly.")]
    private eWeaponType _type = eWeaponType.none;
    public WeaponDefinition def; // The WeaponDefinition for this Weapon
    public float nextShotTime; // Time when player can fire next shot

    private GameObject weaponModel; // reference to the weapon model GameObject
    private Transform shotPointTrans;

    // Phaser-specific fields
    private int phaserShotCount = 0; // Tracks shot pattern (0=1 shot, 1=3 shots, 2=5 shots, 3=7 shots)

    // Laser-specific fields
    private float laserHeatLevel = 0f; // Current heat (0-5 seconds of firing)
    private bool laserOnCooldown = false;
    private const float LASER_MAX_HEAT = 5f;
    private const float LASER_COOLDOWN_TIME = 1f;
    private float laserFireTimer = 0f;
    private const float LASER_FIRE_INTERVAL = 0.1f; // Fire every 0.1 seconds for more continuous beam

    private void Start()
    {
        // Set up PROJECTILE_ANCHOR if it has not already been done.
        if (PROJECTILE_ANCHOR == null)
        {
            GameObject go = new GameObject("_ProjectileAnchor");
            PROJECTILE_ANCHOR = go.transform;
        }

        shotPointTrans = transform.GetChild(0);

        // Call SetType() to make sure weaponModel is created & set properly
        SetType(_type);

        // Find the fireEvent of a Hero component in the parent GameObject
        Hero hero = GetComponentInParent<Hero>();
        if (hero != null) hero.fireEvent += Fire;
    }

    public eWeaponType type
    {
        get { return (_type); }
        set { SetType(value); }
    }

    public void SetType(eWeaponType wt)
    {
        _type = wt;
        if (type == eWeaponType.none)
        {
            this.gameObject.SetActive(false);
            return;
        } else
        {
            this.gameObject.SetActive(true);
        }
        // Get the WeaponDefinition from Main
        def = Main.GET_WEAPON_DEFINITION(_type);
        // Destroy any existing weaponModel
        if (weaponModel != null) Destroy(weaponModel);
        weaponModel = Instantiate<GameObject>(def.weaponModelPrefab, transform);
        weaponModel.transform.localPosition = Vector3.zero;
        weaponModel.transform.localScale = Vector3.one;

        nextShotTime = 0; // You can fire immediately after changing weapon types

    }

    public void Fire()
    {
        // If this.gameObject is inactive, return
        if (!this.gameObject.activeInHierarchy) return;

        ProjectileHero p;
        Vector3 vel = Vector3.up * def.velocity;

        switch (type)
        {
            case eWeaponType.blaster:
                if (Time.time < nextShotTime) return;
                p = MakeProjectile();
                p.vel = vel;
                nextShotTime = Time.time + (def.delayBetweenShots / BuffManager.GET_FIRE_RATE_MULTIPLIER());
                PlayWeaponSound(type);
                break;

            case eWeaponType.spread:
                if (Time.time < nextShotTime) return;
                p = MakeProjectile();
                p.vel = vel;
                p = MakeProjectile();
                p.vel = Quaternion.AngleAxis(10, Vector3.back) * vel;
                p = MakeProjectile();
                p.vel = Quaternion.AngleAxis(-10, Vector3.back) * vel;
                nextShotTime = Time.time + (def.delayBetweenShots / BuffManager.GET_FIRE_RATE_MULTIPLIER());
                PlayWeaponSound(type);
                break;

            case eWeaponType.phaser:
                if (Time.time < nextShotTime) return;
                FirePhaser();
                nextShotTime = Time.time + (def.delayBetweenShots / BuffManager.GET_FIRE_RATE_MULTIPLIER());
                PlayWeaponSound(type);
                break;

            case eWeaponType.missile:
                if (Time.time < nextShotTime) return;
                FireMissile();
                nextShotTime = Time.time + def.delayBetweenShots;
                PlayWeaponSound(type);
                break;

            case eWeaponType.laser:
                FireLaser();
                break;
        }
    }

    void FirePhaser()
    {
        // Phaser fires in pattern: 1, 3, 5, 7 projectiles
        int projectileCount = (phaserShotCount * 2) + 1; // 0->1, 1->3, 2->5, 3->7

        Vector3 vel = Vector3.up * def.velocity;

        if (projectileCount == 1)
        {
            // Single shot
            ProjectileHero p = MakeProjectile();
            p.vel = vel;
        }
        else
        {
            // Spread pattern
            float angleStep = 15f; // Degrees between each projectile
            float startAngle = -angleStep * (projectileCount - 1) / 2f;

            for (int i = 0; i < projectileCount; i++)
            {
                ProjectileHero p = MakeProjectile();
                float angle = startAngle + (angleStep * i);
                p.vel = Quaternion.AngleAxis(angle, Vector3.back) * vel;
            }
        }

        // Cycle through pattern: 0->1->2->3->0
        phaserShotCount = (phaserShotCount + 1) % 4;
    }

    void FireMissile()
    {
        ProjectileHero p = MakeProjectile();
        p.vel = Vector3.up * def.velocity;
        // Missile component will be added to ProjectileHero to handle homing
    }

    void FireLaser()
    {
        // Check if on cooldown
        if (laserOnCooldown)
        {
            if (Time.time >= nextShotTime)
            {
                laserOnCooldown = false;
                laserHeatLevel = 0f;
                laserFireTimer = 0f;
            }
            // Stop laser loop sound when on cooldown
            if (WeaponAudioManager.S != null)
            {
                WeaponAudioManager.S.StopLaserLoop();
            }
            return;
        }

        // Start laser loop sound on first frame of firing
        if (laserHeatLevel == 0f && WeaponAudioManager.S != null)
        {
            WeaponAudioManager.S.PlayLaserLoop();
        }

        // Fire laser continuously with timing
        laserHeatLevel += Time.deltaTime;
        laserFireTimer += Time.deltaTime;

        // Only create new laser projectile at intervals (not every frame)
        if (laserFireTimer >= LASER_FIRE_INTERVAL)
        {
            ProjectileHero p = MakeProjectile();
            p.vel = Vector3.up * def.velocity;

            // Make laser beams longer to fill gaps
            LaserBeamVFX laserVFX = p.GetComponent<LaserBeamVFX>();
            if (laserVFX != null)
            {
                laserVFX.SetBeamLength(def.velocity * LASER_FIRE_INTERVAL * 1.5f); // Stretch beam to overlap
            }

            laserFireTimer = 0f; // Reset timer
        }

        // Check if overheated
        if (laserHeatLevel >= LASER_MAX_HEAT)
        {
            laserOnCooldown = true;
            nextShotTime = Time.time + LASER_COOLDOWN_TIME;
            // Stop laser loop sound when overheated
            if (WeaponAudioManager.S != null)
            {
                WeaponAudioManager.S.StopLaserLoop();
            }
        }
    }

    void PlayWeaponSound(eWeaponType weaponType)
    {
        if (WeaponAudioManager.S != null)
        {
            WeaponAudioManager.S.PlayWeaponFireSound(weaponType);
        }
    }
    private ProjectileHero MakeProjectile()
    {
        GameObject go;
        go = Instantiate<GameObject>(def.projectilePrefab, PROJECTILE_ANCHOR);
        ProjectileHero p = go.GetComponent<ProjectileHero>();

        Vector3 pos = shotPointTrans.position;
        pos.z = 0; // Ensure z=0 for 2D gameplay
        p.transform.position = pos;

        p.type = type;
       
        return (p);
    }

    }
