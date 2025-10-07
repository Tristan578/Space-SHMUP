using UnityEngine;

/// <summary>
/// Manages weapon firing sound effects
/// Plays appropriate sound when weapons are fired
/// </summary>
public class WeaponAudioManager : MonoBehaviour
{
    public static WeaponAudioManager S; // Singleton

    [Header("Weapon Fire Sounds")]
    public AudioClip blasterFireSound;
    public AudioClip spreadFireSound;
    public AudioClip phaserFireSound;
    public AudioClip missileFireSound;
    public AudioClip laserLoopSound;
    public AudioClip shieldShotFireSound;

    [Header("UI & Power-Up Sounds")]
    public AudioClip weaponSwitchSound;
    public AudioClip powerUpCollectSound;
    public AudioClip shieldActivateSound;
    public AudioClip shieldHitSound;
    public AudioClip shieldDownSound;
    public AudioClip uiHoverSound;
    public AudioClip uiClickSound;
    public AudioClip uiPauseSound;
    public AudioClip countdownBeepSound;

    [Header("Audio Sources")]
    private AudioSource weaponAudioSource;
    private AudioSource uiAudioSource;
    private AudioSource laserLoopSource; // Dedicated source for continuous laser

    [Header("Volume Settings")]
    [Range(0f, 1f)] public float weaponVolume = 0.7f;
    [Range(0f, 1f)] public float uiVolume = 0.5f;
    [Range(0f, 1f)] public float laserLoopVolume = 0.6f;

    void Awake()
    {
        if (S == null)
        {
            S = this;
        }
        else
        {
            Debug.LogError("WeaponAudioManager.Awake() - Attempted to assign second instance!");
            Destroy(gameObject);
            return;
        }

        // Create audio sources
        weaponAudioSource = gameObject.AddComponent<AudioSource>();
        weaponAudioSource.playOnAwake = false;
        weaponAudioSource.volume = weaponVolume;

        uiAudioSource = gameObject.AddComponent<AudioSource>();
        uiAudioSource.playOnAwake = false;
        uiAudioSource.volume = uiVolume;

        laserLoopSource = gameObject.AddComponent<AudioSource>();
        laserLoopSource.playOnAwake = false;
        laserLoopSource.loop = true;
        laserLoopSource.volume = laserLoopVolume;
    }

    /// <summary>
    /// Play weapon fire sound based on weapon type
    /// </summary>
    public void PlayWeaponFireSound(eWeaponType weaponType)
    {
        AudioClip clip = GetWeaponFireClip(weaponType);

        if (clip != null)
        {
            // Laser is handled separately (continuous loop)
            if (weaponType == eWeaponType.laser)
            {
                PlayLaserLoop();
            }
            else
            {
                weaponAudioSource.PlayOneShot(clip, weaponVolume);
            }
        }
    }

    /// <summary>
    /// Play shield shot firing sound (max shield special attack)
    /// </summary>
    public void PlayShieldShotSound()
    {
        if (shieldShotFireSound != null)
        {
            weaponAudioSource.PlayOneShot(shieldShotFireSound, weaponVolume);
        }
    }

    /// <summary>
    /// Start playing continuous laser loop
    /// </summary>
    public void PlayLaserLoop()
    {
        if (laserLoopSound != null && !laserLoopSource.isPlaying)
        {
            laserLoopSource.clip = laserLoopSound;
            laserLoopSource.Play();
        }
    }

    /// <summary>
    /// Stop playing continuous laser loop
    /// </summary>
    public void StopLaserLoop()
    {
        if (laserLoopSource.isPlaying)
        {
            laserLoopSource.Stop();
        }
    }

    /// <summary>
    /// Play weapon switch sound (UI feedback)
    /// </summary>
    public void PlayWeaponSwitchSound()
    {
        if (weaponSwitchSound != null)
        {
            uiAudioSource.PlayOneShot(weaponSwitchSound, uiVolume);
        }
    }

    /// <summary>
    /// Play power-up collection sound
    /// </summary>
    public void PlayPowerUpCollectSound()
    {
        if (powerUpCollectSound != null)
        {
            uiAudioSource.PlayOneShot(powerUpCollectSound, uiVolume);
        }
    }

    /// <summary>
    /// Play shield activation sound (when shield power-up collected)
    /// </summary>
    public void PlayShieldActivateSound()
    {
        if (shieldActivateSound != null)
        {
            uiAudioSource.PlayOneShot(shieldActivateSound, uiVolume);
        }
    }

    /// <summary>
    /// Get the appropriate audio clip for a weapon type
    /// </summary>
    AudioClip GetWeaponFireClip(eWeaponType weaponType)
    {
        switch (weaponType)
        {
            case eWeaponType.blaster: return blasterFireSound;
            case eWeaponType.spread: return spreadFireSound;
            case eWeaponType.phaser: return phaserFireSound;
            case eWeaponType.missile: return missileFireSound;
            case eWeaponType.laser: return laserLoopSound;
            case eWeaponType.shield: return shieldShotFireSound;
            default: return null;
        }
    }

    /// <summary>
    /// Play shield hit sound (player takes damage)
    /// </summary>
    public void PlayShieldHitSound()
    {
        if (shieldHitSound != null)
        {
            uiAudioSource.PlayOneShot(shieldHitSound, uiVolume);
        }
    }

    /// <summary>
    /// Play shield down sound (player loses all shields)
    /// </summary>
    public void PlayShieldDownSound()
    {
        if (shieldDownSound != null)
        {
            uiAudioSource.PlayOneShot(shieldDownSound, uiVolume * 1.2f); // Slightly louder for warning
        }
    }

    /// <summary>
    /// Play UI hover sound (button hover)
    /// </summary>
    public void PlayUIHoverSound()
    {
        if (uiHoverSound != null)
        {
            uiAudioSource.PlayOneShot(uiHoverSound, uiVolume * 0.5f); // Quieter
        }
    }

    /// <summary>
    /// Play UI click sound (button click)
    /// </summary>
    public void PlayUIClickSound()
    {
        if (uiClickSound != null)
        {
            uiAudioSource.PlayOneShot(uiClickSound, uiVolume);
        }
    }

    /// <summary>
    /// Play UI pause sound (pause menu open/close)
    /// </summary>
    public void PlayUIPauseSound()
    {
        if (uiPauseSound != null)
        {
            uiAudioSource.PlayOneShot(uiPauseSound, uiVolume);
        }
    }

    /// <summary>
    /// Play countdown beep sound (level start countdown)
    /// </summary>
    public void PlayCountdownBeep()
    {
        if (countdownBeepSound != null)
        {
            uiAudioSource.PlayOneShot(countdownBeepSound, uiVolume);
        }
    }

    /// <summary>
    /// Stop all weapon sounds
    /// </summary>
    public void StopAllWeaponSounds()
    {
        weaponAudioSource.Stop();
        StopLaserLoop();
    }
}
