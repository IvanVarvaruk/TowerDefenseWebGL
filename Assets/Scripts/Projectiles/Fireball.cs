using UnityEngine;

public class Fireball : Projectile
{
    public float explosionRadius = 1.5f;

    protected override void HitTarget()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, explosionRadius);

        foreach (Collider2D collider in colliders)
        {
            EnemyHealth enemy = collider.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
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