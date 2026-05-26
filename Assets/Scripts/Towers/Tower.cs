using UnityEngine;
using UnityEngine.Pool;

public abstract class Tower : MonoBehaviour
{
    [Header("Stats")]
    public float range = 3f;      
    public float fireRate = 1f;  
    protected float actionCountdown = 0f; 

    [Header("Settings")]
    public GameObject projectilePrefab; 
    public Transform firePoint;
    protected Transform currentTarget;

    private IObjectPool<Projectile> projectilePool;
    
    void Awake()
    {
        projectilePool = new ObjectPool<Projectile>(
            CreateProjectile,
            OnTakeFromPool,
            OnReturnedToPool,
            OnDestroyPoolObject,
            false, 10, 50
        );
    }

    protected virtual void Update()
    {
        UpdateTarget();

        if (currentTarget != null)
        {
            if (actionCountdown <= 0f)
            {
                PerformAction();
                actionCountdown = 1f / fireRate;
            }
        }

        actionCountdown -= Time.deltaTime;
    }

    protected virtual void UpdateTarget()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, range);

        int maxProgressIndex = -1;
        float minDistanceToWaypoint = float.MaxValue;
        Transform bestTarget = null;

        foreach (Collider2D collider in colliders)
        {
            EnemyMovement enemy = collider.GetComponent<EnemyMovement>();
            if (enemy != null && enemy.gameObject.activeInHierarchy)
            {
                int progressIndex = enemy.GetCurrentWaypointIndex();
                float distance = enemy.GetDistanceToNextWaypoint();

                if (progressIndex > maxProgressIndex)
                {
                    maxProgressIndex = progressIndex;
                    minDistanceToWaypoint = distance;
                    bestTarget = enemy.transform;
                }
                else if (progressIndex == maxProgressIndex)
                {
                    if (distance < minDistanceToWaypoint)
                    {
                        minDistanceToWaypoint = distance;
                        bestTarget = enemy.transform;
                    }
                }
            }
        }
        
        currentTarget = bestTarget;
    }

    protected virtual void PerformAction()
    {
        if (projectilePrefab == null || firePoint == null) return;

        Projectile proj = projectilePool.Get(); 
        proj.Seek(currentTarget);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(transform.position, range);
    }

    private Projectile CreateProjectile()
    {
        Projectile proj = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation).GetComponent<Projectile>();
        proj.SetPool(projectilePool);
        return proj;
    }

    private void OnTakeFromPool(Projectile proj)
    {
        proj.transform.position = firePoint.position;
        proj.transform.rotation = firePoint.rotation;
        proj.gameObject.SetActive(true);
    }

    private void OnReturnedToPool(Projectile proj)
    {
        proj.gameObject.SetActive(false);
    }

    private void OnDestroyPoolObject(Projectile proj)
    {
        Destroy(proj.gameObject);
    }
}