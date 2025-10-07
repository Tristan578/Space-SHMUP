using UnityEngine;

public class BackgroundManager : MonoBehaviour
{
    public static BackgroundManager S; // Singleton

    [Header("Background Themes")]
    public Color[] levelBackgroundColors = new Color[]
    {
        // Act 1: Training Grounds (1-3)
        new Color(0.05f, 0.05f, 0.1f, 1f),   // Level 1 - Deep Blue
        new Color(0.05f, 0.05f, 0.12f, 1f),  // Level 2 - Deep Blue (lighter)
        new Color(0.07f, 0.05f, 0.1f, 1f),   // Level 3 - Blue-Purple

        // Act 2: Deep Space Battle (4-6)
        new Color(0.1f, 0.02f, 0.08f, 1f),   // Level 4 - Purple
        new Color(0.12f, 0.03f, 0.08f, 1f),  // Level 5 - Purple (lighter)
        new Color(0.15f, 0.02f, 0.05f, 1f),  // Level 6 - Purple-Red (BOSS)

        // Act 3: Final Assault (7-10)
        new Color(0.12f, 0.02f, 0.02f, 1f),  // Level 7 - Dark Red
        new Color(0.15f, 0.02f, 0.01f, 1f),  // Level 8 - Red
        new Color(0.18f, 0.02f, 0.01f, 1f),  // Level 9 - Bright Red
        new Color(0.1f, 0.0f, 0.0f, 1f)      // Level 10 - Blood Red (FINAL BOSS)
    };

    public Color[] levelStarColors = new Color[]
    {
        // Act 1
        new Color(0.9f, 0.9f, 1f, 1f),       // Level 1 - White stars
        new Color(0.85f, 0.85f, 1f, 1f),     // Level 2 - White-ish
        new Color(0.8f, 0.8f, 1f, 1f),       // Level 3 - Slightly blue

        // Act 2
        new Color(0.8f, 0.7f, 1f, 1f),       // Level 4 - Purple-tinted
        new Color(0.85f, 0.7f, 0.9f, 1f),    // Level 5 - Purple
        new Color(0.9f, 0.7f, 0.8f, 1f),     // Level 6 - Pink (BOSS)

        // Act 3
        new Color(1f, 0.8f, 0.7f, 1f),       // Level 7 - Orange-tinted
        new Color(1f, 0.75f, 0.6f, 1f),      // Level 8 - Orange
        new Color(1f, 0.7f, 0.5f, 1f),       // Level 9 - Deep Orange
        new Color(1f, 0.5f, 0.5f, 1f)        // Level 10 - Red (FINAL BOSS)
    };

    [Header("References")]
    public Camera mainCamera;
    public GameObject[] starObjects; // Array of star GameObjects to recolor

    private void Awake()
    {
        S = this;

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
    }

    private void Start()
    {
        // Find all star objects if not manually assigned
        if (starObjects == null || starObjects.Length == 0)
        {
            // Find DeepSpaceBackground and get its child stars
            DeepSpaceBackground bgManager = FindFirstObjectByType<DeepSpaceBackground>();
            if (bgManager != null)
            {
                // Get all children that start with "Star_"
                Transform bgTransform = bgManager.transform;
                int starCount = 0;

                // Count stars first
                foreach (Transform child in bgTransform)
                {
                    if (child.name.StartsWith("Star_"))
                    {
                        starCount++;
                    }
                }

                // Populate array
                starObjects = new GameObject[starCount];
                int index = 0;
                foreach (Transform child in bgTransform)
                {
                    if (child.name.StartsWith("Star_"))
                    {
                        starObjects[index++] = child.gameObject;
                    }
                }

                Debug.Log($"BackgroundManager: Found {starCount} stars from DeepSpaceBackground");
            }
            else
            {
                Debug.LogWarning("BackgroundManager: DeepSpaceBackground not found - skipping star color changes");
                starObjects = new GameObject[0];
            }
        }
    }

    public void SetLevelBackground(int levelNumber)
    {
        int index = levelNumber - 1; // Convert to 0-based index

        // Set camera background color
        if (mainCamera != null && index >= 0 && index < levelBackgroundColors.Length)
        {
            mainCamera.backgroundColor = levelBackgroundColors[index];
            Debug.Log($"Background changed to theme {levelNumber}");
        }

        // Set star colors
        if (starObjects != null && index >= 0 && index < levelStarColors.Length)
        {
            Color starColor = levelStarColors[index];

            foreach (GameObject star in starObjects)
            {
                if (star != null)
                {
                    Renderer rend = star.GetComponent<Renderer>();
                    if (rend != null && rend.material != null)
                    {
                        rend.material.color = starColor;
                    }
                }
            }
        }
    }
}
