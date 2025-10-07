using UnityEngine;
using System.Collections;

/// <summary>
/// Spawns enemies in coordinated formations (V-shape, Line, Diamond, Circle)
/// </summary>
public class FormationSpawner : MonoBehaviour
{
    public enum FormationType
    {
        VShape,
        Line,
        Diamond,
        Circle
    }

    [Header("Formation Settings")]
    public float formationSpacing = 2f; // Space between enemies in formation
    public float formationDelay = 0.2f; // Delay between spawning each enemy in formation

    /// <summary>
    /// Spawn a formation of enemies at a given position
    /// </summary>
    public static IEnumerator SpawnFormation(FormationType type, Vector3 centerPos, GameObject[] enemyPrefabs, int enemyType, LevelData levelData)
    {
        Vector3[] positions = GetFormationPositions(type, centerPos, 2f);
        float warningTime = 0.8f;
        float cameraHeight = Camera.main.orthographicSize;

        // Create spawn indicators for all formation positions first
        foreach (Vector3 pos in positions)
        {
            Vector3 indicatorPos = pos;
            indicatorPos.y = cameraHeight - 0.5f; // Visible at top of screen
            SpawnIndicator.Create(indicatorPos, warningTime);
        }

        // Wait for indicator duration before spawning
        yield return new WaitForSeconds(warningTime);

        // Now spawn the actual enemies
        for (int i = 0; i < positions.Length; i++)
        {
            GameObject go = Instantiate(enemyPrefabs[enemyType]);

            // Apply difficulty multipliers
            if (levelData != null)
            {
                Enemy enemy = go.GetComponent<Enemy>();
                if (enemy != null)
                {
                    enemy.health *= levelData.enemyHealthMultiplier;
                    enemy.speed *= levelData.enemySpeedMultiplier;
                }
            }

            go.transform.position = positions[i];

            // Register with level manager
            if (LevelManager.S != null)
            {
                LevelManager.S.RegisterEnemySpawned();
            }

            yield return new WaitForSeconds(0.15f);
        }
    }

    /// <summary>
    /// Calculate spawn positions for a given formation type
    /// </summary>
    static Vector3[] GetFormationPositions(FormationType type, Vector3 center, float spacing)
    {
        switch (type)
        {
            case FormationType.VShape:
                return new Vector3[]
                {
                    center + new Vector3(0, 0, 0),              // Leader
                    center + new Vector3(-spacing, -spacing, 0), // Left wing
                    center + new Vector3(spacing, -spacing, 0),  // Right wing
                    center + new Vector3(-spacing * 2, -spacing * 2, 0), // Far left
                    center + new Vector3(spacing * 2, -spacing * 2, 0)   // Far right
                };

            case FormationType.Line:
                return new Vector3[]
                {
                    center + new Vector3(-spacing * 1.5f, 0, 0),
                    center + new Vector3(-spacing * 0.5f, 0, 0),
                    center + new Vector3(spacing * 0.5f, 0, 0),
                    center + new Vector3(spacing * 1.5f, 0, 0)
                };

            case FormationType.Diamond:
                return new Vector3[]
                {
                    center + new Vector3(0, spacing, 0),      // Top
                    center + new Vector3(-spacing, 0, 0),     // Left
                    center + new Vector3(spacing, 0, 0),      // Right
                    center + new Vector3(0, -spacing, 0)      // Bottom
                };

            case FormationType.Circle:
                float radius = spacing * 1.5f;
                return new Vector3[]
                {
                    center + new Vector3(0, radius, 0),                           // Top
                    center + new Vector3(radius * 0.866f, radius * 0.5f, 0),     // Top-right
                    center + new Vector3(radius * 0.866f, -radius * 0.5f, 0),    // Bottom-right
                    center + new Vector3(0, -radius, 0),                          // Bottom
                    center + new Vector3(-radius * 0.866f, -radius * 0.5f, 0),   // Bottom-left
                    center + new Vector3(-radius * 0.866f, radius * 0.5f, 0)     // Top-left
                };

            default:
                return new Vector3[] { center };
        }
    }

    /// <summary>
    /// Get a random formation type based on level difficulty
    /// </summary>
    public static FormationType GetRandomFormation(int levelNumber)
    {
        if (levelNumber <= 2)
        {
            // Early levels: simple formations only
            return (Random.value < 0.5f) ? FormationType.Line : FormationType.VShape;
        }
        else if (levelNumber <= 5)
        {
            // Mid levels: add diamond
            float roll = Random.value;
            if (roll < 0.33f) return FormationType.Line;
            if (roll < 0.66f) return FormationType.VShape;
            return FormationType.Diamond;
        }
        else
        {
            // Late levels: all formations including circle
            float roll = Random.value;
            if (roll < 0.25f) return FormationType.Line;
            if (roll < 0.5f) return FormationType.VShape;
            if (roll < 0.75f) return FormationType.Diamond;
            return FormationType.Circle;
        }
    }
}
