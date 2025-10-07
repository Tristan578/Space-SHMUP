using UnityEngine;

/// <summary>
/// Enemy that moves across screen using linear interpolation with sine wave easing.
/// Spawns from side of screen and exits opposite side.
/// </summary>
public class Enemy_2 : Enemy
{
    [Header("Enemy_2 Movement")]
    [Tooltip("Total lifetime before auto-destruction")]
    public float lifeTime = 10;
    [Tooltip("Sine wave amplitude for interpolation easing (0-1)")]
    public float sinEccentricity = 0.6f;
    [Tooltip("Animation curve controlling ship rotation over lifetime")]
    public AnimationCurve rotCurve;

    [Header("Enemy_2 Private Fields")]
    [SerializeField] private float birthTime; // Interpolation Start Time
    [SerializeField] private Vector3 p0, p1; // Lerp_points

    [HideInInspector] public bool usePresetSpawnPos = false; // Set by Main.cs for spawn indicators
    [HideInInspector] public Vector3 presetP0; // Pre-calculated spawn position

    private Quaternion baseRotation;
    private void Start()
    {
        if (usePresetSpawnPos)
        {
            // Use pre-calculated spawn position from Main.cs
            p0 = presetP0;
        }
        else
        {
            // pick any point on the left side of the screen
            p0 = Vector3.zero;
            p0.x = -bndCheck.camWidth - bndCheck.radius;
            p0.y = Random.Range(-bndCheck.camHeight, bndCheck.camHeight);

            // Randomly swap sides
            if (Random.value > 0.5f)
            {
                // Setting the .x of each point to its negative will move it to the other side of the screen
                p0.x *= -1;
            }
        }

        // Pick any point on the right side of the screen (always random)
        p1 = Vector3.zero;
        p1.x = bndCheck.camWidth + bndCheck.radius;
        p1.y = Random.Range(-bndCheck.camHeight, bndCheck.camHeight);

        // If spawning from right, exit point should be on left
        if (p0.x > 0)
        {
            p1.x *= -1;
        }

        // Set the birthTime to the current time
        birthTime = Time.time;

        // Set up the initial ship rotation
        transform.position = p0;
        transform.LookAt(p1, Vector3.back);
        baseRotation = transform.rotation;
    }

    public override void Move()
    {
        // Linear interpolations work based on a u value between 0 and 1
        float u = (Time.time - birthTime) / lifeTime;

        // If u > 1, then it's past the lifeTime
        if ( u > 1)
        {
            // This Enemy_2 has finished its life
            Destroy(this.gameObject);
            return;
        }

        // Use the AnimationCurve to set the rotation about Y
        float shipRot = rotCurve.Evaluate(u) * 360;
        transform.rotation = baseRotation * Quaternion.Euler(-shipRot, 0, 0);

        // Adjust u by adding a U Curve based on a Sine wave
        u = u + sinEccentricity * (Mathf.Sin(u * Mathf.PI * 2));

        // Interpolate the two linear interpolation points
        pos = (1 - u) * p0 + u * p1;

        // Enemy 2 does NOT use the base.Move() from Enemy
    }
}
