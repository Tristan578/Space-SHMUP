using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Manages UI elements including score display
/// Supports both Unity UI Text and TextMeshPro
/// </summary>
public class UIManager : MonoBehaviour
{
    [Header("Score Display - Unity UI")]
    public Text currentScoreText;
    public Text highScoreText;

    [Header("Score Display - TextMeshPro")]
    public TextMeshProUGUI currentScoreTMP;
    public TextMeshProUGUI highScoreTMP;

    void Update()
    {
        // Update Unity UI Text components
        if (currentScoreText != null)
        {
            currentScoreText.text = "Score: " + ScoreManager.CURRENT_SCORE.ToString("N0");
        }

        if (highScoreText != null)
        {
            highScoreText.text = "High Score: " + ScoreManager.HIGH_SCORE.ToString("N0");
        }

        // Update TextMeshPro components
        if (currentScoreTMP != null)
        {
            currentScoreTMP.text = "Score: " + ScoreManager.CURRENT_SCORE.ToString("N0");
        }

        if (highScoreTMP != null)
        {
            highScoreTMP.text = "High Score: " + ScoreManager.HIGH_SCORE.ToString("N0");
        }
    }
}
