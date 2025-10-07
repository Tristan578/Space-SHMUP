using UnityEngine;

/// <summary>
/// Manages scoring system with current score, high score, and persistence
/// </summary>
public class ScoreManager : MonoBehaviour
{
    static private ScoreManager S; // Singleton

    [Header("Scoring")]
    [SerializeField]
    private int currentScore = 0;

    [SerializeField]
    private int highScore = 0;

    private const string HIGH_SCORE_KEY = "SpaceSHMUP_HighScore";

    [Header("Enemy Point Values")]
    public int enemy0Points = 100;
    public int enemy1Points = 200;
    public int enemy2Points = 300;
    public int enemy3Points = 500;
    public int enemy4Points = 1000;

    [Header("Combo System")]
    public float comboTimeWindow = 2f; // Seconds to maintain combo
    public int comboKillsRequired = 3; // Kills needed for combo
    public float comboMultiplier = 1.3f; // Score multiplier during combo
    private int comboKills = 0;
    private float lastKillTime = 0f;
    private bool inCombo = false;

    [Header("Multipliers")]
    public float barrelRollMultiplier = 2f; // 2x points for barrel roll kills
    public float closeRangeMultiplier = 1.5f; // 1.5x for close kills (reserved for future feature)

    void Awake()
    {
        // Singleton pattern
        if (S == null)
        {
            S = this;
        }
        else
        {
            Debug.LogError("ScoreManager.Awake() - Attempted to assign second ScoreManager.S!");
            Destroy(gameObject);
            return;
        }

        // Load high score from PlayerPrefs
        LoadHighScore();
    }

    void Start()
    {
        // Reset current score at start of game
        currentScore = 0;
    }

    /// <summary>
    /// Add points to current score based on enemy type
    /// </summary>
    public static void ADD_SCORE(Enemy enemy, bool barrelRollKill = false)
    {
        if (S == null) return;

        int basePoints = S.GetPointsForEnemy(enemy);

        // Update combo tracking
        S.UpdateCombo();

        // Calculate multiplier
        float multiplier = 1f;
        if (barrelRollKill) multiplier = S.barrelRollMultiplier;
        if (S.inCombo) multiplier *= S.comboMultiplier;

        // Apply double score buff if active
        float scoreBuffMultiplier = BuffManager.GET_SCORE_MULTIPLIER();
        multiplier *= scoreBuffMultiplier;

        int finalPoints = Mathf.RoundToInt(basePoints * multiplier);
        S.currentScore += finalPoints;

        string bonusText = "";
        if (barrelRollKill) bonusText += " [BARREL ROLL x2]";
        if (S.inCombo) bonusText += $" [COMBO x{S.comboMultiplier}]";
        if (scoreBuffMultiplier > 1f) bonusText += " [DOUBLE SCORE x2]";

        Debug.Log($"Score: +{finalPoints}{bonusText} | Current: {S.currentScore}");

        // Check if new high score
        if (S.currentScore > S.highScore)
        {
            S.highScore = S.currentScore;
            S.SaveHighScore();
        }
    }

    /// <summary>
    /// Update combo tracking
    /// </summary>
    void UpdateCombo()
    {
        float timeSinceLastKill = Time.time - lastKillTime;

        if (timeSinceLastKill <= comboTimeWindow)
        {
            comboKills++;
            if (comboKills >= comboKillsRequired && !inCombo)
            {
                inCombo = true;
                Debug.Log($"★★★ COMBO ACTIVE! {comboMultiplier}x MULTIPLIER ★★★");
            }
        }
        else
        {
            // Reset combo
            if (inCombo)
            {
                Debug.Log($"Combo ended. Total kills: {comboKills}");
            }
            comboKills = 1; // This kill starts new combo chain
            inCombo = false;
        }

        lastKillTime = Time.time;
    }

    /// <summary>
    /// Get point value for destroyed enemy
    /// </summary>
    int GetPointsForEnemy(Enemy enemy)
    {
        // Check enemy type by component
        if (enemy.GetComponent<Enemy_4>() != null) return enemy4Points;
        if (enemy.GetComponent<Enemy_3>() != null) return enemy3Points;
        if (enemy.GetComponent<Enemy_2>() != null) return enemy2Points;
        if (enemy.GetComponent<Enemy_1>() != null) return enemy1Points;
        if (enemy.GetComponent<Enemy_0>() != null) return enemy0Points;

        // Default to Enemy_0 points if no specific type found
        return enemy0Points;
    }

    /// <summary>
    /// Save high score to PlayerPrefs
    /// </summary>
    void SaveHighScore()
    {
        PlayerPrefs.SetInt(HIGH_SCORE_KEY, highScore);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Load high score from PlayerPrefs
    /// </summary>
    void LoadHighScore()
    {
        highScore = PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0); // Default to 0 if not found
        Debug.Log($"High Score Loaded: {highScore}");
    }

    /// <summary>
    /// Reset current score (for game restart)
    /// </summary>
    public static void RESET_SCORE()
    {
        if (S != null)
        {
            S.currentScore = 0;
        }
    }

    /// <summary>
    /// Get current score (for UI display)
    /// </summary>
    public static int CURRENT_SCORE
    {
        get { return (S != null) ? S.currentScore : 0; }
    }

    /// <summary>
    /// Get high score (for UI display)
    /// </summary>
    public static int HIGH_SCORE
    {
        get { return (S != null) ? S.highScore : 0; }
    }

    /// <summary>
    /// Reset high score (for debugging/testing)
    /// </summary>
    public static void RESET_HIGH_SCORE()
    {
        if (S != null)
        {
            S.highScore = 0;
            S.SaveHighScore();
            Debug.Log("High Score Reset to 0");
        }
    }
}
