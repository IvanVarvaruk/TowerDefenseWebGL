using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 10;
    public int goldReward = 10;
    public AudioClip deathSound;
    
    private int health;
    private Animator animator;
    private bool isDead = false;
    private AudioSource audioSource;

    void Awake()
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    void OnEnable()
    {
        health = maxHealth;
        isDead = false;
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = true;
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        health -= damage;
        if (health <= 0)
        {
            StartDeath();
        }
    }

    void StartDeath()
    {
        isDead = true;
        
        if (animator != null)
        {
            animator.SetTrigger("Die");
        }

        GameManager.Instance.AddGold(goldReward);
        GameManager.Instance.EnemyDefeated();

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        
        EnemyMovement movement = GetComponent<EnemyMovement>();
        if (movement != null)
        {
            movement.StopMoving();
        }
    }

    public void PlayDeathSoundFromAnimation()
    {
        if (audioSource != null && deathSound != null)
        {
            audioSource.PlayOneShot(deathSound);
        }
    }

    public void DeactivateEnemy()
    {
        gameObject.SetActive(false);
    }
}