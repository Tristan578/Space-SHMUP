using UnityEngine;

/// <summary>
/// Manages background music based on level progression
/// Switches between menu music, level music, boss music, victory, and game over
/// </summary>
public class MusicManager : MonoBehaviour
{
    public static MusicManager S; // Singleton

    [Header("Music Tracks")]
    public AudioClip musicMainMenu;
    public AudioClip musicEarlyLevels; // Levels 1-3
    public AudioClip musicMidLevels; // Levels 4-6
    public AudioClip musicLateLevels; // Levels 7-9
    public AudioClip musicBossBattle; // Boss encounters
    public AudioClip musicVictory; // Level complete jingle
    public AudioClip musicGameOver; // Player death sting

    [Header("Audio Sources")]
    private AudioSource musicSource;
    private AudioSource victorySource; // Separate source for victory jingle

    [Header("Volume Settings")]
    [Range(0f, 1f)] public float musicVolume = 0.6f;
    [Range(0f, 1f)] public float duckedVolume = 0.2f; // Volume when ducked for victory jingle
    [Range(0f, 1f)] public float victoryVolume = 0.7f;
    [Range(0f, 1f)] public float gameOverVolume = 0.5f;

    [Header("Fade Settings")]
    public float fadeSpeed = 1f; // Speed of crossfade transitions
    private float targetVolume = 0f;
    private bool isFading = false;

    [Header("Current State")]
    private AudioClip currentTrack = null;
    private AudioClip previousLevelTrack = null; // Track which music was playing before victory
    private bool isBossMusic = false;
    private int currentLevelNumber = 0;
    private bool isDucked = false;

    void Awake()
    {
        if (S == null)
        {
            S = this;
            DontDestroyOnLoad(gameObject); // Persist between scenes
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Create audio sources
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = 0f; // Start silent for fade-in

        victorySource = gameObject.AddComponent<AudioSource>();
        victorySource.loop = false;
        victorySource.playOnAwake = false;
        victorySource.volume = 0f;
    }

    void Update()
    {
        // Handle volume fade
        if (isFading)
        {
            musicSource.volume = Mathf.MoveTowards(musicSource.volume, targetVolume, fadeSpeed * Time.deltaTime);

            if (Mathf.Approximately(musicSource.volume, targetVolume))
            {
                isFading = false;
            }
        }
    }

    /// <summary>
    /// Play menu music
    /// </summary>
    public void PlayMenuMusic()
    {
        PlayMusic(musicMainMenu, musicVolume, true);
    }

    /// <summary>
    /// Play level music based on level number
    /// </summary>
    public void PlayLevelMusic(int levelNumber, bool forceRestart = false)
    {
        currentLevelNumber = levelNumber;
        isBossMusic = false;

        AudioClip levelTrack = GetLevelMusicTrack(levelNumber);

        // Check if we're switching to a different music track
        if (previousLevelTrack != null && previousLevelTrack != levelTrack)
        {
            // Different track - crossfade from old to new
            PlayMusic(levelTrack, musicVolume, true);
            previousLevelTrack = null;
        }
        else if (currentTrack == levelTrack && !forceRestart)
        {
            // Same track - just restore volume (already playing, don't restart)
            if (isDucked)
            {
                // Unduck will happen automatically after victory jingle
            }
            else
            {
                targetVolume = musicVolume;
                isFading = true;
            }
        }
        else
        {
            // First time playing or new track or forced restart
            PlayMusic(levelTrack, musicVolume, true);
        }
    }

    /// <summary>
    /// Play boss battle music (overrides level music)
    /// </summary>
    public void PlayBossMusic()
    {
        if (!isBossMusic)
        {
            isBossMusic = true;
            PlayMusic(musicBossBattle, musicVolume, true);
        }
    }

    /// <summary>
    /// Resume level music after boss defeated
    /// </summary>
    public void StopBossMusic()
    {
        if (isBossMusic)
        {
            isBossMusic = false;
            PlayLevelMusic(currentLevelNumber);
        }
    }

    /// <summary>
    /// Play victory jingle (one-shot, doesn't loop) while ducking main music
    /// </summary>
    public void PlayVictoryMusic()
    {
        if (musicVictory == null) return;

        // Store the current track so we can resume it
        previousLevelTrack = currentTrack;

        // Duck the main music volume down (don't stop it)
        isDucked = true;
        targetVolume = duckedVolume;
        isFading = true;

        // Play victory jingle on separate source
        victorySource.clip = musicVictory;
        victorySource.volume = victoryVolume;
        victorySource.Play();

        // After victory jingle finishes, unduck the music
        Invoke("UnDuckMusic", musicVictory.length);
    }

    void UnDuckMusic()
    {
        // Restore main music volume
        isDucked = false;
        targetVolume = musicVolume;
        isFading = true;
    }

    /// <summary>
    /// Play game over sting (one-shot)
    /// </summary>
    public void PlayGameOverMusic()
    {
        musicSource.loop = false;
        PlayMusic(musicGameOver, gameOverVolume, false);
    }

    /// <summary>
    /// Stop all music
    /// </summary>
    public void StopMusic()
    {
        FadeOut();
    }

    /// <summary>
    /// Internal method to switch tracks
    /// </summary>
    void PlayMusic(AudioClip clip, float volume, bool loop)
    {
        if (clip == null) return;
        if (clip == currentTrack && musicSource.isPlaying) return; // Already playing

        currentTrack = clip;
        musicSource.loop = loop;

        // Crossfade: fade out, switch track, fade in
        if (musicSource.isPlaying)
        {
            FadeOut();
            Invoke("StartNewTrack", fadeSpeed / 2f); // Switch halfway through fade
        }
        else
        {
            StartNewTrack();
        }
    }

    void StartNewTrack()
    {
        musicSource.clip = currentTrack;
        musicSource.Play();
        FadeIn(musicVolume);
    }

    void FadeIn(float volume)
    {
        targetVolume = volume;
        isFading = true;
    }

    void FadeOut()
    {
        targetVolume = 0f;
        isFading = true;
    }

    void ResumeAfterVictory()
    {
        musicSource.loop = true;
        // Victory music has finished, wait for next level to call PlayLevelMusic
    }

    /// <summary>
    /// Get appropriate music track for level number
    /// </summary>
    AudioClip GetLevelMusicTrack(int levelNumber)
    {
        if (levelNumber >= 1 && levelNumber <= 3)
        {
            return musicEarlyLevels;
        }
        else if (levelNumber >= 4 && levelNumber <= 6)
        {
            return musicMidLevels;
        }
        else if (levelNumber >= 7)
        {
            return musicLateLevels;
        }

        return musicEarlyLevels; // Default fallback
    }

    /// <summary>
    /// Public static methods for easy access
    /// </summary>
    public static void PLAY_LEVEL_MUSIC(int levelNumber)
    {
        if (S != null) S.PlayLevelMusic(levelNumber);
    }

    public static void PLAY_BOSS_MUSIC()
    {
        if (S != null) S.PlayBossMusic();
    }

    public static void STOP_BOSS_MUSIC()
    {
        if (S != null) S.StopBossMusic();
    }

    public static void PLAY_VICTORY()
    {
        if (S != null) S.PlayVictoryMusic();
    }

    public static void PLAY_GAME_OVER()
    {
        if (S != null) S.PlayGameOverMusic();
    }
}
