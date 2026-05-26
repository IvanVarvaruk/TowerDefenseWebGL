using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class ClickableEnemy : MonoBehaviour, IPointerClickHandler
{
    public GameObject enemyPrefab;
    public int enemyPrice;
    public TextMeshProUGUI priceText;
    public Sprite enemyIcon;

    private void Start()
    {
        if (priceText != null)
        {
            priceText.text = enemyPrice.ToString();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (GameManager.Instance.currentPhase != GameManager.GamePhase.AttackerTurn) return;
        if (GameManager.Instance.attackerBudget < enemyPrice) return;

        Vector3Int? nextCell = GameManager.Instance.GetNextAvailableAttackerCell();
        
        if (nextCell.HasValue)
        {
            if (GameManager.Instance.SpendAttackerBudget(enemyPrice))
            {
                Vector3 spawnPosition = GameManager.Instance.attackerFieldTilemap.GetCellCenterWorld(nextCell.Value);
                
                GameObject placedIcon = new GameObject("PlacedEnemyIcon");
                placedIcon.transform.position = spawnPosition;
                SpriteRenderer sr = placedIcon.AddComponent<SpriteRenderer>();
                sr.sprite = enemyIcon;
                sr.sortingOrder = 5;
                
                GameManager.Instance.enemyCells.Add(nextCell.Value);
				GameManager.Instance.PlayEnemyPlaceSound();
                
                WaveSpawner spawner = FindObjectOfType<WaveSpawner>();
                if (spawner != null)
                {
                    spawner.AddEnemyToPlayerWave(enemyPrefab);
                }
            }
        }
    }
}