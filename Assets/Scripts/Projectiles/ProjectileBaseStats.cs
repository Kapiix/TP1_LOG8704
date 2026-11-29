using UnityEngine;

[CreateAssetMenu(fileName = "Projectile stats", menuName = "Scriptable Objects/Projectile_Stats")]
public class ProjectileBaseStats : ScriptableObject
{
    /// <summary>
    /// Kg.
    /// </summary>
    public float mass;

    [Header("Cool stuff")]
    /// <summary>
    /// m/s.
    /// </summary>
    public float initialVelocity;
    /// <summary>
    /// Default value 0 (m/s).
    /// </summary>
    public float floatability;

    [Header("Drag")]
    /// <summary>
    /// m^2.
    /// </summary>
    public float aera;
    /// <summary>
    /// No unit.
    /// </summary>
    public float dragCoef;
}
