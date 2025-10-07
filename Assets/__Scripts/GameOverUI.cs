using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

/// <summary>
/// Displays blinking "GAME OVER" text when the hero dies
/// Automatically resets the game after a few seconds
/// </summary>
public class GameOverUI : MonoBehaviour
{
    public static GameOverUI S { get; private set; } // Singleton

    [Header("Game Over Settings")]
    public float displayDuration = 3f; // How long to show before reset
    public float blinkSpeed = 0.5f; // Time between blinks
    public float slowMotionSpeed = 0.3f; // Time scale during game over (0.3 = 30% speed)

    [Header("UI References")]
    public GameObject gameOverPanel; // Panel containing the text
    public Text gameOverText; // Unity UI Text
    public TextMeshProUGUI gameOverTMP; // TextMeshPro alternative
    public bool keepStarsMoving = true; // Set to false to pause everything

    private bool isGameOver = false;

    void Awake()
    {
        if (S == null)
        {
            S = this;
        }
        else
        {
            Debug.LogError("GameOverUI.Awake() - Attempted to assign second GameOverUI.S!");
        }

        // Hide game over UI at start
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    public static void ShowGameOver()
    {
        if (S != null)
        {
            S.TriggerGameOver();
        }
    }

    void TriggerGameOver()
    {
        if (isGameOver) return; // Prevent multiple triggers

        isGameOver = true;

        // Slow motion effect - stars move at 30% speed for dramatic effect
        Time.timeScale = slowMotionSpeed;

        // Show the panel
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        // Start blinking coroutine
        StartCoroutine(BlinkText());
    }

    IEnumerator BlinkText()
    {
        float elapsedTime = 0f;

        while (elapsedTime < displayDuration)
        {
            // Toggle visibility - use unscaledTime for consistent blinking during slow-mo
            bool visible = (Time.unscaledTime % (blinkSpeed * 2)) < blinkSpeed;

            if (gameOverText != null)
            {
                gameOverText.enabled = visible;
            }

            if (gameOverTMP != null)
            {
                gameOverTMP.enabled = visible;
            }

            // Use unscaledDeltaTime so the timer works correctly during slow motion
            elapsedTime += Time.unscaledDeltaTime;
            yield return null;
        }

        // Restore normal time scale before reloading scene
        Time.timeScale = 1f;

        // After duration, reload the scene
        Main.HERO_DIED();
    }
}
