using UnityEngine;
using UnityEngine.Pool;

public class Projectile : MonoBehaviour
{
    public float speed = 10f;
    public int damage = 3;
    public AudioClip hitSound;
    
    protected Transform target;
    private IObjectPool<Projectile> pool;

    public void SetPool(IObjectPool<Projectile> _pool)
    {
        pool = _pool;
    }

    public void Seek(Transform _target)
    {
        target = _target;
    }

    void Update()
    {
        if (target == null || !target.gameObject.activeInHierarchy)
        {
            ReturnToPool();
            return;
        }

        Vector3 dir = target.position - transform.position;

        RotateTowardsTarget(dir);

        float distanceThisFrame = speed * Time.deltaTime;

        if (dir.magnitude <= distanceThisFrame)
        {
            HitTarget();
            return;
        }

        transform.Translate(dir.normalized * distanceThisFrame, Space.World);
    }

    private void RotateTowardsTarget(Vector3 direction)
    {
        float angleRad = Mathf.Atan2(direction.y, direction.x);
        float angleDeg = angleRad * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angleDeg);
    }

    protected virtual void HitTarget()
    {
        EnemyHealth enemy = target.GetComponent<EnemyHealth>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
        }

        if (hitSound != null)
        {
            GameObject soundObj = new GameObject("HitSound");
            soundObj.transform.position = transform.position;
            
            AudioSource audioSource = soundObj.AddComponent<AudioSource>();
            audioSource.clip = hitSound;
            audioSource.spatialBlend = 0f;
            audioSource.volume = 0.7f;
            
            audioSource.Play();
            
            Destroy(soundObj, hitSound.length);
        }

        ReturnToPool();
    }

    protected void ReturnToPool()
    {
        if (pool != null)
        {
            pool.Release(this);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}