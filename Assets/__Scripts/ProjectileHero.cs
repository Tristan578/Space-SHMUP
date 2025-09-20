using UnityEngine;



[RequireComponent(typeof(BoundsCheck))]
public class ProjectileHero : MonoBehaviour
{
    private BoundsCheck bndCheck;

    [Header("Projectile Settings")]
    public float speed = 40f; // speed at which projectile moves upward
    public float spinSpeed = 360f; // the speed at which it spins (degrees per second)

    private void Awake()
    {
        bndCheck = GetComponent<BoundsCheck>();
    }

    // Update is called once per frame
    void Update()
    {
        // Get current position
        Vector3 pos = transform.position;
        // Add the speed to the y position
        pos.y += speed * Time.deltaTime;
        // Apply the new position
        transform.position = pos;

        // Spin around the Y axis (the "up" axis)
        transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime);

        // Check if the projectile is off the screen
        if (bndCheck.LocIs(BoundsCheck.eScreenLocs.offUp))
        {
            Destroy(gameObject);
        }
    }
}
