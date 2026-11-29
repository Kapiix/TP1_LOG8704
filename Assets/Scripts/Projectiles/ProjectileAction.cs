using UnityEngine;

public class ProjectileAction : ProjectileBase
{
    protected Vector3 vitesse;
    protected Vector3 position;
    void Awake()
    {
        position = transform.position;
    }

    void FixedUpdate()
    {
        Vector3 g = Physics.gravity;
        g.y += stats.floatability;

        Vector3 flowSpeedRelativeToObject = WIND_SPEED - vitesse;
        float relativeVelMagnitude = flowSpeedRelativeToObject.magnitude;
        Vector3 relativeVelNormalise = flowSpeedRelativeToObject.normalized;
        Vector3 dragForce = (0.5f * AIR_SEA_LEVEL_DENSITY * (relativeVelMagnitude * relativeVelMagnitude) * stats.dragCoef * stats.aera) * relativeVelNormalise;

        Vector3 acc = g + (dragForce / stats.mass);

        vitesse = vitesse + acc * Time.fixedDeltaTime;
        position = position + vitesse * Time.fixedDeltaTime;
        this.transform.position = position;
    }

    public override void OnShoot(OnShootStruct info)
    {
        this.transform.position = info.poisition;
        this.transform.rotation = info.direction;
        this.position = info.poisition;
        this.vitesse = stats.initialVelocity * this.transform.forward;
        this.gameObject.SetActive(true);
    }

    public override void OnHit()
    {
        this.gameObject.SetActive(false);
    }
}
