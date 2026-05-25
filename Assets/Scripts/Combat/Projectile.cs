using UnityEngine;

public class Projectile : MonoBehaviour
{
    protected Enemy target;
    protected int damage;
    protected float speed;
    protected bool hasHit = false;

    public virtual void Initialize(Enemy targetEnemy, int damageAmount, float projectileSpeed)
    {
        target = targetEnemy;
        damage = damageAmount;
        speed = projectileSpeed;
        hasHit = false;

        if (target != null)
        {
            Vector2 direction = (target.transform.position - transform.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
    }

    protected virtual void Update()
    {
        if (target == null || target.IsDead() || hasHit)
        {
            Destroy(gameObject);
            return;
        }

        MoveTowardsTarget();

        float distance = Vector2.Distance(transform.position, target.transform.position);
        if (distance < 0.3f)
        {
            OnHit();
        }
    }

    protected virtual void MoveTowardsTarget()
    {
        Vector2 direction = (target.transform.position - transform.position).normalized;
        transform.position += (Vector3)direction * speed * Time.deltaTime * GameManager.Instance.GetGameSpeed();
    }

    protected virtual void OnHit()
    {
        if (hasHit) return;
        hasHit = true;

        if (target != null && !target.IsDead())
        {
            target.TakeDamage(damage);
            Debug.Log($"💨 Projectile hit! Damage: {damage}");
        }

        Destroy(gameObject);
    }
}
