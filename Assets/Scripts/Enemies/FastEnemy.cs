using UnityEngine;

public class FastEnemy : Enemy
{
    protected override void Start()
    {
        maxHealth = 15;
        speed = 5f;
        moneyReward = 75;
        damageToPlayer = 1;
        base.Start();
        Debug.Log($"🌊 Fast Enemy spawned with {maxHealth} health");
    }
}
