using UnityEngine;

/// <summary>
/// Applies individual time scaling to an object during slow-motion barrel roll
/// This allows enemies and projectiles within range to slow down while the player stays at normal speed
/// </summary>
public class SlowMotionObject : MonoBehaviour
{
    private float timeScale = 1f;
    private Vector3 lastPosition;
    private Vector3 velocity;
    private Rigidbody rb;

    void Start()
    {
        lastPosition = transform.position;
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Apply time scaling to movement
        if (timeScale < 1f)
        {
            // If we have a rigidbody, scale its velocity
            if (rb != null)
            {
                rb.linearVelocity *= timeScale;
            }
            else
            {
                // For non-rigidbody objects, slow down their movement by adjusting deltaTime
                // This works by scaling the effective deltaTime for this object
                float scaledDelta = Time.deltaTime * timeScale;

                // Calculate current velocity
                velocity = (transform.position - lastPosition) / Time.deltaTime;

                // Apply scaled movement
                transform.position = lastPosition + velocity * scaledDelta;
            }
        }

        lastPosition = transform.position;
    }

    public void SetTimeScale(float scale)
    {
        timeScale = scale;
        Debug.Log($"[SlowMotion] {gameObject.name} time scale set to {scale}");
    }

    public void RestoreNormalTime()
    {
        timeScale = 1f;
        Debug.Log($"[SlowMotion] {gameObject.name} restored to normal time");
    }
}
