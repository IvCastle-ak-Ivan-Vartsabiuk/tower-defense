using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    [SerializeField] protected Transform[] waypoints;
    [SerializeField] protected int maxHealth = 30;
    [SerializeField] protected float speed = 3f;
    [SerializeField] protected int moneyReward = 50;
    [SerializeField] protected int damageToPlayer = 1;

    protected int currentHealth;
    protected int currentWaypoint = 0;
    protected bool isDead = false;
    protected float currentSpeed;
    protected float slowMultiplier = 1f;
    protected float slowEndTime = 0f;

    protected virtual void Start()
    {
        currentHealth = maxHealth;
        currentSpeed = speed;
        gameObject.tag = "Enemy";

        if (waypoints == null || waypoints.Length == 0)
        {
            Waypoint[] waypointObjects = FindObjectsOfType<Waypoint>();
            waypoints = new Transform[waypointObjects.Length];
            
            for (int i = 0; i < waypointObjects.Length; i++)
            {
                waypoints[i] = waypointObjects[i].transform;
            }
            
            System.Array.Sort(waypoints, (a, b) => 
                a.GetComponent<Waypoint>().GetIndex().CompareTo(b.GetComponent<Waypoint>().GetIndex()));
        }

        if (waypoints.Length > 0)
        {
            transform.position = waypoints[0].position;
        }

        Debug.Log($"🌊 Enemy spawned with {maxHealth} health");
    }

    protected virtual void Update()
    {
        if (isDead || GameManager.Instance.IsGameOver()) return;

        if (Time.time > slowEndTime)
        {
            slowMultiplier = 1f;
        }

        FollowPath();
    }

    protected virtual void FollowPath()
    {
        if (currentWaypoint >= waypoints.Length)
        {
            ReachedEnd();
            return;
        }

        Vector3 targetPos = waypoints[currentWaypoint].position;
        float distance = Vector3.Distance(transform.position, targetPos);

        if (distance < 0.2f)
        {
            currentWaypoint++;
            if (currentWaypoint >= waypoints.Length)
            {
                ReachedEnd();
                return;
            }
            targetPos = waypoints[currentWaypoint].position;
        }

        Vector3 direction = (targetPos - transform.position).normalized;
        transform.position += direction * currentSpeed * slowMultiplier * Time.deltaTime * GameManager.Instance.GetGameSpeed();

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    public virtual void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        Debug.Log($"🌊 Enemy health: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public virtual void Die()
    {
        if (isDead) return;
        isDead = true;

        GameManager.Instance.AddMoney(moneyReward);
        Debug.Log($"💀 Enemy defeated! Reward: ${moneyReward}");

        StartCoroutine(DeathEffect());
    }

    protected virtual IEnumerator DeathEffect()
    {
        SpriteRenderer renderer = GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            for (float t = 0; t < 0.3f; t += Time.deltaTime)
            {
                renderer.color = new Color(1, 1, 1, 1 - (t / 0.3f));
                yield return null;
            }
        }

        Destroy(gameObject);
    }

    protected virtual void ReachedEnd()
    {
        if (isDead) return;
        isDead = true;

        GameManager.Instance.TakeDamage(damageToPlayer);
        Debug.Log($"💀 Enemy reached end! Player takes {damageToPlayer} damage");

        Destroy(gameObject);
    }

    public virtual void ApplySlow(float slowAmount, float duration)
    {
        slowMultiplier = slowAmount;
        slowEndTime = Time.time + duration;
        Debug.Log($"❄️ Enemy slowed to {slowAmount}x speed for {duration}s");
    }

    public bool IsDead() => isDead;
    public int GetHealth() => currentHealth;
    public int GetMaxHealth() => maxHealth;
}
