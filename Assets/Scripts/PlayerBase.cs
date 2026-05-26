using UnityEngine;
using TMPro;

public class PlayerBase : MonoBehaviour
{
    public int health = 20;
    public TextMeshProUGUI hpText;

    void Start()
    {
        UpdateHPUI();
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        UpdateHPUI();

        if (health <= 0)
        {
            health = 0;
            UpdateHPUI();
            GameManager.Instance.GameOver(false);
        }
    }

    private void UpdateHPUI()
    {
        if (hpText != null)
        {
            hpText.text = "Base HP: " + health;
        }
    }
}