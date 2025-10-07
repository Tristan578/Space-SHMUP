using UnityEngine;

public class Enemy_1 : Enemy
{
    [Header("Enemy_1 Inscribed Fields")]
    [Tooltip("# of seconds for a full sine wave")]
    public float waveFrequency = 2;
    [Tooltip("Sine wave width in meters")]
    public float waveWidth = 4;
    [Tooltip("Amount the ship will roll left and right with the sine wave")]
    public float waveRotY = 45;

    private float x0; // The initial x value of pos
    private float birthTime; // The time the Enemy_1 was instantiated

    private void Start()
    {
        // Set x0 to the initial x position of Enemy_1
        x0 = pos.x;

        birthTime = Time.time;
    }

    // Override the Move method of Enemy
    public override void Move()
    {
        // Because pos is a property, we can't directly modify pos.x
        // So we'll copy pos to a temporary Vector3 variable
        Vector3 tempPos = pos;
        // Adjust tempPos.x using a sine wave
        float age = Time.time - birthTime;
        float theta = Mathf.PI * 2 * age / waveFrequency; // angle in radians
        float sin = Mathf.Sin(theta);
        tempPos.x = x0 + waveWidth * sin;
        // Adjust tempPos.y to move down the screen
        tempPos.y -= speed * Time.deltaTime;
        // Reassign the adjusted value to pos
        pos = tempPos;

        // Rotate the ship to make it look like it's banking as it moves
        Vector3 rot = Vector3.zero;
        rot.y = waveRotY * sin;
        this.transform.rotation = Quaternion.Euler(rot);

        // base.Move() still handles the movement down in y
        base.Move();
    }
}
