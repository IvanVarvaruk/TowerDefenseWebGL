using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Features")]
    public bool isImmuneToSlow = false;
    public float speed = 3f;
    private float originalSpeed;
    private float slowTimer = 0f;
    private Transform[] waypoints;
    private int currentWaypointIndex = 0;
    private bool isDead = false;

    void Awake()
    {
        originalSpeed = speed;
        Transform waypointsParent = GameObject.Find("Waypoints").transform;
        waypoints = new Transform[waypointsParent.childCount];
        for (int i = 0; i < waypoints.Length; i++)
        {
            waypoints[i] = waypointsParent.GetChild(i);
        }
    }

    void OnEnable()
    {
        isDead = false;
        speed = originalSpeed;
        slowTimer = 0f;
        currentWaypointIndex = 0;

        if (waypoints != null && waypoints.Length > 0)
        {
            transform.position = waypoints[0].position;
        }
    }

    void Update()
    {
        if (isDead) return;

        if (slowTimer > 0)
        {
            slowTimer -= Time.deltaTime;
            if (slowTimer <= 0)
            {
                speed = originalSpeed; 
            }
        }

        if (waypoints == null || waypoints.Length == 0) return;

        Transform target = waypoints[currentWaypointIndex];
        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target.position) < 0.01f)
        {
            currentWaypointIndex++;
            if (currentWaypointIndex >= waypoints.Length)
            {
                PlayerBase playerBase = FindObjectOfType<PlayerBase>();
                if (playerBase != null)
                {
                    playerBase.TakeDamage(1);
                } 
                GameManager.Instance.PlayEnemyReachedEndSound();
                GameManager.Instance.EnemyDefeated();
                gameObject.SetActive(false); 
            }
        }
    }

    public int GetCurrentWaypointIndex()
    {
        return currentWaypointIndex;
    }

	public float GetDistanceToNextWaypoint()
    {
        if (waypoints == null || waypoints.Length == 0 || currentWaypointIndex >= waypoints.Length)
        {
            return 0f;
        }
        return Vector3.Distance(transform.position, waypoints[currentWaypointIndex].position);
    }

    public void ApplySlow(float slowPercentage, float duration)
    {
        if (isImmuneToSlow) return;
        speed = originalSpeed * (1f - slowPercentage);
        slowTimer = duration;
    }

    public void StopMoving()
    {
        isDead = true;
    }
}