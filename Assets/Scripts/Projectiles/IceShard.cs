using UnityEngine;

public class IceShard : Projectile
{
    [Header("Freeze Settings")]
    public float slowPercentage = 0.5f;
    public float slowDuration = 2f;

    protected override void HitTarget()
    {
        EnemyHealth enemyHealth = target.GetComponent<EnemyHealth>();
        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damage);
        }

        EnemyMovement enemyMovement = target.GetComponent<EnemyMovement>();
        if (enemyMovement != null)
        {
            enemyMovement.ApplySlow(slowPercentage, slowDuration);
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
}