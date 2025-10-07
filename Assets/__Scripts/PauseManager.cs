using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Manages game pausing and pause menu
/// </summary>
public class PauseManager : MonoBehaviour
{
    public static PauseManager S; // Singleton

    [Header("Pause State")]
    public bool isPaused = false;

    [Header("Pause UI References")]
    public GameObject pauseMenuPanel; // Assign in Unity Inspector

    void Awake()
    {
        if (S == null)
        {
            S = this;
        }
        else
        {
            Debug.LogError("PauseManager.Awake() - Attempted to assign second PauseManager.S!");
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Ensure pause menu is hidden at start
        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(false);
        }
    }

    void Update()
    {
        // Check for pause key (Escape or P)
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            TogglePause();
        }
    }

    /// <summary>
    /// Toggle pause state
    /// </summary>
    public void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            Pause();
        }
        else
        {
            Resume();
        }
    }

    /// <summary>
    /// Pause the game
    /// </summary>
    void Pause()
    {
        Time.timeScale = 0f; // Freeze game time
        isPaused = true;

        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(true);
        }

        Debug.Log("Game Paused");
    }

    /// <summary>
    /// Resume the game
    /// </summary>
    public void Resume()
    {
        Time.timeScale = 1f; // Resume game time
        isPaused = false;

        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(false);
        }

        Debug.Log("Game Resumed");
    }

    /// <summary>
    /// Restart current level
    /// </summary>
    public void RestartLevel()
    {
        Time.timeScale = 1f; // Reset time scale before reload
        if (LevelManager.S != null)
        {
            LevelManager.S.RestartLevel();
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    /// <summary>
    /// Return to main menu (placeholder - loads current scene)
    /// </summary>
    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f; // Reset time scale
        ScoreManager.RESET_SCORE();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>
    /// Quit game (only works in builds, not editor)
    /// </summary>
    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
