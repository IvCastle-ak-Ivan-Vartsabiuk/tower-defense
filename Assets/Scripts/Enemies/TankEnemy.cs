using UnityEngine;

public class TankEnemy : Enemy
{
    protected override void Start()
    {
        maxHealth = 60;
        speed = 1.5f;
        moneyReward = 150;
        damageToPlayer = 2;
        base.Start();
        Debug.Log($"🌊 Tank Enemy spawned with {maxHealth} health");
    }
}
