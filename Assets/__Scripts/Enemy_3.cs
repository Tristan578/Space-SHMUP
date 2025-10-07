using UnityEngine;

/// <summary>
/// Enemy that follows a Bezier curve path from top to bottom of screen.
/// Uses 3-point Bezier interpolation with sine wave easing.
/// </summary>
public class Enemy_3 : Enemy
{
    [Header("Enemy_3 Movement")]
    [Tooltip("Total lifetime before auto-destruction")]
    public float lifeTime = 5;
    [Tooltip("Y-position range for middle Bezier control point (multiplier of screen height)")]
    public Vector2 midpointYRange = new Vector2(1.5f, 3);
    [Tooltip("Draw Bezier curve path in Scene view for debugging")]
    public bool drawDebugInfo = true;

    [Header("Enemy_3 Private Fields")]
    [SerializeField]
    private Vector3[] points; // The three points of the Bezier curve
    [SerializeField]
    private float birthTime;

    // A reusable buffer for Bezier calculations to prevent garbage generation
    private Vector3[] calculationBuffer;

    private void Start()
    {
        points = new Vector3[3];
        // >>> FIX: Initialize the calculation buffer ONCE here <<<
        calculationBuffer = new Vector3[3];

        // The start position has already been set by Main.SpawnEnemy()
        points[0] = pos;

        // Set xMin and xMax the same way that Main.SpawnEnemy() does
        float xMin = -bndCheck.camWidth + bndCheck.radius;
        float xMax = bndCheck.camWidth - bndCheck.radius;

        // Pick a random middle position
        points[1] = Vector3.zero;
        points[1].x = Random.Range(xMin, xMax);
        float midYMult = Random.Range(midpointYRange[0], midpointYRange[1]);
        points[1].y = -bndCheck.camHeight * midYMult;

        // Pick a random final position
        points[2] = Vector3.zero;
        points[2].y = pos.y;
        points[2].x = Random.Range(xMin, xMax);

        birthTime = Time.time;

        if (drawDebugInfo) DrawDebug();
    }

    public override void Move()
    {
        float u = (Time.time - birthTime) / lifeTime;

        if (u > 1)
        {
            Destroy(this.gameObject);
            return;
        }
        // Interpolate the three Bezier curve points
        u = u - 0.1f * Mathf.Sin(u * Mathf.PI * 2); // Applying a sine wave to u
        transform.rotation = Quaternion.Euler(u * 180, 0, 0);

        // >>> FIX: Use the pre-allocated buffer instead of making a new one <<<
        pos = Utils.BezierNonAlloc(u, points, calculationBuffer);
    }

    void DrawDebug()
    {
        Debug.DrawLine(points[0], points[1], Color.cyan, lifeTime);
        Debug.DrawLine(points[1], points[2], Color.yellow, lifeTime);

        float numSections = 20;
        Vector3 prevPoint = points[0];
        Color col;
        Vector3 pt;
        // >>> FIX: Corrected the infinite loop condition <<<
        for (int i = 1; i <= numSections; i++)
        {
            float u = i / numSections;
            // >>> FIX: Use the pre-allocated buffer here as well <<<
            pt = Utils.BezierNonAlloc(u, points, calculationBuffer);
            col = Color.Lerp(Color.cyan, Color.yellow, u);
            Debug.DrawLine(prevPoint, pt, col, lifeTime);
            prevPoint = pt;
        }
    }
}