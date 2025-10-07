using UnityEngine;

/// <summary>
/// Simple scrolling behavior for individual star GameObjects
/// Used by DeepSpaceBackground for orthographic cameras
/// </summary>
public class SimpleStarScroll : MonoBehaviour
{
    public float scrollSpeed = 2f;
    public float wrapHeight = 40f;
    public float wrapWidth = 30f;

    void Update()
    {
        // Move downward
        transform.Translate(Vector3.down * scrollSpeed * Time.deltaTime, Space.World);

        // Wrap around when off screen (use world position)
        if (transform.position.y < -wrapHeight / 2f)
        {
            Vector3 pos = transform.position;
            pos.y = wrapHeight / 2f;
            pos.x = Random.Range(-wrapWidth / 2f, wrapWidth / 2f); // Randomize X on wrap
            transform.position = pos;
        }
    }
}
