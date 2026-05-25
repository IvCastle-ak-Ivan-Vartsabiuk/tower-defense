using UnityEngine;

public class SlowTower : Tower
{
    public override string GetTowerName() => "Slow Tower";
    public override int GetCost() => 200;

    protected override void Start()
    {
        attackRange = 6f;
        attackCooldown = 1.5f;
        damage = 3;
        projectileSpeed = 8f;
        base.Start();
    }

    protected override void Attack()
    {
        if (currentTarget == null || currentTarget.IsDead()) return;
        if (firePoint == null) return;

        GameObject projectileObj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        SlowProjectile projectile = projectileObj.GetComponent<SlowProjectile>();

        if (projectile != null)
        {
            projectile.Initialize(currentTarget, damage, projectileSpeed, 0.5f, 3f);
        }

        OnAttack();
    }

    protected override void OnAttack()
    {
        Debug.Log($"❄️ {GetTowerName()} fired slow effect!");
    }
}
