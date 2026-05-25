using UnityEngine;

public class BasicTower : Tower
{
    public override string GetTowerName() => "Basic Tower";
    public override int GetCost() => 100;

    protected override void Start()
    {
        attackRange = 5f;
        attackCooldown = 1f;
        damage = 10;
        projectileSpeed = 10f;
        base.Start();
    }
}
