using UnityEngine;
using TMPro;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public enum GamePhase { Setup, AttackerTurn, DefenderTurn, Combat, GameOver }
    public GamePhase currentPhase;

    public int currentRound = 1;
    public int maxRounds = 10;
    public int defenderGold = 300;
    public int attackerBudget = 200;
    public int attackerStartBudget = 200;
    public int budgetIncreasePerRound = 50;
    private bool isRoundEnding = false;

    public int activeEnemies = 0;
    public bool isSpawningFinished = false;

    public TextMeshProUGUI resourceText;
    public TextMeshProUGUI roundText;
    public GameObject attackerUI;
    public GameObject defenderUI;
    public GameObject readyButton;
    
    public GameObject baseHpUI; 

    public GameObject gameOverPanel;
    public TextMeshProUGUI winnerText;

    public Transform attackerCameraPos;
    public Transform defenderCameraPos;

    public Tilemap backgroundTilemap;
    public Tilemap pathTilemap;
    public Tilemap attackerFieldTilemap;

    public HashSet<Vector3Int> towerCells = new HashSet<Vector3Int>();
    public HashSet<Vector3Int> enemyCells = new HashSet<Vector3Int>();
    
    public Transform attackerExitPoint;
    public int attackerFieldRadius = 12;

    public AudioSource bgmSource;
    public AudioClip preparationMusic;
    public AudioClip combatMusic;
    
    public AudioSource sfxSource;
    public AudioClip towerPlaceSound;
    public AudioClip enemyPlaceSound;
    public AudioClip enemyReachedEndSound;
    public AudioClip victorySound;

    public bool IsCellOccupied(Vector3Int cell)
    {
        return towerCells.Contains(cell) || enemyCells.Contains(cell);
    }

    public bool IsTowerNearby(Vector3Int cell)
    {
        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                Vector3Int neighborCell = new Vector3Int(cell.x + x, cell.y + y, 0);
                if (towerCells.Contains(neighborCell))
                {
                    return true;
                }
            }
        }
        return false;
    }

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        gameOverPanel.SetActive(false);
        UpdateRoundUI();
        if (GameSettings.isVsPlayer)
        {
            StartAttackerTurn();
        }
        else
        {
            StartDefenderTurn();
        }
    }

    private void PlayBGM(AudioClip clip)
    {
        if (bgmSource != null && clip != null && bgmSource.clip != clip)
        {
            bgmSource.clip = clip;
            bgmSource.Play();
        }
    }

    public void StartAttackerTurn()
    {
        currentPhase = GamePhase.AttackerTurn;
        Camera.main.transform.position = attackerCameraPos.position;
        Camera.main.orthographicSize = 4;
        
        attackerUI.SetActive(true);
        defenderUI.SetActive(false);
        readyButton.SetActive(true);
        
        if (baseHpUI != null) baseHpUI.SetActive(true);
        
        UpdateResourceText();
        PlayBGM(preparationMusic);
    }

    public void StartDefenderTurn()
    {
        currentPhase = GamePhase.DefenderTurn;
        Camera.main.transform.position = defenderCameraPos.position;
        Camera.main.orthographicSize = 8;
        
        attackerUI.SetActive(false);
        defenderUI.SetActive(true);
        readyButton.SetActive(true);
        
        if (baseHpUI != null) baseHpUI.SetActive(true);
        
        UpdateResourceText();
        PlayBGM(preparationMusic);
    }

    public void StartCombat()
    {
        currentPhase = GamePhase.Combat;
        Camera.main.transform.position = defenderCameraPos.position;
        
        readyButton.SetActive(false);
        attackerUI.SetActive(false);
        defenderUI.SetActive(false);
        
        if (baseHpUI != null) baseHpUI.SetActive(true);
        
        activeEnemies = 0;
        isSpawningFinished = false;
        isRoundEnding = false;

        PlayBGM(combatMusic);

        WaveSpawner spawner = FindObjectOfType<WaveSpawner>();
        if (spawner != null)
        {
            spawner.StartSpawning();
            Debug.Log("Combat started");
        }
    }

    public void OnReadyClicked()
    {
        if (currentPhase == GamePhase.AttackerTurn)
        {
            StartDefenderTurn();
        }
        else if (currentPhase == GamePhase.DefenderTurn)
        {
            StartCombat();
        }
    }

    public void EnemySpawned()
    {
        activeEnemies++;
    }

    public void EnemyDefeated()
    {
        activeEnemies--;
        CheckRoundEnd();
    }

    public void CheckRoundEnd()
    {
        if (currentPhase == GamePhase.Combat && isSpawningFinished && activeEnemies <= 0 && !isRoundEnding)
        {
            StartCoroutine(DelayedEndRound());
        }
    }

    private System.Collections.IEnumerator DelayedEndRound()
    {
        isRoundEnding = true;
        yield return new WaitForSeconds(2f);
        EndRound();
    }

    private void EndRound()
    {
        currentRound++;

        if (currentRound > maxRounds)
        {
            GameOver(true);
            return;
        }

        attackerStartBudget += budgetIncreasePerRound;
        attackerBudget = attackerStartBudget;
        UpdateRoundUI();
        
        enemyCells.Clear();
        
        GameObject[] allObjects = FindObjectsOfType<GameObject>();
        foreach (GameObject obj in allObjects)
        {
            if (obj.name == "PlacedEnemyIcon")
            {
                Destroy(obj);
            }
        }

        if (GameSettings.isVsPlayer)
        {
            StartAttackerTurn();
        }
        else
        {
            StartDefenderTurn();
        }
    }

    public void GameOver(bool defenderWon)
    {
        currentPhase = GamePhase.GameOver;
        attackerUI.SetActive(false);
        defenderUI.SetActive(false);
        readyButton.SetActive(false);
        
        if (baseHpUI != null) baseHpUI.SetActive(false);
        
        gameOverPanel.SetActive(true);
        
        if (sfxSource != null && victorySound != null)
        {
            sfxSource.PlayOneShot(victorySound);
        }

        if (defenderWon)
        {
            winnerText.text = "Defender Wins!";
            winnerText.color = Color.yellow;
        }
        else
        {
            winnerText.text = "Attacker Wins!";
            winnerText.color = Color.red;
        }
    }

    public void ReturnToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public Vector3Int? GetNextAvailableAttackerCell()
    {
        Vector3Int startCell = attackerFieldTilemap.WorldToCell(attackerExitPoint.position);
        List<Vector3Int> validCells = new List<Vector3Int>();

        for (int x = -attackerFieldRadius; x <= attackerFieldRadius; x++)
        {
            for (int y = -attackerFieldRadius; y <= attackerFieldRadius; y++)
            {
                Vector3Int cell = new Vector3Int(startCell.x + x, startCell.y + y, 0);
                if (attackerFieldTilemap.HasTile(cell) && !IsCellOccupied(cell))
                {
                    validCells.Add(cell);
                }
            }
        }

        validCells.Sort((a, b) => 
        {
            float distA = Vector3.Distance(attackerFieldTilemap.GetCellCenterWorld(a), attackerExitPoint.position);
            float distB = Vector3.Distance(attackerFieldTilemap.GetCellCenterWorld(b), attackerExitPoint.position);
            return distA.CompareTo(distB);
        });

        if (validCells.Count > 0)
        {
            return validCells[0];
        }
        
        return null;
    }
    
    public bool SpendGold(int amount)
    {
        if (currentPhase != GamePhase.DefenderTurn) return false;
        
        if (defenderGold >= amount)
        {
            defenderGold -= amount;
            UpdateResourceText();
            return true;
        }
        return false;
    }

    public bool SpendAttackerBudget(int amount)
    {
        if (currentPhase != GamePhase.AttackerTurn) return false;

        if (attackerBudget >= amount)
        {
            attackerBudget -= amount;
            UpdateResourceText();
            return true;
        }
        return false;
    }

    public void AddGold(int amount)
    {
        defenderGold += amount;
        UpdateResourceText();
    }

    private void UpdateResourceText()
    {
        if (resourceText == null) return;

        if (currentPhase == GamePhase.AttackerTurn)
        {
            resourceText.text = "Points: " + attackerBudget;
            resourceText.color = Color.red;
        }
        else
        {
            resourceText.text = "Gold: " + defenderGold;
            resourceText.color = Color.yellow;
        }
    }

    private void UpdateRoundUI()
    {
        if (roundText != null)
        {
            roundText.text = "Round: " + currentRound + " / " + maxRounds;
        }
    }
    
    public void PlayTowerPlaceSound()
    {
        if (sfxSource != null && towerPlaceSound != null)
        {
            sfxSource.PlayOneShot(towerPlaceSound);
        }
    }

    public void PlayEnemyPlaceSound()
    {
        if (sfxSource != null && enemyPlaceSound != null)
        {
            sfxSource.PlayOneShot(enemyPlaceSound);
        }
    }

    public void PlayEnemyReachedEndSound()
    {
        if (sfxSource != null && enemyReachedEndSound != null)
        {
            sfxSource.PlayOneShot(enemyReachedEndSound);
        }
    }
}