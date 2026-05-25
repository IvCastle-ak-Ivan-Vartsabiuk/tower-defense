using UnityEngine;

public class SlowProjectile : Projectile
{
    private float slowMultiplier = 0.5f;
    private float slowDuration = 3f;

    public void Initialize(Enemy targetEnemy, int damageAmount, float projectileSpeed, float slowMul, float duration)
    {
        base.Initialize(targetEnemy, damageAmount, projectileSpeed);
        slowMultiplier = slowMul;
        slowDuration = duration;
    }

    protected override void OnHit()
    {
        if (hasHit) return;
        hasHit = true;

        if (target != null && !target.IsDead())
        {
            target.TakeDamage(damage);
            target.ApplySlow(slowMultiplier, slowDuration);
            Debug.Log($"❄️ Slow projectile hit! Slow: {slowMultiplier}x for {slowDuration}s");
        }

        Destroy(gameObject);
    }
}
