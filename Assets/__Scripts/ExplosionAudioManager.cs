using UnityEngine;

/// <summary>
/// Manages explosion sound effects with random variations
/// Plays appropriate explosion sound based on enemy type/size
/// </summary>
public class ExplosionAudioManager : MonoBehaviour
{
    public static ExplosionAudioManager S; // Singleton

    [Header("Small Enemy Explosions (Enemy_0, Enemy_1)")]
    public AudioClip[] smallExplosions = new AudioClip[3];

    [Header("Medium Enemy Explosions (Enemy_2, Enemy_3)")]
    public AudioClip[] mediumExplosions = new AudioClip[3];

    [Header("Boss Enemy Explosions (Enemy_4)")]
    public AudioClip[] bossExplosions = new AudioClip[3];

    [Header("Player Death Explosion")]
    public AudioClip playerDeathSound;

    [Header("Audio Source")]
    private AudioSource explosionAudioSource;

    [Header("Volume Settings")]
    [Range(0f, 1f)] public float explosionVolume = 0.8f;
    [Range(0f, 1f)] public float playerDeathVolume = 0.9f;

    void Awake()
    {
        if (S == null)
        {
            S = this;
        }
        else
        {
            Debug.LogError("ExplosionAudioManager.Awake() - Attempted to assign second instance!");
            Destroy(gameObject);
            return;
        }

        // Create audio source for explosions
        explosionAudioSource = gameObject.AddComponent<AudioSource>();
        explosionAudioSource.playOnAwake = false;
        explosionAudioSource.volume = explosionVolume;
    }

    /// <summary>
    /// Play explosion sound based on enemy type
    /// </summary>
    public void PlayExplosion(Enemy enemy)
    {
        if (enemy == null) return;

        // Determine enemy type
        if (enemy.GetComponent<Enemy_4>() != null)
        {
            PlayBossExplosion();
        }
        else if (enemy.GetComponent<Enemy_2>() != null || enemy.GetComponent<Enemy_3>() != null)
        {
            PlayMediumExplosion();
        }
        else
        {
            // Enemy_0, Enemy_1, or default
            PlaySmallExplosion();
        }
    }

    /// <summary>
    /// Play small enemy explosion (random variation)
    /// </summary>
    public void PlaySmallExplosion()
    {
        if (smallExplosions.Length == 0) return;

        AudioClip clip = GetRandomClip(smallExplosions);
        if (clip != null)
        {
            explosionAudioSource.PlayOneShot(clip, explosionVolume);
        }
    }

    /// <summary>
    /// Play medium enemy explosion (random variation)
    /// </summary>
    public void PlayMediumExplosion()
    {
        if (mediumExplosions.Length == 0) return;

        AudioClip clip = GetRandomClip(mediumExplosions);
        if (clip != null)
        {
            explosionAudioSource.PlayOneShot(clip, explosionVolume);
        }
    }

    /// <summary>
    /// Play boss explosion (random variation)
    /// </summary>
    public void PlayBossExplosion()
    {
        if (bossExplosions.Length == 0) return;

        AudioClip clip = GetRandomClip(bossExplosions);
        if (clip != null)
        {
            explosionAudioSource.PlayOneShot(clip, explosionVolume * 1.2f); // Slightly louder for boss
        }
    }

    /// <summary>
    /// Play player death sound
    /// </summary>
    public void PlayPlayerDeath()
    {
        if (playerDeathSound != null)
        {
            explosionAudioSource.PlayOneShot(playerDeathSound, playerDeathVolume);
        }
    }

    /// <summary>
    /// Get random clip from array
    /// </summary>
    AudioClip GetRandomClip(AudioClip[] clips)
    {
        if (clips == null || clips.Length == 0) return null;

        int index = Random.Range(0, clips.Length);
        return clips[index];
    }

    /// <summary>
    /// Public static method for easy access
    /// </summary>
    public static void PLAY_EXPLOSION(Enemy enemy)
    {
        if (S != null)
        {
            S.PlayExplosion(enemy);
        }
    }

    /// <summary>
    /// Public static method for player death
    /// </summary>
    public static void PLAY_PLAYER_DEATH()
    {
        if (S != null)
        {
            S.PlayPlayerDeath();
        }
    }
}
