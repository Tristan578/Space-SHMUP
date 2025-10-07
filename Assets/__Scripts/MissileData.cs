using UnityEngine;

/// <summary>
/// ScriptableObject for configuring missile-specific parameters
/// Create instances via: Assets > Create > Space SHMUP > Missile Data
/// </summary>
[CreateAssetMenu(fileName = "MissileData", menuName = "Space SHMUP/Missile Data")]
public class MissileData : ScriptableObject
{
    [Header("Homing Settings")]
    [Tooltip("Number of times the missile will attempt to lock onto a target")]
    public int maxHomingAttempts = 2;

    [Tooltip("Rotation speed in degrees per second when homing")]
    public float rotationSpeed = 180f;

    [Tooltip("Maximum distance to detect enemies")]
    public float detectionRange = 50f;

    [Header("Trail Settings")]
    [Tooltip("Color of the missile trail")]
    public Color trailColor = new Color(1f, 0.5f, 0f, 1f); // Orange

    [Tooltip("Secondary trail color for gradient")]
    public Color trailColorSecondary = new Color(1f, 0.2f, 0f, 0.5f); // Red-orange

    [Tooltip("Trail lifetime in seconds")]
    public float trailLifetime = 0.5f;

    [Tooltip("Trail width")]
    public float trailWidth = 0.3f;

    [Header("Particle Settings")]
    [Tooltip("Number of particles emitted per second")]
    public int emissionRate = 50;

    [Tooltip("Particle start size")]
    public float particleSize = 0.2f;

    [Tooltip("Particle lifetime")]
    public float particleLifetime = 0.3f;
}
