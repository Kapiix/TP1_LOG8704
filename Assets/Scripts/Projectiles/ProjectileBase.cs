using UnityEngine;

public abstract class ProjectileBase : Entity
{
    /// <summary>
    /// Kg/(m^3)
    /// Doit etre mis ailleur qu'ici.
    /// </summary>
    public static float AIR_SEA_LEVEL_DENSITY = 1.2f;
    /// <summary>
    /// m/s
    /// Doit etre mis ailleur qu'ici.
    /// </summary>
    public static Vector3 WIND_SPEED = new Vector3(0, 0, 0);

    [SerializeField] protected ProjectileBaseStats stats;

    public abstract void OnShoot(OnShootStruct info);
    public abstract void OnHit();
}



public struct OnShootStruct
{
    public Quaternion direction;
    public Vector3 poisition;
}