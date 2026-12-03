using UnityEngine;

public abstract class ProjectileTool : Tool
{
    [SerializeField] protected ToolProjectileData ProjectileData;
    [SerializeField] protected Transform FirePoint;
    [SerializeField] protected Transform ArmRotatePoint;

    PlayerAiming aim;

    protected ToolProjectile Fire()
    {
        return ProjectileManager.Instance.ShootToolProjectile(ProjectileData, FirePoint, aim.AimDirection);
    }

    public virtual void Equip(Transform newFirepoint, Transform newArmRotatePoint)
    {
        Debug.Log("arm rotate point exists: " + newArmRotatePoint == null);
        FirePoint = newFirepoint;
        ArmRotatePoint = newArmRotatePoint; // will be getting set to the same thing each time but needs to be set at least once
        aim = ArmRotatePoint.GetComponent<PlayerAiming>();
    }

    //void OnDrawGizmos() { if (firePoint && aim)
    //Gizmos.DrawRay(firePoint.position, aim.AimDirection * 3f); }
}
