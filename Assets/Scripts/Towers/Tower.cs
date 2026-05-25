using UnityEngine;

public abstract class Tower : MonoBehaviour
{
    [SerializeField] protected Transform firePoint;
    [SerializeField] protected GameObject projectilePrefab;

    protected float attackRange = 5f;
    protected float attackCooldown = 1f;
    protected int damage = 10;
    protected float projectileSpeed = 10f;
    protected int upgrades = 0;
    protected int maxUpgrades = 3;

    protected float timeSinceLastAttack = 0f;
    protected Enemy currentTarget = null;
    protected Collider2D rangeCollider;

    public abstract string GetTowerName();
    public abstract int GetCost();

    protected virtual void Start()
    {
        rangeCollider = GetComponent<Collider2D>();
        rangeCollider.isTrigger = true;
        timeSinceLastAttack = attackCooldown;
        Debug.Log($"🎯 {GetTowerName()} placed - Cost: ${GetCost()}");
    }

    protected virtual void Update()
    {
        if (GameManager.Instance.IsGameOver()) return;

        FindTarget();

        if (currentTarget != null)
        {
            RotateTowardsTarget();
            timeSinceLastAttack += Time.deltaTime * GameManager.Instance.GetGameSpeed();

            if (timeSinceLastAttack >= attackCooldown)
            {
                Attack();
                timeSinceLastAttack = 0f;
            }
        }
    }

    protected virtual void FindTarget()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, attackRange);
        Enemy closest = null;
        float closestDistance = attackRange;

        foreach (Collider2D col in colliders)
        {
            if (col.CompareTag("Enemy"))
            {
                Enemy enemy = col.GetComponent<Enemy>();
                if (enemy != null && !enemy.IsDead())
                {
                    float distance = Vector2.Distance(transform.position, enemy.transform.position);
                    if (distance < closestDistance)
                    {
                        closest = enemy;
                        closestDistance = distance;
                    }
                }
            }
        }

        currentTarget = closest;
    }

    protected virtual void RotateTowardsTarget()
    {
        if (currentTarget == null) return;

        Vector2 direction = (currentTarget.transform.position - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    protected virtual void Attack()
    {
        if (currentTarget == null || currentTarget.IsDead()) return;
        if (firePoint == null) return;

        GameObject projectileObj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        Projectile projectile = projectileObj.GetComponent<Projectile>();

        if (projectile != null)
        {
            projectile.Initialize(currentTarget, damage, projectileSpeed);
        }

        OnAttack();
    }

    protected virtual void OnAttack()
    {
        Debug.Log($"💨 {GetTowerName()} fired!");
    }

    public virtual void UpgradeTower()
    {
        if (upgrades >= maxUpgrades)
        {
            Debug.Log($"❌ {GetTowerName()} already maxed out!");
            return;
        }

        upgrades++;
        damage = Mathf.RoundToInt(damage * 1.2f);
        attackRange *= 1.1f;
        attackCooldown *= 0.9f;

        Debug.Log($"🎯 {GetTowerName()} upgraded to level {upgrades}!");
    }

    public int GetUpgrades() => upgrades;
    public int GetMaxUpgrades() => maxUpgrades;
}
