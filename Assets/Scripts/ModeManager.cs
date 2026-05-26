using UnityEngine;

public class ModeManager : MonoBehaviour
{
    public GameObject waveSpawnerAI;
    public GameObject attackerUI;

    void Start()
    {
        if (GameSettings.isVsPlayer)
        {
            Debug.Log("Player vs Player activated");
            if (waveSpawnerAI != null) waveSpawnerAI.SetActive(false);
            if (attackerUI != null) attackerUI.SetActive(true);
        }
        else
        {
            Debug.Log("Player vs Computer activated");
            if (waveSpawnerAI != null) waveSpawnerAI.SetActive(true);
            if (attackerUI != null) attackerUI.SetActive(false);
        }
    }
}