using UnityEngine;

public class RapidFireTower : Tower
{
    public override string GetTowerName() => "Rapid Fire Tower";
    public override int GetCost() => 150;

    protected override void Start()
    {
        attackRange = 4f;
        attackCooldown = 0.3f;
        damage = 5;
        projectileSpeed = 12f;
        base.Start();
    }

    protected override void OnAttack()
    {
        Debug.Log($"💨 {GetTowerName()} rapid fire!");
    }
}
