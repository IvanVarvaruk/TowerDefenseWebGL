using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void PlayVsComputer()
    {
        GameSettings.isVsPlayer = false;
        Debug.Log("Starting VS Computer mode");
        SceneManager.LoadScene("GameScene");
    }

    public void PlayVsPlayer()
    {
        GameSettings.isVsPlayer = true;
        Debug.Log("Starting VS Player mode");
        SceneManager.LoadScene("GameScene");
    }
}