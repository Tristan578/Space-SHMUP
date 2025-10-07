using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelCompleteUI : MonoBehaviour
{
    public static LevelCompleteUI S; // Singleton

    [Header("UI References")]
    public GameObject levelCompletePanel;
    public TextMeshProUGUI levelNameText;
    public TextMeshProUGUI objectiveText;
    public TextMeshProUGUI enemiesKilledText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timeBonusText;
    public TextMeshProUGUI totalScoreText;
    public Button nextLevelButton;
    public Button restartButton;

    [Header("Objective Tracker")]
    public GameObject objectiveTrackerPanel;
    public TextMeshProUGUI currentObjectiveText;
    public TextMeshProUGUI progressText;
    public TextMeshProUGUI timeRemainingText;

    private void Awake()
    {
        S = this;

        // Hide level complete panel initially
        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(false);
        }

        // Setup button listeners
        if (nextLevelButton != null)
        {
            nextLevelButton.onClick.AddListener(OnNextLevelClicked);
        }

        if (restartButton != null)
        {
            restartButton.onClick.AddListener(OnRestartClicked);
        }
    }

    private void Update()
    {
        // Update objective tracker during gameplay
        if (LevelManager.S != null && !LevelManager.S.levelComplete && objectiveTrackerPanel != null)
        {
            objectiveTrackerPanel.SetActive(true);
            UpdateObjectiveTracker();
        }
        else if (objectiveTrackerPanel != null)
        {
            objectiveTrackerPanel.SetActive(false);
        }
    }

    private void UpdateObjectiveTracker()
    {
        LevelData level = LevelManager.S.currentLevel;
        if (level == null) return;

        if (currentObjectiveText != null)
        {
            currentObjectiveText.text = level.objective;

            // Turn green when objective completed
            bool objectiveComplete = false;

            // Boss levels check
            if (level.bossesRequiredToKill > 0)
            {
                if (LevelManager.S.bossesKilled >= level.bossesRequiredToKill)
                {
                    // Check if all on-screen enemies cleared
                    Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
                    int onScreenCount = 0;
                    foreach (Enemy e in enemies)
                    {
                        if (e != null && e.GetComponent<BoundsCheck>() != null && e.GetComponent<BoundsCheck>().isOnScreen)
                        {
                            onScreenCount++;
                        }
                    }
                    objectiveComplete = (onScreenCount == 0);
                }
            }
            else
            {
                // Regular level check
                objectiveComplete = LevelManager.S.enemiesKilled >= level.enemiesRequiredToKill;
            }

            currentObjectiveText.color = objectiveComplete ? Color.green : Color.white;
        }

        if (progressText != null)
        {
            progressText.text = $"{LevelManager.S.enemiesKilled} / {level.enemiesRequiredToKill}";
        }

        // Show time remaining if there's a time limit
        if (timeRemainingText != null)
        {
            if (level.timeLimit > 0)
            {
                float elapsed = Time.time - LevelManager.S.levelStartTime;
                float remaining = Mathf.Max(0, level.timeLimit - elapsed);
                int minutes = Mathf.FloorToInt(remaining / 60);
                int seconds = Mathf.FloorToInt(remaining % 60);

                timeRemainingText.text = $"Time: {minutes:00}:{seconds:00}";
                timeRemainingText.gameObject.SetActive(true);

                // Color warning when time is low
                if (remaining < 30f)
                {
                    timeRemainingText.color = Color.red;
                }
                else if (remaining < 60f)
                {
                    timeRemainingText.color = Color.yellow;
                }
                else
                {
                    timeRemainingText.color = Color.white;
                }
            }
            else
            {
                timeRemainingText.gameObject.SetActive(false);
            }
        }
    }

    public void ShowLevelComplete(LevelData level, float timeBonus, bool sideObjectiveCompleted = false)
    {
        if (levelCompletePanel == null)
        {
            Debug.LogError("LevelCompleteUI: levelCompletePanel not assigned!");
            return;
        }

        // Slow-mo effect for dramatic level completion
        Time.timeScale = 0.3f;

        levelCompletePanel.SetActive(true);

        // Set level info
        if (levelNameText != null)
        {
            levelNameText.text = $"Level {level.levelNumber} Complete!";
        }

        if (objectiveText != null)
        {
            objectiveText.text = $"Objective: {level.objective}";
        }

        if (enemiesKilledText != null)
        {
            enemiesKilledText.text = $"Enemies Destroyed: {LevelManager.S.enemiesKilled}";
        }

        int currentScore = ScoreManager.CURRENT_SCORE;
        int bonusScore = Mathf.RoundToInt(timeBonus);

        if (scoreText != null)
        {
            scoreText.text = $"Score: {currentScore}";
        }

        if (timeBonusText != null)
        {
            timeBonusText.text = $"Time Bonus: +{bonusScore}";
        }

        if (totalScoreText != null)
        {
            int total = currentScore + bonusScore;
            totalScoreText.text = $"Total: {total}";
        }

        // Show/hide next level button based on whether there's a next level
        if (nextLevelButton != null)
        {
            nextLevelButton.gameObject.SetActive(level.nextLevel != null);
        }

        // Pause game
        Time.timeScale = 0f;
    }

    private void OnNextLevelClicked()
    {
        Time.timeScale = 1f;
        if (LevelManager.S != null)
        {
            LevelManager.S.LoadNextLevel();
        }
    }

    private void OnRestartClicked()
    {
        Time.timeScale = 1f;
        if (LevelManager.S != null)
        {
            LevelManager.S.RestartLevel();
        }
    }
}
